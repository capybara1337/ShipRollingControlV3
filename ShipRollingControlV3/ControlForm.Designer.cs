namespace ShipRollingControlV3
{
    partial class ControlForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel panelLeft;
        private System.Windows.Forms.Panel panelRight;
        private System.Windows.Forms.GroupBox groupShipParams;
        private System.Windows.Forms.GroupBox groupProbParams;
        private System.Windows.Forms.Button btnAnalyze;
        private System.Windows.Forms.RichTextBox txtResults;
        private System.Windows.Forms.PictureBox picDiagram;

        // Метки для параметров корабля
        private System.Windows.Forms.Label lblShipLength;
        private System.Windows.Forms.Label lblShipWidth;
        private System.Windows.Forms.Label lblShipDraft;
        private System.Windows.Forms.Label lblMetacenterHeight;
        private System.Windows.Forms.Label lblShipSpeed;
        private System.Windows.Forms.Label lblWaveLength;
        private System.Windows.Forms.Label lblRollAmplitude;
        private System.Windows.Forms.Label lblPitchAmplitude;
        private System.Windows.Forms.Label lblCourseAngle;

        // Числовые поля для параметров корабля
        private System.Windows.Forms.NumericUpDown numShipLength;
        private System.Windows.Forms.NumericUpDown numShipWidth;
        private System.Windows.Forms.NumericUpDown numShipDraft;
        private System.Windows.Forms.NumericUpDown numMetacenterHeight;
        private System.Windows.Forms.NumericUpDown numShipSpeed;
        private System.Windows.Forms.NumericUpDown numWaveLength;
        private System.Windows.Forms.NumericUpDown numRollAmplitude;
        private System.Windows.Forms.NumericUpDown numPitchAmplitude;
        private System.Windows.Forms.NumericUpDown numCourseAngle;

        // Метки для вероятностных параметров
        private System.Windows.Forms.Label lblProbE;
        private System.Windows.Forms.Label lblProbHE;
        private System.Windows.Forms.Label lblProbHNotE;
        private System.Windows.Forms.Label lblConfidenceHE1;
        private System.Windows.Forms.Label lblConfidenceHE2;

        // Числовые поля для вероятностных параметров
        private System.Windows.Forms.NumericUpDown numProbE;
        private System.Windows.Forms.NumericUpDown numProbHE;
        private System.Windows.Forms.NumericUpDown numProbHNotE;
        private System.Windows.Forms.NumericUpDown numConfidenceHE1;
        private System.Windows.Forms.NumericUpDown numConfidenceHE2;

        private System.Windows.Forms.TabControl tabControl;
        private System.Windows.Forms.TabPage tabPageResults;
        private System.Windows.Forms.TabPage tabPageDiagram;
        private System.Windows.Forms.TabPage tabPageMembership;
        private System.Windows.Forms.PictureBox picMembershipGraphs;
        private System.Windows.Forms.Button btnShowRules;
        private System.Windows.Forms.Button btnShowProbabilities;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.panelLeft = new System.Windows.Forms.Panel();
            this.btnShowProbabilities = new System.Windows.Forms.Button();
            this.btnShowRules = new System.Windows.Forms.Button();
            this.groupProbParams = new System.Windows.Forms.GroupBox();
            this.numConfidenceHE2 = new System.Windows.Forms.NumericUpDown();
            this.numConfidenceHE1 = new System.Windows.Forms.NumericUpDown();
            this.numProbHNotE = new System.Windows.Forms.NumericUpDown();
            this.numProbHE = new System.Windows.Forms.NumericUpDown();
            this.numProbE = new System.Windows.Forms.NumericUpDown();
            this.lblConfidenceHE2 = new System.Windows.Forms.Label();
            this.lblConfidenceHE1 = new System.Windows.Forms.Label();
            this.lblProbHNotE = new System.Windows.Forms.Label();
            this.lblProbHE = new System.Windows.Forms.Label();
            this.lblProbE = new System.Windows.Forms.Label();
            this.btnAnalyze = new System.Windows.Forms.Button();
            this.groupShipParams = new System.Windows.Forms.GroupBox();
            this.numCourseAngle = new System.Windows.Forms.NumericUpDown();
            this.numPitchAmplitude = new System.Windows.Forms.NumericUpDown();
            this.numRollAmplitude = new System.Windows.Forms.NumericUpDown();
            this.numWaveLength = new System.Windows.Forms.NumericUpDown();
            this.numShipSpeed = new System.Windows.Forms.NumericUpDown();
            this.numMetacenterHeight = new System.Windows.Forms.NumericUpDown();
            this.numShipDraft = new System.Windows.Forms.NumericUpDown();
            this.numShipWidth = new System.Windows.Forms.NumericUpDown();
            this.numShipLength = new System.Windows.Forms.NumericUpDown();
            this.lblCourseAngle = new System.Windows.Forms.Label();
            this.lblPitchAmplitude = new System.Windows.Forms.Label();
            this.lblRollAmplitude = new System.Windows.Forms.Label();
            this.lblWaveLength = new System.Windows.Forms.Label();
            this.lblShipSpeed = new System.Windows.Forms.Label();
            this.lblMetacenterHeight = new System.Windows.Forms.Label();
            this.lblShipDraft = new System.Windows.Forms.Label();
            this.lblShipWidth = new System.Windows.Forms.Label();
            this.lblShipLength = new System.Windows.Forms.Label();
            this.panelRight = new System.Windows.Forms.Panel();
            this.tabControl = new System.Windows.Forms.TabControl();
            this.tabPageResults = new System.Windows.Forms.TabPage();
            this.txtResults = new System.Windows.Forms.RichTextBox();
            this.tabPageDiagram = new System.Windows.Forms.TabPage();
            this.picDiagram = new System.Windows.Forms.PictureBox();
            this.tabPageMembership = new System.Windows.Forms.TabPage();
            this.picMembershipGraphs = new System.Windows.Forms.PictureBox();
            this.panelLeft.SuspendLayout();
            this.groupProbParams.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numConfidenceHE2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numConfidenceHE1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numProbHNotE)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numProbHE)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numProbE)).BeginInit();
            this.groupShipParams.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numCourseAngle)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPitchAmplitude)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numRollAmplitude)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numWaveLength)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numShipSpeed)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMetacenterHeight)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numShipDraft)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numShipWidth)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numShipLength)).BeginInit();
            this.panelRight.SuspendLayout();
            this.tabControl.SuspendLayout();
            this.tabPageResults.SuspendLayout();
            this.tabPageDiagram.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picDiagram)).BeginInit();
            this.tabPageMembership.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picMembershipGraphs)).BeginInit();
            this.SuspendLayout();
            // 
            // panelLeft
            // 
            this.panelLeft.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.panelLeft.Controls.Add(this.btnShowProbabilities);
            this.panelLeft.Controls.Add(this.btnShowRules);
            this.panelLeft.Controls.Add(this.groupProbParams);
            this.panelLeft.Controls.Add(this.btnAnalyze);
            this.panelLeft.Controls.Add(this.groupShipParams);
            this.panelLeft.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelLeft.Location = new System.Drawing.Point(0, 0);
            this.panelLeft.Name = "panelLeft";
            this.panelLeft.Size = new System.Drawing.Size(380, 700);
            this.panelLeft.TabIndex = 0;
            // 
            // btnShowProbabilities
            // 
            this.btnShowProbabilities.BackColor = System.Drawing.Color.DarkSeaGreen;
            this.btnShowProbabilities.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnShowProbabilities.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnShowProbabilities.ForeColor = System.Drawing.Color.White;
            this.btnShowProbabilities.Location = new System.Drawing.Point(195, 610);
            this.btnShowProbabilities.Name = "btnShowProbabilities";
            this.btnShowProbabilities.Size = new System.Drawing.Size(165, 40);
            this.btnShowProbabilities.TabIndex = 4;
            this.btnShowProbabilities.Text = "ВЕРОЯТНОСТИ";
            this.btnShowProbabilities.UseVisualStyleBackColor = false;
            this.btnShowProbabilities.Click += new System.EventHandler(this.BtnShowProbabilities_Click);
            // 
            // btnShowRules
            // 
            this.btnShowRules.BackColor = System.Drawing.Color.SteelBlue;
            this.btnShowRules.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnShowRules.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnShowRules.ForeColor = System.Drawing.Color.White;
            this.btnShowRules.Location = new System.Drawing.Point(20, 610);
            this.btnShowRules.Name = "btnShowRules";
            this.btnShowRules.Size = new System.Drawing.Size(165, 40);
            this.btnShowRules.TabIndex = 3;
            this.btnShowRules.Text = "АНАЛИЗ ПРАВИЛ";
            this.btnShowRules.UseVisualStyleBackColor = false;
            this.btnShowRules.Click += new System.EventHandler(this.BtnShowRules_Click);
            // 
            // groupProbParams
            // 
            this.groupProbParams.Controls.Add(this.numConfidenceHE2);
            this.groupProbParams.Controls.Add(this.numConfidenceHE1);
            this.groupProbParams.Controls.Add(this.numProbHNotE);
            this.groupProbParams.Controls.Add(this.numProbHE);
            this.groupProbParams.Controls.Add(this.numProbE);
            this.groupProbParams.Controls.Add(this.lblConfidenceHE2);
            this.groupProbParams.Controls.Add(this.lblConfidenceHE1);
            this.groupProbParams.Controls.Add(this.lblProbHNotE);
            this.groupProbParams.Controls.Add(this.lblProbHE);
            this.groupProbParams.Controls.Add(this.lblProbE);
            this.groupProbParams.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.groupProbParams.Location = new System.Drawing.Point(20, 340);
            this.groupProbParams.Name = "groupProbParams";
            this.groupProbParams.Size = new System.Drawing.Size(340, 190);
            this.groupProbParams.TabIndex = 2;
            this.groupProbParams.TabStop = false;
            this.groupProbParams.Text = "ВЕРОЯТНОСТНЫЕ ПАРАМЕТРЫ";
            // 
            // numConfidenceHE2
            // 
            this.numConfidenceHE2.DecimalPlaces = 2;
            this.numConfidenceHE2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.numConfidenceHE2.Increment = new decimal(new int[] {
            1,
            0,
            0,
            131072});
            this.numConfidenceHE2.Location = new System.Drawing.Point(220, 150);
            this.numConfidenceHE2.Maximum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numConfidenceHE2.Name = "numConfidenceHE2";
            this.numConfidenceHE2.Size = new System.Drawing.Size(100, 21);
            this.numConfidenceHE2.TabIndex = 9;
            this.numConfidenceHE2.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numConfidenceHE2.Value = new decimal(new int[] {
            97,
            0,
            0,
            131072});
            // 
            // numConfidenceHE1
            // 
            this.numConfidenceHE1.DecimalPlaces = 2;
            this.numConfidenceHE1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.numConfidenceHE1.Increment = new decimal(new int[] {
            1,
            0,
            0,
            131072});
            this.numConfidenceHE1.Location = new System.Drawing.Point(220, 120);
            this.numConfidenceHE1.Maximum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numConfidenceHE1.Name = "numConfidenceHE1";
            this.numConfidenceHE1.Size = new System.Drawing.Size(100, 21);
            this.numConfidenceHE1.TabIndex = 8;
            this.numConfidenceHE1.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numConfidenceHE1.Value = new decimal(new int[] {
            89,
            0,
            0,
            131072});
            // 
            // numProbHNotE
            // 
            this.numProbHNotE.DecimalPlaces = 2;
            this.numProbHNotE.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.numProbHNotE.Increment = new decimal(new int[] {
            1,
            0,
            0,
            131072});
            this.numProbHNotE.Location = new System.Drawing.Point(220, 90);
            this.numProbHNotE.Maximum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numProbHNotE.Name = "numProbHNotE";
            this.numProbHNotE.Size = new System.Drawing.Size(100, 21);
            this.numProbHNotE.TabIndex = 7;
            this.numProbHNotE.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numProbHNotE.Value = new decimal(new int[] {
            1,
            0,
            0,
            131072});
            // 
            // numProbHE
            // 
            this.numProbHE.DecimalPlaces = 2;
            this.numProbHE.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.numProbHE.Increment = new decimal(new int[] {
            1,
            0,
            0,
            131072});
            this.numProbHE.Location = new System.Drawing.Point(220, 60);
            this.numProbHE.Maximum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numProbHE.Name = "numProbHE";
            this.numProbHE.Size = new System.Drawing.Size(100, 21);
            this.numProbHE.TabIndex = 6;
            this.numProbHE.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numProbHE.Value = new decimal(new int[] {
            89,
            0,
            0,
            131072});
            // 
            // numProbE
            // 
            this.numProbE.DecimalPlaces = 2;
            this.numProbE.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.numProbE.Increment = new decimal(new int[] {
            1,
            0,
            0,
            131072});
            this.numProbE.Location = new System.Drawing.Point(220, 30);
            this.numProbE.Maximum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numProbE.Name = "numProbE";
            this.numProbE.Size = new System.Drawing.Size(100, 21);
            this.numProbE.TabIndex = 5;
            this.numProbE.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numProbE.Value = new decimal(new int[] {
            74,
            0,
            0,
            131072});
            // 
            // lblConfidenceHE2
            // 
            this.lblConfidenceHE2.AutoSize = true;
            this.lblConfidenceHE2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblConfidenceHE2.Location = new System.Drawing.Point(20, 152);
            this.lblConfidenceHE2.Name = "lblConfidenceHE2";
            this.lblConfidenceHE2.Size = new System.Drawing.Size(89, 15);
            this.lblConfidenceHE2.TabIndex = 4;
            this.lblConfidenceHE2.Text = "MD(H|E2), 0-1:";
            // 
            // lblConfidenceHE1
            // 
            this.lblConfidenceHE1.AutoSize = true;
            this.lblConfidenceHE1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblConfidenceHE1.Location = new System.Drawing.Point(20, 122);
            this.lblConfidenceHE1.Name = "lblConfidenceHE1";
            this.lblConfidenceHE1.Size = new System.Drawing.Size(89, 15);
            this.lblConfidenceHE1.TabIndex = 3;
            this.lblConfidenceHE1.Text = "MD(H|E1), 0-1:";
            // 
            // lblProbHNotE
            // 
            this.lblProbHNotE.AutoSize = true;
            this.lblProbHNotE.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblProbHNotE.Location = new System.Drawing.Point(20, 92);
            this.lblProbHNotE.Name = "lblProbHNotE";
            this.lblProbHNotE.Size = new System.Drawing.Size(77, 15);
            this.lblProbHNotE.TabIndex = 2;
            this.lblProbHNotE.Text = "P(H|¬E), 0-1:";
            // 
            // lblProbHE
            // 
            this.lblProbHE.AutoSize = true;
            this.lblProbHE.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblProbHE.Location = new System.Drawing.Point(20, 62);
            this.lblProbHE.Name = "lblProbHE";
            this.lblProbHE.Size = new System.Drawing.Size(70, 15);
            this.lblProbHE.TabIndex = 1;
            this.lblProbHE.Text = "P(H|E), 0-1:";
            // 
            // lblProbE
            // 
            this.lblProbE.AutoSize = true;
            this.lblProbE.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblProbE.Location = new System.Drawing.Point(20, 32);
            this.lblProbE.Name = "lblProbE";
            this.lblProbE.Size = new System.Drawing.Size(58, 15);
            this.lblProbE.TabIndex = 0;
            this.lblProbE.Text = "P(E), 0-1:";
            // 
            // btnAnalyze
            // 
            this.btnAnalyze.BackColor = System.Drawing.Color.SteelBlue;
            this.btnAnalyze.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAnalyze.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnAnalyze.ForeColor = System.Drawing.Color.White;
            this.btnAnalyze.Location = new System.Drawing.Point(20, 550);
            this.btnAnalyze.Name = "btnAnalyze";
            this.btnAnalyze.Size = new System.Drawing.Size(340, 50);
            this.btnAnalyze.TabIndex = 1;
            this.btnAnalyze.Text = "АНАЛИЗИРОВАТЬ РЕЗОНАНС";
            this.btnAnalyze.UseVisualStyleBackColor = false;
            this.btnAnalyze.Click += new System.EventHandler(this.btnAnalyze_Click);
            // 
            // groupShipParams
            // 
            this.groupShipParams.Controls.Add(this.numCourseAngle);
            this.groupShipParams.Controls.Add(this.numPitchAmplitude);
            this.groupShipParams.Controls.Add(this.numRollAmplitude);
            this.groupShipParams.Controls.Add(this.numWaveLength);
            this.groupShipParams.Controls.Add(this.numShipSpeed);
            this.groupShipParams.Controls.Add(this.numMetacenterHeight);
            this.groupShipParams.Controls.Add(this.numShipDraft);
            this.groupShipParams.Controls.Add(this.numShipWidth);
            this.groupShipParams.Controls.Add(this.numShipLength);
            this.groupShipParams.Controls.Add(this.lblCourseAngle);
            this.groupShipParams.Controls.Add(this.lblPitchAmplitude);
            this.groupShipParams.Controls.Add(this.lblRollAmplitude);
            this.groupShipParams.Controls.Add(this.lblWaveLength);
            this.groupShipParams.Controls.Add(this.lblShipSpeed);
            this.groupShipParams.Controls.Add(this.lblMetacenterHeight);
            this.groupShipParams.Controls.Add(this.lblShipDraft);
            this.groupShipParams.Controls.Add(this.lblShipWidth);
            this.groupShipParams.Controls.Add(this.lblShipLength);
            this.groupShipParams.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.groupShipParams.Location = new System.Drawing.Point(20, 20);
            this.groupShipParams.Name = "groupShipParams";
            this.groupShipParams.Size = new System.Drawing.Size(340, 300);
            this.groupShipParams.TabIndex = 0;
            this.groupShipParams.TabStop = false;
            this.groupShipParams.Text = "ПАРАМЕТРЫ КОРАБЛЯ";
            // 
            // numCourseAngle
            // 
            this.numCourseAngle.DecimalPlaces = 1;
            this.numCourseAngle.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.numCourseAngle.Location = new System.Drawing.Point(220, 260);
            this.numCourseAngle.Maximum = new decimal(new int[] {
            180,
            0,
            0,
            0});
            this.numCourseAngle.Name = "numCourseAngle";
            this.numCourseAngle.Size = new System.Drawing.Size(100, 21);
            this.numCourseAngle.TabIndex = 17;
            this.numCourseAngle.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numCourseAngle.Value = new decimal(new int[] {
            45,
            0,
            0,
            0});
            // 
            // numPitchAmplitude
            // 
            this.numPitchAmplitude.DecimalPlaces = 1;
            this.numPitchAmplitude.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.numPitchAmplitude.Location = new System.Drawing.Point(220, 230);
            this.numPitchAmplitude.Maximum = new decimal(new int[] {
            30,
            0,
            0,
            0});
            this.numPitchAmplitude.Name = "numPitchAmplitude";
            this.numPitchAmplitude.Size = new System.Drawing.Size(100, 21);
            this.numPitchAmplitude.TabIndex = 16;
            this.numPitchAmplitude.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numPitchAmplitude.Value = new decimal(new int[] {
            4,
            0,
            0,
            0});
            // 
            // numRollAmplitude
            // 
            this.numRollAmplitude.DecimalPlaces = 1;
            this.numRollAmplitude.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.numRollAmplitude.Location = new System.Drawing.Point(220, 200);
            this.numRollAmplitude.Maximum = new decimal(new int[] {
            45,
            0,
            0,
            0});
            this.numRollAmplitude.Name = "numRollAmplitude";
            this.numRollAmplitude.Size = new System.Drawing.Size(100, 21);
            this.numRollAmplitude.TabIndex = 15;
            this.numRollAmplitude.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numRollAmplitude.Value = new decimal(new int[] {
            19,
            0,
            0,
            0});
            // 
            // numWaveLength
            // 
            this.numWaveLength.DecimalPlaces = 1;
            this.numWaveLength.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.numWaveLength.Location = new System.Drawing.Point(220, 170);
            this.numWaveLength.Maximum = new decimal(new int[] {
            200,
            0,
            0,
            0});
            this.numWaveLength.Minimum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.numWaveLength.Name = "numWaveLength";
            this.numWaveLength.Size = new System.Drawing.Size(100, 21);
            this.numWaveLength.TabIndex = 14;
            this.numWaveLength.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numWaveLength.Value = new decimal(new int[] {
            50,
            0,
            0,
            0});
            // 
            // numShipSpeed
            // 
            this.numShipSpeed.DecimalPlaces = 1;
            this.numShipSpeed.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.numShipSpeed.Location = new System.Drawing.Point(220, 140);
            this.numShipSpeed.Maximum = new decimal(new int[] {
            40,
            0,
            0,
            0});
            this.numShipSpeed.Name = "numShipSpeed";
            this.numShipSpeed.Size = new System.Drawing.Size(100, 21);
            this.numShipSpeed.TabIndex = 13;
            this.numShipSpeed.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numShipSpeed.Value = new decimal(new int[] {
            12,
            0,
            0,
            0});
            // 
            // numMetacenterHeight
            // 
            this.numMetacenterHeight.DecimalPlaces = 2;
            this.numMetacenterHeight.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.numMetacenterHeight.Increment = new decimal(new int[] {
            1,
            0,
            0,
            131072});
            this.numMetacenterHeight.Location = new System.Drawing.Point(220, 110);
            this.numMetacenterHeight.Maximum = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.numMetacenterHeight.Name = "numMetacenterHeight";
            this.numMetacenterHeight.Size = new System.Drawing.Size(100, 21);
            this.numMetacenterHeight.TabIndex = 12;
            this.numMetacenterHeight.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numMetacenterHeight.Value = new decimal(new int[] {
            55,
            0,
            0,
            131072});
            // 
            // numShipDraft
            // 
            this.numShipDraft.DecimalPlaces = 1;
            this.numShipDraft.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.numShipDraft.Location = new System.Drawing.Point(220, 80);
            this.numShipDraft.Maximum = new decimal(new int[] {
            15,
            0,
            0,
            0});
            this.numShipDraft.Name = "numShipDraft";
            this.numShipDraft.Size = new System.Drawing.Size(100, 21);
            this.numShipDraft.TabIndex = 11;
            this.numShipDraft.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numShipDraft.Value = new decimal(new int[] {
            36,
            0,
            0,
            65536});
            // 
            // numShipWidth
            // 
            this.numShipWidth.DecimalPlaces = 1;
            this.numShipWidth.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.numShipWidth.Location = new System.Drawing.Point(220, 50);
            this.numShipWidth.Maximum = new decimal(new int[] {
            30,
            0,
            0,
            0});
            this.numShipWidth.Name = "numShipWidth";
            this.numShipWidth.Size = new System.Drawing.Size(100, 21);
            this.numShipWidth.TabIndex = 10;
            this.numShipWidth.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numShipWidth.Value = new decimal(new int[] {
            85,
            0,
            0,
            65536});
            // 
            // numShipLength
            // 
            this.numShipLength.DecimalPlaces = 1;
            this.numShipLength.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.numShipLength.Location = new System.Drawing.Point(220, 20);
            this.numShipLength.Maximum = new decimal(new int[] {
            200,
            0,
            0,
            0});
            this.numShipLength.Name = "numShipLength";
            this.numShipLength.Size = new System.Drawing.Size(100, 21);
            this.numShipLength.TabIndex = 9;
            this.numShipLength.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numShipLength.Value = new decimal(new int[] {
            50,
            0,
            0,
            0});
            // 
            // lblCourseAngle
            // 
            this.lblCourseAngle.AutoSize = true;
            this.lblCourseAngle.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblCourseAngle.Location = new System.Drawing.Point(20, 262);
            this.lblCourseAngle.Name = "lblCourseAngle";
            this.lblCourseAngle.Size = new System.Drawing.Size(135, 15);
            this.lblCourseAngle.TabIndex = 8;
            this.lblCourseAngle.Text = "Курсовой угол φ, град:";
            // 
            // lblPitchAmplitude
            // 
            this.lblPitchAmplitude.AutoSize = true;
            this.lblPitchAmplitude.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblPitchAmplitude.Location = new System.Drawing.Point(20, 232);
            this.lblPitchAmplitude.Name = "lblPitchAmplitude";
            this.lblPitchAmplitude.Size = new System.Drawing.Size(136, 15);
            this.lblPitchAmplitude.TabIndex = 7;
            this.lblPitchAmplitude.Text = "Амплитуда килевой ψ:";
            // 
            // lblRollAmplitude
            // 
            this.lblRollAmplitude.AutoSize = true;
            this.lblRollAmplitude.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblRollAmplitude.Location = new System.Drawing.Point(20, 202);
            this.lblRollAmplitude.Name = "lblRollAmplitude";
            this.lblRollAmplitude.Size = new System.Drawing.Size(142, 15);
            this.lblRollAmplitude.TabIndex = 6;
            this.lblRollAmplitude.Text = "Амплитуда бортовой θ:";
            // 
            // lblWaveLength
            // 
            this.lblWaveLength.AutoSize = true;
            this.lblWaveLength.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblWaveLength.Location = new System.Drawing.Point(20, 172);
            this.lblWaveLength.Name = "lblWaveLength";
            this.lblWaveLength.Size = new System.Drawing.Size(111, 15);
            this.lblWaveLength.TabIndex = 5;
            this.lblWaveLength.Text = "Длина волны λ, м:";
            // 
            // lblShipSpeed
            // 
            this.lblShipSpeed.AutoSize = true;
            this.lblShipSpeed.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblShipSpeed.Location = new System.Drawing.Point(20, 142);
            this.lblShipSpeed.Name = "lblShipSpeed";
            this.lblShipSpeed.Size = new System.Drawing.Size(159, 15);
            this.lblShipSpeed.TabIndex = 4;
            this.lblShipSpeed.Text = "Скорость корабля V, узлы:";
            // 
            // lblMetacenterHeight
            // 
            this.lblMetacenterHeight.AutoSize = true;
            this.lblMetacenterHeight.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblMetacenterHeight.Location = new System.Drawing.Point(20, 112);
            this.lblMetacenterHeight.Name = "lblMetacenterHeight";
            this.lblMetacenterHeight.Size = new System.Drawing.Size(194, 15);
            this.lblMetacenterHeight.TabIndex = 3;
            this.lblMetacenterHeight.Text = "Метацентрическая высота h, м:";
            // 
            // lblShipDraft
            // 
            this.lblShipDraft.AutoSize = true;
            this.lblShipDraft.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblShipDraft.Location = new System.Drawing.Point(20, 82);
            this.lblShipDraft.Name = "lblShipDraft";
            this.lblShipDraft.Size = new System.Drawing.Size(128, 15);
            this.lblShipDraft.TabIndex = 2;
            this.lblShipDraft.Text = "Осадка корабля T, м:";
            // 
            // lblShipWidth
            // 
            this.lblShipWidth.AutoSize = true;
            this.lblShipWidth.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblShipWidth.Location = new System.Drawing.Point(20, 52);
            this.lblShipWidth.Name = "lblShipWidth";
            this.lblShipWidth.Size = new System.Drawing.Size(133, 15);
            this.lblShipWidth.TabIndex = 1;
            this.lblShipWidth.Text = "Ширина корабля B, м:";
            // 
            // lblShipLength
            // 
            this.lblShipLength.AutoSize = true;
            this.lblShipLength.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblShipLength.Location = new System.Drawing.Point(20, 22);
            this.lblShipLength.Name = "lblShipLength";
            this.lblShipLength.Size = new System.Drawing.Size(123, 15);
            this.lblShipLength.TabIndex = 0;
            this.lblShipLength.Text = "Длина корабля L, м:";
            // 
            // panelRight
            // 
            this.panelRight.Controls.Add(this.tabControl);
            this.panelRight.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelRight.Location = new System.Drawing.Point(380, 0);
            this.panelRight.Name = "panelRight";
            this.panelRight.Size = new System.Drawing.Size(620, 700);
            this.panelRight.TabIndex = 1;
            // 
            // tabControl
            // 
            this.tabControl.Controls.Add(this.tabPageResults);
            this.tabControl.Controls.Add(this.tabPageDiagram);
            this.tabControl.Controls.Add(this.tabPageMembership);
            this.tabControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl.Location = new System.Drawing.Point(0, 0);
            this.tabControl.Name = "tabControl";
            this.tabControl.SelectedIndex = 0;
            this.tabControl.Size = new System.Drawing.Size(620, 700);
            this.tabControl.TabIndex = 0;
            // 
            // tabPageResults
            // 
            this.tabPageResults.Controls.Add(this.txtResults);
            this.tabPageResults.Location = new System.Drawing.Point(4, 24);
            this.tabPageResults.Name = "tabPageResults";
            this.tabPageResults.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageResults.Size = new System.Drawing.Size(612, 672);
            this.tabPageResults.TabIndex = 0;
            this.tabPageResults.Text = "Результаты";
            this.tabPageResults.UseVisualStyleBackColor = true;
            // 
            // txtResults
            // 
            this.txtResults.BackColor = System.Drawing.Color.WhiteSmoke;
            this.txtResults.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtResults.Font = new System.Drawing.Font("Consolas", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.txtResults.Location = new System.Drawing.Point(3, 3);
            this.txtResults.Name = "txtResults";
            this.txtResults.ReadOnly = true;
            this.txtResults.Size = new System.Drawing.Size(606, 666);
            this.txtResults.TabIndex = 0;
            this.txtResults.Text = "";
            // 
            // tabPageDiagram
            // 
            this.tabPageDiagram.Controls.Add(this.picDiagram);
            this.tabPageDiagram.Location = new System.Drawing.Point(4, 22);
            this.tabPageDiagram.Name = "tabPageDiagram";
            this.tabPageDiagram.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageDiagram.Size = new System.Drawing.Size(612, 674);
            this.tabPageDiagram.TabIndex = 1;
            this.tabPageDiagram.Text = "Диаграмма качки";
            this.tabPageDiagram.UseVisualStyleBackColor = true;
            // 
            // picDiagram
            // 
            this.picDiagram.BackColor = System.Drawing.Color.White;
            this.picDiagram.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picDiagram.Dock = System.Windows.Forms.DockStyle.Fill;
            this.picDiagram.Location = new System.Drawing.Point(3, 3);
            this.picDiagram.Name = "picDiagram";
            this.picDiagram.Size = new System.Drawing.Size(606, 668);
            this.picDiagram.TabIndex = 1;
            this.picDiagram.TabStop = false;
            this.picDiagram.Paint += new System.Windows.Forms.PaintEventHandler(this.picDiagram_Paint);
            // 
            // tabPageMembership
            // 
            this.tabPageMembership.Controls.Add(this.picMembershipGraphs);
            this.tabPageMembership.Location = new System.Drawing.Point(4, 22);
            this.tabPageMembership.Name = "tabPageMembership";
            this.tabPageMembership.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageMembership.Size = new System.Drawing.Size(612, 674);
            this.tabPageMembership.TabIndex = 2;
            this.tabPageMembership.Text = "Функции принадлежности";
            this.tabPageMembership.UseVisualStyleBackColor = true;
            // 
            // picMembershipGraphs
            // 
            this.picMembershipGraphs.BackColor = System.Drawing.Color.White;
            this.picMembershipGraphs.Dock = System.Windows.Forms.DockStyle.Fill;
            this.picMembershipGraphs.Location = new System.Drawing.Point(3, 3);
            this.picMembershipGraphs.Name = "picMembershipGraphs";
            this.picMembershipGraphs.Size = new System.Drawing.Size(606, 668);
            this.picMembershipGraphs.TabIndex = 0;
            this.picMembershipGraphs.TabStop = false;
            this.picMembershipGraphs.Paint += new System.Windows.Forms.PaintEventHandler(this.PicMembershipGraphs_Paint);
            // 
            // ControlForm
            // 
            this.ClientSize = new System.Drawing.Size(1000, 700);
            this.Controls.Add(this.panelRight);
            this.Controls.Add(this.panelLeft);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.MinimumSize = new System.Drawing.Size(1016, 739);
            this.Name = "ControlForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Система контроля резонансных режимов качки";
            this.panelLeft.ResumeLayout(false);
            this.groupProbParams.ResumeLayout(false);
            this.groupProbParams.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numConfidenceHE2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numConfidenceHE1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numProbHNotE)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numProbHE)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numProbE)).EndInit();
            this.groupShipParams.ResumeLayout(false);
            this.groupShipParams.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numCourseAngle)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPitchAmplitude)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numRollAmplitude)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numWaveLength)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numShipSpeed)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMetacenterHeight)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numShipDraft)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numShipWidth)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numShipLength)).EndInit();
            this.panelRight.ResumeLayout(false);
            this.tabControl.ResumeLayout(false);
            this.tabPageResults.ResumeLayout(false);
            this.tabPageDiagram.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picDiagram)).EndInit();
            this.tabPageMembership.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picMembershipGraphs)).EndInit();
            this.ResumeLayout(false);

        }
    }
}