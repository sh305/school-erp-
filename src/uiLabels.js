export const UI_LABELS = {
  chooseModuleTitle: {
    English: "Choose a module to get started.",
    Hindi: "शुरू करने के लिए कोई मॉड्यूल चुनें।",
  },
  chooseModuleSub: {
    English: "Simple, step-by-step modules designed for single or multi-branch schools.",
    Hindi: "स्कूल के सभी काम (एडमिशन, फीस, अटेंडेंस, टाइमटेबल) एक ही आसान जगह पर।",
  },
  quickStartTitle: {
    English: "Quick start guide",
    Hindi: "त्वरित शुरुआत गाइड (Quick Start)",
  },
  quickStartSub: {
    English: "Follow these 4 steps once to set up any new school or branch.",
    Hindi: "नया स्कूल सेट करने के लिए यह 4 आसान स्टेप्स पूरा करें।",
  },
  viewOnlyBannerTitle: {
    English: "View-only access active",
    Hindi: "केवल देखने की अनुमति (View-Only Mode)",
  },
  viewOnlyBannerBody: {
    English: "You can search, view, and review records here. Add, Edit, Save, and Delete buttons are locked by your administrator.",
    Hindi: "आप यहाँ रिकॉर्ड देख और सर्च कर सकते हैं। नया जोड़ने, बदलने या डिलीट करने के बटन एडमिन द्वारा लॉक हैं।",
  },
  wizardTitle: {
    English: "Welcome! Let's set up your school in 4 easy steps",
    Hindi: "स्वागत है! आइए 4 आसान स्टेप्स में आपका स्कूल सेट करें",
  },
  wizardSub: {
    English: "Complete this once — all classes, sections, academic years, fees, and timetables will automatically work from these details.",
    Hindi: "इसे एक बार पूरा करें — इसके बाद क्लास, सेक्शन, सेशन, फीस और टाइमटेबल अपने-आप यहाँ से लोड होंगे।",
  },
  roleQuickHeading: {
    English: "Quick shortcuts for your role",
    Hindi: "आपके रोल के लिए त्वरित शॉर्टकट",
  },
};

export function uiText(lang, key) {
  const entry = UI_LABELS[key];
  if (!entry) return key;
  return lang === "Hindi" ? entry.Hindi : entry.English;
}
