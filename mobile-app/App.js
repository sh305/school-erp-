import { useEffect, useMemo, useRef, useState } from "react";
import {
  Alert,
  KeyboardAvoidingView,
  Platform,
  Pressable,
  ScrollView,
  StatusBar,
  Text,
  TextInput,
  View,
} from "react-native";
import { SafeAreaProvider, SafeAreaView, useSafeAreaInsets } from "react-native-safe-area-context";
import { CameraView, useCameraPermissions, useMicrophonePermissions } from "expo-camera";
import * as DocumentPicker from "expo-document-picker";
import { VideoView, useVideoPlayer } from "expo-video";
import * as FileSystem from "expo-file-system/legacy";
import * as Sharing from "expo-sharing";
import * as SecureStore from "expo-secure-store";
import { erpModuleCards, getRbacModuleMenus } from "../src/erpModules.js";
import { getMobileNavigation, getMobilePage, lmsStudentCollections } from "./src/mobileNavigation.js";
import {
  DoubtScreen,
  HrmsScreen,
  LeaveApplicationScreen,
  MobileModuleDashboard,
  StaffCreateScreen,
  TeacherAttendanceHistoryScreen,
  TeacherAttendanceScreen,
  TeacherProfileScreen,
} from "./src/schoolWorkflows.js";
import { apiRequest, API_BASE_URL, getApiAccessToken, setApiAccessToken } from "./src/api.js";
import styles from "./styles.js";

const palette = {
  ink: "#18332d",
  muted: "#718079",
  green: "#216653",
  lightGreen: "#eaf4ef",
  canvas: "#f5f7f4",
  line: "#e3e9e4",
  white: "#ffffff",
  red: "#a83b37",
};

function hasMobileDefaultRoleAccess(role, menuId) {
  if (!role || role === "SuperAdmin" || role === "Principal") return true;
  if (role === "Student" || role === "Teacher") return menuId.startsWith("lms-");
  if (role === "Accountant") {
    return menuId.startsWith("fee-") || menuId.startsWith("dues-") || menuId === "scholarships" || menuId === "expenses";
  }
  if (role === "Librarian") return menuId.startsWith("library-");
  if (role === "HRMS") {
    return ["employees", "departments-designations", "leave-requests", "salary-structures", "payroll-processing"].includes(menuId)
      || menuId.startsWith("attendance") || menuId.startsWith("hrms-");
  }
  if (role === "LMS") {
    return menuId.startsWith("lms-") || ["classes-sections", "subjects", "study-materials", "homework-assignments", "question-bank", "examinations", "exam-results"].includes(menuId);
  }
  if (role === "Transport") return menuId.startsWith("transport-");
  return false;
}

function canViewMobileMenu(myPermissions, role, menuId) {
  if (!menuId || menuId === "dashboard") return true;
  if (["SuperAdmin", "Principal"].includes(role) || myPermissions?.isUnrestricted) return true;
  if (myPermissions?.hasCustomPermissions) {
    return (myPermissions.permissions || []).some(
      (entry) => entry.canView && (entry.menuId === menuId || entry.permissionKey?.endsWith(`:${menuId}`)),
    );
  }
  return hasMobileDefaultRoleAccess(role, menuId);
}

function filterMobileEntries(entries = [], myPermissions, role) {
  return entries.flatMap((entry) => {
    if (entry.children || entry.items) {
      const sub = filterMobileEntries(entry.children || entry.items, myPermissions, role);
      return sub.length ? [{ ...entry, ...(entry.children ? { children: sub } : { items: sub }) }] : [];
    }
    return canViewMobileMenu(myPermissions, role, entry.id) ? [entry] : [];
  });
}

function canAccessMobileModule(id, myPermissions, role) {
  if (["SuperAdmin", "Principal"].includes(role) || myPermissions?.isUnrestricted) return true;
  const groups = filterMobileEntries(getMobileNavigation(id), myPermissions, role);
  return groups.some((group) => {
    const items = group.items || group.children;
    if (items) return items.some((entry) => entry.id !== "dashboard");
    return group.id && group.id !== "dashboard";
  });
}

function AppShell() {
  const insets = useSafeAreaInsets();
  const [tab, setTab] = useState("Home");
  const [screen, setScreen] = useState("home");
  const [signedIn, setSignedIn] = useState(false);
  const [account, setAccount] = useState(null);
  const [myPermissions, setMyPermissions] = useState(null);
  const [sessionError, setSessionError] = useState("");
  const [moduleId, setModuleId] = useState("lms");
  const [selectedPage, setSelectedPage] = useState(null);
  const [portalRole, setPortalRole] = useState("Student");
  const [publicPage, setPublicPage] = useState("About");

  useEffect(() => {
    let active = true;
    async function restoreSession() {
      try {
        if (Platform.OS === "web") return;
        const token = await SecureStore.getItemAsync("school-erp-token");
        if (!token) return;
        setApiAccessToken(token);
        const [user, perms] = await Promise.all([
          apiRequest("/api/auth/me"),
          apiRequest("/api/auth/my-permissions").catch(() => null),
        ]);
        if (active) {
          setAccount(user);
          setMyPermissions(perms);
          setSignedIn(true);
        }
      } catch (error) {
        if (active) setSessionError(`Could not restore your sign-in: ${error.message}`);
      }
    }
    restoreSession();
    return () => { active = false; };
  }, []);

  const module = erpModuleCards.find((entry) => entry.id === moduleId);
  const moduleNavigation = useMemo(
    () => filterMobileEntries(getMobileNavigation(moduleId), myPermissions, account?.role),
    [moduleId, myPermissions, account?.role],
  );
  const selectedLabel = screen === "page" ? selectedPage?.label : null;

  async function completeLogin(session, destination) {
    setApiAccessToken(session.accessToken);
    if (Platform.OS !== "web") {
      await SecureStore.setItemAsync("school-erp-token", session.accessToken);
    }
    const perms = await apiRequest("/api/auth/my-permissions").catch(() => null);
    setAccount(session.user);
    setMyPermissions(perms);
    setSignedIn(true);
    setSessionError("");
    if (destination === "admin") {
      setScreen("modules");
      setTab("Modules");
    } else {
      setPortalRole(destination);
      setScreen("portal");
    }
  }

  async function logout() {
    let logoutError = "";
    try {
      if (account) await apiRequest("/api/auth/logout", { method: "POST" });
    } catch (error) {
      logoutError = error.message;
    } finally {
      setApiAccessToken(null);
      if (Platform.OS !== "web") await SecureStore.deleteItemAsync("school-erp-token");
      setSignedIn(false);
      setAccount(null);
      setMyPermissions(null);
      setSelectedPage(null);
      setTab("Home");
      setScreen("home");
    }
    if (logoutError) {
      Alert.alert("Signed out on this device", `The server could not revoke the session: ${logoutError}`);
    }
  }

  function navigateTab(nextTab) {
    setTab(nextTab);
    if (nextTab === "Home") setScreen("home");
    if (nextTab === "Modules") setScreen(signedIn && account?.role && account.role !== "Student" ? "modules" : "login");
    if (nextTab === "Profile") setScreen(signedIn ? "profile" : "login");
  }

  function openModules() {
    setTab("Modules");
    setScreen(signedIn && account?.role && account.role !== "Student" ? "modules" : "login");
  }

  function enterModule(id) {
    setModuleId(id);
    setSelectedPage(null);
    setTab("Modules");
    setScreen("module");
  }

  const headerTitle = screen === "page"
    ? selectedLabel
    : screen === "module"
      ? module?.label
      : screen === "modules"
        ? "School modules"
        : screen === "login"
          ? "ERP sign in"
          : screen === "portal"
            ? `${portalRole} portal`
            : screen === "admission"
              ? "Admission enquiry"
              : screen === "profile"
                ? "Your account"
                    : screen === "public"
                      ? publicPage
                : "Greenfield Academy";

  return (
    <SafeAreaView style={styles.safeRoot} edges={["top"]}>
      <StatusBar barStyle="dark-content" backgroundColor={palette.canvas} />
      <View style={styles.header}>
        {screen !== "home" && screen !== "login" && screen !== "modules" && screen !== "profile" && (
          <Pressable
            accessibilityRole="button"
            accessibilityLabel="Go back"
            onPress={() => screen === "page" ? setScreen("module") : screen === "public" ? setScreen("home") : screen === "admission" ? setScreen("home") : setScreen("modules")}
            style={styles.headerBack}
          >
            <Text style={styles.headerBackText}>‹</Text>
          </Pressable>
        )}
        <View style={styles.brandMark}><Text style={styles.brandMarkText}>G</Text></View>
        <View style={styles.headerCopy}>
          <Text style={styles.headerTitle} numberOfLines={1}>{headerTitle}</Text>
          <Text style={styles.headerSubtitle} numberOfLines={1}>GREENFIELD · SCHOOL ERP</Text>
        </View>
        {signedIn ? (
          <Pressable accessibilityRole="button" onPress={logout} style={styles.headerAction}>
            <Text style={styles.headerActionText}>Sign out</Text>
          </Pressable>
        ) : (
          <Pressable accessibilityRole="button" onPress={openModules} style={styles.headerAction}>
            <Text style={styles.headerActionText}>ERP</Text>
          </Pressable>
        )}
      </View>

      <KeyboardAvoidingView
        style={styles.body}
        behavior={Platform.OS === "ios" ? "padding" : "height"}
        keyboardVerticalOffset={Platform.OS === "ios" ? 8 : 0}
      >
        {screen === "home" && (
          <HomeScreen
            onERP={openModules}
            onAdmission={() => setScreen("admission")}
            onPortal={(role) => { setPortalRole(role); setScreen("portal"); }}
            onPublic={(title) => { setPublicPage(title); setScreen("public"); }}
          />
        )}
        {screen === "login" && (
          <LoginScreen
            expectedRole="Administrator"
            initialError={sessionError}
            onLogin={(session) => completeLogin(session, "admin")}
            onBack={() => { setScreen("home"); setTab("Home"); }}
          />
        )}
        {screen === "modules" && (
          <ModulePicker account={account} myPermissions={myPermissions} onSelect={enterModule} />
        )}
        {screen === "module" && module && (
          <ModuleScreen
            module={module}
            navigation={moduleNavigation}
            onOpenPage={(page) => { setSelectedPage(page); setScreen("page"); }}
          />
        )}
        {screen === "page" && selectedPage && module && (
          <MenuPage
            module={module}
            page={selectedPage}
            onBack={() => setScreen("module")}
          />
        )}
        {screen === "profile" && <ProfileScreen account={account} onLogout={logout} />}
        {screen === "portal" && (
          <PortalScreen
            role={portalRole}
            account={account}
            onLogin={(session, role) => completeLogin(session, role)}
            onBack={() => setScreen("home")}
          />
        )}
        {screen === "admission" && (
          <AdmissionScreen onBack={() => setScreen("home")} />
        )}
        {screen === "public" && (
          <PublicPage title={publicPage} onBack={() => setScreen("home")} onAdmission={() => setScreen("admission")} />
        )}
      </KeyboardAvoidingView>

      <View style={[styles.tabBar, { paddingBottom: Math.max(insets.bottom, 8) }]}>
        {[
          { label: "Home", glyph: "⌂" },
          { label: "Modules", glyph: "▦" },
          { label: "Profile", glyph: "◉" },
        ].map((item) => (
          <Pressable
            key={item.label}
            accessibilityRole="tab"
            accessibilityState={{ selected: tab === item.label }}
            onPress={() => navigateTab(item.label)}
            style={styles.tabItem}
          >
            <Text style={[styles.tabGlyph, tab === item.label && styles.tabSelected]}>{item.glyph}</Text>
            <Text style={[styles.tabLabel, tab === item.label && styles.tabSelected]} numberOfLines={1}>
              {item.label}
            </Text>
          </Pressable>
        ))}
      </View>
    </SafeAreaView>
  );
}

