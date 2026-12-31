export interface CartaoCreditoType {
  id?: number;
  descricao: string;
  idBanco?: number | null;
  bancoDescricao?: string;
  bancoCor?: string;
  limite: number | string;
  diaFechamento: number;
  diaVencimento: number;
  idContaPagamento?: number | null;
  descricaoContaPagamento?: string;
  ativo?: boolean;
  limiteUsado?: number;
  limiteDisponivel?: number;
}

export interface CompraCartaoType {
  id?: number;
  idCartao: number;
  descricao: string;
  idCategoria: number;
  descricaoCategoria?: string;
  dataCompra: string;
  valorTotal: number | string;
  quantidadeParcelas?: number;
  parcelado?: boolean;
}

export interface FaturaCartaoItemType {
  idParcela: number;
  idCompra: number;
  dataCompra: string;
  descricao: string;
  idCategoria: number;
  descricaoCategoria?: string;
  corCategoria?: string;
  iconeCategoria?: string;
  numeroParcela: number;
  totalParcelas: number;
  valor: number;
  valorTotalCompra: number;
  quantidadeParcelas: number;
  idCobrancaRecorrente?: number | null;
}

export interface FaturaCartaoPagamentoType {
  id: number;
  data: string;
  valor: number;
  idConta: number;
  descricaoConta: string;
}

export interface FaturaCartaoType {
  id: number;
  idCartao: number;
  descricaoCartao: string;
  competencia: string;
  dataFechamento: string;
  dataVencimento: string;
  dataPagamento?: string;
  idConta?: number;
  descricaoConta?: string;
  valorPago: number;
  saldoAberto: number;
  valorTotal: number;
  status: string;
  limite: number;
  limiteUsado: number;
  limiteDisponivel: number;
  idContaPagamento?: number;
  itens: FaturaCartaoItemType[];
  pagamentos: FaturaCartaoPagamentoType[];
}

export interface FaturaPagamentoType {
  dataPagamento: string;
  idConta: number;
  valor: number;
}

export interface FaturaCartaoResumoType {
  id: number;
  idCartao: number;
  descricaoCartao: string;
  competencia: string;
  dataFechamento: string;
  dataVencimento: string;
  dataPagamento?: string;
  valorTotal: number;
  valorPago: number;
  saldoAberto: number;
  status: string;
}

export interface FaturaCartaoDashboardType {
  totalFaturas: number;
  faturas: FaturaCartaoResumoType[];
  faturasAbertas: FaturaCartaoResumoType[];
}

export interface CobrancaRecorrenteCartaoType {
  id?: number;
  idCartao: number;
  descricao: string;
  idCategoria: number;
  descricaoCategoria?: string;
  valor: number | string;
  diaCobranca: number;
  dataInicio: string;
  dataFim?: string | null;
  ativo?: boolean;
  competenciaValor?: string | null;
}

export interface CobrancaRecorrenteReajusteType {
  valor: number;
  competencia: string;
}
