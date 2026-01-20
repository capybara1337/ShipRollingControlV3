using System;
using System.Collections.Generic;

namespace ShipRollingControlV3
{
    public class RuleSystem
    {
        public enum RuleType
        {
            MainRoll,
            ParametricRoll,
            MainPitch
        }

        public class Rule
        {
            public RuleType Type { get; set; }
            public string Name { get; set; }
            public string Description { get; set; }
            public double MinFrequencyRatio { get; set; }
            public double MaxFrequencyRatio { get; set; }
            public double MinAmplitude { get; set; }
            public double Confidence { get; set; }
        }

        private readonly List<Rule> _rules = new List<Rule>();

        public RuleSystem()
        {
            InitializeRules();
        }

        private void InitializeRules()
        {
            // Правило 1: Основной бортовой резонанс
            _rules.Add(new Rule
            {
                Type = RuleType.MainRoll,
                Name = "Основной бортовой резонанс",
                Description = "Возникает при совпадении частоты волнения с собственной частотой бортовой качки",
                MinFrequencyRatio = 0.8,
                MaxFrequencyRatio = 1.2,
                MinAmplitude = 15.0,
                Confidence = 0.95
            });

            // Правило 2: Параметрический резонанс
            _rules.Add(new Rule
            {
                Type = RuleType.ParametricRoll,
                Name = "Параметрический резонанс",
                Description = "Возникает при частоте волнения, равной удвоенной собственной частоте",
                MinFrequencyRatio = 1.9,
                MaxFrequencyRatio = 2,
                MinAmplitude = 15.0,
                Confidence = 0.85
            });

            // Правило 3: Основной килевой резонанс
            _rules.Add(new Rule
            {
                Type = RuleType.MainPitch,
                Name = "Основной килевой резонанс",
                Description = "Возникает при совпадении частоты волнения с собственной частотой килевой качки",
                MinFrequencyRatio = 0.8,
                MaxFrequencyRatio = 1.2,
                MinAmplitude = 3.0,
                Confidence = 0.90
            });
        }

        public List<RuleEvaluationResult> EvaluateRules(
            double rollAmplitude,
            double pitchAmplitude,
            double rollFrequencyRatio,
            double pitchFrequencyRatio)
        {
            var results = new List<RuleEvaluationResult>();

            foreach (var rule in _rules)
            {
                bool isActivated = false;
                double ruleActivationDegree = 0;

                switch (rule.Type)
                {
                    case RuleType.MainRoll:
                        if (rollAmplitude >= rule.MinAmplitude &&
                            rollFrequencyRatio >= rule.MinFrequencyRatio &&
                            rollFrequencyRatio <= rule.MaxFrequencyRatio)
                        {
                            isActivated = true;
                            ruleActivationDegree = CalculateActivationDegree(
                                rollAmplitude, rule.MinAmplitude,
                                rollFrequencyRatio, rule.MinFrequencyRatio, rule.MaxFrequencyRatio);
                        }
                        break;

                    case RuleType.ParametricRoll:
                        if (rollAmplitude >= rule.MinAmplitude &&
                            rollFrequencyRatio >= rule.MinFrequencyRatio &&
                            rollFrequencyRatio <= rule.MaxFrequencyRatio)
                        {
                            isActivated = true;
                            ruleActivationDegree = CalculateActivationDegree(
                                rollAmplitude, rule.MinAmplitude,
                                rollFrequencyRatio, rule.MinFrequencyRatio, rule.MaxFrequencyRatio);
                        }
                        break;

                    case RuleType.MainPitch:
                        if (pitchAmplitude >= rule.MinAmplitude &&
                            pitchFrequencyRatio >= rule.MinFrequencyRatio &&
                            pitchFrequencyRatio <= rule.MaxFrequencyRatio)
                        {
                            isActivated = true;
                            ruleActivationDegree = CalculateActivationDegree(
                                pitchAmplitude, rule.MinAmplitude,
                                pitchFrequencyRatio, rule.MinFrequencyRatio, rule.MaxFrequencyRatio);
                        }
                        break;
                }

                results.Add(new RuleEvaluationResult
                {
                    Rule = rule,
                    IsActivated = isActivated,
                    ActivationDegree = ruleActivationDegree,
                    FinalConfidence = isActivated ? rule.Confidence * ruleActivationDegree : 0
                });
            }

            return results;
        }

        private double CalculateActivationDegree(
            double amplitude, double minAmplitude,
            double frequencyRatio, double minFreq, double maxFreq)
        {
            double amplitudeDegree = Math.Min(1.0, amplitude / minAmplitude);
            double frequencyDegree = 1.0 - Math.Abs(frequencyRatio - (minFreq + maxFreq) / 2) / ((maxFreq - minFreq) / 2);

            return Math.Min(amplitudeDegree, frequencyDegree);
        }

        public class RuleEvaluationResult
        {
            public Rule Rule { get; set; }
            public bool IsActivated { get; set; }
            public double ActivationDegree { get; set; }
            public double FinalConfidence { get; set; }
        }
    }
}