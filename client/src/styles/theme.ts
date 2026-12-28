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
  lightPage: "#f7f6f8",
  lightCard: "#ffffff",
  lightBorder: "rgba(31, 31, 31, 0.08)",
  lightMuted: "#7a7380",
  darkPage: "#141414",
  darkCard: "#1f1f1f",
  darkBorder: "rgba(255, 255, 255, 0.08)",
} as const;

export const appTheme = (darkMode: boolean): ThemeConfig => ({
  token: {
    colorPrimary: colors.primary,
    colorInfo: colors.primary,
    colorBgBase: darkMode ? surfaces.darkCard : surfaces.lightCard,
    colorTextBase: darkMode ? colors.white : colors.text,
    colorBorder: darkMode ? surfaces.darkBorder : surfaces.lightBorder,
    colorBorderSecondary: darkMode ? surfaces.darkBorder : surfaces.lightBorder,
    borderRadius: 8,
    fontFamily: "Inter, system-ui, Avenir, Helvetica, Arial, sans-serif",
    fontWeightStrong: 400,
    lineWidth: 1,
    controlHeight: 34,
    boxShadow: "none",
    boxShadowSecondary: "none",
    boxShadowTertiary: "none",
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
      itemBorderRadius: 6,
      itemMarginInline: 12,
      itemHeight: 40,
      iconSize: 15,
      itemSelectedBg: "transparent",
      itemSelectedColor: darkMode ? colors.white : colors.primary,
      itemHoverBg: darkMode ? "rgba(255, 255, 255, 0.04)" : "rgba(98, 29, 126, 0.04)",
      itemColor: darkMode ? "rgba(255,255,255,0.78)" : "#5c5660",
    },
    Card: {
      borderRadiusLG: 10,
    },
    Button: {
      primaryShadow: "none",
      defaultShadow: "none",
      fontWeight: 300,
      contentFontSize: 13,
    },
    Table: {
      headerBg: "transparent",
      headerColor: darkMode ? "rgba(255,255,255,0.72)" : surfaces.lightMuted,
      headerSplitColor: "transparent",
      borderColor: darkMode ? surfaces.darkBorder : surfaces.lightBorder,
      cellPaddingBlock: 12,
      cellPaddingInline: 12,
    },
    Typography: {
      fontWeightStrong: 400,
      titleMarginBottom: 0,
    },
    Modal: {
      boxShadow: "none",
    },
  },
});

export const authTheme: ThemeConfig = {
  token: {
    colorPrimary: colors.primary,
    colorInfo: colors.primary,
    colorBgContainer: "transparent",
    colorBorder: "rgba(98, 29, 126, 0.52)",
    borderRadius: 8,
    fontFamily: "Inter, system-ui, Avenir, Helvetica, Arial, sans-serif",
    fontWeightStrong: 400,
    boxShadow: "none",
    boxShadowSecondary: "none",
  },
  components: {
    Input: {
      colorBgContainer: "transparent",
      activeBg: "transparent",
      hoverBg: "transparent",
      addonBg: "transparent",
    },
  },
};

export const pageGutter = (isMobile: boolean) => (isMobile ? 16 : 36);

export const pageShellStyle = (isMobile: boolean): CSSProperties => ({
  margin: isMobile ? "12px 16px 28px" : "16px 28px 40px",
  padding: 0,
  minHeight: 280,
});

export const surfaceCardStyle = (darkMode = false): CSSProperties => ({
  background: darkMode ? surfaces.darkCard : surfaces.lightCard,
  border: `1px solid ${darkMode ? surfaces.darkBorder : surfaces.lightBorder}`,
  boxShadow: "none",
  borderRadius: 10,
});

export const metricCardStyle = (color: string): CSSProperties =>
  ({ "--metric-color": color }) as CSSProperties;
