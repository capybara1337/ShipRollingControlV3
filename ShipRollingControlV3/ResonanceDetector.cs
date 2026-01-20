using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShipRollingControlV3
{
    public class ResonanceDetector
    {
        public enum ResonanceType
        {
            None,
            MainRoll,
            ParametricRoll,
            MainPitch
        }

public static ResonanceType CheckResonance(
    double rollAmplitude, double pitchAmplitude,
    double rollRatio, double pitchRatio,
    double maxRollAmp = 15.0, double maxPitchAmp = 3.0)
{
    // Основной бортовой резонанс (0.8-1.2)
    if (rollAmplitude > maxRollAmp && rollRatio >= 0.8 && rollRatio <= 1.2)
        return ResonanceType.MainRoll;

    // Параметрический бортовой резонанс (1.9-2.00)
    if (rollAmplitude > maxRollAmp && rollRatio >= 1.9 && rollRatio <= 2.00)
        return ResonanceType.ParametricRoll;

    // Основной килевой резонанс (0.8-1.2)
    if (pitchAmplitude > maxPitchAmp && pitchRatio >= 0.8 && pitchRatio <= 1.2)
        return ResonanceType.MainPitch;

    return ResonanceType.None;
}

        public static string GetResonanceDescription(ResonanceType type)
        {
            switch (type)
            {
                case ResonanceType.MainRoll:
                    return "ОСНОВНОЙ БОРТОВОЙ РЕЗОНАНС";
                case ResonanceType.ParametricRoll:
                    return "ПАРАМЕТРИЧЕСКИЙ РЕЗОНАНС";
                case ResonanceType.MainPitch:
                    return "ОСНОВНОЙ КИЛЕВОЙ РЕЗОНАНС";
                case ResonanceType.None:
                    return "РЕЗОНАНС ОТСУТСТВУЕТ";
            }
            return "РЕЗОНАНС ОТСУТСТВУЕТ";

            //return type switch
            //{
            //    ResonanceType.MainRoll => "ОСНОВНОЙ БОРТОВОЙ РЕЗОНАНС",
            //    ResonanceType.ParametricRoll => "ПАРАМЕТРИЧЕСКИЙ РЕЗОНАНС",
            //    ResonanceType.MainPitch => "ОСНОВНОЙ КИЛЕВОЙ РЕЗОНАНС",
            //    _ => "РЕЗОНАНС ОТСУТСТВУЕТ"
            //};
        }

        public static double CalculateSafetyMargin(double ratio, double minSafe, double maxSafe)
        {
            if (ratio >= minSafe && ratio <= maxSafe)
                return 1.0 - Math.Abs(ratio - (minSafe + maxSafe) / 2) / ((maxSafe - minSafe) / 2);
            return 0.0;
        }
    }
}