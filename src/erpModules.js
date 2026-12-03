const setupDrivenFields = new Set([
  "grade",
  "section",
  "subject",
  "academicYear",
  "teacher",
  "classTeacher",
  "employeeName",
  "manager",
  "studentName",
  "branch",
  "defaultBranch",
  "allowedBranches",
  "applicableBranch",
  "department",
  "designation",
  "houseName",
  "hostelName",
  "routeName",
  "roleName",
]);

const searchableOptions = {
  status: ["Active", "Inactive", "Pending", "Approved", "Rejected", "Completed"],
  attendanceStatus: ["Present", "Absent", "Late", "Excused"],
  department: ["Administration", "Academics", "Accounts", "Library", "Transport", "Hostel", "Support Staff"],
  designation: ["Teacher", "Principal", "Coordinator", "Accountant", "Librarian", "Clerk", "Driver", "Warden"],
  role: ["Super Admin", "Branch Principal", "Accountant", "Class Teacher", "Teacher", "Librarian", "Receptionist"],
  leaveType: ["Casual leave", "Sick leave", "Earned leave", "Unpaid leave"],
  availability: ["Available", "Not available"],
  day: ["Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday", "Sunday"],
  paymentMethod: ["Cash", "UPI / Online", "Bank transfer", "Card", "Cheque"],
  audience: ["All", "Students", "Parents", "Teachers", "Staff"],
  term: ["Term 1", "Term 2", "Final Term"],
  difficulty: ["Easy", "Medium", "Hard"],
  board: ["CBSE", "ICSE", "State Board", "IB", "Cambridge"],
  subjectType: ["Theory", "Practical", "Theory + Practical"],
  subjectCategory: ["Core", "Optional / Activity"],
  applicableStream: ["All", "Science (PCM)", "Science (PCB)", "Commerce", "Arts"],
  systemLanguage: ["English", "Hindi"],
  timeZone: ["(UTC+05:30) Asia/Kolkata", "(UTC+00:00) UTC"],
  dateFormat: ["DD-MM-YYYY", "DD/MM/YYYY", "YYYY-MM-DD"],
  currency: ["INR (₹)", "USD ($)"],
  attendanceMode: ["Daily once (Morning)", "Period-wise"],
  weeklyOffDays: ["Sunday", "2nd Saturday", "4th Saturday", "Saturday"],
  holidayType: ["Public holiday", "Festival", "School event", "Vacation"],
  dataScope: ["All Branches", "Assigned Branch Only", "Assigned Class Only"],
  accessMode: ["All Branches", "Single Branch Only", "Selected Branches"],
  eventType: ["User Login", "Role / Permission Change", "Branch Mapping", "Record Update"],
  hostelType: ["Boys", "Girls", "Staff / Guest"],
  mealType: ["Breakfast", "Lunch", "Evening Snacks", "Dinner", "All Meals"],
  questionType: ["MCQ", "Short Answer", "Long Answer"],
};

const field = (name, label, type = "text", required = false, extra = {}) => {
  const isSetupDriven = setupDrivenFields.has(name);
  const options = extra.options ?? searchableOptions[name] ?? (
    label.toLowerCase().includes("attendance status") ? searchableOptions.attendanceStatus : undefined
  );
  return {
    name,
    label,
    type: type === "toggle" || type === "file" || type === "textarea" ? type : (options || isSetupDriven) ? "autocomplete" : type,
    required,
    ...(isSetupDriven ? { setupDriven: true } : {}),
    ...(options ? { options } : isSetupDriven ? { options: [] } : {}),
    ...extra,
  };
};

const item = (id, label, icon, fields) => ({ id, label, icon, fields });
const section = (label, icon, children) => ({ label, icon, children });

