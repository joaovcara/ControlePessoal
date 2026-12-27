import React, { useCallback, useEffect, useState } from "react";
import {
  Button,
  Card,
  Col,
  Form,
  Input,
  Layout,
  Row,
  Spin,
  Typography,
  notification,
} from "antd";
import { LockOutlined, MailOutlined, UserOutlined } from "@ant-design/icons";
import { useMediaQuery } from "react-responsive";
import { useLoading } from "../../contexts/PaginaContext";
import { useLogin } from "../../contexts/LoginContext";
import { ChangePassword, GetMe, UpdateMe } from "../../services/UsuarioService";
import { ChangePasswordType, PerfilUpdateType, UsuarioPerfilType } from "../../Types/UsuarioType";
import { formatDate } from "../../utils/FormatDate";
import { pageShellStyle } from "../../styles/theme";

const { Content } = Layout;
const { Title, Text } = Typography;

const Perfil: React.FC = () => {
  const [perfilForm] = Form.useForm<PerfilUpdateType>();
  const [senhaForm] = Form.useForm<ChangePasswordType>();
  const { setLoading, isLoading } = useLoading();
  const { updateUserName } = useLogin();
  const isMobile = useMediaQuery({ maxWidth: 768 });
  const [perfil, setPerfil] = useState<UsuarioPerfilType | null>(null);
  const [savingPerfil, setSavingPerfil] = useState(false);
  const [savingSenha, setSavingSenha] = useState(false);

  const fetchPerfil = useCallback(async () => {
    setLoading(true);
    try {
      const data = await GetMe();
      setPerfil(data);
      perfilForm.setFieldsValue({
        nome: data.nome,
        usuario: data.usuario,
        email: data.email,
      });
    } catch (error) {
      notification.error({
        message: "Erro",
        description: error instanceof Error ? error.message : "Erro ao carregar o perfil.",
      });
    } finally {
      setLoading(false);
    }
  }, [perfilForm, setLoading]);

  useEffect(() => {
    fetchPerfil();
  }, [fetchPerfil]);

  const handleSavePerfil = async (values: PerfilUpdateType) => {
    setSavingPerfil(true);
    try {
      await UpdateMe(values);
      updateUserName(values.nome);
      notification.success({
        message: "Sucesso",
        description: "Perfil atualizado com sucesso.",
      });
      await fetchPerfil();
    } catch (error) {
      notification.error({
        message: "Erro",
        description: error instanceof Error ? error.message : "Erro ao atualizar o perfil.",
      });
    } finally {
      setSavingPerfil(false);
    }
  };

  const handleChangePassword = async (values: ChangePasswordType) => {
    setSavingSenha(true);
    try {
      await ChangePassword(values);
      senhaForm.resetFields();
      notification.success({
        message: "Sucesso",
        description: "Senha alterada com sucesso.",
      });
    } catch (error) {
      notification.error({
        message: "Erro",
        description: error instanceof Error ? error.message : "Erro ao alterar a senha.",
      });
    } finally {
      setSavingSenha(false);
    }
  };

  if (isLoading && !perfil) {
    return (
      <div
        style={{
          display: "flex",
          justifyContent: "center",
          alignItems: "center",
          width: "100%",
          height: "calc(100vh - 160px)",
        }}
      >
        <Spin size="large" />
      </div>
    );
  }

  return (
    <Content className="page-shell" style={pageShellStyle(isMobile)}>
      <Row gutter={[16, 16]} align="middle" style={{ marginBottom: 20 }}>
        <Col>
          <Title level={4} className="page-heading" style={{ margin: 0 }}>
            <span className="page-heading-icon"><UserOutlined /></span> Perfil
          </Title>
        </Col>
      </Row>

      <Row gutter={[16, 16]}>
        <Col xs={24} lg={12}>
          <Card
            title="Dados do perfil"
            className="surface-card"
            style={{ height: "100%" }}
          >
            <Form
              form={perfilForm}
              layout="vertical"
              onFinish={handleSavePerfil}
              autoComplete="off"
            >
              <Form.Item
                label="Nome"
                name="nome"
                rules={[{ required: true, message: "Digite seu nome completo!" }]}
              >
                <Input prefix={<UserOutlined />} placeholder="Nome completo" />
              </Form.Item>

              <Form.Item
                label="Usuário"
                name="usuario"
                rules={[{ required: true, message: "Digite o nome de usuário!" }]}
              >
                <Input prefix={<UserOutlined />} placeholder="Nome de usuário" autoCapitalize="none" />
              </Form.Item>

              <Form.Item
                label="E-mail"
                name="email"
                rules={[
                  { required: true, message: "Digite o endereço de e-mail!" },
                  { type: "email", message: "Digite um e-mail válido!" },
                ]}
              >
                <Input prefix={<MailOutlined />} placeholder="Endereço de e-mail" />
              </Form.Item>

              <Form.Item label="Data de cadastro">
                <Text type="secondary">
                  {perfil?.dataCadastro ? formatDate(perfil.dataCadastro) : "-"}
                </Text>
              </Form.Item>

              <Form.Item style={{ marginBottom: 0, textAlign: "right" }}>
                <Button type="primary" htmlType="submit" loading={savingPerfil}>
                  Salvar
                </Button>
              </Form.Item>
            </Form>
          </Card>
        </Col>

        <Col xs={24} lg={12}>
          <Card
            title="Alterar senha"
            className="surface-card"
            style={{ height: "100%" }}
          >
            <Form
              form={senhaForm}
              layout="vertical"
              onFinish={handleChangePassword}
              autoComplete="off"
            >
              <Form.Item
                label="Senha atual"
                name="senhaAtual"
                rules={[{ required: true, message: "Digite a senha atual!" }]}
              >
                <Input.Password prefix={<LockOutlined />} placeholder="Senha atual" />
              </Form.Item>

              <Form.Item
                label="Nova senha"
                name="novaSenha"
                rules={[{ required: true, message: "Digite a nova senha!" }]}
              >
                <Input.Password prefix={<LockOutlined />} placeholder="Nova senha" />
              </Form.Item>

              <Form.Item
                label="Confirmação da nova senha"
                name="confirmacaoSenha"
                dependencies={["novaSenha"]}
                rules={[
                  { required: true, message: "Confirme a nova senha!" },
                  ({ getFieldValue }) => ({
                    validator(_, value) {
                      if (!value || getFieldValue("novaSenha") === value) {
                        return Promise.resolve();
                      }
                      return Promise.reject(new Error("As senhas não coincidem!"));
                    },
                  }),
                ]}
              >
                <Input.Password prefix={<LockOutlined />} placeholder="Confirme a nova senha" />
              </Form.Item>

              <Form.Item style={{ marginBottom: 0, textAlign: "right" }}>
                <Button type="primary" htmlType="submit" loading={savingSenha}>
                  Alterar senha
                </Button>
              </Form.Item>
            </Form>
          </Card>
        </Col>
      </Row>
    </Content>
  );
};

export default Perfil;