export default function App() {
  return (
    <SafeAreaProvider>
      <AppShell />
    </SafeAreaProvider>
  );
}

function PageScroll({ children, contentStyle }) {
  return (
    <ScrollView
      style={styles.pageScroll}
      contentContainerStyle={[styles.pageContent, contentStyle]}
      keyboardShouldPersistTaps="handled"
      keyboardDismissMode="interactive"
      automaticallyAdjustKeyboardInsets={Platform.OS === "ios"}
      showsVerticalScrollIndicator={false}
      contentInset={{ bottom: 24 }}
      contentInsetAdjustmentBehavior="automatic"
    >
      {children}
    </ScrollView>
  );
}

function HomeScreen({ onERP, onAdmission, onPortal, onPublic }) {
  return (
    <PageScroll>
      <View style={styles.hero}>
        <Text style={styles.eyebrow}>A SCHOOL THAT FEELS LIKE HOME</Text>
        <Text style={styles.heroTitle}>Curious minds.{"\n"}<Text style={styles.heroAccent}>Kind hearts.</Text>{"\n"}Bright futures.</Text>
        <Text style={styles.bodyText}>A caring school community where every learner is encouraged to explore, grow, and find their own way.</Text>
        <PrimaryButton label="Enquire about admission" onPress={onAdmission} />
        <View style={styles.heroStatRow}>
          <StatChip value="1,200+" label="learners" />
          <StatChip value="18:1" label="care ratio" />
          <StatChip value="1998" label="established" />
        </View>
      </View>
      <SectionHeading eyebrow="DISCOVER GREENFIELD" title="Explore our school" />
      <ActionCard title="Our school" detail="Our story, values and community" glyph="G" onPress={() => onPublic("Our school")} />
      <ActionCard title="Learning" detail="Academics, curiosity and student growth" glyph="01" onPress={() => onPublic("Learning")} />
      <ActionCard title="Campus life" detail="Clubs, activities and student life" glyph="02" onPress={() => onPublic("Campus life")} />
      <ActionCard title="News & events" detail="Latest announcements and celebrations" glyph="03" onPress={() => onPublic("News & events")} />
      <SectionHeading eyebrow="YOUR SCHOOL, CONNECTED" title="Choose where to go" />
      <ActionCard title="School ERP" detail="Manage school operations and learning" glyph="▦" onPress={onERP} />
      <ActionCard title="Student portal" detail="Classes, homework, timetable and notices" glyph="✦" onPress={() => onPortal("Student")} />
      <ActionCard title="Teacher portal" detail="Classes, attendance and assignments" glyph="◷" onPress={() => onPortal("Teacher")} />
      <View style={styles.infoCard}>
        <Text style={styles.infoTitle}>Learning that goes places.</Text>
        <Text style={styles.bodyText}>Discover academics, campus life, library resources, transport, and the school community.</Text>
      </View>
    </PageScroll>
  );
}

function StatChip({ value, label }) {
  return <View style={styles.statChip}><Text style={styles.statValue}>{value}</Text><Text style={styles.statLabel}>{label}</Text></View>;
}

function PublicPage({ title, onBack, onAdmission }) {
  const content = {
    "Our school": {
      eyebrow: "A LITTLE ABOUT US",
      heading: "A close-knit school with a big-hearted approach.",
      paragraphs: [
        "Greenfield Academy combines strong foundations with hands-on learning, kind relationships and a culture of curiosity.",
        "Every student is supported to feel seen, try something new and grow into their best self.",
      ],
    },
    Learning: {
      eyebrow: "MORE THAN A CLASSROOM",
      heading: "Learning that goes places.",
      paragraphs: [
        "Students build strong academic foundations through questions, projects, creative activities and meaningful classroom experiences.",
        "The LMS helps teachers share lessons, homework and materials while keeping class learning organised.",
      ],
    },
    "Campus life": {
      eyebrow: "ROOM TO EXPLORE",
      heading: "Every interest deserves a place.",
      paragraphs: [
        "Campus life includes sports, clubs, assemblies, celebrations and opportunities for students to lead and collaborate.",
        "The school community makes space for confidence, creativity and friendships.",
      ],
    },
    "News & events": {
      eyebrow: "WHAT'S HAPPENING",
      heading: "Stay connected with the school.",
      paragraphs: [
        "Examinations, parent meetings, sports days and special events are shared through school announcements.",
        "Use the Student or Teacher portal to receive account-specific notices and schedules.",
      ],
    },
  };
  const page = content[title] || content["Our school"];
  return (
    <PageScroll>
      <Pressable onPress={onBack} style={styles.backLink}>
        <Text style={styles.backLinkText}>‹  School home</Text>
      </Pressable>
      <View style={styles.hero}>
        <Text style={styles.eyebrow}>{page.eyebrow}</Text>
        <Text style={styles.heroTitle}>{page.heading}</Text>
        {page.paragraphs.map((paragraph) => (
          <Text key={paragraph} style={styles.bodyText}>{paragraph}</Text>
        ))}
      </View>
      <ActionCard title="Enquire for admission" detail="Send an admission enquiry to the school" glyph="+" onPress={onAdmission} />
    </PageScroll>
  );
}

function LoginScreen({ onLogin, onBack, expectedRole = "Administrator", initialError = "" }) {
  const [loginId, setLoginId] = useState("");
  const [password, setPassword] = useState("");
  const [showPassword, setShowPassword] = useState(false);
  const [error, setError] = useState(initialError);
  const [loading, setLoading] = useState(false);

  async function submit() {
    setLoading(true);
    setError("");
    try {
      const session = await apiRequest("/api/auth/login", {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify({ username: loginId, password, expectedRole }),
      });
      await onLogin(session);
    } catch (loginError) {
      setError(loginError.message);
    } finally {
      setLoading(false);
    }
  }

  return (
    <PageScroll>
      <View style={styles.loginCard}>
        <View style={styles.loginGlyph}><Text style={styles.loginGlyphText}>✦</Text></View>
        <Text style={styles.eyebrow}>WELCOME BACK</Text>
        <Text style={styles.sectionTitle}>Sign in · {expectedRole}</Text>
        <Text style={styles.bodyText}>Use the login details provided by your school administrator.</Text>
        <Text style={styles.inputLabel}>Login ID</Text>
        <TextInput
          accessibilityLabel="Login ID"
          autoCapitalize="none"
          autoCorrect={false}
          placeholder="Enter your login ID"
          placeholderTextColor="#9aa69e"
          value={loginId}
          onChangeText={setLoginId}
          style={styles.input}
        />
        <Text style={styles.inputLabel}>Password</Text>
        <View style={styles.passwordInputWrap}>
          <TextInput
            accessibilityLabel="Password"
            autoCapitalize="none"
            autoCorrect={false}
            secureTextEntry={!showPassword}
            placeholder="Enter your password"
            placeholderTextColor="#9aa69e"
            value={password}
            onChangeText={setPassword}
            onSubmitEditing={submit}
            style={[styles.input, styles.passwordInput]}
          />
          <Pressable
            accessibilityRole="button"
            accessibilityLabel={showPassword ? "Hide password" : "Show password"}
            onPress={() => setShowPassword((visible) => !visible)}
            style={styles.passwordToggle}
          >
            <Text style={styles.passwordToggleText}>{showPassword ? "◉" : "○"}</Text>
          </Pressable>
        </View>
        {!!error && <Text accessibilityRole="alert" style={styles.errorText}>{error}</Text>}
        <PrimaryButton label={loading ? "Signing in…" : "Sign in"} disabled={loading} onPress={submit} />
        <Pressable onPress={onBack} style={styles.textButton}><Text style={styles.textButtonLabel}>Back to school home</Text></Pressable>
      </View>
    </PageScroll>
  );
}

