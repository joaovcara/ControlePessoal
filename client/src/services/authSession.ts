import { clearStoredSession } from "./authStorage";

export const AUTH_SESSION_ENDED_EVENT = "controlepessoal:session-ended";

export type SessionEndReason = "logout" | "expired" | "unauthorized";

let sessionEnding = false;

export const clearSessionStorage = () => {
  clearStoredSession();
};

export const endSession = (reason: SessionEndReason = "logout") => {
  if (sessionEnding) {
    return;
  }

  sessionEnding = true;
  clearSessionStorage();
  window.dispatchEvent(
    new CustomEvent(AUTH_SESSION_ENDED_EVENT, { detail: { reason } })
  );

  window.setTimeout(() => {
    sessionEnding = false;
  }, 500);
};
