import axios from "axios";
import { notification } from "antd";
import { endSession } from "./authSession";
import { getStoredToken } from "./authStorage";
import { isTokenExpired } from "../utils/Jwt";

const apiUrl = import.meta.env.VITE_API_URL;

const publicEndpoints = [
  "/Login/login",
  "/Login/ping",
  "/Usuario/create",
  "/Usuario/requestPasswordReset",
  "/Usuario/resetPassword",
];

const isPublicRequest = (url?: string) => {
  if (!url) {
    return false;
  }

  return publicEndpoints.some((endpoint) => url.includes(endpoint));
};

const Api = axios.create({
  baseURL: apiUrl,
  headers: { "Content-Type": "application/json" },
});

Api.interceptors.request.use(
  (config) => {
    if (isPublicRequest(config.url)) {
      return config;
    }

    const token = getStoredToken();

    if (token) {
      if (isTokenExpired(token)) {
        notification.warning({
          message: "Sessão expirada",
          description: "Faça login novamente para continuar.",
        });
        endSession("expired");

        return Promise.reject(new axios.Cancel("Sessão Expirada"));
      }

      config.headers.Authorization = `Bearer ${token}`;
    }

    return config;
  },
  (error) => Promise.reject(error)
);

Api.interceptors.response.use(
  (response) => response,
  (error) => {
    if (axios.isCancel(error)) {
      return Promise.reject(error);
    }

    if (error.response) {
      const { status } = error.response;
      const requestUrl = error.config?.url as string | undefined;

      if (status === 401 && !isPublicRequest(requestUrl)) {
        endSession("unauthorized");
        return Promise.reject(new Error("Não Autorizado"));
      }

      if (status >= 500) {
        return Promise.reject(new Error("API Indisponível"));
      }
    }

    return Promise.reject(error);
  }
);

export default Api;
