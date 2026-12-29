import { useCallback, useEffect, useState } from "react";
import { Button, Modal, Space, Table, Tag, Tooltip } from "antd";
import {
  DeleteFilled,
  EditFilled,
  PauseCircleOutlined,
  PlayCircleOutlined,
  PlusOutlined,
  RiseOutlined,
} from "@ant-design/icons";
import { useMediaQuery } from "react-responsive";
import { CobrancaRecorrenteCartaoType } from "../../Types/CartaoCreditoType";
import { useCartaoCredito } from "../../contexts/CartaoCreditoContext";
import { formatDate } from "../../utils/FormatDate";
import ModalLayout from "../../components/Modal/ModalLayout";
import ModalConfirm from "../../components/Modal/ModalConfirm";
import CobrancaRecorrenteForm from "./CobrancaRecorrenteForm";
import CobrancaRecorrenteReajusteForm from "./CobrancaRecorrenteReajusteForm";

interface CobrancaRecorrenteListaProps {
  idCartao: number;
  cartaoAtivo: boolean;
}

const formatCurrency = (value: number) => `R$ ${Number(value ?? 0).toFixed(2).replace(".", ",")}`;

export default function CobrancaRecorrenteLista({ idCartao, cartaoAtivo }: CobrancaRecorrenteListaProps) {
  const {
    getCobrancasRecorrentes,
    deleteCobrancaRecorrente,
    desativarCobrancaRecorrente,
    reativarCobrancaRecorrente,
  } = useCartaoCredito();
  const isMobile = useMediaQuery({ maxWidth: 768 });
  const [cobrancas, setCobrancas] = useState<CobrancaRecorrenteCartaoType[]>([]);
  const [isModalFormOpen, setIsModalFormOpen] = useState(false);
  const [editing, setEditing] = useState<CobrancaRecorrenteCartaoType | undefined>(undefined);
  const [reajuste, setReajuste] = useState<CobrancaRecorrenteCartaoType | undefined>(undefined);
  const [toDelete, setToDelete] = useState<CobrancaRecorrenteCartaoType | undefined>(undefined);
  const [toDesativar, setToDesativar] = useState<CobrancaRecorrenteCartaoType | undefined>(undefined);

  const fetchCobrancas = useCallback(async () => {
    setCobrancas(await getCobrancasRecorrentes(idCartao));
  }, [getCobrancasRecorrentes, idCartao]);

  useEffect(() => {
    fetchCobrancas();
  }, [fetchCobrancas]);

  const handleDesativar = async (removerMesVigente: boolean) => {
    if (toDesativar?.id) {
      await desativarCobrancaRecorrente(toDesativar.id, removerMesVigente);
      setToDesativar(undefined);
      fetchCobrancas();
    }
  };

  const columns = [
    {
      title: "Descrição",
      dataIndex: "descricao",
    },
    {
      title: "Categoria",
      dataIndex: "descricaoCategoria",
    },
    {
      title: "Valor",
      dataIndex: "valor",
      render: (value: number) => formatCurrency(value),
    },
    {
      title: "Dia",
      dataIndex: "diaCobranca",
    },
    {
      title: "Início",
      dataIndex: "dataInicio",
      render: (value: string) => formatDate(value),
    },
    {
      title: "Vigência",
      dataIndex: "competenciaValor",
      render: (value?: string | null) => (value ? formatDate(value) : "-"),
    },
    {
      title: "Status",
      dataIndex: "ativo",
      render: (ativo: boolean) => <Tag color={ativo ? "green" : "default"}>{ativo ? "Ativa" : "Inativa"}</Tag>,
    },
    {
      title: "Ações",
      dataIndex: "action",
      align: "center" as const,
      render: (_: unknown, record: CobrancaRecorrenteCartaoType) => (
        <Space>
          <Tooltip title="Editar">
            <Button
              type="text"
              icon={<EditFilled style={{ fontSize: "18px", color: "gray" }} />}
              onClick={() => {
                setEditing(record);
                setIsModalFormOpen(true);
              }}
            />
          </Tooltip>
          {record.ativo && (
            <Tooltip title="Reajustar">
              <Button
                type="text"
                icon={<RiseOutlined style={{ fontSize: "18px", color: "gray" }} />}
                onClick={() => setReajuste(record)}
              />
            </Tooltip>
          )}
          {record.ativo ? (
            <Tooltip title="Desativar">
              <Button
                type="text"
                icon={<PauseCircleOutlined style={{ fontSize: "18px", color: "gray" }} />}
                onClick={() => setToDesativar(record)}
              />
            </Tooltip>
          ) : (
            <Tooltip title="Reativar">
              <Button
                type="text"
                icon={<PlayCircleOutlined style={{ fontSize: "18px", color: "gray" }} />}
                onClick={async () => {
                  if (record.id) {
                    await reativarCobrancaRecorrente(record.id);
                    fetchCobrancas();
                  }
                }}
              />
            </Tooltip>
          )}
          <Tooltip title="Excluir">
            <Button
              type="text"
              icon={<DeleteFilled style={{ fontSize: "18px", color: "gray" }} />}
              onClick={() => setToDelete(record)}
            />
          </Tooltip>
        </Space>
      ),
    },
  ];

  return (
    <>
      <div style={{ display: "flex", justifyContent: "flex-end", marginBottom: 12 }}>
        <Button
          type="primary"
          icon={<PlusOutlined />}
          disabled={!cartaoAtivo}
          onClick={() => {
            setEditing(undefined);
            setIsModalFormOpen(true);
          }}
        >
          Nova cobrança
        </Button>
      </div>
      <Table
        rowKey="id"
        dataSource={cobrancas}
        columns={columns}
        pagination={{ pageSize: 8 }}
        scroll={{ x: true }}
        size={isMobile ? "small" : "middle"}
      />
      <ModalLayout
        open={isModalFormOpen}
        onClose={() => {
          setIsModalFormOpen(false);
          setEditing(undefined);
          fetchCobrancas();
        }}
        titulo={editing ? "Editar cobrança recorrente" : "Cadastro de cobrança recorrente"}
        formulario={
          <CobrancaRecorrenteForm
            idCartao={idCartao}
            initialValues={editing}
            onClose={() => {
              setIsModalFormOpen(false);
              setEditing(undefined);
              fetchCobrancas();
            }}
          />
        }
        width={480}
      />
      <ModalLayout
        open={!!reajuste}
        onClose={() => {
          setReajuste(undefined);
          fetchCobrancas();
        }}
        titulo="Reajustar cobrança recorrente"
        formulario={
          reajuste ? (
            <CobrancaRecorrenteReajusteForm
              cobranca={reajuste}
              onClose={() => {
                setReajuste(undefined);
                fetchCobrancas();
              }}
            />
          ) : null
        }
        width={420}
      />
      <ModalConfirm
        title="Excluir cobrança recorrente"
        visible={!!toDelete}
        onConfirm={async () => {
          if (toDelete?.id) {
            await deleteCobrancaRecorrente(toDelete.id);
            setToDelete(undefined);
            fetchCobrancas();
          }
        }}
        onCancel={() => setToDelete(undefined)}
        text={`Deseja realmente excluir a cobrança ${toDelete?.descricao ?? ""}?`}
      />
      <Modal
        title="Desativar cobrança recorrente"
        open={!!toDesativar}
        onCancel={() => setToDesativar(undefined)}
        footer={[
          <Button key="cancel" onClick={() => setToDesativar(undefined)}>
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
          A cobrança {toDesativar?.descricao ?? ""} deixará de ser lançada nos meses seguintes. O que deve
          acontecer com o lançamento pendente do mês vigente?
        </p>
      </Modal>
    </>
  );
}
