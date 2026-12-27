import { createContext, useContext, useState, ReactNode, useEffect, useCallback, useRef } from "react";
import { useNavigate } from "react-router";
import { CheckApi, Login, RefreshSession } from "../services/LoginService";
import { AUTH_SESSION_ENDED_EVENT, clearSessionStorage, endSession } from "../services/authSession";
import { getTokenRemainingMs, hasValidSession, isTokenExpired } from "../utils/Jwt";
import { notification } from "antd";

const SESSION_WARNING_MS = 2 * 60 * 1000;

interface LoginContextProps {
  isLoginAutenticated: boolean;
  user: string | null;
  login: (email: string, password: string) => Promise<void>;
  logout: () => void;
  updateUserName: (nome: string) => void;
  sessionWarningOpen: boolean;
  sessionRemainingSeconds: number;
  isRenewingSession: boolean;
  renewSession: () => Promise<void>;
}

const LoginContext = createContext<LoginContextProps | undefined>(undefined);

const getInitialAuthState = () => {
  const token = localStorage.getItem("token");

  if (token && isTokenExpired(token)) {
    clearSessionStorage();
    return false;
  }

  return hasValidSession();
};

export const LoginProvider = ({ children }: { children: ReactNode }) => {
  const [isLoginAutenticated, setIsLoginAutenticated] = useState<boolean>(getInitialAuthState);
  const [user, setUser] = useState<string | null>(
    hasValidSession() ? localStorage.getItem("user") : null
  );
  const [sessionWarningOpen, setSessionWarningOpen] = useState(false);
  const [sessionRemainingSeconds, setSessionRemainingSeconds] = useState(0);
  const [isRenewingSession, setIsRenewingSession] = useState(false);
  const sessionExpiredHandled = useRef(false);
  const navigate = useNavigate();

  const applyLoggedOutState = useCallback(() => {
    setIsLoginAutenticated(false);
    setUser(null);
    setSessionWarningOpen(false);
    setSessionRemainingSeconds(0);
    setIsRenewingSession(false);
    navigate("/login", { replace: true });
  }, [navigate]);

  useEffect(() => {
    const handleSessionEnded = () => {
      applyLoggedOutState();
    };

    window.addEventListener(AUTH_SESSION_ENDED_EVENT, handleSessionEnded);
    return () => {
      window.removeEventListener(AUTH_SESSION_ENDED_EVENT, handleSessionEnded);
    };
  }, [applyLoggedOutState]);

  useEffect(() => {
    if (!isLoginAutenticated) {
      setSessionWarningOpen(false);
      setSessionRemainingSeconds(0);
      sessionExpiredHandled.current = false;
      return;
    }

    sessionExpiredHandled.current = false;

    const checkSession = () => {
      const token = localStorage.getItem("token");
      const remainingMs = getTokenRemainingMs(token);

      if (!token || isTokenExpired(token) || remainingMs <= 0) {
        if (sessionExpiredHandled.current) {
          return;
        }

        sessionExpiredHandled.current = true;
        notification.warning({
          message: "Sessão expirada",
          description: "Faça login novamente para continuar.",
        });
        endSession("expired");
        return;
      }

      setSessionRemainingSeconds(Math.ceil(remainingMs / 1000));
      setSessionWarningOpen(remainingMs <= SESSION_WARNING_MS);
    };

    checkSession();
    const intervalId = window.setInterval(checkSession, 1000);
    const handleVisibilityChange = () => {
      if (document.visibilityState === "visible") {
        checkSession();
      }
    };

    document.addEventListener("visibilitychange", handleVisibilityChange);
    return () => {
      window.clearInterval(intervalId);
      document.removeEventListener("visibilitychange", handleVisibilityChange);
    };
  }, [isLoginAutenticated]);

  const login = async (user: string, password: string) => {
    const isApiAvailable = await CheckApi();

    if (!isApiAvailable) {
      notification.error({
        message: "Erro",
        description: "A API está indisponível. Por favor, tente novamente mais tarde.",
      });
      return;
    }

    try {
      const { token, nomeUsuario } = await Login(user, password);
      localStorage.setItem("token", token);
      localStorage.setItem("user", nomeUsuario);
      setIsLoginAutenticated(true);
      setUser(nomeUsuario);
      setSessionWarningOpen(false);
      navigate("/dashboard");
    } catch (error) {
      console.error("Erro ao fazer login:", error);
      notification.error({
        message: "Erro",
        description: "Credenciais inválidas!",
      });
    }
  };

  const logout = () => {
    endSession("logout");
  };

  const updateUserName = (nome: string) => {
    localStorage.setItem("user", nome);
    setUser(nome);
  };

  const renewSession = async () => {
    setIsRenewingSession(true);

    try {
      const { token, nomeUsuario } = await RefreshSession();
      localStorage.setItem("token", token);

      if (nomeUsuario) {
        localStorage.setItem("user", nomeUsuario);
        setUser(nomeUsuario);
      }

      setSessionWarningOpen(false);
      setSessionRemainingSeconds(Math.ceil(getTokenRemainingMs(token) / 1000));
      notification.success({
        message: "Sessão renovada",
        description: "Você pode continuar de onde parou.",
      });
    } catch (error) {
      console.error("Erro ao renovar sessão:", error);

      if (hasValidSession()) {
        notification.error({
          message: "Não foi possível renovar",
          description: "Tente novamente em instantes.",
        });
      }
    } finally {
      setIsRenewingSession(false);
    }
  };

  return (
    <LoginContext.Provider
      value={{
        isLoginAutenticated,
        user,
        login,
        logout,
        updateUserName,
        sessionWarningOpen,
        sessionRemainingSeconds,
        isRenewingSession,
        renewSession,
      }}
    >
      {children}
    </LoginContext.Provider>
  );
};

// eslint-disable-next-line react-refresh/only-export-components
export const useLogin = () => {
  const context = useContext(LoginContext);
  if (!context) {
    throw new Error("useLogin deve ser usado dentro de um LoginProvider");
  }
  return context;
};
