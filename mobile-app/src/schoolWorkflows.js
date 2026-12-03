import { useEffect, useMemo, useRef, useState } from "react";
import {
  Alert,
  Image,
  Modal,
  Platform,
  Pressable,
  ScrollView,
  Share,
  Text,
  TextInput,
  View,
} from "react-native";
import { CameraView, useCameraPermissions } from "expo-camera";
import * as DocumentPicker from "expo-document-picker";
import * as FileSystem from "expo-file-system/legacy";
import * as Location from "expo-location";
import * as Sharing from "expo-sharing";
import { WebView } from "react-native-webview";
import { apiRequest, API_BASE_URL, getApiAccessToken } from "./api.js";
import { tr } from "../../src/uiLabels.js";
import { convertTrailingAsciiWordOnSpace } from "../../src/hindiTyping.js";
import styles from "../styles.js";

const startCoordinates = { latitude: 28.6139, longitude: 77.209 };

export function HrmsScreen({ page, perms, uiLang = "English", hindiTyping = false, onBack }) {
  const props = { onBack, perms, uiLang, hindiTyping };
  if (page.id === "hrms-staff-create") return <StaffCreateScreen {...props} />;
  if (page.id === "hrms-geofence") return <GeofenceScreen {...props} />;
  if (page.id === "hrms-attendance-policy") return <LatePolicyScreen {...props} />;
  if (page.id === "hrms-profile-approvals") return <ProfileApprovalsScreen {...props} />;
  if (page.id === "hrms-attendance-report" || page.id === "hrms-attendance-history") return <AttendanceReportScreen {...props} />;
  if (page.id === "hrms-leave-approvals") return <LeaveApprovalsScreen {...props} />;
  if (page.id === "hrms-payroll") return <PayrollScreen {...props} />;
  if (page.id === "hrms-notifications") return <NotificationsScreen {...props} />;
  return <WorkflowPage title={tr(uiLang, page.label)} onBack={onBack}><Text style={styles.bodyText}>This HRMS page is not configured.</Text></WorkflowPage>;
}

export function MobileModuleDashboard({ moduleId, uiLang = "English", onNavigatePage }) {
  const [stats, setStats] = useState(null);
  const [hrmsDash, setHrmsDash] = useState(null);
  const [selectedCard, setSelectedCard] = useState("punched");
  const isHrms = moduleId === "hrms";

  useEffect(() => {
    let active = true;
    apiRequest(`/api/erp/module-dashboard/${moduleId}`)
      .then((data) => { if (active) setStats(data); })
      .catch(() => {});
    if (isHrms) {
      apiRequest("/api/hrms/dashboard")
        .then((data) => { if (active) setHrmsDash(data); })
        .catch(() => {});
    } else {
      setHrmsDash(null);
    }
    return () => { active = false; };
  }, [moduleId, isHrms]);

  if (isHrms && hrmsDash) {
    const cards = [
      { key: "punched", label: uiLang === "Hindi" ? "पंच किया" : "Punched", value: hrmsDash.punchedCount },
      { key: "present", label: tr(uiLang, "Present"), value: hrmsDash.presentCount },
      { key: "absent", label: tr(uiLang, "Absent"), value: hrmsDash.absentCount },
      { key: "late", label: tr(uiLang, "Late"), value: hrmsDash.lateCount },
    ];
    const rows = selectedCard === "absent"
      ? hrmsDash.absentEmployees
      : (selectedCard === "late" ? hrmsDash.lateEmployees : hrmsDash.punchedEmployees);

    return (
      <View style={styles.panel}>
        {hrmsDash.pendingApprovalsCount > 0 && (
          <Pressable
            onPress={() => onNavigatePage?.({ id: "hrms-profile-approvals", label: "Verify teachers" })}
            style={styles.noticeCard}
          >
            <Text style={styles.noticeTitle}>
              {hrmsDash.pendingApprovalsCount} teacher{hrmsDash.pendingApprovalsCount === 1 ? "" : "s"} waiting for approval
            </Text>
            <Text style={styles.noticeBody}>Tap to open Verify teachers and approve profiles.</Text>
          </Pressable>
        )}
        <Text style={styles.eyebrow}>TODAY ({hrmsDash.date}) · TAP A CARD</Text>
        <View style={styles.dashStatGrid}>
          {cards.map((card) => (
            <Pressable
              key={card.key}
              onPress={() => setSelectedCard(card.key)}
              style={[styles.dashStatCard, selectedCard === card.key && styles.dashStatCardActive]}
            >
              <Text style={styles.cardDetail}>{card.label}</Text>
              <Text style={styles.dashStatValue}>{card.value}</Text>
            </Pressable>
          ))}
        </View>
        <Text style={styles.subGroupTitle}>
          {selectedCard === "absent"
            ? `Absent today (${rows.length})`
            : selectedCard === "late"
              ? `Late arrivals today (${rows.length})`
              : `Punched today (${rows.length})`}
        </Text>
        {rows.length === 0 ? (
          <Text style={styles.cardDetail}>No staff records in this category today.</Text>
        ) : rows.slice(0, 8).map((row) => (
          <View key={row.id || row.accountId} style={styles.dashDetailRow}>
            <Text style={styles.recordTitle}>{row.teacherName || row.displayName}</Text>
            <Text style={styles.cardDetail}>
              {selectedCard === "absent"
                ? `${row.role || "Staff"} · Not punched yet`
                : `In ${formatTime(row.checkInAt)}${row.checkOutAt ? ` · Out ${formatTime(row.checkOutAt)}` : ""}${row.lateMinutes > 0 ? ` · ${row.lateMinutes}m late` : " · On time"}`}
            </Text>
          </View>
        ))}
      </View>
    );
  }

  if (!stats) return null;
  const series = stats.series || [];
  const maxVal = Math.max(1, ...series.map((item) => item.count));

  return (
    <View style={styles.panel}>
      <Text style={styles.eyebrow}>{uiLang === "Hindi" ? "मॉड्यूल सारांश" : "MODULE OVERVIEW"}</Text>
      <View style={styles.dashStatGrid}>
        <View style={styles.dashStatCard}><Text style={styles.cardDetail}>{tr(uiLang, "Total records")}</Text><Text style={styles.dashStatValue}>{stats.totalRecords}</Text></View>
        <View style={styles.dashStatCard}><Text style={styles.cardDetail}>{tr(uiLang, "Active")}</Text><Text style={styles.dashStatValue}>{stats.activeCount}</Text></View>
      </View>
      {series.slice(0, 5).map((item) => (
        <View key={item.label} style={styles.mobileBarRow}>
          <Text style={styles.mobileBarLabel} numberOfLines={1}>{tr(uiLang, item.label)}</Text>
          <View style={styles.mobileBarTrack}>
            <View style={[styles.mobileBarFill, { width: `${item.count > 0 ? Math.max(8, Math.round((item.count / maxVal) * 100)) : 2}%` }]} />
          </View>
          <Text style={styles.mobileBarCount}>{item.count}</Text>
        </View>
      ))}
    </View>
  );
}

const MOBILE_ID_PROOF_TYPES = ["Aadhar Card", "PAN Card", "Voter ID", "Driving Licence"];
const MOBILE_GENDERS = ["Male", "Female", "Other"];

const MOBILE_STAFF_ROLES = ["Principal", "Teacher", "Accountant", "Librarian", "Student", "HRMS", "LMS", "Transport"];

function isPdfMimeOrName(mimeOrName = "") {
  return mimeOrName === "application/pdf" || /\.pdf$/i.test(mimeOrName);
}

async function openOrShareDocument(fileId, setError) {
  try {
    const file = await FileSystem.downloadAsync(
      `${API_BASE_URL}/api/hrms/profile-files/${fileId}`,
      `${FileSystem.cacheDirectory}school-doc-${fileId}`,
      { headers: { Authorization: `Bearer ${getApiAccessToken()}` } },
    );
    if (await Sharing.isAvailableAsync()) await Sharing.shareAsync(file.uri);
    else setError?.("This device does not support opening the downloaded document.");
  } catch (requestError) {
    setError?.(requestError.message);
  }
}

function MobileImageModal({ preview, onClose, onOpenPdf }) {
  return (
    <Modal visible={Boolean(preview)} transparent animationType="fade" onRequestClose={onClose}>
      <Pressable style={styles.modalBackdrop} onPress={onClose}>
        <Pressable style={styles.modalCard} onPress={() => {}}>
          <View style={styles.modalHeaderRow}>
            <Text style={styles.cardTitle} numberOfLines={1}>{preview?.title || "Document preview"}</Text>
            <Pressable onPress={onClose}><Text style={styles.actionChipText}>Close</Text></Pressable>
          </View>
          {preview?.isPdf ? (
            <View style={{ paddingVertical: 16, gap: 10 }}>
              <Text style={styles.bodyText}>PDF document ready to view.</Text>
              {preview.fileId ? <PrimaryButton label="Open / Share PDF" onPress={() => onOpenPdf?.(preview.fileId)} /> : null}
            </View>
          ) : preview?.uri ? (
            <Image
              source={preview.headers ? { uri: preview.uri, headers: preview.headers } : { uri: preview.uri }}
              resizeMode="contain"
              style={styles.modalFullImage}
            />
          ) : null}
        </Pressable>
      </Pressable>
    </Modal>
  );
}

function MobilePasswordModal({ modal, onClose }) {
  const [copied, setCopied] = useState(false);

  useEffect(() => {
    setCopied(false);
  }, [modal?.accountId]);

  async function copyOrSharePassword() {
    if (!modal?.password) return;
    if (typeof navigator !== "undefined" && navigator.clipboard?.writeText) {
      try {
        await navigator.clipboard.writeText(modal.password);
        setCopied(true);
        return;
      } catch {
        // Fallback to Share sheet
      }
    }
    try {
      await Share.share({ message: modal.password });
    } catch {
      // User can also long-press the selectable text box
    }
  }

  return (
    <Modal visible={Boolean(modal)} transparent animationType="fade" onRequestClose={onClose}>
      <Pressable style={styles.modalBackdrop} onPress={onClose}>
        <Pressable style={styles.modalCard} onPress={() => {}}>
          <Text style={styles.cardTitle}>Password of {modal?.username}</Text>
          <View style={styles.passwordBoxRow}>
            <View style={styles.passwordValueBox}>
              <Text selectable style={styles.passwordValueText}>{modal?.password}</Text>
            </View>
            <Pressable style={styles.actionChip} onPress={copyOrSharePassword}>
              <Text style={styles.actionChipText}>{copied ? "Copied" : "Copy"}</Text>
            </Pressable>
          </View>
          <Text style={styles.cardDetail}>
            This view is recorded. The password is hidden again after {modal?.secondsLeft ?? 30} seconds.
          </Text>
          <View style={[styles.buttonRow, { justifyContent: "flex-end", marginTop: 12 }]}>
            <Pressable onPress={onClose}><Text style={styles.actionChipText}>Close</Text></Pressable>
          </View>
        </Pressable>
      </Pressable>
    </Modal>
  );
}

