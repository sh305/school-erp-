import { createContext, Fragment, useContext, useEffect, useMemo, useRef, useState } from "react";
import Autocomplete from "@mui/material/Autocomplete";
import TextField from "@mui/material/TextField";
import L from "leaflet";
import "leaflet/dist/leaflet.css";
import {
  ArrowDown,
  ArrowDownRight,
  ArrowRight,
  ArrowUpRight,
  Ban,
  Bell,
  BookOpen,
  Building2,
  Bus,
  CalendarDays,
  Camera,
  Check,
  ChevronDown,
  ChevronRight,
  ChevronRight as ChevronMenu,
  CircleHelp,
  ClipboardCheck,
  Clock3,
  Copy,
  CreditCard,
  Download,
  Eye,
  EyeOff,
  GraduationCap,
  KeyRound,
  LayoutDashboard,
  Library,
  LogOut,
  MapPin,
  Menu,
  MessageSquareText,
  MoreHorizontal,
  Pencil,
  Plus,
  RefreshCw,
  Search,
  Settings,
  ShieldCheck,
  Sparkles,
  Square,
  Trash2,
  Upload,
  Users,
  Video,
  X,
} from "lucide-react";
import { erpModuleByLabel, erpModuleCards, getErpNavigation, getRbacModuleMenus } from "./erpModules.js";
import { SetupWizardModal } from "./SetupWizard.jsx";
import { tr, uiText } from "./uiLabels.js";
import { convertTrailingAsciiWordOnSpace, shouldEnableHindiTypingForField } from "./hindiTyping.js";

const UiLangContext = createContext({
  uiLang: "English",
  hindiTyping: false,
  toggleUiLang: () => {},
  toggleHindiTyping: () => {},
});

const API_BASE_URL = (import.meta.env.VITE_API_URL || "").replace(/\/+$/, "");
const ERP_TOKEN_KEY = "school-erp-access-token";
const ERP_BRANCH_KEY = "school-erp-active-branch";

function getActiveBranchCode() {
  return window.sessionStorage.getItem(ERP_BRANCH_KEY) || "ALL";
}

function setActiveBranchCode(code) {
  window.sessionStorage.setItem(ERP_BRANCH_KEY, code || "ALL");
}

async function apiFetch(path, options = {}) {
  const headers = new Headers(options.headers || {});
  const token = window.sessionStorage.getItem(ERP_TOKEN_KEY);
  if (token && !headers.has("Authorization")) headers.set("Authorization", `Bearer ${token}`);
  const activeBranch = getActiveBranchCode();
  if (activeBranch && activeBranch !== "ALL" && !headers.has("X-Branch-Code")) {
    headers.set("X-Branch-Code", activeBranch);
  }
  return fetch(`${API_BASE_URL}${path}`, { ...options, headers });
}

const menuIcons = {
  dashboard: LayoutDashboard,
  admissions: GraduationCap,
  inbox: MessageSquareText,
  application: BookOpen,
  calendar: CalendarDays,
  badge: ShieldCheck,
  students: GraduationCap,
  contacts: Users,
  documents: Download,
  transfer: ArrowRight,
  academics: BookOpen,
  classes: BookOpen,
  subjects: BookOpen,
  attendance: ClipboardCheck,
  staff: Users,
  exams: CalendarDays,
  results: BookOpen,
  reports: ArrowDownRight,
  timetable: Clock3,
  lms: Library,
  video: Video,
  materials: Library,
  homework: MessageSquareText,
  questionBank: BookOpen,
  lessonPlans: Clock3,
  people: Users,
  employees: Users,
  recruitment: Users,
  organization: Users,
  leave: CalendarDays,
  payroll: CreditCard,
  salary: CreditCard,
  payslips: CreditCard,
  compensation: CreditCard,
  statutory: ShieldCheck,
  fees: CreditCard,
  payments: CreditCard,
  dues: CreditCard,
  accounts: CreditCard,
  expenses: CreditCard,
  budgets: CreditCard,
  scholarships: GraduationCap,
  transport: Bus,
  routes: Bus,
  vehicles: Bus,
  library: Library,
  circulation: Library,
  inventory: BookOpen,
  hostel: BookOpen,
  facilities: Settings,
  visitors: Users,
  notices: MessageSquareText,
  messages: MessageSquareText,
  admin: Settings,
  users: Users,
  roles: ShieldCheck,
  settings: Settings,
  menu: Settings,
  academicYears: CalendarDays,
  audit: ShieldCheck,
};

const students = [
  { initials: "AK", name: "Aarav Kumar", id: "GA-2024-0182", grade: "Grade 8", section: "A", attendance: "96%", status: "Active", color: "mint" },
  { initials: "MS", name: "Mira Sharma", id: "GA-2024-0179", grade: "Grade 7", section: "B", attendance: "92%", status: "Active", color: "peach" },
  { initials: "RV", name: "Reyansh Verma", id: "GA-2024-0168", grade: "Grade 9", section: "A", attendance: "88%", status: "Active", color: "lilac" },
  { initials: "SI", name: "Sara Iqbal", id: "GA-2024-0151", grade: "Grade 6", section: "C", attendance: "98%", status: "Active", color: "blue" },
  { initials: "AD", name: "Arjun Das", id: "GA-2024-0146", grade: "Grade 8", section: "B", attendance: "76%", status: "Review", color: "yellow" },
];

const moduleContent = {
  Teachers: {
    subtitle: "Your faculty, all in one place.",
    columns: ["TEACHER", "EMPLOYEE ID", "SUBJECT", "CLASSES", "STATUS"],
    rows: [
      ["NS", "Nisha Sethi", "EMP-1024", "Mathematics", "6 classes", "Active"],
      ["RM", "Rohan Mehta", "EMP-1019", "Science", "5 classes", "Active"],
      ["FA", "Fatima Ali", "EMP-1011", "English", "4 classes", "Active"],
      ["VK", "Vikram Kapoor", "EMP-1008", "Social studies", "5 classes", "Active"],
    ],
  },
  "Classes & sections": {
    subtitle: "Manage grades, sections, and class teachers.",
    columns: ["CLASS", "SECTIONS", "CLASS TEACHER", "STUDENTS", "STATUS"],
    rows: [
      ["Grade 6", "A, B, C", "Fatima Ali", "86 students", "Active"],
      ["Grade 7", "A, B", "Rohan Mehta", "62 students", "Active"],
      ["Grade 8", "A, B, C", "Nisha Sethi", "91 students", "Active"],
      ["Grade 9", "A, B", "Vikram Kapoor", "67 students", "Active"],
    ],
  },
  Attendance: {
    subtitle: "A quick view of today's attendance.",
    columns: ["STUDENT", "STUDENT ID", "CLASS", "CHECK-IN", "STATUS"],
    rows: [
      ["AK", "Aarav Kumar", "GA-2024-0182", "Grade 8-A", "08:12 AM", "Present"],
      ["MS", "Mira Sharma", "GA-2024-0179", "Grade 7-B", "08:18 AM", "Present"],
      ["RV", "Reyansh Verma", "GA-2024-0168", "Grade 9-A", "—", "Absent"],
      ["SI", "Sara Iqbal", "GA-2024-0151", "Grade 6-C", "08:05 AM", "Present"],
    ],
  },
  Examinations: {
    subtitle: "Plan exams and keep results on track.",
    columns: ["EXAMINATION", "CLASSES", "START DATE", "SUBJECTS", "STATUS"],
    rows: [
      ["Term 1 Assessment", "Grades 6–9", "18 Nov 2024", "8 subjects", "Upcoming"],
      ["Mid-term Examination", "Grades 6–9", "07 Oct 2024", "8 subjects", "Completed"],
      ["Unit Test 3", "Grades 6–9", "12 Aug 2024", "4 subjects", "Completed"],
    ],
  },
  Timetable: {
    subtitle: "A clear plan for every school day.",
    columns: ["TIME", "MONDAY", "TUESDAY", "WEDNESDAY", "THURSDAY"],
    rows: [
      ["08:30 – 09:15", "Mathematics", "English", "Science", "Mathematics"],
      ["09:15 – 10:00", "English", "Science", "Mathematics", "Social studies"],
      ["10:30 – 11:15", "Science", "Mathematics", "English", "Art"],
      ["11:15 – 12:00", "Social studies", "Art", "Computer science", "English"],
    ],
  },
  Homework: {
    subtitle: "Keep assignments and due dates together.",
    columns: ["ASSIGNMENT", "CLASS", "SUBJECT", "DUE DATE", "STATUS"],
    rows: [
      ["Fractions worksheet", "Grade 8-A", "Mathematics", "Tomorrow", "Assigned"],
      ["Reading response: chapter 4", "Grade 7-B", "English", "18 Nov", "Assigned"],
      ["Solar system model", "Grade 6-C", "Science", "20 Nov", "Review"],
    ],
  },
  Fees: {
    subtitle: "Track collections and outstanding payments.",
    columns: ["STUDENT", "STUDENT ID", "CLASS", "AMOUNT DUE", "STATUS"],
    rows: [
      ["Aarav Kumar", "GA-2024-0182", "Grade 8-A", "₹ 12,500", "Paid"],
      ["Mira Sharma", "GA-2024-0179", "Grade 7-B", "₹ 12,500", "Pending"],
      ["Reyansh Verma", "GA-2024-0168", "Grade 9-A", "₹ 14,000", "Overdue"],
      ["Sara Iqbal", "GA-2024-0151", "Grade 6-C", "₹ 11,000", "Paid"],
    ],
  },
  Transport: {
    subtitle: "Routes, vehicles, and assigned students.",
    columns: ["ROUTE", "VEHICLE", "DRIVER", "STUDENTS", "STATUS"],
    rows: [
      ["North Loop", "Bus 04", "Sanjay Kumar", "32 students", "On route"],
      ["Lake Road", "Bus 02", "Imran Sheikh", "28 students", "On route"],
      ["City Centre", "Bus 07", "Rajesh Singh", "25 students", "On route"],
    ],
  },
  Library: {
    subtitle: "A little more room for curiosity.",
    columns: ["BOOK TITLE", "AUTHOR", "CATEGORY", "COPIES", "STATUS"],
    rows: [
      ["The Blue Umbrella", "Ruskin Bond", "Fiction", "4 available", "Available"],
      ["A Brief History of Time", "Stephen Hawking", "Science", "2 available", "Available"],
      ["The Jungle Book", "Rudyard Kipling", "Fiction", "1 borrowed", "Borrowed"],
    ],
  },
  Reports: {
    subtitle: "Useful school insights, without the spreadsheet maze.",
    columns: ["REPORT", "CATEGORY", "LAST UPDATED", "OWNER", "STATUS"],
    rows: [
      ["Monthly attendance summary", "Attendance", "Today, 9:15 AM", "Administration", "Ready"],
      ["Term 1 fee collection", "Finance", "Yesterday", "Accounts", "Ready"],
      ["Class performance overview", "Academics", "12 Nov 2024", "Academic office", "Ready"],
    ],
  },
};

const events = [
  { day: "18", month: "NOV", title: "Term 1 examinations begin", detail: "All grades · 9:00 AM" },
  { day: "22", month: "NOV", title: "Parent–teacher meetings", detail: "Grades 6–9 · 10:00 AM" },
  { day: "29", month: "NOV", title: "Founder's Day celebration", detail: "School auditorium · 4:00 PM" },
];

function Brand({ inverse = false, schoolName = "", logoUrl = "", subtitle = "" }) {
  const cleanName = schoolName?.trim();
  return (
    <div className={`brand ${inverse ? "brand-inverse" : ""}`}>
      {logoUrl?.startsWith("/api/setup/files/") ? (
        <img src={`${API_BASE_URL}${logoUrl}`} alt={cleanName || "School logo"} className="brand-logo-img" />
      ) : (
        <span className="brand-mark"><span /><span /><span /><span /></span>
      )}
      <span className="brand-copy">
        <strong>{cleanName ? cleanName.toUpperCase() : "SCHOOL ERP"}</strong>
        <small>{subtitle || (cleanName ? "SCHOOL ERP" : "SETUP PENDING")}</small>
      </span>
    </div>
  );
}

function SidebarMenuItem({ item, active, expandedMenus, setExpandedMenus, onSelect, level = 0 }) {
  const { uiLang } = useContext(UiLangContext);
  const Icon = menuIcons[item.icon] ?? BookOpen;
  const hasChildren = Boolean(item.children?.length);
  const isExpanded = Boolean(expandedMenus[item.label]);

  return (
    <>
      <button
        className={`nav-item ${active === item.label ? "nav-item-active" : ""} ${item.disabled ? "nav-item-disabled" : ""}`}
        style={{ paddingLeft: `${10 + level * 13}px` }}
        disabled={item.disabled}
        aria-disabled={item.disabled || undefined}
        onClick={() => {
          if (item.disabled) return;
          if (hasChildren) {
            setExpandedMenus((current) => ({ ...current, [item.label]: !current[item.label] }));
          } else {
            onSelect(item.label);
          }
        }}
      >
        <Icon size={17} strokeWidth={1.8} />
        <span>{tr(uiLang, item.label)}</span>
        {item.id === "student-directory" && <span className="nav-count">428</span>}
        {hasChildren && (isExpanded ? <ChevronDown className="nav-chevron" size={14} /> : <ChevronMenu className="nav-chevron" size={14} />)}
      </button>
      {hasChildren && isExpanded && item.children.map((child) => (
        <SidebarMenuItem
          key={child.id ?? child.label}
          item={child}
          active={active}
          expandedMenus={expandedMenus}
          setExpandedMenus={setExpandedMenus}
          onSelect={onSelect}
          level={level + 1}
        />
      ))}
    </>
  );
}

