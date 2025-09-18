using System;
using System.Collections.Generic;

public static class DicasInvestimento
{
    private static readonly Dictionary<string, List<string>> dicasPorPerfil = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase)
    {
        {
            "Conservador", new List<string>
            {
                "1. Priorize investimentos de baixo risco, como CDBs e Tesouro Selic.",
                "2. Diversifique para proteger seu patrimônio.",
                "3. Invista em fundos de renda fixa com boa classificação.",
                "4. Evite volatilidade alta e investimentos complexos.",
                "5. Mantenha uma reserva de emergência em aplicações líquidas.",
                "6. Prefira prazos curtos para maior liquidez.",
                "7. Analise as taxas e custos antes de investir.",
                "8. Consulte um especialista antes de investir em ações.",
                "9. Reavalie seus investimentos periodicamente.",
                "10. Invista com foco na preservação do capital."
            }
        },
        {
            "Moderado", new List<string>
            {
                "1. Combine renda fixa e variável para equilibrar risco e retorno.",
                "2. Considere fundos multimercado para diversificação.",
                "3. Invista em ações de empresas sólidas e com bons fundamentos.",
                "4. Mantenha uma reserva de emergência adequada.",
                "5. Acompanhe o desempenho dos seus investimentos regularmente.",
                "6. Busque educação financeira para melhorar suas decisões.",
                "7. Reinvista os dividendos para potencializar ganhos.",
                "8. Avalie o cenário econômico antes de aumentar exposição em renda variável.",
                "9. Utilize ETFs para diversificar com baixo custo.",
                "10. Tenha paciência e foco no longo prazo."
            }
        },
        {
            "Agressivo", new List<string>
            {
                "1. Invista maior parte do capital em ações e ativos de maior risco.",
                "2. Explore investimentos em startups e fundos de venture capital.",
                "3. Considere investimentos internacionais para diversificação.",
                "4. Use análise técnica e fundamentalista para escolhas de ações.",
                "5. Esteja preparado para volatilidade e oscilações no curto prazo.",
                "6. Mantenha parte do portfólio em ativos líquidos para oportunidades.",
                "7. Utilize alavancagem com cautela e conhecimento.",
                "8. Faça rebalanceamento periódico para ajustar riscos.",
                "9. Busque cursos e mentoria para aprimorar estratégias.",
                "10. Invista com visão de crescimento agressivo, mas controle riscos."
            }
        }
    };

    public static List<string>? ObterDicasPorPerfil(string perfil)
    {
        if (dicasPorPerfil.TryGetValue(perfil, out var dicas))
        {
            return dicas;
        }
        return null;
    }
}
