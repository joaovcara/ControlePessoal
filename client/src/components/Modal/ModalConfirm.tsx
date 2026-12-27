import React from "react";
import { Modal, Button } from "antd";
import { useMediaQuery } from "react-responsive";

interface ModalConfirmProps {
    title: string;
    visible: boolean;
    onConfirm: () => void;
    onCancel: () => void;
    text: string;
}

const ModalConfirm: React.FC<ModalConfirmProps> = ({
    title,
    visible,
    onConfirm,
    onCancel,
    text,
}) => {
    const isMobile = useMediaQuery({ maxWidth: 768 });

    return (
        <Modal
            title={title}
            open={visible}
            centered={!isMobile}
            onCancel={onCancel}
            width={isMobile ? "calc(100vw - 24px)" : 420}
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
                },
            }}
            footer={[
                <Button key="cancel" onClick={onCancel}>
                    Cancelar
                </Button>,
                <Button key="confirm" type="primary" onClick={onConfirm}>
                    Confirmar
                </Button>,
            ]}
        >
            <p>{text}</p>
        </Modal>
    );
};

export default ModalConfirm;