function ModulePicker({ account, myPermissions, onSelect }) {
  const visibleModules = erpModuleCards.filter((item) => !item.disabled && canAccessMobileModule(item.id, myPermissions, account?.role));
  return (
    <PageScroll>
      <Text style={styles.eyebrow}>GREENFIELD ERP · ADMIN WORKSPACE</Text>
      <Text style={styles.pageTitle}>Your school, connected.</Text>
      <Text style={styles.bodyText}>Choose a module to open its tasks and records.</Text>
      <View style={styles.moduleGrid}>
        {visibleModules.map((item, index) => (
          <Pressable key={item.id} onPress={() => onSelect(item.id)} style={styles.moduleCard}>
            <View style={[styles.moduleGlyph, { backgroundColor: moduleTones[index % moduleTones.length] }]}>
              <Text style={styles.moduleGlyphText}>{moduleGlyphs[item.id] || "◈"}</Text>
            </View>
            <Text style={styles.cardTitle}>{item.label}</Text>
            <Text style={styles.cardDetail}>{item.description}</Text>
            <Text style={styles.moduleArrow}>Open module  ›</Text>
          </Pressable>
        ))}
      </View>
      <View style={styles.infoCard}>
        <Text style={styles.infoTitle}>Administrator workspace</Text>
        <Text style={styles.bodyText}>Signed in as {account?.username}. Access is checked by the API.</Text>
      </View>
    </PageScroll>
  );
}

const moduleTones = ["#e8f2ed", "#edf0f7", "#e7f2ef", "#f7eee7", "#f2edf7", "#eef1e6", "#e8f1f5"];
const moduleGlyphs = {
  setup: "⚙",
  admissions: "✎",
  finance: "₹",
  lms: "▤",
  hrms: "♧",
  communication: "✉",
  transport: "↗",
  library: "▥",
  hostel: "⌂",
  "user-management": "♙",
};

function ModuleScreen({ module, navigation, onOpenPage }) {
  return (
    <PageScroll>
      <Text style={styles.eyebrow}>GREENFIELD ERP · {module.label.toUpperCase()}</Text>
      <Text style={styles.pageTitle}>{module.label} workspace</Text>
      <Text style={styles.bodyText}>Live overview and module tools.</Text>
      <MobileModuleDashboard moduleId={module.id} onNavigatePage={onOpenPage} />
      {navigation.map((group) => (
        <View key={group.label || group.id} style={styles.menuGroup}>
          {!!group.label && <Text style={styles.groupTitle}>{group.label}</Text>}
          {group.items || group.children ? (
            <MenuEntries entries={group.items || group.children} onSelect={onOpenPage} />
          ) : group.id !== "dashboard" && !group.disabled ? <MenuCard item={group} onPress={() => onOpenPage(group)} /> : null}
        </View>
      ))}
    </PageScroll>
  );
}

function MenuEntries({ entries, onSelect, depth = 0 }) {
  return entries?.map((entry) => (
    <View key={entry.id || entry.label} style={depth > 0 ? styles.nestedMenu : null}>
      {entry.children || entry.items ? (
        <View style={styles.subGroup}>
          <Text style={styles.subGroupTitle}>{entry.label}</Text>
          <MenuEntries entries={entry.children || entry.items} onSelect={onSelect} depth={depth + 1} />
        </View>
      ) : entry.id !== "dashboard" && !entry.disabled ? (
        <MenuCard item={entry} onPress={() => onSelect(entry)} />
      ) : null}
    </View>
  ));
}

function MenuCard({ item, onPress }) {
  return (
    <Pressable accessibilityRole="button" onPress={onPress} style={styles.menuCard}>
      <View style={styles.menuGlyph}><Text style={styles.menuGlyphText}>{(item.label || "M").slice(0, 1)}</Text></View>
      <View style={styles.menuCardCopy}>
        <Text style={styles.cardTitle} numberOfLines={2}>{item.label}</Text>
        <Text style={styles.cardDetail}>{item.fields?.length || 0} fields · records</Text>
      </View>
      <Text style={styles.cardArrow}>›</Text>
    </Pressable>
  );
}

function MenuPage({ module, page, onBack }) {
  if (page.id.startsWith("hrms-")) {
    return <HrmsScreen page={page} onBack={onBack} />;
  }
  if (page.id === "lms-student-doubts") {
    return <DoubtScreen role="Teacher" onBack={onBack} />;
  }
  if (page.id === "security-audit-logs") {
    return <AuditScreen moduleId={page.id} onBack={onBack} />;
  }
  if (page.id === "role-menu-permissions") {
    return <RolePermissionsScreen onBack={onBack} />;
  }
  if (page.id === "user-accounts") {
    return <StaffCreateScreen mode="user" onBack={onBack} />;
  }
  if (page.id === "auto-timetable-generation") {
    return <TimetableScreen onBack={onBack} />;
  }
  if (page.id === "recorded-lessons") {
    return <RecordedLessonsScreen page={page} onBack={onBack} />;
  }
  return <RecordManager module={page} parentModule={module} onBack={onBack} />;
}

function RecordManager({ module, parentModule, onBack }) {
  const [records, setRecords] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState("");
  const [notice, setNotice] = useState("");
  const [editing, setEditing] = useState(null);
  const [formOpen, setFormOpen] = useState(false);
  const [values, setValues] = useState({});
  const [saving, setSaving] = useState(false);

  async function loadRecords() {
    setLoading(true);
    setError("");
    try {
      const data = await apiRequest(`/api/erp/${module.id}/records`);
      setRecords(Array.isArray(data) ? data : []);
    } catch (requestError) {
      setError(requestError.message);
    } finally {
      setLoading(false);
    }
  }

  useEffect(() => { loadRecords(); }, [module.id]);

  function createRecord() {
    setEditing(null);
    setValues(Object.fromEntries(module.fields.map((field) => [field.name, field.type === "toggle" ? "false" : ""])));
    setError("");
    setNotice("");
    setFormOpen(true);
  }

  function editRecord(record) {
    setEditing(record);
    setValues(Object.fromEntries(module.fields.map((field) => [field.name, record.fields?.[field.name] || ""])));
    setError("");
    setNotice("");
    setFormOpen(true);
  }

  async function saveRecord() {
    const titleField = module.fields[0];
    const title = String(values[titleField.name] || "").trim();
    if (!title) {
      setError(`${titleField.label} is required.`);
      return;
    }
    setSaving(true);
    setError("");
    try {
      const recordId = editing?.id || editing?.Id || editing?._id;
      await apiRequest(
        `/api/erp/${module.id}/records${recordId ? `/${recordId}` : ""}`,
        {
          method: recordId ? "PUT" : "POST",
          headers: { "Content-Type": "application/json" },
          body: JSON.stringify({ title, status: "Active", fields: values }),
        },
      );
      setFormOpen(false);
      setNotice(`${module.label} saved successfully.`);
      await loadRecords();
    } catch (requestError) {
      setError(requestError.message);
    } finally {
      setSaving(false);
    }
  }

  function deleteRecord(record) {
    const recordId = record.id || record.Id || record._id;
    Alert.alert("Delete record?", `Delete "${record.title}"? This cannot be undone.`, [
      { text: "Cancel", style: "cancel" },
      {
        text: "Delete",
        style: "destructive",
        onPress: async () => {
          try {
            await apiRequest(`/api/erp/${module.id}/records/${recordId}`, { method: "DELETE" });
            setNotice(`${module.label} deleted.`);
            await loadRecords();
          } catch (requestError) {
            setError(requestError.message);
          }
        },
      },
    ]);
  }

  return (
    <PageScroll>
      <Pressable onPress={onBack} style={styles.backLink}><Text style={styles.backLinkText}>‹  {parentModule.label}</Text></Pressable>
      <Text style={styles.eyebrow}>{parentModule.label.toUpperCase()} · WORKSPACE</Text>
      <Text style={styles.pageTitle}>{module.label}</Text>
      <Text style={styles.bodyText}>Create, review, and update this module's records.</Text>
      {module.id.startsWith("roles-") || module.id.startsWith("user-") ? (
        <NoticeCard title="Demo configuration only" body="These records do not provision real accounts or enforce permissions on the API." />
      ) : null}
      {!!notice && <Text style={styles.successText}>{notice}</Text>}
      {!!error && <ErrorCard error={error} onRetry={loadRecords} />}
      {formOpen ? (
        <View style={styles.panel}>
          <Text style={styles.sectionTitle}>{editing ? "Edit record" : "New record"}</Text>
          {module.fields.map((field) => (
            <FormField
              key={field.name}
              field={field}
              value={values[field.name] ?? ""}
              onChange={(value) => setValues((current) => ({ ...current, [field.name]: value }))}
            />
          ))}
          <View style={styles.buttonRow}>
            <SecondaryButton label="Cancel" onPress={() => setFormOpen(false)} />
            <PrimaryButton label={saving ? "Saving…" : "Save record"} disabled={saving} onPress={saveRecord} />
          </View>
        </View>
      ) : (
        <PrimaryButton label="+  Add record" onPress={createRecord} />
      )}
      <View style={styles.recordsHeader}>
        <Text style={styles.sectionTitle}>Saved records</Text>
        <Pressable onPress={loadRecords}><Text style={styles.textButtonLabel}>Refresh</Text></Pressable>
      </View>
      {loading ? <Text style={styles.bodyText}>Loading records…</Text> : records.length === 0 ? (
        <EmptyCard message="No records yet. Add the first record to get started." />
      ) : records.map((record) => (
        <RecordCard key={record.id || record.Id || record._id || record.title} record={record} module={module} onEdit={editRecord} onDelete={deleteRecord} />
      ))}
    </PageScroll>
  );
}

