import { useState } from "react";
import { ArrowLeft, ArrowRight, Building2, CalendarDays, Check, CheckCircle2, Settings, Sparkles, Upload, X } from "lucide-react";
import { uiText } from "./uiLabels.js";

const CLASS_PRESETS = [
  { label: "Pre-Primary (Nursery–UKG)", classes: ["Nursery", "LKG", "UKG"], startOrder: 1 },
  { label: "Primary (Grade 1–5)", classes: ["Grade 1", "Grade 2", "Grade 3", "Grade 4", "Grade 5"], startOrder: 4 },
  { label: "Middle & High (Grade 6–10)", classes: ["Grade 6", "Grade 7", "Grade 8", "Grade 9", "Grade 10"], startOrder: 9 },
  { label: "Senior (Grade 11–12)", classes: ["Grade 11", "Grade 12"], startOrder: 14 },
];

const COMMON_SUBJECTS = [
  { name: "Mathematics", code: "MATH-01", type: "Theory" },
  { name: "Science", code: "SCI-02", type: "Theory + Practical" },
  { name: "English", code: "ENG-03", type: "Theory" },
  { name: "Hindi", code: "HIN-04", type: "Theory" },
  { name: "Social Studies", code: "SST-05", type: "Theory" },
  { name: "Computer Science", code: "CS-06", type: "Theory + Practical" },
  { name: "Art & Craft", code: "ART-07", type: "Practical" },
  { name: "Physical Education", code: "PE-08", type: "Practical" },
];

