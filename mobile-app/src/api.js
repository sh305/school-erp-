import { Platform } from "react-native";

const localApi = Platform.OS === "android" ? "http://10.0.2.2:5001" : "http://localhost:5001";
export const API_BASE_URL = (process.env.EXPO_PUBLIC_API_URL || localApi).replace(/\/+$/, "");

let accessToken = null;

export function setApiAccessToken(token) {
  accessToken = token || null;
}

export function getApiAccessToken() {
  return accessToken;
}

export async function apiRequest(path, options = {}) {
  let response;
  const headers = { ...(options.headers || {}) };
  if (accessToken && !headers.Authorization) {
    headers.Authorization = `Bearer ${accessToken}`;
  }
  try {
    response = await fetch(`${API_BASE_URL}${path}`, { ...options, headers });
  } catch (error) {
    if (error instanceof TypeError) {
      throw new Error(`Could not connect to ${API_BASE_URL}. Start the API and set EXPO_PUBLIC_API_URL to the computer's LAN address when using a physical phone.`);
    }
    throw error;
  }

  const text = await response.text();
  let payload = {};
  if (text) {
    try {
      payload = JSON.parse(text);
    } catch {
      payload = { message: text };
    }
  }
  if (!response.ok) {
    const error = new Error(payload.detail || payload.message || payload.title || `Request failed with status ${response.status}.`);
    error.status = response.status;
    throw error;
  }
  return payload;
}