function RemoteFileThumb({ fileId, caption, title, onPreview }) {
  const [isPdf, setIsPdf] = useState(false);
  const authHeaders = useMemo(() => ({ Authorization: `Bearer ${getApiAccessToken()}` }), []);
  const uri = `${API_BASE_URL}/api/hrms/profile-files/${fileId}`;

  useEffect(() => {
    let active = true;
    fetch(uri, { headers: authHeaders })
      .then((res) => {
        if (!active) return;
        const ct = res.headers.get("content-type") || "";
        setIsPdf(ct.toLowerCase().includes("pdf"));
      })
      .catch(() => {});
    return () => { active = false; };
  }, [uri]);

  return (
    <Pressable
      style={styles.thumbCard}
      onPress={() => onPreview?.({ uri, headers: authHeaders, fileId, isPdf, title })}
    >
      {isPdf ? (
        <View style={styles.pdfThumbBox}><Text style={styles.pdfThumbLabel}>PDF</Text></View>
      ) : (
        <Image source={{ uri, headers: authHeaders }} style={styles.thumbImage} />
      )}
      <Text style={styles.thumbCaption}>{isPdf ? "Tap: PDF" : caption}</Text>
    </Pressable>
  );
}

function MobileProfileForm({
  values,
  setValues,
  proof,
  onPickProof,
  photoAsset,
  onPickPhotoFile,
  onOpenCamera,
  includeCredentials = false,
  branches = [],
  erpContext = null,
  isEditing = false,
  existingPhotoFileId = "",
  existingIdProofFileId = "",
  onPreviewMedia,
  uiLang = "English",
  hindiTyping = false,
}) {
  const localProofIsPdf = proof ? isPdfMimeOrName(proof.mimeType || proof.name) : false;
  const ph = (val) => (hindiTyping ? convertTrailingAsciiWordOnSpace(val) : val);

  return (
    <>
      <InputField label={tr(uiLang, "Name")} value={values.name} onChangeText={(text) => setValues((c) => ({ ...c, name: ph(text) }))} />
      <InputField label={tr(uiLang, "Father name")} value={values.fatherName} onChangeText={(text) => setValues((c) => ({ ...c, fatherName: ph(text) }))} />
      <InputField label={tr(uiLang, "Mother name")} value={values.motherName} onChangeText={(text) => setValues((c) => ({ ...c, motherName: ph(text) }))} />
      <Text style={styles.inputLabel}>{tr(uiLang, "Gender")}</Text>
      <View style={styles.optionWrap}>
        {MOBILE_GENDERS.map((g) => (
          <Choice key={g} label={tr(uiLang, g)} active={values.gender === g} onPress={() => setValues((c) => ({ ...c, gender: g }))} />
        ))}
      </View>
      <InputField label={tr(uiLang, "Address")} value={values.address} onChangeText={(text) => setValues((c) => ({ ...c, address: ph(text) }))} multiline />
      <InputField label={tr(uiLang, "Email ID")} value={values.email} onChangeText={(text) => setValues((c) => ({ ...c, email: text }))} autoCapitalize="none" />
      {includeCredentials && (
        <>
          <InputField label="Username (Login ID)" value={values.username} onChangeText={(text) => setValues((c) => ({ ...c, username: text }))} autoCapitalize="none" />
          <InputField
            label={isEditing ? "Password (leave blank to keep existing, or 12+ chars)" : "Password (12+ chars, letters & numbers)"}
            value={values.password}
            onChangeText={(text) => setValues((c) => ({ ...c, password: text }))}
            secureTextEntry
            autoCapitalize="none"
          />
          <Text style={styles.inputLabel}>Role</Text>
          <View style={styles.optionWrap}>
            {MOBILE_STAFF_ROLES.map((r) => (
              <Choice key={r} label={r} active={values.role === r} onPress={() => setValues((c) => ({ ...c, role: r }))} />
            ))}
          </View>
          {branches.length > 0 && (
            <>
              <Text style={styles.inputLabel}>Branch / Campus</Text>
              <View style={styles.optionWrap}>
                <Choice label="All branches" active={!values.branchCode || values.branchCode === "ALL"} onPress={() => setValues((c) => ({ ...c, branchCode: "ALL" }))} />
                {branches.map((branch) => {
                  const code = (branch.code || branch.name).trim();
                  return (
                    <Choice
                      key={code}
                      label={branch.code ? `${branch.code} · ${branch.name}` : branch.name}
                      active={values.branchCode === code}
                      onPress={() => setValues((c) => ({ ...c, branchCode: code }))}
                    />
                  );
                })}
              </View>
            </>
          )}
          {values.role === "Student" && (
            <>
              <InputField label="Grade / Class" value={values.grade} onChangeText={(text) => setValues((c) => ({ ...c, grade: text }))} />
              {!!erpContext?.classes?.length && (
                <View style={styles.optionWrap}>
                  {erpContext.classes.map((cls) => (
                    <Choice key={cls} label={cls} active={values.grade === cls} onPress={() => setValues((c) => ({ ...c, grade: cls }))} />
                  ))}
                </View>
              )}
              <InputField label="Section" value={values.section} onChangeText={(text) => setValues((c) => ({ ...c, section: text }))} />
              {!!(values.grade && erpContext?.classSections?.[values.grade]?.length ? erpContext.classSections[values.grade] : erpContext?.sections)?.length && (
                <View style={styles.optionWrap}>
                  {(values.grade && erpContext?.classSections?.[values.grade]?.length ? erpContext.classSections[values.grade] : erpContext.sections).map((sec) => (
                    <Choice key={sec} label={sec} active={values.section === sec} onPress={() => setValues((c) => ({ ...c, section: sec }))} />
                  ))}
                </View>
              )}
            </>
          )}
        </>
      )}
      <Text style={styles.inputLabel}>Select ID Proof</Text>
      <View style={styles.optionWrap}>
        {MOBILE_ID_PROOF_TYPES.map((type) => (
          <Choice
            key={type}
            label={type}
            active={values.idProofType === type}
            onPress={() => setValues((c) => ({ ...c, idProofType: type, idProofNumber: "" }))}
          />
        ))}
      </View>
      {!!values.idProofType && (
        <InputField
          label={`Enter ${values.idProofType} number`}
          value={values.idProofNumber}
          onChangeText={(text) => setValues((c) => ({ ...c, idProofNumber: text }))}
        />
      )}
      <View style={styles.buttonRow}>
        <SecondaryButton label={proof?.name ? `ID Proof: ${proof.name}` : "Upload ID Proof"} onPress={onPickProof} />
      </View>
      <Text style={styles.cardDetail}>{proof ? `ID Proof selected: ${proof.name}` : isEditing && existingIdProofFileId ? "Using existing ID proof (tap to replace)" : "ID Proof: image or PDF"}</Text>
      {proof && localProofIsPdf ? (
        <View style={[styles.thumbCard, { alignSelf: "flex-start", marginTop: 6 }]}>
          <View style={styles.pdfThumbBox}><Text style={styles.pdfThumbLabel}>PDF</Text></View>
          <Text style={styles.thumbCaption}>{proof.name}</Text>
        </View>
      ) : proof && proof.uri ? (
        <Pressable
          style={[styles.thumbCard, { alignSelf: "flex-start", marginTop: 6 }]}
          onPress={() => onPreviewMedia?.({ uri: proof.uri, title: proof.name || "Uploaded ID Proof", isPdf: false })}
        >
          <Image source={{ uri: proof.uri }} style={styles.thumbImage} />
          <Text style={styles.thumbCaption}>Tap to view full image</Text>
        </Pressable>
      ) : !proof && isEditing && existingIdProofFileId ? (
        <View style={{ alignSelf: "flex-start", marginTop: 6 }}>
          <RemoteFileThumb fileId={existingIdProofFileId} caption="Tap to view full image" title="Saved ID Proof" onPreview={onPreviewMedia} />
        </View>
      ) : null}

      <View style={[styles.buttonRow, { marginTop: 10 }]}>
        <SecondaryButton label={photoAsset ? "Change pic (gallery)" : "Upload Pic"} onPress={onPickPhotoFile} />
        <SecondaryButton label="Take pic (camera)" onPress={onOpenCamera} />
      </View>
      <Text style={styles.cardDetail}>{photoAsset?.name ? `Photo selected: ${photoAsset.name}` : isEditing && existingPhotoFileId ? "Using existing photo (tap to replace)" : "Photo: JPEG or PNG"}</Text>
      {photoAsset?.uri ? (
        <Pressable
          style={[styles.thumbCard, { alignSelf: "flex-start", marginTop: 6 }]}
          onPress={() => onPreviewMedia?.({ uri: photoAsset.uri, title: photoAsset.name || "Uploaded Photo", isPdf: false })}
        >
          <Image source={{ uri: photoAsset.uri }} style={styles.thumbImage} />
          <Text style={styles.thumbCaption}>Tap to view full image</Text>
        </Pressable>
      ) : isEditing && existingPhotoFileId ? (
        <View style={{ alignSelf: "flex-start", marginTop: 6 }}>
          <RemoteFileThumb fileId={existingPhotoFileId} caption="Tap to view full image" title="Saved Photo" onPreview={onPreviewMedia} />
        </View>
      ) : null}
    </>
  );
}

