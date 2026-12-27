import { useCallback, useEffect, useState } from "react";
import { Button, Modal, Space, Tooltip } from "antd";
import { ArrowLeftOutlined, PauseCircleOutlined, PlayCircleOutlined, RetweetOutlined } from "@ant-design/icons";
import Pagina from "../../Layout/Pagina/Pagina";
import { DespesaFixaType } from "../../Types/DespesaFixaType";
import { useLoading } from "../../contexts/PaginaContext";
import { useDespesaFixa } from "../../contexts/DespesaFixaContext";
import columns from "./DespesaFixaData";
import TableActions from "../../components/Table/TableActions";
import ModalConfirm from "../../components/Modal/ModalConfirm";
import DespesaFixaForm from "./DespesaFixaForm";
import { handleDownloadCSV } from "../../utils/ExportToCsv";
import { useMediaQuery } from "react-responsive";

interface DespesaFixaProps {
  onVoltar: () => void;
}

export default function DespesaFixa({ onVoltar }: DespesaFixaProps) {
  const { getAll, delete: deleteDespesaFixa, desativar, reativar } = useDespesaFixa();
  const { setLoading } = useLoading();
  const [despesasFixas, setDespesasFixas] = useState<DespesaFixaType[]>([]);
  const [isModalOpen, setIsModalOpen] = useState(false);
  const [editingDespesaFixa, setEditingDespesaFixa] = useState<DespesaFixaType | undefined>(undefined);
  const [isModalConfirmOpen, setIsModalConfirmOpen] = useState(false);
  const [despesaFixaToDelete, setDespesaFixaToDelete] = useState<DespesaFixaType | undefined>(undefined);
  const [despesaFixaToDesativar, setDespesaFixaToDesativar] = useState<DespesaFixaType | undefined>(undefined);
  const isMobile = useMediaQuery({ maxWidth: 768 });

  const fetchDespesasFixas = useCallback(async () => {
    setLoading(true);
    const dados = await getAll();
    setDespesasFixas(
      dados.map((despesaFixa) => ({
        ...despesaFixa,
        key: despesaFixa.id,
      }))
    );
    setLoading(false);
  }, [getAll, setLoading]);

  useEffect(() => {
    fetchDespesasFixas();
  }, [fetchDespesasFixas]);

  const handleModalClose = () => {
    setIsModalOpen(false);
    setEditingDespesaFixa(undefined);
    fetchDespesasFixas();
  };

  const handleConfirmDeleteModal = async () => {
    if (despesaFixaToDelete?.id) {
      await deleteDespesaFixa(despesaFixaToDelete.id);
      setIsModalConfirmOpen(false);
      setDespesaFixaToDelete(undefined);
      fetchDespesasFixas();
    }
  };

  const handleDesativar = async (removerMesVigente: boolean) => {
    if (despesaFixaToDesativar?.id) {
      await desativar(despesaFixaToDesativar.id, removerMesVigente);
      setDespesaFixaToDesativar(undefined);
      fetchDespesasFixas();
    }
  };

  const handleReativar = async (despesaFixa: DespesaFixaType) => {
    if (despesaFixa.id) {
      await reativar(despesaFixa.id);
      fetchDespesasFixas();
    }
  };

  return (
    <>
      <div style={{ margin: "20px 20px 0", marginInline: isMobile ? 20 : 80 }}>
        <Button icon={<ArrowLeftOutlined />} onClick={onVoltar}>
          Voltar para despesas
        </Button>
      </div>
      <Pagina<DespesaFixaType>
        pageTitle="Despesas Fixas"
        pageIcon={<RetweetOutlined />}
        dataSource={despesasFixas}
        columns={columns.map((col) => {
          if ("dataIndex" in col && col.dataIndex === "action") {
            return {
              ...col,
              render: (_, record) => (
                <Space>
                  <TableActions
                    actions={["edit", "delete"]}
                    onEdit={() => {
                      setEditingDespesaFixa(record);
                      setIsModalOpen(true);
                    }}
                    onDelete={() => {
                      setDespesaFixaToDelete(record);
                      setIsModalConfirmOpen(true);
                    }}
                  />
                  {record.ativo ? (
                    <Tooltip title="Desativar">
                      <Button
                        type="text"
                        icon={<PauseCircleOutlined style={{ fontSize: "18px", color: "gray" }} />}
                        onClick={() => setDespesaFixaToDesativar(record)}
                      />
                    </Tooltip>
                  ) : (
                    <Tooltip title="Reativar">
                      <Button
                        type="text"
                        icon={<PlayCircleOutlined style={{ fontSize: "18px", color: "gray" }} />}
                        onClick={() => handleReativar(record)}
                      />
                    </Tooltip>
                  )}
                </Space>
              ),
            };
          }
          return col;
        })}
        tituloAcaoIncluir="Cadastro de Despesa Fixa"
        formulario={<DespesaFixaForm onClose={handleModalClose} initialValues={editingDespesaFixa} />}
        isModalOpen={isModalOpen}
        setIsModalOpen={(open) => {
          if (!open) {
            setEditingDespesaFixa(undefined);
          }
          setIsModalOpen(open);
        }}
        modalWidth="40%"
        onDownload={() => handleDownloadCSV(despesasFixas, columns, "Despesas Fixas")}
      />
      <ModalConfirm
        title="Deletar Despesa Fixa"
        visible={isModalConfirmOpen}
        onConfirm={handleConfirmDeleteModal}
        onCancel={() => {
          setDespesaFixaToDelete(undefined);
          setIsModalConfirmOpen(false);
        }}
        text={`Deseja realmente deletar a despesa fixa ${despesaFixaToDelete?.descricao ?? ""}?`}
      />
      <Modal
        title="Desativar despesa fixa"
        open={!!despesaFixaToDesativar}
        onCancel={() => setDespesaFixaToDesativar(undefined)}
        footer={[
          <Button key="cancel" onClick={() => setDespesaFixaToDesativar(undefined)}>
            Cancelar
          </Button>,
          <Button key="keep" onClick={() => handleDesativar(false)}>
            Manter mês vigente
          </Button>,
          <Button key="remove" type="primary" danger onClick={() => handleDesativar(true)}>
            Remover mês vigente
          </Button>,
        ]}
      >
        <p>
          A despesa {despesaFixaToDesativar?.descricao ?? ""} deixará de ser projetada nos meses seguintes.
          O que deve acontecer com a projeção pendente do mês vigente?
        </p>
      </Modal>
    </>
  );
}
