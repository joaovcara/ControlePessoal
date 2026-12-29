namespace Core.V1.Financeiro.CartaoCredito
{
    public static class CartaoCiclo
    {
        public static DateTime NormalizarCompetencia(DateTime data)
        {
            return new DateTime(data.Year, data.Month, 1);
        }

        public static DateTime CalcularDataNoMes(int ano, int mes, int dia)
        {
            var diaValido = Math.Min(dia, DateTime.DaysInMonth(ano, mes));
            return new DateTime(ano, mes, diaValido);
        }

        public static (DateTime DataFechamento, DateTime DataVencimento, DateTime Competencia) CalcularCicloDaCompra(
            DateTime dataCompra,
            int diaFechamento,
            int diaVencimento)
        {
            var fechamentoMesAtual = CalcularDataNoMes(dataCompra.Year, dataCompra.Month, diaFechamento);
            DateTime dataFechamento;

            if (dataCompra.Date <= fechamentoMesAtual)
            {
                dataFechamento = fechamentoMesAtual;
            }
            else
            {
                var proximoMes = dataCompra.AddMonths(1);
                dataFechamento = CalcularDataNoMes(proximoMes.Year, proximoMes.Month, diaFechamento);
            }

            var dataVencimento = CalcularVencimento(dataFechamento, diaFechamento, diaVencimento);
            return (dataFechamento, dataVencimento, NormalizarCompetencia(dataVencimento));
        }

        public static (DateTime DataFechamento, DateTime DataVencimento) CalcularDatasDaCompetencia(
            DateTime competencia,
            int diaFechamento,
            int diaVencimento)
        {
            var competenciaNormalizada = NormalizarCompetencia(competencia);
            var dataVencimento = CalcularDataNoMes(competenciaNormalizada.Year, competenciaNormalizada.Month, diaVencimento);

            DateTime dataFechamento;
            if (diaVencimento > diaFechamento)
            {
                dataFechamento = CalcularDataNoMes(competenciaNormalizada.Year, competenciaNormalizada.Month, diaFechamento);
            }
            else
            {
                var mesAnterior = competenciaNormalizada.AddMonths(-1);
                dataFechamento = CalcularDataNoMes(mesAnterior.Year, mesAnterior.Month, diaFechamento);
            }

            return (dataFechamento, dataVencimento);
        }

        public static DateTime CalcularCompetenciaParcela(DateTime competenciaPrimeiraParcela, int numeroParcela)
        {
            return NormalizarCompetencia(competenciaPrimeiraParcela).AddMonths(numeroParcela - 1);
        }

        public static DateTime? EncontrarMesCobrancaDaFatura(
            DateTime competenciaFatura,
            int diaCobranca,
            int diaFechamento,
            int diaVencimento)
        {
            var competencia = NormalizarCompetencia(competenciaFatura);

            for (var deslocamento = -1; deslocamento <= 1; deslocamento++)
            {
                var mesCobranca = competencia.AddMonths(deslocamento);
                var dataCobranca = CalcularDataNoMes(mesCobranca.Year, mesCobranca.Month, diaCobranca);
                var ciclo = CalcularCicloDaCompra(dataCobranca, diaFechamento, diaVencimento);

                if (ciclo.Competencia == competencia)
                    return mesCobranca;
            }

            return null;
        }

        private static DateTime CalcularVencimento(DateTime dataFechamento, int diaFechamento, int diaVencimento)
        {
            if (diaVencimento > diaFechamento)
                return CalcularDataNoMes(dataFechamento.Year, dataFechamento.Month, diaVencimento);

            var proximoMes = dataFechamento.AddMonths(1);
            return CalcularDataNoMes(proximoMes.Year, proximoMes.Month, diaVencimento);
        }
    }
}
