import React, { useEffect, useState } from "react";
import { Card, Col, DatePicker, Row, Typography, Layout, List, Tooltip } from "antd";
import { useDocumentoFinanceiro } from "../../contexts/DocumentoFinanceiroContext";
import { DocumentoFinanceiroType } from "../../Types/DocumentoFinanceiroType";
import { DollarCircleFilled, ShoppingFilled, AreaChartOutlined, DashboardOutlined, CalendarOutlined, ExclamationCircleOutlined, BankOutlined, CreditCardOutlined } from "@ant-design/icons";
import { useCartaoCredito } from "../../contexts/CartaoCreditoContext";
import { FaturaCartaoDashboardType } from "../../Types/CartaoCreditoType";
import { useConta } from "../../contexts/ContaContext";
import { ContaType } from "../../Types/ContaType";
import { Icons } from "../../components/IconPicker/Icons";
import { useMediaQuery } from 'react-responsive';
import dayjs from "dayjs";
import { Link } from "react-router";
import { formatDate } from "../../utils/FormatDate";
import { Doughnut } from 'react-chartjs-2';
import { Chart as ChartJS, ArcElement, Tooltip as ChartTooltip, Legend } from 'chart.js';

ChartJS.register(ArcElement, ChartTooltip, Legend);

const { Title, Text } = Typography;
const { Content } = Layout;
const colorBase = "#621d7e";

