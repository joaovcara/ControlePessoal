import { useState, useEffect } from "react";
import { Button, Input } from "antd";
import { DownloadOutlined, PlusOutlined } from "@ant-design/icons";
import Table, { ColumnType } from "antd/es/table";
import ModalLayout from "../Modal/ModalLayout";
import PageHeader from "../../Layout/PageHeader/PageHeader";
import { useMediaQuery } from "react-responsive";

interface TableBaseProps<T = unknown> {
  pageTitle: string;
  pageIcon: React.ReactNode;
  data: T[];
  columnsData: ColumnType<T>[];
  tituloAcaoIncluir: string;
  formulario: React.ReactNode;
  isModalOpen: boolean;
  setIsModalOpen: (open: boolean) => void;
  modalWidth?: string | number;
  onDownload: () => void;
  acaoExtra?: {
    label: string;
    icon?: React.ReactNode;
    onClick: () => void;
  };
  toolbar?: React.ReactNode;
}

const TableBase = <T extends object>({
  pageTitle,
  pageIcon,
  data,
  columnsData,
  tituloAcaoIncluir,
  formulario,
  isModalOpen,
  setIsModalOpen,
  modalWidth,
  onDownload,
  acaoExtra,
  toolbar,
}: TableBaseProps<T>) => {
  const [searchText, setSearchText] = useState("");
  const [filteredData, setFilteredData] = useState<T[]>(data);
  const isMobile = useMediaQuery({ maxWidth: 768 });

  useEffect(() => {
    setFilteredData(
      data.filter((item) =>
        columnsData.some((col) => {
          const value = col.render ? col.render(item[col.dataIndex as keyof T], item, 0) : item[col.dataIndex as keyof T];
          return String(value).toLowerCase().includes(searchText.toLowerCase());
        })
      )
    );
  }, [searchText, data, columnsData]);

  const actions = (
    <div className="list-actions">
      {acaoExtra && (
        <Button
          icon={acaoExtra.icon}
          size="middle"
          onClick={acaoExtra.onClick}
        >
          {acaoExtra.label}
        </Button>
      )}
      <Button
        type="primary"
        icon={<PlusOutlined />}
        size="middle"
        onClick={() => setIsModalOpen(true)}
      >
        Novo
      </Button>
      <Button
        type="default"
        icon={<DownloadOutlined />}
        size="middle"
        onClick={() => onDownload()}
        aria-label="Baixar"
      />
    </div>
  );

  const search = (
    <Input.Search
      className="list-search"
      placeholder="Pesquisar..."
      value={searchText}
      onChange={(e) => setSearchText(e.target.value)}
    />
  );

  const headerExtra = isMobile ? (
    toolbar ?? undefined
  ) : (
    <div className="list-header-tools">
      {toolbar}
      {actions}
      {search}
    </div>
  );

  return (
    <>
      <PageHeader
        title={pageTitle}
        icon={pageIcon}
        extra={headerExtra}
      />
      {isMobile ? (
        <div className="list-toolbar">
          {actions}
          {search}
        </div>
      ) : null}
      <Table<T>
        className="clean-table"
        scroll={{ x: "max-content" }}
        columns={columnsData}
        dataSource={filteredData}
        size="small"
        showSorterTooltip={{ target: "sorter-icon" }}
        pagination={{ pageSize: 10 }}
      />
      <ModalLayout
        open={isModalOpen}
        onClose={() => setIsModalOpen(false)}
        titulo={tituloAcaoIncluir}
        formulario={formulario}
        width={modalWidth}
      />
    </>
  );
};

export default TableBase;
