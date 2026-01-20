using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace ShipRollingControlV3
{
    public partial class ControlForm : Form
    {
        // вариант 3
        private double shipLength = 50.0;
        private double shipWidth = 8.5;
        private double shipDraft = 3.6;
        private double metacenterHeight = 0.55;
        private double shipSpeed = 12.0;
        private double probE = 0.74;
        private double probHE = 0.89;
        private double probHNotE = 0.01;
        private double confidenceHE1 = 0.89;
        private double confidenceHE2 = 0.97;
        private const double maxRollAmplitude = 15.0;
        private const double maxPitchAmplitude = 3.0;


        private double waveLength;
        private double rollAmplitude;
        private double pitchAmplitude;
        private double courseAngle;
        private double naturalRollPeriod;
        private double naturalPitchPeriod;
        private double waveSpeed;
        private double apparentPeriod;


        public ControlForm()
        {
            InitializeComponent();
            InitializeDefaultValues();

            picDiagram.Paint += new PaintEventHandler(picDiagram_Paint);
            picDiagram.Resize += (s, e) => picDiagram.Invalidate();
            this.Resize += (s, e) => picDiagram.Invalidate();
        }

        private void InitializeDefaultValues()
        {
            numShipLength.Value = (decimal)shipLength;
            numShipWidth.Value = (decimal)shipWidth;
            numShipDraft.Value = (decimal)shipDraft;
            numMetacenterHeight.Value = (decimal)metacenterHeight;
            numShipSpeed.Value = (decimal)shipSpeed;
            numWaveLength.Value = (decimal)shipLength;
            numRollAmplitude.Value = 19;
            numPitchAmplitude.Value = 4;
            numCourseAngle.Value = 45;

            numProbE.Value = (decimal)probE;
            numProbHE.Value = (decimal)probHE;
            numProbHNotE.Value = (decimal)probHNotE;
            numConfidenceHE1.Value = (decimal)confidenceHE1;
            numConfidenceHE2.Value = (decimal)confidenceHE2;
        }
        

        private void BtnShowProbabilities_Click(object sender, EventArgs e)
        {
            ReadInputData();

            // Байесовская вероятность
            double bayesProbability = ProbabilityModels.BayesModel.CalculatePosteriorProbability(
                probE, probHE, probHNotE);

            // Коэффициент уверенности 
            double shortliffeConfidence = ProbabilityModels.ShortliffeModel.CalculateConfidence(
                confidenceHE1, confidenceHE2);

            txtResults.AppendText("\nДостоверность правил:\n\n");
            txtResults.AppendText("Коэффициент резонанса по формуле Байеса:\n");
            txtResults.AppendText($"P(H) = P(H|E)*P(E) + P(H|¬E)*P(¬E)\n");
            txtResults.AppendText($"P(H) = {probHE:F2}*{probE:F2} + {probHNotE:F2}*{1 - probE:F2}\n");
            txtResults.AppendText($"P(H) = {bayesProbability:F4}\n\n");

            txtResults.AppendText("Коэффициент уверенности по формуле Шортлиффа:\n");
            txtResults.AppendText($"МД(H) = МД(H|E1) + МД(H|E2)*(1 - МД(H|E1))\n");
            txtResults.AppendText($"МД(H) = {confidenceHE1:F2} + {confidenceHE2:F2}*(1 - {confidenceHE1:F2})\n");
            txtResults.AppendText($"МД(H) = {shortliffeConfidence:F4}\n\n");

            tabControl.SelectedTab = tabPageResults;
        }

        private void PicMembershipGraphs_Paint(object sender, PaintEventArgs e)
        {
            MembershipFunctions.DrawMembershipFunctions(e.Graphics, picMembershipGraphs.ClientRectangle);
        }

        private void BtnShowRules_Click(object sender, EventArgs e)
        {
            ReadInputData();
            PerformCalculations();

            double rollRatio = naturalRollPeriod / apparentPeriod;
            double pitchRatio = naturalPitchPeriod / apparentPeriod;

            var ruleSystem = new RuleSystem();
            var results = ruleSystem.EvaluateRules(
                rollAmplitude, pitchAmplitude,
                rollRatio, pitchRatio);

            txtResults.AppendText("\nАктивированные правила\n\n");

            foreach (var result in results)
            {
                txtResults.AppendText($"Правило: {result.Rule.Name}\n");
                txtResults.AppendText($"Описание: {result.Rule.Description}\n");
                txtResults.AppendText($"Активировано: {(result.IsActivated ? "ДА" : "НЕТ")}\n");
                txtResults.AppendText($"Степень активации: {result.ActivationDegree:F2}\n");
                txtResults.AppendText($"Уверенность: {result.FinalConfidence:F2}\n");
                txtResults.AppendText(new string('-', 40) + "\n");
            }

            tabControl.SelectedTab = tabPageResults;
        }

        private void btnAnalyze_Click(object sender, EventArgs e)
        {
            ReadInputData();
            PerformCalculations();
            EvaluateResonance();
            picDiagram.Invalidate();
        }

        private void ReadInputData()
        {
            shipLength = (double)numShipLength.Value;
            shipWidth = (double)numShipWidth.Value;
            shipDraft = (double)numShipDraft.Value;
            metacenterHeight = (double)numMetacenterHeight.Value;
            shipSpeed = (double)numShipSpeed.Value;
            waveLength = (double)numWaveLength.Value;
            rollAmplitude = (double)numRollAmplitude.Value;
            pitchAmplitude = (double)numPitchAmplitude.Value;
            courseAngle = (double)numCourseAngle.Value;

            probE = (double)numProbE.Value;
            probHE = (double)numProbHE.Value;
            probHNotE = (double)numProbHNotE.Value;
            confidenceHE1 = (double)numConfidenceHE1.Value;
            confidenceHE2 = (double)numConfidenceHE2.Value;
        }

        private void PerformCalculations()
        {
            txtResults.Clear();
            txtResults.AppendText("Параметры качки\n\n");

            // Расчет собственных периодов
            double inertiaCoeff = 0.8;
            naturalRollPeriod = (inertiaCoeff * shipWidth) / Math.Sqrt(metacenterHeight);
            naturalPitchPeriod = 2.5 * Math.Sqrt(shipDraft);

            // Расчет параметров волны
            waveSpeed = 1.25 * Math.Sqrt(waveLength);
            double speedMs = shipSpeed * 0.51444;
            double courseRad = courseAngle * Math.PI / 180.0;
            double vCosPhi = speedMs * Math.Cos(courseRad);
            apparentPeriod = waveLength / (waveSpeed - vCosPhi);

            txtResults.AppendText($"Собственный период бортовой качки: {naturalRollPeriod:F2} с\n");
            txtResults.AppendText($"Собственный период килевой качки: {naturalPitchPeriod:F2} с\n");
            txtResults.AppendText($"Кажущийся период волны: {apparentPeriod:F2} с\n");
            txtResults.AppendText(new string('=', 50) + "\n");
        }

        private void EvaluateResonance()
        {
            // Расчет коэффициентов
            double rollRatio = naturalRollPeriod / apparentPeriod;
            double pitchRatio = naturalPitchPeriod / apparentPeriod;

            txtResults.AppendText($"\nСоотношения частот:\n");
            txtResults.AppendText($"σ/ωθ = {rollRatio:F3} (диапазон резонанса: 0.8-1.2)\n");
            txtResults.AppendText($"σ/ωψ = {pitchRatio:F3} (диапазон резонанса: 0.8-1.2)\n");

            // Проверка попадания в резонансные диапазоны
            if (rollRatio >= 0.8 && rollRatio <= 1.2)
                txtResults.AppendText($"σ/ωθ в диапазоне основного резонанса\n");
            if (rollRatio >= 1.9 && rollRatio <= 2.0)
                txtResults.AppendText($"σ/ωθ в диапазоне параметрического резонанса\n");
            if (pitchRatio >= 0.8 && pitchRatio <= 1.2)
                txtResults.AppendText($"σ/ωψ в диапазоне основного резонанса\n");

            var ruleSystem = new RuleSystem();
            var ruleResults = ruleSystem.EvaluateRules(
                rollAmplitude, pitchAmplitude,
                rollRatio, pitchRatio);

            double bayesProbability = ProbabilityModels.BayesModel.CalculatePosteriorProbability(
                probE, probHE, probHNotE);

            double shortliffeConfidence = ProbabilityModels.ShortliffeModel.CalculateConfidence(
                confidenceHE1, confidenceHE2);

            txtResults.AppendText("Проверка резонансных зон\n");
            txtResults.AppendText($"Вероятность (Байес): {bayesProbability:F4}\n");
            txtResults.AppendText($"Коэффициент уверенности (Шортлифф): {shortliffeConfidence:F4}\n");

            bool resonanceDetected = false;
            foreach (var result in ruleResults)
            {
                if (result.IsActivated)
                {
                    DisplayResonanceInfo(result.Rule.Name, bayesProbability, shortliffeConfidence);
                    resonanceDetected = true;
                }
            }

            if (!resonanceDetected)
            {
                txtResults.AppendText("резонансов нет\n");
            }

            PerformFuzzyAnalysis(rollRatio, pitchRatio);
        }

        private void DisplayResonanceInfo(string resonanceType, double probability, double confidence)
        {
            txtResults.SelectionColor = Color.Red;
            txtResults.AppendText($"Обнаружен: {resonanceType}\n");
            txtResults.SelectionColor = Color.Black;
            txtResults.AppendText($"Вероятность: {probability:F2}, Уверенность: {confidence:F2}\n");
            txtResults.AppendText("Требуется изменение курсового угла\n");
        }

        private void PerformFuzzyAnalysis(double rollRatio, double pitchRatio)
        {
            txtResults.AppendText("\nНечеткий логический вывод\n");
            txtResults.AppendText("Мамдани\n");
            txtResults.AppendText("Метод дефаззификации: Центр тяжести\n\n");

            double muRollAmp = MembershipFunctions.Linear(rollAmplitude, 12, 20);
            double muPitchAmp = MembershipFunctions.Linear(pitchAmplitude, 2.5, 4.5);

            double muMainRollFreq = MembershipFunctions.Triangular(rollRatio, 0.8, 1.0, 1.2);
            double muParametricRollFreq = MembershipFunctions.Triangular(rollRatio, 1.90, 1.95, 2.0);
            double muMainPitchFreq = MembershipFunctions.Triangular(pitchRatio, 0.8, 1.0, 1.2);

            txtResults.AppendText("Функции принадлежности:\n");
            txtResults.AppendText($"μ(θ={rollAmplitude:F1}°) = {muRollAmp:F3}\n");
            txtResults.AppendText($"μ(ψ={pitchAmplitude:F1}°) = {muPitchAmp:F3}\n");
            txtResults.AppendText($"μ(σ/ωθ={rollRatio:F3}) = {muMainRollFreq:F3} (осн)\n");
            txtResults.AppendText($"μ(σ/ωθ={rollRatio:F3}) = {muParametricRollFreq:F3} (пар)\n");

            double alphaMainRoll = Math.Min(muRollAmp, muMainRollFreq);
            double alphaParametricRoll = Math.Min(muRollAmp, muParametricRollFreq);
            double alphaMainPitch = Math.Min(muPitchAmp, muMainPitchFreq);

            txtResults.AppendText("Степени истинности правил (α):\n");
            if (alphaMainRoll > 0)
            {
                txtResults.AppendText($"Правило 1 (Основной бортовой): α = min({muRollAmp:F3}, {muMainRollFreq:F3}) = {alphaMainRoll:F3}\n");
            }
            if (alphaParametricRoll > 0)
            {
                txtResults.AppendText($"Правило 2 (Параметрический): α = min({muRollAmp:F3}, {muParametricRollFreq:F3}) = {alphaParametricRoll:F3}\n");
            }
            if (alphaMainPitch > 0)
            {
                txtResults.AppendText($"Правило 3 (Основной килевой): α = min({muPitchAmp:F3}, {muMainPitchFreq:F3}) = {alphaMainPitch:F3}\n");
            }

            if (alphaMainRoll > 0 || alphaParametricRoll > 0 || alphaMainPitch > 0)
            {
                double maxAlpha = Math.Max(Math.Max(alphaMainRoll, alphaParametricRoll), alphaMainPitch);
                double newCourse = MembershipFunctions.CalculateCourseCorrection(maxAlpha, 0, 30);

                txtResults.AppendText($"\nДефаззификация:\n");
                txtResults.AppendText($"Максимальная α = {maxAlpha:F3}\n");
                txtResults.AppendText($"Метод центра тяжести → Δφ = {newCourse:F1}°\n");
                txtResults.AppendText($"\nРЕКОМЕНДАЦИЯ: Изменить курс на {newCourse:F0}°\n");
            }
            else
            {
                txtResults.AppendText("Нет активированных правил\n");
            }
        }

        private void picDiagram_Paint(object sender, PaintEventArgs e)
        {
            if (waveSpeed == 0)
            {
                e.Graphics.Clear(Color.White);
                return;
            }

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.White);

            int width = picDiagram.Width;
            int height = picDiagram.Height;
            int padding = 20; 
            int availableWidth = width - 2 * padding;
            int availableHeight = height - 2 * padding;

            int centerX = padding + availableWidth / 2;
            int centerY = padding + availableHeight; 

            int diagramRadius = Math.Min(availableWidth / 2, availableHeight);
            diagramRadius = (int)(diagramRadius * 0.9);

            g.Clear(Color.White);

            g.DrawArc(Pens.Black, centerX - diagramRadius, centerY - diagramRadius,
                      diagramRadius * 2, diagramRadius * 2, 180, 180);

            Pen gridPen = new Pen(Color.LightGray, 1);
            Font speedFont = new Font("Arial", 9);

            for (int speed = 5; speed <= 25; speed += 5)
            {
                int radius = diagramRadius * speed / 25;
                g.DrawArc(gridPen, centerX - radius, centerY - radius,
                          radius * 2, radius * 2, 180, 180);

                double labelAngle = 90; 
                double labelRad = labelAngle * Math.PI / 180.0;
                int labelX = centerX - (int)(radius * Math.Cos(labelRad));
                int labelY = centerY - (int)(radius * Math.Sin(labelRad));

                string speedText = $"{speed} уз";
                SizeF textSize = g.MeasureString(speedText, speedFont);
                g.DrawString(speedText, speedFont, Brushes.Gray,
                             labelX - textSize.Width / 2, labelY - 20);
            }

            Pen rayPen = new Pen(Color.LightBlue, 1);
            Font angleFont = new Font("Arial", 10);

            for (int angle = 0; angle <= 180; angle += 30)
            {
                double rad = angle * Math.PI / 180.0;
                int endX = centerX - (int)(diagramRadius * Math.Cos(rad));
                int endY = centerY - (int)(diagramRadius * Math.Sin(rad));

                if (endY <= centerY)
                {
                    g.DrawLine(rayPen, centerX, centerY, endX, endY);

                    string angleText = $"{angle}°";
                    SizeF angleSize = g.MeasureString(angleText, angleFont);

                    int labelX = centerX - (int)((diagramRadius + 25) * Math.Cos(rad));
                    int labelY = centerY - (int)((diagramRadius + 25) * Math.Sin(rad));

                    labelX -= (int)(angleSize.Width / 2);
                    labelY -= (int)(angleSize.Height / 2);

                    g.DrawString(angleText, angleFont, Brushes.Blue, labelX, labelY);
                }
            }
            g.DrawLine(Pens.Black, centerX - diagramRadius, centerY,
                       centerX + diagramRadius, centerY);

            if (naturalRollPeriod > 0 && waveSpeed > 0)
            {
                DrawResonanceZone(g, centerX, centerY, diagramRadius,
                                 naturalRollPeriod, 0.8, 1.2,
                                 Color.FromArgb(80, 255, 0, 0), "Осн.борт");

                DrawResonanceZone(g, centerX, centerY, diagramRadius,
                                 naturalRollPeriod, 1.90, 2.00,
                                 Color.FromArgb(80, 255, 165, 0), "Пар.борт");

                DrawResonanceZone(g, centerX, centerY, diagramRadius,
                                 naturalPitchPeriod, 0.8, 1.2,
                                 Color.FromArgb(80, 65, 105, 225), "Осн.кил");
            }

            if (shipSpeed > 0)
            {
                double courseRad = courseAngle * Math.PI / 180.0;
                double shipRadius = diagramRadius * shipSpeed / 25.0;

                int shipX = centerX - (int)(shipRadius * Math.Cos(courseRad));
                int shipY = centerY - (int)(shipRadius * Math.Sin(courseRad));

                if (shipY <= centerY)
                {

                    Pen shipPen = new Pen(Color.Green, 3);
                    shipPen.EndCap = LineCap.ArrowAnchor;
                    g.DrawLine(shipPen, centerX, centerY, shipX, shipY);


                    g.FillEllipse(Brushes.Green, shipX - 5, shipY - 5, 10, 10);

                    string shipInfo = $"V={shipSpeed:F1} уз\nφ={courseAngle:F1}°";
                    Font infoFont = new Font("Arial", 9);
                    SizeF infoSize = g.MeasureString(shipInfo, infoFont);

                    int infoX = shipX + 10;
                    int infoY = shipY - (int)(infoSize.Height / 2);

                    if (infoX + infoSize.Width > width)
                        infoX = shipX - (int)infoSize.Width - 10;
                    if (infoY < 0)
                        infoY = 0;
                    if (infoY + infoSize.Height > height)
                        infoY = height - (int)infoSize.Height;

                    g.DrawString(shipInfo, infoFont, Brushes.DarkGreen, infoX, infoY);
                }
            }

            DrawLegend(g, padding, padding);
        }

        private void DrawResonanceZone(Graphics g, int centerX, int centerY, int diagramRadius,
                                      double period, double kMin, double kMax, Color zoneColor, string label)
        {
            try
            {
                double tK1 = period / kMin;
                double tK2 = period / kMax;

                double vCosPhi1 = waveSpeed - (waveLength / tK1);
                double vCosPhi2 = waveSpeed - (waveLength / tK2);

                double maxSpeed = 25.0;
                double scale = diagramRadius / maxSpeed;

                double vCosPhi1_knots = vCosPhi1 / 0.5144;
                double vCosPhi2_knots = vCosPhi2 / 0.5144;

                vCosPhi1_knots = Math.Max(-maxSpeed, Math.Min(maxSpeed, vCosPhi1_knots));
                vCosPhi2_knots = Math.Max(-maxSpeed, Math.Min(maxSpeed, vCosPhi2_knots));

                int x1 = centerX - (int)(vCosPhi1_knots * scale);
                int x2 = centerX - (int)(vCosPhi2_knots * scale);

                int leftX = Math.Min(x1, x2);
                int rightX = Math.Max(x1, x2);
                int zoneWidth = Math.Abs(x1 - x2);

                if (zoneWidth < 5) zoneWidth = 5;

                int zoneTop = centerY - diagramRadius;
                int zoneHeight = diagramRadius;

                if (leftX < centerX - diagramRadius) leftX = centerX - diagramRadius;
                if (rightX > centerX + diagramRadius) rightX = centerX + diagramRadius;
                zoneWidth = rightX - leftX;

                if (zoneWidth > 0 && zoneHeight > 0)
                {
                    using (Brush zoneBrush = new SolidBrush(zoneColor))
                    {
                        g.FillRectangle(zoneBrush, leftX, zoneTop, zoneWidth, zoneHeight);

                        Font labelFont = new Font("Arial", 9, FontStyle.Bold);
                        SizeF labelSize = g.MeasureString(label, labelFont);

                        int labelX = leftX + 5;
                        int labelY = zoneTop + 5;

                        g.FillRectangle(Brushes.White, labelX - 2, labelY - 2,
                                       labelSize.Width + 4, labelSize.Height + 4);
                        g.DrawRectangle(Pens.Gray, labelX - 2, labelY - 2,
                                       labelSize.Width + 4, labelSize.Height + 4);

                        g.DrawString(label, labelFont, Brushes.Black, labelX, labelY);
                    }

                    g.DrawRectangle(Pens.DarkGray, leftX, zoneTop, zoneWidth, zoneHeight);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при рисовании зоны резонанса: {ex.Message}");
            }
        }

        private void DrawLegend(Graphics g, int x, int y)
        {
            g.FillRectangle(Brushes.WhiteSmoke, x, y, 180, 100);
            g.DrawRectangle(Pens.Gray, x, y, 180, 100);

            g.DrawString("Легенда:", this.Font, Brushes.Black, x + 5, y + 5);
            int lineY = y + 25;
            int sampleSize = 15;

            g.FillRectangle(new SolidBrush(Color.FromArgb(80, 255, 0, 0)),
                           x + 5, lineY, sampleSize, 10);
            g.DrawString("Осн.борт", this.Font, Brushes.Black, x + 25, lineY);
            lineY += 20;

            g.FillRectangle(new SolidBrush(Color.FromArgb(80, 255, 165, 0)),
                           x + 5, lineY, sampleSize, 10);
            g.DrawString("Пар.борт", this.Font, Brushes.Black, x + 25, lineY);
            lineY += 20;

            g.FillRectangle(new SolidBrush(Color.FromArgb(80, 65, 105, 225)),
                           x + 5, lineY, sampleSize, 10);
            g.DrawString("Осн.кил", this.Font, Brushes.Black, x + 25, lineY);
            lineY += 20;

            g.DrawLine(new Pen(Color.Green, 2), x + 5, lineY + 5, x + 20, lineY + 5);
            g.FillEllipse(Brushes.Green, x + 17, lineY + 2, 6, 6);
            g.DrawString("Судно", this.Font, Brushes.Black, x + 25, lineY);
        }
    }
}