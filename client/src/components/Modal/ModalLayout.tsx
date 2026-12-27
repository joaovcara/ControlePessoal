import React from "react";
import { Modal } from "antd";
import { useMediaQuery } from "react-responsive";

interface ModalLayoutProps {
  open: boolean;
  onClose: () => void;
  titulo: string;
  formulario: React.ReactNode;
  width?: string | number;
}

const ModalLayout: React.FC<ModalLayoutProps> = ({
  open,
  onClose,
  titulo,
  formulario,
  width = "50%",
}) => {
  const isMobile = useMediaQuery({ maxWidth: 768 });

  return (
    <Modal
      title={titulo}
      centered={!isMobile}
      footer={null}
      open={open}
      onCancel={() => onClose()}
      width={isMobile ? "calc(100vw - 24px)" : width}
      style={isMobile ? { top: 12, maxWidth: "calc(100vw - 24px)", paddingBottom: 0 } : undefined}
      styles={{
        content: {
          display: "flex",
          flexDirection: "column",
          maxHeight: isMobile ? "calc(100dvh - 24px)" : "calc(100dvh - 48px)",
          overflow: "hidden",
        },
        body: {
          overflowX: "hidden",
          overflowY: "auto",
          WebkitOverflowScrolling: "touch",
        },
      }}
    >
      {formulario}
    </Modal>
  );
};

export default ModalLayout;
