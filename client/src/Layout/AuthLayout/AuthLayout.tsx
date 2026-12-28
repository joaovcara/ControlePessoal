import React from "react";
import { Image, Typography } from "antd";
import { publicAsset } from "../../utils/publicAsset";

const { Title, Text } = Typography;

interface AuthLayoutProps {
    title: string;
    description: string;
    children: React.ReactNode;
}

const AuthLayout: React.FC<AuthLayoutProps> = ({ title, description, children }) => {
    return (
        <div className="auth-shell">
            <div className="auth-panel">
                <div className="auth-form-card">
                    <div className="auth-brand">
                        <Image
                            preview={false}
                            src={publicAsset("assets/img/logo.png?v=2")}
                            alt="Controle Pessoal"
                        />
                        <Title className="auth-title" level={3}>
                            {title}
                        </Title>
                        <Text className="auth-description">
                            {description}
                        </Text>
                    </div>
                    {children}
                </div>
            </div>
            <Text className="auth-copy">
                &copy; {new Date().getFullYear()} Controle Pessoal. Todos os direitos reservados.
            </Text>
        </div>
    );
};

export default AuthLayout;
