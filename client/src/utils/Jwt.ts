import { getStoredToken } from "../services/authStorage";

export function parseJwt(token: string) {
  const base64Url = token.split('.')[1];
  const base64 = base64Url.replace(/-/g, '+').replace(/_/g, '/');
  const jsonPayload = decodeURIComponent(atob(base64).split('').map(function(c) {
    return '%' + ('00' + c.charCodeAt(0).toString(16)).slice(-2);
  }).join(''));

  return JSON.parse(jsonPayload);
}

export function isTokenExpired(token: string) {
  try {
    const decodedToken = parseJwt(token);
    const currentTime = Math.floor(Date.now() / 1000);
    return decodedToken.exp < currentTime;
  } catch {
    return true;
  }
}

export function hasValidSession() {
  const token = getStoredToken();
  return !!token && !isTokenExpired(token);
}

export function getTokenExpirationMs(token: string) {
  try {
    const decodedToken = parseJwt(token);
    if (!decodedToken?.exp) {
      return null;
    }

    return decodedToken.exp * 1000;
  } catch {
    return null;
  }
}

export function getTokenRemainingMs(token?: string | null) {
  const currentToken = token ?? getStoredToken();

  if (!currentToken) {
    return 0;
  }

  const expirationMs = getTokenExpirationMs(currentToken);

  if (expirationMs == null) {
    return 0;
  }

  return Math.max(0, expirationMs - Date.now());
}