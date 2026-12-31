import { createContext, useContext, ReactNode } from "react";
import { notification } from "antd";
import {
  CartaoCreditoType,
  CobrancaRecorrenteCartaoType,
  CobrancaRecorrenteReajusteType,
  CompraCartaoType,
  FaturaCartaoDashboardType,
  FaturaCartaoType,
  FaturaPagamentoType,
} from "../Types/CartaoCreditoType";
import {
  CreateCartao,
  CreateCobrancaRecorrente,
  CreateCompra,
  DeleteCartao,
  DeleteCobrancaRecorrente,
  DeleteCompra,
  DesativarCobrancaRecorrente,
  GetCartoes,
  GetCobrancasRecorrentes,
  GetCompraById,
  GetFatura,
  GetFaturaDashboard,
  PagarFatura,
  EstornarPagamentoFatura,
  ReajustarCobrancaRecorrente,
  ReativarCobrancaRecorrente,
  UpdateCartao,
  UpdateCobrancaRecorrente,
  UpdateCompra,
} from "../services/CartaoCreditoService";

interface CartaoCreditoContextProps {
  createCartao: (cartao: CartaoCreditoType) => Promise<boolean>;
  updateCartao: (cartao: CartaoCreditoType) => Promise<boolean>;
  deleteCartao: (id: number) => Promise<boolean>;
  getCartoes: () => Promise<CartaoCreditoType[]>;
  createCompra: (compra: CompraCartaoType) => Promise<boolean>;
  updateCompra: (compra: CompraCartaoType) => Promise<boolean>;
  deleteCompra: (id: number) => Promise<boolean>;
  getCompraById: (id: number) => Promise<CompraCartaoType | undefined>;
  getFatura: (idCartao: number, competencia: string) => Promise<FaturaCartaoType | undefined>;
  getDashboard: (competencia: string) => Promise<FaturaCartaoDashboardType>;
  pagarFatura: (id: number, pagamento: FaturaPagamentoType) => Promise<boolean>;
  estornarPagamentoFatura: (idFatura: number, idMovimento: number) => Promise<boolean>;
  getCobrancasRecorrentes: (idCartao: number) => Promise<CobrancaRecorrenteCartaoType[]>;
  createCobrancaRecorrente: (cobranca: CobrancaRecorrenteCartaoType) => Promise<boolean>;
  updateCobrancaRecorrente: (cobranca: CobrancaRecorrenteCartaoType) => Promise<boolean>;
  deleteCobrancaRecorrente: (id: number) => Promise<boolean>;
  reajustarCobrancaRecorrente: (id: number, reajuste: CobrancaRecorrenteReajusteType) => Promise<boolean>;
  desativarCobrancaRecorrente: (id: number, removerMesVigente: boolean) => Promise<boolean>;
  reativarCobrancaRecorrente: (id: number) => Promise<boolean>;
}

const CartaoCreditoContext = createContext<CartaoCreditoContextProps | undefined>(undefined);

const dashboardVazio: FaturaCartaoDashboardType = {
  totalFaturas: 0,
  faturas: [],
  faturasAbertas: [],
};

