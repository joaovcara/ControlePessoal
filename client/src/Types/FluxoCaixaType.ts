export interface MovimentacaoContaType {
  id: number;
  idConta: number;
  descricaoConta?: string;
  data: string;
  valor: number;
  tipo: string;
  descricao: string;
  idDocumentoFinanceiro?: number;
  idTransferenciaConta?: number;
  entrada: boolean;
}

export interface FluxoCaixaType {
  saldoAnterior: number;
  entradas: number;
  saidas: number;
  saldoFinal: number;
  movimentos: MovimentacaoContaType[];
}

export interface AjusteContaType {
  idConta: number;
  data: string;
  valor: number | string;
  tipo: string;
  descricao: string;
}

export interface TransferenciaContaType {
  idContaOrigem: number;
  idContaDestino: number;
  data: string;
  valor: number | string;
  descricao: string;
}