export function StaffCreateScreen({ mode = "staff", perms, uiLang = "English", hindiTyping = false, onBack }) {
  const isUserMode = mode === "user";
  const emptyValues = {
    username: "",
    password: "",
    role: isUserMode ? "" : "Teacher",
    branchCode: "ALL",
    grade: "",
    section: "",
    name: "",
    fatherName: "",
    motherName: "",
    gender: "",
    address: "",
    email: "",
    idProofType: "",
    idProofNumber: "",
  };
  const [values, setValues] = useState(emptyValues);
  const [editingProfile, setEditingProfile] = useState(null);
  const [proof, setProof] = useState(null);
  const [photoAsset, setPhotoAsset] = useState(null);
  const [profiles, setProfiles] = useState([]);
  const [branches, setBranches] = useState([]);
  const [erpContext, setErpContext] = useState(null);
  const [search, setSearch] = useState("");
  const [page, setPage] = useState(1);
  const [pageSize] = useState(8);
  const [previewModal, setPreviewModal] = useState(null);
  const [passwordModal, setPasswordModal] = useState(null);
  const [cameraOpen, setCameraOpen] = useState(false);
  const [permission, requestPermission] = useCameraPermissions();
  const [saving, setSaving] = useState(false);
  const [error, setError] = useState("");
  const camera = useRef(null);

  async function loadAll() {
    try {
      const [profileList, ctx] = await Promise.all([
        apiRequest("/api/hrms/profiles").catch(() => []),
        apiRequest("/api/erp/context").catch(() => null),
      ]);
      setProfiles(Array.isArray(profileList) ? profileList : []);
      if (ctx) {
        setErpContext(ctx);
        if (ctx.branches) setBranches(ctx.branches);
      }
    } catch {
      // ignore
    }
  }
  useEffect(() => {
    setValues(emptyValues);
    setEditingProfile(null);
    loadAll();
  }, [mode]);

  useEffect(() => {
    if (!passwordModal) return undefined;
    const timer = setInterval(() => {
      setPasswordModal((current) => {
        if (!current) return null;
        if (current.secondsLeft <= 1) return null;
        return { ...current, secondsLeft: current.secondsLeft - 1 };
      });
    }, 1000);
    return () => clearInterval(timer);
  }, [Boolean(passwordModal)]);

  async function openCamera() {
    const result = permission?.granted ? permission : await requestPermission();
    if (!result.granted) {
      setError("Camera permission is needed to take a photo.");
      return;
    }
    setError("");
    setCameraOpen(true);
  }

  async function capturePhoto() {
    try {
      const photo = await camera.current?.takePictureAsync({ quality: 0.6 });
      if (!photo?.uri) throw new Error("Camera did not return a photo.");
      setPhotoAsset({ uri: photo.uri, name: "staff-photo.jpg", mimeType: "image/jpeg" });
      setCameraOpen(false);
    } catch (captureError) {
      setError(captureError.message);
    }
  }

  async function pickPhotoFile() {
    const result = await DocumentPicker.getDocumentAsync({ type: ["image/jpeg", "image/png", "image/*"], copyToCacheDirectory: true });
    if (!result.canceled) setPhotoAsset(result.assets[0]);
  }

  async function pickProof() {
    const result = await DocumentPicker.getDocumentAsync({ type: ["image/*", "application/pdf"], copyToCacheDirectory: true });
    if (!result.canceled) setProof(result.assets[0]);
  }

  function startEdit(p) {
    setEditingProfile(p);
    setValues({
      username: p.username || "",
      password: "",
      role: p.role || (isUserMode ? "" : "Teacher"),
      branchCode: p.branchCode || "ALL",
      grade: p.grade || "",
      section: p.section || "",
      name: p.name || "",
      fatherName: p.fatherName || "",
      motherName: p.motherName || "",
      gender: p.gender || "",
      address: p.address || "",
      email: p.email || "",
      idProofType: p.idProofType || "",
      idProofNumber: p.idProofNumber || "",
    });
    setProof(null);
    setPhotoAsset(null);
    setError("");
  }

  async function toggleDeactivate(p) {
    const nextDeactivated = !p.isDeactivated;
    setError("");
    try {
      await apiRequest(`/api/auth/accounts/${encodeURIComponent(p.accountId)}/deactivate`, {
        method: "PATCH",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify({ isDeactivated: nextDeactivated }),
      });
      await loadAll();
      Alert.alert(
        nextDeactivated ? "Account deactivated" : "Account activated",
        nextDeactivated ? `@${p.username} is now blocked from signing in.` : `@${p.username} can sign in again.`,
      );
    } catch (requestError) {
      setError(requestError.message);
    }
  }

  async function revealPassword(p) {
    setError("");
    try {
      const data = await apiRequest(`/api/auth/accounts/${encodeURIComponent(p.accountId)}/password`);
      setPasswordModal({
        accountId: p.accountId,
        username: data.username || p.username || p.name,
        password: data.password,
        secondsLeft: 30,
      });
    } catch (requestError) {
      setError(requestError.message);
    }
  }

  async function submitProfile() {
    const isEditing = Boolean(editingProfile);
    if (["username", "role", "name", "fatherName", "motherName", "gender", "address", "email", "idProofType", "idProofNumber"].some((k) => !values[k].trim()) || (!isEditing && (!values.password.trim() || !proof || !photoAsset))) {
      setError(isEditing ? "Fill all required profile fields." : "Fill all fields including Username, Password, Role, ID proof, and pic.");
      return;
    }
    if (values.password && (values.password.length < 12 || !/[a-zA-Z]/.test(values.password) || !/\d/.test(values.password))) {
      setError("Password must be at least 12 characters with letters and numbers.");
      return;
    }
    if (values.role === "Student" && (!values.grade.trim() || !values.section.trim())) {
      setError("Student accounts require Grade and Section.");
      return;
    }
    setSaving(true);
    setError("");
    try {
      const form = new FormData();
      Object.entries(values).forEach(([key, value]) => form.append(key, value.trim()));
      if (photoAsset) form.append("photo", { uri: photoAsset.uri, name: photoAsset.name || "staff-photo.jpg", type: photoAsset.mimeType || "image/jpeg" });
      if (proof) form.append("idProof", { uri: proof.uri, name: proof.name || "staff-id-proof", type: proof.mimeType || "application/octet-stream" });
      if (isEditing) {
        await apiRequest(`/api/hrms/profiles/staff/${encodeURIComponent(editingProfile.accountId)}`, { method: "PUT", body: form });
        Alert.alert("Updated", `${values.name} updated successfully.`);
      } else {
        await apiRequest("/api/hrms/profiles/staff", { method: "POST", body: form });
        Alert.alert("Created", "Sent to Principal for verification before login is enabled.");
      }
      setEditingProfile(null);
      setValues(emptyValues);
      setProof(null);
      setPhotoAsset(null);
      setPage(1);
      await loadAll();
    } catch (requestError) {
      setError(requestError.message);
    } finally {
      setSaving(false);
    }
  }

  const filtered = profiles.filter((p) =>
    `${p.name} ${p.fatherName} ${p.username} ${p.role} ${p.email} ${p.idProofType} ${p.idProofNumber} ${p.status}`.toLowerCase().includes(search.trim().toLowerCase()),
  );
  const totalPages = Math.max(1, Math.ceil(filtered.length / pageSize));
  const currentPage = Math.min(page, totalPages);
  const paged = filtered.slice((currentPage - 1) * pageSize, currentPage * pageSize);

  return (
    <WorkflowPage
      title={editingProfile ? (isUserMode ? tr(uiLang, "Update user") : tr(uiLang, "Update staff & teacher")) : (isUserMode ? tr(uiLang, "Create user") : tr(uiLang, "Staff & teachers"))}
      subtitle={isUserMode ? (uiLang === "Hindi" ? "यूज़र लॉगिन प्रोफ़ाइल बनाएँ। प्रिंसिपल की स्वीकृति के बाद लॉगिन होगा।" : "Create or manage user login profiles. Users log in only after Principal approval.") : (uiLang === "Hindi" ? "लॉगिन विवरण के साथ स्टाफ/शिक्षक प्रोफ़ाइल बनाएँ और स्वीकृति के लिए भेजें।" : "Create staff/teacher profile with login credentials and send to Principal for approval.")}
      onBack={onBack}
    >
      {cameraOpen ? (
        <View style={styles.cameraPanel}>
          <CameraView ref={camera} style={styles.profileCamera} facing="front" mode="picture" />
          <PrimaryButton label={uiLang === "Hindi" ? "फोटो लें" : "Take photo"} onPress={capturePhoto} />
          <SecondaryButton label={tr(uiLang, "Cancel")} onPress={() => setCameraOpen(false)} />
        </View>
      ) : (
        <>
          {(editingProfile ? (!perms || perms.canEdit) : (!perms || perms.canCreate)) ? (
            <>
              <MobileProfileForm
                values={values}
                setValues={setValues}
                proof={proof}
                onPickProof={pickProof}
                photoAsset={photoAsset}
                onPickPhotoFile={pickPhotoFile}
                onOpenCamera={openCamera}
                includeCredentials
                branches={branches}
                erpContext={erpContext}
                isEditing={Boolean(editingProfile)}
                existingPhotoFileId={editingProfile?.photoFileId || ""}
                existingIdProofFileId={editingProfile?.idProofFileId || ""}
                onPreviewMedia={setPreviewModal}
                uiLang={uiLang}
                hindiTyping={hindiTyping}
              />
              {!!error && <Text style={styles.errorText}>{error}</Text>}
              <PrimaryButton
                label={saving ? tr(uiLang, "Saving...") : editingProfile ? (uiLang === "Hindi" ? "अपडेट करें" : "Update") : (isUserMode ? tr(uiLang, "Create user") : tr(uiLang, "Create staff & teacher"))}
                disabled={saving}
                onPress={submitProfile}
              />
              {editingProfile ? <SecondaryButton label={tr(uiLang, "Cancel")} onPress={() => { setEditingProfile(null); setValues(emptyValues); setProof(null); setPhotoAsset(null); }} /> : null}
            </>
          ) : null}

          <Text style={styles.sectionTitle}>{uiLang === "Hindi" ? `${isUserMode ? tr(uiLang, "Create user") : tr(uiLang, "Staff & teachers")} (${filtered.length})` : (isUserMode ? `Created users (${filtered.length})` : `Staff & teachers (${filtered.length})`)}</Text>
          <TextInput
            value={search}
            onChangeText={(text) => { setSearch(text); setPage(1); }}
            placeholder={uiLang === "Hindi" ? "नाम या लॉगिन आईडी खोजें..." : (isUserMode ? "Search users..." : "Search staff & teachers...")}
            placeholderTextColor="#9aa69e"
            style={styles.searchBox}
          />
          {paged.map((p) => (
            <View key={p.accountId} style={styles.workflowCard}>
              {p.isDeactivated ? <View style={styles.badgeDeactivated}><Text style={styles.badgeDeactivatedText}>{uiLang === "Hindi" ? "बंद (Deactivated)" : "Deactivated"}</Text></View> : null}
              <Text style={styles.cardTitle}>{p.name} · {tr(uiLang, p.status === "Pending" ? "Pending" : p.status)}</Text>
              <Text style={styles.cardDetail}>{tr(uiLang, "Father name")}: {p.fatherName || "—"}</Text>
              <Text style={styles.cardDetail}>{tr(uiLang, "Login ID")}: {p.username ? `@${p.username}` : "—"} · {tr(uiLang, "Roles")}: {p.role || "Teacher"} · {tr(uiLang, "Branch")}: {p.branchCode || tr(uiLang, "All branches")}</Text>
              <Text style={styles.cardDetail}>{tr(uiLang, "Gender")}: {tr(uiLang, p.gender || "") || "—"} · {tr(uiLang, "Email ID")}: {p.email || "—"}</Text>
              <Text style={styles.cardDetail}>{tr(uiLang, "ID proof type")}: {tr(uiLang, p.idProofType || "") || "—"} · {tr(uiLang, "ID proof number")}: {p.idProofNumber || "—"}</Text>
              <View style={styles.thumbRow}>
                {p.photoFileId ? (
                  <RemoteFileThumb fileId={p.photoFileId} caption="Tap: Profile" title={`${p.name} · User profile`} onPreview={setPreviewModal} />
                ) : null}
                {p.idProofFileId ? (
                  <RemoteFileThumb fileId={p.idProofFileId} caption="Tap: ID Proof" title={`${p.name} · ${p.idProofType || "ID Proof"}`} onPreview={setPreviewModal} />
                ) : null}
              </View>
              <View style={styles.actionChipRow}>
                <Pressable
                  disabled={Boolean(perms && !perms.canEdit)}
                  style={[styles.actionChip, perms && !perms.canEdit && { opacity: 0.4 }]}
                  onPress={() => (!perms || perms.canEdit) && startEdit(p)}
                >
                  <Text style={styles.actionChipText}>✎ Edit</Text>
                </Pressable>
                {isUserMode ? (
                  <Pressable
                    disabled={Boolean(perms && !perms.canEdit)}
                    style={[p.isDeactivated ? styles.actionChip : styles.actionChipDanger, perms && !perms.canEdit && { opacity: 0.4 }]}
                    onPress={() => (!perms || perms.canEdit) && toggleDeactivate(p)}
                  >
                    <Text style={p.isDeactivated ? styles.actionChipText : styles.actionChipDangerText}>
                      {p.isDeactivated ? "✓ Activate" : "⊘ Deactivate"}
                    </Text>
                  </Pressable>
                ) : null}
                <Pressable
                  disabled={Boolean(perms && !perms.canEdit)}
                  style={[styles.actionChip, perms && !perms.canEdit && { opacity: 0.4 }]}
                  onPress={() => (!perms || perms.canEdit) && revealPassword(p)}
                >
                  <Text style={styles.actionChipText}>👁 Show password</Text>
                </Pressable>
              </View>
            </View>
          ))}
          {filtered.length > pageSize ? (
            <View style={styles.paginationBar}>
              <SecondaryButton label="Previous" disabled={currentPage <= 1} onPress={() => setPage((c) => Math.max(1, c - 1))} />
              <Text style={styles.pageLabel}>Page {currentPage} of {totalPages}</Text>
              <SecondaryButton label="Next" disabled={currentPage >= totalPages} onPress={() => setPage((c) => Math.min(totalPages, c + 1))} />
            </View>
          ) : null}
        </>
      )}
      <MobileImageModal preview={previewModal} onClose={() => setPreviewModal(null)} onOpenPdf={(fid) => openOrShareDocument(fid, setError)} />
      <MobilePasswordModal modal={passwordModal} onClose={() => setPasswordModal(null)} />
    </WorkflowPage>
  );
}

