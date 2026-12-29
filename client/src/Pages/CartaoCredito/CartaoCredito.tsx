import { useCallback, useEffect, useState } from "react";
import { Button, Card, Col, DatePicker, Row, Select, Space, Table, Tag, Typography } from "antd";
import {
  CalendarOutlined,
  CreditCardOutlined,
  DeleteFilled,
  EditFilled,
  PlusOutlined,
  RetweetOutlined,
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
import CobrancaRecorrenteLista from "./CobrancaRecorrenteLista";

import { colors, metricCardStyle, pageShellStyle } from "../../styles/theme";
import PageHeader from "../../Layout/PageHeader/PageHeader";

const { Title, Text } = Typography;
const colorBase = colors.primary;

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
  const [isModalRecorrentesOpen, setIsModalRecorrentesOpen] = useState(false);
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
        record.idCobrancaRecorrente
          ? "Recorrente"
          : record.totalParcelas > 1
            ? `${record.numeroParcela}/${record.totalParcelas}`
            : "À vista",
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
            {!record.idCobrancaRecorrente && (
              <Button
                type="text"
                icon={<EditFilled style={{ fontSize: "18px", color: "gray" }} />}
                onClick={() => handleEditCompra(record)}
                aria-label="Editar"
              />
            )}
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
    <div className="page-shell" style={pageShellStyle(isMobile)}>
      <PageHeader
        title="Cartões"
        icon={<CreditCardOutlined />}
        extra={
          <div className="page-filters">
        <DatePicker
          className="month-picker"
          picker="month"
          value={selectedMonth}
          onChange={(date) => date && setSelectedMonth(date)}
          format={(date) => {
            const monthName = date.format("MMMM/YYYY");
            return monthName.charAt(0).toUpperCase() + monthName.slice(1).toLowerCase();
          }}
          allowClear={false}
          suffixIcon={<CalendarOutlined />}
        />
        <Select
          className="page-filter-control"
          placeholder="Selecione o cartão"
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
        <div className="page-filter-actions">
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
            icon={<RetweetOutlined />}
            disabled={!idCartao}
            onClick={() => setIsModalRecorrentesOpen(true)}
          >
            Cobranças recorrentes
          </Button>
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
        </div>
          </div>
        }
      />

      {!idCartao ? (
        <Card className="surface-card">
          <Text type="secondary">Cadastre um cartão para começar a lançar compras e acompanhar a fatura.</Text>
        </Card>
      ) : (
        <>
          <Row gutter={[12, 12]}>
            <Col xs={12} md={6}>
              <Card className="metric-card" style={metricCardStyle(colorBase)}>
                <Title level={5} className="metric-label">Limite</Title>
                <Title level={3} className="metric-value">{formatCurrency(fatura?.limite ?? cartaoSelecionado?.limite as number ?? 0)}</Title>
              </Card>
            </Col>
            <Col xs={12} md={6}>
              <Card className="metric-card" style={metricCardStyle(colors.expense)}>
                <Title level={5} className="metric-label">Usado</Title>
                <Title level={3} className="metric-value">{formatCurrency(fatura?.limiteUsado ?? 0)}</Title>
              </Card>
            </Col>
            <Col xs={12} md={6}>
              <Card className="metric-card" style={metricCardStyle(colors.income)}>
                <Title level={5} className="metric-label">Disponível</Title>
                <Title level={3} className="metric-value">{formatCurrency(fatura?.limiteDisponivel ?? 0)}</Title>
              </Card>
            </Col>
            <Col xs={12} md={6}>
              <Card className="metric-card" style={metricCardStyle(colors.primary)}>
                <Title level={5} className="metric-label">Fatura do mês</Title>
                <Title level={3} className="metric-value">{formatCurrency(fatura?.valorTotal ?? 0)}</Title>
              </Card>
            </Col>
          </Row>

          <Card className="surface-card" style={{ marginTop: 16 }}>
            <div className="invoice-toolbar">
              <div className="invoice-meta">
                <Text>Fechamento: {fatura ? formatDate(fatura.dataFechamento) : "-"}</Text>
                <Text>Vencimento: {fatura ? formatDate(fatura.dataVencimento) : "-"}</Text>
                {fatura && <Tag color={statusColor[fatura.status] ?? "default"}>{fatura.status}</Tag>}
                {fatura?.dataPagamento && (
                  <Text type="secondary">
                    Paga em {formatDate(fatura.dataPagamento)}
                    {fatura.descricaoConta ? ` · ${fatura.descricaoConta}` : ""}
                  </Text>
                )}
              </div>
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
            </div>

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
        open={isModalRecorrentesOpen}
        onClose={() => {
          setIsModalRecorrentesOpen(false);
          recarregar();
        }}
        titulo="Cobranças recorrentes"
        formulario={
          idCartao ? (
            <CobrancaRecorrenteLista idCartao={idCartao} cartaoAtivo={cartaoSelecionado?.ativo !== false} />
          ) : null
        }
        width={920}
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
        title={compraToDelete?.idCobrancaRecorrente ? "Excluir lançamento recorrente" : "Excluir compra"}
        visible={!!compraToDelete}
        onConfirm={async () => {
          if (compraToDelete) {
            await deleteCompra(compraToDelete.idCompra);
            setCompraToDelete(undefined);
            recarregar();
          }
        }}
        onCancel={() => setCompraToDelete(undefined)}
        text={
          compraToDelete?.idCobrancaRecorrente
            ? `Deseja realmente excluir o lançamento ${compraToDelete.descricao ?? ""}? Este mês não será gerado novamente.`
            : `Deseja realmente excluir a compra ${compraToDelete?.descricao ?? ""}? Todas as parcelas serão removidas.`
        }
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