function buildDynamicOptions(erpContext, currentValues = {}) {
  if (!erpContext) return {};
  const branchLabels = (erpContext.branches || []).map((branch) =>
    branch.code ? `${branch.code} (${branch.name})` : branch.name,
  );
  const selectedGrade = currentValues?.grade || currentValues?.className || "";
  const matchedClassSections = selectedGrade && erpContext.classSections
    ? Object.entries(erpContext.classSections).find(
        ([cls]) => cls.toLowerCase() === selectedGrade.trim().toLowerCase(),
      )?.[1]
    : null;
  const options = {
    branch: branchLabels,
    defaultBranch: branchLabels,
    allowedBranches: branchLabels,
    applicableBranch: branchLabels.length ? ["All branches", ...branchLabels] : [],
    grade: erpContext.classes || [],
    section: matchedClassSections?.length ? matchedClassSections : (erpContext.sections || []),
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

function hasDefaultRoleMenuAccess(role, menuId) {
  if (!role || role === "SuperAdmin" || role === "Principal") return true;
  if (role === "Student") return menuId.startsWith("lms-");
  if (role === "Teacher") return menuId.startsWith("lms-");
  if (role === "Accountant") {
    return menuId.startsWith("fee-") || menuId.startsWith("dues-") || menuId === "scholarships" || menuId === "expenses";
  }
  if (role === "Librarian") return menuId.startsWith("library-");
  if (role === "HRMS") {
    return ["employees", "departments-designations", "leave-requests", "salary-structures", "payroll-processing"].includes(menuId)
      || menuId.startsWith("attendance");
  }
  if (role === "LMS") {
    return menuId.startsWith("lms-") || ["classes-sections", "subjects", "study-materials", "homework-assignments", "question-bank", "examinations", "exam-results"].includes(menuId);
  }
  if (role === "Transport") return menuId.startsWith("transport-");
  return false;
}

function getScreenPermissions(myPermissions, role, menuId) {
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
  const allowedByDefault = hasDefaultRoleMenuAccess(role, menuId);
  const readOnlyStudent = role === "Student";
  return {
    canView: allowedByDefault,
    canCreate: allowedByDefault && !readOnlyStudent,
    canEdit: allowedByDefault && !readOnlyStudent,
    canDelete: allowedByDefault && !readOnlyStudent,
    canExport: allowedByDefault && !readOnlyStudent,
    canApprove: allowedByDefault && role === "Principal",
  };
}

function canViewErpMenu(myPermissions, role, menuId) {
  if (!menuId) return false;
  if (menuId === "dashboard") return true;
  return getScreenPermissions(myPermissions, role, menuId).canView;
}

function exportRowsToCsv(filename, headers, rows) {
  const escapeCell = (val) => `"${String(val ?? "").replaceAll('"', '""')}"`;
  const csv = [headers.map(escapeCell).join(","), ...rows.map((r) => r.map(escapeCell).join(","))].join("\r\n");
  const blob = new Blob([`\uFEFF${csv}`], { type: "text/csv;charset=utf-8;" });
  const url = URL.createObjectURL(blob);
  const link = document.createElement("a");
  link.href = url;
  link.download = filename;
  document.body.appendChild(link);
  link.click();
  document.body.removeChild(link);
  window.setTimeout(() => URL.revokeObjectURL(url), 10000);
}

function TablePaginationBar({ totalCount, shownCount, page, pageSize, onPageChange }) {
  const { uiLang } = useContext(UiLangContext);
  const totalPages = Math.max(1, Math.ceil(totalCount / pageSize));
  const currentPage = Math.min(page, totalPages);
  const startRow = totalCount ? (currentPage - 1) * pageSize + 1 : 0;
  const endRow = Math.min(startRow + shownCount - 1, totalCount);
  return (
    <div className="table-pagination">
      <span>
        {uiLang === "Hindi"
          ? <><strong>{totalCount ? `${startRow}–${endRow}` : 0}</strong> / <strong>{totalCount}</strong> रिकॉर्ड दिख रहे हैं</>
          : <>Showing <strong>{totalCount ? `${startRow}–${endRow}` : 0}</strong> of <strong>{totalCount}</strong> records</>}
      </span>
      <div className="pagination-controls">
        <button type="button" disabled={currentPage <= 1} onClick={() => onPageChange(Math.max(1, currentPage - 1))}>{tr(uiLang, "Previous")}</button>
        <span className="pagination-page-label">{uiLang === "Hindi" ? `पेज ${currentPage} / ${totalPages}` : `Page ${currentPage} of ${totalPages}`}</span>
        <button type="button" disabled={currentPage >= totalPages} onClick={() => onPageChange(Math.min(totalPages, currentPage + 1))}>{tr(uiLang, "Next")}</button>
      </div>
    </div>
  );
}

function filterErpNavigation(navigation, myPermissions, role) {
  const filterItems = (items = []) => items.flatMap((item) => {
    if (item.children?.length) {
      const visibleChildren = filterItems(item.children);
      return visibleChildren.length ? [{ ...item, children: visibleChildren }] : [];
    }
    return canViewErpMenu(myPermissions, role, item.id) ? [item] : [];
  });
  return navigation
    .map((group) => ({ ...group, items: filterItems(group.items) }))
    .filter((group) => group.items.length > 0);
}

function canAccessErpModuleCard(moduleId, myPermissions, role) {
  if (role === "SuperAdmin" || myPermissions?.isUnrestricted) return true;
  const filtered = filterErpNavigation(getErpNavigation(moduleId), myPermissions, role);
  return filtered.some((group) => group.items.some((item) =>
    item.children?.length ? item.children.some((child) => child.id !== "dashboard") : item.id !== "dashboard",
  ));
}

function App() {
  const [view, setView] = useState("public");
  const [role, setRole] = useState("Admin");
  const [erpAuthenticated, setErpAuthenticated] = useState(false);
  const [account, setAccount] = useState(null);
  const [showAdmission, setShowAdmission] = useState(false);
  const [activeBranch, setActiveBranch] = useState(() => getActiveBranchCode());
  const [erpContext, setErpContext] = useState(null);
  const [publicSetup, setPublicSetup] = useState(null);
  const [myPermissions, setMyPermissions] = useState(null);
  const [initialScreenLabel, setInitialScreenLabel] = useState("");
  const [uiLang, setUiLang] = useState(() => window.localStorage.getItem("school-erp-ui-lang") || "English");
  const [hindiTyping, setHindiTyping] = useState(() => window.localStorage.getItem("school-erp-hindi-typing") === "1");
  const [showWizard, setShowWizard] = useState(false);

  function toggleUiLang() {
    setUiLang((current) => {
      const next = current === "Hindi" ? "English" : "Hindi";
      window.localStorage.setItem("school-erp-ui-lang", next);
      if (next === "Hindi") {
        setHindiTyping(true);
        window.localStorage.setItem("school-erp-hindi-typing", "1");
      }
      return next;
    });
  }

  function toggleHindiTyping() {
    setHindiTyping((current) => {
      const next = !current;
      window.localStorage.setItem("school-erp-hindi-typing", next ? "1" : "0");
      return next;
    });
  }

  async function refreshPublicSetup() {
    try {
      const data = await readApiResponse(await apiFetch("/api/public/school-setup"));
      setPublicSetup(data);
    } catch {
      // Public setup is optional on first launch.
    }
  }

  async function refreshErpContext() {
    try {
      const [contextData, permissionsData] = await Promise.all([
        readApiResponse(await apiFetch("/api/erp/context")),
        readApiResponse(await apiFetch("/api/auth/my-permissions")).catch(() => null),
      ]);
      setErpContext(contextData);
      if (permissionsData) setMyPermissions(permissionsData);
      refreshPublicSetup();
    } catch {
      // Context is optional; fallback labels remain active if unreachable.
    }
  }

  useEffect(() => {
    refreshPublicSetup();
    const token = window.sessionStorage.getItem(ERP_TOKEN_KEY);
    if (!token) return;
    apiFetch("/api/auth/me")
      .then(readApiResponse)
      .then((currentAccount) => {
        setAccount(currentAccount);
        setErpAuthenticated(Boolean(currentAccount?.role && currentAccount.role !== "Student"));
      })
      .catch(() => {
        window.sessionStorage.removeItem(ERP_TOKEN_KEY);
        setAccount(null);
        setErpAuthenticated(false);
        setMyPermissions(null);
      });
  }, []);

  useEffect(() => {
    if (erpAuthenticated) {
      refreshErpContext();
    } else {
      setErpContext(null);
      setMyPermissions(null);
      setShowWizard(false);
    }
  }, [erpAuthenticated]);

  useEffect(() => {
    const serverLang = erpContext?.systemPreferences?.language;
    if (!window.localStorage.getItem("school-erp-ui-lang") && (serverLang === "English" || serverLang === "Hindi")) {
      setUiLang(serverLang);
    }
  }, [erpContext?.systemPreferences?.language]);

  useEffect(() => {
    if (!erpAuthenticated || !erpContext || view !== "erp-modules") return;
    const isAdminSetupRole = account?.role === "SuperAdmin" || account?.role === "Principal";
    if (!isAdminSetupRole) return;
    const c = erpContext.checklist || {};
    const setupIncomplete = !(c.hasProfile && c.hasBranch && c.hasSession && c.hasClasses);
    if (setupIncomplete && !window.sessionStorage.getItem("school-erp-wizard-dismissed")) {
      setShowWizard(true);
    }
  }, [erpAuthenticated, erpContext, account?.role, view]);

  function changeBranch(branchCode) {
    const next = branchCode || "ALL";
    setActiveBranchCode(next);
    setActiveBranch(next);
  }

  function openPortal(nextRole) {
    setRole(nextRole);
    setView(nextRole === "Admin" ? (erpAuthenticated ? "erp-modules" : "erp-login") : "portal");
  }

  function completeLogin(session) {
    window.sessionStorage.setItem(ERP_TOKEN_KEY, session.accessToken);
    setAccount(session.user);
    setErpAuthenticated(Boolean(session.user?.role && session.user.role !== "Student"));
    setRole(session.user.role);
  }

  async function logout() {
    try {
      await apiFetch("/api/auth/logout", { method: "POST" });
    } catch (logoutError) {
      window.alert(`The sign-in could not be revoked on the server: ${logoutError.message}`);
    } finally {
      window.sessionStorage.removeItem(ERP_TOKEN_KEY);
      setAccount(null);
      setErpAuthenticated(false);
      setMyPermissions(null);
      setView("public");
    }
  }

  return (
    <UiLangContext.Provider value={{ uiLang, hindiTyping, toggleUiLang, toggleHindiTyping }}>
      {view === "public" ? (
        <>
          <PublicSite
            publicSetup={publicSetup}
            onDashboard={() => openPortal("Admin")}
            onApply={() => setShowAdmission(true)}
            onRole={openPortal}
          />
          {showAdmission && <AdmissionModal publicSetup={publicSetup} onClose={() => setShowAdmission(false)} />}
        </>
      ) : view === "erp-login" ? (
        <ErpLoginPage
          expectedRole="Administrator"
          publicSetup={publicSetup}
          onLogin={(session) => { completeLogin(session); setView("erp-modules"); }}
          onWebsite={() => setView("public")}
        />
      ) : view === "portal" ? (
        <PortalPage
          role={role}
          account={account}
          publicSetup={publicSetup}
          onLogin={(session) => completeLogin(session)}
          onLogout={logout}
          onAdmin={() => openPortal("Admin")}
          onWebsite={() => setView("public")}
        />
      ) : view === "erp-modules" && erpAuthenticated ? (
        <>
          <ModuleLauncher
            account={account}
            erpContext={erpContext}
            myPermissions={myPermissions}
            activeBranch={activeBranch}
            uiLang={uiLang}
            hindiTyping={hindiTyping}
            onToggleLang={toggleUiLang}
            onToggleHindiTyping={toggleHindiTyping}
            onOpenWizard={() => setShowWizard(true)}
            onContextChanged={refreshErpContext}
            onChangeBranch={changeBranch}
            onSelect={(moduleId, screenLabel = "") => {
              setInitialScreenLabel(screenLabel);
              setView(`erp:${moduleId}`);
            }}
            onLogout={logout}
          />
          {showWizard && (
            <SetupWizardModal
              apiFetch={apiFetch}
              readApiResponse={readApiResponse}
              apiBaseUrl={API_BASE_URL}
              erpContext={erpContext}
              uiLang={uiLang}
              hindiTyping={hindiTyping}
              onRefreshContext={refreshErpContext}
              onCompleted={() => {
                window.sessionStorage.setItem("school-erp-wizard-dismissed", "1");
                setShowWizard(false);
                refreshErpContext();
              }}
              onSkip={() => {
                window.sessionStorage.setItem("school-erp-wizard-dismissed", "1");
                setShowWizard(false);
              }}
              onOpenStaff={() => {
                window.sessionStorage.setItem("school-erp-wizard-dismissed", "1");
                setShowWizard(false);
                setInitialScreenLabel("Staff & teachers");
                setView("erp:hrms");
              }}
            />
          )}
        </>
      ) : view.startsWith("erp:") && erpAuthenticated ? (
        <ErpWorkspace
          moduleId={view.slice(4)}
          initialScreenLabel={initialScreenLabel}
          account={account}
          erpContext={erpContext}
          myPermissions={myPermissions}
          activeBranch={activeBranch}
          uiLang={uiLang}
          hindiTyping={hindiTyping}
          onToggleLang={toggleUiLang}
          onToggleHindiTyping={toggleHindiTyping}
          onOpenWizard={() => setShowWizard(true)}
          onChangeBranch={changeBranch}
          onContextChanged={refreshErpContext}
          onNavigateScreen={(moduleId, screenLabel = "") => {
            setInitialScreenLabel(screenLabel);
            setView(`erp:${moduleId}`);
          }}
          onOpenVerifyTeachers={() => {
            setInitialScreenLabel("Verify teachers");
            setView("erp:hrms");
          }}
          onSelectModule={() => {
            setInitialScreenLabel("");
            setView("erp-modules");
          }}
          onLogout={logout}
        />
      ) : (
        <>
          <PublicSite
            publicSetup={publicSetup}
            onDashboard={() => openPortal("Admin")}
            onApply={() => setShowAdmission(true)}
            onRole={openPortal}
          />
          {showAdmission && <AdmissionModal publicSetup={publicSetup} onClose={() => setShowAdmission(false)} />}
        </>
      )}
    </UiLangContext.Provider>
  );
}

function ErpLoginPage({ onLogin, onWebsite, publicSetup, expectedRole = "Administrator" }) {
  const schoolName = publicSetup?.school?.name || "";
  const logoUrl = publicSetup?.school?.logoUrl || "";
  const [loginId, setLoginId] = useState("");
  const [password, setPassword] = useState("");
  const [showPassword, setShowPassword] = useState(false);
  const [error, setError] = useState("");
  const [submitting, setSubmitting] = useState(false);

  async function submit(event) {
    event.preventDefault();
    setError("");
    setSubmitting(true);
    try {
      const response = await apiFetch("/api/auth/login", {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify({ username: loginId, password, expectedRole }),
      });
      onLogin(await readApiResponse(response));
    } catch (loginError) {
      setError(loginError.message);
    } finally {
      setSubmitting(false);
    }
  }

  return (
    <main className="erp-gateway">
      <header className="gateway-header"><Brand schoolName={schoolName} logoUrl={logoUrl} /><button className="portal-link" onClick={onWebsite}><ArrowUpRight size={14} /> Public website</button></header>
      <section className="erp-login-layout">
        <div className="erp-login-story">
          <span className="gateway-orbit gateway-orbit-one" /><span className="gateway-orbit gateway-orbit-two" />
          <p className="eyebrow">{(schoolName || "School ERP").toUpperCase()}</p>
          <h1>Everything your school needs,<br /><em>all in one place.</em></h1>
          <p>Sign in to manage learning, books, people, transport and hostel operations from one connected workspace.</p>
          <div className="login-feature-pills"><span><BookOpen size={15} /> Learning</span><span><Library size={15} /> Library</span><span><Users size={15} /> People</span></div>
        </div>
        <form className="erp-login-card" onSubmit={submit}>
          <div className="login-card-icon"><KeyRound size={21} /></div>
          <p className="eyebrow">WELCOME BACK</p>
          <h2>Sign in to {expectedRole === "Administrator" ? "ERP" : `${expectedRole} portal`}</h2>
          <p className="login-card-subtitle">Use the login details provided by your school administrator.</p>
          <label>Login ID<input autoComplete="username" required value={loginId} onChange={(event) => setLoginId(event.target.value)} placeholder="Enter your login ID" /></label>
          <label>Password
            <span className="password-input-wrap">
              <input
                autoComplete="current-password"
                required
                type={showPassword ? "text" : "password"}
                value={password}
                onChange={(event) => setPassword(event.target.value)}
                placeholder="Enter your password"
              />
              <button
                type="button"
                className="password-toggle"
                onClick={() => setShowPassword((visible) => !visible)}
                aria-label={showPassword ? "Hide password" : "Show password"}
                title={showPassword ? "Hide password" : "Show password"}
              >
                {showPassword ? <EyeOff size={17} /> : <Eye size={17} />}
              </button>
            </span>
          </label>
          {error && <div className="login-error" role="alert">{error}</div>}
          <button className="button button-primary login-submit" type="submit" disabled={submitting}>{submitting ? "Signing in..." : "Sign in"} <ArrowRight size={15} /></button>
          <div className="login-default-note"><ShieldCheck size={15} /><span>Passwords are case-sensitive. Contact your school administrator if you need account help.</span></div>
        </form>
      </section>
      <footer className="gateway-footer"><span>© {new Date().getFullYear()} {schoolName || "School ERP"}</span><span><ShieldCheck size={13} /> School management workspace</span></footer>
    </main>
  );
}

function ModuleLauncher({
  account,
  erpContext,
  myPermissions,
  activeBranch,
  uiLang = "English",
  hindiTyping = false,
  onToggleLang,
  onToggleHindiTyping,
  onOpenWizard,
  onContextChanged,
  onChangeBranch,
  onSelect,
  onLogout,
}) {
  const [showAddons, setShowAddons] = useState(false);
  const [demoBusy, setDemoBusy] = useState(false);
  const [demoNotice, setDemoNotice] = useState("");
  const schoolName = erpContext?.school?.name || "";
  const sessionLabel = erpContext?.activeSession || "";
  const branches = erpContext?.branches || [];
  const checklist = erpContext?.checklist || {};
  const canReviewApprovals = canViewErpMenu(myPermissions, account?.role, "hrms-verify-teachers");
  const canRunWizard = account?.role === "SuperAdmin" || account?.role === "Principal" || canAccessErpModuleCard("setup", myPermissions, account?.role);
  const steps = [
    { done: checklist.hasProfile && checklist.hasBranch, label: "1. School profile & branches", moduleId: "setup", screen: "Branches / campuses" },
    { done: checklist.hasSession && checklist.hasClasses, label: "2. Academic year & classes", moduleId: "setup", screen: "Classes & sections" },
    { done: checklist.hasStaff, label: "3. Add teachers & staff", moduleId: "hrms", screen: "Staff & teachers" },
    { done: checklist.hasStudents, label: "4. Enroll students", moduleId: "admissions", screen: "Student directory" },
  ];
  const completedSteps = steps.filter((step) => step.done).length;
  const visibleCards = (showAddons ? erpModuleCards : erpModuleCards.filter((card) => !card.optional))
    .filter((card) => !card.disabled && canAccessErpModuleCard(card.id, myPermissions, account?.role));

  async function handleDemoData(action) {
    if (demoBusy) return;
    setDemoBusy(true);
    setDemoNotice("");
    try {
      const response = await apiFetch("/api/setup/demo-data", {
        method: action === "clear" ? "DELETE" : "POST",
      });
      const result = await readApiResponse(response);
      setDemoNotice(result?.message || (action === "clear" ? "Sample demo data cleared." : "Sample demo data loaded."));
      if (onContextChanged) onContextChanged();
    } catch (err) {
      setDemoNotice(err.message || "Could not update sample demo data.");
    } finally {
      setDemoBusy(false);
    }
  }

  const roleShortcuts = [];
  if (canRunWizard) {
    roleShortcuts.push({
      key: "wizard",
      label: uiLang === "Hindi" ? "4-चरण सेटअप विज़ार्ड खोलें" : "Guided Setup Wizard",
      sub: uiLang === "Hindi" ? "5 मिनट में स्कूल सेट करें" : "Configure school in 4 steps",
      icon: Sparkles,
      onClick: onOpenWizard,
    });
  }
  if (canReviewApprovals || account?.role === "Principal") {
    roleShortcuts.push({
      key: "approvals",
      label: uiLang === "Hindi" ? `पेंडिंग अप्रूवल (${erpContext?.pendingApprovalsCount || 0})` : `Verify Teachers (${erpContext?.pendingApprovalsCount || 0})`,
      sub: uiLang === "Hindi" ? "खाते स्वीकृत या अस्वीकृत करें" : "Approve or review accounts",
      icon: ShieldCheck,
      onClick: () => onSelect("hrms", "Verify teachers"),
    });
  }
  if (account?.role === "Accountant" || canAccessErpModuleCard("finance", myPermissions, account?.role)) {
    if (account?.role === "Accountant" || account?.role === "Principal" || account?.role === "SuperAdmin") {
      roleShortcuts.push({
        key: "fees",
        label: uiLang === "Hindi" ? "फीस जमा करें व रसीद" : "Collect Fee / Receipts",
        sub: uiLang === "Hindi" ? "त्वरित बिलिंग व रसीद" : "Quick billing & receipts",
        icon: CreditCard,
        onClick: () => onSelect("finance", "Fee collection & receipts"),
      });
    }
  }
  if (account?.role === "Teacher" || account?.role === "Principal" || account?.role === "SuperAdmin") {
    if (canAccessErpModuleCard("lms", myPermissions, account?.role)) {
      roleShortcuts.push({
        key: "timetable",
        label: uiLang === "Hindi" ? "टाइमटेबल और होमवर्क" : "Class Timetable & Homework",
        sub: uiLang === "Hindi" ? "दैनिक कक्षा समय-सारणी" : "Daily class schedule",
        icon: CalendarDays,
        onClick: () => onSelect("lms", account?.role === "Teacher" ? "Homework & assignments" : "Auto timetable builder"),
      });
    }
  }
  if (account?.role === "SuperAdmin") {
    roleShortcuts.push({
      key: "permissions",
      label: uiLang === "Hindi" ? "यूज़र अनुमतियाँ (Permissions)" : "User Menu Permissions",
      sub: uiLang === "Hindi" ? "1-क्लिक एक्सेस प्रीसेट" : "1-click access presets",
      icon: KeyRound,
      onClick: () => onSelect("user-management", "Menu permissions"),
    });
  }

  return (
    <main className="erp-gateway module-launcher">
      <header className="gateway-header">
        <Brand schoolName={schoolName} logoUrl={erpContext?.school?.logoUrl} />
        <div className="launcher-header-actions">
          {onToggleHindiTyping && (
            <button
              type="button"
              className={`filter-button ${hindiTyping ? "filter-button-active" : ""}`}
              onClick={onToggleHindiTyping}
              title="अंग्रेजी कीबोर्ड से हिन्दी में लिखने के लिए चालू करें (जैसे: rahul + Space = राहुल)"
            >
              {hindiTyping ? "अ हिंदी टाइपिंग: चालू" : "अ हिंदी टाइपिंग: बंद"}
            </button>
          )}
          {onToggleLang && (
            <button type="button" className={`filter-button ${uiLang === "Hindi" ? "filter-button-active" : ""}`} onClick={onToggleLang} title="Switch interface language">
              {uiLang === "Hindi" ? "EN / हिं ✓" : "EN / हिं"}
            </button>
          )}
          <label className="branch-switcher-pill" aria-label="Active branch">
            <Building2 size={14} />
            <select value={activeBranch} onChange={(event) => onChangeBranch(event.target.value)}>
              <option value="ALL">{tr(uiLang, `All branches (${branches.length})`)}</option>
              {branches.map((branch) => (
                <option key={branch.code || branch.name} value={branch.code || branch.name}>
                  {branch.code ? `${branch.code} · ${branch.name}` : branch.name}
                </option>
              ))}
            </select>
          </label>
          <button className="gateway-logout" onClick={onLogout}><LogOut size={15} /> {tr(uiLang, "Sign out")}</button>
        </div>
      </header>
      <section className="module-launcher-content">
        <p className="eyebrow">{(schoolName || tr(uiLang, "School ERP")).toUpperCase()} · {sessionLabel || tr(uiLang, "Configure Academic Year in School Setup")}</p>
        <h1>{uiText(uiLang, "chooseModuleTitle")}</h1>
        <p className="welcome-subtitle">{uiText(uiLang, "chooseModuleSub")}</p>
        {canReviewApprovals && erpContext?.pendingApprovalsCount > 0 && (
          <button
            type="button"
            className="approval-alert-banner"
            onClick={() => onSelect("hrms", "Verify teachers")}
          >
            <Bell size={16} />
            <span>
              <strong>
                {uiLang === "Hindi"
                  ? `${erpContext.pendingApprovalsCount} उपयोगकर्ता स्वीकृति की प्रतीक्षा में हैं`
                  : `${erpContext.pendingApprovalsCount} user${erpContext.pendingApprovalsCount === 1 ? "" : "s"} waiting for approval`}
              </strong>
              <small>
                {uiLang === "Hindi"
                  ? "शिक्षक सत्यापन खोलने और खाते स्वीकृत/अस्वीकृत करने के लिए क्लिक करें।"
                  : "Click to open Verify teachers and approve or reject accounts."}
              </small>
            </span>
            <ArrowRight size={16} />
          </button>
        )}
        {roleShortcuts.length > 0 && (
          <div className="role-shortcuts-card">
            <div className="quick-start-head">
              <div>
                <strong>{uiText(uiLang, "roleQuickHeading")} ({account?.role || "Staff"})</strong>
                <small>{uiLang === "Hindi" ? "आपके रोल के मुख्य काम एक क्लिक में।" : "Most used everyday actions for your role."}</small>
              </div>
              {account?.role === "SuperAdmin" && (
                <div className="role-demo-actions">
                  {!erpContext?.hasDemoData ? (
                    <button type="button" className="filter-button" disabled={demoBusy} onClick={() => handleDemoData("load")}>
                      <Sparkles size={14} /> {demoBusy ? tr(uiLang, "Loading demo...") : tr(uiLang, "Load Sample Demo Data")}
                    </button>
                  ) : (
                    <button type="button" className="filter-button" disabled={demoBusy} onClick={() => handleDemoData("clear")}>
                      <Trash2 size={14} /> {demoBusy ? tr(uiLang, "Clearing...") : tr(uiLang, "Clear Demo Data")}
                    </button>
                  )}
                </div>
              )}
            </div>
            {demoNotice && <p className="demo-inline-note">{demoNotice}</p>}
            <div className="role-shortcut-grid">
              {roleShortcuts.map((shortcut) => {
                const SIcon = shortcut.icon;
                return (
                  <button key={shortcut.key} type="button" className="role-shortcut-pill" onClick={shortcut.onClick}>
                    <SIcon size={15} />
                    <span>
                      <strong>{shortcut.label}</strong>
                      <small>{shortcut.sub}</small>
                    </span>
                  </button>
                );
              })}
            </div>
          </div>
        )}
        <div className="quick-start-card">
          <div className="quick-start-head">
            <div>
              <strong>{uiText(uiLang, "quickStartTitle")} ({completedSteps}/{steps.length} {uiLang === "Hindi" ? "तैयार" : "ready"})</strong>
              <small>{uiText(uiLang, "quickStartSub")}</small>
            </div>
            <div className="quick-start-head-actions">
              {canRunWizard && (
                <button type="button" className="filter-button" onClick={onOpenWizard}>
                  <Sparkles size={14} /> {uiText(uiLang, "wizardTitle")}
                </button>
              )}
              <button type="button" className="filter-button" onClick={() => setShowAddons((current) => !current)}>
                {showAddons ? tr(uiLang, "Hide extra tools") : tr(uiLang, "Show extra tools (Transport, Library, Hostel)")}
              </button>
            </div>
          </div>
          <div className="quick-start-steps">
            {steps.map((step) => {
              const targetScreen = erpModuleByLabel[step.screen];
              const stepAllowed = canAccessErpModuleCard(step.moduleId, myPermissions, account?.role)
                && canViewErpMenu(myPermissions, account?.role, targetScreen?.id || "");
              return (
                <button
                  key={step.label}
                  type="button"
                  className={`quick-step-pill ${step.done ? "quick-step-done" : ""}`}
                  disabled={!stepAllowed}
                  title={!stepAllowed ? "Permission required to open this screen" : tr(uiLang, step.label)}
                  onClick={() => stepAllowed && onSelect(step.moduleId, step.screen)}
                >
                  <span className="quick-step-check">{step.done ? <Check size={13} /> : <ArrowRight size={13} />}</span>
                  <span>{tr(uiLang, step.label)}</span>
                </button>
              );
            })}
          </div>
        </div>
        <div className="module-card-grid">
          {visibleCards.map((module, index) => {
            const Icon = menuIcons[module.icon] ?? BookOpen;
            return (
              <button
                key={module.id}
                className={`module-launch-card ${module.disabled ? "module-launch-card-disabled" : ""}`}
                disabled={module.disabled}
                onClick={() => onSelect(module.id)}
              >
                <span className={`module-card-icon module-card-tone-${index % 7}`}><Icon size={20} /></span>
                <span className="module-card-copy">
                  <strong>{tr(uiLang, module.label)} {module.optional && <em className="module-optional-tag">{tr(uiLang, "Optional")}</em>}</strong>
                  <small>{tr(uiLang, module.description)}</small>
                </span>
                {module.disabled ? <span className="module-soon">{tr(uiLang, "Coming soon")}</span> : <ArrowUpRight size={17} className="module-card-arrow" />}
              </button>
            );
          })}
        </div>
        <div className="launcher-note">
          <ShieldCheck size={16} />
          <span>
            {uiLang === "Hindi"
              ? <>लॉगिन: <strong>{account?.username || "super_admin"}</strong> · सक्रिय शाखा: <strong>{activeBranch === "ALL" ? tr(uiLang, "All branches") : activeBranch}</strong></>
              : <>Signed in as <strong>{account?.username || "super_admin"}</strong>. Active view: <strong>{activeBranch === "ALL" ? "All branches" : activeBranch}</strong>.</>}
          </span>
        </div>
      </section>
      <footer className="gateway-footer"><span>© {new Date().getFullYear()} {schoolName || tr(uiLang, "School ERP")}</span><span>{tr(uiLang, "Choose a module above")}</span></footer>
    </main>
  );
}

function formatPunchTime(isoString) {
  if (!isoString) return "—";
  return new Date(isoString).toLocaleTimeString([], { hour: "2-digit", minute: "2-digit" });
}

function todayIsoDate() {
  const now = new Date();
  const y = now.getFullYear();
  const m = String(now.getMonth() + 1).padStart(2, "0");
  const d = String(now.getDate()).padStart(2, "0");
  return `${y}-${m}-${d}`;
}

function monthStartIsoDate() {
  return `${todayIsoDate().slice(0, 7)}-01`;
}

function DonutChart({ segments, centerValue, centerLabel }) {
  const total = segments.reduce((sum, seg) => sum + seg.value, 0);
  const radius = 44;
  const circumference = 2 * Math.PI * radius;
  let offset = 0;

  return (
    <div className="donut-chart-wrap">
      <svg viewBox="0 0 120 120" className="donut-svg" aria-hidden="true">
        <circle cx="60" cy="60" r={radius} fill="none" stroke="#e9efea" strokeWidth="14" />
        {total > 0 && segments.map((seg) => {
          const slice = (seg.value / total) * circumference;
          const dashArray = `${slice} ${circumference - slice}`;
          const dashOffset = -offset;
          offset += slice;
          return (
            <circle
              key={seg.label}
              cx="60"
              cy="60"
              r={radius}
              fill="none"
              stroke={seg.color}
              strokeWidth="14"
              strokeDasharray={dashArray}
              strokeDashoffset={dashOffset}
              transform="rotate(-90 60 60)"
              strokeLinecap="butt"
            />
          );
        })}
        <text x="60" y="57" textAnchor="middle" className="donut-center-value">{centerValue}</text>
        <text x="60" y="73" textAnchor="middle" className="donut-center-label">{centerLabel}</text>
      </svg>
      <div className="donut-legend">
        {segments.map((seg) => (
          <div key={seg.label} className="donut-legend-row">
            <span className="donut-swatch" style={{ backgroundColor: seg.color }} />
            <span className="donut-legend-name">{seg.label}</span>
            <strong>{seg.value}</strong>
          </div>
        ))}
      </div>
    </div>
  );
}

function ModuleOverview({ module, navigation, erpContext, activeBranch, onNavigate }) {
  const { uiLang } = useContext(UiLangContext);
  const [stats, setStats] = useState(null);
  const [hrmsDash, setHrmsDash] = useState(null);
  const [activeDrilldown, setActiveDrilldown] = useState("punched");
  const [loading, setLoading] = useState(true);

  const pages = [];
  function collect(items) {
    for (const entry of items) {
      if (entry.id && entry.id !== "dashboard" && !entry.disabled) pages.push(entry);
      collect(entry.items ?? entry.children ?? []);
    }
  }
  collect(navigation.flatMap((group) => group.items));
  const schoolName = erpContext?.school?.name || "School ERP";
  const isHrms = module.id === "hrms";

  async function loadDashboard() {
    setLoading(true);
    try {
      const [modStats, hrmsData] = await Promise.all([
        apiFetch(`/api/erp/module-dashboard/${module.id}`).then(readApiResponse).catch(() => null),
        isHrms ? apiFetch("/api/hrms/dashboard").then(readApiResponse).catch(() => null) : Promise.resolve(null),
      ]);
      setStats(modStats);
      setHrmsDash(hrmsData);
    } finally {
      setLoading(false);
    }
  }

  useEffect(() => {
    loadDashboard();
  }, [module.id, activeBranch]);

  const series = stats?.series || [];
  const maxSeriesCount = Math.max(1, ...series.map((s) => s.count));
  const chartColors = ["#216653", "#3a89c9", "#d9822b", "#6e59a5", "#1f8a70", "#c4515c", "#4d6b5e"];
  const statusList = stats?.statusBreakdown || [];
  const donutSegments = isHrms && hrmsDash
    ? [
      { label: "On time", value: Math.max(0, hrmsDash.presentCount - hrmsDash.lateCount), color: "#216653" },
      { label: "Late arrival", value: hrmsDash.lateCount, color: "#d9822b" },
      { label: "Absent", value: hrmsDash.absentCount, color: "#c4515c" },
    ]
    : (statusList.length
      ? statusList.map((item, idx) => ({ label: item.label, value: item.count, color: chartColors[idx % chartColors.length] }))
      : [{ label: "Configured", value: stats?.screensConfigured || 0, color: "#216653" }, { label: "Empty", value: Math.max(0, (stats?.totalScreens || 1) - (stats?.screensConfigured || 0)), color: "#dce5de" }]);

  const hrmsCards = hrmsDash ? [
    { key: "punched", label: tr(uiLang, "Punched today"), value: hrmsDash.punchedCount, note: uiLang === "Hindi" ? `कुल ${hrmsDash.totalEmployees} में से · देखने के लिए क्लिक करें` : `Out of ${hrmsDash.totalEmployees} staff · Click to view`, tone: "green" },
    { key: "present", label: tr(uiLang, "Present today"), value: hrmsDash.presentCount, note: hrmsDash.totalEmployees ? `${Math.round((hrmsDash.presentCount / hrmsDash.totalEmployees) * 100)}% ${uiLang === "Hindi" ? "उपस्थिति दर" : "attendance rate"}` : "Click for punch times", tone: "blue" },
    { key: "absent", label: tr(uiLang, "Absent today"), value: hrmsDash.absentCount, note: uiLang === "Hindi" ? "अभी तक पंच नहीं · देखने के लिए क्लिक करें" : "Not punched in yet · Click to view", tone: "lilac" },
    { key: "late", label: tr(uiLang, "Late arrivals"), value: hrmsDash.lateCount, note: uiLang === "Hindi" ? "निर्धारित समय के बाद · देखने के लिए क्लिक करें" : "Arrived after grace time · Click to view", tone: "peach" },
  ] : [];

  const maxWeekly = Math.max(1, ...(hrmsDash?.weeklyTrend || []).map((day) => day.present + day.absent));

  return (
    <>
      <div className="welcome-row">
        <div>
          <p className="eyebrow">{schoolName.toUpperCase()} · {tr(uiLang, module.label).toUpperCase()}</p>
          <h1>{tr(uiLang, `${module.label} overview`)}</h1>
          <p className="welcome-subtitle">
            {uiLang === "Hindi"
              ? `${activeBranch === "ALL" ? "सभी शाखाएँ दिख रही हैं।" : `सक्रिय शाखा: ${activeBranch}।`} लाइव सारांश, चार्ट व त्वरित कार्य।`
              : `${activeBranch === "ALL" ? "Viewing all branches." : `Active branch: ${activeBranch}.`} Live summary, charts, and quick actions.`}
          </p>
        </div>
        <div className="welcome-actions">
          <button className="button button-outline" onClick={loadDashboard}><RefreshCw size={14} /> {tr(uiLang, "Refresh")}</button>
          {isHrms && (
            <button className="button button-primary" onClick={() => onNavigate("Staff attendance history")}>
              <Clock3 size={15} /> {tr(uiLang, "Staff attendance history")}
            </button>
          )}
        </div>
      </div>

      {isHrms && hrmsDash ? (
        <>
          {hrmsDash.pendingApprovalsCount > 0 && (
            <button
              type="button"
              className="approval-alert-banner"
              onClick={() => onNavigate("Verify teachers")}
            >
              <Bell size={16} />
              <span>
                <strong>{hrmsDash.pendingApprovalsCount} teacher{hrmsDash.pendingApprovalsCount === 1 ? "" : "s"} waiting for approval</strong>
                <small>Go to Verify teachers to approve so they can mark attendance.</small>
              </span>
              <ArrowRight size={16} />
            </button>
          )}
          <section className="stats-grid">
            {hrmsCards.map((card) => (
              <button
                key={card.key}
                type="button"
                className={`stat-card stat-card-clickable ${activeDrilldown === card.key ? "stat-card-selected" : ""}`}
                onClick={() => setActiveDrilldown(card.key)}
              >
                <div className="stat-top">
                  <span>{card.label}</span>
                  <span className={`stat-icon icon-${card.tone}`}><Users size={17} /></span>
                </div>
                <strong className="stat-value">{card.value}</strong>
                <div className="stat-note"><ArrowUpRight size={13} /> {card.note}</div>
              </button>
            ))}
          </section>

          <section className="panel hrms-drilldown-panel">
            <div className="panel-heading">
              <div>
                <p className="eyebrow">{uiLang === "Hindi" ? `आज (${hrmsDash.date}) · क्लिक करके विवरण देखें` : `TODAY (${hrmsDash.date}) · CLICKABLE ATTENDANCE DETAILS`}</p>
                <h2>
                  {activeDrilldown === "punched" && (uiLang === "Hindi" ? `आज पंच करने वाले कर्मचारी (${hrmsDash.punchedEmployees.length})` : `Employees who punched today (${hrmsDash.punchedEmployees.length})`)}
                  {activeDrilldown === "present" && (uiLang === "Hindi" ? `आज उपस्थित कर्मचारी (${hrmsDash.punchedEmployees.length})` : `Present employees today (${hrmsDash.punchedEmployees.length})`)}
                  {activeDrilldown === "absent" && (uiLang === "Hindi" ? `आज अनुपस्थित कर्मचारी (${hrmsDash.absentEmployees.length})` : `Absent employees today (${hrmsDash.absentEmployees.length})`)}
                  {activeDrilldown === "late" && (uiLang === "Hindi" ? `देरी से आने वाले (${hrmsDash.lateEmployees.length})` : `Late arrivals today (${hrmsDash.lateEmployees.length})`)}
                </h2>
              </div>
              <div className="drilldown-tabs">
                {[
                  ["punched", `${uiLang === "Hindi" ? "पंच" : "Punched"} (${hrmsDash.punchedCount})`],
                  ["present", `${uiLang === "Hindi" ? "उपस्थित" : "Present"} (${hrmsDash.presentCount})`],
                  ["absent", `${uiLang === "Hindi" ? "अनुपस्थित" : "Absent"} (${hrmsDash.absentCount})`],
                  ["late", `${uiLang === "Hindi" ? "देरी" : "Late"} (${hrmsDash.lateCount})`],
                ].map(([key, label]) => (
                  <button
                    key={key}
                    type="button"
                    className={`role-chip ${activeDrilldown === key ? "role-chip-active" : ""}`}
                    onClick={() => setActiveDrilldown(key)}
                  >
                    {label}
                  </button>
                ))}
              </div>
            </div>
            <div className="table-scroll">
              {activeDrilldown === "absent" ? (
                <table>
                  <thead><tr><th>{tr(uiLang, "Employee").toUpperCase()}</th><th>{tr(uiLang, "Roles").toUpperCase()}</th><th>{tr(uiLang, "Branch").toUpperCase()}</th><th>{tr(uiLang, "Status").toUpperCase()}</th></tr></thead>
                  <tbody>
                    {hrmsDash.absentEmployees.map((emp) => (
                      <tr key={emp.accountId}>
                        <td><strong className="record-title">{emp.displayName}</strong></td>
                        <td>{emp.role}</td>
                        <td>{emp.branchCode || "Default"}</td>
                        <td><span className="badge badge-amber"><i />{tr(uiLang, "Absent today")}</span></td>
                      </tr>
                    ))}
                    {!hrmsDash.absentEmployees.length && <tr><td className="empty-row" colSpan="4">{uiLang === "Hindi" ? "आज सभी कर्मचारियों ने पंच कर दिया है।" : "All staff members have punched in today."}</td></tr>}
                  </tbody>
                </table>
              ) : (
                <table>
                  <thead><tr><th>{tr(uiLang, "Employee").toUpperCase()}</th><th>{tr(uiLang, "Punch in").toUpperCase()}</th><th>{tr(uiLang, "Punch out").toUpperCase()}</th><th>{tr(uiLang, "Late arrival").toUpperCase()}</th><th>{tr(uiLang, "Branch").toUpperCase()}</th></tr></thead>
                  <tbody>
                    {(activeDrilldown === "late" ? hrmsDash.lateEmployees : hrmsDash.punchedEmployees).map((row) => (
                      <tr key={row.id}>
                        <td><strong className="record-title">{row.teacherName}</strong></td>
                        <td>{formatPunchTime(row.checkInAt)}</td>
                        <td>{row.checkOutAt ? formatPunchTime(row.checkOutAt) : (uiLang === "Hindi" ? "चेक-आउट बाकी" : "Not checked out")}</td>
                        <td>
                          {row.lateMinutes > 0
                            ? <span className="badge badge-amber"><i />{row.lateMinutes} {uiLang === "Hindi" ? "मिनट देरी" : "min late"}</span>
                            : <span className="badge badge-green"><i />{tr(uiLang, "On time")}</span>}
                        </td>
                        <td>{row.branchCode || "school"}</td>
                      </tr>
                    ))}
                    {!(activeDrilldown === "late" ? hrmsDash.lateEmployees : hrmsDash.punchedEmployees).length && (
                      <tr><td className="empty-row" colSpan="5">{uiLang === "Hindi" ? "कोई उपस्थिति रिकॉर्ड नहीं मिला।" : (activeDrilldown === "late" ? "No late arrivals today." : "No punches recorded today yet.")}</td></tr>
                    )}
                  </tbody>
                </table>
              )}
            </div>
          </section>

          <section className="dashboard-grid">
            <div className="panel">
              <div className="panel-heading"><div><p className="eyebrow">7-DAY ATTENDANCE TREND</p><h2>Daily staff attendance</h2></div></div>
              <div className="module-bar-chart">
                {(hrmsDash.weeklyTrend || []).map((day) => {
                  const presentHeight = Math.round((day.present / maxWeekly) * 100);
                  const lateHeight = Math.round((day.late / maxWeekly) * 100);
                  return (
                    <div className="mod-bar-col" key={day.date}>
                      <span className="mod-bar-count">{day.present}</span>
                      <div className="mod-bar-track">
                        <span className="mod-bar-fill" style={{ height: `${presentHeight}%`, backgroundColor: "#216653" }} title={`Present: ${day.present}`} />
                        {day.late > 0 && <span className="mod-bar-late" style={{ height: `${lateHeight}%` }} title={`Late: ${day.late}`} />}
                      </div>
                      <span className="mod-bar-label">{day.label}</span>
                    </div>
                  );
                })}
              </div>
              <div className="chart-legend"><span><i className="legend-green" /> Present</span><span><i className="legend-amber" /> Late</span></div>
            </div>
            <div className="panel">
              <div className="panel-heading"><div><p className="eyebrow">TODAY'S BREAKDOWN</p><h2>Staff punch status</h2></div></div>
              <DonutChart
                segments={donutSegments}
                centerValue={String(hrmsDash.totalEmployees)}
                centerLabel="Total staff"
              />
            </div>
          </section>
        </>
      ) : (
        <>
          <section className="stats-grid">
            <StatCard label={tr(uiLang, "Total records")} value={loading ? "…" : String(stats?.totalRecords ?? 0)} note={tr(uiLang, module.label)} icon={menuIcons[module.icon] ?? BookOpen} tone="green" trend="up" />
            <StatCard label={uiLang === "Hindi" ? "सक्रिय / स्वीकृत" : "Active / approved"} value={loading ? "…" : String(stats?.activeCount ?? 0)} note={uiLang === "Hindi" ? "सिस्टम में तैयार" : "Ready in system"} icon={Check} tone="blue" trend="neutral" />
            <StatCard label={uiLang === "Hindi" ? "लंबित / नए" : "Pending / new"} value={loading ? "…" : String(stats?.pendingCount ?? 0)} note={uiLang === "Hindi" ? "कार्रवाई प्रतीक्षित" : "Waiting action"} icon={Clock3} tone="peach" trend="neutral" />
            <StatCard label={uiLang === "Hindi" ? "सक्रिय स्क्रीन" : "Active screens"} value={loading ? "…" : `${stats?.screensConfigured ?? 0}/${stats?.totalScreens ?? pages.length}`} note={uiLang === "Hindi" ? "डेटा सहित स्क्रीन" : "Screens with data"} icon={LayoutDashboard} tone="lilac" trend="up" />
          </section>

          <section className="dashboard-grid">
            <div className="panel">
              <div className="panel-heading">
                <div><p className="eyebrow">{uiLang === "Hindi" ? "मॉड्यूल विश्लेषण" : "MODULE ANALYTICS"}</p><h2>{uiLang === "Hindi" ? `${tr(uiLang, module.label)} — रिकॉर्ड विवरण` : `${module.label} records by area`}</h2></div>
              </div>
              <div className="module-bar-chart">
                {series.map((bar, idx) => (
                  <div className="mod-bar-col" key={bar.label}>
                    <span className="mod-bar-count">{bar.count}</span>
                    <div className="mod-bar-track">
                      <span
                        className="mod-bar-fill"
                        style={{
                          height: `${bar.count > 0 ? Math.max(10, Math.round((bar.count / maxSeriesCount) * 100)) : 4}%`,
                          backgroundColor: chartColors[idx % chartColors.length],
                          opacity: bar.count > 0 ? 1 : 0.25,
                        }}
                      />
                    </div>
                    <span className="mod-bar-label" title={tr(uiLang, bar.label)}>{tr(uiLang, bar.label)}</span>
                  </div>
                ))}
              </div>
            </div>
            <div className="panel">
              <div className="panel-heading">
                <div><p className="eyebrow">{uiLang === "Hindi" ? "विभाजन" : "DISTRIBUTION"}</p><h2>{uiLang === "Hindi" ? "स्थिति विवरण" : "Status breakdown"}</h2></div>
              </div>
              <DonutChart
                segments={donutSegments.map((seg) => ({ ...seg, label: tr(uiLang, seg.label) }))}
                centerValue={String(stats?.totalRecords ?? 0)}
                centerLabel={uiLang === "Hindi" ? "रिकॉर्ड" : "Records"}
              />
            </div>
          </section>

          {stats?.recent?.length > 0 && (
            <section className="panel recent-activity-panel">
              <div className="panel-heading"><div><p className="eyebrow">{uiLang === "Hindi" ? "ताज़ा अपडेट" : "RECENT UPDATES"}</p><h2>{uiLang === "Hindi" ? `${tr(uiLang, module.label)} के नवीनतम रिकॉर्ड` : `Latest records in ${module.label}`}</h2></div></div>
              <div className="recent-list">
                {stats.recent.map((item) => (
                  <div key={item.id} className="recent-row">
                    <div><strong>{item.title}</strong><small>{item.moduleId.replaceAll("-", " ")}</small></div>
                    <span className="badge badge-green"><i />{item.status || "Active"}</span>
                  </div>
                ))}
              </div>
            </section>
          )}
        </>
      )}
    </>
  );
}

function ErpWorkspace({
  moduleId,
  initialScreenLabel,
  account,
  erpContext,
  myPermissions,
  activeBranch,
  uiLang = "English",
  hindiTyping = false,
  onToggleLang,
  onToggleHindiTyping,
  onOpenWizard,
  onChangeBranch,
  onContextChanged,
  onNavigateScreen,
  onOpenVerifyTeachers,
  onSelectModule,
  onLogout,
}) {
  const [active, setActive] = useState(initialScreenLabel || "Dashboard");
  const [menuOpen, setMenuOpen] = useState(false);
  const [sidebarHidden, setSidebarHidden] = useState(false);
  const [expandedMenus, setExpandedMenus] = useState({});
  const module = erpModuleCards.find((entry) => entry.id === moduleId);
  const navigation = filterErpNavigation(getErpNavigation(moduleId), myPermissions, account?.role);
  const canReviewApprovals = canViewErpMenu(myPermissions, account?.role, "hrms-verify-teachers");
  const schoolName = erpContext?.school?.name || "";
  const sessionLabel = erpContext?.activeSession || "";
  const branches = erpContext?.branches || [];
  const dynamicOptions = buildDynamicOptions(erpContext);

  useEffect(() => {
    setActive(initialScreenLabel || "Dashboard");
    setExpandedMenus({});
  }, [moduleId, initialScreenLabel]);

  function selectNavigationItem(label) {
    setActive(label);
    setMenuOpen(false);
  }

  function toggleSidebar() {
    if (typeof window !== "undefined" && window.innerWidth <= 820) {
      setMenuOpen((open) => !open);
    } else {
      setSidebarHidden((hidden) => !hidden);
    }
  }

  return (
    <div className="erp-layout">
      <aside className={`sidebar ${menuOpen ? "sidebar-open" : ""} ${sidebarHidden ? "sidebar-hidden" : ""}`}>
        <div className="sidebar-top">
          <Brand schoolName={schoolName} logoUrl={erpContext?.school?.logoUrl} />
          <button className="icon-button mobile-menu-close" onClick={() => setMenuOpen(false)} aria-label="Close menu"><X size={18} /></button>
        </div>
        <button className="school-switcher" onClick={onSelectModule}>
          <span className="school-monogram">{(schoolName || "S").slice(0, 1).toUpperCase()}</span>
          <span className="switcher-copy"><strong>{tr(uiLang, module?.label ?? "School ERP")}</strong><small>{schoolName || tr(uiLang, "School ERP")} · {sessionLabel || tr(uiLang, "Setup pending")}</small></span>
          <ChevronDown size={15} />
        </button>
        <div className="nav-scroll">
          {navigation.map((group) => (
            <div className="nav-group" key={group.label}>
              <p className="nav-label">{tr(uiLang, group.label)}</p>
              {group.items.map((item) => (
                <SidebarMenuItem
                  key={item.id ?? item.label}
                  item={item}
                  active={active}
                  expandedMenus={expandedMenus}
                  setExpandedMenus={setExpandedMenus}
                  onSelect={selectNavigationItem}
                />
              ))}
            </div>
          ))}
        </div>
        <div className="sidebar-bottom">
          <button className="nav-item" onClick={onSelectModule}><LayoutDashboard size={17} /><span>{tr(uiLang, "All modules")}</span></button>
          <div className="sidebar-help">
            <span className="help-icon"><CircleHelp size={17} /></span>
            <div><strong>{tr(uiLang, "Need a hand?")}</strong><small>{tr(uiLang, "School ERP support")}</small></div>
            <ArrowUpRight size={15} />
          </div>
          <button className="profile-button" onClick={onLogout}>
            <span className="avatar avatar-admin">{(account?.displayName || account?.username || "SA").slice(0, 2).toUpperCase()}</span>
            <span className="profile-copy"><strong>{account?.username || "super_admin"}</strong><small>{account?.role || "Administrator"} · {tr(uiLang, "Sign out")}</small></span>
            <LogOut size={16} />
          </button>
        </div>
      </aside>
      {menuOpen && <button className="mobile-backdrop" onClick={() => setMenuOpen(false)} aria-label="Close navigation" />}
      <main className="main-panel">
        <header className="topbar">
          <div className="breadcrumb">
            <button
              type="button"
              className="sidebar-toggle-btn icon-button"
              onClick={toggleSidebar}
              aria-label={sidebarHidden ? "Show navigation bar" : "Hide navigation bar"}
              title={sidebarHidden ? "Show navigation bar" : "Hide navigation bar"}
            >
              <Menu size={19} />
            </button>
            <span>{tr(uiLang, module?.label ?? "ERP")}</span>
            <ChevronRight size={14} />
            <strong>{active === "Dashboard" ? tr(uiLang, "Overview") : tr(uiLang, active)}</strong>
          </div>
          <div className="top-actions">
            {onToggleHindiTyping && (
              <button
                type="button"
                className={`filter-button ${hindiTyping ? "filter-button-active" : ""}`}
                onClick={onToggleHindiTyping}
                title="अंग्रेजी कीबोर्ड से हिन्दी में लिखने के लिए चालू करें (जैसे: rahul + Space = राहुल)"
              >
                {hindiTyping ? "अ हिंदी टाइपिंग: चालू" : "अ हिंदी टाइपिंग: बंद"}
              </button>
            )}
            {onToggleLang && (
              <button type="button" className={`filter-button ${uiLang === "Hindi" ? "filter-button-active" : ""}`} onClick={onToggleLang} title="Switch interface language">
                {uiLang === "Hindi" ? "EN / हिं ✓" : "EN / हिं"}
              </button>
            )}
            {moduleId === "setup" && onOpenWizard && (
              <button type="button" className="filter-button" onClick={onOpenWizard}>
                <Sparkles size={14} /> {tr(uiLang, "Setup Wizard")}
              </button>
            )}
            {canReviewApprovals && erpContext?.pendingApprovalsCount > 0 && (
              <button
                type="button"
                className="approval-topbar-pill"
                onClick={() => (moduleId === "hrms" ? selectNavigationItem("Verify teachers") : onOpenVerifyTeachers?.())}
              >
                <Bell size={14} /> {erpContext.pendingApprovalsCount} {uiLang === "Hindi" ? "स्वीकृति बाकी" : "waiting approval"}
              </button>
            )}
            <label className="branch-switcher-pill" aria-label="Switch branch">
              <Building2 size={14} />
              <select value={activeBranch} onChange={(event) => onChangeBranch(event.target.value)}>
                <option value="ALL">{tr(uiLang, "All branches")}</option>
                {branches.map((branch) => (
                  <option key={branch.code || branch.name} value={branch.code || branch.name}>
                    {branch.code ? `${branch.code} · ${branch.name}` : branch.name}
                  </option>
                ))}
              </select>
            </label>
            <button className="public-switch" onClick={onSelectModule}><LayoutDashboard size={15} /> {tr(uiLang, "All modules")}</button>
            <span className="top-divider" />
            <button className="public-switch" onClick={onLogout}><LogOut size={15} /> {tr(uiLang, "Sign out")}</button>
          </div>
        </header>
        <div className="page-content">
          {active === "Dashboard" ? (
            <ModuleOverview module={module} navigation={navigation} erpContext={erpContext} activeBranch={activeBranch} onNavigate={selectNavigationItem} />
          ) : (
            <ModulePage
              title={active}
              moduleId={moduleId}
              account={account}
              myPermissions={myPermissions}
              erpContext={erpContext}
              activeBranch={activeBranch}
              dynamicOptions={dynamicOptions}
              uiLang={uiLang}
              onContextChanged={onContextChanged}
              onNavigateScreen={onNavigateScreen}
            />
          )}
          <footer className="app-footer"><span>© {new Date().getFullYear()} {schoolName || tr(uiLang, "School ERP")}</span><span>{tr(uiLang, module?.label || "")} · {activeBranch === "ALL" ? tr(uiLang, "All branches") : activeBranch} <Sparkles size={13} /></span></footer>
        </div>
      </main>
    </div>
  );
}

function Dashboard({ onNavigate, onRole }) {
  return (
    <>
      <div className="welcome-row">
        <div><p className="eyebrow">MONDAY, 18 NOVEMBER 2024</p><h1>A lovely day to learn, <span>Admin.</span></h1><p className="welcome-subtitle">Here’s what’s happening across your school today.</p></div>
        <div className="welcome-actions"><button className="button button-outline" onClick={() => onNavigate("Reports & analytics")}><ArrowUpRight size={15} /> View reports</button><button className="button button-primary" onClick={() => onNavigate("Students")}><span className="button-plus">+</span> Add a student</button></div>
      </div>
      <div className="role-strip">
        <span className="role-hint">QUICK VIEW</span>
        <button className="role-chip role-chip-active" onClick={() => onRole("Admin")}><ShieldCheck size={14} /> Admin</button>
        <button className="role-chip" onClick={() => onRole("Teacher")}><Users size={14} /> Teacher portal</button>
        <button className="role-chip" onClick={() => onRole("Student")}><GraduationCap size={14} /> Student portal</button>
        <span className="role-spacer" /><span className="updated-note"><span className="status-dot" /> Data updated just now</span>
      </div>
      <section className="stats-grid">
        <StatCard label="Total students" value="1,284" note="+8.2% from last term" icon={GraduationCap} tone="green" trend="up" />
        <StatCard label="Present today" value="1,196" note="93.1% attendance rate" icon={ClipboardCheck} tone="blue" trend="neutral" />
        <StatCard label="Fee collection" value="₹ 8.42L" note="76% of monthly target" icon={CreditCard} tone="peach" trend="up" />
        <StatCard label="Teaching staff" value="68" note="4 on leave today" icon={Users} tone="lilac" trend="neutral" />
      </section>
      <section className="dashboard-grid">
        <div className="panel attendance-panel">
          <div className="panel-heading"><div><p className="eyebrow">SCHOOL PULSE</p><h2>Attendance overview</h2></div><button className="select-button">This week <ChevronDown size={14} /></button></div>
          <div className="attendance-summary"><strong>93.1%</strong><span className="trend-label"><ArrowUpRight size={13} /> 2.4%</span><small>average attendance</small></div>
          <div className="chart-area">
            <div className="chart-y-labels"><span>100%</span><span>75%</span><span>50%</span><span>25%</span><span>0%</span></div>
            <div className="chart">
              <div className="chart-gridline line-one" /><div className="chart-gridline line-two" /><div className="chart-gridline line-three" /><div className="chart-gridline line-four" />
              <div className="bar-set">{[72, 85, 67, 93, 79, 95, 78].map((height, index) => <div className="bar-column" key={index}><span className="bar-value" style={{ height: `${height}%` }} /><span className="bar-value bar-muted" style={{ height: `${Math.min(height - 16, 68)}%` }} /></div>)}</div>
              <div className="chart-x-labels"><span>Mon</span><span>Tue</span><span>Wed</span><span>Thu</span><span>Fri</span><span>Sat</span><span>Sun</span></div>
            </div>
          </div>
          <div className="chart-legend"><span><i className="legend-green" /> Present</span><span><i className="legend-mint" /> Expected</span></div>
        </div>
        <div className="panel events-panel">
          <div className="panel-heading"><div><p className="eyebrow">SAVE THE DATE</p><h2>Upcoming events</h2></div><button className="text-button" onClick={() => onNavigate("Events calendar")}>View calendar <ArrowRight size={14} /></button></div>
          <div className="event-list">{events.map((event) => <div className="event-row" key={event.title}><div className="event-date"><strong>{event.day}</strong><span>{event.month}</span></div><div className="event-copy"><strong>{event.title}</strong><span>{event.detail}</span></div><ChevronRight size={16} /></div>)}</div>
          <button className="event-add-button" onClick={() => onNavigate("Events calendar")}><span>+</span> Add an event to calendar</button>
        </div>
      </section>
      <section className="panel students-panel">
        <div className="panel-heading students-heading"><div><p className="eyebrow">YOUR SCHOOL COMMUNITY</p><h2>Recently enrolled students <span className="subtle-count">428 total</span></h2></div><button className="text-button" onClick={() => onNavigate("Students")}>All students <ArrowRight size={14} /></button></div>
        <StudentTable students={students.slice(0, 4)} compact />
      </section>
      <section className="bottom-note"><div className="note-icon"><Sparkles size={17} /></div><div><strong>A small reminder, a big difference.</strong><span>Term 1 exam schedules are ready to share with families.</span></div><button onClick={() => onNavigate("Exam schedules")}>Review schedule <ArrowRight size={14} /></button></section>
    </>
  );
}

function StatCard({ label, value, note, icon: Icon, tone, trend }) {
  return <div className="stat-card"><div className="stat-top"><span>{label}</span><span className={`stat-icon icon-${tone}`}><Icon size={17} /></span></div><strong className="stat-value">{value}</strong><div className="stat-note">{trend === "up" ? <ArrowUpRight size={13} /> : <span className="neutral-mark">•</span>}{note}</div></div>;
}

function StudentTable({ students: rows, compact = false }) {
  return (
    <div className={`table-scroll ${compact ? "compact-table" : ""}`}>
      <table><thead><tr><th>STUDENT</th><th>STUDENT ID</th><th>CLASS</th><th>ATTENDANCE</th><th>STATUS</th><th /></tr></thead><tbody>
        {rows.map((student) => <tr key={student.id}><td><div className="student-cell"><span className={`avatar avatar-${student.color}`}>{student.initials}</span><strong>{student.name}</strong></div></td><td className="id-cell">{student.id}</td><td>{student.grade} · {student.section}</td><td><span className="attendance-cell">{student.attendance}</span></td><td><span className={`badge ${student.status === "Active" ? "badge-green" : "badge-amber"}`}><i />{student.status}</span></td><td><button className="row-more" aria-label={`More options for ${student.name}`}><MoreHorizontal size={18} /></button></td></tr>)}
        {!rows.length && <tr><td className="empty-row" colSpan="6">No students match your search.</td></tr>}
      </tbody></table>
    </div>
  );
}

function ModulePage({ title, moduleId, account, myPermissions, erpContext, activeBranch, dynamicOptions, uiLang = "English", onContextChanged, onNavigateScreen }) {
  const module = erpModuleByLabel[title];
  const perms = getScreenPermissions(myPermissions, account?.role, module?.id || "");
  if (!module) {
    return <div className="panel module-error">This menu item does not have a configured module yet.</div>;
  }
  if (!perms.canView) {
    return <div className="panel module-error">Access restricted: you do not have permission to view <strong>{module.label}</strong>.</div>;
  }
  const readOnlyScreen = perms && !perms.canCreate && !perms.canEdit && !perms.canDelete
    && !["hrms-geofence", "hrms-attendance-history", "security-audit-logs"].includes(module.id);
  const viewOnlyBanner = readOnlyScreen ? (
    <div className="view-only-banner" role="status">
      <Eye size={16} />
      <div>
        <strong>{uiText(uiLang, "viewOnlyBannerTitle")}</strong>
        <span>{uiText(uiLang, "viewOnlyBannerBody")}</span>
      </div>
    </div>
  ) : null;
  if (moduleId === "setup") {
    return <>{viewOnlyBanner}<SetupPage module={module} perms={perms} activeBranch={activeBranch} erpContext={erpContext} dynamicOptions={dynamicOptions} onContextChanged={onContextChanged} onNavigateScreen={onNavigateScreen} /></>;
  }
  if (moduleId === "user-management" && module.id === "role-menu-permissions") return <RolePermissionsPage />;
  if (moduleId === "user-management" && module.id === "security-audit-logs") return <AuditLogsPage module={module} perms={perms} />;
  if (module.id === "employees") {
    return <>{viewOnlyBanner}<StaffProfilesPage activeBranch={activeBranch} branches={erpContext?.branches || []} erpContext={erpContext} perms={perms} onContextChanged={onContextChanged} /></>;
  }
  if (module.id === "hrms-verify-teachers") {
    return <>{viewOnlyBanner}<VerifyTeachersPage perms={perms} onContextChanged={onContextChanged} /></>;
  }
  if (module.id === "hrms-geofence") {
    return <GeofenceMapPage erpContext={erpContext} activeBranch={activeBranch} />;
  }
  if (module.id === "hrms-attendance-history") {
    return <StaffAttendanceHistoryPage activeBranch={activeBranch} />;
  }
  if (module.id === "recorded-lessons") {
    return <>{viewOnlyBanner}<RecordedLessonsPage module={module} perms={perms} activeBranch={activeBranch} erpContext={erpContext} dynamicOptions={dynamicOptions} /></>;
  }
  if (module.id === "auto-timetable-generation") return <>{viewOnlyBanner}<AutomaticTimetablePage perms={perms} erpContext={erpContext} onNavigateScreen={onNavigateScreen} /></>;
  if (moduleId === "user-management" && module.id === "roles-permissions") {
    return <>{viewOnlyBanner}<div className="module-insight rbac-notice"><div className="module-insight-icon"><ShieldCheck size={18} /></div><div><strong>Built-in demo role: Super Admin (SUPER_ADM)</strong><span>This reserved role is locked. Custom roles are saved as configuration records.</span></div></div><ModuleRecordsPage module={module} perms={perms} activeBranch={activeBranch} erpContext={erpContext} dynamicOptions={dynamicOptions} onContextChanged={onContextChanged} onNavigateScreen={onNavigateScreen} /></>;
  }
  if (moduleId === "user-management" && module.id === "user-accounts") {
    return <>{viewOnlyBanner}<StaffProfilesPage mode="user" activeBranch={activeBranch} branches={erpContext?.branches || []} erpContext={erpContext} perms={perms} onContextChanged={onContextChanged} /></>;
  }
  if (moduleId === "user-management" && module.id === "user-branch-access") {
    return <>{viewOnlyBanner}<div className="module-insight rbac-notice"><div className="module-insight-icon"><ShieldCheck size={18} /></div><div><strong>Multi-branch access mapping</strong><span>Define which branches each staff user can view or transfer students across.</span></div></div><ModuleRecordsPage module={module} perms={perms} activeBranch={activeBranch} erpContext={erpContext} dynamicOptions={dynamicOptions} onContextChanged={onContextChanged} onNavigateScreen={onNavigateScreen} /></>;
  }
  return <>{viewOnlyBanner}<ModuleRecordsPage module={module} perms={perms} activeBranch={activeBranch} erpContext={erpContext} dynamicOptions={dynamicOptions} onContextChanged={onContextChanged} onNavigateScreen={onNavigateScreen} /></>;
}

function resolveFieldOptions(field, dynamicOptions) {
  if (dynamicOptions && Object.hasOwn(dynamicOptions, field.name)) {
    return dynamicOptions[field.name];
  }
  return field.options;
}

function SetupPage({ module, perms, activeBranch, erpContext, dynamicOptions, onContextChanged, onNavigateScreen }) {
  const { uiLang } = useContext(UiLangContext);
  const [records, setRecords] = useState([]);
  const [formValues, setFormValues] = useState({});
  const [editingId, setEditingId] = useState("");
  const [formOpen, setFormOpen] = useState(false);
  const [search, setSearch] = useState("");
  const [page, setPage] = useState(1);
  const [pageSize, setPageSize] = useState(10);
  const [loading, setLoading] = useState(true);
  const [saving, setSaving] = useState(false);
  const [error, setError] = useState("");
  const [notice, setNotice] = useState("");

  async function loadRecords() {
    setLoading(true);
    setError("");
    try {
      const response = await apiFetch(`/api/erp/${module.id}/records`);
      setRecords(await readApiResponse(response));
    } catch (requestError) {
      setError(requestError.message);
    } finally {
      setLoading(false);
    }
  }

  useEffect(() => {
    setFormOpen(false);
    setEditingId("");
    setSearch("");
    setPage(1);
    setNotice("");
    loadRecords();
  }, [module.id, activeBranch]);

  function startCreate() {
    if (!perms?.canCreate) {
      setError("View only: you do not have permission to create records here.");
      return;
    }
    setEditingId("");
    const defaults = Object.fromEntries(module.fields.map((field) => [field.name, field.type === "toggle" ? "false" : ""]));
    if (activeBranch && activeBranch !== "ALL" && Object.hasOwn(defaults, "branch")) {
      defaults.branch = activeBranch;
    }
    if (erpContext?.activeSession && Object.hasOwn(defaults, "academicYear")) {
      defaults.academicYear = erpContext.activeSession;
    }
    if (module.id === "fee-collection" && Object.hasOwn(defaults, "receiptNumber")) {
      const feePrefix = (erpContext?.systemPreferences?.feeReceiptPrefix || "REC-").trim();
      defaults.receiptNumber = `${feePrefix}${new Date().getFullYear()}-${String(records.length + 1).padStart(3, "0")}`;
    }
    setFormValues(defaults);
    setError("");
    setNotice("");
    setFormOpen(true);
  }

  function startEdit(record) {
    if (!perms?.canEdit) {
      setError("View only: you do not have permission to edit records here.");
      return;
    }
    setEditingId(record.id);
    setFormValues(Object.fromEntries(module.fields.map((field) => [field.name, record.fields[field.name] ?? ""])));
    setError("");
    setNotice("");
    setFormOpen(true);
  }

  async function saveRecord(event) {
    event.preventDefault();
    if (editingId ? !perms?.canEdit : !perms?.canCreate) {
      setError("Permission denied: you only have view access on this screen.");
      return;
    }
    const titleField = module.fields[0];
    const title = formValues[titleField.name]?.trim();
    if (!title) {
      setError(`${titleField.label} is required.`);
      return;
    }
    setSaving(true);
    setError("");
    setNotice("");
    try {
      const response = await apiFetch(
        editingId ? `/api/erp/${module.id}/records/${editingId}` : `/api/erp/${module.id}/records`,
        {
          method: editingId ? "PUT" : "POST",
          headers: { "Content-Type": "application/json" },
          body: JSON.stringify({ title, status: "Active", fields: formValues }),
        },
      );
      await readApiResponse(response);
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

  async function deleteRecord(record) {
    if (!perms?.canDelete) {
      setError("View only: you do not have permission to delete records here.");
      return;
    }
    if (!window.confirm(`Delete "${record.title}"? This cannot be undone.`)) return;
    setError("");
    setNotice("");
    try {
      const response = await apiFetch(`/api/erp/${module.id}/records/${record.id}`, { method: "DELETE" });
      await readApiResponse(response);
      setNotice(`${module.label} deleted.`);
      await loadRecords();
      onContextChanged?.();
    } catch (requestError) {
      setError(requestError.message);
    }
  }

  const visibleRecords = records.filter((record) =>
    `${record.title} ${Object.values(record.fields).join(" ")}`.toLowerCase().includes(search.toLowerCase()),
  );
  const totalPages = Math.max(1, Math.ceil(visibleRecords.length / pageSize));
  const currentPage = Math.min(page, totalPages);
  const pagedRecords = visibleRecords.slice((currentPage - 1) * pageSize, currentPage * pageSize);
  const columns = module.fields.slice(0, 4);

  return (
    <>
      <div className="page-title-row setup-title-row">
        <div><p className="eyebrow">{uiLang === "Hindi" ? "ईआरपी सेटअप" : "ERP CONFIGURATION"} · {tr(uiLang, module.label).toUpperCase()}</p><h1>{tr(uiLang, module.label)}</h1><p className="welcome-subtitle">{uiLang === "Hindi" ? "अपने स्कूल के लिए संगठन, शैक्षणिक सत्र व सिस्टम नियम सेट करें।" : "Configure organization, academics, and system-wide defaults for your school."}</p></div>
        <div className="welcome-actions">
          {visibleRecords.length > 0 && (
            <button
              type="button"
              className="button button-outline"
              disabled={!perms.canExport}
              title={!perms.canExport ? "View only — Export permission required" : tr(uiLang, "Export CSV")}
              onClick={() => perms.canExport && exportRowsToCsv(
                `${module.id}.csv`,
                [...module.fields.map((f) => tr(uiLang, f.label)), tr(uiLang, "Updated")],
                visibleRecords.map((r) => [...module.fields.map((f) => r.fields[f.name] ?? ""), r.updatedAtUtc || ""]),
              )}
            >
              <Download size={14} /> {tr(uiLang, "Export CSV")}
            </button>
          )}
          <button
            type="button"
            className="button button-primary"
            disabled={!perms.canCreate}
            title={!perms.canCreate ? "View only — Create permission required" : ""}
            onClick={startCreate}
          >
            <Plus size={15} /> {tr(uiLang, `Add ${module.label.toLowerCase()}`)}
          </button>
        </div>
      </div>
      <div className="setup-context-bar"><span className="setup-context-icon"><Settings size={16} /></span><div><strong>{uiLang === "Hindi" ? "सरल स्कूल सेटअप" : "Simple school setup"}</strong><small>{uiLang === "Hindi" ? "पहले स्कूल व शाखाएँ, फिर शैक्षणिक वर्ष व कक्षाएँ, फिर अवकाश व डिफ़ॉल्ट नियम भरें।" : "Complete School & branches first, then Academic year & classes, then Holidays & defaults."}</small></div><span className="setup-record-count">{tr(uiLang, `${records.length} saved`)}</span><button className="icon-button" onClick={loadRecords} aria-label="Refresh setup records"><RefreshCw size={15} /></button></div>
      {error && <div className="module-error" role="alert">{error}</div>}
      {notice && <div className="setup-success" role="status"><Check size={15} />{notice}</div>}
      {formOpen && (editingId ? perms.canEdit : perms.canCreate) && (
        <form className="panel erp-record-form setup-form" onSubmit={saveRecord}>
          <div className="panel-heading"><div><p className="eyebrow">{editingId ? (uiLang === "Hindi" ? "सेटिंग अपडेट करें" : "UPDATE CONFIGURATION") : (uiLang === "Hindi" ? "नई सेटिंग" : "NEW CONFIGURATION")}</p><h2>{editingId ? tr(uiLang, `Edit ${module.label.toLowerCase()}`) : tr(uiLang, module.label)}</h2></div><button type="button" className="icon-button" onClick={() => setFormOpen(false)} aria-label="Close form"><X size={18} /></button></div>
          <div className="setup-form-grid">{module.fields.map((field) => <SetupField key={field.name} field={field} optionsOverride={resolveFieldOptions(field, buildDynamicOptions(erpContext, formValues) ?? dynamicOptions)} value={formValues[field.name]} onChange={(value) => setFormValues((current) => ({ ...current, [field.name]: value }))} onNavigateScreen={onNavigateScreen} />)}</div>
          {module.fields.some((field) => field.type === "file") && <p className="setup-file-note">{uiLang === "Hindi" ? "अपलोड किया गया स्कूल लोगो MongoDB में सुरक्षित सहेजा जाता है।" : "Uploaded school logo is stored securely in MongoDB GridFS."}</p>}
          {error && <div className="form-error" role="alert">{error}</div>}
          <div className="record-form-actions"><button type="button" className="button button-outline" onClick={() => setFormOpen(false)}>{tr(uiLang, "Cancel")}</button><button className="button button-primary" disabled={saving || (editingId ? !perms.canEdit : !perms.canCreate)}>{saving ? tr(uiLang, "Saving...") : editingId ? tr(uiLang, "Save changes") : tr(uiLang, "Save configuration")}</button></div>
        </form>
      )}
      <div className="panel table-panel setup-records-panel">
        <div className="table-toolbar"><div className="table-tabs"><button className="table-tab-active">{uiLang === "Hindi" ? "सेटिंग्स" : "Configurations"} <span>{visibleRecords.length}</span></button></div><div className="table-actions"><label className="search-field"><Search size={15} /><input placeholder={tr(uiLang, `Search ${module.label.toLowerCase()}...`)} value={search} onChange={(event) => { setSearch(event.target.value); setPage(1); }} /></label><label className="table-page-size">{tr(uiLang, "Rows")}<select value={pageSize} onChange={(event) => { setPageSize(Number(event.target.value)); setPage(1); }}><option value={5}>5</option><option value={10}>10</option><option value={20}>20</option><option value={50}>50</option></select></label><button className="filter-button" onClick={loadRecords}><RefreshCw size={14} /> {tr(uiLang, "Refresh")}</button></div></div>
        <div className="table-scroll"><table><thead><tr>{columns.map((field) => <th key={field.name}>{tr(uiLang, field.label).toUpperCase()}</th>)}<th>{tr(uiLang, "Updated").toUpperCase()}</th><th /></tr></thead><tbody>
          {pagedRecords.map((record) => {
            const lockedRole = module.id === "roles-permissions"
              && (record.fields.isSystemRole === "true" || record.fields.roleCode === "SUPER_ADM");
            return <tr key={record.id}>{columns.map((field, index) => <td key={field.name}>{field.type === "file" && record.fields[field.name]?.startsWith("/api/setup/files/") ? <img src={`${API_BASE_URL}${record.fields[field.name]}`} alt={tr(uiLang, field.label)} className="setup-logo-thumb" /> : index === 0 ? <strong className="record-title">{record.fields[field.name] || record.title}</strong> : record.fields[field.name] || "—"}</td>)}<td className="id-cell">{record.updatedAtUtc ? new Date(record.updatedAtUtc).toLocaleDateString() : "—"}</td><td>{lockedRole ? <span className="rbac-lock-badge"><ShieldCheck size={13} /> {tr(uiLang, "Locked")}</span> : <div className="record-row-actions"><button type="button" className="row-more" disabled={!perms.canEdit} title={!perms.canEdit ? "View only — Edit permission required" : tr(uiLang, "Edit")} onClick={() => startEdit(record)} aria-label={`Edit ${record.title}`}><Pencil size={15} /></button><button type="button" className="row-more danger-action" disabled={!perms.canDelete} title={!perms.canDelete ? "View only — Delete permission required" : tr(uiLang, "Delete")} onClick={() => deleteRecord(record)} aria-label={`Delete ${record.title}`}><Trash2 size={15} /></button></div>}</td></tr>;
          })}
          {!loading && !visibleRecords.length && <tr><td className="empty-row" colSpan={columns.length + 2}>{records.length ? (uiLang === "Hindi" ? "खोज के अनुसार कोई सेटिंग नहीं मिली।" : "No configurations match your search.") : (uiLang === "Hindi" ? "अभी कोई सेटिंग नहीं है। शुरू करने के लिए पहला रिकॉर्ड जोड़ें।" : "No configurations yet. Add the first one to get started.")}</td></tr>}
          {loading && <tr><td className="empty-row" colSpan={columns.length + 2}>{uiLang === "Hindi" ? "सेटअप डेटा लोड हो रहा है..." : "Loading setup configurations…"}</td></tr>}
        </tbody></table></div>
        <TablePaginationBar totalCount={visibleRecords.length} shownCount={pagedRecords.length} page={currentPage} pageSize={pageSize} onPageChange={setPage} />
      </div>
    </>
  );
}

function SetupField({ field, optionsOverride, value, onChange, onNavigateScreen }) {
  const { uiLang, hindiTyping } = useContext(UiLangContext);
  const options = optionsOverride ?? field.options;
  const [uploading, setUploading] = useState(false);
  const [uploadError, setUploadError] = useState("");
  const canPhonetic = hindiTyping && shouldEnableHindiTypingForField(field.name, field.type);
  const emitValue = (nextVal) => onChange(canPhonetic && typeof nextVal === "string" ? convertTrailingAsciiWordOnSpace(nextVal) : nextVal);

  if (field.type === "toggle") {
    return <label className="setup-toggle-field"><span>{tr(uiLang, field.label)}</span><button type="button" role="switch" aria-checked={value === "true"} className={`setup-toggle ${value === "true" ? "setup-toggle-on" : ""}`} onClick={() => onChange(value === "true" ? "false" : "true")}><i /></button></label>;
  }
  if (field.type === "file") {
    const uploadLogo = async (event) => {
      const file = event.target.files?.[0];
      if (!file) return;
      setUploading(true);
      setUploadError("");
      try {
        const formData = new FormData();
        formData.append("file", file);
        const res = await readApiResponse(await apiFetch("/api/setup/files", { method: "POST", body: formData }));
        onChange(res.url || "");
      } catch (err) {
        setUploadError(err.message);
      } finally {
        setUploading(false);
      }
    };
    return (
      <div className="upload-field-stack">
        <label className="setup-file-field">
          {tr(uiLang, field.label)}
          <input type="file" accept="image/png,image/svg+xml,image/jpeg" onChange={uploadLogo} />
          <small>{uploading ? (uiLang === "Hindi" ? "लोगो अपलोड हो रहा है..." : "Uploading logo...") : value || (uiLang === "Hindi" ? "PNG, SVG या JPG (अधिकतम 5 MB)" : "PNG, SVG or JPG image (up to 5 MB)")}</small>
        </label>
        {uploadError && <small className="form-error">{uploadError}</small>}
        {value?.startsWith("/api/setup/files/") && (
          <img src={`${API_BASE_URL}${value}`} alt={tr(uiLang, field.label)} className="setup-logo-preview" />
        )}
      </div>
    );
  }
  if (options) {
    const selected = field.multiple ? (value ? value.split(", ").filter(Boolean) : []) : (value ?? "");
    const placeholder = field.setupDriven && !options.length
      ? (uiLang === "Hindi" ? "पहले स्कूल सेटअप में भरें (या यहाँ लिखें)" : "Configure in School Setup first (or type)")
      : field.multiple
        ? (uiLang === "Hindi" ? "एक या अधिक चुनें" : "Choose one or more")
        : (uiLang === "Hindi" ? "चुनें या टाइप करें" : "Select or type");
    return (
      <label className="setup-field">
        {tr(uiLang, field.label)}
        <Autocomplete
          multiple={Boolean(field.multiple)}
          freeSolo
          options={options}
          getOptionLabel={(opt) => tr(uiLang, String(opt))}
          noOptionsText={field.setupDriven ? (uiLang === "Hindi" ? "स्कूल सेटअप में अभी सेट नहीं है" : "Not configured in School Setup yet") : (uiLang === "Hindi" ? "कोई विकल्प नहीं" : "No options")}
          value={selected}
          onChange={(_, nextValue) => onChange(field.multiple ? nextValue.join(", ") : nextValue ?? "")}
          onInputChange={(_, nextValue, reason) => { if (reason === "input" && !field.multiple) emitValue(nextValue); }}
          renderInput={(params) => <TextField {...params} size="small" placeholder={placeholder} />}
        />
        {field.setupDriven && !options.length && onNavigateScreen && (
          <button type="button" className="setup-jump-link" onClick={() => onNavigateScreen("setup", "")}>
            {tr(uiLang, "Go to School Setup →")}
          </button>
        )}
      </label>
    );
  }
  if (field.type === "textarea") {
    return <label className="setup-field setup-field-wide">{tr(uiLang, field.label)}<textarea required={field.required} value={value ?? ""} onChange={(event) => emitValue(event.target.value)} /></label>;
  }
  return <label className="setup-field">{tr(uiLang, field.label)}<input type={field.type === "autocomplete" ? "text" : field.type} required={field.required} value={value ?? ""} onChange={(event) => emitValue(event.target.value)} /></label>;
}

function RolePermissionsPage() {
  const { uiLang } = useContext(UiLangContext);
  const [users, setUsers] = useState([]);
  const [permissionRecords, setPermissionRecords] = useState([]);
  const [permissions, setPermissions] = useState({});
  const [dirtyMenuIds, setDirtyMenuIds] = useState(() => new Set());
  const [selectedUserId, setSelectedUserId] = useState("");
  const [selectedModuleId, setSelectedModuleId] = useState("all");
  const [menuSearch, setMenuSearch] = useState("");
  const [loading, setLoading] = useState(true);
  const [saving, setSaving] = useState(false);
  const [error, setError] = useState("");
  const [notice, setNotice] = useState("");
  const modules = getRbacModuleMenus();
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
      const [accountsResponse, permissionResponse] = await Promise.all([
        apiFetch("/api/auth/accounts?activeOnly=true"),
        apiFetch("/api/erp/role-menu-permissions/records"),
      ]);
      const [accountsData, permissionData] = await Promise.all([
        readApiResponse(accountsResponse),
        readApiResponse(permissionResponse),
      ]);
      const activeUsers = (Array.isArray(accountsData) ? accountsData : [])
        .filter((account) => account.isActive !== false && account.role !== "SuperAdmin");
      setUsers(activeUsers);
      setPermissionRecords(Array.isArray(permissionData) ? permissionData : []);
      setSelectedUserId((current) => (
        current && activeUsers.some((entry) => entry.id === current)
          ? current
          : activeUsers[0]?.id ?? ""
      ));
    } catch (requestError) {
      setError(requestError.message);
    } finally {
      setLoading(false);
    }
  }

  useEffect(() => {
    loadData();
  }, []);

  const selectedUser = users.find((entry) => entry.id === selectedUserId) ?? null;

  useEffect(() => {
    if (!selectedUser) {
      setPermissions({});
      setDirtyMenuIds(new Set());
      return;
    }
    const saved = {};
    let hasSavedRecords = false;
    for (const record of permissionRecords) {
      if (record.fields.userId !== selectedUser.id) continue;
      hasSavedRecords = true;
      saved[record.fields.permissionKey] = Object.fromEntries(
        actions.map(([key]) => [key, record.fields[key] === "true"]),
      );
    }
    if (hasSavedRecords) {
      setPermissions(saved);
    } else {
      const effectiveDefaults = {};
      for (const group of modules) {
        for (const menu of group.items) {
          const resolved = getScreenPermissions(null, selectedUser.role, menu.menuId);
          if (actions.some(([key]) => resolved[key])) {
            effectiveDefaults[menu.id] = Object.fromEntries(
              actions.map(([key]) => [key, Boolean(resolved[key])]),
            );
          }
        }
      }
      setPermissions(effectiveDefaults);
    }
    setDirtyMenuIds(new Set());
  }, [permissionRecords, selectedUserId, users]);

  const moduleFilterOptions = [
    { id: "all", label: "All modules" },
    ...modules.map((entry) => ({ id: entry.id, label: entry.label })),
  ];
  const visibleModules = (selectedModuleId === "all" ? modules : modules.filter((entry) => entry.id === selectedModuleId))
    .map((entry) => {
      const q = menuSearch.trim().toLowerCase();
      if (!q) return entry;
      return {
        ...entry,
        items: entry.items.filter((menu) =>
          menu.label.toLowerCase().includes(q) || entry.label.toLowerCase().includes(q),
        ),
      };
    })
    .filter((entry) => entry.items.length > 0);
  const allVisibleMenuItems = visibleModules.flatMap((entry) => entry.items.map((menu) => ({ ...menu, moduleId: entry.id, moduleName: entry.label })));
  const formatUserNameOnly = (entry) => entry.displayName || entry.name || entry.username;

  function updatePermission(menuId, action, checked) {
    setPermissions((current) => {
      const next = { ...current, [menuId]: { ...(current[menuId] ?? {}) } };
      next[menuId][action] = checked;
      if (action !== "canView" && checked) next[menuId].canView = true;
      if (action === "canView" && !checked) {
        for (const [permission] of actions) next[menuId][permission] = false;
      }
      return next;
    });
    setDirtyMenuIds((current) => new Set(current).add(menuId));
    setNotice("");
  }

  function setMenusMode(itemsToUpdate, mode) {
    setPermissions((current) => {
      const next = { ...current };
      for (const menu of itemsToUpdate) {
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
      }
      return next;
    });
    setDirtyMenuIds((current) => new Set([...current, ...itemsToUpdate.map((menu) => menu.id)]));
    setNotice("");
  }

  function setVisibleViewOnly() {
    setMenusMode(allVisibleMenuItems, "view");
  }

  function clearVisibleMenus() {
    setMenusMode(allVisibleMenuItems, "none");
  }

  async function saveMatrix() {
    if (!selectedUser) return;
    setSaving(true);
    setError("");
    setNotice("");
    const hasSavedRecordsForUser = permissionRecords.some((record) => record.fields.userId === selectedUser.id);
    const allMenus = modules.flatMap((entry) => entry.items.map((item) => ({ ...item, moduleId: entry.id, moduleName: entry.label })));
    const targetKeys = hasSavedRecordsForUser
      ? [...dirtyMenuIds]
      : Array.from(new Set([
          ...dirtyMenuIds,
          ...allMenus.filter((entry) => actions.some(([key]) => permissions[entry.id]?.[key])).map((entry) => entry.id),
        ]));
    const changes = targetKeys.map((permissionKey) => {
      const current = permissions[permissionKey] ?? {};
      const existing = permissionRecords.find((record) =>
        record.fields.userId === selectedUser.id && record.fields.permissionKey === permissionKey,
      );
      return { permissionKey, current, existing };
    });

    try {
      const requests = changes.map(({ permissionKey, current, existing }) => {
        const menu = allMenus.find((entry) => entry.id === permissionKey);
        if (!menu) throw new Error(`Menu "${permissionKey}" could not be resolved.`);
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
          ...Object.fromEntries(actions.map(([key]) => [key, String(Boolean(current[key]))])),
        };
        const method = existing ? "PUT" : "POST";
        const url = existing
          ? `/api/erp/role-menu-permissions/records/${existing.id}`
          : "/api/erp/role-menu-permissions/records";
        return () => apiFetch(url, {
          method,
          headers: { "Content-Type": "application/json" },
          body: JSON.stringify({ title: menu.label, status: "Active", fields }),
        }).then(readApiResponse);
      });
      let failed = 0;
      for (let index = 0; index < requests.length; index += 10) {
        const results = await Promise.allSettled(requests.slice(index, index + 10).map((request) => request()));
        failed += results.filter((result) => result.status === "rejected").length;
      }
      await loadData();
      if (failed) setError(`${failed} permission update${failed === 1 ? "" : "s"} failed. Successful updates may already be saved; refresh and retry.`);
      else setNotice(`Permission matrix saved for ${selectedUser.displayName || selectedUser.username}.`);
    } catch (requestError) {
      setError(requestError.message);
    } finally {
      setSaving(false);
    }
  }

  return (
    <>
      <div className="page-title-row">
        <div><p className="eyebrow">{uiLang === "Hindi" ? "यूज़र व एक्सेस प्रबंधन · RBAC" : "USER & ACCESS MANAGEMENT · RBAC"}</p><h1>{tr(uiLang, "User Menu Permissions")}</h1><p className="welcome-subtitle">{uiLang === "Hindi" ? "किसी भी स्वीकृत यूज़र को चुनें, मेन्यू खोजें और 1-क्लिक प्रीसेट या अलग-अलग अनुमतियाँ सेट करें।" : "Select any approved user, search menus, and apply 1-click presets or fine-tune View / Create / Edit / Delete / Export / Approve access."}</p></div>
        <button className="button button-primary" onClick={saveMatrix} disabled={saving || loading || !selectedUser || !dirtyMenuIds.size}><Check size={15} />{saving ? tr(uiLang, "Saving matrix...") : tr(uiLang, "Save permission matrix")}</button>
      </div>
      <div className="module-insight rbac-notice"><div className="module-insight-icon"><ShieldCheck size={18} /></div><div><strong>{uiLang === "Hindi" ? "लाइव यूज़र मेन्यू अनुमतियाँ सक्रिय हैं" : "Live user menu permissions active"}</strong><span>{uiLang === "Hindi" ? "यहाँ केवल प्रिंसिपल द्वारा स्वीकृत सक्रिय यूज़र दिखते हैं।" : "Only users approved by the Principal appear below. Selecting a user loads their saved or assigned role permissions across menus."}</span></div></div>
      <section className="panel rbac-filter-panel">
        <label>
          {tr(uiLang, "Selected user")}
          <Autocomplete
            options={users}
            value={selectedUser}
            getOptionLabel={formatUserNameOnly}
            isOptionEqualToValue={(option, value) => option.id === value.id}
            onChange={(_, nextUser) => {
              setSelectedUserId(nextUser?.id || "");
              setNotice("");
            }}
            noOptionsText={uiLang === "Hindi" ? "कोई स्वीकृत यूज़र नहीं मिला" : "No approved users found"}
            renderInput={(params) => <TextField {...params} size="small" placeholder={uiLang === "Hindi" ? "यूज़र नाम खोजें या चुनें..." : "Search or select user name..."} />}
          />
        </label>
        <label>
          {tr(uiLang, "Assigned role")}
          <input
            type="text"
            value={selectedUser?.role || ""}
            placeholder={uiLang === "Hindi" ? "रोल देखने के लिए यूज़र चुनें" : "Select a user to view role"}
            readOnly
            disabled
          />
        </label>
        <label>
          {tr(uiLang, "Filter by module")}
          <Autocomplete
            options={moduleFilterOptions}
            disableClearable
            value={moduleFilterOptions.find((entry) => entry.id === selectedModuleId) ?? moduleFilterOptions[0]}
            getOptionLabel={(option) => tr(uiLang, option.label)}
            isOptionEqualToValue={(option, value) => option.id === value.id}
            onChange={(_, nextOption) => setSelectedModuleId(nextOption?.id || "all")}
            renderInput={(params) => <TextField {...params} size="small" placeholder={tr(uiLang, "Filter by module")} />}
          />
        </label>
        <label>
          {tr(uiLang, "Search menu name")}
          <input
            type="text"
            value={menuSearch}
            onChange={(event) => setMenuSearch(event.target.value)}
            placeholder={uiLang === "Hindi" ? "उदा. फीस, उपस्थिति, पुस्तकालय..." : "e.g., Fee, Attendance, Library..."}
          />
        </label>
      </section>
      {error && <div className="module-error" role="alert">{error}</div>}
      {notice && <div className="setup-success" role="status"><Check size={15} />{notice}</div>}
      <div className="panel table-panel rbac-matrix-panel">
        <div className="table-toolbar">
          <div className="table-tabs"><button className="table-tab-active">{tr(uiLang, "Menu access matrix")} <span>{allVisibleMenuItems.length}</span></button></div>
          <div className="table-actions rbac-preset-actions">
            <span className="rbac-preset-label">{tr(uiLang, "Quick presets:")}</span>
            <button type="button" className="filter-button" onClick={() => setMenusMode(allVisibleMenuItems, "all")} disabled={!selectedUser || !allVisibleMenuItems.length}>{tr(uiLang, "Full Access")}</button>
            <button type="button" className="filter-button" onClick={() => setMenusMode(allVisibleMenuItems, "staff")} disabled={!selectedUser || !allVisibleMenuItems.length}>{tr(uiLang, "Staff (View+Add+Edit)")}</button>
            <button type="button" className="filter-button" onClick={setVisibleViewOnly} disabled={!selectedUser || !allVisibleMenuItems.length}>{tr(uiLang, "View Only")}</button>
            <button type="button" className="filter-button danger-action" onClick={clearVisibleMenus} disabled={!selectedUser || !allVisibleMenuItems.length}>{tr(uiLang, "No Access")}</button>
            <button type="button" className="filter-button" onClick={loadData}><RefreshCw size={14} /> {tr(uiLang, "Refresh")}</button>
          </div>
        </div>
        <div className="table-scroll"><table><thead><tr><th>{uiLang === "Hindi" ? "मॉड्यूल / मेन्यू का नाम" : "MODULE / MENU NAME"}</th>{actions.map(([, label]) => <th className="rbac-action-heading" key={label}>{tr(uiLang, label).toUpperCase()}</th>)}</tr></thead><tbody>
          {visibleModules.map((module) => (
            <Fragment key={module.id}>
              <tr className="rbac-module-row">
                <td colSpan={actions.length + 1}>
                  <div className="rbac-module-header">
                    <span>{tr(uiLang, module.label)}</span>
                    <div className="rbac-module-quick-actions">
                      <button type="button" disabled={!selectedUser} onClick={() => setMenusMode(module.items, "all")}>{uiLang === "Hindi" ? "सभी चुनें" : "Select all"}</button>
                      <button type="button" disabled={!selectedUser} onClick={() => setMenusMode(module.items, "view")}>{tr(uiLang, "View-Only")}</button>
                      <button type="button" className="danger-action" disabled={!selectedUser} onClick={() => setMenusMode(module.items, "none")}>{tr(uiLang, "No Access")}</button>
                    </div>
                  </div>
                </td>
              </tr>
              {module.items.map((menu) => <tr key={menu.id}><td className="rbac-menu-name">{tr(uiLang, menu.label)}</td>{actions.map(([key, label]) => <td className="rbac-checkbox-cell" key={key}><input type="checkbox" aria-label={`${tr(uiLang, label)} for ${tr(uiLang, menu.label)}`} disabled={!selectedUser} checked={Boolean(permissions[menu.id]?.[key])} onChange={(event) => updatePermission(menu.id, key, event.target.checked)} /></td>)}</tr>)}
            </Fragment>
          ))}
          {!loading && !allVisibleMenuItems.length && <tr><td className="empty-row" colSpan={actions.length + 1}>{uiLang === "Hindi" ? "इस फ़िल्टर के लिए कोई मेन्यू उपलब्ध नहीं है।" : "No menus are available for this filter."}</td></tr>}
          {loading && <tr><td className="empty-row" colSpan={actions.length + 1}>{uiLang === "Hindi" ? "स्वीकृत यूज़र व अनुमतियाँ लोड हो रही हैं..." : "Loading approved users and permissions..."}</td></tr>}
        </tbody></table></div>
      </div>
    </>
  );
}

function AuditLogsPage({ module, perms }) {
  const { uiLang } = useContext(UiLangContext);
  const [records, setRecords] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState("");
  const [userFilter, setUserFilter] = useState("");
  const [eventFilter, setEventFilter] = useState("");
  const [dateFilter, setDateFilter] = useState("");
  const [page, setPage] = useState(1);
  const [pageSize, setPageSize] = useState(10);
  const [reload, setReload] = useState(0);
  const eventTypes = [
    "User Login",
    "Failed Login",
    "Password View",
    "User Created",
    "User Updated",
    "Deactivate / Activate",
    "Profile Review",
    "Permission Change",
    "Branch Mapping",
  ];

  useEffect(() => {
    let active = true;
    apiFetch(`/api/erp/${module.id}/records`)
      .then(readApiResponse)
      .then((data) => { if (active) setRecords(data); })
      .catch((requestError) => { if (active) setError(requestError.message); })
      .finally(() => { if (active) setLoading(false); });
    return () => { active = false; };
  }, [module.id, reload]);

  const visibleRecords = records.filter((record) => {
    const fields = record.fields;
    return (!userFilter || (fields.userName ?? "").toLowerCase().includes(userFilter.toLowerCase()))
      && (!eventFilter || fields.eventType === eventFilter)
      && (!dateFilter || (fields.timestamp ?? "").startsWith(dateFilter));
  });
  const totalPages = Math.max(1, Math.ceil(visibleRecords.length / pageSize));
  const currentPage = Math.min(page, totalPages);
  const pagedRecords = visibleRecords.slice((currentPage - 1) * pageSize, currentPage * pageSize);

  return (
    <>
      <div className="page-title-row">
        <div><p className="eyebrow">{uiLang === "Hindi" ? "यूज़र व सुरक्षा · लॉग्स" : "USER & ACCESS MANAGEMENT · SECURITY"}</p><h1>{tr(uiLang, "Login history & audit logs")}</h1><p className="welcome-subtitle">{uiLang === "Hindi" ? "लॉगिन, असफल प्रयास, पासवर्ड देखने, खाता बंद करने व अनुमति बदलावों का लाइव इतिहास।" : "Live audit history of logins, failed attempts, password reveals, account deactivations, approvals, and access changes."}</p></div>
        <div className="welcome-actions">
          {perms?.canExport && visibleRecords.length > 0 && (
            <button
              type="button"
              className="button button-outline"
              onClick={() => exportRowsToCsv(
                "security-audit-logs.csv",
                ["Timestamp", "User", "Action / Event", "Branch / IP", "Status", "Details"].map((h) => tr(uiLang, h)),
                visibleRecords.map((r) => [r.fields.timestamp, r.fields.userName, r.fields.eventType || r.title, r.fields.branchIp, r.fields.status, r.fields.details]),
              )}
            >
              <Download size={14} /> {tr(uiLang, "Export CSV")}
            </button>
          )}
          <button className="button button-outline" onClick={() => setReload((current) => current + 1)}><RefreshCw size={14} /> {tr(uiLang, "Refresh")}</button>
        </div>
      </div>
      <div className="module-insight rbac-notice"><div className="module-insight-icon"><ShieldCheck size={18} /></div><div><strong>{uiLang === "Hindi" ? "लाइव सुरक्षा ऑडिट रिकॉर्डिंग चालू है" : "Live security audit trail active"}</strong><span>{uiLang === "Hindi" ? "सर्वर हर लॉगिन, पासवर्ड व्यू, स्वीकृति व अनुमति बदलाव को स्वचालित रिकॉर्ड करता है।" : "Server automatically records User Logins, Failed Logins, Password Reveals, Account Deactivations, Approvals, and Permission/Branch updates."}</span></div></div>
      <section className="panel rbac-filter-panel audit-filter-panel">
        <label>{uiLang === "Hindi" ? "यूज़र फ़िल्टर" : "Filter user"}<input value={userFilter} onChange={(event) => { setUserFilter(event.target.value); setPage(1); }} placeholder={uiLang === "Hindi" ? "सभी यूज़र" : "All users"} /></label>
        <label>
          {uiLang === "Hindi" ? "इवेंट प्रकार" : "Event type"}
          <Autocomplete
            options={["All events", ...eventTypes]}
            value={eventFilter || "All events"}
            disableClearable
            getOptionLabel={(option) => (option === "All events" && uiLang === "Hindi" ? "सभी इवेंट" : tr(uiLang, option))}
            onChange={(_, nextValue) => { setEventFilter(nextValue === "All events" ? "" : (nextValue || "")); setPage(1); }}
            renderInput={(params) => <TextField {...params} size="small" placeholder={uiLang === "Hindi" ? "इवेंट खोजें या चुनें" : "Search or select event"} />}
          />
        </label>
        <label>{tr(uiLang, "Date")}<input type="date" value={dateFilter} onChange={(event) => { setDateFilter(event.target.value); setPage(1); }} /></label>
      </section>
      {error && <div className="module-error" role="alert">{error}</div>}
      <div className="panel table-panel rbac-audit-panel">
        <div className="table-toolbar">
          <div className="table-tabs"><button className="table-tab-active">{uiLang === "Hindi" ? "सुरक्षा इवेंट" : "Security events"} <span>{visibleRecords.length}</span></button></div>
          <div className="table-actions">
            <label className="table-page-size">{tr(uiLang, "Rows")}<select value={pageSize} onChange={(event) => { setPageSize(Number(event.target.value)); setPage(1); }}><option value={5}>5</option><option value={10}>10</option><option value={20}>20</option><option value={50}>50</option></select></label>
          </div>
        </div>
        <div className="table-scroll"><table><thead><tr><th>{tr(uiLang, "Timestamp").toUpperCase()}</th><th>{tr(uiLang, "User").toUpperCase()}</th><th>{tr(uiLang, "Action / event").toUpperCase()}</th><th>{tr(uiLang, "Branch / IP").toUpperCase()}</th><th>{tr(uiLang, "Status").toUpperCase()}</th><th>{tr(uiLang, "Details").toUpperCase()}</th></tr></thead><tbody>
          {pagedRecords.map((record) => <tr key={record.id}><td>{record.fields.timestamp || "—"}</td><td><strong>{record.fields.userName || "—"}</strong></td><td>{record.fields.eventType || record.title}</td><td>{record.fields.branchIp || "—"}</td><td>{record.fields.status || "—"}</td><td>{record.fields.details || "—"}</td></tr>)}
          {!loading && !visibleRecords.length && <tr><td className="empty-row" colSpan="6">{uiLang === "Hindi" ? "फ़िल्टर के अनुसार कोई ऑडिट लॉग नहीं मिला।" : "No audit events have been recorded matching these filters."}</td></tr>}
          {loading && <tr><td className="empty-row" colSpan="6">{uiLang === "Hindi" ? "ऑडिट लॉग लोड हो रहे हैं..." : "Loading audit events..."}</td></tr>}
        </tbody></table></div>
        <TablePaginationBar totalCount={visibleRecords.length} shownCount={pagedRecords.length} page={currentPage} pageSize={pageSize} onPageChange={setPage} />
      </div>
    </>
  );
}

async function readApiResponse(response) {
  const responseText = await response.text();
  let payload = {};
  if (responseText) {
    try {
      payload = JSON.parse(responseText);
    } catch {
      payload = { message: responseText };
    }
  }
  if (!response.ok) {
    throw new Error(payload.message || `Request failed with status ${response.status}.`);
  }
  return payload;
}

function ErpField({ field, optionsOverride, value, onChange, onNavigateScreen }) {
  const { uiLang, hindiTyping } = useContext(UiLangContext);
  const canPhonetic = hindiTyping && shouldEnableHindiTypingForField(field.name, field.type);
  const updateValue = (nextValue) => onChange(
    canPhonetic && typeof nextValue === "string"
      ? convertTrailingAsciiWordOnSpace(nextValue)
      : (nextValue ?? ""),
  );
  const options = optionsOverride ?? field.options;
  const placeholder = field.setupDriven && !options?.length
    ? (uiLang === "Hindi" ? "पहले स्कूल सेटअप में भरें (या यहाँ लिखें)" : "Configure in School Setup first (or type)")
    : field.multiple
      ? (uiLang === "Hindi" ? "एक या अधिक चुनें" : "Choose one or more")
      : (uiLang === "Hindi" ? "खोजें या चुनें" : "Search or select");

  if (field.type === "toggle") {
    return <label className="setup-toggle-field"><span>{tr(uiLang, field.label)}</span><button type="button" role="switch" aria-checked={value === "true"} className={`setup-toggle ${value === "true" ? "setup-toggle-on" : ""}`} onClick={() => onChange(value === "true" ? "false" : "true")}><i /></button></label>;
  }

  if (field.type === "textarea") {
    return (
      <label key={field.name} className="setup-field-wide">
        {tr(uiLang, field.label)}
        <textarea required={field.required} value={value ?? ""} onChange={(event) => updateValue(event.target.value)} />
      </label>
    );
  }

  return (
    <label key={field.name}>
      {tr(uiLang, field.label)}
      {options ? (
        <Autocomplete
          multiple={Boolean(field.multiple)}
          freeSolo
          options={options}
          getOptionLabel={(opt) => tr(uiLang, String(opt))}
          noOptionsText={field.setupDriven ? (uiLang === "Hindi" ? "स्कूल सेटअप में अभी सेट नहीं है" : "Not configured in School Setup yet") : (uiLang === "Hindi" ? "कोई विकल्प नहीं" : "No options")}
          value={field.multiple ? (value ? value.split(", ").filter(Boolean) : []) : (value ?? "")}
          onChange={(_, nextValue) => onChange(field.multiple ? nextValue.join(", ") : (nextValue ?? ""))}
          onInputChange={(_, nextValue, reason) => {
            if (reason === "input" && !field.multiple) updateValue(nextValue);
          }}
          renderInput={(params) => <TextField {...params} required={field.required} size="small" placeholder={placeholder} />}
        />
      ) : (
        <input
          type={field.type === "autocomplete" ? "text" : field.type}
          required={field.required}
          value={value ?? ""}
          onChange={(event) => updateValue(event.target.value)}
        />
      )}
      {field.setupDriven && !options?.length && onNavigateScreen && (
        <button type="button" className="setup-jump-link" onClick={() => onNavigateScreen("setup", "")}>
          {tr(uiLang, "Go to School Setup →")}
        </button>
      )}
    </label>
  );
}

function AutomaticTimetablePage({ perms, erpContext, onNavigateScreen }) {
  const { uiLang } = useContext(UiLangContext);
  const configuredSessions = erpContext?.sessions || [];
  const defaultSession = erpContext?.activeSession || configuredSessions[0] || "";
  const [academicYear, setAcademicYear] = useState(defaultSession);
  const [schoolDays, setSchoolDays] = useState(["Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday"]);
  const [periodsPerDay, setPeriodsPerDay] = useState("5");
  const [periodLengthMinutes, setPeriodLengthMinutes] = useState("45");
  const [schoolStartTime, setSchoolStartTime] = useState("09:00");
  const [lunchStartTime, setLunchStartTime] = useState("12:45");
  const [lunchEndTime, setLunchEndTime] = useState("13:00");
  const [timetable, setTimetable] = useState(null);
  const [loading, setLoading] = useState(false);
  const [generating, setGenerating] = useState(false);
  const [error, setError] = useState("");
  const canGenerate = !perms || perms.canCreate || perms.canEdit;

  useEffect(() => {
    if (!academicYear && defaultSession) {
      setAcademicYear(defaultSession);
    }
  }, [defaultSession, academicYear]);

  useEffect(() => {
    const offDays = erpContext?.systemPreferences?.weeklyOffDays;
    if (offDays?.length) {
      const allWeekDays = ["Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday", "Sunday"];
      const activeDays = allWeekDays.filter((day) => !offDays.some((off) => off.toLowerCase() === day.toLowerCase()));
      if (activeDays.length) setSchoolDays(activeDays);
    }
  }, [erpContext?.systemPreferences?.weeklyOffDays]);

  useEffect(() => {
    if (!academicYear) {
      setTimetable(null);
      setLoading(false);
      return undefined;
    }
    let active = true;
    setLoading(true);
    setError("");
    setTimetable(null);
    apiFetch(`/api/lms/timetables?academicYear=${encodeURIComponent(academicYear)}`)
      .then(readApiResponse)
      .then((data) => { if (active) setTimetable(data.timetable ?? null); })
      .catch((requestError) => { if (active) setError(requestError.message); })
      .finally(() => { if (active) setLoading(false); });
    return () => { active = false; };
  }, [academicYear]);

  async function generateTimetable(event) {
    event.preventDefault();
    if (!canGenerate) {
      setError("View only: you do not have permission to generate timetables.");
      return;
    }
    setGenerating(true);
    setError("");
    try {
      const response = await apiFetch("/api/lms/timetables/generate", {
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
      });
      setTimetable(await readApiResponse(response));
    } catch (requestError) {
      setError(requestError.message);
    } finally {
      setGenerating(false);
    }
  }

  const timetableField = (name, label, value, onChange, type = "text", required = false) => (
    <label key={name}>{tr(uiLang, label)}<input type={type} required={required} value={value} onChange={(event) => onChange(event.target.value)} /></label>
  );
  const periods = Array.from({ length: timetable?.periodsPerDay ?? 0 }, (_, index) => index + 1);

  return (
    <>
      <div className="page-title-row"><div><p className="eyebrow">{uiLang === "Hindi" ? "शिक्षा व एलएमएस · टाइमटेबल निर्माता" : "ACADEMICS & LMS · TIMETABLE BUILDER"}</p><h1>{tr(uiLang, "Automatic timetable generation")}</h1><p className="welcome-subtitle">{uiLang === "Hindi" ? "विषय-शिक्षक मैपिंग, उपलब्धता और स्कूल समय के अनुसार कक्षा टाइमटेबल बनाएँ।" : "Build class schedules from subject-teacher mappings, availability, and fixed school times."}</p></div></div>
      <div className="module-insight"><div className="module-insight-icon"><Clock3 size={18} /></div><div><strong>{uiLang === "Hindi" ? `स्कूल समय: ${periodsPerDay} पीरियड · ${periodLengthMinutes} मिनट प्रति पीरियड` : "School schedule: Monday–Saturday · 5 periods · 45 minutes"}</strong><span>{uiLang === "Hindi" ? "लंच ब्रेक और शुरुआती समय नीचे से बदला जा सकता है।" : "Lunch break is fixed at 12:45–13:00. Start time defaults to 09:00 and can be changed below."}</span></div></div>
      {error && (
        <div className="module-error module-error-with-action" role="alert">
          <span>{error}</span>
          {onNavigateScreen && (
            <button type="button" className="button button-outline verify-row-btn" onClick={() => onNavigateScreen("lms", "Teacher-subject mapping")}>
              {tr(uiLang, "Open Teacher-subject mapping →")}
            </button>
          )}
        </div>
      )}
      <form className="panel erp-record-form" onSubmit={generateTimetable}>
        <div className="panel-heading"><div><p className="eyebrow">{uiLang === "Hindi" ? "निर्माण सेटिंग्स" : "GENERATION SETTINGS"}</p><h2>{uiLang === "Hindi" ? "स्कूल सप्ताह व पीरियड समय" : "School week & period times"}</h2></div><span className="badge badge-green"><i /> {uiLang === "Hindi" ? "शिक्षक टकराव रहित" : "Teacher conflicts prevented"}</span></div>
        <div className="erp-form-grid timetable-settings-grid">
          <ErpField field={{ name: "academicYear", label: "Academic year", type: "autocomplete", setupDriven: true, required: true, options: configuredSessions }} value={academicYear} onChange={setAcademicYear} />
          <label className="timetable-days-field">{tr(uiLang, "School days")}<Autocomplete multiple options={["Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday", "Sunday"]} getOptionLabel={(day) => tr(uiLang, day)} value={schoolDays} onChange={(_, value) => setSchoolDays(value)} renderInput={(params) => <TextField {...params} size="small" placeholder={uiLang === "Hindi" ? "दिन चुनें" : "Choose days"} />} /></label>
          {timetableField("periodsPerDay", "Periods per day", periodsPerDay, setPeriodsPerDay, "number", true)}
          {timetableField("periodLengthMinutes", uiLang === "Hindi" ? "पीरियड अवधि (मिनट)" : "Period length (minutes)", periodLengthMinutes, setPeriodLengthMinutes, "number", true)}
          {timetableField("schoolStartTime", uiLang === "Hindi" ? "स्कूल शुरू होने का समय" : "School start time", schoolStartTime, setSchoolStartTime, "time", true)}
          {timetableField("lunchStartTime", uiLang === "Hindi" ? "लंच शुरू" : "Lunch starts", lunchStartTime, setLunchStartTime, "time", true)}
          {timetableField("lunchEndTime", uiLang === "Hindi" ? "लंच समाप्त" : "Lunch ends", lunchEndTime, setLunchEndTime, "time", true)}
        </div>
        <p className="timetable-help">{uiLang === "Hindi" ? `प्रत्येक कक्षा में शिक्षक-विषय मैपिंग के कुल साप्ताहिक पीरियड ${schoolDays.length * Number(periodsPerDay || 0)} होने चाहिए।` : `Each class needs teacher-subject mappings whose weekly periods total ${schoolDays.length * Number(periodsPerDay || 0)}. Teacher availability marked “Not available” is respected.`}</p>
        <div className="record-form-actions"><button type="submit" className="button button-primary" disabled={generating || !schoolDays.length || !canGenerate} title={!canGenerate ? "View only — Create/Edit permission required" : ""}>{generating ? tr(uiLang, "Generating schedules...") : tr(uiLang, "Generate timetable")}</button></div>
      </form>
      {timetable && <div className="module-insight"><div className="module-insight-icon"><Check size={18} /></div><div><strong>{uiLang === "Hindi" ? `${timetable.academicYear} के लिए ${timetable.classes.length} कक्षाओं का टाइमटेबल तैयार है` : `${timetable.classes.length} class schedules generated for ${timetable.academicYear}`}</strong><span>{new Date(timetable.generatedAtUtc).toLocaleString()} · {uiLang === "Hindi" ? "लंच" : "Lunch"} {timetable.lunchStartTime}–{timetable.lunchEndTime}</span></div></div>}
      {loading && <div className="panel timetable-empty">{uiLang === "Hindi" ? "सेव किया गया टाइमटेबल लोड हो रहा है..." : "Loading the saved timetable..."}</div>}
      {!loading && !timetable && !error && <div className="panel timetable-empty"><strong>{uiLang === "Hindi" ? `${academicYear} के लिए अभी कोई टाइमटेबल नहीं बना है।` : `No timetable generated for ${academicYear} yet.`}</strong><span>{uiLang === "Hindi" ? "पहले शिक्षक-विषय मैपिंग जोड़ें, फिर टाइमटेबल बनाएँ।" : "Add teacher-subject mappings first, then generate the timetable."}</span></div>}
      {timetable && <section className="timetable-grid">{timetable.classes.map((classSchedule) => (
        <article className="panel timetable-class-card" key={`${classSchedule.grade}-${classSchedule.section}`}>
          <div className="panel-heading"><div><p className="eyebrow">{uiLang === "Hindi" ? "कक्षा समय-सारणी" : "CLASS SCHEDULE"}</p><h2>{classSchedule.grade} · {tr(uiLang, "Section")} {classSchedule.section}</h2></div></div>
          <div className="table-scroll"><table><thead><tr><th>{tr(uiLang, "Day").toUpperCase()}</th>{periods.map((period) => {
            const firstSlot = classSchedule.slots.find((slot) => slot.period === period);
            return <th key={period}>P{period}<small>{firstSlot ? `${firstSlot.startTime}–${firstSlot.endTime}` : ""}</small></th>;
          })}</tr></thead><tbody>{timetable.schoolDays.map((day) => <tr key={day}><th>{tr(uiLang, day)}</th>{periods.map((period) => {
            const slot = classSchedule.slots.find((entry) => entry.day === day && entry.period === period);
            return <td key={period}>{slot && <span className="timetable-cell"><strong>{slot.subject}</strong><small>{slot.teacher}</small></span>}</td>;
          })}</tr>)}</tbody></table></div>
        </article>
      ))}</section>}
    </>
  );
}

function ModuleRecordsPage({ module, perms, activeBranch, erpContext, dynamicOptions, onContextChanged, onNavigateScreen }) {
  const { uiLang, hindiTyping } = useContext(UiLangContext);
  const [records, setRecords] = useState([]);
  const [formValues, setFormValues] = useState({});
  const [editingId, setEditingId] = useState("");
  const [formOpen, setFormOpen] = useState(false);
  const [search, setSearch] = useState("");
  const [page, setPage] = useState(1);
  const [pageSize, setPageSize] = useState(10);
  const [loading, setLoading] = useState(true);
  const [saving, setSaving] = useState(false);
  const [error, setError] = useState("");
  const [notice, setNotice] = useState("");
  const [student360, setStudent360] = useState(null);
  const [student360Loading, setStudent360Loading] = useState(false);
  const [student360Data, setStudent360Data] = useState({ fees: [], library: [], transport: [], hostel: [] });

  async function openStudent360(record) {
    setStudent360(record);
    setStudent360Loading(true);
    setStudent360Data({ fees: [], library: [], transport: [], hostel: [] });
    const name = (record.fields.fullName || record.title || "").trim().toLowerCase();
    const num = (record.fields.studentNumber || "").trim().toLowerCase();
    const matchesStudent = (item) => {
      const hay = `${item.title || ""} ${Object.values(item.fields || {}).join(" ")}`.toLowerCase();
      return (name && hay.includes(name)) || (num && hay.includes(num));
    };
    try {
      const [fees, library, transport, hostel] = await Promise.all([
        apiFetch("/api/erp/fee-collection/records").then(readApiResponse).catch(() => []),
        apiFetch("/api/erp/library-issue/records").then(readApiResponse).catch(() => []),
        apiFetch("/api/erp/transport-student-allocation/records").then(readApiResponse).catch(() => []),
        apiFetch("/api/erp/hostel-allotment/records").then(readApiResponse).catch(() => []),
      ]);
      setStudent360Data({
        fees: (Array.isArray(fees) ? fees : []).filter(matchesStudent),
        library: (Array.isArray(library) ? library : []).filter(matchesStudent),
        transport: (Array.isArray(transport) ? transport : []).filter(matchesStudent),
        hostel: (Array.isArray(hostel) ? hostel : []).filter(matchesStudent),
      });
    } finally {
      setStudent360Loading(false);
    }
  }

  function handleFieldChange(fieldName, value) {
    setFormValues((current) => {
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
      const response = await apiFetch(`/api/erp/${module.id}/records`);
      setRecords(await readApiResponse(response));
    } catch (requestError) {
      setError(requestError.message);
    } finally {
      setLoading(false);
    }
  }

  useEffect(() => {
    setFormOpen(false);
    setEditingId("");
    setSearch("");
    setPage(1);
    setNotice("");
    loadRecords();
  }, [module.id, activeBranch]);

  function startCreate() {
    if (!perms?.canCreate) {
      setError("View only: you do not have permission to create records here.");
      return;
    }
    setEditingId("");
    const defaults = Object.fromEntries(module.fields.map((field) => [field.name, field.type === "toggle" ? "false" : ""]));
    if (activeBranch && activeBranch !== "ALL" && Object.hasOwn(defaults, "branch")) {
      defaults.branch = activeBranch;
    }
    if (erpContext?.activeSession && Object.hasOwn(defaults, "academicYear")) {
      defaults.academicYear = erpContext.activeSession;
    }
    if (module.id === "fee-collection" && Object.hasOwn(defaults, "receiptNumber")) {
      const feePrefix = (erpContext?.systemPreferences?.feeReceiptPrefix || "REC-").trim();
      defaults.receiptNumber = `${feePrefix}${new Date().getFullYear()}-${String(records.length + 1).padStart(3, "0")}`;
    }
    setFormValues(defaults);
    setError("");
    setNotice("");
    setFormOpen(true);
  }

  function startEdit(record) {
    if (!perms?.canEdit) {
      setError("View only: you do not have permission to edit records here.");
      return;
    }
    setEditingId(record.id);
    setFormValues(Object.fromEntries(module.fields.map((field) => [field.name, record.fields[field.name] ?? ""])));
    setError("");
    setNotice("");
    setFormOpen(true);
  }

  async function saveRecord(event) {
    event.preventDefault();
    if (editingId ? !perms?.canEdit : !perms?.canCreate) {
      setError("Permission denied: you only have view access on this screen.");
      return;
    }
    const titleField = module.fields[0];
    const title = formValues[titleField.name]?.trim();
    if (!title) {
      setError(`${titleField.label} is required.`);
      return;
    }
    let fieldsToSave = formValues;
    if (module.id === "roles-permissions") {
      const roleCode = formValues.roleCode?.trim().toUpperCase();
      const duplicateRole = records.some((record) =>
        record.id !== editingId && (
          record.fields.roleCode?.trim().toUpperCase() === roleCode
          || record.fields.roleName?.trim().toLowerCase() === title.toLowerCase()
        ),
      );
      if (duplicateRole) {
        setError("Role name and role code must both be unique.");
        return;
      }
      if (roleCode === "SUPER_ADM" || title.toLowerCase() === "super admin") {
        setError("Super Admin and SUPER_ADM are reserved for the built-in demo administrator role.");
        return;
      }
      fieldsToSave = { ...formValues, roleCode };
    }

    setSaving(true);
    setError("");
    setNotice("");
    try {
      const response = await apiFetch(
        editingId ? `/api/erp/${module.id}/records/${editingId}` : `/api/erp/${module.id}/records`,
        {
          method: editingId ? "PUT" : "POST",
          headers: { "Content-Type": "application/json" },
          body: JSON.stringify({ title, status: formValues.status || "Active", fields: fieldsToSave }),
        },
      );
      await readApiResponse(response);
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

  async function deleteRecord(record) {
    if (!perms?.canDelete) {
      setError("View only: you do not have permission to delete records here.");
      return;
    }
    if (!window.confirm(`Delete "${record.title}"? This cannot be undone.`)) return;
    setError("");
    setNotice("");
    try {
      const response = await apiFetch(`/api/erp/${module.id}/records/${record.id}`, { method: "DELETE" });
      await readApiResponse(response);
      setNotice(`${module.label} deleted.`);
      await loadRecords();
      onContextChanged?.();
    } catch (requestError) {
      setError(requestError.message);
    }
  }

  async function convertEnquiryToStudent(record) {
    if (!perms?.canCreate) {
      setError("View only: you do not have permission to enroll students.");
      return;
    }
    setError("");
    setNotice("");
    const studentName = record.fields.studentName || record.title;
    const rawPrefix = (erpContext?.systemPreferences?.admissionPrefix || "ADM-").trim();
    const normalizedPrefix = rawPrefix.endsWith("-") ? rawPrefix : `${rawPrefix}-`;
    const studentNumber = `${normalizedPrefix}${new Date().getFullYear()}-${String(Math.floor(100 + Math.random() * 900))}`;
    const targetGrade = record.fields.grade || erpContext?.classes?.[0] || "";
    const targetSection = (targetGrade && erpContext?.classSections?.[targetGrade]?.[0]) || erpContext?.sections?.[0] || "";
    try {
      await readApiResponse(await apiFetch("/api/erp/student-directory/records", {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify({
          title: studentName,
          status: "Active",
          fields: {
            studentNumber,
            fullName: studentName,
            grade: targetGrade,
            section: targetSection,
            guardian: record.fields.parentName || "",
            phone: record.fields.phone || "",
            branch: record.fields.branch || (activeBranch !== "ALL" ? activeBranch : ""),
            status: "Active",
          },
        }),
      }));
      await readApiResponse(await apiFetch(`/api/erp/enquiry-inbox/records/${record.id}`, {
        method: "PUT",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify({
          title: record.title,
          status: "Completed",
          fields: { ...record.fields, status: "Completed" },
        }),
      }));
      setNotice(`${studentName} enrolled to Student Directory (${studentNumber}).`);
      await loadRecords();
      onContextChanged?.();
    } catch (requestError) {
      setError(requestError.message);
    }
  }

  const visibleRecords = records.filter((record) =>
    `${record.title} ${Object.values(record.fields).join(" ")}`.toLowerCase().includes(search.toLowerCase()),
  );
  const totalPages = Math.max(1, Math.ceil(visibleRecords.length / pageSize));
  const currentPage = Math.min(page, totalPages);
  const pagedRecords = visibleRecords.slice((currentPage - 1) * pageSize, currentPage * pageSize);
  const columns = module.fields.slice(0, 5);
  const recordNoun = {
    "roles-permissions": "role",
    "user-accounts": "user",
    "user-branch-access": "branch access mapping",
  }[module.id] ?? module.label.toLowerCase();

  return (
    <>
      <div className="page-title-row">
        <div><p className="eyebrow">{uiLang === "Hindi" ? "स्कूल ईआरपी" : "SCHOOL ERP"} · {tr(uiLang, module.label).toUpperCase()}</p><h1>{tr(uiLang, module.label)}</h1><p className="welcome-subtitle">{uiLang === "Hindi" ? `${tr(uiLang, module.label)} रिकॉर्ड जोड़ें, देखें और अपडेट करें।` : `Manage ${recordNoun} records ${activeBranch && activeBranch !== "ALL" ? `for branch ${activeBranch}` : "across your school"}.`}</p></div>
        <div className="welcome-actions">
          {visibleRecords.length > 0 && (
            <button
              type="button"
              className="button button-outline"
              disabled={!perms?.canExport}
              title={!perms?.canExport ? "View only — Export permission required" : tr(uiLang, "Export CSV")}
              onClick={() => perms?.canExport && exportRowsToCsv(
                `${module.id}.csv`,
                [...module.fields.map((f) => tr(uiLang, f.label)), tr(uiLang, "Updated")],
                visibleRecords.map((r) => [...module.fields.map((f) => r.fields[f.name] ?? ""), r.updatedAtUtc || ""]),
              )}
            >
              <Download size={14} /> {tr(uiLang, "Export CSV")}
            </button>
          )}
          <button
            type="button"
            className="button button-primary"
            disabled={!perms?.canCreate}
            title={!perms?.canCreate ? "View only — Create permission required" : ""}
            onClick={startCreate}
          >
            <Plus size={15} /> {uiLang === "Hindi" ? "नया रिकॉर्ड जोड़ें" : `Add ${recordNoun}`}
          </button>
        </div>
      </div>
      <div className="module-insight"><div className="module-insight-icon"><Sparkles size={18} /></div><div><strong>{tr(uiLang, `${records.length} saved record${records.length === 1 ? "" : "s"}`)}</strong><span>{uiLang === "Hindi" ? (activeBranch && activeBranch !== "ALL" ? `शाखा ${activeBranch} के रिकॉर्ड दिख रहे हैं।` : "सभी शाखाओं के रिकॉर्ड दिख रहे हैं।") : (activeBranch && activeBranch !== "ALL" ? `Filtered to branch ${activeBranch} (plus shared records).` : "Showing records across all branches.")}</span></div><button onClick={loadRecords} aria-label="Refresh records"><RefreshCw size={15} /></button></div>
      {error && !formOpen && <div className="module-error" role="alert">{error}</div>}
      {notice && <div className="setup-success" role="status"><Check size={15} />{notice}</div>}
      {formOpen && (editingId ? perms?.canEdit : perms?.canCreate) && (
        <form className="panel erp-record-form" onSubmit={saveRecord}>
          <div className="panel-heading"><div><p className="eyebrow">{editingId ? (uiLang === "Hindi" ? "रिकॉर्ड अपडेट करें" : "UPDATE RECORD") : (uiLang === "Hindi" ? "नया रिकॉर्ड" : "NEW RECORD")}</p><h2>{editingId ? tr(uiLang, `Edit ${recordNoun}`) : tr(uiLang, `Add ${recordNoun}`)}</h2></div><button type="button" className="icon-button" onClick={() => setFormOpen(false)} aria-label="Close form"><X size={18} /></button></div>
          {hindiTyping && <p className="hindi-typing-hint">अ हिंदी टाइपिंग चालू है — अंग्रेजी अक्षर लिखकर Space दबाएँ (जैसे: <strong>rahul sharma</strong> → <strong>राहुल शर्मा</strong>) या सीधे हिन्दी कीबोर्ड से लिखें।</p>}
          <div className="erp-form-grid">{module.fields.map((field) => <ErpField key={field.name} field={field} optionsOverride={resolveFieldOptions(field, buildDynamicOptions(erpContext, formValues) ?? dynamicOptions)} value={formValues[field.name]} onChange={(value) => handleFieldChange(field.name, value)} onNavigateScreen={onNavigateScreen} />)}</div>
          {error && <div className="form-error" role="alert">{error}</div>}
          <div className="record-form-actions"><button type="button" className="button button-outline" onClick={() => setFormOpen(false)}>{tr(uiLang, "Cancel")}</button><button className="button button-primary" disabled={saving || (editingId ? !perms?.canEdit : !perms?.canCreate)}>{saving ? tr(uiLang, "Saving...") : editingId ? tr(uiLang, "Save changes") : tr(uiLang, `Create ${recordNoun}`)}</button></div>
        </form>
      )}
      <div className="panel table-panel">
        <div className="table-toolbar"><div className="table-tabs"><button className="table-tab-active">{uiLang === "Hindi" ? "सभी रिकॉर्ड" : "All records"} <span>{visibleRecords.length}</span></button></div><div className="table-actions"><label className="search-field"><Search size={15} /><input placeholder={tr(uiLang, `Search ${module.label.toLowerCase()}...`)} value={search} onChange={(event) => { setSearch(event.target.value); setPage(1); }} /></label><label className="table-page-size">{tr(uiLang, "Rows")}<select value={pageSize} onChange={(event) => { setPageSize(Number(event.target.value)); setPage(1); }}><option value={5}>5</option><option value={10}>10</option><option value={20}>20</option><option value={50}>50</option></select></label><button className="filter-button" onClick={loadRecords}><RefreshCw size={14} /> {tr(uiLang, "Refresh")}</button></div></div>
        <div className="table-scroll"><table><thead><tr>{columns.map((field) => <th key={field.name}>{tr(uiLang, field.label).toUpperCase()}</th>)}<th>{tr(uiLang, "Updated").toUpperCase()}</th><th /></tr></thead><tbody>
          {pagedRecords.map((record) => <tr key={record.id}>{columns.map((field, index) => <td key={field.name}>{index === 0 ? (module.id === "student-directory" ? <button type="button" className="student-360-trigger" onClick={() => openStudent360(record)}><strong className="record-title">{record.fields[field.name] || record.title}</strong></button> : <strong className="record-title">{record.fields[field.name] || record.title}</strong>) : tr(uiLang, record.fields[field.name]) || "—"}</td>)}<td className="id-cell">{record.updatedAtUtc ? new Date(record.updatedAtUtc).toLocaleDateString() : "—"}</td><td><div className="record-row-actions">{module.id === "student-directory" && <button type="button" className="row-more" title={tr(uiLang, "View 360°")} onClick={() => openStudent360(record)} aria-label={`View 360° summary for ${record.title}`}><Eye size={15} /></button>}{module.id === "enquiry-inbox" && record.fields.status !== "Completed" && <button type="button" className="button button-outline verify-row-btn" disabled={!perms?.canCreate} title={!perms?.canCreate ? "View only — Create permission required" : tr(uiLang, "Enroll")} onClick={() => convertEnquiryToStudent(record)}>{tr(uiLang, "Enroll")}</button>}<button type="button" className="row-more" disabled={!perms?.canEdit} title={!perms?.canEdit ? "View only — Edit permission required" : tr(uiLang, "Edit")} onClick={() => startEdit(record)} aria-label={`Edit ${record.title}`}><Pencil size={15} /></button><button type="button" className="row-more danger-action" disabled={!perms?.canDelete} title={!perms?.canDelete ? "View only — Delete permission required" : tr(uiLang, "Delete")} onClick={() => deleteRecord(record)} aria-label={`Delete ${record.title}`}><Trash2 size={15} /></button></div></td></tr>)}
          {!loading && !visibleRecords.length && <tr><td className="empty-row" colSpan={columns.length + 2}>{records.length ? (uiLang === "Hindi" ? "खोज के अनुसार कोई रिकॉर्ड नहीं मिला।" : "No records match your search.") : (uiLang === "Hindi" ? "अभी कोई रिकॉर्ड नहीं है। शुरू करने के लिए पहला रिकॉर्ड जोड़ें।" : "No records yet. Add the first one to get started.")}</td></tr>}
          {loading && <tr><td className="empty-row" colSpan={columns.length + 2}>{uiLang === "Hindi" ? "रिकॉर्ड लोड हो रहे हैं..." : "Loading records from MongoDB Atlas…"}</td></tr>}
        </tbody></table></div>
        <TablePaginationBar totalCount={visibleRecords.length} shownCount={pagedRecords.length} page={currentPage} pageSize={pageSize} onPageChange={setPage} />
      </div>
      {student360 && (
        <div className="modal-backdrop" role="dialog" aria-modal="true">
          <div className="panel student-360-modal">
            <div className="panel-heading">
              <div>
                <p className="eyebrow">{tr(uiLang, "Student 360° Profile").toUpperCase()}</p>
                <h2>{student360.fields.fullName || student360.title}</h2>
                <small>{student360.fields.studentNumber || "—"} · {student360.fields.grade || "—"} {student360.fields.section ? `(${student360.fields.section})` : ""} · {student360.fields.branch || "Main"}</small>
              </div>
              <button type="button" className="icon-button" onClick={() => setStudent360(null)} aria-label="Close student 360"><X size={18} /></button>
            </div>
            <div className="student-360-grid">
              <div className="student-360-card">
                <strong>{uiLang === "Hindi" ? "अभिभावक व संपर्क" : "Guardian & Contact"}</strong>
                <span>{tr(uiLang, "Parent / guardian")}: {student360.fields.guardian || "—"}</span>
                <span>{tr(uiLang, "Phone")}: {student360.fields.phone || "—"}</span>
                <span>{tr(uiLang, "Status")}: {tr(uiLang, student360.fields.status || "Active")}</span>
              </div>
              <div className="student-360-card">
                <strong>{uiLang === "Hindi" ? "फीस रसीदें" : "Fee Receipts"} ({student360Data.fees.length})</strong>
                {student360Loading ? <span>{uiLang === "Hindi" ? "लोड हो रहा है..." : "Loading..."}</span> : student360Data.fees.length ? student360Data.fees.slice(0, 4).map((f) => (
                  <span key={f.id}>{f.fields.receiptNumber || f.title}: {f.fields.amountPaid || "—"} ({f.fields.paymentMode || "Fee"})</span>
                )) : <span>{uiLang === "Hindi" ? "अभी कोई रसीद नहीं मिली।" : "No receipts found yet."}</span>}
              </div>
              <div className="student-360-card">
                <strong>{uiLang === "Hindi" ? "पुस्तकालय किताबें" : "Library Books"} ({student360Data.library.length})</strong>
                {student360Loading ? <span>{uiLang === "Hindi" ? "लोड हो रहा है..." : "Loading..."}</span> : student360Data.library.length ? student360Data.library.slice(0, 4).map((l) => (
                  <span key={l.id}>{l.fields.bookTitle || l.title} · {tr(uiLang, l.fields.status || "Issued")}</span>
                )) : <span>{uiLang === "Hindi" ? "कोई किताब जारी नहीं मिली।" : "No library issues found."}</span>}
              </div>
              <div className="student-360-card">
                <strong>{uiLang === "Hindi" ? "परिवहन व छात्रावास" : "Transport & Hostel"} ({student360Data.transport.length + student360Data.hostel.length})</strong>
                {student360Loading ? <span>{uiLang === "Hindi" ? "लोड हो रहा है..." : "Loading..."}</span> : (student360Data.transport.length + student360Data.hostel.length) ? (
                  <>
                    {student360Data.transport.map((t) => <span key={t.id}>Bus: {t.fields.routeName || t.title} ({t.fields.stopName || "Stop"})</span>)}
                    {student360Data.hostel.map((h) => <span key={h.id}>Hostel: {h.fields.hostelName || h.title} (Room {h.fields.roomNumber || "—"})</span>)}
                  </>
                ) : <span>{uiLang === "Hindi" ? "कोई परिवहन या छात्रावास आवंटन नहीं।" : "No transport or hostel allocation."}</span>}
              </div>
            </div>
          </div>
        </div>
      )}
    </>
  );
}

const ID_PROOF_TYPES = ["Aadhar Card", "PAN Card", "Voter ID", "Driving Licence"];

function AuthenticatedProfileImage({ fileId, alt, className = "staff-avatar-img" }) {
  const [src, setSrc] = useState("");

  useEffect(() => {
    if (!fileId) {
      setSrc("");
      return undefined;
    }
    let active = true;
    let objectUrl = "";
    apiFetch(`/api/hrms/profile-files/${fileId}`)
      .then((res) => (res.ok ? res.blob() : null))
      .then((blob) => {
        if (!active || !blob) return;
        objectUrl = URL.createObjectURL(blob);
        setSrc(objectUrl);
      })
      .catch(() => {});
    return () => {
      active = false;
      if (objectUrl) URL.revokeObjectURL(objectUrl);
    };
  }, [fileId]);

  if (!src) return <span className="avatar avatar-mint">{(alt || "ST").slice(0, 2).toUpperCase()}</span>;
  return <img src={src} alt={alt} className={className} />;
}

async function openAuthenticatedProfileFile(fileId) {
  const response = await apiFetch(`/api/hrms/profile-files/${fileId}`);
  if (!response.ok) {
    throw new Error("Unable to download document.");
  }
  const blob = await response.blob();
  const url = URL.createObjectURL(blob);
  window.open(url, "_blank", "noopener,noreferrer");
  window.setTimeout(() => URL.revokeObjectURL(url), 60000);
}

function FilePreviewModal({ preview, onClose }) {
  useEffect(() => {
    if (!preview) return undefined;
    const onKeyDown = (event) => {
      if (event.key === "Escape") onClose();
    };
    window.addEventListener("keydown", onKeyDown);
    return () => window.removeEventListener("keydown", onKeyDown);
  }, [preview, onClose]);

  if (!preview) return null;
  return (
    <div
      className="modal-backdrop image-preview-backdrop"
      role="dialog"
      aria-modal="true"
      aria-label={preview.title}
      onClick={onClose}
    >
      <div className="image-preview-modal" onClick={(event) => event.stopPropagation()}>
        <div className="image-preview-modal-head">
          <div>
            <p className="eyebrow">DOCUMENT / PHOTO PREVIEW</p>
            <h3>{preview.title}</h3>
          </div>
          <button
            type="button"
            className="icon-button"
            aria-label="Close preview"
            onClick={onClose}
          >
            <X size={18} />
          </button>
        </div>
        <div className="image-preview-modal-body">
          {preview.isPdf ? (
            <iframe src={preview.url} title={preview.title} className="pdf-preview-full" />
          ) : (
            <img src={preview.url} alt={preview.title} className="image-preview-full" />
          )}
        </div>
      </div>
    </div>
  );
}

function AuthenticatedFilePreviewThumb({ fileId, alt, emptyLabel = "—", className = "table-thumb-btn", onOpenPreview }) {
  const [src, setSrc] = useState("");
  const [isPdf, setIsPdf] = useState(false);

  useEffect(() => {
    if (!fileId) {
      setSrc("");
      setIsPdf(false);
      return undefined;
    }
    let active = true;
    let objectUrl = "";
    apiFetch(`/api/hrms/profile-files/${fileId}`)
      .then((res) => (res.ok ? res.blob() : null))
      .then((blob) => {
        if (!active || !blob) return;
        objectUrl = URL.createObjectURL(blob);
        setIsPdf(blob.type === "application/pdf");
        setSrc(objectUrl);
      })
      .catch(() => {});
    return () => {
      active = false;
      if (objectUrl) URL.revokeObjectURL(objectUrl);
    };
  }, [fileId]);

  if (!fileId || !src) {
    return <span className="table-thumb-empty">{emptyLabel}</span>;
  }

  return (
    <button
      type="button"
      className={`upload-preview-thumb ${className}`}
      title="Click to view full image"
      aria-label={`${alt} — Click to view full image`}
      onClick={() => onOpenPreview?.({ url: src, title: alt, isPdf })}
    >
      {isPdf ? (
        <span className="table-pdf-badge">PDF</span>
      ) : (
        <img src={src} alt={alt} />
      )}
      <span className="upload-preview-hover">Click to view full image</span>
    </button>
  );
}

function PasswordRevealModal({ modal, onClose }) {
  const [copied, setCopied] = useState(false);

  useEffect(() => {
    setCopied(false);
    if (!modal) return undefined;
    const onKeyDown = (event) => {
      if (event.key === "Escape") onClose();
    };
    window.addEventListener("keydown", onKeyDown);
    return () => window.removeEventListener("keydown", onKeyDown);
  }, [modal?.accountId, onClose]);

  if (!modal) return null;

  async function copyPassword() {
    try {
      await navigator.clipboard.writeText(modal.password);
      setCopied(true);
      window.setTimeout(() => setCopied(false), 2000);
    } catch {
      setCopied(false);
    }
  }

  return (
    <div
      className="modal-backdrop image-preview-backdrop"
      role="dialog"
      aria-modal="true"
      aria-label={`Password of ${modal.username}`}
      onClick={onClose}
    >
      <div className="password-reveal-modal" onClick={(event) => event.stopPropagation()}>
        <h3>Password of {modal.username}</h3>
        <div className="password-reveal-row">
          <div className="password-reveal-value">{modal.password}</div>
          <button
            type="button"
            className="password-copy-btn"
            onClick={copyPassword}
            title="Copy password"
            aria-label="Copy password"
          >
            {copied ? <Check size={16} /> : <Copy size={16} />}
          </button>
          {copied && <span className="password-copied-tag">Copied!</span>}
        </div>
        <p className="password-reveal-note">
          This view is recorded. The password is hidden again after {modal.secondsLeft} second{modal.secondsLeft === 1 ? "" : "s"}.
        </p>
        <div className="password-reveal-actions">
          <button type="button" className="password-close-link" onClick={onClose}>Close</button>
        </div>
      </div>
    </div>
  );
}

const STAFF_ROLE_OPTIONS = ["Principal", "Teacher", "Accountant", "Librarian", "Student", "HRMS", "LMS", "Transport"];

function TeacherProfileFormFields({
  values,
  setValues,
  photoFile,
  setPhotoFile,
  idProofFile,
  setIdProofFile,
  includeCredentials = false,
  branches = [],
  erpContext = null,
  resetKey = 0,
  isEditing = false,
  existingPhotoFileId = "",
  existingIdProofFileId = "",
}) {
  const { uiLang, hindiTyping } = useContext(UiLangContext);
  const [showPassword, setShowPassword] = useState(false);
  const [idProofPreviewUrl, setIdProofPreviewUrl] = useState("");
  const [photoPreviewUrl, setPhotoPreviewUrl] = useState("");
  const [previewModal, setPreviewModal] = useState(null);
  const updateHindiText = (key, raw) => setValues((current) => ({
    ...current,
    [key]: hindiTyping ? convertTrailingAsciiWordOnSpace(raw) : raw,
  }));

  const isIdProofPdf = Boolean(
    idProofFile && (idProofFile.type === "application/pdf" || /\.pdf$/i.test(idProofFile.name)),
  );

  useEffect(() => {
    if (!idProofFile) {
      setIdProofPreviewUrl("");
      return undefined;
    }
    const url = URL.createObjectURL(idProofFile);
    setIdProofPreviewUrl(url);
    return () => URL.revokeObjectURL(url);
  }, [idProofFile]);

  useEffect(() => {
    if (!photoFile) {
      setPhotoPreviewUrl("");
      return undefined;
    }
    const url = URL.createObjectURL(photoFile);
    setPhotoPreviewUrl(url);
    return () => URL.revokeObjectURL(url);
  }, [photoFile]);

  const branchOptions = useMemo(() => [
    { code: "ALL", label: "All branches (Head Office)" },
    ...branches.map((b) => ({
      code: b.code || b.name,
      label: b.code ? `${b.code} · ${b.name}` : b.name,
    })),
  ], [branches]);

  return (
    <>
      <div className="erp-form-grid">
        <label>
          {tr(uiLang, "Name")}
          <input
            required
            value={values.name}
            onChange={(event) => updateHindiText("name", event.target.value)}
            placeholder={uiLang === "Hindi" ? "पूरा नाम लिखें" : "Enter full name"}
          />
        </label>
        <label>
          {tr(uiLang, "Father name")}
          <input
            required
            value={values.fatherName}
            onChange={(event) => updateHindiText("fatherName", event.target.value)}
            placeholder={uiLang === "Hindi" ? "पिता का नाम लिखें" : "Enter father's name"}
          />
        </label>
        <label>
          {tr(uiLang, "Mother name")}
          <input
            required
            value={values.motherName}
            onChange={(event) => updateHindiText("motherName", event.target.value)}
            placeholder={uiLang === "Hindi" ? "माता का नाम लिखें" : "Enter mother's name"}
          />
        </label>
        {includeCredentials ? (
          <>
            <label>
              {tr(uiLang, "Gender")}
              <Autocomplete
                options={["Male", "Female", "Other"]}
                getOptionLabel={(opt) => tr(uiLang, opt)}
                value={values.gender || null}
                onChange={(_, nextValue) => setValues((current) => ({ ...current, gender: nextValue || "" }))}
                renderInput={(params) => <TextField {...params} required size="small" placeholder={uiLang === "Hindi" ? "लिंग चुनें" : "Search or select gender"} />}
              />
            </label>
            <label>
              {tr(uiLang, "Email ID")}
              <input
                required
                type="email"
                value={values.email}
                onChange={(event) => setValues((current) => ({ ...current, email: event.target.value }))}
                placeholder="name@school.edu.in"
              />
            </label>
            <label>
              {tr(uiLang, "Username")}
              <input
                required
                autoComplete="off"
                value={values.username}
                onChange={(event) => setValues((current) => ({ ...current, username: event.target.value }))}
                placeholder={uiLang === "Hindi" ? "लॉगिन यूज़रनेम" : "Login ID username"}
              />
            </label>
            <label>
              {uiLang === "Hindi" ? "पासवर्ड (Password)" : "Password"}
              <span className="password-input-wrap">
                <input
                  required={!isEditing}
                  minLength={values.password ? 12 : undefined}
                  autoComplete="new-password"
                  type={showPassword ? "text" : "password"}
                  value={values.password}
                  onChange={(event) => setValues((current) => ({ ...current, password: event.target.value }))}
                  placeholder={isEditing ? (uiLang === "Hindi" ? "पुराना पासवर्ड रखने के लिए खाली छोड़ें" : "Leave blank to keep existing password") : (uiLang === "Hindi" ? "कम से कम 12 अक्षर व अंक" : "12+ chars with letters & numbers")}
                />
                <button
                  type="button"
                  className="password-toggle"
                  onClick={() => setShowPassword((visible) => !visible)}
                  aria-label={showPassword ? "Hide password" : "Show password"}
                  title={showPassword ? "Hide password" : "Show password"}
                >
                  {showPassword ? <EyeOff size={17} /> : <Eye size={17} />}
                </button>
              </span>
            </label>
            <label>
              {tr(uiLang, "Roles")}
              <Autocomplete
                options={STAFF_ROLE_OPTIONS}
                value={values.role || null}
                onChange={(_, nextValue) => setValues((current) => ({ ...current, role: nextValue || "" }))}
                renderInput={(params) => <TextField {...params} required size="small" placeholder={uiLang === "Hindi" ? "रोल चुनें" : "Search or select role"} />}
              />
            </label>
            <label>
              {tr(uiLang, "Branch / campus")}
              <Autocomplete
                options={branchOptions}
                disableClearable
                value={branchOptions.find((opt) => opt.code === (values.branchCode || "ALL")) || branchOptions[0]}
                getOptionLabel={(opt) => (opt.code === "ALL" ? tr(uiLang, "All branches") : opt.label)}
                isOptionEqualToValue={(opt, val) => opt.code === val.code}
                onChange={(_, nextOpt) => setValues((current) => ({ ...current, branchCode: nextOpt?.code || "ALL" }))}
                renderInput={(params) => <TextField {...params} size="small" placeholder={uiLang === "Hindi" ? "शाखा चुनें" : "Search or select branch"} />}
              />
            </label>
            {values.role === "Student" && (
              <div className="erp-form-row-2">
                <label>
                  {tr(uiLang, "Class / grade")}
                  <Autocomplete
                    freeSolo
                    options={erpContext?.classes || []}
                    value={values.grade || ""}
                    onChange={(_, nextValue) => setValues((current) => ({ ...current, grade: nextValue || "" }))}
                    onInputChange={(_, nextValue, reason) => {
                      if (reason === "input") updateHindiText("grade", nextValue || "");
                    }}
                    renderInput={(params) => <TextField {...params} required size="small" placeholder={erpContext?.classes?.length ? (uiLang === "Hindi" ? "कक्षा चुनें" : "Select configured class") : (uiLang === "Hindi" ? "स्कूल सेटअप में कक्षा जोड़ें" : "Configure classes in School Setup")} />}
                  />
                </label>
                <label>
                  {tr(uiLang, "Section")}
                  <Autocomplete
                    freeSolo
                    options={(values.grade && erpContext?.classSections?.[values.grade]?.length) ? erpContext.classSections[values.grade] : (erpContext?.sections || [])}
                    value={values.section || ""}
                    onChange={(_, nextValue) => setValues((current) => ({ ...current, section: nextValue || "" }))}
                    onInputChange={(_, nextValue, reason) => {
                      if (reason === "input") updateHindiText("section", nextValue || "");
                    }}
                    renderInput={(params) => <TextField {...params} required size="small" placeholder={erpContext?.sections?.length ? (uiLang === "Hindi" ? "सेक्शन चुनें" : "Select section") : (uiLang === "Hindi" ? "स्कूल सेटअप में सेक्शन जोड़ें" : "Configure sections in School Setup")} />}
                  />
                </label>
              </div>
            )}
          </>
        ) : (
          <div className="erp-form-row-2">
            <label>
              {tr(uiLang, "Gender")}
              <Autocomplete
                options={["Male", "Female", "Other"]}
                getOptionLabel={(opt) => tr(uiLang, opt)}
                value={values.gender || null}
                onChange={(_, nextValue) => setValues((current) => ({ ...current, gender: nextValue || "" }))}
                renderInput={(params) => <TextField {...params} required size="small" placeholder={uiLang === "Hindi" ? "लिंग चुनें" : "Search or select gender"} />}
              />
            </label>
            <label>
              {tr(uiLang, "Email ID")}
              <input
                required
                type="email"
                value={values.email}
                onChange={(event) => setValues((current) => ({ ...current, email: event.target.value }))}
                placeholder="name@school.edu.in"
              />
            </label>
          </div>
        )}
        <div className="erp-form-row-2">
          <label>
            {tr(uiLang, "Select ID proof")}
            <Autocomplete
              options={ID_PROOF_TYPES}
              getOptionLabel={(opt) => tr(uiLang, opt)}
              value={values.idProofType || null}
              onChange={(_, nextValue) => setValues((current) => ({
                ...current,
                idProofType: nextValue || "",
                idProofNumber: "",
              }))}
              renderInput={(params) => <TextField {...params} required size="small" placeholder={uiLang === "Hindi" ? "पहचान पत्र चुनें" : "Search or select ID proof"} />}
            />
          </label>
          <label>
            {values.idProofType ? `${tr(uiLang, values.idProofType)} ${uiLang === "Hindi" ? "नंबर" : "number"}` : tr(uiLang, "ID proof number")}
            <input
              required={Boolean(values.idProofType)}
              disabled={!values.idProofType}
              value={values.idProofNumber}
              onChange={(event) => setValues((current) => ({ ...current, idProofNumber: event.target.value }))}
              placeholder={values.idProofType ? `${tr(uiLang, values.idProofType)} ${uiLang === "Hindi" ? "नंबर डालें" : "number"}` : (uiLang === "Hindi" ? "पहले पहचान पत्र चुनें" : "Select an ID proof first")}
            />
          </label>
        </div>
        <label className="erp-field-full">
          {tr(uiLang, "Address")}
          <textarea
            required
            value={values.address}
            onChange={(event) => updateHindiText("address", event.target.value)}
            placeholder={uiLang === "Hindi" ? "पूरा निवास पता लिखें" : "Enter full residential address"}
          />
        </label>
        <div className="erp-form-row-2">
          <div className="upload-field-stack">
            <label className="setup-file-field">
              Upload ID Proof (Image or PDF)
              <input
                key={`id-proof-${resetKey}`}
                type="file"
                accept="image/jpeg,image/png,application/pdf,.jpg,.jpeg,.png,.pdf"
                required={!isEditing}
                onChange={(event) => setIdProofFile(event.target.files?.[0] ?? null)}
              />
              <small>{idProofFile ? idProofFile.name : isEditing && existingIdProofFileId ? "Keep existing ID proof or choose new file" : "Choose Aadhar / PAN / Voter ID / Driving Licence file"}</small>
            </label>
            {idProofPreviewUrl ? (
              <button
                type="button"
                className="upload-preview-thumb upload-preview-thumb-below"
                title="Click to view full image"
                aria-label={`Preview ${idProofFile?.name || "ID proof"} — Click to view full image`}
                onClick={() => setPreviewModal({
                  url: idProofPreviewUrl,
                  title: idProofFile?.name || "Uploaded ID Proof",
                  isPdf: isIdProofPdf,
                })}
              >
                {isIdProofPdf ? (
                  <div className="upload-preview-pdf">
                    <iframe src={idProofPreviewUrl} title={idProofFile?.name || "ID Proof PDF"} tabIndex={-1} />
                    <span>PDF Preview</span>
                  </div>
                ) : (
                  <img src={idProofPreviewUrl} alt={idProofFile?.name || "Uploaded ID proof"} />
                )}
                <span className="upload-preview-hover">Click to view full image</span>
              </button>
            ) : isEditing && existingIdProofFileId ? (
              <AuthenticatedFilePreviewThumb
                fileId={existingIdProofFileId}
                alt={`${values.name || "User"} · Saved ID Proof`}
                className="upload-preview-thumb-below"
                onOpenPreview={setPreviewModal}
              />
            ) : null}
          </div>
          <div className="upload-field-stack">
            <label className="setup-file-field">
              Upload Pic (Photo)
              <input
                key={`photo-${resetKey}`}
                type="file"
                accept="image/jpeg,image/png,.jpg,.jpeg,.png"
                required={!isEditing}
                onChange={(event) => setPhotoFile(event.target.files?.[0] ?? null)}
              />
              <small>{photoFile ? photoFile.name : isEditing && existingPhotoFileId ? "Keep existing photo or choose new file" : "Choose JPEG or PNG photo"}</small>
            </label>
            {photoPreviewUrl ? (
              <button
                type="button"
                className="upload-preview-thumb upload-preview-thumb-below"
                title="Click to view full image"
                aria-label={`Preview ${photoFile?.name || "photo"} — Click to view full image`}
                onClick={() => setPreviewModal({
                  url: photoPreviewUrl,
                  title: photoFile?.name || "Uploaded Photo",
                  isPdf: false,
                })}
              >
                <img src={photoPreviewUrl} alt={photoFile?.name || "Uploaded photo"} />
                <span className="upload-preview-hover">Click to view full image</span>
              </button>
            ) : isEditing && existingPhotoFileId ? (
              <AuthenticatedFilePreviewThumb
                fileId={existingPhotoFileId}
                alt={`${values.name || "User"} · Saved Photo`}
                className="upload-preview-thumb-below"
                onOpenPreview={setPreviewModal}
              />
            ) : null}
          </div>
        </div>
      </div>

      <FilePreviewModal preview={previewModal} onClose={() => setPreviewModal(null)} />
    </>
  );
}

function StaffProfilesPage({ mode = "staff", activeBranch, branches = [], erpContext = null, perms, onContextChanged }) {
  const { uiLang } = useContext(UiLangContext);
  const isUserMode = mode === "user";
  const emptyForm = {
    username: "",
    password: "",
    role: isUserMode ? "" : "Teacher",
    branchCode: activeBranch && activeBranch !== "ALL" ? activeBranch : "ALL",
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
  const [profiles, setProfiles] = useState([]);
  const [values, setValues] = useState(emptyForm);
  const [editingProfile, setEditingProfile] = useState(null);
  const [photoFile, setPhotoFile] = useState(null);
  const [idProofFile, setIdProofFile] = useState(null);
  const [resetKey, setResetKey] = useState(0);
  const [formOpen, setFormOpen] = useState(true);
  const [search, setSearch] = useState("");
  const [page, setPage] = useState(1);
  const [pageSize, setPageSize] = useState(10);
  const [tablePreviewModal, setTablePreviewModal] = useState(null);
  const [passwordModal, setPasswordModal] = useState(null);
  const [busyActionId, setBusyActionId] = useState("");
  const [loading, setLoading] = useState(true);
  const [saving, setSaving] = useState(false);
  const [error, setError] = useState("");
  const [notice, setNotice] = useState("");
  const formRef = useRef(null);

  async function loadData() {
    setLoading(true);
    setError("");
    try {
      const profileList = await apiFetch("/api/hrms/profiles").then(readApiResponse);
      setProfiles(Array.isArray(profileList) ? profileList : []);
    } catch (requestError) {
      setError(requestError.message);
    } finally {
      setLoading(false);
    }
  }

  useEffect(() => {
    setValues(emptyForm);
    setEditingProfile(null);
    setPhotoFile(null);
    setIdProofFile(null);
    setResetKey((current) => current + 1);
    setSearch("");
    setPage(1);
    setPasswordModal(null);
    loadData();
  }, [activeBranch, mode]);

  useEffect(() => {
    if (!passwordModal) return undefined;
    const timer = window.setInterval(() => {
      setPasswordModal((current) => {
        if (!current) return null;
        if (current.secondsLeft <= 1) return null;
        return { ...current, secondsLeft: current.secondsLeft - 1 };
      });
    }, 1000);
    return () => window.clearInterval(timer);
  }, [Boolean(passwordModal)]);

  function resetFormState() {
    setEditingProfile(null);
    setValues(emptyForm);
    setPhotoFile(null);
    setIdProofFile(null);
    setResetKey((current) => current + 1);
  }

  function startEdit(profile) {
    setEditingProfile(profile);
    setValues({
      username: profile.username || "",
      password: "",
      role: profile.role || (isUserMode ? "" : "Teacher"),
      branchCode: profile.branchCode || "ALL",
      grade: profile.grade || "",
      section: profile.section || "",
      name: profile.name || "",
      fatherName: profile.fatherName || "",
      motherName: profile.motherName || "",
      gender: profile.gender || "",
      address: profile.address || "",
      email: profile.email || "",
      idProofType: profile.idProofType || "",
      idProofNumber: profile.idProofNumber || "",
    });
    setPhotoFile(null);
    setIdProofFile(null);
    setResetKey((current) => current + 1);
    setError("");
    setNotice("");
    setFormOpen(true);
    window.setTimeout(() => formRef.current?.scrollIntoView({ behavior: "smooth", block: "start" }), 40);
  }

  async function toggleDeactivate(profile) {
    const nextDeactivated = !profile.isDeactivated;
    setBusyActionId(profile.accountId);
    setError("");
    setNotice("");
    try {
      await readApiResponse(await apiFetch(`/api/auth/accounts/${encodeURIComponent(profile.accountId)}/deactivate`, {
        method: "PATCH",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify({ isDeactivated: nextDeactivated }),
      }));
      setNotice(
        nextDeactivated
          ? `@${profile.username || profile.name} has been deactivated and sign-in is blocked.`
          : `@${profile.username || profile.name} has been reactivated and can sign in again.`,
      );
      await loadData();
      onContextChanged?.();
    } catch (requestError) {
      setError(requestError.message);
    } finally {
      setBusyActionId("");
    }
  }

  async function revealPassword(profile) {
    setBusyActionId(profile.accountId);
    setError("");
    try {
      const data = await readApiResponse(
        await apiFetch(`/api/auth/accounts/${encodeURIComponent(profile.accountId)}/password`),
      );
      setPasswordModal({
        accountId: profile.accountId,
        username: data.username || profile.username || profile.name,
        password: data.password,
        secondsLeft: 30,
      });
    } catch (requestError) {
      setError(requestError.message);
    } finally {
      setBusyActionId("");
    }
  }

  async function submitStaff(event) {
    event.preventDefault();
    const isEditing = Boolean(editingProfile);
    if (isEditing ? (perms && !perms.canEdit) : (perms && !perms.canCreate)) {
      setError("View only: you do not have permission to save changes.");
      return;
    }
    if (!values.username?.trim() || !values.role || !values.gender || !values.idProofType || (!isEditing && (!values.password || !photoFile || !idProofFile))) {
      setError(
        isEditing
          ? "Please fill Name, Father Name, Mother Name, Gender, Email, Username, Role, ID Proof, and Address."
          : "Please fill Username, Password, Role, Gender, ID Proof, and upload both Photo and ID Proof document.",
      );
      return;
    }
    if (values.password && (values.password.length < 12 || !/[a-zA-Z]/.test(values.password) || !/\d/.test(values.password))) {
      setError("Password must be at least 12 characters and include both letters and numbers.");
      return;
    }
    if (values.role === "Student" && (!values.grade?.trim() || !values.section?.trim())) {
      setError("Student accounts require Grade / Class and Section.");
      return;
    }
    setSaving(true);
    setError("");
    setNotice("");
    const formData = new FormData();
    Object.entries(values).forEach(([key, value]) => formData.append(key, value ?? ""));
    if (photoFile) formData.append("photo", photoFile);
    if (idProofFile) formData.append("idProof", idProofFile);
    try {
      if (isEditing) {
        const updated = await readApiResponse(await apiFetch(`/api/hrms/profiles/staff/${encodeURIComponent(editingProfile.accountId)}`, {
          method: "PUT",
          body: formData,
        }));
        resetFormState();
        setNotice(`${updated.name} (@${updated.username}) updated successfully.`);
      } else {
        const created = await readApiResponse(await apiFetch("/api/hrms/profiles/staff", {
          method: "POST",
          body: formData,
        }));
        resetFormState();
        setPage(1);
        setNotice(`${created.name} (@${created.username}) created and sent to Principal for approval before login is enabled.`);
      }
      await loadData();
      onContextChanged?.();
    } catch (requestError) {
      setError(requestError.message);
    } finally {
      setSaving(false);
    }
  }

  const filteredProfiles = profiles.filter((profile) => {
    const query = search.trim().toLowerCase();
    if (!query) return true;
    return [
      profile.name,
      profile.fatherName,
      profile.username,
      profile.role,
      profile.email,
      profile.gender,
      profile.idProofType,
      profile.idProofNumber,
      profile.status,
      profile.isDeactivated ? "deactivated" : "",
    ].some((value) => (value || "").toLowerCase().includes(query));
  });
  const totalPages = Math.max(1, Math.ceil(filteredProfiles.length / pageSize));
  const currentPage = Math.min(page, totalPages);
  const startIndex = (currentPage - 1) * pageSize;
  const pagedProfiles = filteredProfiles.slice(startIndex, startIndex + pageSize);
  const startRow = filteredProfiles.length ? startIndex + 1 : 0;
  const endRow = Math.min(startIndex + pagedProfiles.length, filteredProfiles.length);

  return (
    <>
      <div className="page-title-row">
        <div>
          <p className="eyebrow">{isUserMode ? (uiLang === "Hindi" ? "यूज़र व एक्सेस प्रबंधन · नया यूज़र" : "USER & ACCESS MANAGEMENT · CREATE USER") : (uiLang === "Hindi" ? "एचआर व वेतन · स्टाफ व शिक्षक" : "HR & PAYROLL · STAFF & TEACHERS")}</p>
          <h1>{isUserMode ? tr(uiLang, "Create user") : tr(uiLang, "Staff & teachers")}</h1>
          <p className="welcome-subtitle">
            {isUserMode
              ? (uiLang === "Hindi" ? "रोल, पहचान पत्र व फोटो के साथ लॉगिन खाता बनाएँ। प्रिंसिपल की स्वीकृति के बाद लॉगिन सक्रिय होगा।" : "Create login accounts with role, ID proof & photo. Users can log in only after Principal approval.")
              : (uiLang === "Hindi" ? "लॉगिन विवरण, पहचान पत्र व फोटो सहित स्टाफ और शिक्षक प्रोफ़ाइल बनाएँ।" : "Create staff & teacher profiles with login credentials, ID proof & photo. Profiles go to the Principal for verification before login & attendance are enabled.")}
          </p>
        </div>
        <div className="welcome-actions">
          {filteredProfiles.length > 0 && (
            <button
              type="button"
              className="button button-outline"
              disabled={!perms?.canExport}
              title={!perms?.canExport ? "View only — Export permission required" : tr(uiLang, "Export CSV")}
              onClick={() => perms?.canExport && exportRowsToCsv(
                isUserMode ? "users.csv" : "staff-teachers.csv",
                ["Name", "Father Name", "Login ID", "Roles", "Branch", "Gender", "Email ID", "Select ID proof", "ID proof number", "Status"].map((h) => tr(uiLang, h)),
                filteredProfiles.map((p) => [p.name, p.fatherName, p.username, p.role || "Teacher", p.branchCode || "ALL", p.gender, p.email, p.idProofType, p.idProofNumber, p.isDeactivated ? "Deactivated" : p.status]),
              )}
            >
              <Download size={14} /> {tr(uiLang, "Export CSV")}
            </button>
          )}
          <button
            type="button"
            className="button button-primary"
            disabled={!perms?.canCreate && !editingProfile}
            title={!perms?.canCreate && !editingProfile ? "View only — Create permission required" : ""}
            onClick={() => {
              if (!perms?.canCreate && !formOpen) return;
              if (formOpen) {
                resetFormState();
                setFormOpen(false);
              } else {
                resetFormState();
                setFormOpen(true);
              }
            }}
          >
            <Plus size={15} /> {formOpen ? tr(uiLang, "Hide form") : (isUserMode ? tr(uiLang, "Create user") : tr(uiLang, "Create staff & teacher"))}
          </button>
        </div>
      </div>

      {error && <div className="module-error" role="alert">{error}</div>}
      {notice && <div className="setup-success" role="status"><Check size={15} />{notice}</div>}

      {formOpen && (editingProfile ? (!perms || perms.canEdit) : (!perms || perms.canCreate)) && (
        <form ref={formRef} className="panel erp-record-form" onSubmit={submitStaff}>
          <div className="panel-heading">
            <div>
              <p className="eyebrow">
                {editingProfile
                  ? (isUserMode ? "EDIT USER ACCOUNT" : "EDIT STAFF / TEACHER PROFILE")
                  : (isUserMode ? "NEW USER ACCOUNT" : "NEW STAFF / TEACHER PROFILE")}
              </p>
              <h2>
                {editingProfile
                  ? (isUserMode ? "Update user" : "Update staff & teacher")
                  : (isUserMode ? "Create user" : "Create staff & teacher")}
              </h2>
            </div>
            <button
              type="button"
              className="icon-button"
              onClick={() => {
                resetFormState();
                setFormOpen(false);
              }}
              aria-label="Close form"
            >
              <X size={18} />
            </button>
          </div>
          <TeacherProfileFormFields
            values={values}
            setValues={setValues}
            photoFile={photoFile}
            setPhotoFile={setPhotoFile}
            idProofFile={idProofFile}
            setIdProofFile={setIdProofFile}
            includeCredentials
            branches={branches}
            erpContext={erpContext}
            resetKey={resetKey}
            isEditing={Boolean(editingProfile)}
            existingPhotoFileId={editingProfile?.photoFileId || ""}
            existingIdProofFileId={editingProfile?.idProofFileId || ""}
          />
          <div className="record-form-actions">
            <button type="button" className="button button-outline" onClick={() => { resetFormState(); if (!editingProfile) setFormOpen(false); }}>
              {tr(uiLang, "Cancel")}
            </button>
            <button type="submit" className="button button-primary" disabled={saving}>
              {saving
                ? (uiLang === "Hindi" ? "सेव हो रहा है..." : (editingProfile ? "Updating..." : "Creating..."))
                : editingProfile
                  ? (uiLang === "Hindi" ? "अपडेट करें" : "Update")
                  : (isUserMode ? tr(uiLang, "Create user") : tr(uiLang, "Create staff & teacher"))}
            </button>
          </div>
        </form>
      )}

      <div className="panel table-panel">
        <div className="table-toolbar">
          <div className="table-tabs"><button className="table-tab-active">{uiLang === "Hindi" ? (isUserMode ? "बने हुए यूज़र" : "स्टाफ सूची") : (isUserMode ? "Created users" : "Staff directory")} <span>{filteredProfiles.length}</span></button></div>
          <div className="table-actions">
            <label className="search-field">
              <Search size={15} />
              <input
                placeholder={uiLang === "Hindi" ? (isUserMode ? "यूज़र खोजें..." : "स्टाफ व शिक्षक खोजें...") : (isUserMode ? "Search users..." : "Search staff & teachers...")}
                value={search}
                onChange={(event) => { setSearch(event.target.value); setPage(1); }}
              />
            </label>
            <label className="table-page-size">
              {tr(uiLang, "Rows")}
              <select value={pageSize} onChange={(event) => { setPageSize(Number(event.target.value)); setPage(1); }}>
                <option value={5}>5</option>
                <option value={10}>10</option>
                <option value={20}>20</option>
                <option value={50}>50</option>
              </select>
            </label>
            <button type="button" className="filter-button" onClick={loadData}><RefreshCw size={14} /> {tr(uiLang, "Refresh")}</button>
          </div>
        </div>
        <div className="table-scroll">
          <table>
            <thead>
              <tr>
                <th>{tr(uiLang, "Name").toUpperCase()}</th>
                <th>{tr(uiLang, "Father name").toUpperCase()}</th>
                <th>{tr(uiLang, "Login ID").toUpperCase()}</th>
                <th>{tr(uiLang, "Roles").toUpperCase()}</th>
                <th>{tr(uiLang, "Gender").toUpperCase()}</th>
                <th>{tr(uiLang, "Email ID").toUpperCase()}</th>
                <th>{tr(uiLang, "ID proof type").toUpperCase()}</th>
                <th>{tr(uiLang, "ID proof number").toUpperCase()}</th>
                <th>{tr(uiLang, "User profile").toUpperCase()}</th>
                <th>{tr(uiLang, "User ID proof").toUpperCase()}</th>
                <th>{tr(uiLang, "Verification status").toUpperCase()}</th>
                <th>{tr(uiLang, "Actions").toUpperCase()}</th>
              </tr>
            </thead>
            <tbody>
              {pagedProfiles.map((profile) => (
                <tr key={profile.accountId} className={profile.isDeactivated ? "row-deactivated" : ""}>
                  <td><strong className="record-title">{profile.name}</strong></td>
                  <td>{profile.fatherName || "—"}</td>
                  <td><strong>{profile.username ? `@${profile.username}` : "—"}</strong></td>
                  <td>{profile.role || "Teacher"}</td>
                  <td>{profile.gender || "—"}</td>
                  <td>{profile.email || "—"}</td>
                  <td>{profile.idProofType || "—"}</td>
                  <td>{profile.idProofNumber || "—"}</td>
                  <td>
                    <AuthenticatedFilePreviewThumb
                      fileId={profile.photoFileId}
                      alt={`${profile.name} · User profile`}
                      onOpenPreview={setTablePreviewModal}
                    />
                  </td>
                  <td>
                    <AuthenticatedFilePreviewThumb
                      fileId={profile.idProofFileId}
                      alt={`${profile.name} · ${profile.idProofType || "ID Proof"}`}
                      onOpenPreview={setTablePreviewModal}
                    />
                  </td>
                  <td>
                    {profile.isDeactivated ? (
                      <span className="badge badge-red"><i />Deactivated</span>
                    ) : (
                      <span className={`badge ${profile.status === "Approved" ? "badge-green" : "badge-amber"}`}>
                        <i />{profile.status === "Pending" ? "Waiting for approval" : profile.status}
                      </span>
                    )}
                  </td>
                  <td>
                    <div className="table-actions-icons">
                      <button
                        type="button"
                        className="action-icon-btn action-edit"
                        data-tooltip={!perms?.canEdit ? "View only — Edit required" : "Edit"}
                        title={!perms?.canEdit ? "View only — Edit permission required" : "Edit"}
                        aria-label={`Edit ${profile.name}`}
                        disabled={!perms?.canEdit}
                        onClick={() => perms?.canEdit && startEdit(profile)}
                      >
                        <Pencil size={15} />
                      </button>
                      {isUserMode && (
                        <button
                          type="button"
                          className={`action-icon-btn ${profile.isDeactivated ? "action-activate" : "action-deactivate"}`}
                          data-tooltip={!perms?.canEdit ? "View only — Edit required" : (profile.isDeactivated ? "Activate (allow sign-in)" : "Deactivate (block sign-in)")}
                          title={!perms?.canEdit ? "View only — Edit permission required" : (profile.isDeactivated ? "Activate (allow sign-in)" : "Deactivate (block sign-in)")}
                          aria-label={`${profile.isDeactivated ? "Activate" : "Deactivate"} ${profile.name}`}
                          disabled={busyActionId === profile.accountId || !perms?.canEdit}
                          onClick={() => perms?.canEdit && toggleDeactivate(profile)}
                        >
                          {profile.isDeactivated ? <Check size={15} /> : <Ban size={15} />}
                        </button>
                      )}
                      <button
                        type="button"
                        className="action-icon-btn action-view-password"
                        data-tooltip={!perms?.canEdit ? "View only — Edit required" : "Show password"}
                        title={!perms?.canEdit ? "View only — Edit permission required" : "Show password"}
                        aria-label={`Show password for ${profile.username || profile.name}`}
                        disabled={busyActionId === profile.accountId || !perms?.canEdit}
                        onClick={() => perms?.canEdit && revealPassword(profile)}
                      >
                        <Eye size={15} />
                      </button>
                    </div>
                  </td>
                </tr>
              ))}
              {!loading && !filteredProfiles.length && <tr><td className="empty-row" colSpan="12">{profiles.length ? (uiLang === "Hindi" ? "खोज के अनुसार कोई रिकॉर्ड नहीं मिला।" : "No records match your search.") : (uiLang === "Hindi" ? "अभी कोई प्रोफ़ाइल नहीं बनी है।" : "No staff or user profiles created yet.")}</td></tr>}
              {loading && <tr><td className="empty-row" colSpan="12">{uiLang === "Hindi" ? "प्रोफ़ाइल लोड हो रही हैं..." : "Loading profiles…"}</td></tr>}
            </tbody>
          </table>
        </div>
        <div className="table-pagination">
          <span>{uiLang === "Hindi" ? <><strong>{startRow}–{endRow}</strong> / <strong>{filteredProfiles.length}</strong> रिकॉर्ड</> : <>Showing <strong>{startRow}–{endRow}</strong> of <strong>{filteredProfiles.length}</strong> records</>}</span>
          <div className="pagination-controls">
            <button type="button" disabled={currentPage <= 1} onClick={() => setPage((p) => Math.max(1, p - 1))}>{tr(uiLang, "Previous")}</button>
            <span className="pagination-page-label">{uiLang === "Hindi" ? `पेज ${currentPage} / ${totalPages}` : `Page ${currentPage} of ${totalPages}`}</span>
            <button type="button" disabled={currentPage >= totalPages} onClick={() => setPage((p) => Math.min(totalPages, p + 1))}>{tr(uiLang, "Next")}</button>
          </div>
        </div>
      </div>

      <FilePreviewModal preview={tablePreviewModal} onClose={() => setTablePreviewModal(null)} />
      <PasswordRevealModal modal={passwordModal} onClose={() => setPasswordModal(null)} />
    </>
  );
}

function VerifyTeachersPage({ perms, onContextChanged }) {
  const { uiLang } = useContext(UiLangContext);
  const [pending, setPending] = useState([]);
  const [notes, setNotes] = useState({});
  const [search, setSearch] = useState("");
  const [page, setPage] = useState(1);
  const [pageSize, setPageSize] = useState(10);
  const [previewModal, setPreviewModal] = useState(null);
  const [loading, setLoading] = useState(true);
  const [busyId, setBusyId] = useState("");
  const [error, setError] = useState("");
  const [notice, setNotice] = useState("");
  const canApprove = !perms || perms.canApprove;

  async function loadPending() {
    setLoading(true);
    setError("");
    try {
      const data = await readApiResponse(await apiFetch("/api/hrms/profiles/pending"));
      setPending(Array.isArray(data) ? data : []);
    } catch (requestError) {
      setError(requestError.message);
    } finally {
      setLoading(false);
    }
  }

  useEffect(() => {
    loadPending();
  }, []);

  async function review(profile, decision) {
    if (!canApprove) {
      setError("View only: you do not have approve permission.");
      return;
    }
    setBusyId(profile.accountId);
    setError("");
    setNotice("");
    try {
      await readApiResponse(await apiFetch(`/api/hrms/profiles/${encodeURIComponent(profile.accountId)}/review`, {
        method: "PATCH",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify({ decision, note: notes[profile.accountId] || "" }),
      }));
      setNotice(`${profile.name} ${decision === "Approved" ? "verified & approved — login and attendance enabled." : "rejected."}`);
      await loadPending();
      onContextChanged?.();
    } catch (requestError) {
      setError(requestError.message);
    } finally {
      setBusyId("");
    }
  }

  const filteredPending = pending.filter((profile) => {
    const query = search.trim().toLowerCase();
    if (!query) return true;
    return [
      profile.name,
      profile.fatherName,
      profile.motherName,
      profile.username,
      profile.role,
      profile.email,
      profile.gender,
      profile.idProofType,
      profile.idProofNumber,
      profile.address,
    ].some((value) => (value || "").toLowerCase().includes(query));
  });
  const totalPages = Math.max(1, Math.ceil(filteredPending.length / pageSize));
  const currentPage = Math.min(page, totalPages);
  const startIndex = (currentPage - 1) * pageSize;
  const pagedPending = filteredPending.slice(startIndex, startIndex + pageSize);
  const startRow = filteredPending.length ? startIndex + 1 : 0;
  const endRow = Math.min(startIndex + pagedPending.length, filteredPending.length);

  return (
    <>
      <div className="page-title-row">
        <div>
          <p className="eyebrow">{uiLang === "Hindi" ? "एचआर व वेतन · प्रधानाचार्य सत्यापन" : "HR & PAYROLL · PRINCIPAL VERIFICATION"}</p>
          <h1>{tr(uiLang, "Verify teachers")}</h1>
          <p className="welcome-subtitle">
            {uiLang === "Hindi"
              ? `${pending.length} उपयोगकर्ता स्वीकृति की प्रतीक्षा में हैं। बनाए गए खाते केवल प्रधानाचार्य की स्वीकृति के बाद ही लॉगिन व उपस्थिति दर्ज कर सकते हैं।`
              : `${pending.length} user${pending.length === 1 ? "" : "s"} waiting for approval. Created accounts can log in and mark attendance only after Principal approval.`}
          </p>
        </div>
        <button type="button" className="button button-outline" onClick={loadPending}><RefreshCw size={14} /> {tr(uiLang, "Refresh")}</button>
      </div>

      {error && <div className="module-error" role="alert">{error}</div>}
      {notice && <div className="setup-success" role="status"><Check size={15} />{notice}</div>}

      <div className="panel table-panel">
        <div className="table-toolbar">
          <div className="table-tabs">
            <button className="table-tab-active">{tr(uiLang, "Pending approvals")} <span>{filteredPending.length}</span></button>
          </div>
          <div className="table-actions">
            <label className="search-field">
              <Search size={15} />
              <input
                placeholder={uiLang === "Hindi" ? "लंबित यूज़र खोजें..." : "Search pending users..."}
                value={search}
                onChange={(event) => { setSearch(event.target.value); setPage(1); }}
              />
            </label>
            <label className="table-page-size">
              {tr(uiLang, "Rows")}
              <select value={pageSize} onChange={(event) => { setPageSize(Number(event.target.value)); setPage(1); }}>
                <option value={5}>5</option>
                <option value={10}>10</option>
                <option value={20}>20</option>
                <option value={50}>50</option>
              </select>
            </label>
            <button type="button" className="filter-button" onClick={loadPending}><RefreshCw size={14} /> {tr(uiLang, "Refresh")}</button>
          </div>
        </div>
        <div className="table-scroll">
          <table>
            <thead>
              <tr>
                <th>{tr(uiLang, "Name").toUpperCase()}</th>
                <th>{tr(uiLang, "Father name").toUpperCase()}</th>
                <th>{tr(uiLang, "Mother name").toUpperCase()}</th>
                <th>{tr(uiLang, "Login ID").toUpperCase()}</th>
                <th>{tr(uiLang, "Roles").toUpperCase()}</th>
                <th>{tr(uiLang, "Gender").toUpperCase()}</th>
                <th>{tr(uiLang, "Email ID").toUpperCase()}</th>
                <th>{tr(uiLang, "ID proof type").toUpperCase()}</th>
                <th>{tr(uiLang, "ID proof number").toUpperCase()}</th>
                <th>{tr(uiLang, "Address").toUpperCase()}</th>
                <th>{tr(uiLang, "User profile").toUpperCase()}</th>
                <th>{tr(uiLang, "User ID proof").toUpperCase()}</th>
                <th>{tr(uiLang, "Note").toUpperCase()}</th>
                <th>{tr(uiLang, "Actions").toUpperCase()}</th>
              </tr>
            </thead>
            <tbody>
              {pagedPending.map((profile) => (
                <tr key={profile.accountId}>
                  <td><strong className="record-title">{profile.name}</strong></td>
                  <td>{profile.fatherName || "—"}</td>
                  <td>{profile.motherName || "—"}</td>
                  <td><strong>{profile.username ? `@${profile.username}` : "—"}</strong></td>
                  <td>{profile.role || "Teacher"}</td>
                  <td>{profile.gender || "—"}</td>
                  <td>{profile.email || "—"}</td>
                  <td>{profile.idProofType || "—"}</td>
                  <td>{profile.idProofNumber || "—"}</td>
                  <td className="verify-address-cell" title={profile.address || ""}>{profile.address || "—"}</td>
                  <td>
                    <AuthenticatedFilePreviewThumb
                      fileId={profile.photoFileId}
                      alt={`${profile.name} · User profile`}
                      onOpenPreview={setPreviewModal}
                    />
                  </td>
                  <td>
                    <AuthenticatedFilePreviewThumb
                      fileId={profile.idProofFileId}
                      alt={`${profile.name} · ${profile.idProofType || "ID Proof"}`}
                      onOpenPreview={setPreviewModal}
                    />
                  </td>
                  <td>
                    <input
                      className="verify-table-note"
                      placeholder={uiLang === "Hindi" ? "टिप्पणी (वैकल्पिक)..." : "Optional note..."}
                      disabled={!canApprove}
                      value={notes[profile.accountId] || ""}
                      onChange={(event) => setNotes((current) => ({ ...current, [profile.accountId]: event.target.value }))}
                    />
                  </td>
                  <td>
                    <div className="verify-table-actions">
                      <button
                        type="button"
                        className="button button-outline verify-row-btn"
                        disabled={!canApprove || busyId === profile.accountId}
                        title={!canApprove ? "View only — Approve permission required" : tr(uiLang, "Reject")}
                        onClick={() => review(profile, "Rejected")}
                      >
                        {tr(uiLang, "Reject")}
                      </button>
                      <button
                        type="button"
                        className="button button-primary verify-row-btn"
                        disabled={!canApprove || busyId === profile.accountId}
                        title={!canApprove ? "View only — Approve permission required" : tr(uiLang, "Approve")}
                        onClick={() => review(profile, "Approved")}
                      >
                        <Check size={13} /> {busyId === profile.accountId ? tr(uiLang, "Saving...") : tr(uiLang, "Approve")}
                      </button>
                    </div>
                  </td>
                </tr>
              ))}
              {!loading && !filteredPending.length && (
                <tr>
                  <td className="empty-row" colSpan="14">
                    {pending.length ? (uiLang === "Hindi" ? "खोज के अनुसार कोई लंबित यूज़र नहीं मिला।" : "No pending users match your search.") : (uiLang === "Hindi" ? "सब कुछ अपडेट है! अभी कोई यूज़र स्वीकृति की प्रतीक्षा में नहीं है।" : "All caught up! No users are currently waiting for approval.")}
                  </td>
                </tr>
              )}
              {loading && <tr><td className="empty-row" colSpan="14">{uiLang === "Hindi" ? "लंबित सत्यापन लोड हो रहे हैं..." : "Loading pending verifications…"}</td></tr>}
            </tbody>
          </table>
        </div>
        <div className="table-pagination">
          <span>{uiLang === "Hindi" ? <><strong>{startRow}–{endRow}</strong> / <strong>{filteredPending.length}</strong> रिकॉर्ड</> : <>Showing <strong>{startRow}–{endRow}</strong> of <strong>{filteredPending.length}</strong> records</>}</span>
          <div className="pagination-controls">
            <button type="button" disabled={currentPage <= 1} onClick={() => setPage((p) => Math.max(1, p - 1))}>{tr(uiLang, "Previous")}</button>
            <span className="pagination-page-label">{uiLang === "Hindi" ? `पेज ${currentPage} / ${totalPages}` : `Page ${currentPage} of ${totalPages}`}</span>
            <button type="button" disabled={currentPage >= totalPages} onClick={() => setPage((p) => Math.min(totalPages, p + 1))}>{tr(uiLang, "Next")}</button>
          </div>
        </div>
      </div>

      <FilePreviewModal preview={previewModal} onClose={() => setPreviewModal(null)} />
    </>
  );
}

function StaffAttendanceHistoryPage({ activeBranch }) {
  const { uiLang } = useContext(UiLangContext);
  const [employees, setEmployees] = useState([]);
  const [accountId, setAccountId] = useState("");
  const [fromDate, setFromDate] = useState(monthStartIsoDate);
  const [toDate, setToDate] = useState(todayIsoDate);
  const [page, setPage] = useState(1);
  const [pageSize, setPageSize] = useState(10);
  const [history, setHistory] = useState({ items: [], totalCount: 0, page: 1, pageSize: 10, totalPages: 1 });
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState("");

  useEffect(() => {
    apiFetch("/api/hrms/dashboard")
      .then(readApiResponse)
      .then((data) => setEmployees(data?.employees || []))
      .catch(() => {});
  }, [activeBranch]);

  async function loadHistory(nextPage = page, nextSize = pageSize) {
    setLoading(true);
    setError("");
    try {
      const params = new URLSearchParams({
        fromDate,
        toDate,
        page: String(nextPage),
        pageSize: String(nextSize),
      });
      if (accountId) params.set("accountId", accountId);
      const data = await readApiResponse(await apiFetch(`/api/hrms/attendance/history?${params.toString()}`));
      setHistory(data);
    } catch (requestError) {
      setError(requestError.message);
    } finally {
      setLoading(false);
    }
  }

  useEffect(() => {
    loadHistory(page, pageSize);
  }, [page, pageSize, activeBranch]);

  function handleSearch(event) {
    event.preventDefault();
    if (page !== 1) setPage(1);
    else loadHistory(1, pageSize);
  }

  const startRow = history.totalCount === 0 ? 0 : (history.page - 1) * history.pageSize + 1;
  const endRow = Math.min(history.page * history.pageSize, history.totalCount);

  return (
    <>
      <div className="page-title-row">
        <div>
          <p className="eyebrow">{uiLang === "Hindi" ? "एचआर व वेतन · प्रधानाचार्य रिपोर्ट" : "HR & PAYROLL · PRINCIPAL REPORT"}</p>
          <h1>{tr(uiLang, "Staff attendance history")}</h1>
          <p className="welcome-subtitle">{uiLang === "Hindi" ? "किसी कर्मचारी व तिथि सीमा को चुनकर पंच-इन, पंच-आउट और देरी का विवरण देखें।" : "Select an employee and date range to view punch-in, punch-out, and late arrival details."}</p>
        </div>
      </div>

      <form className="panel rbac-filter-panel history-filter-panel" onSubmit={handleSearch}>
        <label>
          {tr(uiLang, "Employee")}
          <Autocomplete
            options={employees.filter((emp) => !emp.accountId.startsWith("emp:"))}
            getOptionLabel={(option) => `${option.displayName} (${option.role}${option.branchCode ? ` · ${option.branchCode}` : ""})`}
            value={employees.find((emp) => emp.accountId === accountId) || null}
            onChange={(_, nextOption) => setAccountId(nextOption ? nextOption.accountId : "")}
            renderInput={(params) => <TextField {...params} size="small" placeholder={uiLang === "Hindi" ? "सभी कर्मचारी (खोजें...)" : "All employees (search...)"} />}
          />
        </label>
        <label>
          {tr(uiLang, "From date")}
          <input type="date" value={fromDate} onChange={(event) => setFromDate(event.target.value)} required />
        </label>
        <label>
          {tr(uiLang, "To date")}
          <input type="date" value={toDate} onChange={(event) => setToDate(event.target.value)} required />
        </label>
        <label>
          {tr(uiLang, "Per page")}
          <select value={pageSize} onChange={(event) => { setPageSize(Number(event.target.value)); setPage(1); }}>
            <option value={10}>10</option>
            <option value={20}>20</option>
            <option value={50}>50</option>
          </select>
        </label>
        <button type="submit" className="button button-primary"><Search size={14} /> {tr(uiLang, "Search")}</button>
      </form>

      {error && <div className="module-error" role="alert">{error}</div>}

      <div className="panel table-panel">
        <div className="table-toolbar">
          <div className="table-tabs"><button className="table-tab-active">{uiLang === "Hindi" ? "उपस्थिति लॉग" : "Attendance log"} <span>{history.totalCount}</span></button></div>
          <div className="table-actions"><button type="button" className="filter-button" onClick={() => loadHistory(page, pageSize)}><RefreshCw size={14} /> {tr(uiLang, "Refresh")}</button></div>
        </div>
        <div className="table-scroll">
          <table>
            <thead><tr><th>{tr(uiLang, "Employee").toUpperCase()}</th><th>{tr(uiLang, "Date").toUpperCase()}</th><th>{tr(uiLang, "Punch in").toUpperCase()}</th><th>{tr(uiLang, "Punch out").toUpperCase()}</th><th>{tr(uiLang, "Late arrival").toUpperCase()}</th><th>{tr(uiLang, "Branch").toUpperCase()}</th></tr></thead>
            <tbody>
              {history.items.map((row) => (
                <tr key={row.id}>
                  <td><strong className="record-title">{row.teacherName}</strong></td>
                  <td>{row.date}</td>
                  <td>{formatPunchTime(row.checkInAt)}</td>
                  <td>{row.checkOutAt ? formatPunchTime(row.checkOutAt) : (uiLang === "Hindi" ? "चेक-आउट बाकी" : "Not checked out")}</td>
                  <td>
                    {row.lateMinutes > 0
                      ? <span className="badge badge-amber"><i />{row.lateMinutes} {uiLang === "Hindi" ? "मिनट देरी" : "min late"}</span>
                      : <span className="badge badge-green"><i />{tr(uiLang, "On time")}</span>}
                  </td>
                  <td>{row.branchCode || "school"}</td>
                </tr>
              ))}
              {!loading && !history.items.length && <tr><td className="empty-row" colSpan="6">{uiLang === "Hindi" ? "इस तिथि सीमा में कोई उपस्थिति पंच नहीं मिला।" : "No attendance punches found for this selection."}</td></tr>}
              {loading && <tr><td className="empty-row" colSpan="6">{uiLang === "Hindi" ? "उपस्थिति इतिहास लोड हो रहा है..." : "Loading attendance history…"}</td></tr>}
            </tbody>
          </table>
        </div>
        <div className="table-pagination">
          <span>{uiLang === "Hindi" ? <><strong>{startRow}–{endRow}</strong> / <strong>{history.totalCount}</strong> रिकॉर्ड</> : <>Showing <strong>{startRow}–{endRow}</strong> of <strong>{history.totalCount}</strong> records</>}</span>
          <div className="pagination-controls">
            <button type="button" disabled={history.page <= 1} onClick={() => setPage((p) => Math.max(1, p - 1))}>{tr(uiLang, "Previous")}</button>
            <span className="pagination-page-label">{uiLang === "Hindi" ? `पेज ${history.page} / ${history.totalPages}` : `Page ${history.page} of ${history.totalPages}`}</span>
            <button type="button" disabled={history.page >= history.totalPages} onClick={() => setPage((p) => Math.min(history.totalPages, p + 1))}>{tr(uiLang, "Next")}</button>
          </div>
        </div>
      </div>
    </>
  );
}

function parseCoordinatesFromInput(text) {
  const match = text.match(/(-?\d{1,2}\.\d+)\s*,\s*(-?\d{1,3}\.\d+)/);
  if (!match) return null;
  const lat = Number(match[1]);
  const lng = Number(match[2]);
  if (!Number.isFinite(lat) || !Number.isFinite(lng) || lat < -90 || lat > 90 || lng < -180 || lng > 180) {
    return null;
  }
  return { latitude: lat, longitude: lng };
}

function GeofenceMapPage({ erpContext, activeBranch }) {
  const branches = erpContext?.branches || [];
  const [selectedBranch, setSelectedBranch] = useState(() => (activeBranch && activeBranch !== "ALL" ? activeBranch : "school"));
  const [latitude, setLatitude] = useState(28.6139);
  const [longitude, setLongitude] = useState(77.209);
  const [radiusMeters, setRadiusMeters] = useState("250");
  const [allGeofences, setAllGeofences] = useState([]);
  const [savedInfo, setSavedInfo] = useState(null);
  const [placeQuery, setPlaceQuery] = useState("");
  const [mapsLink, setMapsLink] = useState("");
  const [loading, setLoading] = useState(true);
  const [saving, setSaving] = useState(false);
  const [searching, setSearching] = useState(false);
  const [error, setError] = useState("");
  const [notice, setNotice] = useState("");
  const mapContainerRef = useRef(null);
  const mapRef = useRef(null);
  const markerRef = useRef(null);
  const circleRef = useRef(null);

  useEffect(() => {
    if (activeBranch && activeBranch !== "ALL") {
      setSelectedBranch(activeBranch);
    }
  }, [activeBranch]);

  async function loadGeofences(branchToLoad = selectedBranch) {
    setLoading(true);
    setError("");
    try {
      const [listData, currentData] = await Promise.all([
        apiFetch("/api/hrms/geofences").then(readApiResponse).catch(() => []),
        apiFetch(`/api/hrms/geofence?branch=${encodeURIComponent(branchToLoad)}`)
          .then((res) => (res.status === 404 ? null : readApiResponse(res)))
          .catch(() => null),
      ]);
      setAllGeofences(Array.isArray(listData) ? listData : []);
      if (currentData) {
        setSavedInfo(currentData);
        setLatitude(currentData.latitude);
        setLongitude(currentData.longitude);
        setRadiusMeters(String(currentData.radiusMeters));
      } else {
        setSavedInfo(null);
      }
    } catch (requestError) {
      setError(requestError.message);
    } finally {
      setLoading(false);
    }
  }

  useEffect(() => {
    setNotice("");
    loadGeofences(selectedBranch);
  }, [selectedBranch]);

  useEffect(() => {
    if (!mapContainerRef.current || mapRef.current) return undefined;
    const map = L.map(mapContainerRef.current, { center: [latitude, longitude], zoom: 16 });
    L.tileLayer("https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png", {
      attribution: "&copy; OpenStreetMap contributors",
      maxZoom: 19,
    }).addTo(map);

    const pinIcon = L.divIcon({
      className: "geofence-pin-icon",
      html: "<span class='geofence-pin-dot'></span>",
      iconSize: [22, 22],
      iconAnchor: [11, 11],
    });
    const marker = L.marker([latitude, longitude], { draggable: true, icon: pinIcon }).addTo(map);
    const circle = L.circle([latitude, longitude], {
      radius: Number(radiusMeters) || 250,
      color: "#216653",
      fillColor: "#216653",
      fillOpacity: 0.16,
      weight: 2,
    }).addTo(map);

    marker.on("dragend", () => {
      const pos = marker.getLatLng();
      setLatitude(Number(pos.lat.toFixed(6)));
      setLongitude(Number(pos.lng.toFixed(6)));
      setNotice("");
    });
    map.on("click", (event) => {
      setLatitude(Number(event.latlng.lat.toFixed(6)));
      setLongitude(Number(event.latlng.lng.toFixed(6)));
      setNotice("");
    });

    mapRef.current = map;
    markerRef.current = marker;
    circleRef.current = circle;

    return () => {
      map.remove();
      mapRef.current = null;
      markerRef.current = null;
      circleRef.current = null;
    };
  }, []);

  useEffect(() => {
    if (!mapRef.current || !markerRef.current || !circleRef.current) return;
    const lat = Number(latitude);
    const lng = Number(longitude);
    if (!Number.isFinite(lat) || !Number.isFinite(lng)) return;
    markerRef.current.setLatLng([lat, lng]);
    circleRef.current.setLatLng([lat, lng]);
    circleRef.current.setRadius(Math.max(30, Math.min(3000, Number(radiusMeters) || 250)));
    mapRef.current.panTo([lat, lng], { animate: true });
  }, [latitude, longitude, radiusMeters]);

  function useCurrentLocation() {
    setError("");
    setNotice("");
    if (!navigator.geolocation) {
      setError("Location access is not supported by this browser.");
      return;
    }
    navigator.geolocation.getCurrentPosition(
      (position) => {
        setLatitude(Number(position.coords.latitude.toFixed(6)));
        setLongitude(Number(position.coords.longitude.toFixed(6)));
        setNotice("Centered map on your current GPS location.");
      },
      (geoError) => {
        setError(`Could not read location: ${geoError.message}`);
      },
      { enableHighAccuracy: true, timeout: 10000 },
    );
  }

  async function searchPlace(event) {
    event.preventDefault();
    if (!placeQuery.trim()) return;
    setSearching(true);
    setError("");
    try {
      const response = await fetch(
        `https://nominatim.openstreetmap.org/search?format=json&limit=1&q=${encodeURIComponent(placeQuery.trim())}`,
      );
      const results = await response.json();
      if (!Array.isArray(results) || results.length === 0) {
        setError("Location not found. Try adding your city name or paste a Google Maps link.");
      } else {
        setLatitude(Number(Number(results[0].lat).toFixed(6)));
        setLongitude(Number(Number(results[0].lon).toFixed(6)));
        setNotice(`Moved pin to: ${results[0].display_name}`);
      }
    } catch {
      setError("Could not search location right now. Click on the map or paste a Google Maps link.");
    } finally {
      setSearching(false);
    }
  }

  function applyMapsLink(text) {
    setMapsLink(text);
    const coords = parseCoordinatesFromInput(text);
    if (coords) {
      setLatitude(Number(coords.latitude.toFixed(6)));
      setLongitude(Number(coords.longitude.toFixed(6)));
      setError("");
      setNotice("Coordinates extracted from link and applied to map.");
    }
  }

  async function saveGeofence(event) {
    event.preventDefault();
    const rad = Number(radiusMeters);
    if (!Number.isFinite(rad) || rad < 30 || rad > 3000) {
      setError("Allowed radius must be between 30 and 3,000 metres.");
      return;
    }
    setSaving(true);
    setError("");
    setNotice("");
    try {
      const saved = await readApiResponse(
        await apiFetch("/api/hrms/geofence", {
          method: "PUT",
          headers: { "Content-Type": "application/json" },
          body: JSON.stringify({
            latitude: Number(latitude),
            longitude: Number(longitude),
            radiusMeters: rad,
            branchCode: selectedBranch,
          }),
        }),
      );
      setSavedInfo(saved);
      setNotice(
        selectedBranch === "school"
          ? `Default school boundary saved (${rad} m). Staff inside this circle can mark attendance.`
          : `Branch ${selectedBranch} boundary saved (${rad} m). Staff assigned to ${selectedBranch} can mark attendance inside this circle.`,
      );
      await loadGeofences(selectedBranch);
    } catch (requestError) {
      setError(requestError.message);
    } finally {
      setSaving(false);
    }
  }

  const googleMapsVerifyUrl = `https://www.google.com/maps?q=${latitude},${longitude}`;

  return (
    <>
      <div className="page-title-row">
        <div>
          <p className="eyebrow">HR & PAYROLL · ATTENDANCE GEOFENCE</p>
          <h1>Attendance geofence (Map picker)</h1>
          <p className="welcome-subtitle">
            Click or drag the pin on the map to set where teachers & staff can mark attendance from their phone.
          </p>
        </div>
        <button type="button" className="button button-outline" onClick={useCurrentLocation}>
          <MapPin size={15} /> Use my current location
        </button>
      </div>

      <div className="module-insight">
        <div className="module-insight-icon"><MapPin size={18} /></div>
        <div>
          <strong>{savedInfo?.enabled ? `Active boundary (${selectedBranch === "school" ? "Default school" : selectedBranch})` : `No boundary saved yet for ${selectedBranch === "school" ? "Default school" : selectedBranch}`}</strong>
          <span>
            {branches.length > 0
              ? "Multi-branch mode: set a boundary for each branch below (or Default school for unassigned staff)."
              : "Single-school mode: save one boundary here. Teachers can punch in/out only inside this circle."}
          </span>
        </div>
      </div>

      {branches.length > 0 && (
        <div className="panel geofence-branch-bar">
          <strong>Select branch to configure:</strong>
          <div className="geofence-branch-chips">
            <button
              type="button"
              className={`role-chip ${selectedBranch === "school" ? "role-chip-active" : ""}`}
              onClick={() => setSelectedBranch("school")}
            >
              Default school
            </button>
            {branches.map((branch) => {
              const code = (branch.code || branch.name).trim();
              const isConfigured = allGeofences.some((fence) => fence.branchCode === code && fence.enabled);
              return (
                <button
                  key={code}
                  type="button"
                  className={`role-chip ${selectedBranch === code ? "role-chip-active" : ""}`}
                  onClick={() => setSelectedBranch(code)}
                >
                  {branch.code ? `${branch.code} · ${branch.name}` : branch.name}
                  {isConfigured ? " ✓" : ""}
                </button>
              );
            })}
          </div>
        </div>
      )}

      {error && <div className="module-error" role="alert">{error}</div>}
      {notice && <div className="setup-success" role="status"><Check size={15} />{notice}</div>}

      <div className="panel geofence-picker-panel">
        <div className="geofence-search-row">
          <form onSubmit={searchPlace} className="geofence-search-form">
            <input
              value={placeQuery}
              onChange={(event) => setPlaceQuery(event.target.value)}
              placeholder="Search school name, area, or city..."
            />
            <button type="submit" className="button button-outline" disabled={searching}>
              <Search size={14} /> {searching ? "Searching..." : "Find on map"}
            </button>
          </form>
          <input
            className="geofence-link-input"
            value={mapsLink}
            onChange={(event) => applyMapsLink(event.target.value)}
            placeholder="Or paste Google Maps link / coordinates (e.g. 28.6139, 77.2090)"
          />
        </div>

        <div ref={mapContainerRef} className="geofence-web-map" />

        <form onSubmit={saveGeofence} className="geofence-controls-form">
          <label>
            Latitude
            <input
              type="number"
              step="any"
              required
              value={latitude}
              onChange={(event) => setLatitude(event.target.value)}
            />
          </label>
          <label>
            Longitude
            <input
              type="number"
              step="any"
              required
              value={longitude}
              onChange={(event) => setLongitude(event.target.value)}
            />
          </label>
          <label>
            Allowed radius (metres: 30 – 3000)
            <input
              type="number"
              min="30"
              max="3000"
              required
              value={radiusMeters}
              onChange={(event) => setRadiusMeters(event.target.value)}
            />
          </label>
          <div className="geofence-save-actions">
            <a href={googleMapsVerifyUrl} target="_blank" rel="noreferrer" className="button button-outline">
              Verify in Google Maps <ArrowUpRight size={14} />
            </a>
            <button type="submit" className="button button-primary" disabled={saving || loading}>
              <Check size={15} /> {saving ? "Saving..." : "Save boundary"}
            </button>
          </div>
        </form>
      </div>
    </>
  );
}

function RecordedLessonsPage({ module, perms, activeBranch, erpContext, dynamicOptions }) {
  const { uiLang } = useContext(UiLangContext);
  const canCreate = !perms || perms.canCreate;
  const canDelete = !perms || perms.canDelete;
  const [lessons, setLessons] = useState([]);
  const [formOpen, setFormOpen] = useState(false);
  const [uploading, setUploading] = useState(false);
  const [error, setError] = useState("");
  const [file, setFile] = useState(null);
  const [previewUrl, setPreviewUrl] = useState("");
  const [cameraActive, setCameraActive] = useState(false);
  const [recording, setRecording] = useState(false);
  const [recordSeconds, setRecordSeconds] = useState(0);
  const [values, setValues] = useState(Object.fromEntries(module.fields.map((field) => [field.name, ""])));
  const [reload, setReload] = useState(0);
  const liveVideoRef = useRef(null);
  const streamRef = useRef(null);
  const recorderRef = useRef(null);
  const chunksRef = useRef([]);

  useEffect(() => {
    let active = true;
    apiFetch("/api/lms/recorded-lessons")
      .then(readApiResponse)
      .then((data) => { if (active) setLessons(data); })
      .catch((requestError) => { if (active) setError(requestError.message); });
    return () => { active = false; };
  }, [reload, activeBranch]);

  useEffect(() => {
    if (!recording) return undefined;
    const timer = window.setInterval(() => setRecordSeconds((sec) => sec + 1), 1000);
    return () => window.clearInterval(timer);
  }, [recording]);

  useEffect(() => () => {
    stopCameraStream();
    if (previewUrl) URL.revokeObjectURL(previewUrl);
  }, []);

  function stopCameraStream() {
    if (recorderRef.current && recorderRef.current.state !== "inactive") {
      recorderRef.current.stop();
    }
    if (streamRef.current) {
      streamRef.current.getTracks().forEach((track) => track.stop());
      streamRef.current = null;
    }
    setCameraActive(false);
    setRecording(false);
  }

  function selectVideoFile(nextFile) {
    if (previewUrl) URL.revokeObjectURL(previewUrl);
    setFile(nextFile || null);
    setPreviewUrl(nextFile ? URL.createObjectURL(nextFile) : "");
  }

  async function openCameraRecorder() {
    setError("");
    if (!navigator.mediaDevices?.getUserMedia || typeof MediaRecorder === "undefined") {
      setError("Live browser recording is unavailable here. Use 'Record from phone camera' or choose a video file.");
      return;
    }
    try {
      const stream = await navigator.mediaDevices.getUserMedia({
        video: { facingMode: { ideal: "environment" } },
        audio: true,
      });
      streamRef.current = stream;
      setCameraActive(true);
      setRecordSeconds(0);
      window.setTimeout(() => {
        if (liveVideoRef.current) {
          liveVideoRef.current.srcObject = stream;
        }
      }, 30);
    } catch (cameraError) {
      setError(`Could not open camera/microphone: ${cameraError.message}`);
    }
  }

  function startRecording() {
    if (!streamRef.current) return;
    setError("");
    chunksRef.current = [];
    const mimeType = MediaRecorder.isTypeSupported("video/mp4")
      ? "video/mp4"
      : MediaRecorder.isTypeSupported("video/webm;codecs=vp8,opus")
        ? "video/webm;codecs=vp8,opus"
        : "video/webm";
    const extension = mimeType.includes("mp4") ? "mp4" : "webm";
    const recorder = new MediaRecorder(streamRef.current, { mimeType });
    recorder.ondataavailable = (event) => {
      if (event.data && event.data.size > 0) chunksRef.current.push(event.data);
    };
    recorder.onstop = () => {
      const blob = new Blob(chunksRef.current, { type: mimeType.split(";")[0] });
      const recordedFile = new File([blob], `lesson-${Date.now()}.${extension}`, { type: blob.type });
      selectVideoFile(recordedFile);
      if (streamRef.current) {
        streamRef.current.getTracks().forEach((track) => track.stop());
        streamRef.current = null;
      }
      setCameraActive(false);
      setRecording(false);
    };
    recorderRef.current = recorder;
    recorder.start(500);
    setRecordSeconds(0);
    setRecording(true);
  }

  function stopRecording() {
    if (recorderRef.current && recorderRef.current.state !== "inactive") {
      recorderRef.current.stop();
    }
  }

  async function uploadLesson(event) {
    event.preventDefault();
    if (!canCreate) {
      setError("View only: you do not have permission to upload videos.");
      return;
    }
    if (!file) {
      setError("Record or choose a video before uploading.");
      return;
    }
    if (file.size > 500 * 1024 * 1024) {
      setError("Video file must be 500 MB or smaller.");
      return;
    }

    setUploading(true);
    setError("");
    const formData = new FormData();
    for (const [key, value] of Object.entries(values)) formData.append(key, value);
    formData.append("video", file);
    try {
      await readApiResponse(await apiFetch("/api/lms/recorded-lessons", { method: "POST", body: formData }));
      setFormOpen(false);
      selectVideoFile(null);
      setValues(Object.fromEntries(module.fields.map((field) => [field.name, ""])));
      setReload((current) => current + 1);
    } catch (requestError) {
      setError(requestError.message);
    } finally {
      setUploading(false);
    }
  }

  async function deleteLesson(lesson) {
    if (!canDelete) {
      setError("View only: you do not have permission to delete videos.");
      return;
    }
    if (!window.confirm(`Delete the recorded lesson "${lesson.title}"?`)) return;
    try {
      await readApiResponse(await apiFetch(`/api/lms/recorded-lessons/${lesson.id}`, { method: "DELETE" }));
      setReload((current) => current + 1);
    } catch (requestError) {
      setError(requestError.message);
    }
  }

  const formattedTime = `${String(Math.floor(recordSeconds / 60)).padStart(2, "0")}:${String(recordSeconds % 60).padStart(2, "0")}`;

  return (
    <>
      <div className="page-title-row"><div><p className="eyebrow">{uiLang === "Hindi" ? "शिक्षा प्रबंधन · वीडियो पुस्तकालय" : "LEARNING MANAGEMENT · VIDEO LIBRARY"}</p><h1>{tr(uiLang, "Recorded lessons (Video)")}</h1><p className="welcome-subtitle">{uiLang === "Hindi" ? "फ़ोन या कंप्यूटर कैमरे से पाठ रिकॉर्ड करें या तैयार वीडियो अपलोड करें।" : "Record a lesson from your phone or computer camera, or upload an existing video."}</p></div><button className="button button-primary" disabled={!canCreate} title={!canCreate ? "View only — Create permission required" : ""} onClick={() => { if (!canCreate) return; setError(""); setFormOpen((current) => !current); }}><Video size={15} /> {uiLang === "Hindi" ? "वीडियो रिकॉर्ड / अपलोड करें" : "Record or upload video"}</button></div>
      <div className="module-insight"><div className="module-insight-icon"><Video size={18} /></div><div><strong>Phone & camera recording supported</strong><span>MP4, WebM, MOV, or M4V · Up to 500 MB per lesson.</span></div><button onClick={() => setReload((current) => current + 1)} aria-label="Refresh videos"><RefreshCw size={15} /></button></div>
      {error && <div className="module-error" role="alert">{error}</div>}
      {formOpen && canCreate && (
        <form className="panel erp-record-form" onSubmit={uploadLesson}>
          <div className="panel-heading"><div><p className="eyebrow">NEW CLASS RECORDING</p><h2>Record or upload lesson video</h2></div><button type="button" className="icon-button" onClick={() => { stopCameraStream(); setFormOpen(false); }} aria-label="Close upload form"><X size={18} /></button></div>
          <div className="erp-form-grid">{module.fields.map((field) => <ErpField key={field.name} field={field} optionsOverride={resolveFieldOptions(field, buildDynamicOptions(erpContext, values) ?? dynamicOptions)} value={values[field.name]} onChange={(value) => setValues((current) => ({ ...current, [field.name]: value }))} />)}</div>
          <div className="video-capture-actions">
            <label className="button button-outline video-capture-btn">
              <Camera size={15} /> Record from phone camera
              <input type="file" accept="video/*" capture="environment" hidden onChange={(event) => selectVideoFile(event.target.files?.[0] ?? null)} />
            </label>
            <button type="button" className="button button-outline" onClick={cameraActive ? stopCameraStream : openCameraRecorder}>
              <Video size={15} /> {cameraActive ? "Close camera" : "Record in browser"}
            </button>
            <label className="button button-outline video-capture-btn">
              <Upload size={15} /> Choose video file
              <input type="file" accept="video/mp4,video/webm,video/quicktime,video/x-m4v,.mp4,.webm,.mov,.m4v" hidden onChange={(event) => selectVideoFile(event.target.files?.[0] ?? null)} />
            </label>
          </div>
          {cameraActive && (
            <div className="camera-recorder-box">
              <video ref={liveVideoRef} autoPlay muted playsInline className="camera-live-preview" />
              <div className="camera-recorder-bar">
                <span className="recording-timer">{recording ? `● Recording ${formattedTime}` : "Camera ready"}</span>
                {recording ? (
                  <button type="button" className="button button-primary" onClick={stopRecording}><Square size={14} /> Stop recording</button>
                ) : (
                  <button type="button" className="button button-primary" onClick={startRecording}><Video size={15} /> Start recording</button>
                )}
              </div>
            </div>
          )}
          {file && (
            <div className="video-selected-box">
              <div><strong>Ready to upload:</strong> <span>{file.name} · {(file.size / (1024 * 1024)).toFixed(1)} MB</span></div>
              {previewUrl && <video controls src={previewUrl} className="camera-live-preview" />}
            </div>
          )}
          <div className="record-form-actions"><button type="button" className="button button-outline" onClick={() => { stopCameraStream(); setFormOpen(false); }}>Cancel</button><button className="button button-primary" disabled={uploading}>{uploading ? "Uploading..." : "Upload recording"}</button></div>
        </form>
      )}
      <section className="recorded-video-grid">{lessons.map((lesson) => <article className="panel recorded-video-card" key={lesson.id}><video controls preload="metadata" src={`/api/lms/recorded-lessons/${lesson.id}/video`} /><div className="recorded-video-meta"><div><strong>{lesson.title}</strong><span>{lesson.grade}{lesson.section ? ` · Section ${lesson.section}` : ""} · {lesson.subject}</span><small>{lesson.teacher || "Teacher"} · {(lesson.size / (1024 * 1024)).toFixed(1)} MB</small></div><button className="row-more danger-action" disabled={!canDelete} title={!canDelete ? "View only — Delete permission required" : `Delete ${lesson.title}`} onClick={() => deleteLesson(lesson)} aria-label={`Delete ${lesson.title}`}><Trash2 size={15} /></button></div></article>)}{!lessons.length && <div className="panel recorded-empty"><span><Video size={24} /></span><strong>No recorded lessons yet</strong><p>Record a class video from your phone or computer and share it with students.</p><button className="button button-outline" disabled={!canCreate} onClick={() => canCreate && setFormOpen(true)}><Video size={14} /> Record or upload first video</button></div>}</section>
    </>
  );
}

function PublicSite({ publicSetup, onDashboard, onApply, onRole }) {
  const [mobileMenuOpen, setMobileMenuOpen] = useState(false);
  const schoolName = publicSetup?.school?.name || "School Campus";
  const schoolEmail = publicSetup?.school?.email || "admissions@school.edu";
  const schoolPhone = publicSetup?.school?.phone || "+91 11 4567 8900";
  const schoolAddress = publicSetup?.school?.address || "Campus Address";
  const schoolLogoUrl = publicSetup?.school?.logoUrl || "";
  const activeSession = publicSetup?.activeSession || "";

  return (
    <div className="public-site">
      <div className="announcement"><Sparkles size={14} /><span>{activeSession ? `Admissions open for the ${activeSession} school year` : "Admissions open — apply online"}</span><button onClick={onApply}>Enquire now <ArrowRight size={13} /></button></div>
      <header className="public-header">
        <a className="brand-link" href="#home"><Brand schoolName={publicSetup?.school?.name || ""} logoUrl={schoolLogoUrl} subtitle={schoolName ? "PUBLIC WEBSITE" : "SCHOOL PORTAL"} /></a>
        <nav className="public-nav"><a href="#about">Our school</a><a href="#learning">Learning</a><a href="#campus">Campus life</a><a href="#news">News & events</a></nav>
        <div className="public-header-actions">
          <button className="portal-link" onClick={onDashboard}>School ERP <ArrowUpRight size={14} /></button>
          <button className="portal-link" onClick={() => onRole("Student")}>Student portal <ArrowUpRight size={14} /></button>
          <button className="button button-primary public-apply" onClick={onApply}>Enquire about admission <ArrowRight size={15} /></button>
          <button className="icon-button public-menu" aria-label="Toggle menu" aria-expanded={mobileMenuOpen} onClick={() => setMobileMenuOpen((open) => !open)}><Menu size={19} /></button>
        </div>
        {mobileMenuOpen && <nav className="mobile-public-menu">
          <a href="#about" onClick={() => setMobileMenuOpen(false)}>Our school</a>
          <a href="#learning" onClick={() => setMobileMenuOpen(false)}>Learning</a>
          <a href="#campus" onClick={() => setMobileMenuOpen(false)}>Campus life</a>
          <a href="#news" onClick={() => setMobileMenuOpen(false)}>News & events</a>
          <button onClick={() => { setMobileMenuOpen(false); onDashboard(); }}>School ERP <ArrowUpRight size={14} /></button>
          <button onClick={() => { setMobileMenuOpen(false); onRole("Student"); }}>Student portal <ArrowUpRight size={14} /></button>
          <button onClick={() => { setMobileMenuOpen(false); onRole("Teacher"); }}>Teacher portal <ArrowUpRight size={14} /></button>
        </nav>}
      </header>
      <main>
        <section className="hero-section" id="home"><div className="hero-copy"><div className="hero-kicker"><span /> A SCHOOL THAT FEELS LIKE HOME</div><h1>Curious minds.<br /><em>Kind hearts.</em><br />Bright futures.</h1><p>Big ideas start with a little wonder. At {schoolName}, every child is known, encouraged, and inspired to find their own way forward.</p><div className="hero-actions"><button className="button button-primary" onClick={onApply}>Start your journey <ArrowRight size={16} /></button><a href="#about" className="discover-link">Discover our school <span><ArrowDown size={14} /></span></a></div><div className="hero-social-proof"><div className="mini-avatars"><span>R</span><span>M</span><span>A</span><span>S</span></div><div><strong>A connected learning community</strong><span>Growing brighter, together.</span></div></div></div><div className="hero-image-wrap"><img className="hero-image" src="https://images.unsplash.com/photo-1509062522246-3755977927d7?auto=format&fit=crop&w=1400&q=85" alt="Students learning together in a bright classroom" /><div className="image-shade" /><div className="hero-image-note"><span className="note-sun">✳</span><span><strong>Room to be you.</strong><small>Space to become anything.</small></span></div><div className="hero-image-caption"><span className="caption-dot" /> A place to belong</div><div className="hero-index">01 <span /> 04</div></div><div className="hero-decoration">{schoolName.slice(0, 1).toUpperCase()}</div></section>
        <div className="trust-strip"><span>Learning with purpose since 1998</span><div><strong>26</strong><small>years of<br />inspiring learners</small></div><div><strong>18:1</strong><small>student-to-teacher<br />care ratio</small></div><div><strong>94%</strong><small>families would<br />recommend us</small></div></div>
        <section className="intro-section" id="about"><div className="intro-image"><img src="https://images.unsplash.com/photo-1503676260728-1c00da094a0b?auto=format&fit=crop&w=1000&q=85" alt="A student enjoying a creative classroom activity" /><span className="image-label">Learning looks good on you <Sparkles size={13} /></span></div><div className="intro-copy"><p className="eyebrow">A LITTLE ABOUT US</p><h2>School should open doors.<br /><em>And minds.</em></h2><p>We're a close-knit school with a big-hearted approach to learning. Here, strong foundations meet hands-on discovery, and good questions matter just as much as the right answers.</p><p>From the first hello to the final school bell, we make space for every learner to feel seen, try something new, and grow into who they're becoming.</p><a className="underlined-link" href="#learning">Get to know our school <ArrowRight size={15} /></a></div></section>
        <section className="learning-section" id="learning"><div className="section-heading"><div><p className="eyebrow">MORE THAN A CLASSROOM</p><h2>Learning that goes <em>places.</em></h2></div><p>Good learning isn't one-size-fits-all. We give every student the tools and confidence to find their own way.</p></div><div className="learning-cards"><article className="learning-card card-green"><span className="learning-number">01 / THINK</span><BookOpen size={24} /><h3>Curiosity comes first.</h3><p>Strong academics, brought to life through questions, projects, and a little bit of wonder.</p><a href="#campus">Explore academics <ArrowUpRight size={14} /></a></article><article className="learning-card card-peach"><span className="learning-number">02 / BELONG</span><Users size={24} /><h3>Room for every voice.</h3><p>A kind, inclusive community where students are encouraged to show up as themselves.</p><a href="#campus">Meet our community <ArrowUpRight size={14} /></a></article><article className="learning-card card-blue"><span className="learning-number">03 / BECOME</span><Sparkles size={24} /><h3>Ready for what's next.</h3><p>Creativity, confidence, and the courage to make a positive difference in the world.</p><a href="#campus">See student life <ArrowUpRight size={14} /></a></article></div></section>
        <section className="campus-section" id="campus"><div className="campus-photo"><img src="https://images.unsplash.com/photo-1580582932707-520aed937b7b?auto=format&fit=crop&w=1400&q=85" alt="A welcoming school campus with open green spaces" /><span className="campus-stamp">COME<br />AS YOU<br />ARE <span>✳</span></span></div><div className="campus-copy"><p className="eyebrow">A PLACE TO GROW</p><h2>Good days start<br />with <em>feeling at home.</em></h2><p>Whether it's a quiet corner to read, a field to run wild on, or a friend to share lunch with, there's a place here that feels like yours.</p><a className="underlined-link" href="#news">Take a look around <ArrowRight size={15} /></a><div className="campus-quick-links"><button><span><Library size={17} /></span> Our library <ArrowUpRight size={14} /></button><button><span><Bus size={17} /></span> Getting here <ArrowUpRight size={14} /></button><button><span><CalendarDays size={17} /></span> School calendar <ArrowUpRight size={14} /></button></div></div></section>
        <section className="news-section" id="news"><div className="section-heading"><div><p className="eyebrow">HAPPENING AT {schoolName.toUpperCase()}</p><h2>Little moments.<br /><em>Big memories.</em></h2></div><a className="underlined-link" href="#news">All news & events <ArrowRight size={15} /></a></div><div className="news-grid"><article className="news-card"><img src="https://images.unsplash.com/photo-1509062522246-3755977927d7?auto=format&fit=crop&w=700&q=80" alt="Students preparing for a school event" /><div className="news-meta"><span>UPCOMING EVENT</span><time>{activeSession || "CURRENT SESSION"}</time></div><h3>Term 1 examinations begin</h3><p>A thoughtful note for families about the upcoming assessment schedule.</p><a href="#news">Read the update <ArrowRight size={14} /></a></article><article className="news-card"><img src="https://images.unsplash.com/photo-1472162072942-cd5147eb3902?auto=format&fit=crop&w=700&q=80" alt="Family and school community gathering" /><div className="news-meta"><span>SCHOOL COMMUNITY</span><time>{activeSession || "CAMPUS NEWS"}</time></div><h3>There's a seat for every family</h3><p>Join us for a warm conversation at our upcoming parent–teacher meetings.</p><a href="#news">Read the update <ArrowRight size={14} /></a></article><article className="news-card news-card-feature"><span className="feature-mark">✳</span><p className="eyebrow">A NOTE FROM OUR PRINCIPAL</p><h3>“The best thing we can give a child is the confidence to be curious.”</h3><span className="principal-sign">{schoolName} <small>Principal's Office</small></span><a href="#about">Read welcome <ArrowRight size={14} /></a></article></div></section>
        <section className="admission-cta" id="admission"><div className="cta-decoration">✳</div><p className="eyebrow">YOUR NEXT CHAPTER STARTS HERE</p><h2>Come as you are.<br /><em>Grow into anything.</em></h2><p>We'd love to show you around. Tell us a little about your family and we'll be in touch.</p><button className="button button-light" onClick={onApply}>Enquire about admission <ArrowRight size={15} /></button><span className="cta-note">No pressure. Just a friendly hello.</span></section>
      </main>
      <footer className="public-footer"><div className="footer-main"><div className="footer-about"><Brand inverse schoolName={publicSetup?.school?.name || ""} logoUrl={schoolLogoUrl} /><p>A school for curious minds and kind hearts. Come find your place at {schoolName}.</p><span className="footer-address">{schoolAddress}<br />{schoolPhone} · {schoolEmail}</span></div><div className="footer-links"><div><strong>GET TO KNOW US</strong><a href="#about">Our school</a><a href="#learning">Learning</a><a href="#campus">Campus life</a><a href="#news">News & events</a></div><div><strong>HERE TO HELP</strong><a href="#admission">Admissions</a><button onClick={() => onRole("Student")}>Student portal</button><button onClick={() => onRole("Teacher")}>Teacher portal</button><button onClick={onDashboard}>School office</button></div><div><strong>COME SAY HELLO</strong><a href={`mailto:${schoolEmail}`}>Send us a note</a><a href="#campus">Find our campus</a><button onClick={onDashboard}>Staff login <LogOut size={13} /></button></div></div></div><div className="footer-bottom"><span>© {new Date().getFullYear()} {schoolName}. Made with care.</span><span>Privacy · Accessibility · Terms</span><a href="#home">Back to top ↑</a></div></footer>
    </div>
  );
}

function TeacherCreateProfileView({ account }) {
  const [profile, setProfile] = useState(null);
  const [values, setValues] = useState({
    name: account?.displayName || "",
    fatherName: "",
    motherName: "",
    gender: "",
    address: "",
    email: "",
    idProofType: "",
    idProofNumber: "",
  });
  const [photoFile, setPhotoFile] = useState(null);
  const [idProofFile, setIdProofFile] = useState(null);
  const [loading, setLoading] = useState(true);
  const [saving, setSaving] = useState(false);
  const [error, setError] = useState("");
  const [notice, setNotice] = useState("");

  async function loadMyProfile() {
    setLoading(true);
    setError("");
    try {
      const response = await apiFetch("/api/hrms/profile");
      if (response.status === 404) {
        setProfile(null);
      } else {
        setProfile(await readApiResponse(response));
      }
    } catch (requestError) {
      setError(requestError.message);
    } finally {
      setLoading(false);
    }
  }

  useEffect(() => {
    loadMyProfile();
  }, []);

  async function submitRequest(event) {
    event.preventDefault();
    if (!values.gender || !values.idProofType || !photoFile || !idProofFile) {
      setError("Please select Gender, ID Proof, and upload both your Photo and ID Proof document.");
      return;
    }
    setSaving(true);
    setError("");
    setNotice("");
    const formData = new FormData();
    Object.entries(values).forEach(([key, value]) => formData.append(key, value ?? ""));
    formData.append("photo", photoFile);
    formData.append("idProof", idProofFile);
    try {
      const saved = await readApiResponse(await apiFetch("/api/hrms/profile", {
        method: "POST",
        body: formData,
      }));
      setProfile(saved);
      setNotice("Request submitted! Principal will verify your profile so you can mark attendance.");
    } catch (requestError) {
      setError(requestError.message);
    } finally {
      setSaving(false);
    }
  }

  return (
    <>
      {profile && (
        <div className="module-insight">
          <div className="module-insight-icon"><ShieldCheck size={18} /></div>
          <div>
            <strong>Profile status: {profile.status === "Pending" ? "Waiting for principal approval" : profile.status}</strong>
            <span>
              {profile.status === "Approved"
                ? "Your profile is verified. You can mark attendance from the mobile app."
                : profile.reviewNote || "Principal has been notified to review your submitted details."}
            </span>
          </div>
          <button type="button" onClick={loadMyProfile} aria-label="Refresh status"><RefreshCw size={15} /></button>
        </div>
      )}
      {error && <div className="module-error" role="alert">{error}</div>}
      {notice && <div className="setup-success" role="status"><Check size={15} />{notice}</div>}
      {loading ? (
        <div className="panel timetable-empty">Loading your profile…</div>
      ) : (
        <form className="panel erp-record-form" onSubmit={submitRequest}>
          <div className="panel-heading">
            <div><p className="eyebrow">TEACHER VERIFICATION</p><h2>Create profile</h2></div>
          </div>
          <TeacherProfileFormFields
            values={values}
            setValues={setValues}
            photoFile={photoFile}
            setPhotoFile={setPhotoFile}
            idProofFile={idProofFile}
            setIdProofFile={setIdProofFile}
          />
          <div className="record-form-actions">
            <button type="submit" className="button button-primary" disabled={saving || profile?.status === "Pending"}>
              {saving ? "Submitting..." : profile?.status === "Pending" ? "Waiting for approval" : "Submit request"}
            </button>
          </div>
        </form>
      )}
    </>
  );
}

function TeacherAttendanceStatusView() {
  const [fromDate, setFromDate] = useState(monthStartIsoDate);
  const [toDate, setToDate] = useState(todayIsoDate);
  const [page, setPage] = useState(1);
  const [history, setHistory] = useState({ items: [], totalCount: 0, page: 1, pageSize: 10, totalPages: 1 });
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState("");

  async function loadMyHistory(nextPage = page) {
    setLoading(true);
    setError("");
    try {
      const params = new URLSearchParams({
        fromDate,
        toDate,
        page: String(nextPage),
        pageSize: "10",
      });
      setHistory(await readApiResponse(await apiFetch(`/api/hrms/attendance/history?${params.toString()}`)));
    } catch (requestError) {
      setError(requestError.message);
    } finally {
      setLoading(false);
    }
  }

  useEffect(() => {
    loadMyHistory(page);
  }, [page]);

  function handleSearch(event) {
    event.preventDefault();
    if (page !== 1) setPage(1);
    else loadMyHistory(1);
  }

  return (
    <>
      <form className="panel rbac-filter-panel teacher-attendance-filter" onSubmit={handleSearch}>
        <label>
          From date
          <input type="date" value={fromDate} onChange={(event) => setFromDate(event.target.value)} required />
        </label>
        <label>
          To date
          <input type="date" value={toDate} onChange={(event) => setToDate(event.target.value)} required />
        </label>
        <button type="submit" className="button button-primary"><Search size={14} /> Search</button>
      </form>
      {error && <div className="module-error" role="alert">{error}</div>}
      <div className="panel table-panel">
        <div className="table-toolbar">
          <div className="table-tabs"><button className="table-tab-active">My attendance status <span>{history.totalCount}</span></button></div>
        </div>
        <div className="table-scroll">
          <table>
            <thead><tr><th>DATE</th><th>PUNCH IN</th><th>PUNCH OUT</th><th>LATE ARRIVAL</th></tr></thead>
            <tbody>
              {history.items.map((row) => (
                <tr key={row.id}>
                  <td><strong className="record-title">{row.date}</strong></td>
                  <td>{formatPunchTime(row.checkInAt)}</td>
                  <td>{row.checkOutAt ? formatPunchTime(row.checkOutAt) : "Not checked out"}</td>
                  <td>
                    {row.lateMinutes > 0
                      ? <span className="badge badge-amber"><i />{row.lateMinutes} min late</span>
                      : <span className="badge badge-green"><i />On time</span>}
                  </td>
                </tr>
              ))}
              {!loading && !history.items.length && <tr><td className="empty-row" colSpan="4">No attendance punches found in this date range.</td></tr>}
              {loading && <tr><td className="empty-row" colSpan="4">Loading your attendance…</td></tr>}
            </tbody>
          </table>
        </div>
        <div className="table-pagination">
          <span>Page <strong>{history.page}</strong> of <strong>{history.totalPages}</strong> ({history.totalCount} records)</span>
          <div className="pagination-controls">
            <button type="button" disabled={history.page <= 1} onClick={() => setPage((p) => Math.max(1, p - 1))}>Previous</button>
            <button type="button" disabled={history.page >= history.totalPages} onClick={() => setPage((p) => Math.min(history.totalPages, p + 1))}>Next</button>
          </div>
        </div>
      </div>
    </>
  );
}

function PortalPage({ role, account, publicSetup, onLogin, onLogout, onAdmin, onWebsite }) {
  const [section, setSection] = useState("Dashboard");
  if (!account || account.role !== role) {
    return (
      <ErpLoginPage
        expectedRole={role}
        publicSetup={publicSetup}
        onLogin={onLogin}
        onWebsite={onWebsite}
      />
    );
  }
  const isTeacher = role === "Teacher";
  const links = isTeacher
    ? ["Dashboard", "Create profile", "Show attendance status", "My classes", "Student attendance", "Homework", "Marks entry", "Timetable", "Leave application"]
    : ["Dashboard", "My profile", "Attendance", "Fee details", "Exam results", "Homework", "Timetable", "Notices"];
  const pageTitle = section === "Dashboard" ? "Your school day, at a glance." : section;
  const accountClass = account.grade ? `${account.grade}${account.section ? ` · Section ${account.section}` : ""}` : "Class not assigned";

  return (
    <div className="portal-shell">
      <header className="portal-header"><Brand schoolName={publicSetup?.school?.name || ""} logoUrl={publicSetup?.school?.logoUrl || ""} /><div className="portal-header-actions"><button className="portal-link" onClick={onWebsite}>Public website <ArrowUpRight size={14} /></button><button className="portal-admin-link" onClick={onAdmin}>School office <ArrowRight size={14} /></button><button className="portal-admin-link" onClick={onLogout}>Sign out <LogOut size={14} /></button></div></header>
      <div className="portal-body">
        <aside className="portal-sidebar"><p className="eyebrow">{isTeacher ? "TEACHER SPACE" : "STUDENT SPACE"}</p><div className="portal-person"><span className={`avatar ${isTeacher ? "avatar-peach" : "avatar-mint"}`}>{(account.displayName || account.username).slice(0, 2).toUpperCase()}</span><div><strong>{account.displayName}</strong><small>{accountClass}</small></div></div><nav>{links.map((link, index) => <button key={link} className={section === link ? "portal-nav-active" : ""} onClick={() => setSection(link)}>{index === 0 ? <LayoutDashboard size={16} /> : index === 1 ? <Clock3 size={16} /> : index === 2 ? <ClipboardCheck size={16} /> : index === 3 ? <MessageSquareText size={16} /> : index === 4 ? <GraduationCap size={16} /> : index === 5 ? <BookOpen size={16} /> : <CalendarDays size={16} />}{link}</button>)}</nav><div className="portal-sidebar-note"><ShieldCheck size={16} /><span>Signed in securely as {account.username}.</span></div></aside>
        <main className="portal-main"><div className="portal-main-top"><span>{isTeacher ? "TEACHER PORTAL" : "STUDENT PORTAL"} <ChevronRight size={13} /> {section}</span></div><div className="portal-content"><p className="eyebrow">{account.role.toUpperCase()} · AUTHENTICATED</p><h1>{pageTitle}</h1><p className="welcome-subtitle">{accountClass}</p>
          {isTeacher && section === "Create profile" ? (
            <TeacherCreateProfileView account={account} />
          ) : isTeacher && section === "Show attendance status" ? (
            <TeacherAttendanceStatusView />
          ) : (
            <>
              <div className="portal-welcome"><div><p className="eyebrow">WELCOME, {account.displayName.toUpperCase()}</p><h2>{isTeacher ? "Your teacher account is active." : "Your student account is active."}</h2><p>Use Show attendance status in the menu to check your punch-in, punch-out, and late minutes, or open the mobile app for camera/GPS check-in.</p></div><span className="portal-welcome-icon">{isTeacher ? <BookOpen size={27} /> : <Sparkles size={26} />}</span></div>
              <section className="panel portal-table-panel"><div className="panel-heading"><div><p className="eyebrow">SCHOOL ACCOUNT</p><h2>{section === "Dashboard" ? "Account details" : section}</h2></div></div><div className="portal-list"><div className="portal-list-row"><span className="portal-list-icon"><ShieldCheck size={16} /></span><div><strong>{account.displayName}</strong><small>{account.username}</small></div><span className="portal-row-detail">{accountClass}</span></div></div></section>
            </>
          )}
          <div className="portal-footnote"><ShieldCheck size={15} /><span>Your school account is private. If something doesn't look right, contact the school office.</span></div>
        </div></main>
      </div>
    </div>
  );
}

function AdmissionModal({ publicSetup, onClose }) {
  const [form, setForm] = useState({ parentName: "", email: "", phone: "", studentName: "", grade: "" });
  const [status, setStatus] = useState("idle");
  const [error, setError] = useState("");
  const configuredClasses = publicSetup?.classes || [];

  async function submit(event) {
    event.preventDefault();
    setStatus("sending");
    setError("");
    try {
      const response = await apiFetch("/api/admission-enquiries", {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify(form),
      });
      if (!response.ok) {
        const detail = await response.text();
        throw new Error(detail || "Your enquiry could not be submitted. Please try again.");
      }
      setStatus("sent");
    } catch (requestError) {
      setStatus("error");
      setError(requestError.message === "Failed to fetch" ? "We couldn't reach the school server. Please try again in a moment." : requestError.message);
    }
  }

  return <div className="modal-backdrop" role="presentation" onMouseDown={(event) => { if (event.target === event.currentTarget) onClose(); }}><section className="admission-modal" role="dialog" aria-modal="true" aria-labelledby="admission-title"><div className="modal-heading"><div><p className="eyebrow">WE'RE GLAD YOU'RE HERE</p><h2 id="admission-title">{status === "sent" ? "A lovely first step." : "Let's start a conversation."}</h2><p>{status === "sent" ? "Your enquiry is with our admissions team. We'll be in touch soon." : "Leave us a few details and our admissions team will get back to you."}</p></div><button className="icon-button" onClick={onClose} aria-label="Close admission form"><X size={19} /></button></div>{status === "sent" ? <div className="success-message"><span><Check size={22} /></span><strong>Enquiry sent successfully</strong><button className="button button-primary" onClick={onClose}>Done</button></div> : <form onSubmit={submit} className="admission-form"><label>Parent / guardian name<input required value={form.parentName} onChange={(event) => setForm({ ...form, parentName: event.target.value })} placeholder="Your full name" /></label><div className="form-two-col"><label>Email address<input required type="email" value={form.email} onChange={(event) => setForm({ ...form, email: event.target.value })} placeholder="you@example.com" /></label><label>Phone number<input required type="tel" value={form.phone} onChange={(event) => setForm({ ...form, phone: event.target.value })} placeholder="+91 98765 43210" /></label></div><div className="form-two-col"><label>Student's name<input required value={form.studentName} onChange={(event) => setForm({ ...form, studentName: event.target.value })} placeholder="Student's full name" /></label><label>Grade applying for{configuredClasses.length ? <select required value={form.grade} onChange={(event) => setForm({ ...form, grade: event.target.value })}><option value="">Select a class / grade</option>{configuredClasses.map((grade) => <option key={grade}>{grade}</option>)}</select> : <input required value={form.grade} onChange={(event) => setForm({ ...form, grade: event.target.value })} placeholder="Enter class / grade" />}</label></div>{status === "error" && <div className="form-error" role="alert">{error}</div>}<button className="button button-primary modal-submit" disabled={status === "sending"}>{status === "sending" ? "Sending enquiry..." : <>Send my enquiry <ArrowRight size={15} /></>}</button><span className="privacy-note">Your details stay with our admissions team. No spam, ever.</span></form>}</section></div>;
}

export default App;