export function TeacherProfileScreen({ onBack }) {
  const [values, setValues] = useState({
    name: "",
    fatherName: "",
    motherName: "",
    gender: "",
    address: "",
    email: "",
    idProofType: "",
    idProofNumber: "",
  });
  const [proof, setProof] = useState(null);
  const [photoAsset, setPhotoAsset] = useState(null);
  const [cameraOpen, setCameraOpen] = useState(false);
  const [permission, requestPermission] = useCameraPermissions();
  const [error, setError] = useState("");
  const [profile, setProfile] = useState(null);
  const [loading, setLoading] = useState(true);
  const [saving, setSaving] = useState(false);
  const camera = useRef(null);

  async function loadProfile() {
    setLoading(true);
    setError("");
    try {
      setProfile(await apiRequest("/api/hrms/profile"));
    } catch (requestError) {
      if (requestError.status === 404) setProfile(null);
      else setError(requestError.message);
    } finally {
      setLoading(false);
    }
  }

  useEffect(() => { loadProfile(); }, []);

  async function openCamera() {
    const result = permission?.granted ? permission : await requestPermission();
    if (!result.granted) {
      setError("Camera permission is needed to take a profile photo.");
      return;
    }
    setError("");
    setCameraOpen(true);
  }

  async function capturePhoto() {
    try {
      const photo = await camera.current?.takePictureAsync({ quality: 0.6 });
      if (!photo?.uri) throw new Error("The camera did not return a photo.");
      setPhotoAsset({ uri: photo.uri, name: "teacher-profile.jpg", mimeType: "image/jpeg" });
      setCameraOpen(false);
    } catch (captureError) {
      setError(captureError.message);
    }
  }

  async function pickPhotoFile() {
    const result = await DocumentPicker.getDocumentAsync({ type: ["image/jpeg", "image/png", "image/*"], copyToCacheDirectory: true });
    if (!result.canceled) setPhotoAsset(result.assets[0]);
  }

  async function chooseProof() {
    const result = await DocumentPicker.getDocumentAsync({
      type: ["image/*", "application/pdf"],
      copyToCacheDirectory: true,
    });
    if (!result.canceled) setProof(result.assets[0]);
  }

  async function submit() {
    if (Object.values(values).some((value) => !value.trim()) || !proof || !photoAsset) {
      setError("Complete all profile fields, select ID proof & enter number, upload ID proof, and upload pic.");
      return;
    }
    setSaving(true);
    setError("");
    try {
      const form = new FormData();
      Object.entries(values).forEach(([key, value]) => form.append(key, value.trim()));
      form.append("photo", { uri: photoAsset.uri, name: photoAsset.name || "teacher-profile.jpg", type: photoAsset.mimeType || "image/jpeg" });
      form.append("idProof", {
        uri: proof.uri,
        name: proof.name || "teacher-id-proof",
        type: proof.mimeType || "application/octet-stream",
      });
      setProfile(await apiRequest("/api/hrms/profile", { method: "POST", body: form }));
      Alert.alert("Request submitted", "Your profile was sent to the Principal for verification.");
    } catch (requestError) {
      setError(requestError.message);
    } finally {
      setSaving(false);
    }
  }

  return (
    <WorkflowPage title="Create profile" subtitle="Submit your details for principal verification." onBack={onBack}>
      <InfoBanner title="Verification required" body="The principal must verify your profile before attendance is enabled." />
      {profile && <RecordPanel title={`${profile.name} · ${profile.status === "Pending" ? "Waiting for approval" : profile.status}`} detail={`Submitted ${new Date(profile.submittedAt).toLocaleDateString()}${profile.reviewNote ? ` · ${profile.reviewNote}` : ""}`} />}
      {loading && <Text style={styles.cardDetail}>Loading your profile…</Text>}
      {!loading && profile?.status === "Pending" && <SecondaryButton label="Refresh approval status" onPress={loadProfile} />}
      {cameraOpen ? (
        <View style={styles.cameraPanel}>
          <CameraView ref={camera} style={styles.profileCamera} facing="front" mode="picture" />
          <Text style={styles.cardDetail}>Front camera only. Capture happens only when you tap the button.</Text>
          <PrimaryButton label="Take profile photo" onPress={capturePhoto} />
          <SecondaryButton label="Cancel camera" onPress={() => setCameraOpen(false)} />
        </View>
      ) : (
        <>
          <MobileProfileForm
            values={values}
            setValues={setValues}
            proof={proof}
            onPickProof={chooseProof}
            photoAsset={photoAsset}
            onPickPhotoFile={pickPhotoFile}
            onOpenCamera={openCamera}
          />
          {!!error && <Text style={styles.errorText}>{error}</Text>}
          <PrimaryButton label={saving ? "Submitting…" : "Submit request"} disabled={saving || profile?.status === "Pending"} onPress={submit} />
        </>
      )}
    </WorkflowPage>
  );
}

export function TeacherAttendanceScreen({ onBack }) {
  const camera = useRef(null);
  const [permission, requestPermission] = useCameraPermissions();
  const [cameraOpen, setCameraOpen] = useState(false);
  const [locationProof, setLocationProof] = useState(null);
  const [error, setError] = useState("");
  const [geofence, setGeofence] = useState(null);
  const [profile, setProfile] = useState(null);
  const [todayRecord, setTodayRecord] = useState(null);
  const [loading, setLoading] = useState(true);
  const today = localDate();

  async function loadAttendance() {
    setLoading(true);
    setError("");
    try {
      const [fence, attendance] = await Promise.all([
        apiRequest("/api/hrms/geofence").catch((requestError) => {
          if (requestError.status === 404) return null;
          throw requestError;
        }),
        apiRequest(`/api/hrms/attendance?fromDate=${today}&toDate=${today}`),
      ]);
      const currentProfile = await apiRequest("/api/hrms/profile").catch((requestError) => {
        if (requestError.status === 404) return null;
        throw requestError;
      });
      setGeofence(fence);
      setProfile(currentProfile);
      setTodayRecord(attendance[0] || null);
    } catch (requestError) {
      setError(requestError.message);
    } finally {
      setLoading(false);
    }
  }

  useEffect(() => { loadAttendance(); }, [today]);
  const teacherName = profile?.name;

  async function locateInsideFence() {
    setError("");
    if (profile?.status !== "Approved") {
      setError("Principal approval is required before attendance can be marked.");
      return null;
    }
    if (!geofence?.enabled) {
      setError("Principal has not saved an active school geofence yet.");
      return null;
    }
    try {
      const permissionResult = await Location.requestForegroundPermissionsAsync();
      if (permissionResult.status !== "granted") throw new Error("Allow location access to check in inside the school boundary.");
      const position = await Location.getCurrentPositionAsync({ accuracy: Location.Accuracy.Balanced });
      const distance = distanceMeters(position.coords, geofence);
      if (distance > Number(geofence.radiusMeters)) {
        throw new Error(`You are about ${Math.round(distance)} m from the school. Attendance is allowed inside ${geofence.radiusMeters} m.`);
      }
      return {
        latitude: position.coords.latitude,
        longitude: position.coords.longitude,
        distanceMeters: Math.round(distance),
      };
    } catch (locationError) {
      setError(locationError.message);
      return null;
    }
  }

  async function startCheckIn() {
    const position = await locateInsideFence();
    if (!position) return;
    const result = permission?.granted ? permission : await requestPermission();
    if (!result.granted) {
      setError("Camera permission is needed for the check-in photo.");
      return;
    }
    setLocationProof(position);
    setCameraOpen(true);
  }

  async function captureAndCheckIn() {
    try {
      const photo = await camera.current?.takePictureAsync({ quality: 0.5 });
      if (!photo?.uri || !locationProof) throw new Error("Could not capture the attendance photo. Try again.");
      const form = new FormData();
      form.append("latitude", String(locationProof.latitude));
      form.append("longitude", String(locationProof.longitude));
      form.append("photo", { uri: photo.uri, name: "attendance-selfie.jpg", type: "image/jpeg" });
      const record = await apiRequest("/api/hrms/attendance/check-in", { method: "POST", body: form });
      setTodayRecord(record);
      setCameraOpen(false);
      setLocationProof(null);
      Alert.alert("Check-in recorded", record.lateMinutes ? `Late by ${record.lateMinutes} minutes after the grace period.` : "You are checked in.");
    } catch (captureError) {
      setError(captureError.message);
    }
  }

  async function checkOut() {
    const position = await locateInsideFence();
    if (!position || !todayRecord?.checkInAt) return;
    try {
      const record = await apiRequest("/api/hrms/attendance/check-out", {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify({ latitude: position.latitude, longitude: position.longitude }),
      });
      setTodayRecord(record);
      Alert.alert("Check-out recorded", "Your check-out time has been saved securely.");
    } catch (requestError) {
      setError(requestError.message);
    }
  }

  return (
    <WorkflowPage title="Mark attendance" subtitle="The server verifies your location and saves each punch." onBack={onBack}>
      <InfoBanner title={teacherName ? `Teacher: ${teacherName}` : "Profile approval needed"} body={teacherName ? "A check-in photo is taken only after you tap the camera button. No face or blink detection is used." : "Create your teacher profile and wait for principal approval."} />
      {loading && <Text style={styles.cardDetail}>Loading attendance…</Text>}
      <RecordPanel title={`Today · ${today}`} detail={todayRecord?.checkInAt ? `In ${formatTime(todayRecord.checkInAt)}${todayRecord.checkOutAt ? ` · Out ${formatTime(todayRecord.checkOutAt)}` : " · Not checked out"} · ${todayRecord.lateMinutes} min late` : "No attendance punch yet."} />
      {cameraOpen ? (
        <View style={styles.cameraPanel}>
          <CameraView ref={camera} style={styles.profileCamera} facing="front" mode="picture" />
          <Text style={styles.cardDetail}>Location is inside the saved school boundary. Tap to capture your check-in photo.</Text>
          <PrimaryButton label="Capture photo & check in" onPress={captureAndCheckIn} />
          <SecondaryButton label="Cancel" onPress={() => { setCameraOpen(false); setLocationProof(null); }} />
        </View>
      ) : (
        <View style={styles.buttonRow}>
          <PrimaryButton label={todayRecord?.checkIn ? "Checked in" : "Check in"} disabled={Boolean(todayRecord?.checkIn)} onPress={startCheckIn} />
          <SecondaryButton label={todayRecord?.checkOut ? "Checked out" : "Check out"} disabled={!todayRecord?.checkIn || Boolean(todayRecord?.checkOut)} onPress={checkOut} />
        </View>
      )}
      {!!error && <Text style={styles.errorText}>{error}</Text>}
      <SecondaryButton label="Refresh attendance" onPress={loadAttendance} />
      <InfoBanner title="Location verification" body="The server checks the reported coordinates against the saved school boundary. Device GPS can still be spoofed; camera capture is explicit and does not use face or blink detection." />
    </WorkflowPage>
  );
}

