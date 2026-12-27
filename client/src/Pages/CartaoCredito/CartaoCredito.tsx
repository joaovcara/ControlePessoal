import { useCallback, useEffect, useState } from "react";
import { Button, Card, Col, DatePicker, Row, Select, Space, Table, Tag, Typography } from "antd";
import {
  CalendarOutlined,
  CreditCardOutlined,
  DeleteFilled,
  EditFilled,
  PlusOutlined,
  UndoOutlined,
} from "@ant-design/icons";
import dayjs from "dayjs";
import "dayjs/locale/pt-br";
import { useMediaQuery } from "react-responsive";
import { useLoading } from "../../contexts/PaginaContext";
import { useCartaoCredito } from "../../contexts/CartaoCreditoContext";
import { CartaoCreditoType, CompraCartaoType, FaturaCartaoItemType, FaturaCartaoType } from "../../Types/CartaoCreditoType";
import { formatDate } from "../../utils/FormatDate";
import ModalLayout from "../../components/Modal/ModalLayout";
import ModalConfirm from "../../components/Modal/ModalConfirm";
import CartaoForm from "./CartaoForm";
import CompraForm from "./CompraForm";
import FaturaPagarForm from "./FaturaPagarForm";

const { Title, Text } = Typography;
const colorBase = "#621d7e";

const formatCurrency = (value: number) => `R$ ${value.toFixed(2).replace(".", ",")}`;

const statusColor: Record<string, string> = {
  Aberta: "blue",
  Fechada: "orange",
  Paga: "green",
};