export const erpNavigation = [
  {
    label: "OVERVIEW",
    items: [item("dashboard", "Dashboard", "dashboard", [])],
  },
  {
    label: "ADMISSIONS & STUDENTS",
    items: [
      section("Admissions", "admissions", [
        item("enquiry-inbox", "Admission enquiries", "inbox", [
          field("parentName", "Parent / guardian name", "text", true),
          field("studentName", "Student name", "text", true),
          field("phone", "Phone number", "tel", true),
          field("email", "Email", "email"),
          field("grade", "Class applying for"),
          field("branch", "Branch / campus"),
          field("status", "Status"),
        ]),
        item("applications", "Applications & enrollment", "application", [
          field("applicationNumber", "Application no.", "text", true),
          field("studentName", "Student name", "text", true),
          field("grade", "Class applying for"),
          field("interviewDate", "Interaction / test date", "date"),
          field("branch", "Branch / campus"),
          field("status", "Status"),
        ]),
      ]),
      section("Students", "students", [
        item("student-directory", "Student directory", "students", [
          field("studentNumber", "Admission / ID no.", "text", true),
          field("fullName", "Student full name", "text", true),
          field("grade", "Class / grade", "text", true),
          field("section", "Section"),
          field("guardian", "Parent / guardian name"),
          field("phone", "Parent phone", "tel"),
          field("branch", "Branch / campus"),
          field("status", "Status"),
        ]),
        item("guardians-contacts", "Parents & guardians", "contacts", [
          field("studentName", "Student name", "text", true),
          field("guardianName", "Parent / guardian name", "text", true),
          field("relationship", "Relationship"),
          field("phone", "Phone number", "tel", true),
          field("email", "Email", "email"),
        ]),
        item("transfers-alumni", "Transfers & TC", "transfer", [
          field("studentName", "Student name", "text", true),
          field("grade", "Last class"),
          field("leavingDate", "Leaving date", "date"),
          field("destination", "New school / reason"),
          field("branch", "Branch / campus"),
          field("status", "Status"),
        ]),
      ]),
    ],
  },
  {
    label: "LEARNING MANAGEMENT",
    items: [
      section("Classes & timetable", "classes", [
        item("classes-sections", "Classes & sections", "classes", [
          field("grade", "Class / grade", "text", true),
          field("section", "Section", "text", true),
          field("classTeacher", "Class teacher"),
          field("room", "Room no."),
          field("academicYear", "Academic year"),
        ]),
        item("subjects", "Subjects", "subjects", [
          field("subjectCode", "Subject code", "text", true),
          field("subjectName", "Subject name", "text", true),
          field("grade", "Class / grade"),
          field("teacher", "Default teacher"),
          field("status", "Status"),
        ]),
        item("teacher-subject-mapping", "Teacher-subject mapping", "staff", [
          field("teacher", "Teacher", "text", true),
          field("subject", "Subject", "text", true),
          field("grade", "Class / grade", "text", true),
          field("section", "Section", "text", true),
          field("periodsPerWeek", "Periods per week", "number", true),
          field("academicYear", "Academic year", "text", true),
        ]),
        item("teacher-availability", "Teacher availability", "staff", [
          field("teacher", "Teacher", "text", true),
          field("day", "Day"),
          field("period", "Period"),
          field("availability", "Availability"),
          field("academicYear", "Academic year"),
        ]),
        item("timetable", "Class timetable", "timetable", [
          field("grade", "Class / grade", "text", true),
          field("section", "Section"),
          field("day", "Day"),
          field("period", "Period"),
          field("subject", "Subject"),
          field("teacher", "Teacher"),
        ]),
        item("auto-timetable-generation", "Auto timetable builder", "timetable", [
          field("academicYear", "Academic year"),
          field("grade", "Class / grade", "text", true),
          field("section", "Section"),
          field("periodsPerDay", "Periods per day", "number"),
          field("schoolDays", "School days"),
          field("status", "Status"),
        ]),
      ]),
      section("Lessons, videos & homework", "lessonPlans", [
        item("recorded-lessons", "Recorded lessons (Video)", "video", [
          field("title", "Lesson title", "text", true),
          field("grade", "Class / grade", "text", true),
          field("section", "Section", "text", true),
          field("subject", "Subject", "text", true),
          field("teacher", "Teacher"),
          field("description", "Description", "textarea"),
        ]),
        item("study-materials", "Notes & study materials", "materials", [
          field("title", "Title", "text", true),
          field("grade", "Class / grade", "text", true),
          field("section", "Section"),
          field("subject", "Subject", "text", true),
          field("teacher", "Teacher"),
          field("validUntil", "Available until", "date"),
        ]),
        item("homework-assignments", "Homework & assignments", "homework", [
          field("title", "Assignment title", "text", true),
          field("grade", "Class / grade", "text", true),
          field("section", "Section"),
          field("subject", "Subject", "text", true),
          field("dueDate", "Due date", "date"),
          field("status", "Status"),
        ]),
        item("question-bank", "Question bank & quizzes", "questionBank", [
          field("title", "Topic / question", "text", true),
          field("subject", "Subject", "text", true),
          field("grade", "Class / grade"),
          field("questionType", "Question type"),
          field("difficulty", "Difficulty"),
          field("status", "Status"),
        ]),
        item("lesson-plans", "Lesson plans & diary", "lessonPlans", [
          field("title", "Topic / lesson plan", "text", true),
          field("grade", "Class / grade", "text", true),
          field("section", "Section"),
          field("subject", "Subject"),
          field("teacher", "Teacher"),
          field("date", "Date", "date"),
        ]),
      ]),
      section("Attendance & exams", "exams", [
        item("student-attendance", "Student attendance", "attendance", [
          field("date", "Date", "date", true),
          field("grade", "Class / grade", "text", true),
          field("section", "Section"),
          field("studentName", "Student name", "text", true),
          field("status", "Attendance status"),
        ]),
        item("examinations", "Exam schedules", "exams", [
          field("examName", "Exam name", "text", true),
          field("grade", "Class / grade"),
          field("startDate", "Start date", "date"),
          field("endDate", "End date", "date"),
          field("status", "Status"),
        ]),
        item("exam-results", "Marks & report cards", "results", [
          field("studentName", "Student name", "text", true),
          field("examName", "Exam name"),
          field("term", "Term"),
          field("grade", "Class / grade"),
          field("subject", "Subject"),
          field("marks", "Marks", "number"),
          field("overallGrade", "Grade / result"),
        ]),
      ]),
    ],
  },
  {
    label: "HR & PAYROLL",
    items: [
      section("Staff & attendance", "people", [
        item("employees", "Staff & teachers", "employees", [
          field("fullName", "Name", "text", true),
          field("fatherName", "Father name", "text", true),
          field("motherName", "Mother name", "text", true),
          field("gender", "Gender"),
          field("address", "Address", "textarea"),
          field("email", "Email ID", "email", true),
          field("idProofType", "Select ID proof"),
          field("idProofNumber", "ID proof number"),
          field("branch", "Branch / campus"),
          field("status", "Verification status"),
        ]),
        item("hrms-verify-teachers", "Verify teachers", "badge", [
          field("name", "Teacher name", "text", true),
          field("email", "Email ID", "email"),
          field("idProofType", "ID proof type"),
          field("idProofNumber", "ID proof number"),
          field("status", "Status"),
        ]),
        item("departments-designations", "Departments & roles", "organization", [
          field("name", "Name", "text", true),
          field("type", "Department or designation"),
          field("manager", "Head / manager"),
          field("status", "Status"),
        ]),
        item("staff-attendance-register", "Staff attendance", "attendance", [
          field("date", "Date", "date", true),
          field("employeeName", "Staff name", "text", true),
          field("checkIn", "Check-in time"),
          field("checkOut", "Check-out time"),
          field("status", "Attendance status"),
        ]),
        item("hrms-attendance-history", "Staff attendance history", "reports", [
          field("employeeName", "Employee"),
          field("fromDate", "From date", "date"),
          field("toDate", "To date", "date"),
        ]),
        item("hrms-geofence", "Attendance geofence (Map)", "attendance", [
          field("branchCode", "Branch / school"),
          field("latitude", "Latitude", "number", true),
          field("longitude", "Longitude", "number", true),
          field("radiusMeters", "Radius (metres)", "number", true),
        ]),
        item("leave-requests", "Leave requests & balances", "leave", [
          field("employeeName", "Staff name", "text", true),
          field("leaveType", "Leave type"),
          field("fromDate", "From", "date"),
          field("toDate", "To", "date"),
          field("remaining", "Remaining balance", "number"),
          field("status", "Approval status"),
        ]),
        item("holidays-shifts", "Staff holidays & shifts", "calendar", [
          field("name", "Holiday / shift name", "text", true),
          field("date", "Date", "date"),
          field("startTime", "Shift start"),
          field("endTime", "Shift end"),
          field("status", "Status"),
        ]),
      ]),
      section("Payroll", "payroll", [
        item("salary-structures", "Salary structures", "salary", [
          field("name", "Structure name", "text", true),
          field("designation", "Designation"),
          field("basicSalary", "Basic salary", "number", true),
          field("allowance", "Allowances", "number"),
          field("deduction", "Deductions", "number"),
          field("status", "Status"),
        ]),
        item("payroll-processing", "Monthly payroll & payslips", "payslips", [
          field("period", "Month / pay period", "text", true),
          field("employeeName", "Staff name", "text", true),
          field("grossPay", "Gross pay", "number"),
          field("deductions", "Deductions", "number"),
          field("netPay", "Net pay", "number"),
          field("paymentDate", "Payment date", "date"),
          field("status", "Status"),
        ]),
      ]),
    ],
  },
  {
    label: "FINANCE",
    items: [
      section("Fees & billing", "fees", [
        item("fee-structures", "Fee plans", "fees", [
          field("name", "Fee plan name", "text", true),
          field("grade", "Class / grade", "text", true),
          field("amount", "Amount", "number", true),
          field("dueDate", "Due date", "date"),
          field("academicYear", "Academic year"),
          field("branch", "Branch / campus"),
        ]),
        item("fee-collection", "Fee collection & receipts", "payments", [
          field("studentName", "Student name", "text", true),
          field("studentId", "Admission / ID no."),
          field("grade", "Class / grade"),
          field("amount", "Amount paid", "number", true),
          field("paymentDate", "Payment date", "date"),
          field("paymentMethod", "Payment method"),
          field("status", "Status"),
        ]),
        item("dues-reminders", "Pending dues", "dues", [
          field("studentName", "Student name", "text", true),
          field("studentId", "Admission / ID no."),
          field("amountDue", "Amount due", "number", true),
          field("dueDate", "Due date", "date"),
          field("status", "Status"),
        ]),
        item("scholarships", "Scholarships & concessions", "scholarships", [
          field("studentName", "Student name", "text", true),
          field("program", "Concession / scholarship"),
          field("amount", "Discount amount", "number"),
          field("academicYear", "Academic year"),
          field("status", "Status"),
        ]),
      ]),
      section("School expenses", "accounts", [
        item("expenses", "Expenses & purchases", "expenses", [
          field("description", "Expense description", "text", true),
          field("category", "Category"),
          field("amount", "Amount", "number", true),
          field("date", "Date", "date"),
          field("vendor", "Paid to / vendor"),
          field("status", "Status"),
        ]),
      ]),
    ],
  },
  {
    label: "SCHOOL OPERATIONS",
    items: [
      section("Transport", "transport", [
        item("transport-vehicles", "Vehicles & drivers", "vehicles", [
          field("vehicleNumber", "Bus / vehicle no.", "text", true),
          field("vehicleType", "Vehicle type"),
          field("driver", "Driver name"),
          field("phone", "Driver phone", "tel"),
          field("capacity", "Seat capacity", "number"),
          field("status", "Status"),
        ]),
        item("transport-routes", "Routes & stops", "routes", [
          field("routeName", "Route name", "text", true),
          field("vehicle", "Assigned vehicle"),
          field("driver", "Driver"),
          field("stops", "Stops list"),
          field("status", "Status"),
        ]),
        item("transport-student-allocation", "Student transport", "students", [
          field("studentId", "Student ID", "text", true),
          field("studentName", "Student name", "text", true),
          field("grade", "Class / grade"),
          field("routeName", "Route name", "text", true),
          field("pickupPoint", "Pickup stop"),
          field("status", "Status"),
        ]),
        item("transport-trip-log", "Daily trip log", "calendar", [
          field("tripDate", "Trip date", "date", true),
          field("routeName", "Route name", "text", true),
          field("vehicleNumber", "Vehicle no."),
          field("departureTime", "Departure time"),
          field("arrivalTime", "Arrival time"),
          field("status", "Status"),
        ]),
      ]),
      section("Library", "library", [
        item("library-catalogue", "Books & e-books", "library", [
          field("title", "Book / resource title", "text", true),
          field("author", "Author"),
          field("category", "Category"),
          field("isbn", "ISBN / code"),
          field("copies", "Available copies", "number"),
          field("status", "Status"),
        ]),
        item("library-members", "Library members", "users", [
          field("memberId", "Member ID", "text", true),
          field("fullName", "Member name", "text", true),
          field("memberType", "Student or staff"),
          field("grade", "Class / grade"),
          field("phone", "Phone", "tel"),
          field("status", "Status"),
        ]),
        item("library-issue", "Issue & return books", "circulation", [
          field("bookTitle", "Book title", "text", true),
          field("accessNumber", "Book code / accession no."),
          field("borrower", "Student / staff name", "text", true),
          field("issuedOn", "Issued on", "date"),
          field("dueDate", "Due date", "date"),
          field("returnedOn", "Returned on", "date"),
          field("status", "Status"),
        ]),
        item("library-policies", "Rules & overdue fines", "menu", [
          field("policyName", "Rule / fine name", "text", true),
          field("memberType", "Member type"),
          field("maxBooks", "Max books allowed", "number"),
          field("loanDays", "Loan days", "number"),
          field("dailyRate", "Late fine per day", "number"),
          field("status", "Status"),
        ]),
        item("library-reports", "Issued & overdue list", "reports", [
          field("bookTitle", "Book title", "text", true),
          field("borrower", "Member name"),
          field("dueDate", "Due date", "date"),
          field("fineAmount", "Fine amount", "number"),
          field("status", "Status"),
        ]),
      ]),
      item("inventory-assets", "Inventory & assets", "inventory", [
        field("itemName", "Item name", "text", true),
        field("category", "Category"),
        field("quantity", "Quantity", "number"),
        field("location", "Location / room"),
        field("status", "Status"),
      ]),
      item("visitor-management", "Visitors & gate log", "visitors", [
        field("visitorName", "Visitor name", "text", true),
        field("phone", "Phone", "tel"),
        field("purpose", "Purpose"),
        field("personToVisit", "Whom to meet"),
        field("checkIn", "Check-in time"),
        field("checkOut", "Check-out time"),
      ]),
    ],
  },
  {
    label: "COMMUNICATION",
    items: [
      item("notices", "Notices & announcements", "notices", [
        field("title", "Notice title", "text", true),
        field("audience", "Send to"),
        field("publishDate", "Publish date", "date"),
        field("expiryDate", "Valid until", "date"),
        field("status", "Status"),
      ]),
      item("events-calendar", "Events calendar", "calendar", [
        field("title", "Event name", "text", true),
        field("date", "Event date", "date"),
        field("location", "Venue"),
        field("audience", "Audience"),
        field("status", "Status"),
      ]),
      item("parent-messages", "Parent–teacher messages", "messages", [
        field("studentName", "Student name", "text", true),
        field("parentName", "Parent / guardian"),
        field("subject", "Subject"),
        field("message", "Message", "textarea"),
        field("status", "Status"),
      ]),
    ],
  },
  {
    label: "REPORTS & ADMIN",
    items: [
      item("reports", "Reports & analytics", "reports", [
        field("reportName", "Report name", "text", true),
        field("category", "Category"),
        field("period", "Period"),
        field("generatedBy", "Generated by"),
        field("status", "Status"),
      ]),
      section("Administration", "admin", [
        item("user-accounts", "Staff user accounts", "users", [
          field("fullName", "Staff full name", "text", true),
          field("username", "Login username", "text", true),
          field("email", "Email", "email"),
          field("mobile", "Phone number", "tel"),
          field("role", "Primary role", "text", true),
          field("defaultBranch", "Home branch"),
          field("status", "Account status"),
        ]),
        item("roles-permissions", "Roles", "roles", [
          field("roleName", "Role name", "text", true),
          field("roleCode", "Role code", "text", true),
          field("dataScope", "Visibility scope"),
          field("description", "Role description", "textarea"),
          field("status", "Status"),
          field("isSystemRole", "System role (locked)", "toggle"),
        ]),
        item("role-menu-permissions", "Menu permissions", "roles", [
          field("userId", "User ID"),
          field("username", "Username"),
          field("userDisplayName", "User display name"),
          field("userRole", "User role"),
          field("roleCode", "Role code"),
          field("roleName", "Role name"),
          field("permissionKey", "Permission key"),
          field("menuId", "Menu ID"),
          field("moduleId", "Module ID"),
          field("menuName", "Menu name", "text", true),
          field("moduleName", "Module"),
          field("canView", "View"),
          field("canCreate", "Create"),
          field("canEdit", "Edit"),
          field("canDelete", "Delete"),
          field("canExport", "Export"),
          field("canApprove", "Approve"),
        ]),
        item("user-branch-access", "Branch access", "organization", [
          field("userName", "Staff user", "text", true),
          field("accessMode", "Branch access mode"),
          field("allowedBranches", "Allowed branches", "text", false, { multiple: true }),
          field("canViewConsolidated", "Allow all-branch summary", "toggle"),
          field("allowStudentTransfer", "Allow inter-branch student transfer", "toggle"),
        ]),
        item("security-audit-logs", "Login & audit logs", "audit", [
          field("timestamp", "Timestamp"),
          field("userName", "User"),
          field("eventType", "Action / event"),
          field("branchIp", "Branch / IP"),
          field("status", "Status"),
          field("details", "Details"),
        ]),
      ]),
    ],
  },
];