export function TeacherAttendanceHistoryScreen({ onBack }) {
  return <AttendanceList title="Show attendance status" endpoint="/api/hrms/attendance" onBack={onBack} />;
}

export function LeaveApplicationScreen({ role, onBack }) {
  const [values, setValues] = useState({ fromDate: "", toDate: "", reason: "" });
  const [leaveType, setLeaveType] = useState("Casual leave");
  const [error, setError] = useState("");
  const [leaves, setLeaves] = useState([]);
  const [loading, setLoading] = useState(true);

  async function loadLeaves() {
    setLoading(true);
    setError("");
    try {
      setLeaves(await apiRequest("/api/hrms/leaves"));
    } catch (requestError) {
      setError(requestError.message);
    } finally {
      setLoading(false);
    }
  }

  useEffect(() => { loadLeaves(); }, []);

  async function apply() {
    if (!values.fromDate || !values.toDate || !values.reason.trim()) {
      setError("Enter both dates and a short reason.");
      return;
    }
    if (values.toDate < values.fromDate) {
      setError("The end date must be on or after the start date.");
      return;
    }
    setError("");
    try {
      await apiRequest("/api/hrms/leaves", {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify({
          leaveType,
          fromDate: `${values.fromDate}T00:00:00+05:30`,
          toDate: `${values.toDate}T00:00:00+05:30`,
          reason: values.reason.trim(),
        }),
      });
      setValues({ fromDate: "", toDate: "", reason: "" });
      await loadLeaves();
      Alert.alert("Leave request submitted", "Your request is waiting for principal review.");
    } catch (requestError) {
      setError(requestError.message);
    }
  }

  return (
    <WorkflowPage title="Apply for leave" subtitle="Submit a leave request to your principal." onBack={onBack}>
      {role === "Teacher" ? (
        <>
          <InputField label="From date (YYYY-MM-DD)" value={values.fromDate} onChangeText={(text) => setValues((current) => ({ ...current, fromDate: text }))} />
          <InputField label="To date (YYYY-MM-DD)" value={values.toDate} onChangeText={(text) => setValues((current) => ({ ...current, toDate: text }))} />
          <Text style={styles.inputLabel}>Leave type</Text>
          <View style={styles.optionWrap}>{["Casual leave", "Sick leave", "Annual leave", "Unpaid leave"].map((item) => <Choice key={item} label={item} active={leaveType === item} onPress={() => setLeaveType(item)} />)}</View>
          <InputField label="Reason" value={values.reason} onChangeText={(text) => setValues((current) => ({ ...current, reason: text }))} multiline />
          {!!error && <Text style={styles.errorText}>{error}</Text>}
          <PrimaryButton label="Send leave request" onPress={apply} />
        </>
      ) : null}
      <Text style={styles.sectionTitle}>My leave requests</Text>
      {loading ? <Text style={styles.cardDetail}>Loading leave requests…</Text> : leaves.length === 0
        ? <EmptyPanel text="No leave requests yet." />
        : leaves.map((leave) => (
          <RecordPanel key={leave.id} title={`${leave.leaveType} · ${leave.status}`} detail={`${String(leave.fromDate).slice(0, 10)} to ${String(leave.toDate).slice(0, 10)} · ${leave.reason}`} />
        ))}
    </WorkflowPage>
  );
}

export function DoubtScreen({ role, onBack }) {
  const [question, setQuestion] = useState("");
  const [reply, setReply] = useState({});
  const [error, setError] = useState("");
  const [doubts, setDoubts] = useState([]);
  const [loading, setLoading] = useState(true);

  async function loadDoubts() {
    setLoading(true);
    setError("");
    try {
      setDoubts(await apiRequest("/api/hrms/doubts"));
    } catch (requestError) {
      setError(requestError.message);
    } finally {
      setLoading(false);
    }
  }

  useEffect(() => { loadDoubts(); }, []);

  async function ask() {
    if (!question.trim()) {
      setError("Write your question first.");
      return;
    }
    setError("");
    try {
      await apiRequest("/api/hrms/doubts", {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify({ question: question.trim() }),
      });
      setQuestion("");
      await loadDoubts();
      Alert.alert("Question sent", "Your teacher can see your question.");
    } catch (requestError) {
      setError(requestError.message);
    }
  }

  async function answer(id) {
    const text = reply[id]?.trim();
    if (!text) {
      setError("Enter a reply before sending.");
      return;
    }
    setError("");
    try {
      await apiRequest(`/api/hrms/doubts/${id}/reply`, {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify({ answer: text }),
      });
      setReply((current) => ({ ...current, [id]: "" }));
      await loadDoubts();
    } catch (requestError) {
      setError(requestError.message);
    }
  }

  return (
    <WorkflowPage title={role === "Student" ? "Ask your teacher" : "Student doubts"} subtitle={role === "Student" ? "Send a question to your teacher." : "Reply to questions from students."} onBack={onBack}>
      {role === "Student" && <>
        <InputField label="Your question" value={question} onChangeText={setQuestion} multiline />
        {!!error && <Text style={styles.errorText}>{error}</Text>}
        <PrimaryButton label="Send question" onPress={ask} />
      </>}
      {role === "Teacher" && !!error && <Text style={styles.errorText}>{error}</Text>}
      {loading ? <Text style={styles.cardDetail}>Loading questions…</Text> : doubts.length === 0 ? <EmptyPanel text="No questions yet." /> : doubts.map((item) => (
        <View key={item.id} style={styles.workflowCard}>
          <Text style={styles.cardTitle}>{item.studentName} asks</Text>
          <Text style={styles.bodyText}>{item.question}</Text>
          {item.answer ? <InfoBanner title="Teacher reply" body={item.answer} /> : role === "Teacher" ? (
            <>
              <InputField label="Write a reply" value={reply[item.id] || ""} onChangeText={(text) => setReply((current) => ({ ...current, [item.id]: text }))} multiline />
              <SecondaryButton label="Send reply" onPress={() => answer(item.id)} />
            </>
          ) : <Text style={styles.cardDetail}>Waiting for teacher reply</Text>}
        </View>
      ))}
    </WorkflowPage>
  );
}

function buildLeafletMapHtml(lat, lng, radiusMeters) {
  return `<!DOCTYPE html>
<html>
<head>
  <meta name="viewport" content="width=device-width, initial-scale=1.0, maximum-scale=1.0, user-scalable=no" />
  <link rel="stylesheet" href="https://unpkg.com/leaflet@1.9.4/dist/leaflet.css" />
  <script src="https://unpkg.com/leaflet@1.9.4/dist/leaflet.js"></script>
  <style>
    html, body, #map { margin: 0; padding: 0; width: 100%; height: 100%; }
    .pin { width: 18px; height: 18px; border-radius: 999px; background: #216653; border: 3px solid #fff; box-shadow: 0 2px 6px rgba(0,0,0,0.4); }
  </style>
</head>
<body>
  <div id="map"></div>
  <script>
    var map = L.map('map').setView([${lat}, ${lng}], 16);
    L.tileLayer('https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png', { maxZoom: 19 }).addTo(map);
    var icon = L.divIcon({ className: '', html: '<div class="pin"></div>', iconSize: [24, 24], iconAnchor: [12, 12] });
    var marker = L.marker([${lat}, ${lng}], { draggable: true, icon: icon }).addTo(map);
    var circle = L.circle([${lat}, ${lng}], { radius: ${radiusMeters}, color: '#216653', fillColor: '#216653', fillOpacity: 0.16, weight: 2 }).addTo(map);
    function sendPick(latlng) {
      if (window.ReactNativeWebView) {
        window.ReactNativeWebView.postMessage(JSON.stringify({ type: 'pick', latitude: latlng.lat, longitude: latlng.lng }));
      }
    }
    marker.on('dragend', function() {
      var pos = marker.getLatLng();
      circle.setLatLng(pos);
      sendPick(pos);
    });
    map.on('click', function(e) {
      marker.setLatLng(e.latlng);
      circle.setLatLng(e.latlng);
      sendPick(e.latlng);
    });
    window.setSchoolPin = function(nextLat, nextLng, nextRadius) {
      marker.setLatLng([nextLat, nextLng]);
      circle.setLatLng([nextLat, nextLng]);
      circle.setRadius(nextRadius);
      map.panTo([nextLat, nextLng]);
    };
  </script>
</body>
</html>`;
}

