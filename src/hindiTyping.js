// Lightweight zero-dependency Phonetic Hinglish -> Devanagari (Hindi) word transliterator
// Designed so users on a standard English keyboard can type names, addresses, notices, etc. in Hindi smoothly.

const VOWELS = [
  ["aa", "आ", "ा"],
  ["ai", "ऐ", "ै"],
  ["au", "औ", "ौ"],
  ["ee", "ई", "ी"],
  ["oo", "ऊ", "ू"],
  ["ri", "ऋ", "ृ"],
  ["a", "अ", ""],
  ["i", "इ", "ि"],
  ["u", "उ", "ु"],
  ["e", "ए", "े"],
  ["o", "ओ", "ो"],
  ["A", "आ", "ा"],
  ["I", "ई", "ी"],
  ["U", "ऊ", "ू"],
  ["E", "ऐ", "ै"],
  ["O", "औ", "ौ"],
];

const CONSONANTS = [
  ["ksh", "क्ष"],
  ["gya", "ज्ञ"],
  ["tra", "त्र"],
  ["shh", "ष"],
  ["kh", "ख"],
  ["gh", "घ"],
  ["ch", "च"],
  ["chh", "छ"],
  ["jh", "झ"],
  ["th", "थ"],
  ["dh", "ध"],
  ["Th", "ठ"],
  ["Dh", "ढ"],
  ["ph", "फ"],
  ["bh", "भ"],
  ["sh", "श"],
  ["ng", "ङ"],
  ["ny", "ञ"],
  ["k", "क"],
  ["g", "ग"],
  ["c", "च"],
  ["j", "ज"],
  ["t", "त"],
  ["d", "द"],
  ["T", "ट"],
  ["D", "ड"],
  ["n", "न"],
  ["N", "ण"],
  ["p", "प"],
  ["f", "फ"],
  ["b", "ब"],
  ["m", "म"],
  ["y", "य"],
  ["r", "र"],
  ["l", "ल"],
  ["v", "व"],
  ["w", "व"],
  ["s", "स"],
  ["S", "श"],
  ["h", "ह"],
  ["q", "क़"],
  ["z", "ज़"],
  ["x", "क्स"],
];

const COMMON_WORDS = {
  school: "स्कूल",
  vidyalay: "विद्यालय",
  vidyalaya: "विद्यालय",
  kaksha: "कक्षा",
  class: "कक्षा",
  section: "सेक्शन",
  vishay: "विषय",
  subject: "विषय",
  fees: "फीस",
  shulk: "शुल्क",
  shikshak: "शिक्षक",
  teacher: "टीचर",
  adhyapak: "अध्यापक",
  chhatra: "छात्र",
  vidyarthi: "विद्यार्थी",
  student: "स्टूडेंट",
  pradhanacharya: "प्रधानाचार्य",
  principal: "प्रिंसिपल",
  pita: "पिता",
  mata: "माता",
  naam: "नाम",
  pata: "पता",
  shahar: "शहर",
  gaon: "गाँव",
  zila: "ज़िला",
  rajya: "राज्य",
  dinank: "दिनांक",
  samay: "समय",
  avkash: "अवकाश",
  chhutti: "छुट्टी",
  ganit: "गणित",
  vigyan: "विज्ञान",
  hindi: "हिन्दी",
  angrezi: "अंग्रेज़ी",
  samajik: "सामाजिक",
  pariksha: "परीक्षा",
  upasthiti: "उपस्थिति",
  anupasthit: "अनुपस्थित",
  upasthit: "उपस्थित",
  pustak: "पुस्तक",
  pustakalay: "पुस्तकालय",
  chhatravas: "छात्रावास",
  parivahan: "परिवहन",
  rasid: "रसीद",
  bakaya: "बकाया",
  vetan: "वेतन",
  suchna: "सूचना",
  karyakram: "कार्यक्रम",
  bhawan: "भवन",
  nagar: "नगर",
  ram: "राम",
  rahul: "राहुल",
  raj: "राज",
  rajesh: "राजेश",
  ramesh: "रमेश",
  suresh: "सुरेश",
  mahesh: "महेश",
  ganesh: "गणेश",
  dinesh: "दिनेश",
  rohit: "रोहित",
  mohit: "मोहित",
  sumit: "सुमित",
  amit: "अमित",
  ankit: "अंकित",
  aman: "अमन",
  vijay: "विजय",
  ajay: "अजय",
  arjun: "अर्जुन",
  ravi: "रवि",
  kiran: "किरण",
  priya: "प्रिया",
  pooja: "पूजा",
  neha: "नेहा",
  sunita: "सुनीता",
  anita: "अनीता",
  kavita: "कविता",
  sita: "सीता",
  geeta: "गीता",
  seema: "सीमा",
  meera: "मीरा",
  deepak: "दीपक",
  vivek: "विवेक",
  vikas: "विकास",
  manish: "मनीष",
  sanjay: "संजय",
  sonu: "सोनू",
  monu: "मोनू",
  shyam: "श्याम",
  kumar: "कुमार",
  kumari: "कुमारी",
  sharma: "शर्मा",
  verma: "वर्मा",
  singh: "सिंह",
  gupta: "गुप्ता",
  yadav: "यादव",
  patel: "पटेल",
  khan: "खान",
  devi: "देवी",
};

