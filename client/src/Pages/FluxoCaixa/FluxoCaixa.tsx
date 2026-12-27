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

const { Title, Text } = Typography;
const colorBase = "#621d7e";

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
        <Text style={{ color: record.entrada ? "#4CAF50" : "#F44336" }}>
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
    <div
      style={{
        margin: isMobile ? 12 : 80,
        padding: 10,
        marginTop: 0,
        minHeight: 280,
      }}
    >
      <Row gutter={[16, 16]} justify="space-between" align="middle" style={{ marginBottom: 16 }}>
        <Col>
          <Title level={4} style={{ margin: 0 }}>
            <FundOutlined /> Fluxo de Caixa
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
          <Card style={{ border: "none", boxShadow: "0px 1px 2px rgba(0, 0, 0, 0.2)" }}>
            <Title level={5} style={{ margin: 0 }}>Saldo anterior</Title>
            <Title level={3} style={{ margin: 0 }}>{formatCurrency(fluxo.saldoAnterior)}</Title>
          </Card>
        </Col>
        <Col xs={24} md={6}>
          <Card style={{ background: "#4CAF50", border: "none", boxShadow: "0px 1px 2px rgba(0, 0, 0, 0.2)" }}>
            <Title level={5} style={{ color: "#FFFFFF", margin: 0 }}>Entradas</Title>
            <Title level={3} style={{ color: "#FFFFFF", margin: 0 }}>{formatCurrency(fluxo.entradas)}</Title>
          </Card>
        </Col>
        <Col xs={24} md={6}>
          <Card style={{ background: "#F44336", border: "none", boxShadow: "0px 1px 2px rgba(0, 0, 0, 0.2)" }}>
            <Title level={5} style={{ color: "#FFFFFF", margin: 0 }}>Saídas</Title>
            <Title level={3} style={{ color: "#FFFFFF", margin: 0 }}>{formatCurrency(fluxo.saidas)}</Title>
          </Card>
        </Col>
        <Col xs={24} md={6}>
          <Card style={{ background: colorBase, border: "none", boxShadow: "0px 1px 2px rgba(0, 0, 0, 0.2)" }}>
            <Title level={5} style={{ color: "#FFFFFF", margin: 0 }}>Saldo final</Title>
            <Title level={3} style={{ color: "#FFFFFF", margin: 0 }}>{formatCurrency(fluxo.saldoFinal)}</Title>
          </Card>
        </Col>
      </Row>

      <Card style={{ marginTop: 16, border: "none", boxShadow: "0px 1px 2px rgba(0, 0, 0, 0.2)" }}>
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
