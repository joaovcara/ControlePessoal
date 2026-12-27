import { useCallback, useEffect, useState } from "react";
import { Button, Card, Col, DatePicker, Row, Select, Space, Table, Typography } from "antd";
import { CalendarOutlined, DeleteFilled, FundOutlined, SwapOutlined } from "@ant-design/icons";
import dayjs from "dayjs";
import "dayjs/locale/pt-br";
import { useMediaQuery } from "react-responsive";
import { useLoading } from "../../contexts/PaginaContext";
import { useConta } from "../../contexts/ContaContext";
import { ContaType } from "../../Types/ContaType";
import { FluxoCaixaType, MovimentacaoContaType } from "../../Types/FluxoCaixaType";
import { DeleteAjuste, DeleteTransferencia, GetFluxoCaixa } from "../../services/FluxoCaixaService";
import { formatDate } from "../../utils/FormatDate";
import ModalLayout from "../../components/Modal/ModalLayout";
import ModalConfirm from "../../components/Modal/ModalConfirm";
import AjusteForm from "./AjusteForm";
import TransferenciaForm from "./TransferenciaForm";
import { notification } from "antd";
import { colors, metricCardStyle, pageShellStyle } from "../../styles/theme";

const { Title, Text } = Typography;
const colorBase = colors.primary;

const formatCurrency = (value: number) => `R$ ${value.toFixed(2).replace(".", ",")}`;

const tipoLabel: Record<string, string> = {
  Receita: "Receita",
  Despesa: "Despesa",
  AjusteEntrada: "Ajuste de entrada",
  AjusteSaida: "Ajuste de saída",
  TransferenciaEntrada: "Transferência recebida",
  TransferenciaSaida: "Transferência enviada",
  PagamentoFatura: "Pagamento de fatura",
};