const HALANT = "्";

function matchToken(str, pos, table) {
  for (const entry of table) {
    if (str.startsWith(entry[0], pos)) return entry;
  }
  return null;
}

export function transliterateWordToHindi(word) {
  if (!word || !/^[A-Za-z]+$/.test(word)) return word;
  const lower = word.toLowerCase();
  if (COMMON_WORDS[lower]) return COMMON_WORDS[lower];

  let out = "";
  let i = 0;
  let lastWasConsonant = false;

  while (i < word.length) {
    if (word[i] === "M" || (word[i] === "n" && i + 1 < word.length && "kgcjtdpbTD".includes(word[i + 1].toLowerCase()))) {
      // Optional nasalization before consonant
      if (lastWasConsonant) {
        out += "ं";
        lastWasConsonant = false;
        i += 1;
        continue;
      }
    }

    const cons = matchToken(word, i, CONSONANTS) || matchToken(lower, i, CONSONANTS);
    if (cons) {
      if (lastWasConsonant) out += HALANT;
      out += cons[1];
      lastWasConsonant = true;
      i += cons[0].length;
      continue;
    }

    const vowel = matchToken(word, i, VOWELS) || matchToken(lower, i, VOWELS);
    if (vowel) {
      if (lastWasConsonant) {
        out += vowel[2]; // matra (empty for inherent 'a')
      } else {
        out += vowel[1]; // independent vowel
      }
      lastWasConsonant = false;
      i += vowel[0].length;
      continue;
    }

    out += word[i];
    lastWasConsonant = false;
    i += 1;
  }

  return out;
}

export function convertTrailingAsciiWordOnSpace(value) {
  if (typeof value !== "string" || !value.endsWith(" ")) return value;
  const match = value.match(/^(.*?)([A-Za-z]+) $/);
  if (!match) return value;
  const [, prefix, word] = match;
  return `${prefix}${transliterateWordToHindi(word)} `;
}

const NON_TRANSLITERATED_FIELDS = new Set([
  "email",
  "headOfficeEmail",
  "username",
  "loginId",
  "password",
  "phone",
  "driverPhone",
  "headOfficePhone",
  "branchCode",
  "subjectCode",
  "roleCode",
  "sessionCode",
  "admissionPrefix",
  "feeReceiptPrefix",
  "studentNumber",
  "receiptNumber",
  "applicationNo",
  "isbn",
  "vehicleNo",
  "employeeCode",
  "idProofNumber",
  "websiteUrl",
  "latitude",
  "longitude",
  "roomNumber",
  "bedNumber",
]);

export function shouldEnableHindiTypingForField(fieldName = "", fieldType = "text") {
  if (["email", "password", "number", "date", "time", "url", "tel", "file", "toggle"].includes(fieldType)) {
    return false;
  }
  return !NON_TRANSLITERATED_FIELDS.has(fieldName);
}
