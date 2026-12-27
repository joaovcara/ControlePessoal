import { createContext, useContext, useState, ReactNode, useEffect, useCallback } from "react";
import { useNavigate } from "react-router";
import { CheckApi, Login } from "../services/LoginService";
import { AUTH_SESSION_ENDED_EVENT, clearSessionStorage, endSession } from "../services/authSession";
import { hasValidSession, isTokenExpired } from "../utils/Jwt";
import { notification } from "antd";

interface LoginContextProps {
  isLoginAutenticated: boolean;
  user: string | null;
  login: (email: string, password: string) => Promise<void>;
  logout: () => void;
  updateUserName: (nome: string) => void;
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
  const navigate = useNavigate();

  const applyLoggedOutState = useCallback(() => {
    setIsLoginAutenticated(false);
    setUser(null);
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
    const checkSession = () => {
      const token = localStorage.getItem("token");

      if (token && isTokenExpired(token)) {
        notification.warning({
          message: "Sessão expirada",
          description: "Faça login novamente para continuar.",
        });
        endSession("expired");
      }
    };

    checkSession();
    const intervalId = window.setInterval(checkSession, 30000);
    return () => window.clearInterval(intervalId);
  }, []);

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

  return (
    <LoginContext.Provider value={{ isLoginAutenticated, user, login, logout, updateUserName }}>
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