export const erpModuleCards = [
  { id: "setup", label: "School Setup", description: "School profile, branches, academic year & classes", icon: "settings", group: "Start Here" },
  { id: "admissions", label: "Admissions & Students", description: "Enquiries, student directory, parents & transfers", icon: "admissions", group: "Daily School" },
  { id: "finance", label: "Fees & Accounts", description: "Fee plans, fee receipts, dues & school expenses", icon: "fees", group: "Daily School" },
  { id: "lms", label: "Academics & LMS", description: "Timetable, video lessons, homework, attendance & exams", icon: "lms", group: "Daily School" },
  { id: "hrms", label: "Staff & Payroll", description: "Teachers & staff, attendance, leave & salary", icon: "people", group: "Staff" },
  { id: "communication", label: "Notices & Events", description: "School notices, calendar & parent messages", icon: "notices", group: "Daily School" },
  { id: "transport", label: "Transport", description: "Buses, routes, drivers & student pickup", icon: "transport", optional: true, group: "Campus Add-ons" },
  { id: "library", label: "Library", description: "Books, members, issue/return & overdue list", icon: "library", optional: true, group: "Campus Add-ons" },
  { id: "hostel", label: "Hostel", description: "Hostels, rooms, allotment, roll call & mess", icon: "hostel", optional: true, group: "Campus Add-ons" },
  { id: "user-management", label: "Users & Branch Access", description: "Staff logins, roles, permissions & branch access", icon: "users", group: "Admin" },
];

