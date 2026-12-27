import { useState, useEffect } from "react";
import { Button, Empty, Input, Pagination } from "antd";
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

const PAGE_SIZE = 10;

function isHiddenColumn<T>(col: ColumnType<T>) {
  return Boolean((col as ColumnType<T> & { hidden?: boolean }).hidden);
}

function isActionColumn<T>(col: ColumnType<T>) {
  return col.dataIndex === "action" || col.title === "Ações";
}

function columnLabel<T>(col: ColumnType<T>) {
  return typeof col.title === "string" ? col.title : "";
}

function readCellValue<T extends object>(col: ColumnType<T>, record: T) {
  const dataIndex = col.dataIndex;
  if (dataIndex == null) return undefined;
  if (Array.isArray(dataIndex)) {
    return dataIndex.reduce<unknown>((acc, key) => {
      if (acc == null || typeof acc !== "object") return undefined;
      return (acc as Record<string | number, unknown>)[key];
    }, record);
  }
  return record[dataIndex as keyof T];
}

function renderCell<T extends object>(col: ColumnType<T>, record: T, index: number) {
  const value = readCellValue(col, record);
  if (col.render) {
    const rendered = col.render(value, record, index);
    if (
      rendered &&
      typeof rendered === "object" &&
      !Array.isArray(rendered) &&
      "children" in rendered &&
      !("type" in rendered)
    ) {
      return (rendered as { children?: React.ReactNode }).children ?? null;
    }
    return rendered as React.ReactNode;
  }
  if (value == null || value === "") return "—";
  if (typeof value === "boolean") return value ? "Sim" : "Não";
  return String(value);
}

function rowKey<T extends object>(record: T, index: number) {
  const candidate = record as T & { key?: React.Key; id?: React.Key };
  if (candidate.key != null) return String(candidate.key);
  if (candidate.id != null) return String(candidate.id);
  return String(index);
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
  const [page, setPage] = useState(1);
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
    setPage(1);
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

  const visibleColumns = columnsData.filter((col) => !isHiddenColumn(col));
  const actionColumn = visibleColumns.find(isActionColumn);
  const dataColumns = visibleColumns.filter((col) => !isActionColumn(col));
  const primaryColumn =
    dataColumns.find((col) => col.dataIndex === "descricao") ?? dataColumns[0];
  const detailColumns = dataColumns.filter((col) => col !== primaryColumn);
  const pageCount = Math.max(1, Math.ceil(filteredData.length / PAGE_SIZE));
  const currentPage = Math.min(page, pageCount);
  const pageRows = filteredData.slice((currentPage - 1) * PAGE_SIZE, currentPage * PAGE_SIZE);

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
      {isMobile ? (
        <div className="list-cards">
          {pageRows.length === 0 ? (
            <Empty image={Empty.PRESENTED_IMAGE_SIMPLE} />
          ) : (
            pageRows.map((record, index) => {
              const absoluteIndex = (currentPage - 1) * PAGE_SIZE + index;
              return (
                <article className="list-card" key={rowKey(record, absoluteIndex)}>
                  <div className="list-card-head">
                    <div className="list-card-title">
                      {primaryColumn ? renderCell(primaryColumn, record, absoluteIndex) : null}
                    </div>
                    {actionColumn ? (
                      <div className="list-card-actions">
                        {renderCell(actionColumn, record, absoluteIndex)}
                      </div>
                    ) : null}
                  </div>
                  {detailColumns.length > 0 ? (
                    <dl className="list-card-fields">
                      {detailColumns.map((col, colIndex) => (
                        <div className="list-card-field" key={String(col.key ?? col.dataIndex ?? colIndex)}>
                          <dt>{columnLabel(col)}</dt>
                          <dd>{renderCell(col, record, absoluteIndex)}</dd>
                        </div>
                      ))}
                    </dl>
                  ) : null}
                </article>
              );
            })
          )}
          <Pagination
            className="list-cards-pagination"
            current={currentPage}
            pageSize={PAGE_SIZE}
            total={filteredData.length}
            onChange={setPage}
            size="small"
            showSizeChanger={false}
            hideOnSinglePage={false}
          />
        </div>
      ) : (
        <Table<T>
          className="clean-table"
          scroll={{ x: "max-content" }}
          columns={columnsData}
          dataSource={filteredData}
          size="small"
          showSorterTooltip={{ target: "sorter-icon" }}
          pagination={{ pageSize: PAGE_SIZE }}
        />
      )}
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