function FormField({ field, value, onChange }) {
  if (field.type === "toggle") {
    const enabled = value === "true";
    return (
      <Pressable accessibilityRole="switch" accessibilityState={{ checked: enabled }} onPress={() => onChange(enabled ? "false" : "true")} style={styles.toggleField}>
        <Text style={styles.inputLabel}>{field.label}</Text>
        <Text style={[styles.toggleValue, enabled && styles.toggleValueOn]}>{enabled ? "On" : "Off"}</Text>
      </Pressable>
    );
  }
  const selected = field.multiple ? String(value).split(", ").filter(Boolean) : [];
  return (
    <View style={styles.fieldWrap}>
      <Text style={styles.inputLabel}>{field.label}{field.required ? " *" : ""}</Text>
      <TextInput
        accessibilityLabel={field.label}
        autoCapitalize={field.type === "email" ? "none" : "sentences"}
        keyboardType={field.type === "number" ? "decimal-pad" : field.type === "email" ? "email-address" : field.type === "tel" ? "phone-pad" : "default"}
        multiline={field.type === "multiline"}
        placeholder={field.options ? "Choose an option or enter a value" : field.label}
        placeholderTextColor="#9aa69e"
        value={value}
        onChangeText={onChange}
        style={field.type === "multiline" ? [styles.input, styles.multilineInput] : styles.input}
      />
      {field.options?.length ? (
        <View style={styles.optionWrap}>
          {field.options.map((option) => {
            const active = field.multiple ? selected.includes(option) : value === option;
            return (
              <Pressable
                key={option}
                onPress={() => {
                  if (field.multiple) {
                    const next = active ? selected.filter((item) => item !== option) : [...selected, option];
                    onChange(next.join(", "));
                  } else {
                    onChange(active ? "" : option);
                  }
                }}
                style={[styles.optionChip, active && styles.optionChipActive]}
              >
                <Text style={[styles.optionText, active && styles.optionTextActive]}>{option}</Text>
              </Pressable>
            );
          })}
        </View>
      ) : null}
    </View>
  );
}

function RolePermissionsScreen({ onBack }) {
  const [users, setUsers] = useState([]);
  const [records, setRecords] = useState([]);
  const [selectedUserId, setSelectedUserId] = useState("");
  const [userSearch, setUserSearch] = useState("");
  const [selectedModuleId, setSelectedModuleId] = useState("");
  const [cloneFromUserId, setCloneFromUserId] = useState("");
  const [permissions, setPermissions] = useState({});
  const [dirty, setDirty] = useState(new Set());
  const [loading, setLoading] = useState(true);
  const [saving, setSaving] = useState(false);
  const [error, setError] = useState("");
  const [notice, setNotice] = useState("");
  const modules = useMemo(() => getRbacModuleMenus(), []);
  const actions = [
    ["canView", "View"],
    ["canCreate", "Create"],
    ["canEdit", "Edit"],
    ["canDelete", "Delete"],
    ["canExport", "Export"],
    ["canApprove", "Approve"],
  ];

  async function loadData() {
    setLoading(true);
    setError("");
    try {
      const [accountsData, permissionData] = await Promise.all([
        apiRequest("/api/auth/accounts?activeOnly=true"),
        apiRequest("/api/erp/role-menu-permissions/records"),
      ]);
      const activeUsers = (Array.isArray(accountsData) ? accountsData : [])
        .filter((account) => account.isActive !== false && account.role !== "SuperAdmin");
      setUsers(activeUsers);
      setRecords(Array.isArray(permissionData) ? permissionData : []);
      setSelectedUserId((current) => (
        current && activeUsers.some((entry) => entry.id === current)
          ? current
          : activeUsers[0]?.id || ""
      ));
      setSelectedModuleId((current) => current || modules[0]?.id || "");
    } catch (requestError) {
      setError(requestError.message);
    } finally {
      setLoading(false);
    }
  }

  useEffect(() => { loadData(); }, []);
  useEffect(() => {
    const saved = {};
    for (const record of records) {
      if (!selectedUserId || record.fields?.userId !== selectedUserId) continue;
      saved[record.fields.permissionKey] = Object.fromEntries(
        actions.map(([key]) => [key, record.fields[key] === "true"]),
      );
    }
    setPermissions(saved);
    setDirty(new Set());
  }, [records, selectedUserId]);

  const selectedUser = users.find((entry) => entry.id === selectedUserId) || null;
  const filteredUsers = users.filter((entry) =>
    `${entry.displayName || ""} ${entry.username} ${entry.role}`.toLowerCase().includes(userSearch.trim().toLowerCase()),
  );
  const activeModule = modules.find((entry) => entry.id === selectedModuleId) || modules[0];
  const visibleMenus = activeModule?.items || [];

  function updatePermission(permissionKey, action, checked) {
    setPermissions((current) => {
      const next = { ...current, [permissionKey]: { ...(current[permissionKey] || {}) } };
      next[permissionKey][action] = checked;
      if (action !== "canView" && checked) next[permissionKey].canView = true;
      if (action === "canView" && !checked) {
        actions.forEach(([actionKey]) => { next[permissionKey][actionKey] = false; });
      }
      return next;
    });
    setDirty((current) => new Set(current).add(permissionKey));
    setNotice("");
  }

  function setViewOnly() {
    setPermissions((current) => {
      const next = { ...current };
      visibleMenus.forEach((menu) => {
        next[menu.id] = Object.fromEntries(actions.map(([key]) => [key, key === "canView"]));
      });
      return next;
    });
    setDirty((current) => new Set([...current, ...visibleMenus.map((menu) => menu.id)]));
  }

  function copyUserPermissions(sourceUserId) {
    const next = { ...permissions };
    const source = {};
    records.forEach((record) => {
      if (record.fields?.userId === sourceUserId) {
        source[record.fields.permissionKey] = record.fields;
      }
    });
    visibleMenus.forEach((menu) => {
      next[menu.id] = Object.fromEntries(actions.map(([action]) => [action, source[menu.id]?.[action] === "true"]));
    });
    setPermissions(next);
    setDirty((current) => new Set([...current, ...visibleMenus.map((menu) => menu.id)]));
    setCloneFromUserId("");
    setNotice("");
  }

  async function savePermissions() {
    if (!selectedUser) return;
    setSaving(true);
    setError("");
    setNotice("");
    const allMenus = modules.flatMap((mod) => mod.items.map((item) => ({ ...item, moduleId: mod.id, moduleName: mod.label })));
    try {
      for (const permissionKey of dirty) {
        const menu = allMenus.find((item) => item.id === permissionKey);
        if (!menu) continue;
        const permission = permissions[permissionKey] || {};
        const existing = records.find((record) =>
          record.fields?.userId === selectedUser.id && record.fields?.permissionKey === permissionKey,
        );
        const recordId = existing?.id || existing?.Id || existing?._id;
        if (!actions.some(([actionKey]) => permission[actionKey]) && recordId) {
          await apiRequest(`/api/erp/role-menu-permissions/records/${recordId}`, { method: "DELETE" });
          continue;
        }
        if (!actions.some(([actionKey]) => permission[actionKey])) continue;
        const fields = {
          userId: selectedUser.id,
          username: selectedUser.username,
          userDisplayName: selectedUser.displayName || selectedUser.username,
          userRole: selectedUser.role,
          roleCode: selectedUser.username,
          roleName: selectedUser.role,
          permissionKey,
          menuId: menu.menuId,
          moduleId: menu.moduleId,
          moduleName: menu.moduleName,
          menuName: menu.label,
          ...Object.fromEntries(actions.map(([key]) => [key, String(Boolean(permission[key]))])),
        };
        await apiRequest(
          `/api/erp/role-menu-permissions/records${recordId ? `/${recordId}` : ""}`,
          {
            method: recordId ? "PUT" : "POST",
            headers: { "Content-Type": "application/json" },
            body: JSON.stringify({ title: menu.label, status: "Active", fields }),
          },
        );
      }
      setNotice(`Permissions saved for ${selectedUser.displayName || selectedUser.username}.`);
      await loadData();
    } catch (requestError) {
      setError(requestError.message);
    } finally {
      setSaving(false);
    }
  }

  return (
    <PageScroll>
      <Pressable onPress={onBack} style={styles.backLink}><Text style={styles.backLinkText}>‹  User & Access Management</Text></Pressable>
      <Text style={styles.eyebrow}>USER & ACCESS · USER PERMISSIONS</Text>
      <Text style={styles.pageTitle}>Menu permissions</Text>
      <NoticeCard title="Live user permissions" body="Only Principal-approved active users appear here. Checked menus and actions apply immediately when that user logs in." />
      {!!notice && <Text style={styles.successText}>{notice}</Text>}
      {!!error && <ErrorCard error={error} onRetry={loadData} />}
      <FieldInput label="Search approved user" value={userSearch} onChangeText={setUserSearch} />
      <Text style={styles.inputLabel}>Selected user</Text>
      <View style={styles.optionWrap}>
        {filteredUsers.map((entry) => (
          <Pressable
            key={entry.id}
            onPress={() => { setSelectedUserId(entry.id); setNotice(""); }}
            style={[styles.optionChip, selectedUserId === entry.id && styles.optionChipActive]}
          >
            <Text style={[styles.optionText, selectedUserId === entry.id && styles.optionTextActive]}>
              {entry.displayName || entry.username} (@{entry.username}) · {entry.role}
            </Text>
          </Pressable>
        ))}
      </View>
      <Text style={styles.inputLabel}>Filter by module</Text>
      <View style={styles.optionWrap}>
        {modules.map((mod) => (
          <Pressable
            key={mod.id}
            onPress={() => setSelectedModuleId(mod.id)}
            style={[styles.optionChip, selectedModuleId === mod.id && styles.optionChipActive]}
          >
            <Text style={[styles.optionText, selectedModuleId === mod.id && styles.optionTextActive]}>{mod.label}</Text>
          </Pressable>
        ))}
      </View>
      {users.length > 1 && (
        <>
          <Text style={styles.inputLabel}>Copy permissions from user (optional)</Text>
          <View style={styles.optionWrap}>
            {users.filter((entry) => entry.id !== selectedUserId).map((entry) => (
              <Pressable key={entry.id} onPress={() => setCloneFromUserId(entry.id)} style={[styles.optionChip, cloneFromUserId === entry.id && styles.optionChipActive]}>
                <Text style={[styles.optionText, cloneFromUserId === entry.id && styles.optionTextActive]}>{entry.displayName || entry.username} (@{entry.username})</Text>
              </Pressable>
            ))}
          </View>
        </>
      )}
      <View style={styles.buttonRow}>
        <SecondaryButton label="Set module view-only" onPress={setViewOnly} />
        <SecondaryButton label="Copy selected user" onPress={() => cloneFromUserId && copyUserPermissions(cloneFromUserId)} />
      </View>
      {loading ? <Text style={styles.bodyText}>Loading approved users and permissions…</Text> : visibleMenus.map((menu) => {
        const permission = permissions[menu.id] || {};
        return (
          <View key={menu.id} style={styles.permissionCard}>
            <Text style={styles.cardTitle}>{menu.label}</Text>
            <View style={styles.permissionActions}>
              {actions.map(([key, label]) => {
                const checked = Boolean(permission[key]);
                const disabled = key !== "canView" && !permission.canView;
                return (
                  <Pressable
                    key={key}
                    accessibilityRole="checkbox"
                    accessibilityState={{ checked, disabled }}
                    disabled={disabled}
                    onPress={() => updatePermission(menu.id, key, !checked)}
                    style={[styles.permissionAction, checked && styles.permissionActionChecked, disabled && styles.permissionActionDisabled]}
                  >
                    <Text style={[styles.permissionMark, checked && styles.optionTextActive]}>{checked ? "✓" : "○"}</Text>
                    <Text style={[styles.permissionLabel, checked && styles.optionTextActive]}>{label}</Text>
                  </Pressable>
                );
              })}
            </View>
          </View>
        );
      })}
      <PrimaryButton label={saving ? "Saving permissions…" : "Save permissions"} disabled={saving || !selectedUser || dirty.size === 0} onPress={savePermissions} />
    </PageScroll>
  );
}

