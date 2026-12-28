import React from "react";
import { Layout, Typography, Image } from "antd";
import { publicAsset } from "../../utils/publicAsset";
import { useMediaQuery } from "react-responsive";
import { pageShellStyle } from "../../styles/theme";

const { Content } = Layout;
const { Title, Text } = Typography;

interface EmConstrucaoProps {
    title: string
}

const EmConstrucao: React.FC<EmConstrucaoProps> = ({
    title
}) => {
    const isMobile = useMediaQuery({ maxWidth: 768 });

    return (
        <Content
            className="page-shell"
            style={{
                ...pageShellStyle(isMobile),
                display: "flex",
                flexDirection: "column",
                alignItems: "center",
                justifyContent: "center",
            }}
        >
            <div className="page-surface" style={{ width: "100%", textAlign: "center", padding: "48px 24px" }}>
                <Image
                    src={publicAsset("assets/img/em-construcao.png")}
                    alt="Em Construção"
                    style={{ marginBottom: 20, maxWidth: 420 }}
                    preview={false}
                />
                <Title level={3}>Página {title} em Construção</Title>
                <Text type="secondary">Esta página ainda está em construção.</Text>
            </div>
        </Content>
    );
};

export default EmConstrucao;
