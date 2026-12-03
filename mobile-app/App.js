import { useEffect, useMemo, useRef, useState } from "react";
import {
  Alert,
  KeyboardAvoidingView,
  Modal,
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
import { tr, uiText } from "../src/uiLabels.js";
import { convertTrailingAsciiWordOnSpace, shouldEnableHindiTypingForField } from "../src/hindiTyping.js";
import { getMobileNavigation, getMobilePage, lmsStudentCollections } from "./src/mobileNavigation.js";
import { MobileSetupWizard } from "./src/MobileSetupWizard.js";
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

function getMobileScreenPermissions(myPermissions, role, menuId) {
  if (role === "SuperAdmin" || myPermissions?.isUnrestricted) {
    return { canView: true, canCreate: true, canEdit: true, canDelete: true, canExport: true, canApprove: true };
  }
  if (myPermissions?.hasCustomPermissions) {
    const matches = (myPermissions.permissions || []).filter(
      (entry) => entry.menuId === menuId || entry.permissionKey?.endsWith(`:${menuId}`),
    );
    if (!matches.length) {
      return { canView: false, canCreate: false, canEdit: false, canDelete: false, canExport: false, canApprove: false };
    }
    return {
      canView: matches.some((m) => m.canView),
      canCreate: matches.some((m) => m.canCreate),
      canEdit: matches.some((m) => m.canEdit),
      canDelete: matches.some((m) => m.canDelete),
      canExport: matches.some((m) => m.canExport),
      canApprove: matches.some((m) => m.canApprove),
    };
  }
  const allowed = hasMobileDefaultRoleAccess(role, menuId);
  const readOnlyStudent = role === "Student";
  return {
    canView: allowed,
    canCreate: allowed && !readOnlyStudent,
    canEdit: allowed && !readOnlyStudent,
    canDelete: allowed && !readOnlyStudent,
    canExport: allowed && !readOnlyStudent,
    canApprove: allowed && role === "Principal",
  };
}

function buildMobileDynamicOptions(erpContext, currentGrade = "") {
  if (!erpContext) return {};
  const branchLabels = (erpContext.branches || []).map((branch) =>
    branch.code ? `${branch.code} (${branch.name})` : branch.name,
  );
  const matchedSections = currentGrade && erpContext.classSections
    ? Object.entries(erpContext.classSections).find(
        ([cls]) => cls.toLowerCase() === currentGrade.trim().toLowerCase(),
      )?.[1]
    : null;
  const options = {
    branch: branchLabels,
    defaultBranch: branchLabels,
    allowedBranches: branchLabels,
    applicableBranch: branchLabels.length ? ["All branches", ...branchLabels] : [],
    grade: erpContext.classes || [],
    section: matchedSections?.length ? matchedSections : (erpContext.sections || []),
    subject: erpContext.subjects || [],
    teacher: erpContext.teachers || [],
    classTeacher: erpContext.teachers || [],
    employeeName: erpContext.teachers || [],
    manager: erpContext.teachers || [],
    academicYear: erpContext.sessions || [],
    houseName: erpContext.hostelHouses || [],
    hostelName: erpContext.hostelHouses || [],
    routeName: erpContext.transportRoutes || [],
    studentName: (erpContext.students || []).map((student) => student.fullName).filter(Boolean),
  };
  if (erpContext.departments?.length) options.department = erpContext.departments;
  if (erpContext.designations?.length) options.designation = erpContext.designations;
  if (erpContext.roles?.length) options.roleName = erpContext.roles;
  if (erpContext.feeHeads?.length) options.feeType = erpContext.feeHeads;
  return options;
}

function canViewMobileMenu(myPermissions, role, menuId) {
  if (!menuId || menuId === "dashboard") return true;
  return getMobileScreenPermissions(myPermissions, role, menuId).canView;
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
  if (role === "SuperAdmin" || myPermissions?.isUnrestricted) return true;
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
  const [erpContext, setErpContext] = useState(null);
  const [publicSetup, setPublicSetup] = useState(null);
  const [sessionError, setSessionError] = useState("");
  const [moduleId, setModuleId] = useState("lms");
  const [selectedPage, setSelectedPage] = useState(null);
  const [portalRole, setPortalRole] = useState("Student");
  const [publicPage, setPublicPage] = useState("About");
  const [uiLang, setUiLang] = useState("English");
  const [hindiTyping, setHindiTyping] = useState(false);
  const [wizardDismissed, setWizardDismissed] = useState(false);

  function toggleUiLang() {
    setUiLang((curr) => {
      const next = curr === "Hindi" ? "English" : "Hindi";
      if (next === "Hindi") setHindiTyping(true);
      return next;
    });
  }

  function toggleHindiTyping() {
    setHindiTyping((curr) => !curr);
  }

  async function refreshPublicSetup() {
    try {
      setPublicSetup(await apiRequest("/api/public/school-setup"));
    } catch {
      // ignore if offline on launch
    }
  }

  async function refreshErpContext() {
    try {
      const [ctx, perms] = await Promise.all([
        apiRequest("/api/erp/context"),
        apiRequest("/api/auth/my-permissions").catch(() => null),
      ]);
      setErpContext(ctx);
      if (perms) setMyPermissions(perms);
      if (ctx?.systemPreferences?.language === "English" || ctx?.systemPreferences?.language === "Hindi") {
        setUiLang(ctx.systemPreferences.language);
      }
      refreshPublicSetup();
    } catch {
      // ignore
    }
  }

  useEffect(() => {
    refreshPublicSetup();
    let active = true;
    async function restoreSession() {
      try {
        if (Platform.OS === "web") return;
        const token = await SecureStore.getItemAsync("school-erp-token");
        if (!token) return;
        setApiAccessToken(token);
        const [user, perms, ctx] = await Promise.all([
          apiRequest("/api/auth/me"),
          apiRequest("/api/auth/my-permissions").catch(() => null),
          apiRequest("/api/erp/context").catch(() => null),
        ]);
        if (active) {
          setAccount(user);
          setMyPermissions(perms);
          if (ctx) setErpContext(ctx);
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
    const [perms, ctx] = await Promise.all([
      apiRequest("/api/auth/my-permissions").catch(() => null),
      apiRequest("/api/erp/context").catch(() => null),
    ]);
    setAccount(session.user);
    setMyPermissions(perms);
    if (ctx) setErpContext(ctx);
    setSignedIn(true);
    setSessionError("");
    if (destination === "admin") {
      const c = ctx?.checklist || {};
      const setupIncomplete = !(c.hasProfile && c.hasBranch && c.hasSession && c.hasClasses);
      const isSetupRole = session.user?.role === "SuperAdmin" || session.user?.role === "Principal";
      if (isSetupRole && setupIncomplete && !wizardDismissed) {
        setScreen("wizard");
      } else {
        setScreen("modules");
      }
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
      setErpContext(null);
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

  function jumpToMobileScreen(targetModuleId, pageId) {
    setModuleId(targetModuleId);
    setTab("Modules");
    if (!pageId) {
      setSelectedPage(null);
      setScreen("module");
      return;
    }
    const targetPage = getMobilePage(targetModuleId, pageId);
    if (targetPage) {
      setSelectedPage(targetPage);
      setScreen("page");
    } else {
      setSelectedPage(null);
      setScreen("module");
    }
  }

  const activeSchoolName = erpContext?.school?.name || publicSetup?.school?.name || "";
  const activeSessionLabel = erpContext?.activeSession || publicSetup?.activeSession || "";
  const headerTitle = screen === "wizard"
    ? uiText(uiLang, "wizardTitle")
    : screen === "page"
      ? tr(uiLang, selectedLabel)
      : screen === "module"
        ? tr(uiLang, module?.label)
        : screen === "modules"
          ? tr(uiLang, "All modules")
          : screen === "login"
            ? (uiLang === "Hindi" ? "ईआरपी लॉगिन" : "ERP sign in")
            : screen === "portal"
              ? `${portalRole} portal`
              : screen === "admission"
                ? tr(uiLang, "Admission enquiries")
                : screen === "profile"
                  ? (uiLang === "Hindi" ? "आपका खाता" : "Your account")
                  : screen === "public"
                    ? publicPage
                    : (activeSchoolName || tr(uiLang, "School ERP"));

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
        <View style={styles.brandMark}><Text style={styles.brandMarkText}>{(activeSchoolName || "S").slice(0, 1).toUpperCase()}</Text></View>
        <View style={styles.headerCopy}>
          <Text style={styles.headerTitle} numberOfLines={1}>{headerTitle}</Text>
          <Text style={styles.headerSubtitle} numberOfLines={1}>
            {(activeSchoolName || "SCHOOL ERP").toUpperCase()} · {activeSessionLabel || "SCHOOL PORTAL"}
          </Text>
        </View>
        {signedIn ? (
          <Pressable accessibilityRole="button" onPress={logout} style={styles.headerAction}>
            <Text style={styles.headerActionText}>{tr(uiLang, "Sign out")}</Text>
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
            publicSetup={publicSetup}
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
          <ModulePicker
            account={account}
            erpContext={erpContext}
            myPermissions={myPermissions}
            uiLang={uiLang}
            hindiTyping={hindiTyping}
            onToggleLang={toggleUiLang}
            onToggleHindiTyping={toggleHindiTyping}
            onOpenWizard={() => setScreen("wizard")}
            onContextChanged={refreshErpContext}
            onJump={jumpToMobileScreen}
            onSelect={enterModule}
          />
        )}
        {screen === "wizard" && (
          <PageScroll>
            <MobileSetupWizard
              erpContext={erpContext}
              uiLang={uiLang}
              hindiTyping={hindiTyping}
              styles={styles}
              onRefreshContext={refreshErpContext}
              onDone={() => { setWizardDismissed(true); setScreen("modules"); refreshErpContext(); }}
              onSkip={() => { setWizardDismissed(true); setScreen("modules"); }}
            />
          </PageScroll>
        )}
        {screen === "module" && module && (
          <ModuleScreen
            module={module}
            erpContext={erpContext}
            navigation={moduleNavigation}
            uiLang={uiLang}
            onOpenPage={(page) => { setSelectedPage(page); setScreen("page"); }}
          />
        )}
        {screen === "page" && selectedPage && module && (
          <MenuPage
            module={module}
            page={selectedPage}
            account={account}
            erpContext={erpContext}
            myPermissions={myPermissions}
            uiLang={uiLang}
            hindiTyping={hindiTyping}
            onJump={jumpToMobileScreen}
            onContextChanged={refreshErpContext}
            onBack={() => setScreen("module")}
          />
        )}
        {screen === "profile" && <ProfileScreen account={account} erpContext={erpContext} onLogout={logout} />}
        {screen === "portal" && (
          <PortalScreen
            role={portalRole}
            account={account}
            erpContext={erpContext}
            onLogin={(session, role) => completeLogin(session, role)}
            onBack={() => setScreen("home")}
          />
        )}
        {screen === "admission" && (
          <AdmissionScreen publicSetup={publicSetup} onBack={() => setScreen("home")} />
        )}
        {screen === "public" && (
          <PublicPage title={publicPage} publicSetup={publicSetup} onBack={() => setScreen("home")} onAdmission={() => setScreen("admission")} />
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

function HomeScreen({ publicSetup, onERP, onAdmission, onPortal, onPublic }) {
  const schoolName = publicSetup?.school?.name || "Our School";
  return (
    <PageScroll>
      <View style={styles.hero}>
        <Text style={styles.eyebrow}>A SCHOOL THAT FEELS LIKE HOME</Text>
        <Text style={styles.heroTitle}>Curious minds.{"\n"}<Text style={styles.heroAccent}>Kind hearts.</Text>{"\n"}Bright futures.</Text>
        <Text style={styles.bodyText}>Welcome to {schoolName}. A caring school community where every learner is encouraged to explore, grow, and find their own way.</Text>
        <PrimaryButton label="Enquire about admission" onPress={onAdmission} />
        <View style={styles.heroStatRow}>
          <StatChip value="1,200+" label="learners" />
          <StatChip value="18:1" label="care ratio" />
          <StatChip value="1998" label="established" />
        </View>
      </View>
      <SectionHeading eyebrow={`DISCOVER ${schoolName.toUpperCase()}`} title="Explore our school" />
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

function PublicPage({ title, publicSetup, onBack, onAdmission }) {
  const schoolName = publicSetup?.school?.name || "Our School";
  const content = {
    "Our school": {
      eyebrow: "A LITTLE ABOUT US",
      heading: "A close-knit school with a big-hearted approach.",
      paragraphs: [
        `${schoolName} combines strong foundations with hands-on learning, kind relationships and a culture of curiosity.`,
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

function ModulePicker({ account, erpContext, myPermissions, uiLang = "English", hindiTyping = false, onToggleLang, onToggleHindiTyping, onOpenWizard, onContextChanged, onJump, onSelect }) {
  const [showAddons, setShowAddons] = useState(false);
  const [demoBusy, setDemoBusy] = useState(false);
  const [demoMsg, setDemoMsg] = useState("");
  const visibleModules = (showAddons ? erpModuleCards : erpModuleCards.filter((item) => !item.optional))
    .filter((item) => !item.disabled && canAccessMobileModule(item.id, myPermissions, account?.role));
  const schoolLabel = (erpContext?.school?.name || tr(uiLang, "School ERP")).toUpperCase();
  const sessionLabel = erpContext?.activeSession || tr(uiLang, "Setup pending").toUpperCase();
  const canRunWizard = account?.role === "SuperAdmin" || account?.role === "Principal" || canAccessMobileModule("setup", myPermissions, account?.role);

  async function toggleDemoData(clear) {
    if (demoBusy) return;
    setDemoBusy(true);
    setDemoMsg("");
    try {
      const res = await apiRequest("/api/setup/demo-data", { method: clear ? "DELETE" : "POST" });
      setDemoMsg(res?.message || (clear ? "Demo data cleared." : "Sample demo data loaded."));
      onContextChanged?.();
    } catch (err) {
      setDemoMsg(err.message || "Demo action failed.");
    } finally {
      setDemoBusy(false);
    }
  }

  return (
    <PageScroll>
      <View style={styles.wizardHeaderRow}>
        <View style={{ flex: 1 }}>
          <Text style={styles.eyebrow}>{schoolLabel} · {sessionLabel}</Text>
          <Text style={styles.pageTitle}>{uiText(uiLang, "chooseModuleTitle")}</Text>
        </View>
        <View style={{ flexDirection: "row", gap: 6 }}>
          {onToggleHindiTyping && (
            <Pressable onPress={onToggleHindiTyping} style={[styles.optionChip, hindiTyping && styles.optionChipActive]}>
              <Text style={[styles.optionText, hindiTyping && styles.optionTextActive]}>{hindiTyping ? "अ हिं टाइप ✓" : "अ टाइप"}</Text>
            </Pressable>
          )}
          <Pressable onPress={onToggleLang} style={[styles.optionChip, uiLang === "Hindi" && styles.optionChipActive]}>
            <Text style={[styles.optionText, uiLang === "Hindi" && styles.optionTextActive]}>{uiLang === "Hindi" ? "EN / हिं ✓" : "EN / हिं"}</Text>
          </Pressable>
        </View>
      </View>
      <Text style={styles.bodyText}>{uiText(uiLang, "chooseModuleSub")}</Text>

      <View style={styles.panel}>
        <Text style={styles.cardTitle}>{uiText(uiLang, "roleQuickHeading")} ({account?.role || "Staff"})</Text>
        <View style={styles.optionWrap}>
          {canRunWizard && (
            <Pressable onPress={onOpenWizard} style={[styles.optionChip, styles.optionChipActive]}>
              <Text style={[styles.optionText, styles.optionTextActive]}>✦ {uiText(uiLang, "wizardTitle")}</Text>
            </Pressable>
          )}
          {canAccessMobileModule("hrms", myPermissions, account?.role) && (
            <Pressable onPress={() => onJump("hrms", "hrms-verify-teachers")} style={styles.optionChip}>
              <Text style={styles.optionText}>{tr(uiLang, "Verify teachers")} ({erpContext?.pendingApprovalsCount || 0})</Text>
            </Pressable>
          )}
          {canAccessMobileModule("finance", myPermissions, account?.role) && (
            <Pressable onPress={() => onJump("finance", "fee-collection")} style={styles.optionChip}>
              <Text style={styles.optionText}>{tr(uiLang, "Fee collection & receipts")}</Text>
            </Pressable>
          )}
          {canAccessMobileModule("lms", myPermissions, account?.role) && (
            <Pressable onPress={() => onJump("lms", "auto-timetable-generation")} style={styles.optionChip}>
              <Text style={styles.optionText}>{tr(uiLang, "Class timetable")}</Text>
            </Pressable>
          )}
          {account?.role === "SuperAdmin" && (
            <>
              <Pressable onPress={() => onJump("user-management", "role-menu-permissions")} style={styles.optionChip}>
                <Text style={styles.optionText}>{tr(uiLang, "Menu permissions")}</Text>
              </Pressable>
              <Pressable disabled={demoBusy} onPress={() => toggleDemoData(Boolean(erpContext?.hasDemoData))} style={styles.optionChip}>
                <Text style={styles.optionText}>
                  {demoBusy ? tr(uiLang, "Saving...") : erpContext?.hasDemoData ? tr(uiLang, "Clear Demo Data") : tr(uiLang, "Load Sample Demo Data")}
                </Text>
              </Pressable>
            </>
          )}
        </View>
        {!!demoMsg && <Text style={styles.successText}>{demoMsg}</Text>}
      </View>

      <Pressable onPress={() => setShowAddons((v) => !v)} style={[styles.secondaryButton, { marginBottom: 10 }]}>
        <Text style={styles.secondaryButtonText}>{showAddons ? tr(uiLang, "Hide extra tools (Transport, Library, Hostel)") : tr(uiLang, "Show extra tools (Transport, Library, Hostel)")}</Text>
      </Pressable>

      <View style={styles.moduleGrid}>
        {visibleModules.map((item, index) => (
          <Pressable key={item.id} onPress={() => onSelect(item.id)} style={styles.moduleCard}>
            <View style={[styles.moduleGlyph, { backgroundColor: moduleTones[index % moduleTones.length] }]}>
              <Text style={styles.moduleGlyphText}>{moduleGlyphs[item.id] || "◈"}</Text>
            </View>
            <Text style={styles.cardTitle}>{tr(uiLang, item.label)}</Text>
            <Text style={styles.cardDetail}>{tr(uiLang, item.description)}</Text>
            <Text style={styles.moduleArrow}>{tr(uiLang, "Open module  ›")}</Text>
          </Pressable>
        ))}
      </View>
      <View style={styles.infoCard}>
        <Text style={styles.infoTitle}>{tr(uiLang, "Administrator workspace")}</Text>
        <Text style={styles.bodyText}>{uiLang === "Hindi" ? `लॉगिन यूज़र: ${account?.username}` : `Signed in as ${account?.username}. Access is checked by the API.`}</Text>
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

function ModuleScreen({ module, erpContext, navigation, uiLang = "English", onOpenPage }) {
  const schoolLabel = (erpContext?.school?.name || tr(uiLang, "School ERP")).toUpperCase();
  return (
    <PageScroll>
      <Text style={styles.eyebrow}>{schoolLabel} · {tr(uiLang, module.label).toUpperCase()}</Text>
      <Text style={styles.pageTitle}>{tr(uiLang, `${module.label} workspace`)}</Text>
      <Text style={styles.bodyText}>{tr(uiLang, "Live overview and module tools.")}</Text>
      <MobileModuleDashboard moduleId={module.id} uiLang={uiLang} onNavigatePage={onOpenPage} />
      {navigation.map((group) => (
        <View key={group.label || group.id} style={styles.menuGroup}>
          {!!group.label && <Text style={styles.groupTitle}>{tr(uiLang, group.label)}</Text>}
          {group.items || group.children ? (
            <MenuEntries entries={group.items || group.children} uiLang={uiLang} onSelect={onOpenPage} />
          ) : group.id !== "dashboard" && !group.disabled ? <MenuCard item={group} uiLang={uiLang} onPress={() => onOpenPage(group)} /> : null}
        </View>
      ))}
    </PageScroll>
  );
}

function MenuEntries({ entries, uiLang = "English", onSelect, depth = 0 }) {
  return entries?.map((entry) => (
    <View key={entry.id || entry.label} style={depth > 0 ? styles.nestedMenu : null}>
      {entry.children || entry.items ? (
        <View style={styles.subGroup}>
          <Text style={styles.subGroupTitle}>{tr(uiLang, entry.label)}</Text>
          <MenuEntries entries={entry.children || entry.items} uiLang={uiLang} onSelect={onSelect} depth={depth + 1} />
        </View>
      ) : entry.id !== "dashboard" && !entry.disabled ? (
        <MenuCard item={entry} uiLang={uiLang} onPress={() => onSelect(entry)} />
      ) : null}
    </View>
  ));
}

function MenuCard({ item, uiLang = "English", onPress }) {
  return (
    <Pressable accessibilityRole="button" onPress={onPress} style={styles.menuCard}>
      <View style={styles.menuGlyph}><Text style={styles.menuGlyphText}>{(tr(uiLang, item.label) || "M").slice(0, 1)}</Text></View>
      <View style={styles.menuCardCopy}>
        <Text style={styles.cardTitle} numberOfLines={2}>{tr(uiLang, item.label)}</Text>
        <Text style={styles.cardDetail}>{item.fields?.length || 0} {uiLang === "Hindi" ? "फ़ील्ड · रिकॉर्ड" : "fields · records"}</Text>
      </View>
      <Text style={styles.cardArrow}>›</Text>
    </Pressable>
  );
}

function MenuPage({ module, page, account, erpContext, myPermissions, uiLang = "English", hindiTyping = false, onJump, onContextChanged, onBack }) {
  const perms = getMobileScreenPermissions(myPermissions, account?.role, page.id);
  if (!perms.canView) {
    return (
      <PageScroll>
        <Pressable onPress={onBack} style={styles.backLink}><Text style={styles.backLinkText}>‹  {tr(uiLang, module.label)}</Text></Pressable>
        <NoticeCard title={uiLang === "Hindi" ? "अनुमति सीमित" : "Access restricted"} body={uiLang === "Hindi" ? `आपको ${tr(uiLang, page.label)} देखने की अनुमति नहीं है।` : `You do not have view permission for ${page.label}.`} />
      </PageScroll>
    );
  }
  if (page.id.startsWith("hrms-")) {
    return <HrmsScreen page={page} perms={perms} uiLang={uiLang} hindiTyping={hindiTyping} onBack={onBack} />;
  }
  if (page.id === "lms-student-doubts") {
    return <DoubtScreen role="Teacher" uiLang={uiLang} onBack={onBack} />;
  }
  if (page.id === "security-audit-logs") {
    return <AuditScreen moduleId={page.id} uiLang={uiLang} onBack={onBack} />;
  }
  if (page.id === "role-menu-permissions") {
    return <RolePermissionsScreen uiLang={uiLang} onBack={onBack} />;
  }
  if (page.id === "user-accounts") {
    return <StaffCreateScreen mode="user" perms={perms} uiLang={uiLang} hindiTyping={hindiTyping} onBack={onBack} />;
  }
  if (page.id === "auto-timetable-generation") {
    return <TimetableScreen perms={perms} erpContext={erpContext} uiLang={uiLang} onJump={onJump} onBack={onBack} />;
  }
  if (page.id === "recorded-lessons") {
    return <RecordedLessonsScreen page={page} perms={perms} erpContext={erpContext} uiLang={uiLang} onBack={onBack} />;
  }
  return <RecordManager module={page} parentModule={module} erpContext={erpContext} uiLang={uiLang} hindiTyping={hindiTyping} onJump={onJump} onContextChanged={onContextChanged} perms={perms} onBack={onBack} />;
}

function RecordManager({ module, parentModule, erpContext, uiLang = "English", hindiTyping = false, onJump, onContextChanged, perms, onBack }) {
  const [records, setRecords] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState("");
  const [notice, setNotice] = useState("");
  const [editing, setEditing] = useState(null);
  const [formOpen, setFormOpen] = useState(false);
  const [values, setValues] = useState({});
  const [search, setSearch] = useState("");
  const [page, setPage] = useState(1);
  const [pageSize] = useState(8);
  const [saving, setSaving] = useState(false);
  const [student360, setStudent360] = useState(null);
  const [student360Loading, setStudent360Loading] = useState(false);
  const [student360Data, setStudent360Data] = useState({ fees: [], library: [], transport: [], hostel: [] });

  async function openStudent360(record) {
    setStudent360(record);
    setStudent360Loading(true);
    setStudent360Data({ fees: [], library: [], transport: [], hostel: [] });
    const name = (record.fields?.fullName || record.title || "").trim().toLowerCase();
    const num = (record.fields?.studentNumber || "").trim().toLowerCase();
    const matches = (item) => {
      const hay = `${item.title || ""} ${Object.values(item.fields || {}).join(" ")}`.toLowerCase();
      return (name && hay.includes(name)) || (num && hay.includes(num));
    };
    try {
      const [fees, library, transport, hostel] = await Promise.all([
        apiRequest("/api/erp/fee-collection/records").catch(() => []),
        apiRequest("/api/erp/library-issue/records").catch(() => []),
        apiRequest("/api/erp/transport-student-allocation/records").catch(() => []),
        apiRequest("/api/erp/hostel-allotment/records").catch(() => []),
      ]);
      setStudent360Data({
        fees: (Array.isArray(fees) ? fees : []).filter(matches),
        library: (Array.isArray(library) ? library : []).filter(matches),
        transport: (Array.isArray(transport) ? transport : []).filter(matches),
        hostel: (Array.isArray(hostel) ? hostel : []).filter(matches),
      });
    } finally {
      setStudent360Loading(false);
    }
  }

  function handleMobileFieldChange(fieldName, value) {
    setValues((current) => {
      const next = { ...current, [fieldName]: value };
      if (module.id === "fee-collection" && (fieldName === "studentName" || fieldName === "grade")) {
        let targetGrade = next.grade || "";
        if (fieldName === "studentName" && erpContext?.students?.length) {
          const matchedStudent = erpContext.students.find(
            (s) => s.fullName?.toLowerCase() === String(value || "").trim().toLowerCase(),
          );
          if (matchedStudent) {
            if (matchedStudent.grade) {
              targetGrade = matchedStudent.grade;
              next.grade = matchedStudent.grade;
            }
            if (matchedStudent.branch && Object.hasOwn(next, "branch")) {
              next.branch = matchedStudent.branch;
            }
          }
        }
        if (targetGrade && erpContext?.feePlans?.length && (!current.amountPaid || fieldName === "studentName" || fieldName === "grade")) {
          const matchedPlan = erpContext.feePlans.find(
            (p) => p.grade?.toLowerCase() === targetGrade.trim().toLowerCase(),
          ) || erpContext.feePlans[0];
          if (matchedPlan?.amount) {
            next.amountPaid = String(matchedPlan.amount);
          }
        }
      }
      return next;
    });
  }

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
    if (perms && !perms.canCreate) {
      setError("View only: you do not have permission to create records.");
      return;
    }
    const defaults = Object.fromEntries(module.fields.map((field) => [field.name, field.type === "toggle" ? "false" : ""]));
    if (erpContext?.activeSession && Object.hasOwn(defaults, "academicYear")) {
      defaults.academicYear = erpContext.activeSession;
    }
    if (module.id === "fee-collection" && Object.hasOwn(defaults, "receiptNumber")) {
      const feePrefix = (erpContext?.systemPreferences?.feeReceiptPrefix || "REC-").trim();
      defaults.receiptNumber = `${feePrefix}${new Date().getFullYear()}-${String(records.length + 1).padStart(3, "0")}`;
    }
    setEditing(null);
    setValues(defaults);
    setError("");
    setNotice("");
    setFormOpen(true);
  }

  function editRecord(record) {
    if (perms && !perms.canEdit) {
      setError("View only: you do not have permission to edit records.");
      return;
    }
    setEditing(record);
    setValues(Object.fromEntries(module.fields.map((field) => [field.name, record.fields?.[field.name] || ""])));
    setError("");
    setNotice("");
    setFormOpen(true);
  }

  async function saveRecord() {
    if (editing ? (perms && !perms.canEdit) : (perms && !perms.canCreate)) {
      setError("View only: you do not have permission to save records.");
      return;
    }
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
      onContextChanged?.();
    } catch (requestError) {
      setError(requestError.message);
    } finally {
      setSaving(false);
    }
  }

  function deleteRecord(record) {
    if (perms && !perms.canDelete) {
      setError("View only: you do not have permission to delete records.");
      return;
    }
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
            onContextChanged?.();
          } catch (requestError) {
            setError(requestError.message);
          }
        },
      },
    ]);
  }

  const mobileDynamicOptions = buildMobileDynamicOptions(erpContext, values.grade || values.className);
  const filtered = records.filter((record) =>
    `${record.title} ${Object.values(record.fields || {}).join(" ")}`.toLowerCase().includes(search.trim().toLowerCase()),
  );
  const totalPages = Math.max(1, Math.ceil(filtered.length / pageSize));
  const currentPage = Math.min(page, totalPages);
  const paged = filtered.slice((currentPage - 1) * pageSize, currentPage * pageSize);

  const readOnly = Boolean(perms && !perms.canCreate && !perms.canEdit && !perms.canDelete);
  return (
    <PageScroll>
      <Pressable onPress={onBack} style={styles.backLink}><Text style={styles.backLinkText}>‹  {tr(uiLang, parentModule.label)}</Text></Pressable>
      <Text style={styles.eyebrow}>{tr(uiLang, parentModule.label).toUpperCase()} · {uiLang === "Hindi" ? "कार्यक्षेत्र" : "WORKSPACE"}</Text>
      <Text style={styles.pageTitle}>{tr(uiLang, module.label)}</Text>
      <Text style={styles.bodyText}>{tr(uiLang, "Create, review, and update this module's records.")}</Text>
      {readOnly && <NoticeCard title={uiText(uiLang, "viewOnlyBannerTitle")} body={uiText(uiLang, "viewOnlyBannerBody")} />}
      {!!notice && <Text style={styles.successText}>{notice}</Text>}
      {!!error && <ErrorCard error={error} onRetry={loadRecords} />}
      {formOpen && (editing ? (!perms || perms.canEdit) : (!perms || perms.canCreate)) ? (
        <View style={styles.panel}>
          <Text style={styles.sectionTitle}>{editing ? (uiLang === "Hindi" ? "रिकॉर्ड संपादित करें" : "Edit record") : (uiLang === "Hindi" ? "नया रिकॉर्ड" : "New record")}</Text>
          {hindiTyping && <Text style={styles.cardDetail}>अ हिंदी टाइपिंग चालू (जैसे: rahul + Space = राहुल)</Text>}
          {module.fields.map((field) => (
            <FormField
              key={field.name}
              field={field}
              uiLang={uiLang}
              hindiTyping={hindiTyping}
              optionsOverride={Object.hasOwn(mobileDynamicOptions, field.name) ? mobileDynamicOptions[field.name] : undefined}
              value={values[field.name] ?? ""}
              onGoToSetup={onJump ? () => onJump("setup", null) : undefined}
              onChange={(value) => handleMobileFieldChange(field.name, value)}
            />
          ))}
          <View style={styles.buttonRow}>
            <SecondaryButton label={tr(uiLang, "Cancel")} onPress={() => setFormOpen(false)} />
            <PrimaryButton label={saving ? tr(uiLang, "Saving...") : tr(uiLang, "Save record")} disabled={saving || (editing ? (perms && !perms.canEdit) : (perms && !perms.canCreate))} onPress={saveRecord} />
          </View>
        </View>
      ) : (
        <PrimaryButton label={`+  ${tr(uiLang, "Add record")}`} disabled={Boolean(perms && !perms.canCreate)} onPress={createRecord} />
      )}
      <View style={styles.recordsHeader}>
        <Text style={styles.sectionTitle}>{uiLang === "Hindi" ? `सेव किए गए रिकॉर्ड (${filtered.length})` : `Saved records (${filtered.length})`}</Text>
        <Pressable onPress={loadRecords}><Text style={styles.textButtonLabel}>{tr(uiLang, "Refresh")}</Text></Pressable>
      </View>
      <TextInput
        value={search}
        onChangeText={(text) => { setSearch(text); setPage(1); }}
        placeholder={tr(uiLang, `Search ${module.label.toLowerCase()}...`)}
        placeholderTextColor="#9aa69e"
        style={styles.searchBox}
      />
      {loading ? <Text style={styles.bodyText}>{uiLang === "Hindi" ? "रिकॉर्ड लोड हो रहे हैं…" : "Loading records…"}</Text> : filtered.length === 0 ? (
        <EmptyCard message={records.length ? (uiLang === "Hindi" ? "खोज के अनुसार कोई रिकॉर्ड नहीं मिला।" : "No records match your search.") : (uiLang === "Hindi" ? "अभी कोई रिकॉर्ड नहीं है। नया रिकॉर्ड जोड़ें।" : "No records yet. Add the first record to get started.")} />
      ) : paged.map((record) => (
        <RecordCard
          key={record.id || record.Id || record._id || record.title}
          record={record}
          module={module}
          uiLang={uiLang}
          canEdit={!perms || perms.canEdit}
          canDelete={!perms || perms.canDelete}
          onView360={module.id === "student-directory" ? openStudent360 : undefined}
          onEdit={editRecord}
          onDelete={deleteRecord}
        />
      ))}
      {filtered.length > pageSize ? (
        <View style={styles.paginationBar}>
          <SecondaryButton label={tr(uiLang, "Previous")} disabled={currentPage <= 1} onPress={() => setPage((c) => Math.max(1, c - 1))} />
          <Text style={styles.pageLabel}>{uiLang === "Hindi" ? `पेज ${currentPage} / ${totalPages}` : `Page ${currentPage} of ${totalPages}`}</Text>
          <SecondaryButton label={tr(uiLang, "Next")} disabled={currentPage >= totalPages} onPress={() => setPage((c) => Math.min(totalPages, c + 1))} />
        </View>
      ) : null}
      <Modal visible={Boolean(student360)} transparent animationType="fade" onRequestClose={() => setStudent360(null)}>
        <View style={styles.modalBackdrop}>
          <View style={styles.modalCard}>
            <View style={styles.modalHeaderRow}>
              <Text style={styles.sectionTitle}>{tr(uiLang, "Student 360° Summary")}</Text>
              <Pressable onPress={() => setStudent360(null)}><Text style={styles.textButtonLabel}>{uiLang === "Hindi" ? "बंद करें" : "Close"}</Text></Pressable>
            </View>
            {student360 && (
              <ScrollView style={{ maxHeight: 380 }}>
                <Text style={styles.recordTitle}>{student360.fields?.fullName || student360.title}</Text>
                <Text style={styles.recordDetail}>{tr(uiLang, "Student ID")}: {student360.fields?.studentNumber || "—"} · {student360.fields?.grade || "—"} ({student360.fields?.section || "—"})</Text>
                <Text style={styles.recordDetail}>{tr(uiLang, "Parent / guardian")}: {student360.fields?.guardian || "—"} · {student360.fields?.phone || "—"}</Text>
                {student360Loading ? <Text style={styles.bodyText}>{uiLang === "Hindi" ? "जानकारी लोड हो रही है…" : "Loading linked records…"}</Text> : (
                  <>
                    <Text style={[styles.cardTitle, { marginTop: 10 }]}>{uiLang === "Hindi" ? "फीस रसीदें" : "Fee Receipts"} ({student360Data.fees.length})</Text>
                    {student360Data.fees.length ? student360Data.fees.slice(0, 3).map((f) => <Text key={f.id} style={styles.recordDetail}>• {f.fields?.receiptNumber || f.title}: {f.fields?.amountPaid || "—"}</Text>) : <Text style={styles.bodyText}>{uiLang === "Hindi" ? "कोई फीस रसीद नहीं मिली।" : "No fee receipts yet."}</Text>}
                    <Text style={[styles.cardTitle, { marginTop: 8 }]}>{tr(uiLang, "Library")} ({student360Data.library.length})</Text>
                    {student360Data.library.length ? student360Data.library.slice(0, 3).map((l) => <Text key={l.id} style={styles.recordDetail}>• {l.fields?.bookTitle || l.title} ({tr(uiLang, l.fields?.status || "Issued")})</Text>) : <Text style={styles.bodyText}>{uiLang === "Hindi" ? "कोई किताब जारी नहीं।" : "No books issued."}</Text>}
                    <Text style={[styles.cardTitle, { marginTop: 8 }]}>{uiLang === "Hindi" ? "परिवहन व छात्रावास" : "Transport & Hostel"} ({student360Data.transport.length + student360Data.hostel.length})</Text>
                    {student360Data.transport.map((t) => <Text key={t.id} style={styles.recordDetail}>• {tr(uiLang, "Route name")}: {t.fields?.routeName || t.title}</Text>)}
                    {student360Data.hostel.map((h) => <Text key={h.id} style={styles.recordDetail}>• {tr(uiLang, "Hostel")}: {h.fields?.hostelName || h.title} ({tr(uiLang, "Room number")} {h.fields?.roomNumber || "—"})</Text>)}
                    {student360Data.transport.length + student360Data.hostel.length === 0 && <Text style={styles.bodyText}>{uiLang === "Hindi" ? "कोई आवंटन नहीं।" : "None assigned."}</Text>}
                  </>
                )}
              </ScrollView>
            )}
          </View>
        </View>
      </Modal>
    </PageScroll>
  );
}

function FormField({ field, uiLang = "English", hindiTyping = false, optionsOverride, value, onChange, onGoToSetup }) {
  const canPhonetic = hindiTyping && shouldEnableHindiTypingForField(field.name, field.type);
  const emit = (val) => onChange(canPhonetic && typeof val === "string" ? convertTrailingAsciiWordOnSpace(val) : val);
  if (field.type === "toggle") {
    const enabled = value === "true";
    return (
      <Pressable accessibilityRole="switch" accessibilityState={{ checked: enabled }} onPress={() => onChange(enabled ? "false" : "true")} style={styles.toggleField}>
        <Text style={styles.inputLabel}>{tr(uiLang, field.label)}</Text>
        <Text style={[styles.toggleValue, enabled && styles.toggleValueOn]}>{enabled ? (uiLang === "Hindi" ? "चालू" : "On") : (uiLang === "Hindi" ? "बंद" : "Off")}</Text>
      </Pressable>
    );
  }
  const effectiveOptions = optionsOverride !== undefined ? optionsOverride : field.options;
  const selected = field.multiple ? String(value).split(", ").filter(Boolean) : [];
  return (
    <View style={styles.fieldWrap}>
      <Text style={styles.inputLabel}>{tr(uiLang, field.label)}{field.required ? " *" : ""}</Text>
      <TextInput
        accessibilityLabel={tr(uiLang, field.label)}
        autoCapitalize={field.type === "email" ? "none" : "sentences"}
        keyboardType={field.type === "number" ? "decimal-pad" : field.type === "email" ? "email-address" : field.type === "tel" ? "phone-pad" : "default"}
        multiline={field.type === "multiline"}
        placeholder={field.setupDriven && !effectiveOptions?.length ? (uiLang === "Hindi" ? "पहले स्कूल सेटअप में भरें (या यहाँ लिखें)" : "Configure in School Setup first (or type)") : effectiveOptions?.length ? (uiLang === "Hindi" ? "नीचे से चुनें या टाइप करें" : "Choose an option below or type") : tr(uiLang, field.label)}
        placeholderTextColor="#9aa69e"
        value={value}
        onChangeText={emit}
        style={field.type === "multiline" ? [styles.input, styles.multilineInput] : styles.input}
      />
      {effectiveOptions?.length ? (
        <View style={styles.optionWrap}>
          {effectiveOptions.map((option) => {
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
                <Text style={[styles.optionText, active && styles.optionTextActive]}>{tr(uiLang, String(option))}</Text>
              </Pressable>
            );
          })}
        </View>
      ) : null}
      {field.setupDriven && !effectiveOptions?.length && onGoToSetup ? (
        <Pressable onPress={onGoToSetup} style={{ marginTop: 4 }}>
          <Text style={styles.textButtonLabel}>{tr(uiLang, "Go to School Setup →")}</Text>
        </Pressable>
      ) : null}
    </View>
  );
}

function RolePermissionsScreen({ uiLang = "English", onBack }) {
  const [users, setUsers] = useState([]);
  const [records, setRecords] = useState([]);
  const [selectedUserId, setSelectedUserId] = useState("");
  const [userSearch, setUserSearch] = useState("");
  const [menuSearch, setMenuSearch] = useState("");
  const [selectedModuleId, setSelectedModuleId] = useState("");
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

  const selectedUser = users.find((entry) => entry.id === selectedUserId) || null;

  useEffect(() => {
    if (!selectedUser) {
      setPermissions({});
      setDirty(new Set());
      return;
    }
    const saved = {};
    let hasSavedRecords = false;
    for (const record of records) {
      if (record.fields?.userId !== selectedUser.id) continue;
      hasSavedRecords = true;
      saved[record.fields.permissionKey] = Object.fromEntries(
        actions.map(([key]) => [key, record.fields[key] === "true"]),
      );
    }
    if (hasSavedRecords) {
      setPermissions(saved);
    } else {
      const effectiveDefaults = {};
      modules.forEach((mod) => {
        mod.items.forEach((menu) => {
          const resolved = getMobileScreenPermissions(null, selectedUser.role, menu.menuId);
          if (actions.some(([key]) => resolved[key])) {
            effectiveDefaults[menu.id] = Object.fromEntries(
              actions.map(([key]) => [key, Boolean(resolved[key])]),
            );
          }
        });
      });
      setPermissions(effectiveDefaults);
    }
    setDirty(new Set());
  }, [records, selectedUserId, users, modules]);

  const filteredUsers = users.filter((entry) =>
    `${entry.displayName || ""} ${entry.username} ${entry.role}`.toLowerCase().includes(userSearch.trim().toLowerCase()),
  );
  const activeModule = modules.find((entry) => entry.id === selectedModuleId) || modules[0];
  const visibleMenus = (activeModule?.items || []).filter((menu) => {
    const q = menuSearch.trim().toLowerCase();
    return !q || menu.label.toLowerCase().includes(q);
  });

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

  function setMenusMode(targetMenus, mode) {
    setPermissions((current) => {
      const next = { ...current };
      targetMenus.forEach((menu) => {
        next[menu.id] = Object.fromEntries(actions.map(([key]) => [
          key,
          mode === "all"
            ? true
            : mode === "staff"
              ? ["canView", "canCreate", "canEdit"].includes(key)
              : mode === "view"
                ? key === "canView"
                : false,
        ]));
      });
      return next;
    });
    setDirty((current) => new Set([...current, ...targetMenus.map((menu) => menu.id)]));
    setNotice("");
  }

  async function savePermissions() {
    if (!selectedUser) return;
    setSaving(true);
    setError("");
    setNotice("");
    const allMenus = modules.flatMap((mod) => mod.items.map((item) => ({ ...item, moduleId: mod.id, moduleName: mod.label })));
    const hasSavedRecordsForUser = records.some((record) => record.fields?.userId === selectedUser.id);
    const targetKeys = hasSavedRecordsForUser
      ? [...dirty]
      : Array.from(new Set([
          ...dirty,
          ...allMenus.filter((item) => actions.some(([key]) => permissions[item.id]?.[key])).map((item) => item.id),
        ]));
    try {
      for (const permissionKey of targetKeys) {
        const menu = allMenus.find((item) => item.id === permissionKey);
        if (!menu) continue;
        const permission = permissions[permissionKey] || {};
        const existing = records.find((record) =>
          record.fields?.userId === selectedUser.id && record.fields?.permissionKey === permissionKey,
        );
        const recordId = existing?.id || existing?.Id || existing?._id;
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
      <Pressable onPress={onBack} style={styles.backLink}><Text style={styles.backLinkText}>‹  {tr(uiLang, "Users & Branch Access")}</Text></Pressable>
      <Text style={styles.eyebrow}>{uiLang === "Hindi" ? "यूज़र व एक्सेस · अनुमतियाँ" : "USER & ACCESS · USER PERMISSIONS"}</Text>
      <Text style={styles.pageTitle}>{tr(uiLang, "Menu permissions")}</Text>
      <NoticeCard title={uiLang === "Hindi" ? "लाइव यूज़र अनुमतियाँ" : "Live user permissions"} body={uiLang === "Hindi" ? "यहाँ केवल प्रधानाचार्य द्वारा स्वीकृत सक्रिय यूज़र दिखते हैं।" : "Only Principal-approved active users appear here. Selecting a user auto-loads their assigned permissions across menus."} />
      {!!notice && <Text style={styles.successText}>{notice}</Text>}
      {!!error && <ErrorCard error={error} onRetry={loadData} />}
      <FieldInput label={uiLang === "Hindi" ? "स्वीकृत यूज़र खोजें" : "Search approved user"} value={userSearch} onChangeText={setUserSearch} />
      <Text style={styles.inputLabel}>{tr(uiLang, "Selected user")}</Text>
      <View style={styles.optionWrap}>
        {filteredUsers.map((entry) => (
          <Pressable
            key={entry.id}
            onPress={() => { setSelectedUserId(entry.id); setNotice(""); }}
            style={[styles.optionChip, selectedUserId === entry.id && styles.optionChipActive]}
          >
            <Text style={[styles.optionText, selectedUserId === entry.id && styles.optionTextActive]}>
              {entry.displayName || entry.name || entry.username}
            </Text>
          </Pressable>
        ))}
      </View>
      <FieldInput
        label={uiLang === "Hindi" ? "निर्धारित रोल" : "Assigned role (read-only)"}
        value={selectedUser?.role || ""}
        editable={false}
        selectTextOnFocus={false}
      />
      <Text style={styles.inputLabel}>{tr(uiLang, "Filter by module")}</Text>
      <View style={styles.optionWrap}>
        {modules.map((mod) => (
          <Pressable
            key={mod.id}
            onPress={() => setSelectedModuleId(mod.id)}
            style={[styles.optionChip, selectedModuleId === mod.id && styles.optionChipActive]}
          >
            <Text style={[styles.optionText, selectedModuleId === mod.id && styles.optionTextActive]}>{tr(uiLang, mod.label)}</Text>
          </Pressable>
        ))}
      </View>
      <FieldInput label={tr(uiLang, "Search menu name")} value={menuSearch} onChangeText={setMenuSearch} placeholder="e.g. Fee, Attendance..." />
      <Text style={styles.inputLabel}>{tr(uiLang, "Quick presets")}</Text>
      <View style={styles.optionWrap}>
        <Pressable onPress={() => setMenusMode(visibleMenus, "all")} style={styles.optionChip}><Text style={styles.optionText}>{tr(uiLang, "Full Access")}</Text></Pressable>
        <Pressable onPress={() => setMenusMode(visibleMenus, "staff")} style={styles.optionChip}><Text style={styles.optionText}>{tr(uiLang, "Staff (View+Add+Edit)")}</Text></Pressable>
        <Pressable onPress={() => setMenusMode(visibleMenus, "view")} style={styles.optionChip}><Text style={styles.optionText}>{tr(uiLang, "View-Only")}</Text></Pressable>
        <Pressable onPress={() => setMenusMode(visibleMenus, "none")} style={styles.optionChip}><Text style={styles.dangerLabel}>{tr(uiLang, "No Access")}</Text></Pressable>
      </View>
      {loading ? <Text style={styles.bodyText}>{uiLang === "Hindi" ? "अनुमतियाँ लोड हो रही हैं…" : "Loading approved users and permissions…"}</Text> : visibleMenus.map((menu) => {
        const permission = permissions[menu.id] || {};
        return (
          <View key={menu.id} style={styles.permissionCard}>
            <Text style={styles.cardTitle}>{tr(uiLang, menu.label)}</Text>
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
                    <Text style={[styles.permissionLabel, checked && styles.optionTextActive]}>{tr(uiLang, label)}</Text>
                  </Pressable>
                );
              })}
            </View>
          </View>
        );
      })}
      <PrimaryButton label={saving ? tr(uiLang, "Saving...") : tr(uiLang, "Save permission matrix")} disabled={saving || !selectedUser || dirty.size === 0} onPress={savePermissions} />
    </PageScroll>
  );
}

function RecordCard({ record, module, uiLang = "English", canEdit = true, canDelete = true, onView360, onEdit, onDelete }) {
  const fields = module.fields.filter((field) => record.fields?.[field.name]).slice(0, 3);
  return (
    <View style={styles.recordCard}>
      <Text style={styles.recordTitle}>{record.title || "Untitled record"}</Text>
      {fields.map((field) => (
        <Text key={field.name} style={styles.recordDetail} numberOfLines={2}>
          <Text style={styles.recordDetailStrong}>{tr(uiLang, field.label)}: </Text>{tr(uiLang, String(record.fields[field.name]))}
        </Text>
      ))}
      <View style={styles.recordActions}>
        {onView360 && <Pressable onPress={() => onView360(record)}><Text style={styles.textButtonLabel}>{tr(uiLang, "View 360°")}</Text></Pressable>}
        <Pressable disabled={!canEdit} style={!canEdit ? { opacity: 0.4 } : null} onPress={() => canEdit && onEdit(record)}><Text style={styles.textButtonLabel}>{tr(uiLang, "Edit")}</Text></Pressable>
        <Pressable disabled={!canDelete} style={!canDelete ? { opacity: 0.4 } : null} onPress={() => canDelete && onDelete(record)}><Text style={styles.dangerLabel}>{tr(uiLang, "Delete")}</Text></Pressable>
      </View>
    </View>
  );
}

function AuditScreen({ moduleId, uiLang = "English", onBack }) {
  const [records, setRecords] = useState([]);
  const [search, setSearch] = useState("");
  const [page, setPage] = useState(1);
  const [pageSize] = useState(8);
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

  const filtered = records.filter((record) =>
    `${record.title} ${Object.values(record.fields || {}).join(" ")}`.toLowerCase().includes(search.trim().toLowerCase()),
  );
  const totalPages = Math.max(1, Math.ceil(filtered.length / pageSize));
  const currentPage = Math.min(page, totalPages);
  const paged = filtered.slice((currentPage - 1) * pageSize, currentPage * pageSize);

  return (
    <PageScroll>
      <Pressable onPress={onBack} style={styles.backLink}><Text style={styles.backLinkText}>‹  {tr(uiLang, "Users & Branch Access")}</Text></Pressable>
      <Text style={styles.eyebrow}>{uiLang === "Hindi" ? "यूज़र व सुरक्षा · लॉग्स" : "USER & ACCESS · SECURITY"}</Text>
      <Text style={styles.pageTitle}>{tr(uiLang, "Login history & audit logs")}</Text>
      <NoticeCard title={uiLang === "Hindi" ? "लाइव सुरक्षा ऑडिट इतिहास" : "Live security audit history"} body={uiLang === "Hindi" ? "सभी लॉगिन, पासवर्ड व्यू, स्वीकृति व अनुमति बदलाव यहाँ रिकॉर्ड होते हैं।" : "Tracks user logins, failed logins, password views, account deactivations, approvals, and permission/branch updates."} />
      <TextInput
        value={search}
        onChangeText={(text) => { setSearch(text); setPage(1); }}
        placeholder={uiLang === "Hindi" ? "यूज़र, इवेंट या स्थिति खोजें..." : "Search user, event or status..."}
        placeholderTextColor="#9aa69e"
        style={styles.searchBox}
      />
      {!!error && <ErrorCard error={error} onRetry={load} />}
      {loading ? <Text style={styles.bodyText}>{uiLang === "Hindi" ? "ऑडिट लॉग लोड हो रहे हैं…" : "Loading audit events…"}</Text> : filtered.length === 0 ? (
        <EmptyCard message={records.length ? (uiLang === "Hindi" ? "खोज के अनुसार कोई लॉग नहीं मिला।" : "No audit events match your search.") : (uiLang === "Hindi" ? "अभी कोई ऑडिट लॉग नहीं है।" : "No audit events have been recorded.")} />
      ) : paged.map((record) => (
        <View key={record.id || record.Id || record.title} style={styles.recordCard}>
          <Text style={styles.recordTitle}>{record.fields?.eventType || record.title || "Audit event"}</Text>
          {["timestamp", "userName", "branchIp", "status", "details"].map((key) => record.fields?.[key] ? <Text key={key} style={styles.recordDetail}>{key}: {record.fields[key]}</Text> : null)}
        </View>
      ))}
      {filtered.length > pageSize ? (
        <View style={styles.paginationBar}>
          <SecondaryButton label={tr(uiLang, "Previous")} disabled={currentPage <= 1} onPress={() => setPage((c) => Math.max(1, c - 1))} />
          <Text style={styles.pageLabel}>{uiLang === "Hindi" ? `पेज ${currentPage} / ${totalPages}` : `Page ${currentPage} of ${totalPages}`}</Text>
          <SecondaryButton label={tr(uiLang, "Next")} disabled={currentPage >= totalPages} onPress={() => setPage((c) => Math.min(totalPages, c + 1))} />
        </View>
      ) : null}
    </PageScroll>
  );
}

function TimetableScreen({ perms, erpContext, uiLang = "English", onJump, onBack }) {
  const configuredSessions = erpContext?.sessions || [];
  const defaultSession = erpContext?.activeSession || configuredSessions[0] || "";
  const [academicYear, setAcademicYear] = useState(defaultSession);
  const [periodsPerDay, setPeriodsPerDay] = useState("5");
  const [periodLengthMinutes, setPeriodLengthMinutes] = useState("45");
  const [schoolStartTime, setSchoolStartTime] = useState("09:00");
  const [lunchStartTime, setLunchStartTime] = useState("12:45");
  const [lunchEndTime, setLunchEndTime] = useState("13:00");
  const [schoolDays, setSchoolDays] = useState(["Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday"]);
  const [timetable, setTimetable] = useState(null);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState("");

  useEffect(() => {
    if (!academicYear && defaultSession) setAcademicYear(defaultSession);
  }, [defaultSession, academicYear]);

  useEffect(() => {
    const offDays = erpContext?.systemPreferences?.weeklyOffDays;
    if (offDays?.length) {
      const allWeekDays = ["Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday", "Sunday"];
      const activeDays = allWeekDays.filter((day) => !offDays.some((off) => off.toLowerCase() === day.toLowerCase()));
      if (activeDays.length) setSchoolDays(activeDays);
    }
  }, [erpContext?.systemPreferences?.weeklyOffDays]);

  async function loadTimetable() {
    if (!academicYear) {
      setTimetable(null);
      return;
    }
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
      <Pressable onPress={onBack} style={styles.backLink}><Text style={styles.backLinkText}>‹  {tr(uiLang, "Academics & LMS")}</Text></Pressable>
      <Text style={styles.eyebrow}>{uiLang === "Hindi" ? "शिक्षा व एलएमएस · टाइमटेबल" : "LMS · TIMETABLE"}</Text>
      <Text style={styles.pageTitle}>{tr(uiLang, "Automatic timetable generation")}</Text>
      <FieldInput label={tr(uiLang, "Academic year")} value={academicYear} onChangeText={setAcademicYear} />
      {configuredSessions.length > 0 && (
        <View style={styles.optionWrap}>
          {configuredSessions.map((session) => (
            <Pressable key={session} onPress={() => setAcademicYear(session)} style={[styles.optionChip, academicYear === session && styles.optionChipActive]}>
              <Text style={[styles.optionText, academicYear === session && styles.optionTextActive]}>{session}</Text>
            </Pressable>
          ))}
        </View>
      )}
      <View style={styles.fieldRow}>
        <FieldInput style={styles.fieldRowItem} label={tr(uiLang, "Periods per day")} value={periodsPerDay} onChangeText={setPeriodsPerDay} keyboardType="number-pad" />
        <FieldInput style={styles.fieldRowItem} label={uiLang === "Hindi" ? "पीरियड अवधि (मिनट)" : "Period length (min)"} value={periodLengthMinutes} onChangeText={setPeriodLengthMinutes} keyboardType="number-pad" />
      </View>
      <View style={styles.fieldRow}>
        <FieldInput style={styles.fieldRowItem} label={uiLang === "Hindi" ? "स्कूल शुरू समय" : "School starts"} value={schoolStartTime} onChangeText={setSchoolStartTime} />
        <FieldInput style={styles.fieldRowItem} label={uiLang === "Hindi" ? "लंच शुरू" : "Lunch starts"} value={lunchStartTime} onChangeText={setLunchStartTime} />
      </View>
      <FieldInput label={uiLang === "Hindi" ? "लंच समाप्त" : "Lunch ends"} value={lunchEndTime} onChangeText={setLunchEndTime} />
      <Text style={styles.inputLabel}>{tr(uiLang, "School days")}</Text>
      <View style={styles.optionWrap}>
        {["Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday", "Sunday"].map((day) => {
          const active = schoolDays.includes(day);
          return <Pressable key={day} onPress={() => setSchoolDays(active ? schoolDays.filter((item) => item !== day) : [...schoolDays, day])} style={[styles.optionChip, active && styles.optionChipActive]}><Text style={[styles.optionText, active && styles.optionTextActive]}>{tr(uiLang, day)}</Text></Pressable>;
        })}
      </View>
      {!!error && (
        <>
          <ErrorCard error={error} onRetry={loadTimetable} />
          {onJump && (
            <SecondaryButton label={tr(uiLang, "Open Teacher-subject mapping →")} onPress={() => onJump("lms", "teacher-subject-mapping")} />
          )}
        </>
      )}
      <PrimaryButton label={loading ? tr(uiLang, "Generating schedules...") : tr(uiLang, "Generate timetable")} disabled={loading || Boolean(perms && !perms.canCreate && !perms.canEdit)} onPress={() => (!perms || perms.canCreate || perms.canEdit) && generate()} />
      <Text style={styles.sectionTitle}>Generated schedule</Text>
      {loading && !timetable ? <Text style={styles.bodyText}>Loading timetable…</Text> : timetable ? (
        <View style={styles.panel}><Text style={styles.recordDetail}>Academic year: {timetable.academicYear || academicYear}</Text><Text selectable style={styles.jsonText}>{JSON.stringify(timetable, null, 2)}</Text></View>
      ) : <EmptyCard message="No timetable found for this academic year." />}
    </PageScroll>
  );
}

function RecordedLessonsScreen({ page, perms, erpContext = null, onBack, mode = "admin", account }) {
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
  const canUpload = mode !== "student" && (!perms || perms.canCreate);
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
      ) : <PrimaryButton label={formOpen ? "Close upload form" : "Record or upload video"} disabled={!canUpload} onPress={() => { if (!canUpload) return; setFormOpen(!formOpen); setCameraOpen(false); }} />}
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
              {page.fields.map((field) => {
                const lessonDynamicOptions = buildMobileDynamicOptions(erpContext, values.grade);
                return (
                  <FormField
                    key={field.name}
                    field={field}
                    optionsOverride={Object.hasOwn(lessonDynamicOptions, field.name) ? lessonDynamicOptions[field.name] : undefined}
                    value={values[field.name] || ""}
                    onChange={(value) => setValues((current) => ({ ...current, [field.name]: value }))}
                  />
                );
              })}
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
      {loading ? <Text style={styles.bodyText}>Loading lessons…</Text> : visibleLessons.length === 0 ? <EmptyCard message="No videos found for these dates." /> : visibleLessons.map((lesson) => <LessonCard key={lesson.id} lesson={lesson} canDelete={mode === "admin" && (!perms || perms.canDelete)} canDownload={mode === "student"} onDelete={deleteLesson} onDownload={downloadLesson} />)}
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

function ProfileScreen({ account, erpContext, onLogout }) {
  const schoolName = erpContext?.school?.name || "School ERP";
  return (
    <PageScroll>
      <Text style={styles.eyebrow}>ACCOUNT PROFILE</Text>
      <Text style={styles.pageTitle}>Hello, {account?.displayName || account?.username}.</Text>
      <View style={styles.profileCard}>
        <View style={styles.profileAvatar}><Text style={styles.profileAvatarText}>{(account?.displayName || account?.username || "U").slice(0, 2).toUpperCase()}</Text></View>
        <View style={styles.profileCopy}><Text style={styles.cardTitle}>{account?.username}</Text><Text style={styles.cardDetail}>{account?.role} · {schoolName}</Text></View>
      </View>
      <NoticeCard title="Authenticated account" body="Your API session is protected and revocable. School administrators create accounts for staff and students." />
      <PrimaryButton label="Sign out" onPress={onLogout} />
      <Text style={styles.serverText}>API endpoint: {API_BASE_URL}</Text>
    </PageScroll>
  );
}

function PortalScreen({ role, account, erpContext = null, onLogin, onLogout, onBack }) {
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
    return <RecordedLessonsScreen page={getMobilePage("lms", "recorded-lessons")} erpContext={erpContext} onBack={goBack} mode="teacher" account={account} />;
  }
  if (teacher && section === "Student doubts") return <DoubtScreen role="Teacher" onBack={goBack} />;
  if (teacher && section === "Apply for leave") return <LeaveApplicationScreen role="Teacher" onBack={goBack} />;
  if (teacher && pageForSection[section]) {
    return <RecordManager module={getMobilePage("lms", pageForSection[section])} parentModule={{ label: "LMS" }} erpContext={erpContext} onBack={goBack} />;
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

function AdmissionScreen({ publicSetup, onBack }) {
  const [values, setValues] = useState({ parentName: "", studentName: "", email: "", phone: "", grade: "" });
  const [error, setError] = useState("");
  const [sent, setSent] = useState(false);
  const [submitting, setSubmitting] = useState(false);
  const activeSession = publicSetup?.activeSession || "";
  const configuredClasses = publicSetup?.classes || [];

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
      <Text style={styles.eyebrow}>{activeSession ? `ADMISSIONS · ${activeSession}` : "ADMISSIONS ENQUIRY"}</Text>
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
          {configuredClasses.length > 0 && (
            <View style={styles.optionWrap}>
              {configuredClasses.map((cls) => (
                <Pressable key={cls} onPress={() => setValues((current) => ({ ...current, grade: cls }))} style={[styles.optionChip, values.grade === cls && styles.optionChipActive]}>
                  <Text style={[styles.optionText, values.grade === cls && styles.optionTextActive]}>{cls}</Text>
                </Pressable>
              ))}
            </View>
          )}
          {!!error && <Text style={styles.errorText}>{error}</Text>}
          <PrimaryButton label={submitting ? "Sending…" : "Send enquiry"} disabled={submitting} onPress={submit} />
        </View>
      )}
    </PageScroll>
  );
}

function FieldInput({ label, value, onChangeText, placeholder, keyboardType, secureTextEntry, editable = true, selectTextOnFocus = true, style }) {
  return (
    <View style={[styles.fieldWrap, style]}>
      <Text style={styles.inputLabel}>{label}</Text>
      <TextInput
        accessibilityLabel={label}
        keyboardType={keyboardType || "default"}
        secureTextEntry={secureTextEntry}
        editable={editable}
        selectTextOnFocus={selectTextOnFocus}
        placeholder={placeholder || label}
        placeholderTextColor="#9aa69e"
        value={value}
        onChangeText={onChangeText}
        style={[styles.input, !editable && { backgroundColor: "#f2f5f2", color: "#536b57" }]}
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