function GeofenceScreen({ onBack }) {
  const webViewRef = useRef(null);
  const [branches, setBranches] = useState([]);
  const [selectedBranch, setSelectedBranch] = useState("school");
  const [current, setCurrent] = useState({ ...startCoordinates, radiusMeters: 300, enabled: false, branchCode: "school" });
  const [center, setCenter] = useState({ latitude: startCoordinates.latitude, longitude: startCoordinates.longitude });
  const [radius, setRadius] = useState("300");
  const [placeQuery, setPlaceQuery] = useState("");
  const [searching, setSearching] = useState(false);
  const [error, setError] = useState("");
  const [loading, setLoading] = useState(true);
  const leafletHtml = useMemo(
    () => buildLeafletMapHtml(startCoordinates.latitude, startCoordinates.longitude, 300),
    [],
  );

  function syncWebViewPin(lat = center.latitude, lng = center.longitude, rad = radius) {
    const safeRadius = Math.max(30, Math.min(3000, Number(rad) || 300));
    webViewRef.current?.injectJavaScript(
      `window.setSchoolPin && window.setSchoolPin(${Number(lat)}, ${Number(lng)}, ${safeRadius}); true;`,
    );
  }

  useEffect(() => {
    syncWebViewPin(center.latitude, center.longitude, radius);
  }, [center.latitude, center.longitude, radius]);

  async function loadGeofence(branchCode = selectedBranch) {
    setLoading(true);
    setError("");
    try {
      const [contextData, saved] = await Promise.all([
        apiRequest("/api/erp/context").catch(() => null),
        apiRequest(`/api/hrms/geofence?branch=${encodeURIComponent(branchCode)}`).catch((requestError) => {
          if (requestError.status === 404) return null;
          throw requestError;
        }),
      ]);
      if (contextData?.branches) setBranches(contextData.branches);
      if (saved) {
        setCurrent(saved);
        setCenter({ latitude: saved.latitude, longitude: saved.longitude });
        setRadius(String(saved.radiusMeters));
      } else {
        setCurrent({ ...startCoordinates, radiusMeters: 300, enabled: false, branchCode });
      }
    } catch (requestError) {
      setError(requestError.message);
    } finally {
      setLoading(false);
    }
  }

  useEffect(() => { loadGeofence(selectedBranch); }, [selectedBranch]);

  async function searchPlace() {
    if (!placeQuery.trim()) return;
    setSearching(true);
    setError("");
    try {
      const response = await fetch(
        `https://nominatim.openstreetmap.org/search?format=json&limit=1&q=${encodeURIComponent(placeQuery.trim())}`,
      );
      const results = await response.json();
      if (!Array.isArray(results) || results.length === 0) {
        setError("Place not found. Add your city name or tap 'Use my current location'.");
      } else {
        setCenter({ latitude: Number(results[0].lat), longitude: Number(results[0].lon) });
      }
    } catch {
      setError("Could not search location right now. Tap the map or use current location.");
    } finally {
      setSearching(false);
    }
  }

  async function useCurrentLocation() {
    try {
      const permission = await Location.requestForegroundPermissionsAsync();
      if (permission.status !== "granted") throw new Error("Allow location access to center the school boundary here.");
      const location = await Location.getCurrentPositionAsync({ accuracy: Location.Accuracy.Balanced });
      setCenter({ latitude: location.coords.latitude, longitude: location.coords.longitude });
      setError("");
    } catch (locationError) {
      setError(locationError.message);
    }
  }

  async function save() {
    const radiusMeters = Number(radius);
    if (!Number.isFinite(radiusMeters) || radiusMeters < 30 || radiusMeters > 3000) {
      setError("Enter a radius from 30 to 3,000 metres.");
      return;
    }
    setError("");
    try {
      const saved = await apiRequest("/api/hrms/geofence", {
        method: "PUT",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify({ ...center, radiusMeters, branchCode: selectedBranch }),
      });
      setCurrent(saved);
      const label = selectedBranch === "school" ? "School" : `Branch ${selectedBranch}`;
      Alert.alert(`${label} boundary saved`, `Teacher punch is allowed inside ${radiusMeters} metres.`);
    } catch (requestError) {
      setError(requestError.message);
    }
  }

  function handleMapMessage(event) {
    try {
      const payload = JSON.parse(event.nativeEvent.data);
      if (payload.type === "pick" && Number.isFinite(payload.latitude) && Number.isFinite(payload.longitude)) {
        setCenter({ latitude: payload.latitude, longitude: payload.longitude });
      }
    } catch {
      // Ignore malformed messages from WebView.
    }
  }

  return (
    <WorkflowPage title="School geofence" subtitle="Principal sets the school location and allowed punch radius." onBack={onBack}>
      <InfoBanner title="OpenStreetMap (Free · No API key)" body="Tap the map or drag the pin to your school campus. Single schools use Default; multi-branch schools can select each branch below." />
      {branches.length > 0 && (
        <>
          <Text style={styles.inputLabel}>Select branch</Text>
          <View style={styles.optionWrap}>
            <Choice label="Default school" active={selectedBranch === "school"} onPress={() => setSelectedBranch("school")} />
            {branches.map((branch) => {
              const code = (branch.code || branch.name).trim();
              return (
                <Choice
                  key={code}
                  label={branch.code ? `${branch.code} · ${branch.name}` : branch.name}
                  active={selectedBranch === code}
                  onPress={() => setSelectedBranch(code)}
                />
              );
            })}
          </View>
        </>
      )}
      <InputField label="Search school / area / city" value={placeQuery} onChangeText={setPlaceQuery} />
      <SecondaryButton label={searching ? "Searching…" : "Find on map"} onPress={searchPlace} />
      {Platform.OS === "web" ? (
        <View style={styles.infoCard}>
          <Text style={styles.infoTitle}>Selected coordinates</Text>
          <Text style={styles.bodyText}>{center.latitude.toFixed(5)}, {center.longitude.toFixed(5)}</Text>
        </View>
      ) : (
        <View style={styles.geofenceMap}>
          <WebView
            ref={webViewRef}
            source={{ html: leafletHtml }}
            onMessage={handleMapMessage}
            onLoadEnd={() => syncWebViewPin(center.latitude, center.longitude, radius)}
            nestedScrollEnabled
            javaScriptEnabled
            domStorageEnabled
            style={{ flex: 1 }}
          />
        </View>
      )}
      <Text style={styles.cardDetail}>Tap anywhere on the map or drag the green pin to the campus centre.</Text>
      <InputField label="Allowed radius (metres)" value={radius} onChangeText={setRadius} keyboardType="number-pad" />
      <View style={styles.buttonRow}>
        <SecondaryButton label="Use my current location" onPress={useCurrentLocation} />
        <PrimaryButton label="Save boundary" onPress={save} />
      </View>
      {!!error && <Text style={styles.errorText}>{error}</Text>}
      {loading && <Text style={styles.cardDetail}>Loading saved boundary…</Text>}
      <InfoBanner title={current.enabled ? `Boundary active (${selectedBranch === "school" ? "Default" : selectedBranch})` : `Boundary not set (${selectedBranch === "school" ? "Default" : selectedBranch})`} body={`${current.latitude.toFixed(5)}, ${current.longitude.toFixed(5)} · ${current.radiusMeters} m radius. The server checks this boundary on teacher attendance.`} />
    </WorkflowPage>
  );
}

function LatePolicyScreen({ onBack }) {
  const [startTime, setStartTime] = useState("08:00");
  const [grace, setGrace] = useState("10");
  const [error, setError] = useState("");
  const [loading, setLoading] = useState(true);

  async function loadPolicy() {
    setLoading(true);
    setError("");
    try {
      const policy = await apiRequest("/api/hrms/attendance-policy");
      setStartTime(policy.schoolStartTime);
      setGrace(String(policy.graceMinutes));
    } catch (requestError) {
      setError(requestError.message);
    } finally {
      setLoading(false);
    }
  }

  useEffect(() => { loadPolicy(); }, []);

  async function save() {
    const graceMinutes = Number(grace);
    if (!/^\d{2}:\d{2}$/.test(startTime) || !Number.isInteger(graceMinutes) || graceMinutes < 0 || graceMinutes > 180) {
      setError("Enter a start time as HH:MM and grace minutes between 0 and 180.");
      return;
    }
    setError("");
    try {
      await apiRequest("/api/hrms/attendance-policy", {
        method: "PUT",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify({ schoolStartTime: startTime, graceMinutes }),
      });
      Alert.alert("Attendance rule saved", `Late status begins after ${graceMinutes} minutes grace.`);
    } catch (requestError) {
      setError(requestError.message);
    }
  }
  return (
    <WorkflowPage title="Late-arrival rule" subtitle="Set the school start time and grace period." onBack={onBack}>
      <InputField label="Teacher duty starts (HH:MM)" value={startTime} onChangeText={setStartTime} />
      <InputField label="Grace period in minutes" value={grace} onChangeText={setGrace} keyboardType="number-pad" />
      {loading && <Text style={styles.cardDetail}>Loading saved attendance rule…</Text>}
      {!!error && <Text style={styles.errorText}>{error}</Text>}
      <PrimaryButton label="Save attendance rule" onPress={save} />
      <InfoBanner title="Simple rule" body="A teacher is marked late only for minutes after the configured start time plus the grace period. No salary is automatically deducted." />
    </WorkflowPage>
  );
}

