namespace KeyGenerator
{
    partial class FormKeyGenerator
    {
        /// <summary>
        /// Erforderliche Designervariable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Verwendete Ressourcen bereinigen.
        /// </summary>
        /// <param name="disposing">True, wenn verwaltete Ressourcen gelöscht werden sollen; andernfalls False.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Vom Windows Form-Designer generierter Code

        /// <summary>
        /// Erforderliche Methode für die Designerunterstützung.
        /// Der Inhalt der Methode darf nicht mit dem Code-Editor geändert werden.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormKeyGenerator));
            this.tableLayoutPanelMain = new System.Windows.Forms.TableLayoutPanel();
            this.panelFields = new System.Windows.Forms.Panel();
            this.tableLayoutPanelFields = new System.Windows.Forms.TableLayoutPanel();
            this.checkBoxOptionTransportRules = new System.Windows.Forms.CheckBox();
            this.labelOptionTransportRules = new System.Windows.Forms.Label();
            this.numericUpDownLicenseTimePeriod = new System.Windows.Forms.NumericUpDown();
            this.labelLicenseTimePeriod = new System.Windows.Forms.Label();
            this.checkBoxServerEditionLogin = new System.Windows.Forms.CheckBox();
            this.labelServerEditionLogin = new System.Windows.Forms.Label();
            this.labelServerEdition = new System.Windows.Forms.Label();
            this.buttonCreateLicenseData = new System.Windows.Forms.Button();
            this.labelMaximumCountOfUsers = new System.Windows.Forms.Label();
            this.maskedTextBoxProductId = new System.Windows.Forms.MaskedTextBox();
            this.labelProductId = new System.Windows.Forms.Label();
            this.labelLicenseIsValidUntilDate = new System.Windows.Forms.Label();
            this.labelLicenseType = new System.Windows.Forms.Label();
            this.labelLicenseDate = new System.Windows.Forms.Label();
            this.labelLicenseKey = new System.Windows.Forms.Label();
            this.maskedTextBoxLicenseKey = new System.Windows.Forms.MaskedTextBox();
            this.comboBoxLicenseType = new System.Windows.Forms.ComboBox();
            this.numericUpDown1 = new System.Windows.Forms.NumericUpDown();
            this.dateTimePicker1 = new System.Windows.Forms.DateTimePicker();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.checkBoxServerEdition = new System.Windows.Forms.CheckBox();
            this.labelOptionPackageMarking = new System.Windows.Forms.Label();
            this.checkBoxOptionPackageMarking = new System.Windows.Forms.CheckBox();
            this.tableLayoutPanelMain.SuspendLayout();
            this.panelFields.SuspendLayout();
            this.tableLayoutPanelFields.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownLicenseTimePeriod)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown1)).BeginInit();
            this.SuspendLayout();
            // 
            // tableLayoutPanelMain
            // 
            this.tableLayoutPanelMain.ColumnCount = 1;
            this.tableLayoutPanelMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanelMain.Controls.Add(this.panelFields, 0, 0);
            this.tableLayoutPanelMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanelMain.Location = new System.Drawing.Point(8, 8);
            this.tableLayoutPanelMain.Name = "tableLayoutPanelMain";
            this.tableLayoutPanelMain.RowCount = 1;
            this.tableLayoutPanelMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanelMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanelMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanelMain.Size = new System.Drawing.Size(368, 365);
            this.tableLayoutPanelMain.TabIndex = 0;
            // 
            // panelFields
            // 
            this.panelFields.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panelFields.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelFields.Controls.Add(this.tableLayoutPanelFields);
            this.panelFields.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelFields.Location = new System.Drawing.Point(3, 3);
            this.panelFields.Name = "panelFields";
            this.panelFields.Padding = new System.Windows.Forms.Padding(5);
            this.panelFields.Size = new System.Drawing.Size(362, 359);
            this.panelFields.TabIndex = 0;
            // 
            // tableLayoutPanelFields
            // 
            this.tableLayoutPanelFields.ColumnCount = 5;
            this.tableLayoutPanelFields.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tableLayoutPanelFields.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 60F));
            this.tableLayoutPanelFields.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 60F));
            this.tableLayoutPanelFields.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 60F));
            this.tableLayoutPanelFields.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanelFields.Controls.Add(this.checkBoxOptionPackageMarking, 1, 5);
            this.tableLayoutPanelFields.Controls.Add(this.labelOptionPackageMarking, 0, 5);
            this.tableLayoutPanelFields.Controls.Add(this.checkBoxOptionTransportRules, 1, 4);
            this.tableLayoutPanelFields.Controls.Add(this.labelOptionTransportRules, 0, 4);
            this.tableLayoutPanelFields.Controls.Add(this.numericUpDownLicenseTimePeriod, 1, 9);
            this.tableLayoutPanelFields.Controls.Add(this.labelLicenseTimePeriod, 0, 9);
            this.tableLayoutPanelFields.Controls.Add(this.checkBoxServerEditionLogin, 1, 2);
            this.tableLayoutPanelFields.Controls.Add(this.labelServerEditionLogin, 0, 2);
            this.tableLayoutPanelFields.Controls.Add(this.labelServerEdition, 0, 1);
            this.tableLayoutPanelFields.Controls.Add(this.buttonCreateLicenseData, 1, 11);
            this.tableLayoutPanelFields.Controls.Add(this.labelMaximumCountOfUsers, 0, 3);
            this.tableLayoutPanelFields.Controls.Add(this.maskedTextBoxProductId, 1, 6);
            this.tableLayoutPanelFields.Controls.Add(this.labelProductId, 0, 6);
            this.tableLayoutPanelFields.Controls.Add(this.labelLicenseIsValidUntilDate, 0, 10);
            this.tableLayoutPanelFields.Controls.Add(this.labelLicenseType, 0, 0);
            this.tableLayoutPanelFields.Controls.Add(this.labelLicenseDate, 0, 8);
            this.tableLayoutPanelFields.Controls.Add(this.labelLicenseKey, 0, 7);
            this.tableLayoutPanelFields.Controls.Add(this.maskedTextBoxLicenseKey, 1, 7);
            this.tableLayoutPanelFields.Controls.Add(this.comboBoxLicenseType, 1, 0);
            this.tableLayoutPanelFields.Controls.Add(this.numericUpDown1, 1, 3);
            this.tableLayoutPanelFields.Controls.Add(this.dateTimePicker1, 1, 8);
            this.tableLayoutPanelFields.Controls.Add(this.textBox1, 1, 10);
            this.tableLayoutPanelFields.Controls.Add(this.checkBoxServerEdition, 1, 1);
            this.tableLayoutPanelFields.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanelFields.Location = new System.Drawing.Point(5, 5);
            this.tableLayoutPanelFields.Margin = new System.Windows.Forms.Padding(0);
            this.tableLayoutPanelFields.Name = "tableLayoutPanelFields";
            this.tableLayoutPanelFields.RowCount = 13;
            this.tableLayoutPanelFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.tableLayoutPanelFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.tableLayoutPanelFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.tableLayoutPanelFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.tableLayoutPanelFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.tableLayoutPanelFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.tableLayoutPanelFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.tableLayoutPanelFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.tableLayoutPanelFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.tableLayoutPanelFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.tableLayoutPanelFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.tableLayoutPanelFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.tableLayoutPanelFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanelFields.Size = new System.Drawing.Size(350, 347);
            this.tableLayoutPanelFields.TabIndex = 0;
            // 
            // checkBoxOptionTransportRules
            // 
            this.checkBoxOptionTransportRules.AutoSize = true;
            this.checkBoxOptionTransportRules.Dock = System.Windows.Forms.DockStyle.Fill;
            this.checkBoxOptionTransportRules.Location = new System.Drawing.Point(169, 115);
            this.checkBoxOptionTransportRules.Name = "checkBoxOptionTransportRules";
            this.checkBoxOptionTransportRules.Size = new System.Drawing.Size(54, 22);
            this.checkBoxOptionTransportRules.TabIndex = 9;
            this.checkBoxOptionTransportRules.UseVisualStyleBackColor = true;
            // 
            // labelOptionTransportRules
            // 
            this.labelOptionTransportRules.AutoSize = true;
            this.labelOptionTransportRules.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelOptionTransportRules.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.labelOptionTransportRules.Location = new System.Drawing.Point(3, 112);
            this.labelOptionTransportRules.Name = "labelOptionTransportRules";
            this.labelOptionTransportRules.Size = new System.Drawing.Size(160, 28);
            this.labelOptionTransportRules.TabIndex = 8;
            this.labelOptionTransportRules.Text = "Option Transportregeln:";
            this.labelOptionTransportRules.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // numericUpDownLicenseTimePeriod
            // 
            this.numericUpDownLicenseTimePeriod.Dock = System.Windows.Forms.DockStyle.Fill;
            this.numericUpDownLicenseTimePeriod.Location = new System.Drawing.Point(169, 255);
            this.numericUpDownLicenseTimePeriod.Maximum = new decimal(new int[] {
            36,
            0,
            0,
            0});
            this.numericUpDownLicenseTimePeriod.Name = "numericUpDownLicenseTimePeriod";
            this.numericUpDownLicenseTimePeriod.Size = new System.Drawing.Size(54, 22);
            this.numericUpDownLicenseTimePeriod.TabIndex = 19;
            // 
            // labelLicenseTimePeriod
            // 
            this.labelLicenseTimePeriod.AutoSize = true;
            this.labelLicenseTimePeriod.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelLicenseTimePeriod.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.labelLicenseTimePeriod.Location = new System.Drawing.Point(3, 252);
            this.labelLicenseTimePeriod.Name = "labelLicenseTimePeriod";
            this.labelLicenseTimePeriod.Size = new System.Drawing.Size(160, 28);
            this.labelLicenseTimePeriod.TabIndex = 18;
            this.labelLicenseTimePeriod.Text = "Lizenzdauer (Monate):";
            this.labelLicenseTimePeriod.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // checkBoxServerEditionLogin
            // 
            this.checkBoxServerEditionLogin.AutoSize = true;
            this.checkBoxServerEditionLogin.Checked = true;
            this.checkBoxServerEditionLogin.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkBoxServerEditionLogin.Dock = System.Windows.Forms.DockStyle.Fill;
            this.checkBoxServerEditionLogin.Location = new System.Drawing.Point(169, 59);
            this.checkBoxServerEditionLogin.Name = "checkBoxServerEditionLogin";
            this.checkBoxServerEditionLogin.Size = new System.Drawing.Size(54, 22);
            this.checkBoxServerEditionLogin.TabIndex = 5;
            this.checkBoxServerEditionLogin.UseVisualStyleBackColor = true;
            // 
            // labelServerEditionLogin
            // 
            this.labelServerEditionLogin.AutoSize = true;
            this.labelServerEditionLogin.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelServerEditionLogin.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.labelServerEditionLogin.Location = new System.Drawing.Point(3, 56);
            this.labelServerEditionLogin.Name = "labelServerEditionLogin";
            this.labelServerEditionLogin.Size = new System.Drawing.Size(160, 28);
            this.labelServerEditionLogin.TabIndex = 4;
            this.labelServerEditionLogin.Text = "Server-Edition Login:";
            this.labelServerEditionLogin.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // labelServerEdition
            // 
            this.labelServerEdition.AutoSize = true;
            this.labelServerEdition.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelServerEdition.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.labelServerEdition.Location = new System.Drawing.Point(3, 28);
            this.labelServerEdition.Name = "labelServerEdition";
            this.labelServerEdition.Size = new System.Drawing.Size(160, 28);
            this.labelServerEdition.TabIndex = 2;
            this.labelServerEdition.Text = "Server-Edition:";
            this.labelServerEdition.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // buttonCreateLicenseData
            // 
            this.tableLayoutPanelFields.SetColumnSpan(this.buttonCreateLicenseData, 3);
            this.buttonCreateLicenseData.Dock = System.Windows.Forms.DockStyle.Fill;
            this.buttonCreateLicenseData.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.buttonCreateLicenseData.Location = new System.Drawing.Point(168, 310);
            this.buttonCreateLicenseData.Margin = new System.Windows.Forms.Padding(2);
            this.buttonCreateLicenseData.Name = "buttonCreateLicenseData";
            this.buttonCreateLicenseData.Size = new System.Drawing.Size(176, 24);
            this.buttonCreateLicenseData.TabIndex = 22;
            this.buttonCreateLicenseData.Text = "Lizenz generieren...";
            this.buttonCreateLicenseData.UseVisualStyleBackColor = true;
            this.buttonCreateLicenseData.Click += new System.EventHandler(this.buttonCreateLicenseData_Click);
            // 
            // labelMaximumCountOfUsers
            // 
            this.labelMaximumCountOfUsers.AutoSize = true;
            this.labelMaximumCountOfUsers.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelMaximumCountOfUsers.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.labelMaximumCountOfUsers.Location = new System.Drawing.Point(3, 84);
            this.labelMaximumCountOfUsers.Name = "labelMaximumCountOfUsers";
            this.labelMaximumCountOfUsers.Size = new System.Drawing.Size(160, 28);
            this.labelMaximumCountOfUsers.TabIndex = 6;
            this.labelMaximumCountOfUsers.Text = "Anzahl Benutzer (inkl. Admin):";
            this.labelMaximumCountOfUsers.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // maskedTextBoxProductId
            // 
            this.maskedTextBoxProductId.BackColor = System.Drawing.Color.White;
            this.tableLayoutPanelFields.SetColumnSpan(this.maskedTextBoxProductId, 3);
            this.maskedTextBoxProductId.Dock = System.Windows.Forms.DockStyle.Fill;
            this.maskedTextBoxProductId.Location = new System.Drawing.Point(169, 171);
            this.maskedTextBoxProductId.Mask = "&&&&-&&&&-&&&&-&&&&";
            this.maskedTextBoxProductId.Name = "maskedTextBoxProductId";
            this.maskedTextBoxProductId.PromptChar = 'x';
            this.maskedTextBoxProductId.Size = new System.Drawing.Size(174, 22);
            this.maskedTextBoxProductId.TabIndex = 13;
            // 
            // labelProductId
            // 
            this.labelProductId.AutoSize = true;
            this.labelProductId.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelProductId.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.labelProductId.Location = new System.Drawing.Point(3, 168);
            this.labelProductId.Name = "labelProductId";
            this.labelProductId.Size = new System.Drawing.Size(160, 28);
            this.labelProductId.TabIndex = 12;
            this.labelProductId.Text = "Produkt-ID:";
            this.labelProductId.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // labelLicenseIsValidUntilDate
            // 
            this.labelLicenseIsValidUntilDate.AutoSize = true;
            this.labelLicenseIsValidUntilDate.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelLicenseIsValidUntilDate.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.labelLicenseIsValidUntilDate.Location = new System.Drawing.Point(3, 280);
            this.labelLicenseIsValidUntilDate.Name = "labelLicenseIsValidUntilDate";
            this.labelLicenseIsValidUntilDate.Size = new System.Drawing.Size(160, 28);
            this.labelLicenseIsValidUntilDate.TabIndex = 20;
            this.labelLicenseIsValidUntilDate.Text = "Lizenz ist gültig bis:";
            this.labelLicenseIsValidUntilDate.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // labelLicenseType
            // 
            this.labelLicenseType.AutoSize = true;
            this.labelLicenseType.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelLicenseType.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.labelLicenseType.Location = new System.Drawing.Point(3, 0);
            this.labelLicenseType.Name = "labelLicenseType";
            this.labelLicenseType.Size = new System.Drawing.Size(160, 28);
            this.labelLicenseType.TabIndex = 0;
            this.labelLicenseType.Text = "Lizenztyp:";
            this.labelLicenseType.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // labelLicenseDate
            // 
            this.labelLicenseDate.AutoSize = true;
            this.labelLicenseDate.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelLicenseDate.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.labelLicenseDate.Location = new System.Drawing.Point(3, 224);
            this.labelLicenseDate.Name = "labelLicenseDate";
            this.labelLicenseDate.Size = new System.Drawing.Size(160, 28);
            this.labelLicenseDate.TabIndex = 16;
            this.labelLicenseDate.Text = "Aktivierungsdatum:";
            this.labelLicenseDate.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // labelLicenseKey
            // 
            this.labelLicenseKey.AutoSize = true;
            this.labelLicenseKey.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelLicenseKey.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.labelLicenseKey.Location = new System.Drawing.Point(3, 196);
            this.labelLicenseKey.Name = "labelLicenseKey";
            this.labelLicenseKey.Size = new System.Drawing.Size(160, 28);
            this.labelLicenseKey.TabIndex = 14;
            this.labelLicenseKey.Text = "Aktivierungscode:";
            this.labelLicenseKey.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // maskedTextBoxLicenseKey
            // 
            this.maskedTextBoxLicenseKey.BackColor = System.Drawing.Color.LightGray;
            this.tableLayoutPanelFields.SetColumnSpan(this.maskedTextBoxLicenseKey, 3);
            this.maskedTextBoxLicenseKey.Dock = System.Windows.Forms.DockStyle.Fill;
            this.maskedTextBoxLicenseKey.Location = new System.Drawing.Point(169, 199);
            this.maskedTextBoxLicenseKey.Mask = "&&&&-&&&&-&&&&-&&&&";
            this.maskedTextBoxLicenseKey.Name = "maskedTextBoxLicenseKey";
            this.maskedTextBoxLicenseKey.PromptChar = 'x';
            this.maskedTextBoxLicenseKey.ReadOnly = true;
            this.maskedTextBoxLicenseKey.Size = new System.Drawing.Size(174, 22);
            this.maskedTextBoxLicenseKey.TabIndex = 15;
            this.maskedTextBoxLicenseKey.TabStop = false;
            // 
            // comboBoxLicenseType
            // 
            this.tableLayoutPanelFields.SetColumnSpan(this.comboBoxLicenseType, 3);
            this.comboBoxLicenseType.Dock = System.Windows.Forms.DockStyle.Fill;
            this.comboBoxLicenseType.FormattingEnabled = true;
            this.comboBoxLicenseType.Location = new System.Drawing.Point(169, 3);
            this.comboBoxLicenseType.Name = "comboBoxLicenseType";
            this.comboBoxLicenseType.Size = new System.Drawing.Size(174, 21);
            this.comboBoxLicenseType.TabIndex = 1;
            this.comboBoxLicenseType.SelectedIndexChanged += new System.EventHandler(this.comboBoxLicenseType_SelectedIndexChanged);
            // 
            // numericUpDown1
            // 
            this.numericUpDown1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.numericUpDown1.Location = new System.Drawing.Point(169, 87);
            this.numericUpDown1.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numericUpDown1.Name = "numericUpDown1";
            this.numericUpDown1.Size = new System.Drawing.Size(54, 22);
            this.numericUpDown1.TabIndex = 7;
            this.numericUpDown1.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // dateTimePicker1
            // 
            this.tableLayoutPanelFields.SetColumnSpan(this.dateTimePicker1, 2);
            this.dateTimePicker1.CustomFormat = "";
            this.dateTimePicker1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dateTimePicker1.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dateTimePicker1.Location = new System.Drawing.Point(169, 227);
            this.dateTimePicker1.Name = "dateTimePicker1";
            this.dateTimePicker1.Size = new System.Drawing.Size(114, 22);
            this.dateTimePicker1.TabIndex = 17;
            // 
            // textBox1
            // 
            this.tableLayoutPanelFields.SetColumnSpan(this.textBox1, 2);
            this.textBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.textBox1.Location = new System.Drawing.Point(169, 283);
            this.textBox1.Name = "textBox1";
            this.textBox1.ReadOnly = true;
            this.textBox1.Size = new System.Drawing.Size(114, 22);
            this.textBox1.TabIndex = 21;
            // 
            // checkBoxServerEdition
            // 
            this.checkBoxServerEdition.AutoSize = true;
            this.checkBoxServerEdition.Dock = System.Windows.Forms.DockStyle.Fill;
            this.checkBoxServerEdition.Location = new System.Drawing.Point(169, 31);
            this.checkBoxServerEdition.Name = "checkBoxServerEdition";
            this.checkBoxServerEdition.Size = new System.Drawing.Size(54, 22);
            this.checkBoxServerEdition.TabIndex = 3;
            this.checkBoxServerEdition.UseVisualStyleBackColor = true;
            // 
            // labelOptionPackageMarking
            // 
            this.labelOptionPackageMarking.AutoSize = true;
            this.labelOptionPackageMarking.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelOptionPackageMarking.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.labelOptionPackageMarking.Location = new System.Drawing.Point(3, 140);
            this.labelOptionPackageMarking.Name = "labelOptionPackageMarking";
            this.labelOptionPackageMarking.Size = new System.Drawing.Size(160, 28);
            this.labelOptionPackageMarking.TabIndex = 10;
            this.labelOptionPackageMarking.Text = "Option Kennzeichnung:";
            this.labelOptionPackageMarking.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // checkBoxOptionPackageMarking
            // 
            this.checkBoxOptionPackageMarking.AutoSize = true;
            this.checkBoxOptionPackageMarking.Dock = System.Windows.Forms.DockStyle.Fill;
            this.checkBoxOptionPackageMarking.Location = new System.Drawing.Point(169, 143);
            this.checkBoxOptionPackageMarking.Name = "checkBoxOptionPackageMarking";
            this.checkBoxOptionPackageMarking.Size = new System.Drawing.Size(54, 22);
            this.checkBoxOptionPackageMarking.TabIndex = 11;
            this.checkBoxOptionPackageMarking.UseVisualStyleBackColor = true;
            // 
            // FormKeyGenerator
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(384, 381);
            this.Controls.Add(this.tableLayoutPanelMain);
            this.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MinimumSize = new System.Drawing.Size(400, 420);
            this.Name = "FormKeyGenerator";
            this.Padding = new System.Windows.Forms.Padding(8);
            this.Text = "Lizenzgenerator";
            this.tableLayoutPanelMain.ResumeLayout(false);
            this.panelFields.ResumeLayout(false);
            this.tableLayoutPanelFields.ResumeLayout(false);
            this.tableLayoutPanelFields.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownLicenseTimePeriod)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanelMain;
        private System.Windows.Forms.Panel panelFields;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanelFields;
        private System.Windows.Forms.Button buttonCreateLicenseData;
        private System.Windows.Forms.Label labelMaximumCountOfUsers;
        private System.Windows.Forms.MaskedTextBox maskedTextBoxProductId;
        private System.Windows.Forms.Label labelProductId;
        private System.Windows.Forms.Label labelLicenseIsValidUntilDate;
        private System.Windows.Forms.Label labelLicenseType;
        private System.Windows.Forms.Label labelLicenseDate;
        private System.Windows.Forms.Label labelLicenseKey;
        private System.Windows.Forms.MaskedTextBox maskedTextBoxLicenseKey;
        private System.Windows.Forms.ComboBox comboBoxLicenseType;
        private System.Windows.Forms.NumericUpDown numericUpDown1;
        private System.Windows.Forms.DateTimePicker dateTimePicker1;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Label labelServerEdition;
        private System.Windows.Forms.CheckBox checkBoxServerEdition;
        private System.Windows.Forms.CheckBox checkBoxServerEditionLogin;
        private System.Windows.Forms.Label labelServerEditionLogin;
        private System.Windows.Forms.Label labelLicenseTimePeriod;
        private System.Windows.Forms.NumericUpDown numericUpDownLicenseTimePeriod;
        private System.Windows.Forms.CheckBox checkBoxOptionTransportRules;
        private System.Windows.Forms.Label labelOptionTransportRules;
        private System.Windows.Forms.CheckBox checkBoxOptionPackageMarking;
        private System.Windows.Forms.Label labelOptionPackageMarking;
    }
}

