import type { CSSProperties } from "react";
import type { ThemeConfig } from "antd";

/** Existing product palette. Restyle keeps these values and uses them with less visual weight. */
export const colors = {
  primary: "#621d7e",
  navy: "#00192a",
  income: "#4CAF50",
  expense: "#F44336",
  balance: "#2196F3",
  warning: "#FAAD14",
  wallet: "#46100e",
  text: "#1F1F1F",
  white: "#FFFFFF",
} as const;

export const surfaces = {
  lightPage: "#f6f4f8",
  lightCard: "#ffffff",
  lightBorder: "#e8e1ec",
  lightMuted: "#6f6774",
  darkPage: "#141414",
  darkCard: "#1f1f1f",
  darkBorder: "#303030",
} as const;

export const appTheme = (darkMode: boolean): ThemeConfig => ({
  token: {
    colorPrimary: colors.primary,
    colorInfo: colors.primary,
    colorBgBase: darkMode ? surfaces.darkCard : surfaces.lightCard,
    colorTextBase: darkMode ? colors.white : colors.text,
    colorBorder: darkMode ? surfaces.darkBorder : surfaces.lightBorder,
    borderRadius: 10,
    fontFamily: "Inter, system-ui, Avenir, Helvetica, Arial, sans-serif",
  },
  components: {
    Tooltip: {
      colorBgSpotlight: colors.primary,
    },
    Layout: {
      headerBg: "transparent",
      bodyBg: darkMode ? surfaces.darkPage : surfaces.lightPage,
      siderBg: darkMode ? surfaces.darkCard : surfaces.lightCard,
    },
    Menu: {
      itemBorderRadius: 10,
      itemMarginInline: 10,
      itemSelectedBg: darkMode ? "rgba(98, 29, 126, 0.32)" : "rgba(98, 29, 126, 0.08)",
      itemSelectedColor: darkMode ? colors.white : colors.primary,
      itemHoverBg: darkMode ? "rgba(255, 255, 255, 0.06)" : "rgba(98, 29, 126, 0.05)",
    },
    Card: {
      borderRadiusLG: 14,
    },
    Button: {
      primaryShadow: "none",
      defaultShadow: "none",
    },
    Table: {
      headerBg: darkMode ? "#262626" : "#faf8fb",
      headerColor: darkMode ? colors.white : colors.primary,
      borderColor: darkMode ? surfaces.darkBorder : surfaces.lightBorder,
    },
  },
});

export const authTheme: ThemeConfig = {
  token: {
    colorPrimary: colors.primary,
    colorInfo: colors.primary,
    colorBorder: surfaces.lightBorder,
    borderRadius: 10,
  },
};

export const pageGutter = (isMobile: boolean) => (isMobile ? 12 : 28);

export const pageShellStyle = (isMobile: boolean): CSSProperties => ({
  margin: isMobile ? "8px 12px 24px" : "8px 28px 32px",
  padding: 0,
  minHeight: 280,
});

export const surfaceCardStyle = (darkMode = false): CSSProperties => ({
  background: darkMode ? surfaces.darkCard : surfaces.lightCard,
  border: `1px solid ${darkMode ? surfaces.darkBorder : surfaces.lightBorder}`,
  boxShadow: "none",
  borderRadius: 14,
});

export const metricCardStyle = (color: string): CSSProperties =>
  ({ "--metric-color": color }) as CSSProperties;
