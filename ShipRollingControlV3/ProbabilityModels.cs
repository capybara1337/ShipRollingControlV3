using System;

namespace ShipRollingControlV3
{
    public static class ProbabilityModels
    {
        // Байесовская модель
        public static class BayesModel
        {
            public static double CalculatePosteriorProbability(
                double pE,        // P(E) - вероятность наличия сильной качки
                double pHE,       // P(H|E) - вероятность резонанса при сильной качке
                double pHnotE)    // P(H|¬E) - вероятность резонанса без сильной качки
            {
                double pNotE = 1.0 - pE;
                return (pHE * pE) + (pHnotE * pNotE);
            }

            public static double CalculateConditionalProbability(
                double prior,     // априорная вероятность
                double likelihood,// правдоподобие
                double evidence)  // свидетельство
            {
                return (likelihood * prior) / evidence;
            }
        }

        // Модель Шортлиффа (коэффициенты уверенности)
        public static class ShortliffeModel
        {
            public static double CalculateConfidence(
                double confidenceHE1,    // МД(H|E1)
                double confidenceHE2)    // МД(H|E2)
            {
                // Формула Шортлиффа для комбинирования уверенностей
                return confidenceHE1 + (confidenceHE2 * (1.0 - confidenceHE1));
            }

            public static double CalculateCombinedConfidence(
                double[] confidences)    // массив уверенностей от разных правил
            {
                if (confidences == null || confidences.Length == 0)
                    return 0.0;

                double combined = confidences[0];
                for (int i = 1; i < confidences.Length; i++)
                {
                    combined = combined + (confidences[i] * (1.0 - combined));
                }

                return combined;
            }

            public static double CalculateCertaintyFactor(
                double measureOfBelief,     // мера доверия
                double measureOfDisbelief)  // мера недоверия
            {
                return measureOfBelief - measureOfDisbelief;
            }
        }

        // Демпстер-Шафер (теория свидетельств)
        public static class DempsterShafer
        {
            public static double CombineEvidence(double m1, double m2)
            {
                // Простое комбинирование свидетельств
                return m1 * m2 / (1 - (m1 * (1 - m2) + (1 - m1) * m2));
            }

            public static double CalculatePlausibility(double belief, double uncertainty)
            {
                return belief + uncertainty;
            }
        }

        // Функции для оценки надежности
        public static class ReliabilityAssessment
        {
            public static double CalculateRuleReliability(
                double historicalAccuracy,  // историческая точность правила
                double expertConfidence,    // уверенность эксперта
                int numberOfActivations)    // количество активаций
            {
                double weightHistorical = 0.5;
                double weightExpert = 0.3;
                double weightFrequency = 0.2;

                double frequencyFactor = 1.0 - Math.Exp(-numberOfActivations / 10.0);

                return (historicalAccuracy * weightHistorical) +
                       (expertConfidence * weightExpert) +
                       (frequencyFactor * weightFrequency);
            }

            public static double CalculateSystemReliability(double[] ruleReliabilities)
            {
                if (ruleReliabilities == null || ruleReliabilities.Length == 0)
                    return 0.0;

                double product = 1.0;
                foreach (double reliability in ruleReliabilities)
                {
                    product *= (1.0 - reliability);
                }

                return 1.0 - product;
            }
        }
    }
}