export function SetupWizardModal({
  apiFetch,
  readApiResponse,
  apiBaseUrl,
  erpContext,
  uiLang = "English",
  onRefreshContext,
  onCompleted,
  onSkip,
  onOpenStaff,
}) {
  const checklist = erpContext?.checklist || {};
  const initialStep = !checklist.hasProfile
    ? 1
    : !checklist.hasBranch
      ? 2
      : (!checklist.hasSession || !checklist.hasClasses)
        ? 3
        : 4;

  const [step, setStep] = useState(initialStep);
  const [saving, setSaving] = useState(false);
  const [uploadingLogo, setUploadingLogo] = useState(false);
  const [error, setError] = useState("");

  // Step 1: School Profile
  const [school, setSchool] = useState({
    trustName: erpContext?.school?.name || "",
    registrationNumber: "",
    headOfficeEmail: erpContext?.school?.email || "",
    headOfficePhone: erpContext?.school?.phone || "",
    headOfficeAddress: erpContext?.school?.address || "",
    organizationLogo: erpContext?.school?.logoUrl || "",
    websiteUrl: erpContext?.school?.website || "",
  });

  // Step 2: Branches
  const [branches, setBranches] = useState(
    erpContext?.branches?.length
      ? erpContext.branches.map((b) => ({
          branchName: b.name || "",
          branchCode: b.code || "",
          board: b.board || "CBSE",
          principalName: b.principalName || "",
          branchAddress: "",
        }))
      : [{ branchName: "Main Campus", branchCode: "MAIN-01", board: "CBSE", principalName: "", branchAddress: "" }],
  );

  // Step 3: Academic Year & Classes
  const [session, setSession] = useState({
    sessionTitle: erpContext?.activeSession || "2025-26",
    sessionCode: "AY25-26",
    sessionStartDate: "2025-04-01",
    sessionEndDate: "2026-03-31",
  });
  const [selectedClasses, setSelectedClasses] = useState(
    erpContext?.classes?.length ? erpContext.classes : ["Grade 1", "Grade 2", "Grade 3", "Grade 4", "Grade 5"],
  );
  const [customClass, setCustomClass] = useState("");
  const [defaultSections, setDefaultSections] = useState(
    erpContext?.sections?.length ? erpContext.sections.join(", ") : "A, B, C",
  );
  const [sectionCapacity, setSectionCapacity] = useState("40");

  // Step 4: Subjects & Preferences
  const [selectedSubjects, setSelectedSubjects] = useState(
    erpContext?.subjects?.length ? erpContext.subjects : ["Mathematics", "Science", "English", "Hindi", "Social Studies"],
  );
  const [customSubject, setCustomSubject] = useState("");
  const [prefs, setPrefs] = useState({
    systemLanguage: erpContext?.systemPreferences?.language || uiLang || "English",
    currency: erpContext?.systemPreferences?.currency || "INR (₹)",
    dateFormat: erpContext?.systemPreferences?.dateFormat || "DD-MM-YYYY",
    attendanceMode: erpContext?.systemPreferences?.attendanceMode || "Daily once (Morning)",
    weeklyOffDays: erpContext?.systemPreferences?.weeklyOffDays?.length ? erpContext.systemPreferences.weeklyOffDays.join(", ") : "Sunday",
    admissionPrefix: erpContext?.systemPreferences?.admissionPrefix || "ADM-",
    feeReceiptPrefix: erpContext?.systemPreferences?.feeReceiptPrefix || "REC-",
  });

  async function saveErpRecord(moduleId, title, fields) {
    return readApiResponse(
      await apiFetch(`/api/erp/${moduleId}/records`, {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify({ title, status: "Active", fields }),
      }),
    );
  }

  async function handleLogoUpload(event) {
    const file = event.target.files?.[0];
    if (!file) return;
    setUploadingLogo(true);
    setError("");
    try {
      const formData = new FormData();
      formData.append("file", file);
      const res = await readApiResponse(await apiFetch("/api/setup/files", { method: "POST", body: formData }));
      setSchool((c) => ({ ...c, organizationLogo: res.url || "" }));
    } catch (err) {
      setError(err.message);
    } finally {
      setUploadingLogo(false);
    }
  }

  async function submitStep1(event) {
    event.preventDefault();
    if (!school.trustName.trim() || !school.headOfficeEmail.trim()) {
      setError("Please enter School Name and Email.");
      return;
    }
    setSaving(true);
    setError("");
    try {
      await saveErpRecord("setup-organization-profile", school.trustName.trim(), school);
      await onRefreshContext?.();
      setStep(2);
    } catch (err) {
      setError(err.message);
    } finally {
      setSaving(false);
    }
  }

  async function submitStep2(event) {
    event.preventDefault();
    const valid = branches.filter((b) => b.branchName.trim() && b.branchCode.trim());
    if (!valid.length) {
      setError("Add at least one Branch Name and Branch Code.");
      return;
    }
    setSaving(true);
    setError("");
    try {
      const existingCodes = new Set((erpContext?.branches || []).map((b) => b.code?.toLowerCase()));
      for (const b of valid) {
        if (existingCodes.has(b.branchCode.trim().toLowerCase())) continue;
        await saveErpRecord("setup-branch-master", b.branchName.trim(), { ...b, branchStatus: "true" });
      }
      await onRefreshContext?.();
      setStep(3);
    } catch (err) {
      setError(err.message);
    } finally {
      setSaving(false);
    }
  }

  async function submitStep3(event) {
    event.preventDefault();
    if (!session.sessionTitle.trim()) {
      setError("Please enter an Academic Year (for example 2025-26).");
      return;
    }
    if (!selectedClasses.length) {
      setError("Select or add at least one Class.");
      return;
    }
    setSaving(true);
    setError("");
    try {
      const existingSessions = new Set((erpContext?.sessions || []).map((s) => s.toLowerCase()));
      if (!existingSessions.has(session.sessionTitle.trim().toLowerCase())) {
        await saveErpRecord("setup-academic-session", session.sessionTitle.trim(), {
          ...session,
          activeSession: "true",
        });
      }
      const existingClasses = new Set((erpContext?.classes || []).map((c) => c.toLowerCase()));
      const primaryBranch = branches[0]?.branchCode
        ? `${branches[0].branchCode} (${branches[0].branchName})`
        : (erpContext?.branches?.[0]?.code || "");
      let order = 1;
      for (const cls of selectedClasses) {
        if (!existingClasses.has(cls.toLowerCase())) {
          await saveErpRecord("setup-classes-sections", cls, {
            className: cls,
            promotionOrder: String(order),
            sections: defaultSections.trim() || "A, B",
            sectionCapacity: sectionCapacity || "40",
            branch: primaryBranch,
          });
        }
        order += 1;
      }
      await onRefreshContext?.();
      setStep(4);
    } catch (err) {
      setError(err.message);
    } finally {
      setSaving(false);
    }
  }

  async function submitStep4(event) {
    event.preventDefault();
    setSaving(true);
    setError("");
    try {
      const existingSubjects = new Set((erpContext?.subjects || []).map((s) => s.toLowerCase()));
      let idx = 1;
      for (const subj of selectedSubjects) {
        if (!existingSubjects.has(subj.toLowerCase())) {
          const preset = COMMON_SUBJECTS.find((item) => item.name.toLowerCase() === subj.toLowerCase());
          await saveErpRecord("setup-subjects-streams", subj, {
            subjectName: subj,
            subjectCode: preset?.code || `SUB-${String(idx).padStart(2, "0")}`,
            subjectType: preset?.type || "Theory",
            subjectCategory: "Core",
            applicableStream: "All",
            includeInGpa: "true",
          });
        }
        idx += 1;
      }
      await saveErpRecord("setup-system-preferences", "School Defaults", prefs);
      await onRefreshContext?.();
      setStep(5);
    } catch (err) {
      setError(err.message);
    } finally {
      setSaving(false);
    }
  }

  function applyClassPreset(presetClasses) {
    setSelectedClasses((current) => Array.from(new Set([...current, ...presetClasses])));
  }

  const wizardSteps = [
    { n: 1, label: "School & Logo", icon: Sparkles },
    { n: 2, label: "Branches", icon: Building2 },
    { n: 3, label: "Year & Classes", icon: CalendarDays },
    { n: 4, label: "Subjects & Rules", icon: Settings },
    { n: 5, label: "Done!", icon: CheckCircle2 },
  ];

  return (
    <div className="modal-backdrop setup-wizard-backdrop" role="dialog" aria-modal="true" aria-label="School Setup Wizard">
      <div className="setup-wizard-card">
        <div className="setup-wizard-head">
          <div>
            <p className="eyebrow">EASY SCHOOL ONBOARDING WIZARD</p>
            <h2>{uiText(uiLang, "wizardTitle")}</h2>
            <p className="welcome-subtitle">{uiText(uiLang, "wizardSub")}</p>
          </div>
          <button type="button" className="icon-button" onClick={onSkip} aria-label="Close wizard">
            <X size={19} />
          </button>
        </div>

        <div className="wizard-stepper">
          {wizardSteps.map((ws) => {
            const Icon = ws.icon;
            const active = step === ws.n;
            const done = step > ws.n;
            return (
              <button
                key={ws.n}
                type="button"
                className={`wizard-step-chip ${active ? "wizard-step-active" : ""} ${done ? "wizard-step-done" : ""}`}
                onClick={() => ws.n < 5 && setStep(ws.n)}
              >
                <span className="wizard-step-num">{done ? <Check size={13} /> : <Icon size={13} />}</span>
                <span>{ws.n <= 4 ? `${ws.n}. ${ws.label}` : ws.label}</span>
              </button>
            );
          })}
        </div>

        {error && <div className="module-error" role="alert">{error}</div>}

        {step === 1 && (
          <form className="wizard-form" onSubmit={submitStep1}>
            <div className="erp-form-grid">
              <label>School / Organization Name *<input required value={school.trustName} onChange={(e) => setSchool({ ...school, trustName: e.target.value })} placeholder="e.g. Sunrise Public School" /></label>
              <label>Official Email *<input required type="email" value={school.headOfficeEmail} onChange={(e) => setSchool({ ...school, headOfficeEmail: e.target.value })} placeholder="office@school.edu.in" /></label>
              <label>Contact Phone<input type="tel" value={school.headOfficePhone} onChange={(e) => setSchool({ ...school, headOfficePhone: e.target.value })} placeholder="+91 98..." /></label>
              <label>Registration / Affiliation No.<input value={school.registrationNumber} onChange={(e) => setSchool({ ...school, registrationNumber: e.target.value })} placeholder="Optional" /></label>
              <label>Website URL<input type="url" value={school.websiteUrl} onChange={(e) => setSchool({ ...school, websiteUrl: e.target.value })} placeholder="https://..." /></label>
              <div className="upload-field-stack">
                <label className="setup-file-field">
                  Upload School Logo
                  <input type="file" accept="image/png,image/svg+xml,image/jpeg" onChange={handleLogoUpload} />
                  <small>{uploadingLogo ? "Uploading logo..." : school.organizationLogo ? "Logo uploaded ✓" : "PNG, JPG or SVG"}</small>
                </label>
                {school.organizationLogo?.startsWith("/api/setup/files/") && (
                  <img src={`${apiBaseUrl}${school.organizationLogo}`} alt="School logo" className="setup-logo-preview" />
                )}
              </div>
              <label className="erp-field-full">School Address<textarea value={school.headOfficeAddress} onChange={(e) => setSchool({ ...school, headOfficeAddress: e.target.value })} placeholder="Full school address..." /></label>
            </div>
            <div className="wizard-actions">
              <button type="button" className="button button-outline" onClick={onSkip}>Skip setup for now</button>
              <button type="submit" className="button button-primary" disabled={saving || uploadingLogo}>{saving ? "Saving..." : "Save & Next"} <ArrowRight size={15} /></button>
            </div>
          </form>
        )}

        {step === 2 && (
          <form className="wizard-form" onSubmit={submitStep2}>
            <p className="wizard-hint">Most single-campus schools only need 1 branch. Click <strong>+ Add another branch</strong> if you operate multiple campuses.</p>
            <div className="wizard-branch-list">
              {branches.map((branch, idx) => (
                <div className="wizard-branch-row" key={idx}>
                  <label>Branch / Campus Name *<input required value={branch.branchName} onChange={(e) => setBranches((curr) => curr.map((item, i) => i === idx ? { ...item, branchName: e.target.value } : item))} placeholder="e.g. Main Campus" /></label>
                  <label>Branch Code *<input required value={branch.branchCode} onChange={(e) => setBranches((curr) => curr.map((item, i) => i === idx ? { ...item, branchCode: e.target.value } : item))} placeholder="e.g. MAIN-01" /></label>
                  <label>Board<input value={branch.board} onChange={(e) => setBranches((curr) => curr.map((item, i) => i === idx ? { ...item, board: e.target.value } : item))} placeholder="CBSE / ICSE" /></label>
                  <label>Principal Name<input value={branch.principalName} onChange={(e) => setBranches((curr) => curr.map((item, i) => i === idx ? { ...item, principalName: e.target.value } : item))} placeholder="Optional" /></label>
                  {branches.length > 1 && (
                    <button type="button" className="icon-button danger-action" onClick={() => setBranches((curr) => curr.filter((_, i) => i !== idx))} aria-label="Remove branch"><X size={16} /></button>
                  )}
                </div>
              ))}
            </div>
            <button type="button" className="filter-button" onClick={() => setBranches((c) => [...c, { branchName: "", branchCode: `BR-0${c.length + 1}`, board: "CBSE", principalName: "", branchAddress: "" }])}>+ Add another branch</button>
            <div className="wizard-actions">
              <button type="button" className="button button-outline" onClick={() => setStep(1)}><ArrowLeft size={15} /> Back</button>
              <button type="submit" className="button button-primary" disabled={saving}>{saving ? "Saving..." : "Save & Next"} <ArrowRight size={15} /></button>
            </div>
          </form>
        )}

        {step === 3 && (
          <form className="wizard-form" onSubmit={submitStep3}>
            <div className="erp-form-grid">
              <label>Active Academic Year *<input required value={session.sessionTitle} onChange={(e) => setSession({ ...session, sessionTitle: e.target.value })} placeholder="e.g. 2025-26" /></label>
              <label>Session Start Date *<input required type="date" value={session.sessionStartDate} onChange={(e) => setSession({ ...session, sessionStartDate: e.target.value })} /></label>
              <label>Session End Date *<input required type="date" value={session.sessionEndDate} onChange={(e) => setSession({ ...session, sessionEndDate: e.target.value })} /></label>
            </div>
            <div className="wizard-presets-box">
              <strong>Quick Class Picker (1-Click Presets)</strong>
              <div className="wizard-preset-row">
                {CLASS_PRESETS.map((preset) => (
                  <button key={preset.label} type="button" className="filter-button" onClick={() => applyClassPreset(preset.classes)}>
                    + {preset.label}
                  </button>
                ))}
              </div>
              <div className="wizard-chip-pool">
                {selectedClasses.map((cls) => (
                  <span key={cls} className="wizard-tag">
                    {cls}
                    <button type="button" onClick={() => setSelectedClasses((c) => c.filter((item) => item !== cls))} aria-label={`Remove ${cls}`}>×</button>
                  </span>
                ))}
              </div>
              <div className="wizard-inline-add">
                <input
                  value={customClass}
                  onChange={(e) => setCustomClass(e.target.value)}
                  placeholder="Add custom class (e.g. Playgroup)"
                  onKeyDown={(e) => {
                    if (e.key === "Enter" && customClass.trim()) {
                      e.preventDefault();
                      setSelectedClasses((c) => Array.from(new Set([...c, customClass.trim()])));
                      setCustomClass("");
                    }
                  }}
                />
                <button
                  type="button"
                  className="button button-outline"
                  onClick={() => {
                    if (!customClass.trim()) return;
                    setSelectedClasses((c) => Array.from(new Set([...c, customClass.trim()])));
                    setCustomClass("");
                  }}
                >
                  Add class
                </button>
              </div>
            </div>
            <div className="erp-form-row-2" style={{ display: "grid", gridTemplateColumns: "1fr 1fr", gap: 12 }}>
              <label>Sections per class<input value={defaultSections} onChange={(e) => setDefaultSections(e.target.value)} placeholder="A, B, C" /></label>
              <label>Max students per section<input type="number" value={sectionCapacity} onChange={(e) => setSectionCapacity(e.target.value)} placeholder="40" /></label>
            </div>
            <div className="wizard-actions">
              <button type="button" className="button button-outline" onClick={() => setStep(2)}><ArrowLeft size={15} /> Back</button>
              <button type="submit" className="button button-primary" disabled={saving}>{saving ? "Saving..." : "Save & Next"} <ArrowRight size={15} /></button>
            </div>
          </form>
        )}

        {step === 4 && (
          <form className="wizard-form" onSubmit={submitStep4}>
            <div className="wizard-presets-box">
              <strong>Select Subjects Taught in School</strong>
              <div className="wizard-preset-row">
                {COMMON_SUBJECTS.map((subj) => {
                  const active = selectedSubjects.some((s) => s.toLowerCase() === subj.name.toLowerCase());
                  return (
                    <button
                      key={subj.name}
                      type="button"
                      className={`role-chip ${active ? "role-chip-active" : ""}`}
                      onClick={() => setSelectedSubjects((curr) => (active ? curr.filter((s) => s.toLowerCase() !== subj.name.toLowerCase()) : [...curr, subj.name]))}
                    >
                      {active ? "✓ " : "+ "}{subj.name}
                    </button>
                  );
                })}
              </div>
              <div className="wizard-inline-add">
                <input value={customSubject} onChange={(e) => setCustomSubject(e.target.value)} placeholder="Add another subject (e.g. Sanskrit)" />
                <button
                  type="button"
                  className="button button-outline"
                  onClick={() => {
                    if (!customSubject.trim()) return;
                    setSelectedSubjects((c) => Array.from(new Set([...c, customSubject.trim()])));
                    setCustomSubject("");
                  }}
                >
                  Add subject
                </button>
              </div>
            </div>
            <div className="erp-form-grid">
              <label>Preferred UI Language<select value={prefs.systemLanguage} onChange={(e) => setPrefs({ ...prefs, systemLanguage: e.target.value })}><option value="English">English</option><option value="Hindi">Hindi (हिन्दी)</option></select></label>
              <label>Weekly Off Day(s)<input value={prefs.weeklyOffDays} onChange={(e) => setPrefs({ ...prefs, weeklyOffDays: e.target.value })} placeholder="Sunday" /></label>
              <label>Admission Number Prefix<input value={prefs.admissionPrefix} onChange={(e) => setPrefs({ ...prefs, admissionPrefix: e.target.value })} placeholder="ADM-" /></label>
              <label>Fee Receipt Prefix<input value={prefs.feeReceiptPrefix} onChange={(e) => setPrefs({ ...prefs, feeReceiptPrefix: e.target.value })} placeholder="REC-" /></label>
              <label>Currency<select value={prefs.currency} onChange={(e) => setPrefs({ ...prefs, currency: e.target.value })}><option value="INR (₹)">INR (₹)</option><option value="USD ($)">USD ($)</option></select></label>
              <label>Attendance Mode<select value={prefs.attendanceMode} onChange={(e) => setPrefs({ ...prefs, attendanceMode: e.target.value })}><option value="Daily once (Morning)">Daily once (Morning)</option><option value="Period-wise">Period-wise</option></select></label>
            </div>
            <div className="wizard-actions">
              <button type="button" className="button button-outline" onClick={() => setStep(3)}><ArrowLeft size={15} /> Back</button>
              <button type="submit" className="button button-primary" disabled={saving}>{saving ? "Finishing setup..." : "Complete Setup"} <Check size={15} /></button>
            </div>
          </form>
        )}

        {step === 5 && (
          <div className="wizard-done">
            <span className="wizard-done-icon"><CheckCircle2 size={34} /></span>
            <h3>Your School Is Ready!</h3>
            <p>All dropdowns across Admissions, Timetable, Attendance, Fees, and the Mobile App will now automatically use your configured school details.</p>
            <div className="wizard-done-summary">
              <span>✓ School: <strong>{school.trustName || erpContext?.school?.name}</strong></span>
              <span>✓ Academic Year: <strong>{session.sessionTitle}</strong></span>
              <span>✓ Classes Ready: <strong>{selectedClasses.length}</strong></span>
              <span>✓ Subjects Ready: <strong>{selectedSubjects.length}</strong></span>
            </div>
            <div className="wizard-actions">
              <button type="button" className="button button-outline" onClick={onCompleted || onSkip}>Explore All Modules</button>
              <button type="button" className="button button-primary" onClick={onOpenStaff}>Next: Add Teachers & Staff <ArrowRight size={15} /></button>
            </div>
          </div>
        )}
      </div>
    </div>
  );
}
