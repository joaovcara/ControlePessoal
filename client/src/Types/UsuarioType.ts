export interface UsuarioType {
    id?: number;
    nome: string;
    usuario?: string;
    email: string;
    dataCadastro?: string;
    ativo: boolean;
  }

export interface UsuarioPerfilType {
  id: number;
  nome: string;
  usuario: string;
  email: string;
  dataCadastro: string;
  ativo: boolean;
}

export interface PerfilUpdateType {
  nome: string;
  usuario: string;
  email: string;
}

export interface ChangePasswordType {
  senhaAtual: string;
  novaSenha: string;
  confirmacaoSenha: string;
}
  