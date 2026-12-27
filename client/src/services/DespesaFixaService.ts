import { DespesaFixaType } from "../Types/DespesaFixaType";
import Api from "./Api";

const obterMensagemErro = (error: unknown, fallback: string): string => {
  const resposta = (error as { response?: { data?: string } })?.response?.data;
  return typeof resposta === "string" && resposta.trim() ? resposta : fallback;
};

export const Create = async (despesaFixa: DespesaFixaType): Promise<DespesaFixaType> => {
  try {
    const response = await Api.post("/DespesaFixa/create", despesaFixa);
    return response.data;
  } catch (error) {
    throw new Error(obterMensagemErro(error, "Erro ao criar despesa fixa."));
  }
};

export const Update = async (despesaFixa: DespesaFixaType): Promise<string> => {
  try {
    const response = await Api.put(`/DespesaFixa/update/${despesaFixa.id}`, despesaFixa);
    return response.data;
  } catch (error) {
    throw new Error(obterMensagemErro(error, "Erro ao atualizar despesa fixa."));
  }
};

export const Delete = async (id: number): Promise<unknown> => {
  try {
    const response = await Api.delete(`/DespesaFixa/delete/${id}`);
    return response.data;
  } catch (error) {
    throw new Error(obterMensagemErro(error, "Erro ao deletar despesa fixa."));
  }
};

export const GetAll = async (): Promise<DespesaFixaType[]> => {
  try {
    const response = await Api.get("/DespesaFixa/getAll");
    return response.data;
  } catch (error) {
    throw new Error(obterMensagemErro(error, "Erro ao recuperar despesas fixas."));
  }
};

export const Desativar = async (id: number, removerMesVigente: boolean): Promise<unknown> => {
  try {
    const response = await Api.post(`/DespesaFixa/desativar/${id}`, { removerMesVigente });
    return response.data;
  } catch (error) {
    throw new Error(obterMensagemErro(error, "Erro ao desativar despesa fixa."));
  }
};

export const Reativar = async (id: number): Promise<unknown> => {
  try {
    const response = await Api.post(`/DespesaFixa/reativar/${id}`);
    return response.data;
  } catch (error) {
    throw new Error(obterMensagemErro(error, "Erro ao reativar despesa fixa."));
  }
};
