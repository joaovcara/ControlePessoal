import { Menu, MenuProps } from "antd";
import { useNavigate } from "react-router";
import { menuItems } from "./MenuItem";
import { useMediaQuery } from 'react-responsive';

interface MenuPrincipalProps {
  collapsed: boolean;
  setCollapsed: (collapsed: boolean) => void;
}

const MenuPrincipal: React.FC<MenuPrincipalProps> = ({ collapsed, setCollapsed }) => {
  const navigate = useNavigate();
  const isMobile = useMediaQuery({ maxWidth: 768 });

  const handleMenuClick: MenuProps["onClick"] = (e) => {
    navigate(e.key);
    if (isMobile) {
      setCollapsed(true); 
    }
  };

  return (
    <Menu
      mode="inline"
      inlineCollapsed={collapsed}
      items={menuItems}
      onClick={handleMenuClick}
      style={{ 
        height: "100%",
        borderInlineEnd: "none",
        padding: "8px 0 12px",
        background: "transparent",
      }}
    />
  );
};

export default MenuPrincipal;
