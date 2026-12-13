import { ApiResponse } from "@/types/api";
import { useAuthStore } from "@/store/authStore";
import axios, { AxiosError, AxiosRequestConfig } from "axios";

const baseURL = process.env.NEXT_PUBLIC_API_URL || "http://localhost:5001";

const httpRequest = axios.create({
  baseURL,
  withCredentials: true,
  headers: {
    "Content-Type": "application/json",
  },
});

httpRequest.interceptors.request.use((config) => {
  if (typeof window !== "undefined") {
    try {
      const raw = localStorage.getItem("auth_storage");
      if (raw) {
        const parsed = JSON.parse(raw) as { state?: { token?: string | null } };
        const token = parsed?.state?.token;
        if (token) {
          config.headers.Authorization = `Bearer ${token}`;
        }
      }
    } catch {
      // Ignore malformed storage
    }
  }
  return config;
});

const request = async <T>(
  method: string,
  url: string,
  data?: unknown,
  config?: AxiosRequestConfig,
): Promise<ApiResponse<T>> => {
  try {
    const response = await httpRequest.request<ApiResponse<T>>({
      method,
      url,
      data,
      ...config,
    });
    return response.data;
  } catch (error) {
    const axiosError = error as AxiosError<ApiResponse<T>>;
    if (
      axiosError.response?.status === 401 &&
      typeof window !== "undefined" &&
      !url.includes("/api/auth/login")
    ) {
      useAuthStore.getState().logout();
    }
    if (axiosError.response?.data) {
      return axiosError.response.data;
    }
    return { success: false, message: "Network error" };
  }
};

export const get = <T>(
  url: string,
  config?: AxiosRequestConfig,
): Promise<ApiResponse<T>> => request<T>("GET", url, undefined, config);

export const post = <T>(
  url: string,
  data?: unknown,
  config?: AxiosRequestConfig,
): Promise<ApiResponse<T>> => request<T>("POST", url, data, config);

export const put = <T>(
  url: string,
  data?: unknown,
  config?: AxiosRequestConfig,
): Promise<ApiResponse<T>> => request<T>("PUT", url, data, config);

export const patch = <T>(
  url: string,
  data?: unknown,
  config?: AxiosRequestConfig,
): Promise<ApiResponse<T>> => request<T>("PATCH", url, data, config);

export const remove = <T>(
  url: string,
  data?: unknown,
  config?: AxiosRequestConfig,
): Promise<ApiResponse<T>> => request<T>("DELETE", url, data, config);

export default httpRequest;