function AccountManagementScreen({ onBack }) {
  const [accounts, setAccounts] = useState([]);
  const [branches, setBranches] = useState([]);
  const [values, setValues] = useState({
    username: "",
    displayName: "",
    password: "",
    role: "Teacher",
    grade: "",
    section: "",
    branchCode: "",
  });
  const [loading, setLoading] = useState(true);
  const [saving, setSaving] = useState(false);
  const [error, setError] = useState("");

  async function loadAccounts() {
    setLoading(true);
    setError("");
    try {
      const [data, contextData] = await Promise.all([
        apiRequest("/api/auth/accounts"),
        apiRequest("/api/erp/context").catch(() => null),
      ]);
      setAccounts(Array.isArray(data) ? data : []);
      if (contextData?.branches) setBranches(contextData.branches);
    } catch (requestError) {
      setError(requestError.message);
    } finally {
      setLoading(false);
    }
  }

  useEffect(() => { loadAccounts(); }, []);

  async function createAccount() {
    setSaving(true);
    setError("");
    try {
      await apiRequest("/api/auth/accounts", {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify(values),
      });
      setValues({ username: "", displayName: "", password: "", role: "Teacher", grade: "", section: "", branchCode: "" });
      await loadAccounts();
      Alert.alert("Account created", "Share the login details with the staff member or student securely.");
    } catch (requestError) {
      setError(requestError.message);
    } finally {
      setSaving(false);
    }
  }

  return (
    <PageScroll>
      <Pressable onPress={onBack} style={styles.backLink}><Text style={styles.backLinkText}>‹  User & Access Management</Text></Pressable>
      <Text style={styles.eyebrow}>USER & ACCESS · SCHOOL ACCOUNTS</Text>
      <Text style={styles.pageTitle}>Create a school login</Text>
      <NoticeCard title="Secure account setup" body="Create staff and student accounts here. Passwords are stored as salted hashes; this screen never lists passwords." />
      <FieldInput label="Login name" value={values.username} onChangeText={(text) => setValues((current) => ({ ...current, username: text }))} />
      <FieldInput label="Full name" value={values.displayName} onChangeText={(text) => setValues((current) => ({ ...current, displayName: text }))} />
      <FieldInput label="Temporary password (12+ characters)" value={values.password} onChangeText={(text) => setValues((current) => ({ ...current, password: text }))} secureTextEntry />
      <Text style={styles.inputLabel}>Account role</Text>
      <View style={styles.optionWrap}>
        {["Principal", "Teacher", "Accountant", "Librarian", "Student", "HRMS", "LMS", "Transport"].map((role) => (
          <Choice key={role} label={role} active={values.role === role} onPress={() => setValues((current) => ({ ...current, role }))} />
        ))}
      </View>
      {branches.length > 0 && (
        <>
          <Text style={styles.inputLabel}>Assigned branch (for attendance geofence)</Text>
          <View style={styles.optionWrap}>
            <Choice label="Default school" active={!values.branchCode} onPress={() => setValues((current) => ({ ...current, branchCode: "" }))} />
            {branches.map((branch) => {
              const code = (branch.code || branch.name).trim();
              return (
                <Choice
                  key={code}
                  label={branch.code ? `${branch.code} · ${branch.name}` : branch.name}
                  active={values.branchCode === code}
                  onPress={() => setValues((current) => ({ ...current, branchCode: code }))}
                />
              );
            })}
          </View>
        </>
      )}
      {["Student", "Teacher"].includes(values.role) && (
        <View style={styles.fieldRow}>
          <FieldInput style={styles.fieldRowItem} label="Grade" value={values.grade} onChangeText={(text) => setValues((current) => ({ ...current, grade: text }))} />
          <FieldInput style={styles.fieldRowItem} label="Section" value={values.section} onChangeText={(text) => setValues((current) => ({ ...current, section: text }))} />
        </View>
      )}
      {!!error && <ErrorCard error={error} onRetry={loadAccounts} />}
      <PrimaryButton label={saving ? "Creating account…" : "Create account"} disabled={saving} onPress={createAccount} />
      <View style={styles.recordsHeader}>
        <Text style={styles.sectionTitle}>School accounts</Text>
        <Pressable onPress={loadAccounts}><Text style={styles.textButtonLabel}>Refresh</Text></Pressable>
      </View>
      {loading ? <Text style={styles.bodyText}>Loading accounts…</Text> : accounts.map((account) => (
        <View key={account.id} style={styles.recordCard}>
          <Text style={styles.recordTitle}>{account.displayName} · {account.role}{account.isActive === false ? " (Waiting approval)" : ""}</Text>
          <Text style={styles.recordDetail}>@{account.username}{account.grade ? ` · Grade ${account.grade} ${account.section || ""}` : ""}{account.branchCode ? ` · Branch ${account.branchCode}` : ""}</Text>
        </View>
      ))}
    </PageScroll>
  );
}

function RecordCard({ record, module, onEdit, onDelete }) {
  const fields = module.fields.filter((field) => record.fields?.[field.name]).slice(0, 3);
  return (
    <View style={styles.recordCard}>
      <Text style={styles.recordTitle}>{record.title || "Untitled record"}</Text>
      {fields.map((field) => (
        <Text key={field.name} style={styles.recordDetail} numberOfLines={2}>
          <Text style={styles.recordDetailStrong}>{field.label}: </Text>{record.fields[field.name]}
        </Text>
      ))}
      <View style={styles.recordActions}>
        <Pressable onPress={() => onEdit(record)}><Text style={styles.textButtonLabel}>Edit</Text></Pressable>
        <Pressable onPress={() => onDelete(record)}><Text style={styles.dangerLabel}>Delete</Text></Pressable>
      </View>
    </View>
  );
}

