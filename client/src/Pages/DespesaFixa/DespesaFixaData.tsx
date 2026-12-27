import { TableColumnsType } from "antd";
import { DespesaFixaType } from "../../Types/DespesaFixaType";
import { Icons } from "../../components/IconPicker/Icons";
import { formatDate } from "../../utils/FormatDate";

const formatCompetencia = (value?: string) => {
  if (!value) return "-";
  const date = new Date(value);
  const month = String(date.getMonth() + 1).padStart(2, "0");
  return `${month}/${date.getFullYear()}`;
};

const columns: TableColumnsType<DespesaFixaType> = [
  {
    title: "Id",
    dataIndex: "id",
    hidden: true,
  },
  {
    title: "Descrição",
    dataIndex: "descricao",
    sorter: (a, b) => a.descricao.localeCompare(b.descricao),
  },
  {
    title: "Categoria",
    dataIndex: "descricaoCategoria",
    sorter: (a, b) => (a.descricaoCategoria ?? "").localeCompare(b.descricaoCategoria ?? ""),
    render: (_, record) => (
      <div style={{ display: "flex", alignItems: "center", gap: "8px" }}>
        <div
          style={{
            display: "flex",
            justifyContent: "center",
            alignItems: "center",
            backgroundColor: record.corCategoria,
            width: "30px",
            height: "30px",
            borderRadius: "50%",
            color: "#fff",
          }}
        >
          {record.iconeCategoria ? Icons[record.iconeCategoria] : null}
        </div>
        {record.descricaoCategoria}
      </div>
    ),
  },
  {
    title: "Valor",
    dataIndex: "valor",
    sorter: (a, b) => a.valor - b.valor,
    render: (value: number) => `R$ ${value.toFixed(2)}`.replace(".", ","),
  },
  {
    title: "Dia",
    dataIndex: "diaVencimento",
    sorter: (a, b) => a.diaVencimento - b.diaVencimento,
  },
  {
    title: "Início",
    dataIndex: "dataInicio",
    render: (value: string) => formatCompetencia(value),
  },
  {
    title: "Fim",
    dataIndex: "dataFim",
    render: (value?: string) => formatCompetencia(value),
  },
  {
    title: "Ativo",
    dataIndex: "ativo",
    sorter: (a, b) => Number(a.ativo) - Number(b.ativo),
    render: (value: boolean) => (value ? "Sim" : "Não"),
  },
  {
    title: "Ações",
    dataIndex: "action",
    align: "center",
  },
];

export default columns;
export { formatDate };
