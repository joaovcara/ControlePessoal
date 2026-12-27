import Api from "./Api";
import { AjusteContaType, FluxoCaixaType, TransferenciaContaType } from "../Types/FluxoCaixaType";

const obterMensagemErro = (error: unknown, fallback: string) => {
  const mensagem = (error as { response?: { data?: string } })?.response?.data;
  return typeof mensagem === "string" ? mensagem : fallback;
};

export const GetFluxoCaixa = async (competencia: string, idConta?: number): Promise<FluxoCaixaType> => {
  try {
    const response = await Api.get("/FluxoCaixa", {
      params: {
        competencia,
        ...(idConta ? { idConta } : {}),
      },
    });
    return response.data;
  } catch (error) {
    throw new Error(obterMensagemErro(error, "Erro ao recuperar fluxo de caixa."));
  }
};

export const CreateAjuste = async (ajuste: AjusteContaType): Promise<void> => {
  try {
    await Api.post("/FluxoCaixa/ajuste", ajuste);
  } catch (error) {
    throw new Error(obterMensagemErro(error, "Erro ao registrar ajuste."));
  }
};

export const DeleteAjuste = async (id: number): Promise<void> => {
  try {
    await Api.delete(`/FluxoCaixa/ajuste/${id}`);
  } catch (error) {
    throw new Error(obterMensagemErro(error, "Erro ao excluir ajuste."));
  }
};

export const CreateTransferencia = async (transferencia: TransferenciaContaType): Promise<void> => {
  try {
    await Api.post("/FluxoCaixa/transferencia", transferencia);
  } catch (error) {
    throw new Error(obterMensagemErro(error, "Erro ao registrar transferência."));
  }
};

export const DeleteTransferencia = async (id: number): Promise<void> => {
  try {
    await Api.delete(`/FluxoCaixa/transferencia/${id}`);
  } catch (error) {
    throw new Error(obterMensagemErro(error, "Erro ao excluir transferência."));
  }
};
