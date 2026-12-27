import { createContext, useContext, ReactNode } from "react";
import { notification } from "antd";
import { DespesaFixaType } from "../Types/DespesaFixaType";
import { Create, GetAll, Update, Delete, Desativar, Reativar } from "../services/DespesaFixaService";

interface DespesaFixaContextProps {
  create: (despesaFixa: DespesaFixaType) => Promise<boolean>;
  getAll: () => Promise<DespesaFixaType[]>;
  update: (despesaFixa: DespesaFixaType) => Promise<boolean>;
  delete: (id: number) => Promise<boolean>;
  desativar: (id: number, removerMesVigente: boolean) => Promise<boolean>;
  reativar: (id: number) => Promise<boolean>;
}

const DespesaFixaContext = createContext<DespesaFixaContextProps | undefined>(undefined);

export const DespesaFixaProvider = ({ children }: { children: ReactNode }) => {
  const create = async (despesaFixa: DespesaFixaType): Promise<boolean> => {
    try {
      await Create(despesaFixa);
      notification.success({
        message: "Sucesso",
        description: "Despesa fixa criada com sucesso",
      });
      return true;
    } catch (error) {
      notification.error({
        message: "Erro",
        description: error instanceof Error ? error.message : "Erro ao criar despesa fixa!",
      });
      return false;
    }
  };

  const getAll = async (): Promise<DespesaFixaType[]> => {
    try {
      return await GetAll();
    } catch (error) {
      notification.error({
        message: "Erro",
        description: "Erro ao recuperar despesas fixas!",
      });
      return [];
    }
  };

  const update = async (despesaFixa: DespesaFixaType): Promise<boolean> => {
    try {
      await Update(despesaFixa);
      notification.success({
        message: "Sucesso",
        description: "Despesa fixa atualizada com sucesso",
      });
      return true;
    } catch (error) {
      notification.error({
        message: "Erro",
        description: error instanceof Error ? error.message : "Erro ao atualizar despesa fixa!",
      });
      return false;
    }
  };

  const deleteDespesaFixa = async (id: number): Promise<boolean> => {
    try {
      await Delete(id);
      notification.success({
        message: "Sucesso",
        description: "Despesa fixa deletada com sucesso",
      });
      return true;
    } catch (error) {
      notification.error({
        message: "Erro",
        description: error instanceof Error ? error.message : "Erro ao deletar despesa fixa!",
      });
      return false;
    }
  };

  const desativar = async (id: number, removerMesVigente: boolean): Promise<boolean> => {
    try {
      await Desativar(id, removerMesVigente);
      notification.success({
        message: "Sucesso",
        description: "Despesa fixa desativada com sucesso",
      });
      return true;
    } catch (error) {
      notification.error({
        message: "Erro",
        description: error instanceof Error ? error.message : "Erro ao desativar despesa fixa!",
      });
      return false;
    }
  };

  const reativar = async (id: number): Promise<boolean> => {
    try {
      await Reativar(id);
      notification.success({
        message: "Sucesso",
        description: "Despesa fixa reativada com sucesso",
      });
      return true;
    } catch (error) {
      notification.error({
        message: "Erro",
        description: error instanceof Error ? error.message : "Erro ao reativar despesa fixa!",
      });
      return false;
    }
  };

  return (
    <DespesaFixaContext.Provider
      value={{ create, getAll, update, delete: deleteDespesaFixa, desativar, reativar }}
    >
      {children}
    </DespesaFixaContext.Provider>
  );
};

// eslint-disable-next-line react-refresh/only-export-components
export const useDespesaFixa = () => {
  const context = useContext(DespesaFixaContext);
  if (!context) {
    throw new Error("useDespesaFixa deve ser usado dentro de um DespesaFixaProvider");
  }
  return context;
};