const Dashboard: React.FC = () => {
  const [selectedMonth, setSelectedMonth] = useState(dayjs());
  const [despesas, setDespesas] = useState<DocumentoFinanceiroType[]>([]);
  const [receitas, setReceitas] = useState<DocumentoFinanceiroType[]>([]);
  const { getAll } = useDocumentoFinanceiro();
  const { getSaldos } = useConta();
  const { getDashboard } = useCartaoCredito();
  const [contasSaldo, setContasSaldo] = useState<ContaType[]>([]);
  const [totalUnificado, setTotalUnificado] = useState(0);
  const [faturasDashboard, setFaturasDashboard] = useState<FaturaCartaoDashboardType>({
    totalFaturas: 0,
    faturas: [],
    faturasAbertas: [],
  });
  const isMobile = useMediaQuery({ maxWidth: 768 });

  useEffect(() => {
    const fetchData = async () => {
      const competencia = selectedMonth.startOf("month").format("YYYY-MM-DD");
      const allReceitas = await getAll("Receita", competencia);
      const allDespesas = await getAll("Despesa", competencia);

      const pertenceAoMes = (documento: DocumentoFinanceiroType) => {
        const dataReferencia = documento.competencia ?? documento.dataVencimento;
        return dataReferencia.slice(0, 7) === selectedMonth.format("YYYY-MM");
      };

      const filteredDespesas = allDespesas.filter(pertenceAoMes);
      const filteredReceitas = allReceitas.filter(pertenceAoMes);

      setReceitas(filteredReceitas);
      setDespesas(filteredDespesas);
    };

    fetchData();
  }, [selectedMonth, getAll]);

  useEffect(() => {
    const fetchFaturas = async () => {
      const competencia = selectedMonth.startOf("month").format("YYYY-MM-DD");
      setFaturasDashboard(await getDashboard(competencia));
    };

    fetchFaturas();
  }, [selectedMonth, getDashboard]);

  useEffect(() => {
    const fetchSaldos = async () => {
      const saldos = await getSaldos();
      setContasSaldo(saldos.contas ?? []);
      setTotalUnificado(saldos.totalUnificado ?? 0);
    };

    fetchSaldos();
  }, [getSaldos]);

  // Filtra receitas e despesas pagas
  const receitasPagas = receitas.filter(receita => receita.dataPagamento);
  const despesasPagas = despesas.filter(despesa => despesa.dataPagamento);

  // Calcula o total de receitas e despesas pagas
  const totalDespesasPagas = despesasPagas.reduce((acc, despesa) => acc + despesa.valor, 0);
  const totalReceitasPagas = receitasPagas.reduce((acc, receita) => acc + receita.valor, 0);

  // Calcula a diferença entre receitas e despesas pagas
  const diferencaReceitasDespesas = totalReceitasPagas - totalDespesasPagas;

  // Filtra receitas e despesas em aberto
  const despesasEmAberto = despesas.filter(despesa => !despesa.dataPagamento).sort((a, b) => new Date(a.dataVencimento).getTime() - new Date(b.dataVencimento).getTime());
  const receitasEmAberto = receitas.filter(receita => !receita.dataPagamento).sort((a, b) => new Date(b.dataVencimento).getTime() - new Date(a.dataVencimento).getTime());

  // Calcula o total de receitas e despesas em aberto
  const totalDespesasEmAberto = despesasEmAberto.reduce((acc, despesa) => acc + despesa.valor, 0);
  const totalReceitasEmAberto = receitasEmAberto.reduce((acc, receita) => acc + receita.valor, 0);

  const handleMonthChange = (date: dayjs.Dayjs | null) => {
    if (date) {
      setSelectedMonth(date);
    }
  };

  const isVencida = (dataVencimento: string) => {
    return dayjs(dataVencimento).isBefore(dayjs(), 'day');
  };

  const groupByCategoria = (items: DocumentoFinanceiroType[]) => {
    return items.reduce((acc, item) => {
      const categoria = item.descricaoCategoria;
      if (!acc[categoria]) {
        acc[categoria] = { valor: 0, cor: item.corCategoria };
      }
      acc[categoria].valor += item.valor;
      return acc;
    }, {} as Record<string, { valor: number, cor?: string }>);
  };

  const groupedReceitas = groupByCategoria(receitasPagas);
  const groupedDespesas = groupByCategoria(despesasPagas);

  const dataReceitas = {
    labels: Object.keys(groupedReceitas), //apresentar abaixo do grafico
    datasets: [
      {
        data: Object.values(groupedReceitas).map((categoria) => (categoria.valor / totalReceitasPagas) * 100),
        backgroundColor: Object.values(groupedReceitas).map((categoria) => categoria.cor),
        borderWidth: 0,
      },
    ],
  };

  const dataDespesas = {
    labels: Object.keys(groupedDespesas), //apresentar abaixo do grafico
    datasets: [
      {
        data: Object.values(groupedDespesas).map((categoria) => (categoria.valor / totalDespesasPagas) * 100),
        backgroundColor: Object.values(groupedDespesas).map((categoria) => categoria.cor),
        borderWidth: 0,
      },
    ],
  };

  const options = {
    plugins: {
      tooltip: {
        callbacks: {
          label: function (context: any) {
            const value = context.raw || 0;
            return `Percentual ${value.toFixed(2)}%`;
          },
        },
      },
      legend: {
        position: 'bottom' as 'bottom',
        labels: {
          boxWidth: 20, // Ajusta a largura da caixa da legenda
          padding: 10,  // Ajusta o espaço entre os itens da legenda
        },
      }
    },
  };

  return (
    <Content
      style={{
        margin: isMobile ? 12 : 80,
        padding: 10,
        marginTop: 0,
        minHeight: 280,
      }}
    >
      <Row gutter={[16, 16]} justify={isMobile ? "space-between" : "start"} align="middle" style={{ marginBottom: 16 }}>
        <Col>
          <Title level={4} style={{ margin: 0 }}><DashboardOutlined /> Dashboard</Title>
        </Col>
        <Col>
          <DatePicker
            size="middle"
            picker="month"
            value={selectedMonth}
            onChange={handleMonthChange}
            format={(date) => {
              const monthName = date.format("MMMM/YYYY");
              return monthName.charAt(0).toUpperCase() + monthName.slice(1).toLowerCase(); // Primeira letra maiúscula e as demais minúsculas
            }}
            inputReadOnly={true}
            allowClear={false}
            placeholder="Selecione o mês"
            style={{
              width: isMobile ? '100%' : 'auto',
              background: colorBase,
              color: "#FFF",
              boxShadow: '0px 1px 2px rgba(0, 0, 0, 0.2)',
              border: "none"
            }}
            suffixIcon={<CalendarOutlined style={{ color: "#FFF" }} />}
          />
        </Col>
      </Row>

      <Row gutter={[16, 16]}>
        <Col xs={24} sm={12} md={6}>
          <Link to="/receitas" style={{ display: "block", height: "100%" }}>
            <Card style={{ background: '#4CAF50', border: "none", boxShadow: '0px 1px 2px rgba(0, 0, 0, 0.2)', height: "100%" }}>
              <Title level={5} style={{ color: "#FFFFFF", margin: 0 }}>
                <DollarCircleFilled /> Receitas
              </Title>
              <Title level={3} style={{ color: "#FFFFFF", margin: 0 }}>
                R$ {totalReceitasPagas.toFixed(2).replace(".", ",")}
              </Title>
            </Card>
          </Link>
        </Col>
        <Col xs={24} sm={12} md={6}>
          <Link to="/despesas" style={{ display: "block", height: "100%" }}>
            <Card style={{ background: '#F44336', border: "none", boxShadow: '0px 1px 2px rgba(0, 0, 0, 0.2)', height: "100%" }}>
              <Title level={5} style={{ color: "#FFFFFF", margin: 0 }}>
                <ShoppingFilled /> Despesas
              </Title>
              <Title level={3} style={{ color: "#FFFFFF", margin: 0 }}>
                R$ {totalDespesasPagas.toFixed(2).replace(".", ",")}
              </Title>
            </Card>
          </Link>
        </Col>
        <Col xs={24} sm={12} md={6}>
          <Card style={{ background: diferencaReceitasDespesas >= 0 ? "#2196F3" : "#FAAD14", border: "none", boxShadow: '0px 1px 2px rgba(0, 0, 0, 0.2)', height: "100%" }}>
            <Title level={5} style={{ color: "#FFFFFF", margin: 0 }}>
              <AreaChartOutlined /> Balanço Mensal
            </Title>
            <Title level={3} style={{ color: "#FFFFFF", margin: 0 }}>
              R$ {(diferencaReceitasDespesas).toFixed(2).replace(".", ",")}
            </Title>
          </Card>
        </Col>
        <Col xs={24} sm={12} md={6}>
          <Link to="/cartoes" style={{ display: "block", height: "100%" }}>
            <Card style={{ background: colorBase, border: "none", boxShadow: '0px 1px 2px rgba(0, 0, 0, 0.2)', height: "100%" }}>
              <Title level={5} style={{ color: "#FFFFFF", margin: 0 }}>
                <CreditCardOutlined /> Faturas do mês
              </Title>
              <Title level={3} style={{ color: "#FFFFFF", margin: 0 }}>
                R$ {faturasDashboard.totalFaturas.toFixed(2).replace(".", ",")}
              </Title>
            </Card>
          </Link>
        </Col>
      </Row>
      <Row gutter={[16, 16]} style={{ marginTop: 16 }}>
        <Col xs={24} md={12}>
          <Card
            size="small"
            style={{ border: "none", boxShadow: '0px 1px 2px rgba(0, 0, 0, 0.2)', height: "100%" }}
            styles={{ body: { padding: "12px 16px" } }}
          >
            <div style={{ display: "flex", justifyContent: "space-between", alignItems: "center", gap: 8, marginBottom: contasSaldo.length > 0 ? 4 : 0 }}>
              <Title level={5} style={{ margin: 0, whiteSpace: "nowrap" }}>
                <BankOutlined /> Saldos das contas
              </Title>
              <Text strong style={{ whiteSpace: "nowrap" }}>
                {isMobile ? "Total" : "Total unificado"}: R$ {totalUnificado.toFixed(2).replace(".", ",")}
              </Text>
            </div>
            {contasSaldo.length > 0 ? (
              <List
                size="small"
                split={false}
                dataSource={contasSaldo}
                renderItem={(conta) => (
                  <List.Item style={{ padding: "6px 0" }}>
                    <div style={{ display: "flex", justifyContent: "space-between", width: "100%", alignItems: "center", gap: 8 }}>
                      <div style={{ display: "flex", alignItems: "center", gap: 8, minWidth: 0 }}>
                        <div
                          style={{
                            display: "flex",
                            justifyContent: "center",
                            alignItems: "center",
                            backgroundColor: conta.idTipoConta === 1 ? "#46100e" : conta.bancoCor,
                            width: 24,
                            height: 24,
                            borderRadius: "50%",
                            color: "#fff",
                            flexShrink: 0,
                          }}
                        >
                          {conta.idTipoConta === 1 ? Icons["Carteira"] : Icons["Banco"]}
                        </div>
                        <div style={{ minWidth: 0 }}>
                          <Text ellipsis>{conta.descricao}</Text>
                          {!conta.computaSaldo && (
                            <Text type="secondary" style={{ display: "block", fontSize: 12, lineHeight: 1.2 }}>
                              Fora do total unificado
                            </Text>
                          )}
                        </div>
                      </div>
                      <Text strong style={{ whiteSpace: "nowrap" }}>R$ {(conta.saldo ?? 0).toFixed(2).replace(".", ",")}</Text>
                    </div>
                  </List.Item>
                )}
              />
            ) : (
              <Text type="secondary">Nenhuma conta cadastrada</Text>
            )}
          </Card>
        </Col>
        <Col xs={24} md={12}>
          <Card
            size="small"
            style={{ border: "none", boxShadow: '0px 1px 2px rgba(0, 0, 0, 0.2)', height: "100%" }}
            styles={{ body: { padding: "12px 16px" } }}
          >
            <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', gap: 8, marginBottom: faturasDashboard.faturasAbertas.length > 0 ? 4 : 0 }}>
              <Title style={{ color: colorBase, margin: 0 }} level={5}><CreditCardOutlined /> Faturas em aberto</Title>
              <Text strong style={{ color: colorBase }}>
                R$ {faturasDashboard.faturasAbertas.reduce((acc, fatura) => acc + fatura.valorTotal, 0).toFixed(2).replace(".", ",")}
              </Text>
            </div>
            {faturasDashboard.faturasAbertas.length > 0 ? (
              <List
                size="small"
                split={false}
                dataSource={faturasDashboard.faturasAbertas}
                renderItem={item => (
                  <List.Item style={{ padding: "6px 0" }}>
                    <div style={{ display: 'flex', justifyContent: 'space-between', width: '100%', alignItems: 'center', gap: 8 }}>
                      <div style={{ minWidth: 0 }}>
                        <Text ellipsis>{item.descricaoCartao}</Text>
                        <Text type="secondary" style={{ display: "block", fontSize: 12, lineHeight: 1.2 }}>
                          Vence em {formatDate(item.dataVencimento)}
                        </Text>
                      </div>
                      <div style={{ display: "flex", alignItems: "center", gap: 6, flexShrink: 0 }}>
                        {isVencida(item.dataVencimento) && (
                          <Tooltip title={`Fatura vencida em ${formatDate(item.dataVencimento)}`}>
                            <ExclamationCircleOutlined style={{ color: "#FAAD14" }} />
                          </Tooltip>
                        )}
                        <Text strong style={{ whiteSpace: "nowrap" }}>R$ {item.valorTotal.toFixed(2).replace(".", ",")}</Text>
                      </div>
                    </div>
                  </List.Item>
                )}
              />
            ) : (
              <Text type="secondary">Nenhuma fatura em aberto neste mês</Text>
            )}
          </Card>
        </Col>
      </Row>
      <Row gutter={[16, 16]} style={{ marginTop: 16 }}>
        <Col xs={24} md={12}>
          <Card style={{ border: "none", boxShadow: '0px 1px 2px rgba(0, 0, 0, 0.2)' }}>
            <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center' }}>
              <Title style={{ color: "#4CAF50", margin: 0 }} level={5}><DollarCircleFilled /> Receitas em Aberto</Title>
              <Title level={5} style={{ color: "#4CAF50", margin: 0 }}>
                R$ {totalReceitasEmAberto.toFixed(2).replace(".", ",")}
              </Title>
            </div>
            <List
              dataSource={receitasEmAberto}
              renderItem={item => (
                <List.Item>
                  <div style={{ display: 'flex', justifyContent: 'space-between', width: '100%' }}>
                    <Text>{item.descricao}</Text>
                    <div>
                      <Tooltip title={`Despesa vencida em ${formatDate(item.dataVencimento)}`}>
                        <Text>
                          {isVencida(item.dataVencimento) && (
                            <ExclamationCircleOutlined style={{ color: "#FAAD14" }} />
                          )}
                        </Text>
                      </Tooltip>
                      <Text strong> R$ {item.valor.toFixed(2).replace(".", ",")}</Text>
                    </div>
                  </div>
                </List.Item>
              )}
            />
          </Card>
        </Col>
        <Col xs={24} md={12}>
          <Card style={{ border: "none", boxShadow: '0px 1px 2px rgba(0, 0, 0, 0.2)' }}>
            <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center' }}>
              <Title style={{ color: "#F44336", margin: 0 }} level={5}><ShoppingFilled /> Despesas em Aberto</Title>
              <Title level={5} style={{ color: "#F44336", margin: 0 }}>
                R$ {totalDespesasEmAberto.toFixed(2).replace(".", ",")}
              </Title>
            </div>
            <List
              dataSource={despesasEmAberto}
              renderItem={item => (
                <List.Item>
                  <div style={{ display: 'flex', justifyContent: 'space-between', width: '100%' }}>
                    <Text>{item.descricao}</Text>
                    <div>
                      <Tooltip title={`Despesa vencida em ${formatDate(item.dataVencimento)}`}>
                        <Text>
                          {isVencida(item.dataVencimento) && (
                            <ExclamationCircleOutlined style={{ color: "#FAAD14" }} />
                          )}
                        </Text>
                      </Tooltip>
                      <Text strong> R$ {item.valor.toFixed(2).replace(".", ",")}</Text>
                    </div>
                  </div>
                </List.Item>
              )}
            />
          </Card>
        </Col>
      </Row>
      <Row gutter={[16, 16]} style={{ marginTop: 16 }}>
        <Col xs={24} md={12}>
          <Card style={{ border: "none", boxShadow: '0px 1px 2px rgba(0, 0, 0, 0.2)' }}>
            <Title level={5} style={{ margin: 0, marginBottom: 20 }}>Gráfico de Receitas</Title>
            {receitasPagas.length > 0 ? (
              <Doughnut data={dataReceitas} options={options} style={{ maxHeight: '450px' }} />
            ) : (
              <div style={{ display: 'flex', justifyContent: 'center', alignItems: 'center', height: '100%' }}>
                <Text type="secondary">Não há dados</Text>
              </div>
            )}
          </Card>
        </Col>
        <Col xs={24} md={12}>
          <Card style={{ border: "none", boxShadow: '0px 1px 2px rgba(0, 0, 0, 0.2)' }}>
            <Title level={5} style={{ margin: 0, marginBottom: 20 }}>Gráfico de Despesas</Title>
            {despesasPagas.length > 0 ? (
              <Doughnut data={dataDespesas} options={options} style={{ maxHeight: '450px' }} />
            ) : (
              <div style={{ display: 'flex', justifyContent: 'center', alignItems: 'center', height: '100%' }}>
                <Text type="secondary">Não há dados</Text>
              </div>
            )}
          </Card>
        </Col>
      </Row>
    </Content>
  );
};

export default Dashboard;