export default function CartaoCredito() {
  const { setLoading } = useLoading();
  const { getCartoes, getFatura, getCompraById, deleteCartao, deleteCompra, reabrirFatura } = useCartaoCredito();
  const isMobile = useMediaQuery({ maxWidth: 768 });
  const [selectedMonth, setSelectedMonth] = useState(dayjs());
  const [cartoes, setCartoes] = useState<CartaoCreditoType[]>([]);
  const [idCartao, setIdCartao] = useState<number | undefined>(undefined);
  const [fatura, setFatura] = useState<FaturaCartaoType | undefined>(undefined);
  const [isModalCartaoOpen, setIsModalCartaoOpen] = useState(false);
  const [isModalCompraOpen, setIsModalCompraOpen] = useState(false);
  const [isModalPagamentoOpen, setIsModalPagamentoOpen] = useState(false);
  const [editingCartao, setEditingCartao] = useState<CartaoCreditoType | undefined>(undefined);
  const [editingCompra, setEditingCompra] = useState<CompraCartaoType | undefined>(undefined);
  const [cartaoToDelete, setCartaoToDelete] = useState<CartaoCreditoType | undefined>(undefined);
  const [compraToDelete, setCompraToDelete] = useState<FaturaCartaoItemType | undefined>(undefined);
  const [reabrirConfirmOpen, setReabrirConfirmOpen] = useState(false);

  const cartaoSelecionado = cartoes.find((cartao) => cartao.id === idCartao);

  const fetchCartoes = useCallback(async () => {
    const lista = await getCartoes();
    setCartoes(lista);
    setIdCartao((atual) => {
      if (atual && lista.some((cartao) => cartao.id === atual)) return atual;
      return lista[0]?.id;
    });
  }, [getCartoes]);

  const fetchFatura = useCallback(async () => {
    if (!idCartao) {
      setFatura(undefined);
      return;
    }

    setLoading(true);
    try {
      const competencia = selectedMonth.startOf("month").format("YYYY-MM-DD");
      setFatura(await getFatura(idCartao, competencia));
    } finally {
      setLoading(false);
    }
  }, [getFatura, idCartao, selectedMonth, setLoading]);

  useEffect(() => {
    fetchCartoes();
  }, [fetchCartoes]);

  useEffect(() => {
    fetchFatura();
  }, [fetchFatura]);

  const recarregar = async () => {
    await fetchCartoes();
    await fetchFatura();
  };

  const handleEditCompra = async (item: FaturaCartaoItemType) => {
    const compra = await getCompraById(item.idCompra);
    if (!compra) return;
    setEditingCompra(compra);
    setIsModalCompraOpen(true);
  };

  const columns = [
    {
      title: "Data",
      dataIndex: "dataCompra",
      render: (value: string) => formatDate(value),
    },
    {
      title: "Descrição",
      dataIndex: "descricao",
    },
    {
      title: "Categoria",
      dataIndex: "descricaoCategoria",
    },
    {
      title: "Parcela",
      dataIndex: "numeroParcela",
      render: (_: unknown, record: FaturaCartaoItemType) =>
        record.totalParcelas > 1 ? `${record.numeroParcela}/${record.totalParcelas}` : "À vista",
    },
    {
      title: "Valor",
      dataIndex: "valor",
      render: (value: number) => formatCurrency(value),
    },
    {
      title: "Ações",
      dataIndex: "action",
      align: "center" as const,
      render: (_: unknown, record: FaturaCartaoItemType) => {
        if (fatura?.status === "Paga") return null;
        return (
          <Space>
            <Button
              type="text"
              icon={<EditFilled style={{ fontSize: "18px", color: "gray" }} />}
              onClick={() => handleEditCompra(record)}
              aria-label="Editar"
            />
            <Button
              type="text"
              icon={<DeleteFilled style={{ fontSize: "18px", color: "gray" }} />}
              onClick={() => setCompraToDelete(record)}
              aria-label="Excluir"
            />
          </Space>
        );
      },
    },
  ];

  return (
    <div
      style={{
        margin: isMobile ? 20 : 80,
        padding: 10,
        marginTop: 0,
        minHeight: 280,
      }}
    >
      <Row gutter={[16, 16]} justify="space-between" align="middle" style={{ marginBottom: 16 }}>
        <Col>
          <Title level={4} style={{ margin: 0 }}>
            <CreditCardOutlined /> Cartões
          </Title>
        </Col>
        <Col>
          <Space wrap>
            <DatePicker
              picker="month"
              value={selectedMonth}
              onChange={(date) => date && setSelectedMonth(date)}
              format={(date) => {
                const monthName = date.format("MMMM/YYYY");
                return monthName.charAt(0).toUpperCase() + monthName.slice(1).toLowerCase();
              }}
              allowClear={false}
              style={{
                background: colorBase,
                color: "#FFF",
                boxShadow: "0px 1px 2px rgba(0, 0, 0, 0.2)",
                border: "none",
              }}
              suffixIcon={<CalendarOutlined style={{ color: "#FFF" }} />}
            />
            <Select
              placeholder="Selecione o cartão"
              style={{ minWidth: 200 }}
              value={idCartao}
              onChange={(value) => setIdCartao(value)}
            >
              {cartoes.map((cartao) => (
                <Select.Option key={cartao.id} value={cartao.id}>
                  {cartao.descricao}
                  {!cartao.ativo ? " (inativo)" : ""}
                </Select.Option>
              ))}
            </Select>
            <Button
              onClick={() => {
                setEditingCartao(undefined);
                setIsModalCartaoOpen(true);
              }}
            >
              Novo cartão
            </Button>
            {cartaoSelecionado && (
              <>
                <Button
                  icon={<EditFilled />}
                  onClick={() => {
                    setEditingCartao(cartaoSelecionado);
                    setIsModalCartaoOpen(true);
                  }}
                >
                  Editar cartão
                </Button>
                <Button danger icon={<DeleteFilled />} onClick={() => setCartaoToDelete(cartaoSelecionado)}>
                  Excluir cartão
                </Button>
              </>
            )}
            <Button
              type="primary"
              icon={<PlusOutlined />}
              disabled={!idCartao || fatura?.status === "Paga" || cartaoSelecionado?.ativo === false}
              onClick={() => {
                setEditingCompra(undefined);
                setIsModalCompraOpen(true);
              }}
            >
              Nova compra
            </Button>
          </Space>
        </Col>
      </Row>

      {!idCartao ? (
        <Card style={{ border: "none", boxShadow: "0px 1px 2px rgba(0, 0, 0, 0.2)" }}>
          <Text type="secondary">Cadastre um cartão para começar a lançar compras e acompanhar a fatura.</Text>
        </Card>
      ) : (
        <>
          <Row gutter={[16, 16]}>
            <Col xs={24} md={6}>
              <Card style={{ border: "none", boxShadow: "0px 1px 2px rgba(0, 0, 0, 0.2)" }}>
                <Title level={5} style={{ margin: 0 }}>Limite</Title>
                <Title level={3} style={{ margin: 0 }}>{formatCurrency(fatura?.limite ?? cartaoSelecionado?.limite as number ?? 0)}</Title>
              </Card>
            </Col>
            <Col xs={24} md={6}>
              <Card style={{ background: "#F44336", border: "none", boxShadow: "0px 1px 2px rgba(0, 0, 0, 0.2)" }}>
                <Title level={5} style={{ color: "#FFFFFF", margin: 0 }}>Usado</Title>
                <Title level={3} style={{ color: "#FFFFFF", margin: 0 }}>{formatCurrency(fatura?.limiteUsado ?? 0)}</Title>
              </Card>
            </Col>
            <Col xs={24} md={6}>
              <Card style={{ background: "#4CAF50", border: "none", boxShadow: "0px 1px 2px rgba(0, 0, 0, 0.2)" }}>
                <Title level={5} style={{ color: "#FFFFFF", margin: 0 }}>Disponível</Title>
                <Title level={3} style={{ color: "#FFFFFF", margin: 0 }}>{formatCurrency(fatura?.limiteDisponivel ?? 0)}</Title>
              </Card>
            </Col>
            <Col xs={24} md={6}>
              <Card style={{ background: colorBase, border: "none", boxShadow: "0px 1px 2px rgba(0, 0, 0, 0.2)" }}>
                <Title level={5} style={{ color: "#FFFFFF", margin: 0 }}>Fatura do mês</Title>
                <Title level={3} style={{ color: "#FFFFFF", margin: 0 }}>{formatCurrency(fatura?.valorTotal ?? 0)}</Title>
              </Card>
            </Col>
          </Row>

          <Card style={{ marginTop: 16, border: "none", boxShadow: "0px 1px 2px rgba(0, 0, 0, 0.2)" }}>
            <Row justify="space-between" align="middle" gutter={[16, 16]} style={{ marginBottom: 16 }}>
              <Col>
                <Space wrap>
                  <Text>Fechamento: {fatura ? formatDate(fatura.dataFechamento) : "-"}</Text>
                  <Text>Vencimento: {fatura ? formatDate(fatura.dataVencimento) : "-"}</Text>
                  {fatura && <Tag color={statusColor[fatura.status] ?? "default"}>{fatura.status}</Tag>}
                  {fatura?.dataPagamento && (
                    <Text type="secondary">
                      Paga em {formatDate(fatura.dataPagamento)}
                      {fatura.descricaoConta ? ` · ${fatura.descricaoConta}` : ""}
                    </Text>
                  )}
                </Space>
              </Col>
              <Col>
                {fatura?.status === "Paga" ? (
                  <Button icon={<UndoOutlined />} onClick={() => setReabrirConfirmOpen(true)}>
                    Reabrir fatura
                  </Button>
                ) : (
                  <Button
                    type="primary"
                    disabled={!fatura || fatura.valorTotal <= 0}
                    onClick={() => setIsModalPagamentoOpen(true)}
                  >
                    Pagar fatura
                  </Button>
                )}
              </Col>
            </Row>

            <Table
              rowKey="idParcela"
              dataSource={fatura?.itens ?? []}
              columns={columns}
              pagination={{ pageSize: 10 }}
              scroll={{ x: true }}
            />
          </Card>
        </>
      )}

      <ModalLayout
        open={isModalCartaoOpen}
        onClose={() => {
          setIsModalCartaoOpen(false);
          setEditingCartao(undefined);
          recarregar();
        }}
        titulo={editingCartao ? "Editar cartão" : "Cadastro de cartão"}
        formulario={
          <CartaoForm
            initialValues={editingCartao}
            onClose={() => {
              setIsModalCartaoOpen(false);
              setEditingCartao(undefined);
              recarregar();
            }}
          />
        }
        width={420}
      />
      <ModalLayout
        open={isModalCompraOpen}
        onClose={() => {
          setIsModalCompraOpen(false);
          setEditingCompra(undefined);
          recarregar();
        }}
        titulo={editingCompra ? "Editar compra" : "Nova compra"}
        formulario={
          idCartao ? (
            <CompraForm
              idCartao={idCartao}
              initialValues={editingCompra}
              onClose={() => {
                setIsModalCompraOpen(false);
                setEditingCompra(undefined);
                recarregar();
              }}
            />
          ) : null
        }
        width={480}
      />
      <ModalLayout
        open={isModalPagamentoOpen}
        onClose={() => {
          setIsModalPagamentoOpen(false);
          recarregar();
        }}
        titulo="Pagar fatura"
        formulario={
          fatura ? (
            <FaturaPagarForm
              fatura={fatura}
              onClose={() => {
                setIsModalPagamentoOpen(false);
                recarregar();
              }}
            />
          ) : null
        }
        width={420}
      />
      <ModalConfirm
        title="Excluir cartão"
        visible={!!cartaoToDelete}
        onConfirm={async () => {
          if (cartaoToDelete?.id) {
            await deleteCartao(cartaoToDelete.id);
            setCartaoToDelete(undefined);
            recarregar();
          }
        }}
        onCancel={() => setCartaoToDelete(undefined)}
        text={`Deseja realmente excluir o cartão ${cartaoToDelete?.descricao ?? ""}?`}
      />
      <ModalConfirm
        title="Excluir compra"
        visible={!!compraToDelete}
        onConfirm={async () => {
          if (compraToDelete) {
            await deleteCompra(compraToDelete.idCompra);
            setCompraToDelete(undefined);
            recarregar();
          }
        }}
        onCancel={() => setCompraToDelete(undefined)}
        text={`Deseja realmente excluir a compra ${compraToDelete?.descricao ?? ""}? Todas as parcelas serão removidas.`}
      />
      <ModalConfirm
        title="Reabrir fatura"
        visible={reabrirConfirmOpen}
        onConfirm={async () => {
          if (fatura) {
            await reabrirFatura(fatura.id);
            setReabrirConfirmOpen(false);
            recarregar();
          }
        }}
        onCancel={() => setReabrirConfirmOpen(false)}
        text="Deseja reabrir esta fatura? O pagamento será estornado no fluxo de caixa."
      />
    </div>
  );
}
