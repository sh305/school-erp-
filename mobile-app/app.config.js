const expo = require("./app.json").expo;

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
      "expo-camera",
      {
        cameraPermission: "Allow Greenfield Academy to record lesson videos and take attendance photos.",
        microphonePermission: "Allow Greenfield Academy to record audio for lesson videos.",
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
