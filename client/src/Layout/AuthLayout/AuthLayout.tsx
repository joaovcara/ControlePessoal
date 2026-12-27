import React from "react";
import { Col, Row, Typography, Image, Space, theme } from "antd";
import { publicAsset } from "../../utils/publicAsset";

const { Title, Text } = Typography;

interface AuthLayoutProps {
    title: string;
    description: string;
    children: React.ReactNode;
}

const AuthLayout: React.FC<AuthLayoutProps> = ({ title, description, children }) => {
    const {
        token: { colorTextBase },
    } = theme.useToken();

    return (
        <Row className="auth-shell">
            <Col
                className="auth-hero"
                xs={0}
                sm={0}
                md={12}
                style={{
                    height: "100vh",
                    justifyContent: "center",
                    alignItems: "center",
                    padding: "0 56px",
                    position: "relative",
                }}
            >
                <div
                    style={{
                        height: "100vh",
                        display: "flex",
                        flexDirection: "column",
                        justifyContent: "space-between",
                        alignItems: "center",
                    }}
                >
                    <Title style={{ textAlign: "center", color: "#FFF", marginTop: "10%", fontWeight: 400 }} level={3}>
                        Chegou a hora de organizar suas <span style={{ fontWeight: 400 }}>FINANÇAS!</span>
                    </Title>

                    <Image
                        preview={false}
                        width="62%"
                        height="auto"
                        src={publicAsset("assets/img/img-home.png")}
                        style={{ maxWidth: "560px" }}
                    />

                    <Text style={{ color: "rgba(255,255,255,0.82)", textAlign: "center", marginBottom: 28 }}>
                        &copy; {new Date().getFullYear()} Controle Pessoal. Todos os direitos reservados.
                    </Text>
                </div>
            </Col>
            <Col
                className="auth-panel"
                xs={24}
                sm={24}
                md={12}
                style={{
                    display: "flex",
                    justifyContent: "center",
                    alignItems: "center",
                    padding: "32px 24px",
                    minHeight: "100vh",
                }}
            >
                <Space
                    className="auth-form-card"
                    direction="vertical"
                    size={20}
                    style={{
                        width: "100%",
                        maxWidth: 400,
                    }}
                >
                    <div
                        style={{
                            display: "flex",
                            alignItems: "center",
                            justifyContent: "center",
                            flexDirection: "column",
                            width: "100%",
                        }}
                    >
                        <Image
                            preview={false}
                            style={{
                                maxWidth: "56%",
                                display: "block",
                                margin: "0 auto 8px",
                            }}
                            src={publicAsset("assets/img/logo.png?v=2")}
                        />
                        <Title style={{ color: colorTextBase, textAlign: "center", marginBottom: 4, fontWeight: 400 }} level={3}>
                            {title}
                        </Title>
                        <Text type="secondary" style={{ textAlign: "center" }}>
                            {description}
                        </Text>
                    </div>

                    {children}
                </Space>
            </Col>
        </Row>
    );
};

export default AuthLayout;