function AuditScreen({ moduleId, onBack }) {
  const [records, setRecords] = useState([]);
  const [error, setError] = useState("");
  const [loading, setLoading] = useState(true);
  async function load() {
    setLoading(true);
    setError("");
    try {
      const data = await apiRequest(`/api/erp/${moduleId}/records`);
      setRecords(Array.isArray(data) ? data : []);
    } catch (requestError) {
      setError(requestError.message);
    } finally {
      setLoading(false);
    }
  }
  useEffect(() => { load(); }, [moduleId]);
  return (
    <PageScroll>
      <Pressable onPress={onBack} style={styles.backLink}><Text style={styles.backLinkText}>‹  User & Access Management</Text></Pressable>
      <Text style={styles.eyebrow}>USER & ACCESS · SECURITY</Text>
      <Text style={styles.pageTitle}>Login history & audit logs</Text>
      <NoticeCard title="Read-only security history" body="Audit event capture is not connected. This screen only displays records from a future backend audit service." />
      {!!error && <ErrorCard error={error} onRetry={load} />}
      {loading ? <Text style={styles.bodyText}>Loading audit events…</Text> : records.length === 0 ? (
        <EmptyCard message="No audit events have been recorded." />
      ) : records.map((record) => (
        <View key={record.id || record.Id || record.title} style={styles.recordCard}>
          <Text style={styles.recordTitle}>{record.fields?.eventType || record.title || "Audit event"}</Text>
          {["timestamp", "userName", "branchIp", "status", "details"].map((key) => record.fields?.[key] ? <Text key={key} style={styles.recordDetail}>{key}: {record.fields[key]}</Text> : null)}
        </View>
      ))}
    </PageScroll>
  );
}

function TimetableScreen({ onBack }) {
  const [academicYear, setAcademicYear] = useState("2025-26");
  const [periodsPerDay, setPeriodsPerDay] = useState("5");
  const [periodLengthMinutes, setPeriodLengthMinutes] = useState("45");
  const [schoolStartTime, setSchoolStartTime] = useState("09:00");
  const [lunchStartTime, setLunchStartTime] = useState("12:45");
  const [lunchEndTime, setLunchEndTime] = useState("13:00");
  const [schoolDays, setSchoolDays] = useState(["Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday"]);
  const [timetable, setTimetable] = useState(null);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState("");

  async function loadTimetable() {
    setLoading(true);
    setError("");
    try {
      const data = await apiRequest(`/api/lms/timetables?academicYear=${encodeURIComponent(academicYear)}`);
      setTimetable(data.timetable ?? null);
    } catch (requestError) {
      setError(requestError.message);
    } finally {
      setLoading(false);
    }
  }
  useEffect(() => { loadTimetable(); }, [academicYear]);

  async function generate() {
    setLoading(true);
    setError("");
    try {
      setTimetable(await apiRequest("/api/lms/timetables/generate", {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify({
          academicYear,
          schoolDays,
          periodsPerDay: Number(periodsPerDay),
          periodLengthMinutes: Number(periodLengthMinutes),
          schoolStartTime,
          lunchStartTime,
          lunchEndTime,
        }),
      }));
    } catch (requestError) {
      setError(requestError.message);
    } finally {
      setLoading(false);
    }
  }

  return (
    <PageScroll>
      <Pressable onPress={onBack} style={styles.backLink}><Text style={styles.backLinkText}>‹  LMS</Text></Pressable>
      <Text style={styles.eyebrow}>LMS · TIMETABLE</Text>
      <Text style={styles.pageTitle}>Automatic timetable</Text>
      <FieldInput label="Academic year" value={academicYear} onChangeText={setAcademicYear} />
      <View style={styles.fieldRow}>
        <FieldInput style={styles.fieldRowItem} label="Periods per day" value={periodsPerDay} onChangeText={setPeriodsPerDay} keyboardType="number-pad" />
        <FieldInput style={styles.fieldRowItem} label="Period length (min)" value={periodLengthMinutes} onChangeText={setPeriodLengthMinutes} keyboardType="number-pad" />
      </View>
      <View style={styles.fieldRow}>
        <FieldInput style={styles.fieldRowItem} label="School starts" value={schoolStartTime} onChangeText={setSchoolStartTime} />
        <FieldInput style={styles.fieldRowItem} label="Lunch starts" value={lunchStartTime} onChangeText={setLunchStartTime} />
      </View>
      <FieldInput label="Lunch ends" value={lunchEndTime} onChangeText={setLunchEndTime} />
      <Text style={styles.inputLabel}>School days</Text>
      <View style={styles.optionWrap}>
        {["Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday", "Sunday"].map((day) => {
          const active = schoolDays.includes(day);
          return <Pressable key={day} onPress={() => setSchoolDays(active ? schoolDays.filter((item) => item !== day) : [...schoolDays, day])} style={[styles.optionChip, active && styles.optionChipActive]}><Text style={[styles.optionText, active && styles.optionTextActive]}>{day}</Text></Pressable>;
        })}
      </View>
      {!!error && <ErrorCard error={error} onRetry={loadTimetable} />}
      <PrimaryButton label={loading ? "Working…" : "Generate timetable"} disabled={loading} onPress={generate} />
      <Text style={styles.sectionTitle}>Generated schedule</Text>
      {loading && !timetable ? <Text style={styles.bodyText}>Loading timetable…</Text> : timetable ? (
        <View style={styles.panel}><Text style={styles.recordDetail}>Academic year: {timetable.academicYear || academicYear}</Text><Text selectable style={styles.jsonText}>{JSON.stringify(timetable, null, 2)}</Text></View>
      ) : <EmptyCard message="No timetable found for this academic year." />}
    </PageScroll>
  );
}