const moduleGroup = (label) => erpNavigation.find((group) => group.label === label);
const dashboardGroup = moduleGroup("OVERVIEW");

const setupNavigation = [{
  label: "SCHOOL SETUP",
  items: [
    section("1. School & branches", "organization", [
      item("setup-organization-profile", "School profile", "organization", [
        field("trustName", "School / organization name", "text", true),
        field("registrationNumber", "Registration / trust no."),
        field("headOfficeEmail", "School email", "email", true),
        field("headOfficePhone", "Contact phone", "tel"),
        field("headOfficeAddress", "School address", "textarea"),
        field("organizationLogo", "School logo (PNG/JPG)", "file"),
        field("websiteUrl", "Website URL", "url"),
      ]),
      item("setup-branch-master", "Branches / campuses", "organization", [
        field("branchName", "Branch / campus name", "text", true),
        field("branchCode", "Branch code (e.g. MAIN-01)", "text", true),
        field("board", "Education board"),
        field("affiliationNumber", "Affiliation / UDISE no."),
        field("principalName", "Branch principal name"),
        field("branchAddress", "Branch address & city"),
        field("branchStatus", "Active branch", "toggle"),
      ]),
    ]),
    section("2. Academic year & classes", "academicYears", [
      item("setup-academic-session", "Academic year", "academicYears", [
        field("sessionTitle", "Academic year (e.g. 2025-26)", "text", true),
        field("sessionCode", "Short code (e.g. AY25-26)", "text", true),
        field("sessionStartDate", "Start date", "date", true),
        field("sessionEndDate", "End date", "date", true),
        field("activeSession", "Set as current active year", "toggle"),
      ]),
      item("setup-classes-sections", "Classes & sections", "classes", [
        field("className", "Class / grade name", "text", true),
        field("promotionOrder", "Order number (1, 2, 3...)", "number", true),
        field("sections", "Sections (e.g. A, B, C)"),
        field("sectionCapacity", "Max students per section", "number"),
        field("branch", "Branch / campus"),
      ]),
      item("setup-subjects-streams", "Subjects", "subjects", [
        field("subjectName", "Subject name", "text", true),
        field("subjectCode", "Subject code", "text", true),
        field("subjectType", "Subject type"),
        field("subjectCategory", "Category"),
        field("applicableStream", "Stream (for 11th–12th)"),
        field("includeInGpa", "Include in report card", "toggle"),
      ]),
    ]),
    section("3. Holidays & defaults", "settings", [
      item("setup-working-days", "Holidays & school calendar", "calendar", [
        field("holidayName", "Holiday / event name", "text", true),
        field("applicableBranch", "Branch / campus"),
        field("holidayFrom", "From date", "date", true),
        field("holidayTo", "To date", "date"),
        field("holidayType", "Holiday type"),
      ]),
      item("setup-system-preferences", "School defaults & prefixes", "settings", [
        field("systemLanguage", "Language"),
        field("currency", "Currency"),
        field("dateFormat", "Date format"),
        field("attendanceMode", "Attendance mode"),
        field("weeklyOffDays", "Weekly off days", "text", false, { multiple: true }),
        field("admissionPrefix", "Admission no. prefix (e.g. ADM-)"),
        field("feeReceiptPrefix", "Fee receipt prefix (e.g. REC-)"),
      ]),
    ]),
  ],
}];

