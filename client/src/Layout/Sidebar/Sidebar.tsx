import { Image, Button } from "antd";
import { MenuFoldOutlined, MenuUnfoldOutlined } from "@ant-design/icons";
import { useMediaQuery } from "react-responsive";
import MenuPrincipal from "../MenuPrincipal/MenuPrincipal";
import { publicAsset } from "../../utils/publicAsset";

interface SideMenuProps {
  collapsed: boolean;
  setCollapsed: (collapsed: boolean) => void;
  darkMode: boolean;
}

const Sidebar: React.FC<SideMenuProps> = ({ collapsed, setCollapsed, darkMode }) => {
  const isMobile = useMediaQuery({ maxWidth: 768 });
  const borderColor = darkMode ? "rgba(255, 255, 255, 0.08)" : "rgba(31, 31, 31, 0.08)";

  return (
    <div
      style={{
        display: "flex",
        flexDirection: "column",
        height: "100%",
      }}
    >
      <div
        style={{
          height: 72,
          width: "100%",
          display: "flex",
          alignItems: "center",
          justifyContent: "center",
          flexShrink: 0,
          padding: collapsed ? "8px 0 4px" : "12px 16px 4px",
        }}
      >
        {collapsed ? (
          <Image
            preview={false}
            width="50%"
            height="auto"
            src={publicAsset(darkMode ? "assets/img/logo-icon-branco.png" : "assets/img/logo-icon.png")}
          />
        ) : (
          <Image
            preview={false}
            width="50%"
            height="auto"
            src={publicAsset(darkMode ? "assets/img/logo-branco.png" : "assets/img/logo.png")}
          />
        )}
      </div>
      <div style={{ flex: 1, minHeight: 0, overflow: "auto" }}>
        <MenuPrincipal
          collapsed={collapsed}
          setCollapsed={setCollapsed}
        />
      </div>
      <div
        style={{
          flexShrink: 0,
          padding: 12,
          borderTop: `1px solid ${borderColor}`,
        }}
      >
        <Button
          type="text"
          block
          icon={collapsed ? <MenuUnfoldOutlined /> : <MenuFoldOutlined />}
          onClick={() => setCollapsed(!collapsed)}
          aria-label={collapsed ? "Expandir menu" : isMobile ? "Fechar menu" : "Recolher menu"}
          style={{
            height: 40,
            display: "flex",
            alignItems: "center",
            justifyContent: collapsed ? "center" : "flex-start",
            color: darkMode ? "#ffffff" : undefined,
          }}
        >
          {!collapsed && (isMobile ? "Fechar" : "Recolher")}
        </Button>
      </div>
    </div>
  );
};

export default Sidebar;
