import { Spin } from "antd";
import { Content } from "antd/es/layout/layout";
import TableBase from "../../components/Table/TableBase";
import { ColumnType } from "antd/es/table";
import { useLoading } from "../../contexts/PaginaContext";
import { useMediaQuery } from "react-responsive";
import { pageShellStyle } from "../../styles/theme";

export interface PaginaProps<T extends object> {
  pageTitle: string; // Título da página
  pageIcon: React.ReactNode; // Ícone da página
  dataSource: T[]; // Dados para a tabela
  columns: ColumnType<T>[]; // Definição das colunas da tabela
  tituloAcaoIncluir: string; // Título da ação de inclusão
  formulario: React.ReactNode; // Formulário de inclusão
  isModalOpen: boolean; // Estado do modal
  setIsModalOpen: (open: boolean) => void; // Função para abrir/fechar o modal
  modalWidth?: string | number; // Adicione a propriedade modalWidth
  onDownload: () => void; // Função para download de dados
  acaoExtra?: {
    label: string;
    icon?: React.ReactNode;
    onClick: () => void;
  };
  toolbar?: React.ReactNode;
}

export default function Pagina<T extends object>({
  pageTitle,
  pageIcon,
  dataSource,
  columns,
  tituloAcaoIncluir,
  formulario,
  isModalOpen,
  setIsModalOpen,
  modalWidth, // Adicione a propriedade modalWidth
  onDownload,
  acaoExtra,
  toolbar,
}: PaginaProps<T>) {
  const isMobile = useMediaQuery({ maxWidth: 768 });
  const { isLoading } = useLoading();

  if (isLoading) {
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
      <div className="page-surface">
        <TableBase<T>
          tituloAcaoIncluir={tituloAcaoIncluir}
          pageTitle={pageTitle}
          pageIcon={pageIcon}
          data={dataSource}
          columnsData={columns}
          formulario={formulario}
          isModalOpen={isModalOpen}
          setIsModalOpen={setIsModalOpen}
          modalWidth={modalWidth} // Passe a propriedade modalWidth
          onDownload={onDownload}
          acaoExtra={acaoExtra}
          toolbar={toolbar}
        />
      </div>
    </Content>
  );
}