function filterItems(items, predicate) {
  return items.flatMap((entry) => {
    if (entry.children) {
      const children = filterItems(entry.children, predicate);
      return children.length ? [{ ...entry, children }] : [];
    }
    if (entry.items) {
      const nestedItems = filterItems(entry.items, predicate);
      return nestedItems.length ? [{ ...entry, items: nestedItems }] : [];
    }
    return predicate(entry) ? [entry] : [];
  });
}

const hostelNavigation = [{
  label: "HOSTEL MANAGEMENT",
  items: [
    section("Setup & rooms", "hostel", [
      item("hostel-house-master", "Hostels & wardens", "hostel", [
        field("houseName", "Hostel / house name", "text", true),
        field("hostelType", "Hostel type"),
        field("warden", "Warden name"),
        field("capacity", "Total beds", "number"),
        field("branch", "Branch / campus"),
        field("status", "Status"),
      ]),
      item("hostel-room-master", "Rooms & beds", "hostel", [
        field("roomNumber", "Room number", "text", true),
        field("houseName", "Hostel / house", "text", true),
        field("floor", "Floor"),
        field("capacity", "Bed capacity", "number"),
        field("status", "Status"),
      ]),
    ]),
    section("Students & daily care", "students", [
      item("hostel-allotment", "Student room allotment", "hostel", [
        field("studentId", "Student ID", "text", true),
        field("studentName", "Student name", "text", true),
        field("houseName", "Hostel / house", "text", true),
        field("roomNumber", "Room number", "text", true),
        field("bedNumber", "Bed no."),
        field("allotmentDate", "Allotment date", "date"),
        field("status", "Status"),
      ]),
      item("hostel-roll-call", "Daily roll call & leave", "attendance", [
        field("date", "Date", "date", true),
        field("hostelName", "Hostel / house"),
        field("studentName", "Student name", "text", true),
        field("attendanceStatus", "Attendance status"),
        field("remarks", "Leave / outpass note"),
      ]),
      item("hostel-mess", "Mess, visitors & notices", "people", [
        field("planName", "Meal plan / notice title", "text", true),
        field("hostelName", "Hostel / house"),
        field("mealType", "Meal / entry type"),
        field("effectiveFrom", "Date", "date"),
        field("status", "Status"),
      ]),
    ]),
  ],
}];

