import { Button, Modal, Typography } from "antd";
import { useMediaQuery } from "react-responsive";
import { useLogin } from "../../contexts/LoginContext";

const { Text } = Typography;

const formatRemaining = (totalSeconds: number) => {
  const minutes = Math.floor(totalSeconds / 60);
  const seconds = totalSeconds % 60;
  return `${String(minutes).padStart(2, "0")}:${String(seconds).padStart(2, "0")}`;
};

export default function SessionRenewalModal() {
  const {
    sessionWarningOpen,
    sessionRemainingSeconds,
    isRenewingSession,
    renewSession,
    logout,
  } = useLogin();
  const isMobile = useMediaQuery({ maxWidth: 768 });

  return (
    <Modal
      title="Sessão prestes a expirar"
      open={sessionWarningOpen}
      centered={!isMobile}
      closable={false}
      maskClosable={false}
      keyboard={false}
      zIndex={2000}
      width={isMobile ? "calc(100vw - 24px)" : 440}
      style={isMobile ? { top: 12, maxWidth: "calc(100vw - 24px)", paddingBottom: 0 } : undefined}
      footer={[
        <Button key="logout" onClick={logout}>
          Sair
        </Button>,
        <Button
          key="renew"
          type="primary"
          loading={isRenewingSession}
          onClick={() => {
            void renewSession();
          }}
        >
          Renovar sessão
        </Button>,
      ]}
    >
      <p>
        Sua sessão vai expirar em{" "}
        <Text strong>{formatRemaining(sessionRemainingSeconds)}</Text>
        {". "}
        Renove para continuar sem perder o que está fazendo.
      </p>
    </Modal>
  );
}