function RecordedLessonsScreen({ page, onBack, mode = "admin", account }) {
  const cameraRef = useRef(null);
  const [cameraPermission, requestCameraPermission] = useCameraPermissions();
  const [micPermission, requestMicPermission] = useMicrophonePermissions();
  const [lessons, setLessons] = useState([]);
  const [loading, setLoading] = useState(true);
  const [saving, setSaving] = useState(false);
  const [error, setError] = useState("");
  const [formOpen, setFormOpen] = useState(false);
  const [cameraOpen, setCameraOpen] = useState(false);
  const [cameraFacing, setCameraFacing] = useState("back");
  const [recording, setRecording] = useState(false);
  const [recordSeconds, setRecordSeconds] = useState(0);
  const [video, setVideo] = useState(null);
  const [fromDate, setFromDate] = useState("");
  const [toDate, setToDate] = useState("");
  const [values, setValues] = useState({
    title: "",
    grade: account?.grade || "",
    section: account?.section || "",
    subject: "",
    teacher: account?.displayName || "",
    description: "",
  });
  const canUpload = mode !== "student";
  const visibleLessons = lessons.filter((lesson) => {
    if (mode !== "student") return true;
    const uploaded = (lesson.uploadedAtUtc || "").slice(0, 10);
    return (!fromDate || uploaded >= fromDate) && (!toDate || uploaded <= toDate);
  });

  async function loadLessons() {
    setLoading(true);
    setError("");
    try {
      const data = await apiRequest("/api/lms/recorded-lessons");
      setLessons(Array.isArray(data) ? data : []);
    } catch (requestError) {
      setError(requestError.message);
    } finally {
      setLoading(false);
    }
  }
  useEffect(() => { loadLessons(); }, []);

  useEffect(() => {
    if (!recording) return undefined;
    const timer = setInterval(() => setRecordSeconds((sec) => sec + 1), 1000);
    return () => clearInterval(timer);
  }, [recording]);

  async function chooseVideo() {
    const result = await DocumentPicker.getDocumentAsync({ type: "video/*", copyToCacheDirectory: true });
    if (!result.canceled) setVideo(result.assets[0]);
  }

  async function openCameraRecorder() {
    setError("");
    const camResult = cameraPermission?.granted ? cameraPermission : await requestCameraPermission();
    if (!camResult.granted) {
      setError("Camera permission is needed to record a lesson video.");
      return;
    }
    const micResult = micPermission?.granted ? micPermission : await requestMicPermission();
    if (!micResult.granted) {
      setError("Microphone permission is needed to record audio with your lesson video.");
      return;
    }
    setRecordSeconds(0);
    setCameraOpen(true);
  }

  async function startVideoRecording() {
    if (!cameraRef.current || recording) return;
    setError("");
    setRecordSeconds(0);
    setRecording(true);
    try {
      const recorded = await cameraRef.current.recordAsync({
        maxDuration: 1800,
        maxFileSize: 450 * 1024 * 1024,
      });
      if (recorded?.uri) {
        setVideo({
          uri: recorded.uri,
          name: `lesson-${Date.now()}.mp4`,
          mimeType: "video/mp4",
        });
        setCameraOpen(false);
      }
    } catch (recordError) {
      setError(recordError.message);
    } finally {
      setRecording(false);
    }
  }

  function stopVideoRecording() {
    if (cameraRef.current && recording) {
      cameraRef.current.stopRecording();
    }
  }

  async function downloadLesson(lesson) {
    try {
      const extension = lesson.contentType === "video/webm" ? "webm" : lesson.contentType === "video/quicktime" ? "mov" : "mp4";
      const destination = `${FileSystem.documentDirectory}${lesson.id}.${extension}`;
      const result = await FileSystem.downloadAsync(
        `${API_BASE_URL}/api/lms/recorded-lessons/${lesson.id}/video`,
        destination,
        { headers: { Authorization: `Bearer ${getApiAccessToken()}` } },
      );
      if (await Sharing.isAvailableAsync()) {
        await Sharing.shareAsync(result.uri, {
          mimeType: lesson.contentType || "video/mp4",
          dialogTitle: `Save ${lesson.title}`,
        });
      } else {
        Alert.alert("Video downloaded", "The video is saved in this app's documents folder.");
      }
    } catch (downloadError) {
      setError(downloadError.message);
    }
  }

  async function upload() {
    if (!values.title.trim() || !values.grade.trim() || !values.section.trim() || !values.subject.trim() || !video) {
      setError("Lesson title, grade, section, subject, and video are required.");
      return;
    }
    setSaving(true);
    setError("");
    const formData = new FormData();
    Object.entries(values).forEach(([key, value]) => formData.append(key, value));
    formData.append("video", { uri: video.uri, name: video.name || "lesson.mp4", type: video.mimeType || "video/mp4" });
    try {
      await apiRequest("/api/lms/recorded-lessons", { method: "POST", body: formData });
      setFormOpen(false);
      setCameraOpen(false);
      setVideo(null);
      setValues({
        title: "",
        grade: account?.grade || "",
        section: account?.section || "",
        subject: "",
        teacher: account?.displayName || "",
        description: "",
      });
      await loadLessons();
    } catch (requestError) {
      setError(requestError.message);
    } finally {
      setSaving(false);
    }
  }

  function deleteLesson(lesson) {
    Alert.alert("Delete recording?", `Delete "${lesson.title}"?`, [
      { text: "Cancel", style: "cancel" },
      { text: "Delete", style: "destructive", onPress: async () => {
        try {
          await apiRequest(`/api/lms/recorded-lessons/${lesson.id}`, { method: "DELETE" });
          await loadLessons();
        } catch (requestError) {
          setError(requestError.message);
        }
      } },
    ]);
  }

  const formattedTime = `${String(Math.floor(recordSeconds / 60)).padStart(2, "0")}:${String(recordSeconds % 60).padStart(2, "0")}`;

  return (
    <PageScroll>
      <Pressable onPress={onBack} style={styles.backLink}><Text style={styles.backLinkText}>‹  LMS</Text></Pressable>
      <Text style={styles.eyebrow}>LMS · VIDEO LIBRARY</Text>
      <Text style={styles.pageTitle}>{mode === "student" ? "Class videos" : page.label}</Text>
      <Text style={styles.bodyText}>{mode === "student" ? "Watch lessons and save a copy to your device." : "Record a lesson directly with your phone camera or upload an existing video (up to 500 MB)."}</Text>
      {!!error && <ErrorCard error={error} onRetry={loadLessons} />}
      {mode === "student" ? (
        <View style={styles.fieldRow}>
          <FieldInput style={styles.fieldRowItem} label="From (YYYY-MM-DD)" value={fromDate} onChangeText={setFromDate} />
          <FieldInput style={styles.fieldRowItem} label="To (YYYY-MM-DD)" value={toDate} onChangeText={setToDate} />
        </View>
      ) : <PrimaryButton label={formOpen ? "Close upload form" : "Record or upload video"} onPress={() => { setFormOpen(!formOpen); setCameraOpen(false); }} />}
      {formOpen && canUpload && (
        <View style={styles.panel}>
          {cameraOpen ? (
            <View style={styles.cameraPanel}>
              <CameraView ref={cameraRef} style={styles.profileCamera} facing={cameraFacing} mode="video" />
              <Text style={styles.cardDetail}>
                {recording ? `Recording… ${formattedTime} — tap Stop when done.` : "Point your camera and tap Start recording."}
              </Text>
              <View style={styles.buttonRow}>
                {recording ? (
                  <PrimaryButton label={`Stop recording (${formattedTime})`} onPress={stopVideoRecording} />
                ) : (
                  <>
                    <PrimaryButton label="Start recording" onPress={startVideoRecording} />
                    <SecondaryButton
                      label={cameraFacing === "back" ? "Switch to front camera" : "Switch to back camera"}
                      onPress={() => setCameraFacing((facing) => (facing === "back" ? "front" : "back"))}
                    />
                  </>
                )}
              </View>
              {!recording && <SecondaryButton label="Cancel camera" onPress={() => setCameraOpen(false)} />}
            </View>
          ) : (
            <>
              {page.fields.map((field) => <FormField key={field.name} field={field} value={values[field.name] || ""} onChange={(value) => setValues((current) => ({ ...current, [field.name]: value }))} />)}
              <View style={styles.buttonRow}>
                <SecondaryButton label="Record with phone camera" onPress={openCameraRecorder} />
                <SecondaryButton label={video?.name ? `Selected: ${video.name}` : "Choose video file"} onPress={chooseVideo} />
              </View>
              {video && <Text style={styles.successText}>Video ready: {video.name}</Text>}
              <PrimaryButton label={saving ? "Uploading…" : "Upload recording"} disabled={saving} onPress={upload} />
            </>
          )}
        </View>
      )}
      <Text style={styles.sectionTitle}>Recordings</Text>
      {loading ? <Text style={styles.bodyText}>Loading lessons…</Text> : visibleLessons.length === 0 ? <EmptyCard message="No videos found for these dates." /> : visibleLessons.map((lesson) => <LessonCard key={lesson.id} lesson={lesson} canDelete={mode === "admin"} canDownload={mode === "student"} onDelete={deleteLesson} onDownload={downloadLesson} />)}
    </PageScroll>
  );
}

function LessonCard({ lesson, canDelete, canDownload, onDelete, onDownload }) {
  const player = useVideoPlayer(
    {
      uri: `${API_BASE_URL}/api/lms/recorded-lessons/${lesson.id}/video`,
      headers: { Authorization: `Bearer ${getApiAccessToken()}` },
    },
    (videoPlayer) => { videoPlayer.loop = false; },
  );
  return (
    <View style={styles.recordCard}>
      <VideoView player={player} style={styles.lessonVideo} nativeControls allowsFullscreen />
      <Text style={styles.recordTitle}>{lesson.title}</Text>
      <Text style={styles.recordDetail}>{lesson.grade}{lesson.section ? ` · Section ${lesson.section}` : ""} · {lesson.subject}</Text>
      <Text style={styles.recordDetail}>{lesson.teacher || "Teacher"} · {(lesson.size / (1024 * 1024)).toFixed(1)} MB</Text>
      <View style={styles.recordActions}>
        {canDownload && <Pressable onPress={() => onDownload(lesson)}><Text style={styles.textButtonLabel}>Download video</Text></Pressable>}
        {canDelete && <Pressable onPress={() => onDelete(lesson)}><Text style={styles.dangerLabel}>Delete</Text></Pressable>}
      </View>
    </View>
  );
}

function StudentResourcesScreen({ moduleId, label, onBack }) {
  const [records, setRecords] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState("");
  const [answers, setAnswers] = useState({});
  const [quizResults, setQuizResults] = useState({});

  async function submitQuiz(recordId) {
    const selectedOption = answers[recordId];
    if (!selectedOption) return;
    setError("");
    try {
      const result = await apiRequest(`/api/lms/quizzes/${recordId}/attempts`, {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify({ selectedOption }),
      });
      setQuizResults((current) => ({ ...current, [recordId]: result }));
    } catch (requestError) {
      setError(requestError.message);
    }
  }

  async function loadRecords() {
    setLoading(true);
    setError("");
    try {
      const data = await apiRequest(`/api/erp/${moduleId}/records`);
      setRecords(Array.isArray(data) ? data : []);
    } catch (requestError) {
      setError(requestError.message);
    } finally {
      setLoading(false);
    }
  }
  useEffect(() => { loadRecords(); }, [moduleId]);

  return (
    <PageScroll>
      <Pressable onPress={onBack} style={styles.backLink}><Text style={styles.backLinkText}>‹  Student portal</Text></Pressable>
      <Text style={styles.eyebrow}>LEARNING · STUDENT VIEW</Text>
      <Text style={styles.pageTitle}>{label}</Text>
      <Text style={styles.bodyText}>Class materials shared by your teachers.</Text>
      {!!error && <ErrorCard error={error} onRetry={loadRecords} />}
      {loading ? <Text style={styles.bodyText}>Loading class materials…</Text> : records.length === 0 ? <EmptyCard message="No materials have been shared yet." /> : records.map((record) => {
        const fields = record.fields || {};
        const isQuiz = moduleId === "lms-quizzes";
        const options = ["A", "B", "C", "D"].filter((key) => fields[`option${key}`]);
        const selected = answers[record.id];
        return (
          <View key={record.id || record.Id || record.title} style={styles.recordCard}>
            <Text style={styles.recordTitle}>{record.title}</Text>
            <Text style={styles.recordDetail}>{[fields.grade, fields.section, fields.subject].filter(Boolean).join(" · ")}</Text>
            {fields.dueDate ? <Text style={styles.recordDetail}>Due: {fields.dueDate}</Text> : null}
            {fields.availableOn ? <Text style={styles.recordDetail}>Available: {fields.availableOn}</Text> : null}
            {fields.instructions ? <Text style={styles.resourceContent}>{fields.instructions}</Text> : null}
            {fields.content ? <Text selectable style={styles.resourceContent}>{fields.content}</Text> : null}
            {fields.paperContent ? <Text selectable style={styles.resourceContent}>{fields.paperContent}</Text> : null}
            {isQuiz && fields.question ? (
              <View style={styles.quizPanel}>
                <Text style={styles.cardTitle}>{fields.question}</Text>
                {options.map((key) => (
                  <Choice
                    key={key}
                    label={`${key}. ${fields[`option${key}`]}`}
                    active={selected === key}
                    onPress={() => {
                      setAnswers((current) => ({ ...current, [record.id]: key }));
                      setQuizResults((current) => ({ ...current, [record.id]: null }));
                    }}
                  />
                ))}
                <SecondaryButton label="Submit answer" disabled={!selected} onPress={() => submitQuiz(record.id)} />
                {quizResults[record.id] ? <Text style={quizResults[record.id].isCorrect ? styles.successText : styles.errorText}>{quizResults[record.id].isCorrect ? "Correct answer" : "Not correct yet — try again."}</Text> : null}
              </View>
            ) : null}
          </View>
        );
      })}
      {moduleId === "lms-quizzes" ? <NoticeCard title="Quiz submission" body="Your answer is sent to the school API and saved with your student account." /> : null}
    </PageScroll>
  );
}