function ProfileApprovalsScreen({ perms, uiLang = "English", onBack }) {
  const [profiles, setProfiles] = useState([]);
  const [notes, setNotes] = useState({});
  const [search, setSearch] = useState("");
  const [page, setPage] = useState(1);
  const [pageSize] = useState(8);
  const [previewModal, setPreviewModal] = useState(null);
  const [error, setError] = useState("");
  const [loading, setLoading] = useState(true);
  const authHeaders = useMemo(() => ({ Authorization: `Bearer ${getApiAccessToken()}` }), []);

  async function loadProfiles() {
    setLoading(true);
    setError("");
    try {
      setProfiles(await apiRequest("/api/hrms/profiles/pending"));
    } catch (requestError) {
      setError(requestError.message);
    } finally {
      setLoading(false);
    }
  }

  useEffect(() => { loadProfiles(); }, []);

  async function review(profile, decision) {
    if (perms && !perms.canApprove) {
      setError("View only: approve permission required.");
      return;
    }
    setError("");
    try {
      await apiRequest(`/api/hrms/profiles/${profile.accountId}/review`, {
        method: "PATCH",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify({ decision, note: notes[profile.accountId] || "" }),
      });
      await loadProfiles();
    } catch (requestError) {
      setError(requestError.message);
    }
  }

  const filtered = profiles.filter((profile) =>
    `${profile.name} ${profile.fatherName} ${profile.motherName} ${profile.username} ${profile.role} ${profile.email} ${profile.idProofType} ${profile.idProofNumber} ${profile.address}`
      .toLowerCase()
      .includes(search.trim().toLowerCase()),
  );
  const totalPages = Math.max(1, Math.ceil(filtered.length / pageSize));
  const currentPage = Math.min(page, totalPages);
  const paged = filtered.slice((currentPage - 1) * pageSize, currentPage * pageSize);

  return (
    <WorkflowPage title={tr(uiLang, "Verify teachers")} subtitle={uiLang === "Hindi" ? `${profiles.length} उपयोगकर्ता स्वीकृति की प्रतीक्षा में हैं।` : `${profiles.length} user${profiles.length === 1 ? "" : "s"} waiting for approval.`} onBack={onBack}>
      <InfoBanner title={uiLang === "Hindi" ? "प्रधानाचार्य सत्यापन" : "Principal verification"} body={uiLang === "Hindi" ? "स्वीकृति के बाद ही खाते लॉगिन और उपस्थिति दर्ज कर पाएँगे।" : "Verify created user and teacher profiles below. Accounts can log in and mark attendance only after approval."} />
      <TextInput
        value={search}
        onChangeText={(text) => { setSearch(text); setPage(1); }}
        placeholder={uiLang === "Hindi" ? "लंबित यूज़र खोजें..." : "Search pending users..."}
        placeholderTextColor="#9aa69e"
        style={styles.searchBox}
      />
      {error ? <Text style={styles.errorText}>{error}</Text> : null}
      {loading ? <Text style={styles.cardDetail}>{uiLang === "Hindi" ? "लंबित प्रोफ़ाइल लोड हो रही हैं…" : "Loading pending profiles…"}</Text> : filtered.length === 0 ? (
        <EmptyPanel text={profiles.length ? (uiLang === "Hindi" ? "खोज के अनुसार कोई यूज़र नहीं मिला।" : "No pending users match your search.") : (uiLang === "Hindi" ? "कोई यूज़र स्वीकृति के लिए लंबित नहीं है।" : "No users or teachers waiting for approval.")} />
      ) : paged.map((profile) => (
        <View key={profile.accountId} style={styles.workflowCard}>
          <Text style={styles.cardTitle}>{profile.name} · {tr(uiLang, profile.status)}</Text>
          {profile.username ? <Text style={styles.cardDetail}>{tr(uiLang, "Login ID")}: @{profile.username} · {tr(uiLang, "Roles")}: {profile.role || "Teacher"}</Text> : null}
          <Text style={styles.cardDetail}>{tr(uiLang, "Gender")}: {tr(uiLang, profile.gender || "") || "—"} · {tr(uiLang, "Email ID")}: {profile.email}</Text>
          <Text style={styles.cardDetail}>{tr(uiLang, "Father name")}: {profile.fatherName} · {tr(uiLang, "Mother name")}: {profile.motherName}</Text>
          <Text style={styles.cardDetail}>{tr(uiLang, "ID proof type")}: {profile.idProofType ? `${tr(uiLang, profile.idProofType)} (${profile.idProofNumber})` : "Uploaded"}</Text>
          <Text style={styles.cardDetail}>{tr(uiLang, "Address")}: {profile.address}</Text>
          <View style={styles.thumbRow}>
            {profile.photoFileId ? (
              <RemoteFileThumb fileId={profile.photoFileId} caption={tr(uiLang, "User profile")} title={`${profile.name} · ${tr(uiLang, "User profile")}`} onPreview={setPreviewModal} />
            ) : null}
            {profile.idProofFileId ? (
              <RemoteFileThumb fileId={profile.idProofFileId} caption={tr(uiLang, "User ID proof")} title={`${profile.name} · ${tr(uiLang, profile.idProofType || "ID Proof")}`} onPreview={setPreviewModal} />
            ) : null}
          </View>
          {profile.idProofFileId ? <SecondaryButton label={uiLang === "Hindi" ? "पहचान पत्र खोलें / शेयर करें" : "Open / share ID proof file"} onPress={() => openOrShareDocument(profile.idProofFileId, setError)} /> : null}
          <InputField label={tr(uiLang, "Note")} value={notes[profile.accountId] || ""} onChangeText={(text) => setNotes((c) => ({ ...c, [profile.accountId]: text }))} />
          <View style={styles.buttonRow}>
            <PrimaryButton label={tr(uiLang, "Approve")} disabled={Boolean(perms && !perms.canApprove)} onPress={() => review(profile, "Approved")} />
            <SecondaryButton label={tr(uiLang, "Reject")} disabled={Boolean(perms && !perms.canApprove)} onPress={() => review(profile, "Rejected")} />
          </View>
        </View>
      ))}
      {filtered.length > pageSize ? (
        <View style={styles.paginationBar}>
          <SecondaryButton label="Previous" disabled={currentPage <= 1} onPress={() => setPage((c) => Math.max(1, c - 1))} />
          <Text style={styles.pageLabel}>Page {currentPage} of {totalPages}</Text>
          <SecondaryButton label="Next" disabled={currentPage >= totalPages} onPress={() => setPage((c) => Math.min(totalPages, c + 1))} />
        </View>
      ) : null}
      <SecondaryButton label="Refresh pending profiles" onPress={loadProfiles} />
      <MobileImageModal preview={previewModal} onClose={() => setPreviewModal(null)} onOpenPdf={(fid) => openOrShareDocument(fid, setError)} />
    </WorkflowPage>
  );
}

function AttendanceReportScreen({ onBack }) {
  const [employees, setEmployees] = useState([]);
  const [selectedAccountId, setSelectedAccountId] = useState("");
  const [fromDate, setFromDate] = useState(localDate().slice(0, 7) + "-01");
  const [toDate, setToDate] = useState(localDate());
  const [page, setPage] = useState(1);
  const [history, setHistory] = useState({ items: [], totalCount: 0, page: 1, pageSize: 10, totalPages: 1 });
  const [error, setError] = useState("");
  const [loading, setLoading] = useState(false);

  useEffect(() => {
    apiRequest("/api/hrms/dashboard")
      .then((data) => setEmployees((data?.employees || []).filter((e) => !e.accountId.startsWith("emp:"))))
      .catch(() => {});
  }, []);

  async function search(nextPage = page) {
    setLoading(true);
    setError("");
    try {
      const query = `fromDate=${encodeURIComponent(fromDate)}&toDate=${encodeURIComponent(toDate)}&page=${nextPage}&pageSize=10${selectedAccountId ? `&accountId=${encodeURIComponent(selectedAccountId)}` : ""}`;
      setHistory(await apiRequest(`/api/hrms/attendance/history?${query}`));
    } catch (requestError) {
      setError(requestError.message);
    } finally {
      setLoading(false);
    }
  }

  useEffect(() => { search(page); }, [page]);
  return (
    <WorkflowPage title="Staff attendance history" subtitle="Select employee and dates to view punch-in, punch-out, and late minutes." onBack={onBack}>
      <Text style={styles.inputLabel}>Select employee</Text>
      <View style={styles.optionWrap}>
        <Choice label="All employees" active={!selectedAccountId} onPress={() => setSelectedAccountId("")} />
        {employees.map((emp) => (
          <Choice
            key={emp.accountId}
            label={emp.displayName}
            active={selectedAccountId === emp.accountId}
            onPress={() => setSelectedAccountId(emp.accountId)}
          />
        ))}
      </View>
      <DateRange fromDate={fromDate} toDate={toDate} setFromDate={setFromDate} setToDate={setToDate} />
      <PrimaryButton label="Search history" onPress={() => { if (page !== 1) setPage(1); else search(1); }} />
      {!!error && <Text style={styles.errorText}>{error}</Text>}
      {loading ? <Text style={styles.cardDetail}>Loading attendance…</Text> : history.items.length === 0 ? <EmptyPanel text="No punches in this date range." /> : history.items.map((record) => (
        <RecordPanel
          key={record.id}
          title={`${record.teacherName} · ${record.date}`}
          detail={`Punch in ${formatTime(record.checkInAt)} · Punch out ${record.checkOutAt ? formatTime(record.checkOutAt) : "Not checked out"} · ${record.lateMinutes > 0 ? `${record.lateMinutes} min late` : "On time"}`}
        />
      ))}
      {history.totalCount > 0 && (
        <View style={styles.buttonRow}>
          <SecondaryButton label="Previous" onPress={() => setPage((p) => Math.max(1, p - 1))} />
          <Text style={styles.cardDetail}>Page {history.page} of {history.totalPages} ({history.totalCount} total)</Text>
          <SecondaryButton label="Next" onPress={() => setPage((p) => Math.min(history.totalPages, p + 1))} />
        </View>
      )}
    </WorkflowPage>
  );
}

function AttendanceList({ title, endpoint, onBack }) {
  const [fromDate, setFromDate] = useState(localDate().slice(0, 7) + "-01");
  const [toDate, setToDate] = useState(localDate());
  const [page, setPage] = useState(1);
  const [history, setHistory] = useState({ items: [], totalCount: 0, page: 1, pageSize: 10, totalPages: 1 });
  const [error, setError] = useState("");
  const [loading, setLoading] = useState(false);

  async function search(nextPage = page) {
    setLoading(true);
    setError("");
    try {
      const targetEndpoint = endpoint === "/api/hrms/attendance" ? "/api/hrms/attendance/history" : endpoint;
      setHistory(await apiRequest(`${targetEndpoint}?fromDate=${encodeURIComponent(fromDate)}&toDate=${encodeURIComponent(toDate)}&page=${nextPage}&pageSize=10`));
    } catch (requestError) {
      setError(requestError.message);
    } finally {
      setLoading(false);
    }
  }

  useEffect(() => { search(page); }, [endpoint, page]);
  return (
    <WorkflowPage title={title} subtitle="Select dates and tap Search to view punch-in, punch-out, and late minutes." onBack={onBack}>
      <DateRange fromDate={fromDate} toDate={toDate} setFromDate={setFromDate} setToDate={setToDate} />
      <PrimaryButton label="Search" onPress={() => { if (page !== 1) setPage(1); else search(1); }} />
      {!!error && <Text style={styles.errorText}>{error}</Text>}
      {loading ? <Text style={styles.cardDetail}>Loading attendance…</Text> : history.items.length === 0 ? <EmptyPanel text="No punches found in this date range." /> : history.items.map((record) => (
        <RecordPanel
          key={record.id}
          title={record.date}
          detail={`Punch in ${formatTime(record.checkInAt)} · Punch out ${record.checkOutAt ? formatTime(record.checkOutAt) : "Not checked out"} · ${record.lateMinutes > 0 ? `${record.lateMinutes} min late` : "On time"}`}
        />
      ))}
      {history.totalCount > 0 && (
        <View style={styles.buttonRow}>
          <SecondaryButton label="Previous" onPress={() => setPage((p) => Math.max(1, p - 1))} />
          <Text style={styles.cardDetail}>Page {history.page} of {history.totalPages} ({history.totalCount} total)</Text>
          <SecondaryButton label="Next" onPress={() => setPage((p) => Math.min(history.totalPages, p + 1))} />
        </View>
      )}
    </WorkflowPage>
  );
}