export function getErpNavigation(moduleId) {
  if (moduleId === "setup") return [dashboardGroup, ...setupNavigation];
  if (moduleId === "admissions") return [dashboardGroup, moduleGroup("ADMISSIONS & STUDENTS")];
  if (moduleId === "finance") return [dashboardGroup, moduleGroup("FINANCE")];
  if (moduleId === "communication") return [dashboardGroup, moduleGroup("COMMUNICATION")];
  if (moduleId === "user-management") {
    const userGroup = moduleGroup("REPORTS & ADMIN");
    const administration = userGroup.items.find((entry) => entry.label === "Administration");
    return [
      dashboardGroup,
      {
        label: "USERS & ROLES",
        items: filterItems(administration.children, (entry) => ["user-accounts", "roles-permissions", "role-menu-permissions"].includes(entry.id)),
      },
      {
        label: "BRANCH ACCESS & AUDIT",
        items: filterItems(administration.children, (entry) => ["user-branch-access", "security-audit-logs"].includes(entry.id)),
      },
    ];
  }
  if (moduleId === "lms") return [dashboardGroup, moduleGroup("LEARNING MANAGEMENT")];
  if (moduleId === "hrms") return [dashboardGroup, moduleGroup("HR & PAYROLL")];
  if (moduleId === "hostel") return [dashboardGroup, ...hostelNavigation];
  const operations = moduleGroup("SCHOOL OPERATIONS");
  const targetIds = moduleId === "library"
    ? ["library-catalogue", "library-members", "library-issue", "library-policies", "library-reports"]
    : ["transport-vehicles", "transport-routes", "transport-student-allocation", "transport-trip-log"];
  return [
    dashboardGroup,
    {
      label: moduleId === "library" ? "LIBRARY" : "TRANSPORT",
      items: filterItems(operations.items, (entry) => targetIds.includes(entry.id)),
    },
  ];
}

function flatten(items, result = []) {
  for (const entry of items) {
    if (entry.id && entry.id !== "dashboard") result.push(entry);
    if (entry.items) flatten(entry.items, result);
    if (entry.children) flatten(entry.children, result);
  }
  return result;
}

export const erpModules = [
  ...flatten(erpNavigation.flatMap((group) => group.items)),
  ...flatten(setupNavigation.flatMap((group) => group.items)),
  ...flatten(hostelNavigation.flatMap((group) => group.items)),
];
export const erpModuleByLabel = Object.fromEntries(erpModules.map((module) => [module.label, module]));

export function getRbacModuleMenus() {
  const groups = [
    ...erpNavigation,
    ...setupNavigation,
    ...hostelNavigation,
  ];
  return groups
    .map((group) => {
      const id = group.label.toLowerCase().replace(/[^a-z0-9]+/g, "-");
      return {
        id,
        label: group.label,
        items: flatten(group.items)
          .map((entry) => ({ id: `${id}:${entry.id}`, menuId: entry.id, label: entry.label })),
      };
    })
    .filter((group) => group.items.length > 0);
}
