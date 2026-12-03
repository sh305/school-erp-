import { useState } from "react";
import { Pressable, Text, TextInput, View } from "react-native";
import { apiRequest } from "./api.js";
import { uiText } from "../../src/uiLabels.js";
import { convertTrailingAsciiWordOnSpace } from "../../src/hindiTyping.js";

const CLASS_PRESETS = [
  { label: "Nursery–UKG", classes: ["Nursery", "LKG", "UKG"] },
  { label: "Grade 1–5", classes: ["Grade 1", "Grade 2", "Grade 3", "Grade 4", "Grade 5"] },
  { label: "Grade 6–10", classes: ["Grade 6", "Grade 7", "Grade 8", "Grade 9", "Grade 10"] },
  { label: "Grade 11–12", classes: ["Grade 11", "Grade 12"] },
];

const COMMON_SUBJECTS = [
  "Mathematics",
  "Science",
  "English",
  "Hindi",
  "Social Studies",
  "Computer Science",
  "Art & Craft",
  "Physical Education",
];

export function MobileSetupWizard({ erpContext, uiLang = "English", hindiTyping = false, styles, onRefreshContext, onDone, onSkip }) {
  const txt = (en, hi) => (uiLang === "Hindi" ? hi : en);
  const ph = (val) => (hindiTyping ? convertTrailingAsciiWordOnSpace(val) : val);
  const c = erpContext?.checklist || {};
  const initialStep = !c.hasProfile ? 1 : !c.hasBranch ? 2 : (!c.hasSession || !c.hasClasses) ? 3 : 4;
  const [step, setStep] = useState(initialStep);
  const [saving, setSaving] = useState(false);
  const [error, setError] = useState("");

  const [schoolName, setSchoolName] = useState(erpContext?.school?.name || "");
  const [schoolEmail, setSchoolEmail] = useState(erpContext?.school?.email || "");
  const [schoolPhone, setSchoolPhone] = useState(erpContext?.school?.phone || "");
  const [schoolAddress, setSchoolAddress] = useState(erpContext?.school?.address || "");

  const [branchName, setBranchName] = useState(erpContext?.branches?.[0]?.name || "Main Campus");
  const [branchCode, setBranchCode] = useState(erpContext?.branches?.[0]?.code || "MAIN-01");
  const [board, setBoard] = useState(erpContext?.branches?.[0]?.board || "CBSE");

  const [sessionTitle, setSessionTitle] = useState(erpContext?.activeSession || "2025-26");
  const [selectedClasses, setSelectedClasses] = useState(
    erpContext?.classes?.length ? erpContext.classes : ["Grade 1", "Grade 2", "Grade 3", "Grade 4", "Grade 5"],
  );
  const [customClass, setCustomClass] = useState("");
  const [sections, setSections] = useState(erpContext?.sections?.length ? erpContext.sections.join(", ") : "A, B, C");

  const [selectedSubjects, setSelectedSubjects] = useState(
    erpContext?.subjects?.length ? erpContext.subjects : ["Mathematics", "Science", "English", "Hindi", "Social Studies"],
  );
  const [customSubject, setCustomSubject] = useState("");
  const [language, setLanguage] = useState(erpContext?.systemPreferences?.language || uiLang || "English");
  const [weeklyOffDays, setWeeklyOffDays] = useState(
    erpContext?.systemPreferences?.weeklyOffDays?.length ? erpContext.systemPreferences.weeklyOffDays.join(", ") : "Sunday",
  );
  const [admissionPrefix, setAdmissionPrefix] = useState(erpContext?.systemPreferences?.admissionPrefix || "ADM-");
  const [feeReceiptPrefix, setFeeReceiptPrefix] = useState(erpContext?.systemPreferences?.feeReceiptPrefix || "REC-");

  async function saveRecord(moduleId, title, fields) {
    return apiRequest(`/api/erp/${moduleId}/records`, {
      method: "POST",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify({ title, status: "Active", fields }),
    });
  }

  async function handleStep1() {
    if (!schoolName.trim() || !schoolEmail.trim()) {
      setError("Please enter School Name and Official Email.");
      return;
    }
    setSaving(true);
    setError("");
    try {
      await saveRecord("setup-organization-profile", schoolName.trim(), {
        trustName: schoolName.trim(),
        headOfficeEmail: schoolEmail.trim(),
        headOfficePhone: schoolPhone.trim(),
        headOfficeAddress: schoolAddress.trim(),
      });
      await onRefreshContext?.();
      setStep(2);
    } catch (err) {
      setError(err.message);
    } finally {
      setSaving(false);
    }
  }

  async function handleStep2() {
    if (!branchName.trim() || !branchCode.trim()) {
      setError("Please enter Branch Name and Branch Code.");
      return;
    }
    setSaving(true);
    setError("");
    try {
      const existing = new Set((erpContext?.branches || []).map((b) => b.code?.toLowerCase()));
      if (!existing.has(branchCode.trim().toLowerCase())) {
        await saveRecord("setup-branch-master", branchName.trim(), {
          branchName: branchName.trim(),
          branchCode: branchCode.trim().toUpperCase(),
          board: board.trim() || "CBSE",
          branchStatus: "true",
        });
      }
      await onRefreshContext?.();
      setStep(3);
    } catch (err) {
      setError(err.message);
    } finally {
      setSaving(false);
    }
  }

  async function handleStep3() {
    if (!sessionTitle.trim() || !selectedClasses.length) {
      setError("Enter Academic Year and select at least one Class.");
      return;
    }
    setSaving(true);
    setError("");
    try {
      const existingSessions = new Set((erpContext?.sessions || []).map((s) => s.toLowerCase()));
      if (!existingSessions.has(sessionTitle.trim().toLowerCase())) {
        await saveRecord("setup-academic-session", sessionTitle.trim(), {
          sessionTitle: sessionTitle.trim(),
          sessionCode: `AY-${sessionTitle.trim()}`,
          sessionStartDate: "2025-04-01",
          sessionEndDate: "2026-03-31",
          activeSession: "true",
        });
      }
      const existingClasses = new Set((erpContext?.classes || []).map((cls) => cls.toLowerCase()));
      let order = 1;
      for (const cls of selectedClasses) {
        if (!existingClasses.has(cls.toLowerCase())) {
          await saveRecord("setup-classes-sections", cls, {
            className: cls,
            promotionOrder: String(order),
            sections: sections.trim() || "A, B",
            sectionCapacity: "40",
            branch: `${branchCode.trim().toUpperCase()} (${branchName.trim()})`,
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

  async function handleStep4() {
    setSaving(true);
    setError("");
    try {
      const existingSubjects = new Set((erpContext?.subjects || []).map((s) => s.toLowerCase()));
      let idx = 1;
      for (const subj of selectedSubjects) {
        if (!existingSubjects.has(subj.toLowerCase())) {
          await saveRecord("setup-subjects-streams", subj, {
            subjectName: subj,
            subjectCode: `SUB-${String(idx).padStart(2, "0")}`,
            subjectType: "Theory",
            subjectCategory: "Core",
            applicableStream: "All",
            includeInGpa: "true",
          });
        }
        idx += 1;
      }
      await saveRecord("setup-system-preferences", "School Defaults", {
        systemLanguage: language,
        weeklyOffDays: weeklyOffDays.trim() || "Sunday",
        admissionPrefix: admissionPrefix.trim() || "ADM-",
        feeReceiptPrefix: feeReceiptPrefix.trim() || "REC-",
        currency: "INR (₹)",
        dateFormat: "DD-MM-YYYY",
        attendanceMode: "Daily once (Morning)",
      });
      await onRefreshContext?.();
      setStep(5);
    } catch (err) {
      setError(err.message);
    } finally {
      setSaving(false);
    }
  }

  return (
    <View>
      <View style={styles.wizardHeaderRow}>
        <View style={{ flex: 1 }}>
          <Text style={styles.eyebrow}>4-STEP SETUP WIZARD · STEP {Math.min(step, 4)} OF 4</Text>
          <Text style={styles.pageTitle}>{uiText(uiLang, "wizardTitle")}</Text>
          <Text style={styles.bodyText}>{uiText(uiLang, "wizardSub")}</Text>
        </View>
        <Pressable onPress={onSkip} style={styles.headerAction}>
          <Text style={styles.headerActionText}>Skip</Text>
        </Pressable>
      </View>

      <View style={styles.optionWrap}>
        {[
          [1, txt("1. School", "1. स्कूल")],
          [2, txt("2. Branch", "2. शाखा")],
          [3, txt("3. Classes", "3. कक्षाएँ")],
          [4, txt("4. Subjects", "4. विषय")],
          [5, txt("Done", "पूर्ण")],
        ].map(([n, label]) => (
          <Pressable
            key={n}
            onPress={() => n < 5 && setStep(n)}
            style={[styles.optionChip, step === n && styles.optionChipActive]}
          >
            <Text style={[styles.optionText, step === n && styles.optionTextActive]}>
              {step > n ? `✓ ${label}` : label}
            </Text>
          </Pressable>
        ))}
      </View>

      {!!error && <Text style={styles.errorText}>{error}</Text>}

      {step === 1 && (
        <View style={styles.panel}>
          <Text style={styles.sectionTitle}>{txt("Step 1 · School Details", "चरण 1 · स्कूल विवरण")}</Text>
          <Text style={styles.inputLabel}>{txt("School / Trust Name *", "स्कूल / संस्था का नाम *")}</Text>
          <TextInput style={styles.input} value={schoolName} onChangeText={(v) => setSchoolName(ph(v))} placeholder={txt("e.g. Sunrise Public School", "उदा. सनराइज पब्लिक स्कूल")} />
          <Text style={styles.inputLabel}>{txt("Official Email *", "आधिकारिक ईमेल *")}</Text>
          <TextInput style={styles.input} value={schoolEmail} onChangeText={setSchoolEmail} autoCapitalize="none" keyboardType="email-address" placeholder="office@school.edu.in" />
          <Text style={styles.inputLabel}>{txt("Contact Phone", "संपर्क फ़ोन")}</Text>
          <TextInput style={styles.input} value={schoolPhone} onChangeText={setSchoolPhone} keyboardType="phone-pad" placeholder="+91 98..." />
          <Text style={styles.inputLabel}>{txt("School Address", "स्कूल का पता")}</Text>
          <TextInput style={[styles.input, styles.multilineInput]} multiline value={schoolAddress} onChangeText={(v) => setSchoolAddress(ph(v))} placeholder={txt("Campus address...", "स्कूल का पता लिखें...")} />
          <Pressable disabled={saving} onPress={handleStep1} style={[styles.primaryButton, saving && styles.buttonDisabled]}>
            <Text style={styles.primaryButtonText}>{saving ? txt("Saving…", "सेव हो रहा है…") : txt("Save & Next  ›", "सेव करें व आगे बढ़ें  ›")}</Text>
          </Pressable>
        </View>
      )}

      {step === 2 && (
        <View style={styles.panel}>
          <Text style={styles.sectionTitle}>{txt("Step 2 · Main Campus / Branch", "चरण 2 · मुख्य शाखा / कैंपस")}</Text>
          <Text style={styles.inputLabel}>{txt("Branch / Campus Name *", "शाखा का नाम *")}</Text>
          <TextInput style={styles.input} value={branchName} onChangeText={(v) => setBranchName(ph(v))} placeholder={txt("Main Campus", "मुख्य कैंपस")} />
          <Text style={styles.inputLabel}>{txt("Branch Code *", "शाखा कोड *")}</Text>
          <TextInput style={styles.input} value={branchCode} onChangeText={setBranchCode} autoCapitalize="characters" placeholder="MAIN-01" />
          <Text style={styles.inputLabel}>{txt("Education Board", "शिक्षा बोर्ड")}</Text>
          <TextInput style={styles.input} value={board} onChangeText={setBoard} placeholder="CBSE / ICSE / State Board" />
          <View style={styles.buttonRow}>
            <Pressable onPress={() => setStep(1)} style={styles.secondaryButton}><Text style={styles.secondaryButtonText}>{txt("‹ Back", "‹ पीछे")}</Text></Pressable>
            <Pressable disabled={saving} onPress={handleStep2} style={[styles.primaryButton, { flex: 1 }, saving && styles.buttonDisabled]}>
              <Text style={styles.primaryButtonText}>{saving ? txt("Saving…", "सेव हो रहा है…") : txt("Save & Next  ›", "सेव करें व आगे बढ़ें  ›")}</Text>
            </Pressable>
          </View>
        </View>
      )}

      {step === 3 && (
        <View style={styles.panel}>
          <Text style={styles.sectionTitle}>{txt("Step 3 · Academic Year & Classes", "चरण 3 · शैक्षणिक वर्ष व कक्षाएँ")}</Text>
          <Text style={styles.inputLabel}>{txt("Active Academic Year *", "सक्रिय शैक्षणिक वर्ष *")}</Text>
          <TextInput style={styles.input} value={sessionTitle} onChangeText={setSessionTitle} placeholder="2025-26" />
          <Text style={styles.inputLabel}>{txt("Quick Class Presets (Tap to add)", "त्वरित कक्षा चयन (टैप करें)")}</Text>
          <View style={styles.optionWrap}>
            {CLASS_PRESETS.map((preset) => (
              <Pressable
                key={preset.label}
                onPress={() => setSelectedClasses((curr) => Array.from(new Set([...curr, ...preset.classes])))}
                style={styles.optionChip}
              >
                <Text style={styles.optionText}>+ {preset.label}</Text>
              </Pressable>
            ))}
          </View>
          <Text style={styles.inputLabel}>{txt("Selected Classes (Tap to remove)", "चुनी हुई कक्षाएँ (हटाने के लिए टैप करें)")}</Text>
          <View style={styles.optionWrap}>
            {selectedClasses.map((cls) => (
              <Pressable key={cls} onPress={() => setSelectedClasses((curr) => curr.filter((x) => x !== cls))} style={[styles.optionChip, styles.optionChipActive]}>
                <Text style={[styles.optionText, styles.optionTextActive]}>{cls} ×</Text>
              </Pressable>
            ))}
          </View>
          <View style={styles.buttonRow}>
            <TextInput style={[styles.input, { flex: 1, marginBottom: 0 }]} value={customClass} onChangeText={(v) => setCustomClass(ph(v))} placeholder={txt("Custom class (e.g. Playgroup)", "कस्टम कक्षा लिखें")} />
            <Pressable
              onPress={() => {
                if (!customClass.trim()) return;
                setSelectedClasses((curr) => Array.from(new Set([...curr, customClass.trim()])));
                setCustomClass("");
              }}
              style={styles.secondaryButton}
            >
              <Text style={styles.secondaryButtonText}>{txt("Add", "जोड़ें")}</Text>
            </Pressable>
          </View>
          <Text style={styles.inputLabel}>{txt("Sections per class", "प्रति कक्षा सेक्शन")}</Text>
          <TextInput style={styles.input} value={sections} onChangeText={setSections} placeholder="A, B, C" />
          <View style={styles.buttonRow}>
            <Pressable onPress={() => setStep(2)} style={styles.secondaryButton}><Text style={styles.secondaryButtonText}>{txt("‹ Back", "‹ पीछे")}</Text></Pressable>
            <Pressable disabled={saving} onPress={handleStep3} style={[styles.primaryButton, { flex: 1 }, saving && styles.buttonDisabled]}>
              <Text style={styles.primaryButtonText}>{saving ? txt("Saving…", "सेव हो रहा है…") : txt("Save & Next  ›", "सेव करें व आगे बढ़ें  ›")}</Text>
            </Pressable>
          </View>
        </View>
      )}

      {step === 4 && (
        <View style={styles.panel}>
          <Text style={styles.sectionTitle}>{txt("Step 4 · Subjects & School Rules", "चरण 4 · विषय व स्कूल नियम")}</Text>
          <Text style={styles.inputLabel}>{txt("Tap subjects to include", "शामिल करने के लिए विषय चुनें")}</Text>
          <View style={styles.optionWrap}>
            {COMMON_SUBJECTS.map((subj) => {
              const active = selectedSubjects.some((s) => s.toLowerCase() === subj.toLowerCase());
              return (
                <Pressable
                  key={subj}
                  onPress={() => setSelectedSubjects((curr) => (active ? curr.filter((x) => x.toLowerCase() !== subj.toLowerCase()) : [...curr, subj]))}
                  style={[styles.optionChip, active && styles.optionChipActive]}
                >
                  <Text style={[styles.optionText, active && styles.optionTextActive]}>{active ? `✓ ${subj}` : `+ ${subj}`}</Text>
                </Pressable>
              );
            })}
          </View>
          <View style={styles.buttonRow}>
            <TextInput style={[styles.input, { flex: 1, marginBottom: 0 }]} value={customSubject} onChangeText={(v) => setCustomSubject(ph(v))} placeholder={txt("Add custom subject", "अन्य विषय जोड़ें")} />
            <Pressable
              onPress={() => {
                if (!customSubject.trim()) return;
                setSelectedSubjects((curr) => Array.from(new Set([...curr, customSubject.trim()])));
                setCustomSubject("");
              }}
              style={styles.secondaryButton}
            >
              <Text style={styles.secondaryButtonText}>{txt("Add", "जोड़ें")}</Text>
            </Pressable>
          </View>
          <Text style={styles.inputLabel}>{txt("Default Language", "डिफ़ॉल्ट भाषा")}</Text>
          <View style={styles.optionWrap}>
            {["English", "Hindi"].map((langOpt) => (
              <Pressable key={langOpt} onPress={() => setLanguage(langOpt)} style={[styles.optionChip, language === langOpt && styles.optionChipActive]}>
                <Text style={[styles.optionText, language === langOpt && styles.optionTextActive]}>{langOpt}</Text>
              </Pressable>
            ))}
          </View>
          <Text style={styles.inputLabel}>{txt("Weekly Off Day", "साप्ताहिक अवकाश दिन")}</Text>
          <TextInput style={styles.input} value={weeklyOffDays} onChangeText={setWeeklyOffDays} placeholder="Sunday" />
          <Text style={styles.inputLabel}>{txt("Admission Prefix / Fee Receipt Prefix", "प्रवेश प्रीफ़िक्स / रसीद प्रीफ़िक्स")}</Text>
          <View style={styles.buttonRow}>
            <TextInput style={[styles.input, { flex: 1 }]} value={admissionPrefix} onChangeText={setAdmissionPrefix} placeholder="ADM-" />
            <TextInput style={[styles.input, { flex: 1 }]} value={feeReceiptPrefix} onChangeText={setFeeReceiptPrefix} placeholder="REC-" />
          </View>
          <View style={styles.buttonRow}>
            <Pressable onPress={() => setStep(3)} style={styles.secondaryButton}><Text style={styles.secondaryButtonText}>{txt("‹ Back", "‹ पीछे")}</Text></Pressable>
            <Pressable disabled={saving} onPress={handleStep4} style={[styles.primaryButton, { flex: 1 }, saving && styles.buttonDisabled]}>
              <Text style={styles.primaryButtonText}>{saving ? txt("Finishing…", "पूरा हो रहा है…") : txt("Complete Setup ✓", "सेटअप पूरा करें ✓")}</Text>
            </Pressable>
          </View>
        </View>
      )}

      {step === 5 && (
        <View style={styles.panel}>
          <Text style={styles.pageTitle}>{txt("Your School Is Ready!", "आपका स्कूल तैयार है!")}</Text>
          <Text style={styles.bodyText}>
            {txt(
              `School Profile, ${branchName}, Academic Year ${sessionTitle}, ${selectedClasses.length} Classes and ${selectedSubjects.length} Subjects are now configured for both Web & Mobile!`,
              `स्कूल प्रोफ़ाइल, ${branchName}, शैक्षणिक वर्ष ${sessionTitle}, ${selectedClasses.length} कक्षाएँ व ${selectedSubjects.length} विषय अब वेब और मोबाइल दोनों के लिए तैयार हैं!`,
            )}
          </Text>
          <Pressable onPress={onDone} style={styles.primaryButton}>
            <Text style={styles.primaryButtonText}>{txt("Open School Modules", "स्कूल मॉड्यूल खोलें")}</Text>
          </Pressable>
        </View>
      )}
    </View>
  );
}
