import Api from "./Api";
import {
  CartaoCreditoType,
  CobrancaRecorrenteCartaoType,
  CobrancaRecorrenteReajusteType,
  CompraCartaoType,
  FaturaCartaoDashboardType,
  FaturaCartaoType,
  FaturaPagamentoType,
} from "../Types/CartaoCreditoType";

const obterMensagemErro = (error: unknown, fallback: string) => {
  const mensagem = (error as { response?: { data?: string } })?.response?.data;
  return typeof mensagem === "string" ? mensagem : fallback;
};

export const CreateCartao = async (cartao: CartaoCreditoType): Promise<void> => {
  try {
    await Api.post("/CartaoCredito/create", cartao);
  } catch (error) {
    throw new Error(obterMensagemErro(error, "Erro ao criar cartão."));
  }
};

export const UpdateCartao = async (cartao: CartaoCreditoType): Promise<void> => {
  try {
    await Api.put(`/CartaoCredito/update/${cartao.id}`, cartao);
  } catch (error) {
    throw new Error(obterMensagemErro(error, "Erro ao atualizar cartão."));
  }
};

export const DeleteCartao = async (id: number): Promise<void> => {
  try {
    await Api.delete(`/CartaoCredito/delete/${id}`);
  } catch (error) {
    throw new Error(obterMensagemErro(error, "Erro ao deletar cartão."));
  }
};

export const GetCartoes = async (): Promise<CartaoCreditoType[]> => {
  try {
    const response = await Api.get("/CartaoCredito/getAll");
    return response.data;
  } catch (error) {
    throw new Error(obterMensagemErro(error, "Erro ao recuperar cartões."));
  }
};

export const CreateCompra = async (compra: CompraCartaoType): Promise<void> => {
  try {
    await Api.post("/CompraCartao/create", compra);
  } catch (error) {
    throw new Error(obterMensagemErro(error, "Erro ao criar compra."));
  }
};

export const UpdateCompra = async (compra: CompraCartaoType): Promise<void> => {
  try {
    await Api.put(`/CompraCartao/update/${compra.id}`, compra);
  } catch (error) {
    throw new Error(obterMensagemErro(error, "Erro ao atualizar compra."));
  }
};

export const DeleteCompra = async (id: number): Promise<void> => {
  try {
    await Api.delete(`/CompraCartao/delete/${id}`);
  } catch (error) {
    throw new Error(obterMensagemErro(error, "Erro ao deletar compra."));
  }
};

export const GetCompraById = async (id: number): Promise<CompraCartaoType> => {
  try {
    const response = await Api.get(`/CompraCartao/getById/${id}`);
    return response.data;
  } catch (error) {
    throw new Error(obterMensagemErro(error, "Erro ao recuperar compra."));
  }
};

export const GetFatura = async (idCartao: number, competencia: string): Promise<FaturaCartaoType> => {
  try {
    const response = await Api.get("/FaturaCartao", {
      params: { idCartao, competencia },
    });
    return response.data;
  } catch (error) {
    throw new Error(obterMensagemErro(error, "Erro ao recuperar fatura."));
  }
};

export const GetFaturaDashboard = async (competencia: string): Promise<FaturaCartaoDashboardType> => {
  try {
    const response = await Api.get("/FaturaCartao/dashboard", {
      params: { competencia },
    });
    return response.data;
  } catch (error) {
    throw new Error(obterMensagemErro(error, "Erro ao recuperar faturas."));
  }
};

export const PagarFatura = async (id: number, pagamento: FaturaPagamentoType): Promise<void> => {
  try {
    await Api.post(`/FaturaCartao/pagamento/${id}`, pagamento);
  } catch (error) {
    throw new Error(obterMensagemErro(error, "Erro ao pagar fatura."));
  }
};

export const EstornarPagamentoFatura = async (idFatura: number, idMovimento: number): Promise<void> => {
  try {
    await Api.post(`/FaturaCartao/pagamento/${idFatura}/estornar/${idMovimento}`);
  } catch (error) {
    throw new Error(obterMensagemErro(error, "Erro ao estornar pagamento."));
  }
};

export const GetCobrancasRecorrentes = async (idCartao: number): Promise<CobrancaRecorrenteCartaoType[]> => {
  try {
    const response = await Api.get(`/CobrancaRecorrenteCartao/getByCartao/${idCartao}`);
    return response.data;
  } catch (error) {
    throw new Error(obterMensagemErro(error, "Erro ao recuperar cobranças recorrentes."));
  }
};

export const CreateCobrancaRecorrente = async (cobranca: CobrancaRecorrenteCartaoType): Promise<void> => {
  try {
    await Api.post("/CobrancaRecorrenteCartao/create", cobranca);
  } catch (error) {
    throw new Error(obterMensagemErro(error, "Erro ao criar cobrança recorrente."));
  }
};

export const UpdateCobrancaRecorrente = async (cobranca: CobrancaRecorrenteCartaoType): Promise<void> => {
  try {
    await Api.put(`/CobrancaRecorrenteCartao/update/${cobranca.id}`, cobranca);
  } catch (error) {
    throw new Error(obterMensagemErro(error, "Erro ao atualizar cobrança recorrente."));
  }
};

export const DeleteCobrancaRecorrente = async (id: number): Promise<void> => {
  try {
    await Api.delete(`/CobrancaRecorrenteCartao/delete/${id}`);
  } catch (error) {
    throw new Error(obterMensagemErro(error, "Erro ao deletar cobrança recorrente."));
  }
};

export const ReajustarCobrancaRecorrente = async (id: number, reajuste: CobrancaRecorrenteReajusteType): Promise<void> => {
  try {
    await Api.post(`/CobrancaRecorrenteCartao/reajustar/${id}`, reajuste);
  } catch (error) {
    throw new Error(obterMensagemErro(error, "Erro ao reajustar cobrança recorrente."));
  }
};

export const DesativarCobrancaRecorrente = async (id: number, removerMesVigente: boolean): Promise<void> => {
  try {
    await Api.post(`/CobrancaRecorrenteCartao/desativar/${id}`, { removerMesVigente });
  } catch (error) {
    throw new Error(obterMensagemErro(error, "Erro ao desativar cobrança recorrente."));
  }
};

export const ReativarCobrancaRecorrente = async (id: number): Promise<void> => {
  try {
    await Api.post(`/CobrancaRecorrenteCartao/reativar/${id}`);
  } catch (error) {
    throw new Error(obterMensagemErro(error, "Erro ao reativar cobrança recorrente."));
  }
};
