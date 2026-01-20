using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace ShipRollingControlV3
{
    public static class MembershipFunctions
    {
        // Линейная функция принадлежности
        public static double Linear(double value, double min, double max)
        {
            if (value <= min) return 0.0;
            if (value >= max) return 1.0;
            return (value - min) / (max - min);
        }

        // Треугольная функция принадлежности
        public static double Triangular(double value, double left, double center, double right)
        {
            if (value <= left || value >= right) return 0.0;
            if (value == center) return 1.0;
            if (value < center) return (value - left) / (center - left);
            return (right - value) / (right - center);
        }

        // Трапециевидная функция принадлежности
        public static double Trapezoidal(double value, double left, double centerLeft, double centerRight, double right)
        {
            if (value <= left || value >= right) return 0.0;
            if (value >= centerLeft && value <= centerRight) return 1.0;
            if (value < centerLeft) return (value - left) / (centerLeft - left);
            return (right - value) / (right - centerRight);
        }

        // Гауссова функция принадлежности
        public static double Gaussian(double value, double center, double sigma)
        {
            return Math.Exp(-Math.Pow((value - center) / sigma, 2) / 2.0);
        }

        // Дефаззификация методом центра тяжести
        public static double CalculateCourseCorrection(double alpha, double minAngle, double maxAngle)
        {
            if (alpha <= 0) return 0.0;

            double numerator = 0.0;
            double denominator = 0.0;
            double step = 1.0;

            for (double angle = minAngle; angle <= maxAngle; angle += step)
            {
                double mu = (angle - minAngle) / (maxAngle - minAngle);
                double muFinal = Math.Min(mu, alpha);
                numerator += angle * muFinal;
                denominator += muFinal;
            }

            return denominator > 0 ? numerator / denominator : 0.0;
        }

        // Дефаззификация методом среднего максимума
        public static double MeanOfMaxima(double alpha, double minAngle, double maxAngle)
        {
            if (alpha <= 0) return 0.0;

            double sum = 0.0;
            int count = 0;
            double step = 1.0;

            for (double angle = minAngle; angle <= maxAngle; angle += step)
            {
                double mu = (angle - minAngle) / (maxAngle - minAngle);
                if (Math.Abs(mu - alpha) < 0.1)
                {
                    sum += angle;
                    count++;
                }
            }

            return count > 0 ? sum / count : 0.0;
        }

        // Расчет степени опасности
        public static double CalculateRiskLevel(double amplitude, double frequencyRatio, double maxAmplitude)
        {
            double ampDanger = Linear(amplitude, maxAmplitude * 0.8, maxAmplitude);
            double freqDanger = Triangular(frequencyRatio, 0.8, 1.0, 1.2);
            return Math.Min(ampDanger, freqDanger);
        }

        // Визуализация функций принадлежности
        public static void DrawMembershipFunctions(Graphics g, Rectangle bounds)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.White);

            int padding = 20;
            int graphWidth = (bounds.Width - 3 * padding) / 2;
            int graphHeight = (bounds.Height - 3 * padding) / 3;

            // График 1: Амплитуда бортовой качки
            DrawLinearFunction(g,
                new Rectangle(padding, padding, graphWidth, graphHeight),
                "Амплитуда бортовой качки θ",
                0, 30, 12, 20);

            // График 2: Амплитуда килевой качки
            DrawLinearFunction(g,
                new Rectangle(padding * 2 + graphWidth, padding, graphWidth, graphHeight),
                "Амплитуда килевой качки ψ",
                0, 6, 2.5, 4.5);

            // График 3: Основной бортовой резонанс
            DrawTriangularFunction(g,
                new Rectangle(padding, padding * 2 + graphHeight, graphWidth, graphHeight),
                "Основной резонанс σ/ωθ",
                0.5, 1.5, 0.8, 1.0, 1.2);

            // График 4: Параметрический резонанс
            DrawTriangularFunction(g,
                new Rectangle(padding * 2 + graphWidth, padding * 2 + graphHeight, graphWidth, graphHeight),
                "Параметрический резонанс σ/ωθ",
                1.5, 2.5, 1.9, 1.95, 2.0);

            // График 5: Основной килевой резонанс
            DrawTriangularFunction(g,
                new Rectangle(padding, padding * 3 + graphHeight * 2, graphWidth, graphHeight),
                "Основной резонанс σ/ωψ",
                0.5, 1.5, 0.8, 1.0, 1.2);
        }

        private static void DrawLinearFunction(Graphics g, Rectangle bounds, string title,
            double xMin, double xMax, double funcMin, double funcMax)
        {
            // Рисуем оси
            g.DrawRectangle(Pens.Black, bounds);

            // Заголовок
            using (var font = new Font("Arial", 9))
            {
                g.DrawString(title, font, Brushes.Black, bounds.Left + 5, bounds.Top + 5);
            }

            // Ось X
            int axisY = bounds.Bottom - 20;
            g.DrawLine(Pens.Gray, bounds.Left, axisY, bounds.Right, axisY);

            // Ось Y
            int axisX = bounds.Left + 20;
            g.DrawLine(Pens.Gray, axisX, bounds.Top, axisX, bounds.Bottom);

            // Подписи значений на оси X
            using (var axisFont = new Font("Arial", 8))
            {
                // Минимальное значение X
                g.DrawString(xMin.ToString("F1"), axisFont, Brushes.Black,
                            axisX - 15, axisY + 2);

                // Максимальное значение X
                g.DrawString(xMax.ToString("F1"), axisFont, Brushes.Black,
                            bounds.Right - 25, axisY + 2);

                // Среднее значение X (опционально)
                double xMid = (xMin + xMax) / 2;
                int xMidPos = axisX + (bounds.Width - 40) / 2;
                g.DrawString(xMid.ToString("F1"), axisFont, Brushes.Black,
                            xMidPos - 10, axisY + 2);

                // Подписи значений на оси Y
                g.DrawString("0.0", axisFont, Brushes.Black,
                            axisX - 20, axisY - 5);
                g.DrawString("0.5", axisFont, Brushes.Black,
                            axisX - 20, axisY - (bounds.Height - 40) / 2);
                g.DrawString("1.0", axisFont, Brushes.Black,
                            axisX - 20, bounds.Top + 20);

                // Подписи осей
                g.DrawString("X", axisFont, Brushes.Black,
                            bounds.Right - 10, axisY + 2);
                g.DrawString("μ", axisFont, Brushes.Black,
                            axisX - 20, bounds.Top);
            }

            // Рисуем линейную функцию
            PointF[] points = new PointF[bounds.Width - 40];
            for (int i = 0; i < points.Length; i++)
            {
                double x = xMin + (i / (double)points.Length) * (xMax - xMin);
                double y = Linear(x, funcMin, funcMax);

                points[i] = new PointF(
                    bounds.Left + 20 + i,
                    bounds.Bottom - 20 - (float)y * (bounds.Height - 40));
            }

            using (var pen = new Pen(Color.Blue, 2))
            {
                g.DrawLines(pen, points);
            }
        }

        private static void DrawTriangularFunction(Graphics g, Rectangle bounds, string title,
            double xMin, double xMax, double left, double center, double right)
        {
            // Рисуем оси
            g.DrawRectangle(Pens.Black, bounds);

            // Заголовок
            using (var font = new Font("Arial", 9))
            {
                g.DrawString(title, font, Brushes.Black, bounds.Left + 5, bounds.Top + 5);
            }

            // Ось X
            int axisY = bounds.Bottom - 20;
            g.DrawLine(Pens.Gray, bounds.Left, axisY, bounds.Right, axisY);

            // Ось Y
            int axisX = bounds.Left + 20;
            g.DrawLine(Pens.Gray, axisX, bounds.Top, axisX, bounds.Bottom);

            // Подписи значений на оси X
            using (var axisFont = new Font("Arial", 8))
            {
                // Минимальное значение X
                g.DrawString(xMin.ToString("F1"), axisFont, Brushes.Black,
                            axisX - 15, axisY + 2);

                // Максимальное значение X
                g.DrawString(xMax.ToString("F1"), axisFont, Brushes.Black,
                            bounds.Right - 25, axisY + 2);

                // Параметры функции на оси X
                g.DrawString(left.ToString("F1"), axisFont, Brushes.Red,
                            axisX + (int)((left - xMin) / (xMax - xMin) * (bounds.Width - 40)) - 10, axisY + 2);
                g.DrawString(center.ToString("F1"), axisFont, Brushes.Red,
                            axisX + (int)((center - xMin) / (xMax - xMin) * (bounds.Width - 40)) - 10, axisY + 2);
                g.DrawString(right.ToString("F1"), axisFont, Brushes.Red,
                            axisX + (int)((right - xMin) / (xMax - xMin) * (bounds.Width - 40)) - 10, axisY + 2);

                // Подписи значений на оси Y
                g.DrawString("0.0", axisFont, Brushes.Black,
                            axisX - 20, axisY - 5);
                g.DrawString("0.5", axisFont, Brushes.Black,
                            axisX - 20, axisY - (bounds.Height - 40) / 2);
                g.DrawString("1.0", axisFont, Brushes.Black,
                            axisX - 20, bounds.Top + 20);

                // Подписи осей
                g.DrawString("X", axisFont, Brushes.Black,
                            bounds.Right - 10, axisY + 2);
                g.DrawString("μ", axisFont, Brushes.Black,
                            axisX - 20, bounds.Top);
            }

            // Рисуем треугольную функцию
            PointF[] points = new PointF[bounds.Width - 40];
            for (int i = 0; i < points.Length; i++)
            {
                double x = xMin + (i / (double)points.Length) * (xMax - xMin);
                double y = Triangular(x, left, center, right);

                points[i] = new PointF(
                    bounds.Left + 20 + i,
                    bounds.Bottom - 20 - (float)y * (bounds.Height - 40));
            }

            using (var pen = new Pen(Color.Red, 2))
            {
                g.DrawLines(pen, points);
            }
        }
    }
}