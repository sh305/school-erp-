import { getErpNavigation } from "../../src/erpModules.js";

const menuGroup = (label, items) => ({ label, items });
const field = (name, label, type = "text", required = false, extra = {}) => ({
  name,
  label,
  type,
  required,
  ...extra,
});
const page = (id, label, fields = [], icon = "school") => ({ id, label, icon, fields });

function flatten(entries, result = []) {
  for (const entry of entries) {
    if (entry.id && entry.id !== "dashboard") result.push(entry);
    flatten(entry.items || entry.children || [], result);
  }
  return result;
}

function indexedItems(moduleId) {
  return new Map(
    flatten(getErpNavigation(moduleId).flatMap((group) => group.items || []))
      .map((entry) => [entry.id, entry]),
  );
}

function pick(items, id) {
  const entry = items.get(id);
  if (!entry) throw new Error(`Mobile menu item "${id}" is missing from the shared ERP configuration.`);
  return entry;
}

export function getMobileNavigation(moduleId) {
  if (moduleId === "setup") {
    return [
      menuGroup("School basics", [
        page("setup-organization-profile", "School profile", [
          field("trustName", "School / trust name", "text", true),
          field("headOfficeEmail", "School email", "email", true),
          field("headOfficePhone", "Contact phone", "tel"),
          field("headOfficeAddress", "School address", "multiline"),
          field("websiteUrl", "Website"),
        ]),
        page("setup-branch-master", "Campus details", [
          field("branchName", "Campus name", "text", true),
          field("branchCode", "Campus code", "text", true),
          field("board", "Education board"),
          field("principalName", "Principal"),
          field("branchAddress", "Campus address", "multiline"),
        ]),
      ]),
      menuGroup("Academics", [
        page("setup-academic-session", "Academic year", [
          field("sessionTitle", "Academic year (e.g. 2025-26)", "text", true),
          field("sessionStartDate", "Start date", "date", true),
          field("sessionEndDate", "End date", "date", true),
          field("activeSession", "Current academic year", "toggle"),
        ]),
        page("setup-classes-sections", "Classes & sections", [
          field("className", "Class / grade", "text", true),
          field("sections", "Sections (e.g. A, B, C)"),
          field("sectionCapacity", "Students per section", "number"),
          field("classTeacher", "Class teacher"),
        ]),
        page("setup-subjects-streams", "Subjects", [
          field("subjectName", "Subject name", "text", true),
          field("subjectCode", "Subject code"),
          field("grade", "Class / grade"),
          field("subjectType", "Subject type"),
        ]),
      ]),
      menuGroup("Calendar & preferences", [
        page("setup-working-days", "School days & holidays", [
          field("title", "Schedule / holiday name", "text", true),
          field("weeklyOffDays", "Weekly off days", "text", false, { multiple: true, options: ["Sunday", "Saturday", "Sunday and Saturday"] }),
          field("holidayFrom", "Holiday starts", "date"),
          field("holidayTo", "Holiday ends", "date"),
          field("holidayType", "Holiday type"),
        ]),
      ]),
    ];
  }

  if (moduleId === "user-management") {
    const items = indexedItems(moduleId);
    return [
      menuGroup("People & roles", [
        page("user-accounts", "User accounts", [
          field("fullName", "Staff name", "text", true),
          field("username", "Login name / email", "text", true),
          field("email", "Email address", "email"),
          field("mobile", "Contact number", "tel"),
          field("role", "School role", "text", true, { options: ["Principal", "Teacher", "Office staff", "Librarian", "Accountant"] }),
          field("defaultBranch", "Campus"),
          field("status", "Account status", "text", false, { options: ["Active", "Inactive", "Pending"] }),
        ]),
        page("roles-permissions", "Role list", [
          field("roleName", "Role name", "text", true),
          field("roleCode", "Role code", "text", true),
          field("dataScope", "Access scope", "text", false, { options: ["All school", "Selected campus", "Assigned class"] }),
          field("description", "What this role can do", "multiline"),
        ]),
        { ...pick(items, "role-menu-permissions"), label: "Module access" },
      ]),
      menuGroup("School access", [
        page("user-branch-access", "Campus access", [
          field("userName", "Staff name", "text", true),
          field("accessMode", "Campus access", "text", false, { options: ["All campuses", "One campus", "Selected campuses"] }),
          field("allowedBranches", "Allowed campuses", "text", false, { multiple: true, options: ["Main campus", "North campus", "South campus"] }),
        ]),
        pick(items, "security-audit-logs"),
      ]),
    ];
  }

  if (moduleId === "lms") {
    const items = indexedItems(moduleId);
    return [
      menuGroup("Classes", [
        pick(items, "classes-sections"),
        pick(items, "subjects"),
        pick(items, "timetable"),
        pick(items, "auto-timetable-generation"),
      ]),
      menuGroup("Teaching & learning", [
        pick(items, "recorded-lessons"),
        page("lms-notes", "Class notes & materials", [
          field("title", "Notes title", "text", true),
          field("grade", "Class / grade", "text", true),
          field("section", "Section"),
          field("subject", "Subject", "text", true),
          field("content", "Notes / instructions", "multiline", true),
          field("availableUntil", "Available until", "date"),
        ], "notes"),
        page("lms-homework", "Homework & assignments", [
          field("title", "Assignment title", "text", true),
          field("grade", "Class / grade", "text", true),
          field("section", "Section"),
          field("subject", "Subject", "text", true),
          field("dueDate", "Due date", "date", true),
          field("instructions", "Instructions", "multiline", true),
        ], "homework"),
        page("lms-papers", "Papers & worksheets", [
          field("title", "Paper / worksheet title", "text", true),
          field("grade", "Class / grade", "text", true),
          field("subject", "Subject", "text", true),
          field("availableOn", "Available from", "date"),
          field("instructions", "Instructions", "multiline"),
          field("paperContent", "Questions / paper content", "multiline", true),
        ], "paper"),
        page("lms-quizzes", "MCQs & quizzes", [
          field("title", "Quiz title", "text", true),
          field("grade", "Class / grade", "text", true),
          field("subject", "Subject", "text", true),
          field("question", "Question", "multiline", true),
          field("optionA", "Option A", "text", true),
          field("optionB", "Option B", "text", true),
          field("optionC", "Option C"),
          field("optionD", "Option D"),
          field("correctOption", "Correct option", "text", true, { options: ["A", "B", "C", "D"] }),
        ], "quiz"),
      ]),
      menuGroup("Class support", [
        pick(items, "student-attendance"),
        page("lms-student-doubts", "Student doubts", [], "messages"),
      ]),
    ];
  }

  if (moduleId === "hrms") {
    return [
      menuGroup("Attendance", [
        page("hrms-geofence", "School geofence", [], "map"),
        page("hrms-attendance-policy", "Late-arrival rule", [], "clock"),
        page("hrms-attendance-report", "Staff attendance history", [], "report"),
      ]),
      menuGroup("Teacher & payroll", [
        page("hrms-staff-create", "Staff & teachers", [], "people"),
        page("hrms-profile-approvals", "Verify teachers", [], "profile"),
        page("hrms-leave-approvals", "Leave requests", [], "leave"),
        page("hrms-payroll", "Monthly salary summary", [], "salary"),
        page("hrms-notifications", "School notifications", [], "notice"),
      ]),
    ];
  }

  return getErpNavigation(moduleId).filter((group) => group.label !== "OVERVIEW");
}

export function getMobilePage(moduleId, pageId) {
  const entries = getMobileNavigation(moduleId).flatMap((group) => group.items || []);
  return flatten(entries).find((entry) => entry.id === pageId) || null;
}

export const hrmsDemoFields = {
  teacherName: field("teacherName", "Teacher name", "text", true),
  leaveType: field("leaveType", "Leave type", "text", true, {
    options: ["Casual leave", "Sick leave", "Annual leave", "Unpaid leave"],
  }),
};

export const lmsStudentCollections = [
  { id: "lms-notes", label: "Notes & materials" },
  { id: "lms-homework", label: "Homework" },
  { id: "lms-papers", label: "Papers & worksheets" },
  { id: "lms-quizzes", label: "MCQs & quizzes" },
];