export const CartaoCreditoProvider = ({ children }: { children: ReactNode }) => {
  const createCartao = async (cartao: CartaoCreditoType): Promise<boolean> => {
    try {
      await CreateCartao(cartao);
      notification.success({ message: "Sucesso", description: "Cartão criado com sucesso" });
      return true;
    } catch (error) {
      notification.error({
        message: "Erro",
        description: error instanceof Error ? error.message : "Erro ao criar cartão!",
      });
      return false;
    }
  };

  const updateCartao = async (cartao: CartaoCreditoType): Promise<boolean> => {
    try {
      await UpdateCartao(cartao);
      notification.success({ message: "Sucesso", description: "Cartão atualizado com sucesso" });
      return true;
    } catch (error) {
      notification.error({
        message: "Erro",
        description: error instanceof Error ? error.message : "Erro ao atualizar cartão!",
      });
      return false;
    }
  };

  const deleteCartao = async (id: number): Promise<boolean> => {
    try {
      await DeleteCartao(id);
      notification.success({ message: "Sucesso", description: "Cartão deletado com sucesso" });
      return true;
    } catch (error) {
      notification.error({
        message: "Erro",
        description: error instanceof Error ? error.message : "Erro ao deletar cartão!",
      });
      return false;
    }
  };

  const getCartoes = async (): Promise<CartaoCreditoType[]> => {
    try {
      return await GetCartoes();
    } catch (error) {
      notification.error({
        message: "Erro",
        description: error instanceof Error ? error.message : "Erro ao recuperar cartões!",
      });
      return [];
    }
  };

  const createCompra = async (compra: CompraCartaoType): Promise<boolean> => {
    try {
      await CreateCompra(compra);
      notification.success({ message: "Sucesso", description: "Compra cadastrada com sucesso" });
      return true;
    } catch (error) {
      notification.error({
        message: "Erro",
        description: error instanceof Error ? error.message : "Erro ao criar compra!",
      });
      return false;
    }
  };

  const updateCompra = async (compra: CompraCartaoType): Promise<boolean> => {
    try {
      await UpdateCompra(compra);
      notification.success({ message: "Sucesso", description: "Compra atualizada com sucesso" });
      return true;
    } catch (error) {
      notification.error({
        message: "Erro",
        description: error instanceof Error ? error.message : "Erro ao atualizar compra!",
      });
      return false;
    }
  };

  const deleteCompra = async (id: number): Promise<boolean> => {
    try {
      await DeleteCompra(id);
      notification.success({ message: "Sucesso", description: "Compra deletada com sucesso" });
      return true;
    } catch (error) {
      notification.error({
        message: "Erro",
        description: error instanceof Error ? error.message : "Erro ao deletar compra!",
      });
      return false;
    }
  };

  const getCompraById = async (id: number): Promise<CompraCartaoType | undefined> => {
    try {
      return await GetCompraById(id);
    } catch (error) {
      notification.error({
        message: "Erro",
        description: error instanceof Error ? error.message : "Erro ao recuperar compra!",
      });
      return undefined;
    }
  };

  const getFatura = async (idCartao: number, competencia: string): Promise<FaturaCartaoType | undefined> => {
    try {
      return await GetFatura(idCartao, competencia);
    } catch (error) {
      notification.error({
        message: "Erro",
        description: error instanceof Error ? error.message : "Erro ao recuperar fatura!",
      });
      return undefined;
    }
  };

  const getDashboard = async (competencia: string): Promise<FaturaCartaoDashboardType> => {
    try {
      return await GetFaturaDashboard(competencia);
    } catch (error) {
      notification.error({
        message: "Erro",
        description: error instanceof Error ? error.message : "Erro ao recuperar faturas!",
      });
      return dashboardVazio;
    }
  };

  const pagarFatura = async (id: number, pagamento: FaturaPagamentoType): Promise<boolean> => {
    try {
      await PagarFatura(id, pagamento);
      notification.success({ message: "Sucesso", description: "Pagamento registrado com sucesso" });
      return true;
    } catch (error) {
      notification.error({
        message: "Erro",
        description: error instanceof Error ? error.message : "Erro ao pagar fatura!",
      });
      return false;
    }
  };

  const estornarPagamentoFatura = async (idFatura: number, idMovimento: number): Promise<boolean> => {
    try {
      await EstornarPagamentoFatura(idFatura, idMovimento);
      notification.success({ message: "Sucesso", description: "Pagamento estornado com sucesso" });
      return true;
    } catch (error) {
      notification.error({
        message: "Erro",
        description: error instanceof Error ? error.message : "Erro ao estornar pagamento!",
      });
      return false;
    }
  };

  const getCobrancasRecorrentes = async (idCartao: number): Promise<CobrancaRecorrenteCartaoType[]> => {
    try {
      return await GetCobrancasRecorrentes(idCartao);
    } catch (error) {
      notification.error({
        message: "Erro",
        description: error instanceof Error ? error.message : "Erro ao recuperar cobranças recorrentes!",
      });
      return [];
    }
  };

  const createCobrancaRecorrente = async (cobranca: CobrancaRecorrenteCartaoType): Promise<boolean> => {
    try {
      await CreateCobrancaRecorrente(cobranca);
      notification.success({ message: "Sucesso", description: "Cobrança recorrente cadastrada com sucesso" });
      return true;
    } catch (error) {
      notification.error({
        message: "Erro",
        description: error instanceof Error ? error.message : "Erro ao criar cobrança recorrente!",
      });
      return false;
    }
  };

  const updateCobrancaRecorrente = async (cobranca: CobrancaRecorrenteCartaoType): Promise<boolean> => {
    try {
      await UpdateCobrancaRecorrente(cobranca);
      notification.success({ message: "Sucesso", description: "Cobrança recorrente atualizada com sucesso" });
      return true;
    } catch (error) {
      notification.error({
        message: "Erro",
        description: error instanceof Error ? error.message : "Erro ao atualizar cobrança recorrente!",
      });
      return false;
    }
  };

  const deleteCobrancaRecorrente = async (id: number): Promise<boolean> => {
    try {
      await DeleteCobrancaRecorrente(id);
      notification.success({ message: "Sucesso", description: "Cobrança recorrente deletada com sucesso" });
      return true;
    } catch (error) {
      notification.error({
        message: "Erro",
        description: error instanceof Error ? error.message : "Erro ao deletar cobrança recorrente!",
      });
      return false;
    }
  };

  const reajustarCobrancaRecorrente = async (id: number, reajuste: CobrancaRecorrenteReajusteType): Promise<boolean> => {
    try {
      await ReajustarCobrancaRecorrente(id, reajuste);
      notification.success({ message: "Sucesso", description: "Cobrança recorrente reajustada com sucesso" });
      return true;
    } catch (error) {
      notification.error({
        message: "Erro",
        description: error instanceof Error ? error.message : "Erro ao reajustar cobrança recorrente!",
      });
      return false;
    }
  };

  const desativarCobrancaRecorrente = async (id: number, removerMesVigente: boolean): Promise<boolean> => {
    try {
      await DesativarCobrancaRecorrente(id, removerMesVigente);
      notification.success({ message: "Sucesso", description: "Cobrança recorrente desativada com sucesso" });
      return true;
    } catch (error) {
      notification.error({
        message: "Erro",
        description: error instanceof Error ? error.message : "Erro ao desativar cobrança recorrente!",
      });
      return false;
    }
  };

  const reativarCobrancaRecorrente = async (id: number): Promise<boolean> => {
    try {
      await ReativarCobrancaRecorrente(id);
      notification.success({ message: "Sucesso", description: "Cobrança recorrente reativada com sucesso" });
      return true;
    } catch (error) {
      notification.error({
        message: "Erro",
        description: error instanceof Error ? error.message : "Erro ao reativar cobrança recorrente!",
      });
      return false;
    }
  };

  return (
    <CartaoCreditoContext.Provider
      value={{
        createCartao,
        updateCartao,
        deleteCartao,
        getCartoes,
        createCompra,
        updateCompra,
        deleteCompra,
        getCompraById,
        getFatura,
        getDashboard,
        pagarFatura,
        estornarPagamentoFatura,
        getCobrancasRecorrentes,
        createCobrancaRecorrente,
        updateCobrancaRecorrente,
        deleteCobrancaRecorrente,
        reajustarCobrancaRecorrente,
        desativarCobrancaRecorrente,
        reativarCobrancaRecorrente,
      }}
    >
      {children}
    </CartaoCreditoContext.Provider>
  );
};

// eslint-disable-next-line react-refresh/only-export-components
export const useCartaoCredito = () => {
  const context = useContext(CartaoCreditoContext);
  if (!context) {
    throw new Error("useCartaoCredito deve ser usado dentro de um CartaoCreditoProvider");
  }
  return context;
};