export default function FluxoCaixa() {
  const { setLoading } = useLoading();
  const { getAll } = useConta();
  const isMobile = useMediaQuery({ maxWidth: 768 });
  const [selectedMonth, setSelectedMonth] = useState(dayjs());
  const [idConta, setIdConta] = useState<number | undefined>(undefined);
  const [contas, setContas] = useState<ContaType[]>([]);
  const [fluxo, setFluxo] = useState<FluxoCaixaType>({
    saldoAnterior: 0,
    entradas: 0,
    saidas: 0,
    saldoFinal: 0,
    movimentos: [],
  });
  const [isModalAjusteOpen, setIsModalAjusteOpen] = useState(false);
  const [isModalTransferenciaOpen, setIsModalTransferenciaOpen] = useState(false);
  const [movimentoToDelete, setMovimentoToDelete] = useState<MovimentacaoContaType | undefined>(undefined);

  const fetchFluxo = useCallback(async () => {
    setLoading(true);
    try {
      const competencia = selectedMonth.startOf("month").format("YYYY-MM-DD");
      const dados = await GetFluxoCaixa(competencia, idConta);
      setFluxo(dados);
    } catch (error) {
      notification.error({
        message: "Erro",
        description: error instanceof Error ? error.message : "Erro ao recuperar fluxo de caixa!",
      });
    } finally {
      setLoading(false);
    }
  }, [idConta, selectedMonth, setLoading]);

  useEffect(() => {
    const fetchContas = async () => {
      setContas(await getAll());
    };
    fetchContas();
  }, [getAll]);

  useEffect(() => {
    fetchFluxo();
  }, [fetchFluxo]);

  const handleDelete = async () => {
    if (!movimentoToDelete) return;

    try {
      if (movimentoToDelete.tipo === "AjusteEntrada" || movimentoToDelete.tipo === "AjusteSaida") {
        await DeleteAjuste(movimentoToDelete.id);
      } else if (movimentoToDelete.idTransferenciaConta) {
        await DeleteTransferencia(movimentoToDelete.idTransferenciaConta);
      }
      notification.success({
        message: "Sucesso",
        description: "Lançamento excluído com sucesso",
      });
      setMovimentoToDelete(undefined);
      fetchFluxo();
    } catch (error) {
      notification.error({
        message: "Erro",
        description: error instanceof Error ? error.message : "Erro ao excluir lançamento!",
      });
    }
  };

  const columns = [
    {
      title: "Data",
      dataIndex: "data",
      render: (value: string) => formatDate(value),
    },
    {
      title: "Conta",
      dataIndex: "descricaoConta",
    },
    {
      title: "Tipo",
      dataIndex: "tipo",
      render: (value: string) => tipoLabel[value] ?? value,
    },
    {
      title: "Descrição",
      dataIndex: "descricao",
    },
    {
      title: "Valor",
      dataIndex: "valor",
      render: (value: number, record: MovimentacaoContaType) => (
        <Text style={{ color: record.entrada ? colors.income : colors.expense }}>
          {record.entrada ? "+" : "-"} {formatCurrency(value)}
        </Text>
      ),
    },
    {
      title: "Ações",
      dataIndex: "action",
      align: "center" as const,
      render: (_: unknown, record: MovimentacaoContaType) => {
        const podeExcluir =
          record.tipo === "AjusteEntrada" ||
          record.tipo === "AjusteSaida" ||
          record.tipo === "TransferenciaEntrada" ||
          record.tipo === "TransferenciaSaida";

        if (!podeExcluir) return null;

        return (
          <Button
            type="text"
            icon={<DeleteFilled style={{ fontSize: "18px", color: "gray" }} />}
            onClick={() => setMovimentoToDelete(record)}
            aria-label="Excluir"
          />
        );
      },
    },
  ];

  return (
    <div className="page-shell" style={pageShellStyle(isMobile)}>
      <Row gutter={[16, 16]} justify="space-between" align="middle" style={{ marginBottom: 20 }}>
        <Col>
          <Title level={4} className="page-heading" style={{ margin: 0 }}>
            <span className="page-heading-icon"><FundOutlined /></span> Fluxo de Caixa
          </Title>
        </Col>
        <Col>
          <Space wrap>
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
              allowClear
              placeholder="Todas as contas"
              style={{ minWidth: 200 }}
              value={idConta}
              onChange={(value) => setIdConta(value)}
            >
              {contas.map((conta) => (
                <Select.Option key={conta.id} value={conta.id}>
                  {conta.descricao}
                </Select.Option>
              ))}
            </Select>
            <Button onClick={() => setIsModalAjusteOpen(true)}>Ajuste</Button>
            <Button type="primary" icon={<SwapOutlined />} onClick={() => setIsModalTransferenciaOpen(true)}>
              Transferência
            </Button>
          </Space>
        </Col>
      </Row>

      <Row gutter={[16, 16]}>
        <Col xs={24} md={6}>
          <Card className="metric-card" style={metricCardStyle(colorBase)}>
            <Title level={5} className="metric-label">Saldo anterior</Title>
            <Title level={3} className="metric-value">{formatCurrency(fluxo.saldoAnterior)}</Title>
          </Card>
        </Col>
        <Col xs={24} md={6}>
          <Card className="metric-card" style={metricCardStyle(colors.income)}>
            <Title level={5} className="metric-label">Entradas</Title>
            <Title level={3} className="metric-value">{formatCurrency(fluxo.entradas)}</Title>
          </Card>
        </Col>
        <Col xs={24} md={6}>
          <Card className="metric-card" style={metricCardStyle(colors.expense)}>
            <Title level={5} className="metric-label">Saídas</Title>
            <Title level={3} className="metric-value">{formatCurrency(fluxo.saidas)}</Title>
          </Card>
        </Col>
        <Col xs={24} md={6}>
          <Card className="metric-card" style={metricCardStyle(colors.primary)}>
            <Title level={5} className="metric-label">Saldo final</Title>
            <Title level={3} className="metric-value">{formatCurrency(fluxo.saldoFinal)}</Title>
          </Card>
        </Col>
      </Row>

      <Card className="surface-card" style={{ marginTop: 16 }}>
        <Table
          rowKey="id"
          dataSource={fluxo.movimentos}
          columns={columns}
          pagination={{ pageSize: 10 }}
          scroll={{ x: true }}
        />
      </Card>

      <ModalLayout
        open={isModalAjusteOpen}
        onClose={() => {
          setIsModalAjusteOpen(false);
          fetchFluxo();
        }}
        titulo="Ajuste de saldo"
        formulario={
          <AjusteForm
            onClose={() => {
              setIsModalAjusteOpen(false);
              fetchFluxo();
            }}
          />
        }
        width={420}
      />
      <ModalLayout
        open={isModalTransferenciaOpen}
        onClose={() => {
          setIsModalTransferenciaOpen(false);
          fetchFluxo();
        }}
        titulo="Transferência entre contas"
        formulario={
          <TransferenciaForm
            onClose={() => {
              setIsModalTransferenciaOpen(false);
              fetchFluxo();
            }}
          />
        }
        width={420}
      />
      <ModalConfirm
        title="Excluir lançamento"
        visible={!!movimentoToDelete}
        onConfirm={handleDelete}
        onCancel={() => setMovimentoToDelete(undefined)}
        text="Deseja realmente excluir este lançamento de caixa?"
      />
    </div>
  );
}
