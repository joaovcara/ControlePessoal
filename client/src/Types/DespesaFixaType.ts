export interface DespesaFixaType {
  id?: number;
  descricao: string;
  idCategoria: number;
  descricaoCategoria?: string;
  corCategoria?: string;
  iconeCategoria?: string;
  valor: number;
  diaVencimento: number;
  dataInicio: string;
  dataFim?: string;
  ativo: boolean;
}
