import * as SecureStore from "expo-secure-store";
import { Platform } from "react-native";

export type UserRole = "client" | "barber" | "admin";

export interface AuthUser {
  id: string;
  fullName: string;
  email: string;
  phone: string | null;
  role: UserRole;
}

export interface AuthSession {
  user: AuthUser;
  accessToken: string;
  refreshToken: string;
  expiresIn: number;
}

export interface ApiMessage {
  message: string;
}

export class ApiError extends Error {
  constructor(
    message: string,
    public readonly status: number,
    public readonly fieldErrors?: Record<string, string[]>,
  ) {
    super(message);
    this.name = "ApiError";
  }
}

const API_BASE_URL = (process.env.EXPO_PUBLIC_API_URL || "http://localhost:8080").replace(/\/+$/, "");
const REFRESH_TOKEN_KEY = "mybarber.refresh-token";

export function authApi<T>(
  path: string,
  options: { method?: string; body?: unknown; accessToken?: string } = {},
): Promise<T> {
  return apiRequest<T>(`auth/${path}`, { method: options.method ?? "POST", ...options });
}

export async function apiRequest<T>(
  path: string,
  options: { method?: string; body?: unknown; accessToken?: string } = {},
): Promise<T> {
  const response = await fetch(`${API_BASE_URL}/api/${path}`, {
    method: options.method ?? "GET",
    headers: {
      ...(options.body === undefined ? {} : { "Content-Type": "application/json" }),
      ...(options.accessToken ? { Authorization: `Bearer ${options.accessToken}` } : {}),
    },
    body: options.body === undefined ? undefined : JSON.stringify(options.body),
  });
  const responseText = await response.text();
  const payload: unknown = responseText ? JSON.parse(responseText) : undefined;

  if (!response.ok) {
    const problem = payload as { title?: string; detail?: string; errors?: Record<string, string[]> } | undefined;
    const validationMessage = problem?.errors
      ? Object.values(problem.errors).flat().join("\n")
      : undefined;
    throw new ApiError(
      validationMessage || problem?.title || problem?.detail || `Request failed (${response.status}).`,
      response.status,
      problem?.errors,
    );
  }

  return payload as T;
}

export const refreshTokenStorage = {
  get: async (): Promise<string | null> => {
    if (Platform.OS === "web") {
      return typeof window === "undefined"
        ? null
        : window.sessionStorage.getItem(REFRESH_TOKEN_KEY);
    }
    return SecureStore.getItemAsync(REFRESH_TOKEN_KEY);
  },
  set: async (token: string): Promise<void> => {
    if (Platform.OS === "web") {
      if (typeof window === "undefined") {
        throw new Error("Browser session storage is unavailable.");
      }
      window.sessionStorage.setItem(REFRESH_TOKEN_KEY, token);
      return;
    }
    await SecureStore.setItemAsync(REFRESH_TOKEN_KEY, token);
  },
  clear: async (): Promise<void> => {
    if (Platform.OS === "web") {
      if (typeof window === "undefined") {
        throw new Error("Browser session storage is unavailable.");
      }
      window.sessionStorage.removeItem(REFRESH_TOKEN_KEY);
      return;
    }
    await SecureStore.deleteItemAsync(REFRESH_TOKEN_KEY);
  },
};
