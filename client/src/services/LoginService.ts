import Api from "./Api";
import { endSession } from "./authSession";

/**
 * Função de login
 * @param user 
 * @param password 
 * @returns 
 */
export const Login = async (user: string, password: string) => {
  try {
    const response = await Api.post("/Login/login", {
      usuario: user,
      senha: password,
    });
    return response.data;
  } catch (error) {
    throw new Error("Erro ao fazer login: " + error);
  }
};

/**
 * Renova o token da sessão autenticada
 */
export const RefreshSession = async () => {
  const response = await Api.post("/Login/refresh");
  return response.data as { token: string; nomeUsuario: string };
};

/**
 * Função de logout
 */
export const Logout = () => {
  endSession("logout");
};

/**
 * Função para checar disponibilidade da api
 * @returns 
 */
export const CheckApi = async (): Promise<boolean> => {
  try {
    await Api.get("/Login/ping");
    return true; // API está disponível
  } catch (error) {
    console.error("A API está indisponível:", error);
    return false; // API não está disponível
  }
};