const expo = require("./app.json").expo;
const mapsKey = process.env.EXPO_PUBLIC_GOOGLE_MAPS_API_KEY;

module.exports = {
  ...expo,
  ios: {
    ...expo.ios,
  },
  android: {
    ...expo.android,
  },
  plugins: [
    ...(expo.plugins || []),
    "expo-secure-store",
    [
      "react-native-maps",
      {
        androidGoogleMapsApiKey: mapsKey,
        iosGoogleMapsApiKey: mapsKey,
      },
    ],
    [
      "expo-camera",
      {
        cameraPermission: "Allow Greenfield Academy to take teacher profile and attendance photos.",
        microphonePermission: false,
      },
    ],
    [
      "expo-location",
      {
        locationWhenInUsePermission: "Allow Greenfield Academy to check whether a teacher is inside the school attendance boundary.",
      },
    ],
  ],
};
