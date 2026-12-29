export const AUTH_TOKEN_KEY = "controlepessoal.token";
export const AUTH_USER_KEY = "controlepessoal.user";

const LEGACY_TOKEN_KEY = "token";
const LEGACY_USER_KEY = "user";

function decodeJwtPayload(token: string): Record<string, unknown> | null {
  try {
    const payload = token.split(".")[1];
    if (!payload) {
      return null;
    }

    const base64 = payload.replace(/-/g, "+").replace(/_/g, "/");
    const padded = base64 + "=".repeat((4 - (base64.length % 4)) % 4);
    return JSON.parse(atob(padded)) as Record<string, unknown>;
  } catch {
    return null;
  }
}

export function isControlePessoalToken(token: string): boolean {
  const payload = decodeJwtPayload(token);
  if (!payload) {
    return false;
  }

  return payload.Id != null || typeof payload.unique_name === "string";
}

function clearLegacySessionIfOwned(): void {
  const legacyToken = localStorage.getItem(LEGACY_TOKEN_KEY);
  if (legacyToken && isControlePessoalToken(legacyToken)) {
    localStorage.removeItem(LEGACY_TOKEN_KEY);
    localStorage.removeItem(LEGACY_USER_KEY);
  }
}

function migrateLegacySession(): string | null {
  const legacyToken = localStorage.getItem(LEGACY_TOKEN_KEY);
  if (!legacyToken || !isControlePessoalToken(legacyToken)) {
    return null;
  }

  localStorage.setItem(AUTH_TOKEN_KEY, legacyToken);

  const legacyUser = localStorage.getItem(LEGACY_USER_KEY);
  if (legacyUser) {
    localStorage.setItem(AUTH_USER_KEY, legacyUser);
  }

  localStorage.removeItem(LEGACY_TOKEN_KEY);
  localStorage.removeItem(LEGACY_USER_KEY);
  return legacyToken;
}

export function getStoredToken(): string | null {
  const current = localStorage.getItem(AUTH_TOKEN_KEY);
  if (current) {
    return current;
  }

  return migrateLegacySession();
}

export function getStoredUser(): string | null {
  getStoredToken();
  return localStorage.getItem(AUTH_USER_KEY);
}

export function setStoredSession(token: string, userName?: string | null): void {
  localStorage.setItem(AUTH_TOKEN_KEY, token);

  if (userName) {
    localStorage.setItem(AUTH_USER_KEY, userName);
  }

  clearLegacySessionIfOwned();
}

export function setStoredUser(userName: string): void {
  localStorage.setItem(AUTH_USER_KEY, userName);
}

export function clearStoredSession(): void {
  localStorage.removeItem(AUTH_TOKEN_KEY);
  localStorage.removeItem(AUTH_USER_KEY);
  clearLegacySessionIfOwned();
}