function ProfileScreen({ account, onLogout }) {
  return (
    <PageScroll>
      <Text style={styles.eyebrow}>ACCOUNT PROFILE</Text>
      <Text style={styles.pageTitle}>Hello, {account?.displayName || account?.username}.</Text>
      <View style={styles.profileCard}>
        <View style={styles.profileAvatar}><Text style={styles.profileAvatarText}>{(account?.displayName || account?.username || "U").slice(0, 2).toUpperCase()}</Text></View>
        <View style={styles.profileCopy}><Text style={styles.cardTitle}>{account?.username}</Text><Text style={styles.cardDetail}>{account?.role} · Greenfield Academy</Text></View>
      </View>
      <NoticeCard title="Authenticated account" body="Your API session is protected and revocable. School administrators create accounts for staff and students." />
      <PrimaryButton label="Sign out" onPress={onLogout} />
      <Text style={styles.serverText}>API endpoint: {API_BASE_URL}</Text>
    </PageScroll>
  );
}

function PortalScreen({ role, account, onLogin, onLogout, onBack }) {
  const [section, setSection] = useState("Dashboard");
  const teacher = role === "Teacher";
  if (!account || account.role !== role) {
    return (
      <LoginScreen
        expectedRole={role}
        onLogin={(session) => onLogin(session, role)}
        onBack={onBack}
      />
    );
  }
  const links = teacher ? [
    "Create profile",
    "Mark attendance",
    "Show attendance status",
    "Upload lesson video",
    "Add class notes",
    "Assign homework",
    "Create paper",
    "MCQs & quizzes",
    "Student doubts",
    "Apply for leave",
  ] : [
    "Learning videos",
    "Notes & materials",
    "Homework",
    "Papers & worksheets",
    "MCQs & quizzes",
    "Ask a doubt",
  ];
  const pageForSection = {
    "Add class notes": "lms-notes",
    "Assign homework": "lms-homework",
    "Create paper": "lms-papers",
    "MCQs & quizzes": "lms-quizzes",
  };
  const goBack = () => setSection("Dashboard");
  if (teacher && section === "Create profile") return <TeacherProfileScreen onBack={goBack} />;
  if (teacher && section === "Mark attendance") return <TeacherAttendanceScreen onBack={goBack} />;
  if (teacher && section === "Show attendance status") return <TeacherAttendanceHistoryScreen onBack={goBack} />;
  if (teacher && section === "Upload lesson video") {
    return <RecordedLessonsScreen page={getMobilePage("lms", "recorded-lessons")} onBack={goBack} mode="teacher" account={account} />;
  }
  if (teacher && section === "Student doubts") return <DoubtScreen role="Teacher" onBack={goBack} />;
  if (teacher && section === "Apply for leave") return <LeaveApplicationScreen role="Teacher" onBack={goBack} />;
  if (teacher && pageForSection[section]) {
    return <RecordManager module={getMobilePage("lms", pageForSection[section])} parentModule={{ label: "LMS" }} onBack={goBack} />;
  }
  if (!teacher && section === "Learning videos") {
    return <RecordedLessonsScreen page={getMobilePage("lms", "recorded-lessons")} onBack={goBack} mode="student" />;
  }
  if (!teacher && section === "Ask a doubt") return <DoubtScreen role="Student" onBack={goBack} />;
  if (!teacher && links.includes(section) && section !== "Dashboard") {
    const collection = lmsStudentCollections.find((item) => item.label === section);
    if (collection) return <StudentResourcesScreen moduleId={collection.id} label={collection.label} onBack={goBack} />;
  }

  return (
    <PageScroll>
      <Text style={styles.eyebrow}>{role.toUpperCase()} PORTAL</Text>
      <Text style={styles.pageTitle}>{teacher ? "Ready to inspire today?" : "Ready for a bright day?"}</Text>
      <Text style={styles.bodyText}>{teacher ? "Classes, attendance and teaching resources in one place." : "Videos, notes, assignments and questions in one place."}</Text>
      <NoticeCard title={`Signed in · ${account.displayName}`} body="Your portal access is connected to your authenticated school account." />
      <View style={styles.infoCard}>
        <Text style={styles.infoTitle}>{account.grade ? `${account.grade} · Section ${account.section || "—"}` : "School portal"}</Text>
        <Text style={styles.bodyText}>This portal uses your authenticated school account. Choose a tool below to load or submit records through the school API.</Text>
      </View>
      <Text style={styles.sectionTitle}>{teacher ? "Teaching tools" : "My learning"}</Text>
      {links.map((link) => <Pressable key={link} onPress={() => setSection(link)} style={styles.menuCard}><Text style={styles.cardTitle}>{link}</Text><Text style={styles.cardArrow}>›</Text></Pressable>)}
    </PageScroll>
  );
}

function AdmissionScreen({ onBack }) {
  const [values, setValues] = useState({ parentName: "", studentName: "", email: "", phone: "", grade: "" });
  const [error, setError] = useState("");
  const [sent, setSent] = useState(false);
  const [submitting, setSubmitting] = useState(false);

  async function submit() {
    const required = ["parentName", "studentName", "email", "phone", "grade"];
    if (required.some((key) => !values[key].trim())) {
      setError("Please complete all fields before submitting.");
      return;
    }
    setSubmitting(true);
    setError("");
    try {
      await apiRequest("/api/admission-enquiries", {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify(values),
      });
      setSent(true);
    } catch (requestError) {
      setError(requestError.message);
    } finally {
      setSubmitting(false);
    }
  }
  return (
    <PageScroll>
      <Pressable onPress={onBack} style={styles.backLink}><Text style={styles.backLinkText}>‹  School home</Text></Pressable>
      <Text style={styles.eyebrow}>ADMISSIONS · 2025–26</Text>
      <Text style={styles.pageTitle}>{sent ? "Thank you for reaching out." : "Start a friendly conversation."}</Text>
      {sent ? <View style={styles.infoCard}><Text style={styles.bodyText}>Your enquiry has been sent to the school. The admissions team will be in touch.</Text></View> : (
        <View style={styles.panel}>
          {[
            ["parentName", "Parent / guardian name"],
            ["studentName", "Student name"],
            ["email", "Email address"],
            ["phone", "Phone number"],
            ["grade", "Grade applying for"],
          ].map(([key, label]) => <FieldInput key={key} label={label} value={values[key]} onChangeText={(text) => setValues((current) => ({ ...current, [key]: text }))} />)}
          {!!error && <Text style={styles.errorText}>{error}</Text>}
          <PrimaryButton label={submitting ? "Sending…" : "Send enquiry"} disabled={submitting} onPress={submit} />
        </View>
      )}
    </PageScroll>
  );
}

function FieldInput({ label, value, onChangeText, keyboardType, secureTextEntry, style }) {
  return (
    <View style={[styles.fieldWrap, style]}>
      <Text style={styles.inputLabel}>{label}</Text>
      <TextInput
        accessibilityLabel={label}
        keyboardType={keyboardType || "default"}
        secureTextEntry={secureTextEntry}
        placeholder={label}
        placeholderTextColor="#9aa69e"
        value={value}
        onChangeText={onChangeText}
        style={styles.input}
      />
    </View>
  );
}

function SectionHeading({ eyebrow, title }) {
  return <View style={styles.sectionHeading}><Text style={styles.eyebrow}>{eyebrow}</Text><Text style={styles.sectionTitle}>{title}</Text></View>;
}

function ActionCard({ title, detail, glyph, onPress }) {
  return (
    <Pressable accessibilityRole="button" onPress={onPress} style={styles.actionCard}>
      <View style={styles.actionGlyph}><Text style={styles.actionGlyphText}>{glyph}</Text></View>
      <View style={styles.actionCopy}><Text style={styles.cardTitle}>{title}</Text><Text style={styles.cardDetail}>{detail}</Text></View>
      <Text style={styles.cardArrow}>›</Text>
    </Pressable>
  );
}

function PrimaryButton({ label, onPress, disabled = false }) {
  return <Pressable accessibilityRole="button" disabled={disabled} onPress={onPress} style={[styles.primaryButton, disabled && styles.buttonDisabled]}><Text style={styles.primaryButtonText}>{label}</Text></Pressable>;
}

function SecondaryButton({ label, onPress, disabled = false }) {
  return <Pressable accessibilityRole="button" disabled={disabled} onPress={onPress} style={[styles.secondaryButton, disabled && styles.buttonDisabled]}><Text style={styles.secondaryButtonText}>{label}</Text></Pressable>;
}

function NoticeCard({ title, body }) {
  return <View style={styles.noticeCard}><Text style={styles.noticeTitle}>{title}</Text><Text style={styles.noticeBody}>{body}</Text></View>;
}

function Choice({ label, active, onPress }) {
  return (
    <Pressable onPress={onPress} style={[styles.optionChip, active && styles.optionChipActive]}>
      <Text style={[styles.optionText, active && styles.optionTextActive]}>{label}</Text>
    </Pressable>
  );
}

function ErrorCard({ error, onRetry }) {
  return <View style={styles.errorCard}><Text style={styles.errorText}>{error}</Text>{onRetry && <Pressable onPress={onRetry}><Text style={styles.textButtonLabel}>Try again</Text></Pressable>}</View>;
}

function EmptyCard({ message }) {
  return <View style={styles.emptyCard}><Text style={styles.emptyGlyph}>◌</Text><Text style={styles.bodyText}>{message}</Text></View>;
}
