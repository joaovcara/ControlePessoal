import { useState, useEffect } from "react";
import { MenuUnfoldOutlined } from "@ant-design/icons";
import { Button, Layout, Typography, ConfigProvider } from "antd";
import MenuUsuario from "./MenuUsuario/MenuUsuario";
import Sidebar from "./Sidebar/Sidebar";
import SessionRenewalModal from "../components/Modal/SessionRenewalModal";
import { Outlet } from "react-router";
import { useLogin } from "../contexts/LoginContext";
import { useMediaQuery } from 'react-responsive';
import ptBR from "antd/es/locale/pt_BR";
import { appTheme } from "../styles/theme";

const { Text } = Typography;
const { Header, Content } = Layout;

const isMobileViewport = () =>
  typeof window !== "undefined" && window.matchMedia("(max-width: 768px)").matches;

export default function AplicacaoLayout() {
  const [collapsed, setCollapsed] = useState(isMobileViewport);
  const { user } = useLogin();
  const [darkMode, setDarkMode] = useState(false);
  const isMobile = useMediaQuery({ maxWidth: 768 });
  const siderWidth = 232;

  useEffect(() => {
    const savedTheme = localStorage.getItem("theme");
    if (savedTheme) {
      setDarkMode(savedTheme === "dark");
    }
  }, []);

  useEffect(() => {
    setCollapsed(isMobile || isMobileViewport());
  }, [isMobile]);

  useEffect(() => {
    document.documentElement.setAttribute("data-theme", darkMode ? "dark" : "light");
    return () => {
      document.documentElement.removeAttribute("data-theme");
    };
  }, [darkMode]);

  const handleSetDarkMode = (mode: boolean) => {
    setDarkMode(mode);
    localStorage.setItem("theme", mode ? "dark" : "light");
  };

  const toggleDarkMode = () => {
    handleSetDarkMode(!darkMode);
  };

  return (
    <ConfigProvider
      locale={ptBR}
      theme={appTheme(darkMode)}
    >
      <Layout style={{ minHeight: "100vh" }}>
        <Layout.Sider
          width={siderWidth}
          style={{
            transition: "transform 0.3s ease",
            overflow: "hidden",
            position: isMobile ? "fixed" : "sticky",
            top: 0,
            height: "100dvh",
            zIndex: isMobile ? 30 : 2,
            transform: isMobile && collapsed ? "translateX(-100%)" : "translateX(0)",
          }}
          theme={darkMode ? "dark" : "light"}
          collapsed={isMobile ? false : collapsed}
          collapsedWidth={80}
          onCollapse={(nextCollapsed) => setCollapsed(nextCollapsed)}
        >
          <Sidebar collapsed={collapsed} setCollapsed={setCollapsed} darkMode={darkMode} />
        </Layout.Sider>
        {isMobile && !collapsed ? (
          <button
            type="button"
            className="app-sider-backdrop"
            aria-label="Fechar menu"
            onClick={() => setCollapsed(true)}
          />
        ) : null}
        <Layout
          className="app-main"
          style={{
            transition: "margin-left 0.3s ease",
            minWidth: 0,
          }}
        >
          <Header className="app-header"
            style={{
              width: "100%",
              height: "auto",
              lineHeight: "normal",
              display: "flex",
              alignItems: "center",
              justifyContent: "space-between",
              gap: 12,
            }}
          >
            <div className="app-header-start">
              {isMobile ? (
                <Button
                  className="menu-toggle"
                  type="text"
                  icon={<MenuUnfoldOutlined />}
                  onClick={() => setCollapsed(!collapsed)}
                  aria-label="Abrir menu"
                />
              ) : null}
            </div>
            <div className="app-header-end">
              <Text className="app-header-user">{user ?? "Usuário"}</Text>
              <MenuUsuario darkMode={darkMode} toggleDarkMode={toggleDarkMode} />
            </div>
          </Header>
          <Content
            style={{
              transition: "margin-left 0.3s ease",
              width: "100%",
            }}
          >
            <Outlet />
          </Content>
        </Layout>
      </Layout>
      <SessionRenewalModal />
    </ConfigProvider>
  );
}
