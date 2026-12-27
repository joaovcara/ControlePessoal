export interface DocumentoFinanceiroType {
  id: number;
  dataDocumento: string;
  numeroDocumento: string;
  descricao: string;
  idCategoria: number;
  descricaoCategoria: string;
  corCategoria?: string;
  iconeCategoria?: string;
  valor: number;
  dataVencimento: string;
  dataPagamento?: string;
  idDespesaFixa?: number;
  competencia?: string;
  ajustadoManualmente?: boolean;
  origem?: string;
  idConta?: number;
  descricaoConta?: string;
  idParcelamento?: string;
  numeroParcela?: number;
  totalParcelas?: number;
  quantidadeParcelas?: number;
  parcelado?: boolean;
}