function LeaveApprovalsScreen({ onBack }) {
  const [leaves, setLeaves] = useState([]);
  const [error, setError] = useState("");
  const [loading, setLoading] = useState(true);

  async function loadLeaves() {
    setLoading(true);
    setError("");
    try {
      setLeaves(await apiRequest("/api/hrms/leaves"));
    } catch (requestError) {
      setError(requestError.message);
    } finally {
      setLoading(false);
    }
  }

  useEffect(() => { loadLeaves(); }, []);

  async function review(leave, decision) {
    setError("");
    try {
      await apiRequest(`/api/hrms/leaves/${leave.id}/review`, {
        method: "PATCH",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify({ decision }),
      });
      await loadLeaves();
    } catch (requestError) {
      setError(requestError.message);
    }
  }

  return (
    <WorkflowPage title="Leave requests" subtitle="Review teacher leave applications." onBack={onBack}>
      {!!error && <Text style={styles.errorText}>{error}</Text>}
      {loading ? <Text style={styles.cardDetail}>Loading leave requests…</Text> : leaves.length === 0 ? <EmptyPanel text="No leave requests yet." /> : leaves.map((leave) => (
        <View key={leave.id} style={styles.workflowCard}>
          <Text style={styles.cardTitle}>{leave.teacherName} · {leave.leaveType}</Text>
          <Text style={styles.cardDetail}>{String(leave.fromDate).slice(0, 10)} to {String(leave.toDate).slice(0, 10)} · {leave.status}</Text>
          <Text style={styles.bodyText}>{leave.reason}</Text>
          {leave.status === "Pending" && <View style={styles.buttonRow}><PrimaryButton label="Approve" onPress={() => review(leave, "Approved")} /><SecondaryButton label="Reject" onPress={() => review(leave, "Rejected")} /></View>}
        </View>
      ))}
      <SecondaryButton label="Refresh leave requests" onPress={loadLeaves} />
    </WorkflowPage>
  );
}

function PayrollScreen({ onBack }) {
  const [month, setMonth] = useState(localDate().slice(0, 7));
  const [monthlySalary, setMonthlySalary] = useState("");
  const [generated, setGenerated] = useState(false);
  const [error, setError] = useState("");
  const [summary, setSummary] = useState(null);
  const [teachers, setTeachers] = useState([]);
  const [accountId, setAccountId] = useState("");

  useEffect(() => {
    apiRequest("/api/auth/accounts")
      .then((accounts) => {
        const teacherAccounts = accounts.filter((account) => account.role === "Teacher");
        setTeachers(teacherAccounts);
        setAccountId((current) => current || teacherAccounts[0]?.id || "");
      })
      .catch((requestError) => setError(requestError.message));
  }, []);

  async function generate() {
    const salary = Number(monthlySalary);
    if (!accountId || !Number.isFinite(salary) || salary < 0) {
      setError("Choose a teacher and enter a valid monthly salary amount.");
      return;
    }
    setError("");
    try {
      setSummary(await apiRequest(
        `/api/hrms/payroll/summary?month=${encodeURIComponent(month)}&accountId=${encodeURIComponent(accountId)}&monthlySalary=${encodeURIComponent(salary)}`,
      ));
      setGenerated(true);
    } catch (requestError) {
      setError(requestError.message);
    }
  }
  return (
    <WorkflowPage title="Monthly salary summary" subtitle="Generate a simple attendance-linked salary summary." onBack={onBack}>
      <InfoBanner title="No automatic deductions" body="The server shows this teacher's recorded attendance and entered salary. Late arrival does not automatically deduct pay." />
      <InputField label="Pay month (YYYY-MM)" value={month} onChangeText={(text) => { setMonth(text); setGenerated(false); }} />
      <Text style={styles.inputLabel}>Teacher</Text>
      {teachers.length === 0 ? <EmptyPanel text="Create a teacher account before generating a salary summary." /> : (
        <View style={styles.optionWrap}>{teachers.map((teacher) => (
          <Choice
            key={teacher.id}
            label={teacher.displayName}
            active={accountId === teacher.id}
            onPress={() => { setAccountId(teacher.id); setGenerated(false); }}
          />
        ))}</View>
      )}
      <InputField label="Monthly salary (INR)" value={monthlySalary} onChangeText={(text) => { setMonthlySalary(text); setGenerated(false); }} keyboardType="decimal-pad" />
      {!!error && <Text style={styles.errorText}>{error}</Text>}
      <PrimaryButton label="Generate summary" onPress={generate} />
      {generated && summary && <View style={styles.workflowCard}>
        <Text style={styles.cardTitle}>{summary.teacherName} · {month}</Text>
        <Text style={styles.bodyText}>Gross salary: ₹{summary.monthlySalary.toLocaleString("en-IN")}</Text>
        <Text style={styles.cardDetail}>Attendance days recorded: {summary.attendanceDays}</Text>
        <Text style={styles.cardDetail}>Late punches: {summary.latePunches}</Text>
        <Text style={styles.cardDetail}>Late minutes: {summary.lateMinutes}</Text>
        <Text style={styles.cardDetail}>Net summary: ₹{summary.netSalary.toLocaleString("en-IN")} · deductions not applied</Text>
      </View>}
    </WorkflowPage>
  );
}

function NotificationsScreen({ onBack }) {
  const [notifications, setNotifications] = useState([]);
  const [error, setError] = useState("");
  const [loading, setLoading] = useState(true);

  async function loadNotifications() {
    setLoading(true);
    setError("");
    try {
      setNotifications(await apiRequest("/api/hrms/notifications"));
    } catch (requestError) {
      setError(requestError.message);
    } finally {
      setLoading(false);
    }
  }

  useEffect(() => { loadNotifications(); }, []);

  async function markRead(notification) {
    setError("");
    try {
      await apiRequest(`/api/hrms/notifications/${notification.id}/read`, { method: "PATCH" });
      await loadNotifications();
    } catch (requestError) {
      setError(requestError.message);
    }
  }

  return (
    <WorkflowPage title="School notifications" subtitle="New teacher profiles, leave requests, and student doubts." onBack={onBack}>
      {!!error && <Text style={styles.errorText}>{error}</Text>}
      {loading ? <Text style={styles.cardDetail}>Loading notifications…</Text> : notifications.length === 0
        ? <EmptyPanel text="No unread school notifications." />
        : notifications.map((item) => (
          <View key={item.id} style={styles.workflowCard}>
            <Text style={styles.cardTitle}>{item.type}</Text>
            <Text style={styles.bodyText}>{item.message}</Text>
            <Text style={styles.cardDetail}>{new Date(item.createdAt).toLocaleString()}</Text>
            <SecondaryButton label="Mark as read" onPress={() => markRead(item)} />
          </View>
        ))}
      <SecondaryButton label="Refresh notifications" onPress={loadNotifications} />
    </WorkflowPage>
  );
}

function WorkflowPage({ title, subtitle, onBack, children }) {
  return (
    <ScrollView style={styles.pageScroll} contentContainerStyle={styles.pageContent} keyboardShouldPersistTaps="handled">
      <Pressable onPress={onBack} style={styles.backLink}><Text style={styles.backLinkText}>‹  Back</Text></Pressable>
      <Text style={styles.eyebrow}>SCHOOL WORKSPACE</Text>
      <Text style={styles.pageTitle}>{title}</Text>
      {subtitle ? <Text style={styles.bodyText}>{subtitle}</Text> : null}
      {children}
    </ScrollView>
  );
}

function InputField({ label, value, onChangeText, keyboardType, multiline = false, secureTextEntry = false, autoCapitalize, style }) {
  return (
    <View style={[styles.fieldWrap, style]}>
      <Text style={styles.inputLabel}>{label}</Text>
      <TextInput
        value={value}
        onChangeText={onChangeText}
        placeholder={label}
        placeholderTextColor="#9aa69e"
        keyboardType={keyboardType || "default"}
        multiline={multiline}
        secureTextEntry={secureTextEntry}
        autoCapitalize={autoCapitalize}
        style={multiline ? [styles.input, styles.multilineInput] : styles.input}
      />
    </View>
  );
}

function PrimaryButton({ label, onPress, disabled = false }) {
  return <Pressable disabled={disabled} onPress={onPress} style={[styles.primaryButton, disabled && styles.buttonDisabled]}><Text style={styles.primaryButtonText}>{label}</Text></Pressable>;
}

function SecondaryButton({ label, onPress, disabled = false }) {
  return <Pressable disabled={disabled} onPress={onPress} style={[styles.secondaryButton, disabled && styles.buttonDisabled]}><Text style={styles.secondaryButtonText}>{label}</Text></Pressable>;
}

function InfoBanner({ title, body }) {
  return <View style={styles.workflowInfo}><Text style={styles.noticeTitle}>{title}</Text><Text style={styles.noticeBody}>{body}</Text></View>;
}

function RecordPanel({ title, detail }) {
  return <View style={styles.workflowCard}><Text style={styles.cardTitle}>{title}</Text><Text style={styles.cardDetail}>{detail}</Text></View>;
}

function EmptyPanel({ text }) {
  return <View style={styles.emptyCard}><Text style={styles.bodyText}>{text}</Text></View>;
}

function Choice({ label, active, onPress }) {
  return <Pressable onPress={onPress} style={[styles.optionChip, active && styles.optionChipActive]}><Text style={[styles.optionText, active && styles.optionTextActive]}>{label}</Text></Pressable>;
}

function DateRange({ fromDate, toDate, setFromDate, setToDate }) {
  return <View style={styles.dateRange}>
    <InputField style={styles.fieldRowItem} label="From date (YYYY-MM-DD)" value={fromDate} onChangeText={setFromDate} />
    <InputField style={styles.fieldRowItem} label="To date (YYYY-MM-DD)" value={toDate} onChangeText={setToDate} />
  </View>;
}

function localDate(date = new Date()) {
  const year = date.getFullYear();
  const month = String(date.getMonth() + 1).padStart(2, "0");
  const day = String(date.getDate()).padStart(2, "0");
  return `${year}-${month}-${day}`;
}

function formatTime(value) {
  if (!value) return "—";
  const date = new Date(value);
  return date.toLocaleTimeString([], { hour: "2-digit", minute: "2-digit" });
}

function distanceMeters(first, second) {
  const earthRadius = 6371000;
  const toRadians = (degrees) => degrees * Math.PI / 180;
  const latitudeDelta = toRadians(second.latitude - first.latitude);
  const longitudeDelta = toRadians(second.longitude - first.longitude);
  const a = Math.sin(latitudeDelta / 2) ** 2
    + Math.cos(toRadians(first.latitude)) * Math.cos(toRadians(second.latitude))
    * Math.sin(longitudeDelta / 2) ** 2;
  return earthRadius * 2 * Math.atan2(Math.sqrt(a), Math.sqrt(1 - a));
}
