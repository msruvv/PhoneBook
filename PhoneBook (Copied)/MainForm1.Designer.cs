namespace PhoneBook
{
    partial class MainForm
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.LastNameTextBox = new System.Windows.Forms.TextBox();
            this.NameTextBox = new System.Windows.Forms.TextBox();
            this.PatronymicTextBox = new System.Windows.Forms.TextBox();
            this.StreetTextBox = new System.Windows.Forms.TextBox();
            this.HouseNumericUpDown = new System.Windows.Forms.NumericUpDown();
            this.FlatNumericUpDown = new System.Windows.Forms.NumericUpDown();
            this.PhoneMaskedTextBox = new System.Windows.Forms.MaskedTextBox();
            this.PreviousButton = new System.Windows.Forms.Button();
            this.NextButton = new System.Windows.Forms.Button();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.Quantity_ToolStripStatusLabel = new System.Windows.Forms.ToolStripStatusLabel();
            this.QuantityToolStripStatusLabel = new System.Windows.Forms.ToolStripStatusLabel();
            this.Number_ToolStripStatusLabel = new System.Windows.Forms.ToolStripStatusLabel();
            this.NumberToolStripStatusLabel = new System.Windows.Forms.ToolStripStatusLabel();
            this.MainMenuStrip = new System.Windows.Forms.MenuStrip();
            this.абонентToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.добавитьToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.изменитьToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.удалитьToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.файлToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.открытьToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.новыйСписокToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.добавитьКТекущемуToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.сохранитьToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.поискToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.поискПоФИОToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.поискПоАдресуToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.поискПоНомеруToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.сортировкаToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.поФамилииToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.поВозрастаниюФамилииToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.поУбываниюФамилииToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.поКвартиреToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.поВозрастаниюКвартирыToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.поУбываниюКвартирыToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.поИмениToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.поВозрастаниюИмениToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.поУбываниюИмениToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.поОтчествуToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.поВозрастаниюОтчестваToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.поУбываниюОтчестваToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.поДомуToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.поВозрастаниюДомаToolStripMenuItem2 = new System.Windows.Forms.ToolStripMenuItem();
            this.поУбываниюДомаToolStripMenuItem2 = new System.Windows.Forms.ToolStripMenuItem();
            this.поНомеруToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.поВозрастаниюНомераToolStripMenuItem3 = new System.Windows.Forms.ToolStripMenuItem();
            this.поУбываниюНомераToolStripMenuItem3 = new System.Windows.Forms.ToolStripMenuItem();
            this.поУлицеToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.поВозрастаниюToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.поУбыванияToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.saveFileDialog1 = new System.Windows.Forms.SaveFileDialog();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            ((System.ComponentModel.ISupportInitialize)(this.HouseNumericUpDown)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.FlatNumericUpDown)).BeginInit();
            this.statusStrip1.SuspendLayout();
            this.MainMenuStrip.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label1.Location = new System.Drawing.Point(48, 70);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(144, 37);
            this.label1.TabIndex = 0;
            this.label1.Text = "Фамилия";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label2.Location = new System.Drawing.Point(48, 135);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(78, 37);
            this.label2.TabIndex = 1;
            this.label2.Text = "Имя";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label3.Location = new System.Drawing.Point(48, 203);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(151, 37);
            this.label3.TabIndex = 2;
            this.label3.Text = "Отчество";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label4.Location = new System.Drawing.Point(48, 270);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(103, 37);
            this.label4.TabIndex = 3;
            this.label4.Text = "Улица";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label5.Location = new System.Drawing.Point(48, 336);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(80, 37);
            this.label5.TabIndex = 4;
            this.label5.Text = "Дом";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label6.Location = new System.Drawing.Point(48, 403);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(155, 37);
            this.label6.TabIndex = 5;
            this.label6.Text = "Квартира";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label7.Location = new System.Drawing.Point(48, 463);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(141, 37);
            this.label7.TabIndex = 6;
            this.label7.Text = "Телефон";
            // 
            // LastNameTextBox
            // 
            this.LastNameTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.LastNameTextBox.Location = new System.Drawing.Point(257, 67);
            this.LastNameTextBox.Name = "LastNameTextBox";
            this.LastNameTextBox.Size = new System.Drawing.Size(265, 44);
            this.LastNameTextBox.TabIndex = 7;
            // 
            // NameTextBox
            // 
            this.NameTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.NameTextBox.Location = new System.Drawing.Point(257, 128);
            this.NameTextBox.Name = "NameTextBox";
            this.NameTextBox.Size = new System.Drawing.Size(265, 44);
            this.NameTextBox.TabIndex = 8;
            // 
            // PatronymicTextBox
            // 
            this.PatronymicTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.PatronymicTextBox.Location = new System.Drawing.Point(257, 196);
            this.PatronymicTextBox.Name = "PatronymicTextBox";
            this.PatronymicTextBox.Size = new System.Drawing.Size(265, 44);
            this.PatronymicTextBox.TabIndex = 9;
            // 
            // StreetTextBox
            // 
            this.StreetTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.StreetTextBox.Location = new System.Drawing.Point(257, 263);
            this.StreetTextBox.Name = "StreetTextBox";
            this.StreetTextBox.Size = new System.Drawing.Size(265, 44);
            this.StreetTextBox.TabIndex = 10;
            // 
            // HouseNumericUpDown
            // 
            this.HouseNumericUpDown.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.HouseNumericUpDown.Location = new System.Drawing.Point(257, 329);
            this.HouseNumericUpDown.Maximum = new decimal(new int[] {
            500,
            0,
            0,
            0});
            this.HouseNumericUpDown.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.HouseNumericUpDown.Name = "HouseNumericUpDown";
            this.HouseNumericUpDown.Size = new System.Drawing.Size(265, 44);
            this.HouseNumericUpDown.TabIndex = 11;
            this.HouseNumericUpDown.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // FlatNumericUpDown
            // 
            this.FlatNumericUpDown.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.FlatNumericUpDown.Location = new System.Drawing.Point(257, 396);
            this.FlatNumericUpDown.Maximum = new decimal(new int[] {
            500,
            0,
            0,
            0});
            this.FlatNumericUpDown.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.FlatNumericUpDown.Name = "FlatNumericUpDown";
            this.FlatNumericUpDown.Size = new System.Drawing.Size(265, 44);
            this.FlatNumericUpDown.TabIndex = 12;
            this.FlatNumericUpDown.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // PhoneMaskedTextBox
            // 
            this.PhoneMaskedTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.PhoneMaskedTextBox.Location = new System.Drawing.Point(257, 456);
            this.PhoneMaskedTextBox.Mask = "(999) 000-0009";
            this.PhoneMaskedTextBox.Name = "PhoneMaskedTextBox";
            this.PhoneMaskedTextBox.Size = new System.Drawing.Size(265, 44);
            this.PhoneMaskedTextBox.TabIndex = 13;
            // 
            // PreviousButton
            // 
            this.PreviousButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.PreviousButton.Location = new System.Drawing.Point(192, 533);
            this.PreviousButton.Name = "PreviousButton";
            this.PreviousButton.Size = new System.Drawing.Size(88, 62);
            this.PreviousButton.TabIndex = 0;
            this.PreviousButton.TabStop = false;
            this.PreviousButton.Text = "<";
            this.PreviousButton.UseVisualStyleBackColor = true;
            this.PreviousButton.Click += new System.EventHandler(this.PreviousButton_Click);
            // 
            // NextButton
            // 
            this.NextButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.NextButton.Location = new System.Drawing.Point(307, 533);
            this.NextButton.Name = "NextButton";
            this.NextButton.Size = new System.Drawing.Size(88, 62);
            this.NextButton.TabIndex = 14;
            this.NextButton.Text = ">";
            this.NextButton.UseVisualStyleBackColor = true;
            this.NextButton.Click += new System.EventHandler(this.NextButton_Click);
            // 
            // statusStrip1
            // 
            this.statusStrip1.ImageScalingSize = new System.Drawing.Size(32, 32);
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.Quantity_ToolStripStatusLabel,
            this.QuantityToolStripStatusLabel,
            this.Number_ToolStripStatusLabel,
            this.NumberToolStripStatusLabel});
            this.statusStrip1.Location = new System.Drawing.Point(0, 605);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(589, 46);
            this.statusStrip1.TabIndex = 15;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // Quantity_ToolStripStatusLabel
            // 
            this.Quantity_ToolStripStatusLabel.BorderSides = ((System.Windows.Forms.ToolStripStatusLabelBorderSides)((((System.Windows.Forms.ToolStripStatusLabelBorderSides.Left | System.Windows.Forms.ToolStripStatusLabelBorderSides.Top) 
            | System.Windows.Forms.ToolStripStatusLabelBorderSides.Right) 
            | System.Windows.Forms.ToolStripStatusLabelBorderSides.Bottom)));
            this.Quantity_ToolStripStatusLabel.BorderStyle = System.Windows.Forms.Border3DStyle.SunkenOuter;
            this.Quantity_ToolStripStatusLabel.Name = "Quantity_ToolStripStatusLabel";
            this.Quantity_ToolStripStatusLabel.Size = new System.Drawing.Size(244, 36);
            this.Quantity_ToolStripStatusLabel.Text = "Количество записей";
            // 
            // QuantityToolStripStatusLabel
            // 
            this.QuantityToolStripStatusLabel.AutoSize = false;
            this.QuantityToolStripStatusLabel.BorderSides = ((System.Windows.Forms.ToolStripStatusLabelBorderSides)((((System.Windows.Forms.ToolStripStatusLabelBorderSides.Left | System.Windows.Forms.ToolStripStatusLabelBorderSides.Top) 
            | System.Windows.Forms.ToolStripStatusLabelBorderSides.Right) 
            | System.Windows.Forms.ToolStripStatusLabelBorderSides.Bottom)));
            this.QuantityToolStripStatusLabel.BorderStyle = System.Windows.Forms.Border3DStyle.SunkenOuter;
            this.QuantityToolStripStatusLabel.Name = "QuantityToolStripStatusLabel";
            this.QuantityToolStripStatusLabel.Size = new System.Drawing.Size(31, 36);
            this.QuantityToolStripStatusLabel.Text = "0";
            // 
            // Number_ToolStripStatusLabel
            // 
            this.Number_ToolStripStatusLabel.BorderSides = ((System.Windows.Forms.ToolStripStatusLabelBorderSides)((((System.Windows.Forms.ToolStripStatusLabelBorderSides.Left | System.Windows.Forms.ToolStripStatusLabelBorderSides.Top) 
            | System.Windows.Forms.ToolStripStatusLabelBorderSides.Right) 
            | System.Windows.Forms.ToolStripStatusLabelBorderSides.Bottom)));
            this.Number_ToolStripStatusLabel.BorderStyle = System.Windows.Forms.Border3DStyle.SunkenOuter;
            this.Number_ToolStripStatusLabel.Name = "Number_ToolStripStatusLabel";
            this.Number_ToolStripStatusLabel.Size = new System.Drawing.Size(176, 36);
            this.Number_ToolStripStatusLabel.Text = "Номер записи";
            // 
            // NumberToolStripStatusLabel
            // 
            this.NumberToolStripStatusLabel.AutoSize = false;
            this.NumberToolStripStatusLabel.BorderSides = ((System.Windows.Forms.ToolStripStatusLabelBorderSides)((((System.Windows.Forms.ToolStripStatusLabelBorderSides.Left | System.Windows.Forms.ToolStripStatusLabelBorderSides.Top) 
            | System.Windows.Forms.ToolStripStatusLabelBorderSides.Right) 
            | System.Windows.Forms.ToolStripStatusLabelBorderSides.Bottom)));
            this.NumberToolStripStatusLabel.BorderStyle = System.Windows.Forms.Border3DStyle.SunkenOuter;
            this.NumberToolStripStatusLabel.Name = "NumberToolStripStatusLabel";
            this.NumberToolStripStatusLabel.Size = new System.Drawing.Size(30, 36);
            this.NumberToolStripStatusLabel.Text = "0";
            // 
            // MainMenuStrip
            // 
            this.MainMenuStrip.GripMargin = new System.Windows.Forms.Padding(2, 2, 0, 2);
            this.MainMenuStrip.ImageScalingSize = new System.Drawing.Size(32, 32);
            this.MainMenuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.абонентToolStripMenuItem,
            this.файлToolStripMenuItem,
            this.поискToolStripMenuItem,
            this.сортировкаToolStripMenuItem});
            this.MainMenuStrip.Location = new System.Drawing.Point(0, 0);
            this.MainMenuStrip.Name = "MainMenuStrip";
            this.MainMenuStrip.Size = new System.Drawing.Size(589, 42);
            this.MainMenuStrip.TabIndex = 16;
            this.MainMenuStrip.Text = "menuStrip1";
            // 
            // абонентToolStripMenuItem
            // 
            this.абонентToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.добавитьToolStripMenuItem,
            this.изменитьToolStripMenuItem,
            this.удалитьToolStripMenuItem});
            this.абонентToolStripMenuItem.Name = "абонентToolStripMenuItem";
            this.абонентToolStripMenuItem.Size = new System.Drawing.Size(128, 38);
            this.абонентToolStripMenuItem.Text = "Абонент";
            // 
            // добавитьToolStripMenuItem
            // 
            this.добавитьToolStripMenuItem.Name = "добавитьToolStripMenuItem";
            this.добавитьToolStripMenuItem.Size = new System.Drawing.Size(256, 44);
            this.добавитьToolStripMenuItem.Text = "Добавить";
            this.добавитьToolStripMenuItem.Click += new System.EventHandler(this.добавитьToolStripMenuItem_Click);
            // 
            // изменитьToolStripMenuItem
            // 
            this.изменитьToolStripMenuItem.Name = "изменитьToolStripMenuItem";
            this.изменитьToolStripMenuItem.Size = new System.Drawing.Size(256, 44);
            this.изменитьToolStripMenuItem.Text = "Изменить";
            this.изменитьToolStripMenuItem.Click += new System.EventHandler(this.изменитьToolStripMenuItem_Click);
            // 
            // удалитьToolStripMenuItem
            // 
            this.удалитьToolStripMenuItem.Name = "удалитьToolStripMenuItem";
            this.удалитьToolStripMenuItem.Size = new System.Drawing.Size(256, 44);
            this.удалитьToolStripMenuItem.Text = "Удалить";
            this.удалитьToolStripMenuItem.Click += new System.EventHandler(this.удалитьToolStripMenuItem_Click);
            // 
            // файлToolStripMenuItem
            // 
            this.файлToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.открытьToolStripMenuItem,
            this.сохранитьToolStripMenuItem});
            this.файлToolStripMenuItem.Name = "файлToolStripMenuItem";
            this.файлToolStripMenuItem.Size = new System.Drawing.Size(90, 38);
            this.файлToolStripMenuItem.Text = "Файл";
            // 
            // открытьToolStripMenuItem
            // 
            this.открытьToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.новыйСписокToolStripMenuItem,
            this.добавитьКТекущемуToolStripMenuItem});
            this.открытьToolStripMenuItem.Name = "открытьToolStripMenuItem";
            this.открытьToolStripMenuItem.Size = new System.Drawing.Size(263, 44);
            this.открытьToolStripMenuItem.Text = "Открыть...";
            this.открытьToolStripMenuItem.Click += new System.EventHandler(this.открытьToolStripMenuItem_Click);
            // 
            // новыйСписокToolStripMenuItem
            // 
            this.новыйСписокToolStripMenuItem.Name = "новыйСписокToolStripMenuItem";
            this.новыйСписокToolStripMenuItem.Size = new System.Drawing.Size(388, 44);
            this.новыйСписокToolStripMenuItem.Text = "Новый список";
            this.новыйСписокToolStripMenuItem.Click += new System.EventHandler(this.новыйСписокToolStripMenuItem_Click);
            // 
            // добавитьКТекущемуToolStripMenuItem
            // 
            this.добавитьКТекущемуToolStripMenuItem.Name = "добавитьКТекущемуToolStripMenuItem";
            this.добавитьКТекущемуToolStripMenuItem.Size = new System.Drawing.Size(388, 44);
            this.добавитьКТекущемуToolStripMenuItem.Text = "Добавить к текущему";
            this.добавитьКТекущемуToolStripMenuItem.Click += new System.EventHandler(this.добавитьКТекущемуToolStripMenuItem_Click);
            // 
            // сохранитьToolStripMenuItem
            // 
            this.сохранитьToolStripMenuItem.Name = "сохранитьToolStripMenuItem";
            this.сохранитьToolStripMenuItem.Size = new System.Drawing.Size(263, 44);
            this.сохранитьToolStripMenuItem.Text = "Сохранить";
            this.сохранитьToolStripMenuItem.Click += new System.EventHandler(this.сохранитьToolStripMenuItem_Click);
            // 
            // поискToolStripMenuItem
            // 
            this.поискToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.поискПоФИОToolStripMenuItem,
            this.поискПоАдресуToolStripMenuItem,
            this.поискПоНомеруToolStripMenuItem});
            this.поискToolStripMenuItem.Name = "поискToolStripMenuItem";
            this.поискToolStripMenuItem.Size = new System.Drawing.Size(102, 38);
            this.поискToolStripMenuItem.Text = "Поиск";
            // 
            // поискПоФИОToolStripMenuItem
            // 
            this.поискПоФИОToolStripMenuItem.Name = "поискПоФИОToolStripMenuItem";
            this.поискПоФИОToolStripMenuItem.Size = new System.Drawing.Size(341, 44);
            this.поискПоФИОToolStripMenuItem.Text = "Поиск по ФИО";
            this.поискПоФИОToolStripMenuItem.Click += new System.EventHandler(this.поискПоФИОToolStripMenuItem_Click);
            // 
            // поискПоАдресуToolStripMenuItem
            // 
            this.поискПоАдресуToolStripMenuItem.Name = "поискПоАдресуToolStripMenuItem";
            this.поискПоАдресуToolStripMenuItem.Size = new System.Drawing.Size(341, 44);
            this.поискПоАдресуToolStripMenuItem.Text = "Поиск по адресу";
            this.поискПоАдресуToolStripMenuItem.Click += new System.EventHandler(this.поискПоАдресуToolStripMenuItem_Click);
            // 
            // поискПоНомеруToolStripMenuItem
            // 
            this.поискПоНомеруToolStripMenuItem.Name = "поискПоНомеруToolStripMenuItem";
            this.поискПоНомеруToolStripMenuItem.Size = new System.Drawing.Size(341, 44);
            this.поискПоНомеруToolStripMenuItem.Text = "Поиск по номеру";
            this.поискПоНомеруToolStripMenuItem.Click += new System.EventHandler(this.поискПоНомеруToolStripMenuItem_Click);
            // 
            // сортировкаToolStripMenuItem
            // 
            this.сортировкаToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.поФамилииToolStripMenuItem,
            this.поКвартиреToolStripMenuItem,
            this.поИмениToolStripMenuItem,
            this.поОтчествуToolStripMenuItem,
            this.поДомуToolStripMenuItem,
            this.поНомеруToolStripMenuItem,
            this.поУлицеToolStripMenuItem});
            this.сортировкаToolStripMenuItem.Name = "сортировкаToolStripMenuItem";
            this.сортировкаToolStripMenuItem.Size = new System.Drawing.Size(166, 38);
            this.сортировкаToolStripMenuItem.Text = "Сортировка";
            // 
            // поФамилииToolStripMenuItem
            // 
            this.поФамилииToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.поВозрастаниюФамилииToolStripMenuItem,
            this.поУбываниюФамилииToolStripMenuItem});
            this.поФамилииToolStripMenuItem.Name = "поФамилииToolStripMenuItem";
            this.поФамилииToolStripMenuItem.Size = new System.Drawing.Size(359, 44);
            this.поФамилииToolStripMenuItem.Text = "По фамилии";
            // 
            // поВозрастаниюФамилииToolStripMenuItem
            // 
            this.поВозрастаниюФамилииToolStripMenuItem.Name = "поВозрастаниюФамилииToolStripMenuItem";
            this.поВозрастаниюФамилииToolStripMenuItem.Size = new System.Drawing.Size(330, 44);
            this.поВозрастаниюФамилииToolStripMenuItem.Text = "По возрастанию";
            this.поВозрастаниюФамилииToolStripMenuItem.Click += new System.EventHandler(this.поВозрастаниюФамилииToolStripMenuItem_Click);
            // 
            // поУбываниюФамилииToolStripMenuItem
            // 
            this.поУбываниюФамилииToolStripMenuItem.Name = "поУбываниюФамилииToolStripMenuItem";
            this.поУбываниюФамилииToolStripMenuItem.Size = new System.Drawing.Size(330, 44);
            this.поУбываниюФамилииToolStripMenuItem.Text = "По убыванию";
            this.поУбываниюФамилииToolStripMenuItem.Click += new System.EventHandler(this.поУбываниюФамилииToolStripMenuItem_Click);
            // 
            // поКвартиреToolStripMenuItem
            // 
            this.поКвартиреToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.поВозрастаниюКвартирыToolStripMenuItem1,
            this.поУбываниюКвартирыToolStripMenuItem});
            this.поКвартиреToolStripMenuItem.Name = "поКвартиреToolStripMenuItem";
            this.поКвартиреToolStripMenuItem.Size = new System.Drawing.Size(359, 44);
            this.поКвартиреToolStripMenuItem.Text = "По квартире";
            // 
            // поВозрастаниюКвартирыToolStripMenuItem1
            // 
            this.поВозрастаниюКвартирыToolStripMenuItem1.Name = "поВозрастаниюКвартирыToolStripMenuItem1";
            this.поВозрастаниюКвартирыToolStripMenuItem1.Size = new System.Drawing.Size(330, 44);
            this.поВозрастаниюКвартирыToolStripMenuItem1.Text = "По возрастанию";
            this.поВозрастаниюКвартирыToolStripMenuItem1.Click += new System.EventHandler(this.поВозрастаниюКвартирыToolStripMenuItem1_Click);
            // 
            // поУбываниюКвартирыToolStripMenuItem
            // 
            this.поУбываниюКвартирыToolStripMenuItem.Name = "поУбываниюКвартирыToolStripMenuItem";
            this.поУбываниюКвартирыToolStripMenuItem.Size = new System.Drawing.Size(330, 44);
            this.поУбываниюКвартирыToolStripMenuItem.Text = "По убыванию";
            this.поУбываниюКвартирыToolStripMenuItem.Click += new System.EventHandler(this.поУбываниюКвартирыToolStripMenuItem_Click);
            // 
            // поИмениToolStripMenuItem
            // 
            this.поИмениToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.поВозрастаниюИмениToolStripMenuItem,
            this.поУбываниюИмениToolStripMenuItem});
            this.поИмениToolStripMenuItem.Name = "поИмениToolStripMenuItem";
            this.поИмениToolStripMenuItem.Size = new System.Drawing.Size(359, 44);
            this.поИмениToolStripMenuItem.Text = "По имени";
            // 
            // поВозрастаниюИмениToolStripMenuItem
            // 
            this.поВозрастаниюИмениToolStripMenuItem.Name = "поВозрастаниюИмениToolStripMenuItem";
            this.поВозрастаниюИмениToolStripMenuItem.Size = new System.Drawing.Size(330, 44);
            this.поВозрастаниюИмениToolStripMenuItem.Text = "По возрастанию";
            this.поВозрастаниюИмениToolStripMenuItem.Click += new System.EventHandler(this.поВозрастаниюИмениToolStripMenuItem_Click);
            // 
            // поУбываниюИмениToolStripMenuItem
            // 
            this.поУбываниюИмениToolStripMenuItem.Name = "поУбываниюИмениToolStripMenuItem";
            this.поУбываниюИмениToolStripMenuItem.Size = new System.Drawing.Size(330, 44);
            this.поУбываниюИмениToolStripMenuItem.Text = "По убыванию";
            this.поУбываниюИмениToolStripMenuItem.Click += new System.EventHandler(this.поУбываниюИмениToolStripMenuItem_Click);
            // 
            // поОтчествуToolStripMenuItem
            // 
            this.поОтчествуToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.поВозрастаниюОтчестваToolStripMenuItem1,
            this.поУбываниюОтчестваToolStripMenuItem1});
            this.поОтчествуToolStripMenuItem.Name = "поОтчествуToolStripMenuItem";
            this.поОтчествуToolStripMenuItem.Size = new System.Drawing.Size(359, 44);
            this.поОтчествуToolStripMenuItem.Text = "По отчеству";
            // 
            // поВозрастаниюОтчестваToolStripMenuItem1
            // 
            this.поВозрастаниюОтчестваToolStripMenuItem1.Name = "поВозрастаниюОтчестваToolStripMenuItem1";
            this.поВозрастаниюОтчестваToolStripMenuItem1.Size = new System.Drawing.Size(330, 44);
            this.поВозрастаниюОтчестваToolStripMenuItem1.Text = "По возрастанию";
            this.поВозрастаниюОтчестваToolStripMenuItem1.Click += new System.EventHandler(this.поВозрастаниюОтчестваToolStripMenuItem1_Click);
            // 
            // поУбываниюОтчестваToolStripMenuItem1
            // 
            this.поУбываниюОтчестваToolStripMenuItem1.Name = "поУбываниюОтчестваToolStripMenuItem1";
            this.поУбываниюОтчестваToolStripMenuItem1.Size = new System.Drawing.Size(330, 44);
            this.поУбываниюОтчестваToolStripMenuItem1.Text = "По убыванию";
            this.поУбываниюОтчестваToolStripMenuItem1.Click += new System.EventHandler(this.поУбываниюОтчестваToolStripMenuItem1_Click);
            // 
            // поДомуToolStripMenuItem
            // 
            this.поДомуToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.поВозрастаниюДомаToolStripMenuItem2,
            this.поУбываниюДомаToolStripMenuItem2});
            this.поДомуToolStripMenuItem.Name = "поДомуToolStripMenuItem";
            this.поДомуToolStripMenuItem.Size = new System.Drawing.Size(359, 44);
            this.поДомуToolStripMenuItem.Text = "По дому";
            // 
            // поВозрастаниюДомаToolStripMenuItem2
            // 
            this.поВозрастаниюДомаToolStripMenuItem2.Name = "поВозрастаниюДомаToolStripMenuItem2";
            this.поВозрастаниюДомаToolStripMenuItem2.Size = new System.Drawing.Size(330, 44);
            this.поВозрастаниюДомаToolStripMenuItem2.Text = "По возрастанию";
            this.поВозрастаниюДомаToolStripMenuItem2.Click += new System.EventHandler(this.поВозрастаниюДомаToolStripMenuItem2_Click);
            // 
            // поУбываниюДомаToolStripMenuItem2
            // 
            this.поУбываниюДомаToolStripMenuItem2.Name = "поУбываниюДомаToolStripMenuItem2";
            this.поУбываниюДомаToolStripMenuItem2.Size = new System.Drawing.Size(330, 44);
            this.поУбываниюДомаToolStripMenuItem2.Text = "По убыванию";
            this.поУбываниюДомаToolStripMenuItem2.Click += new System.EventHandler(this.поУбываниюДомаToolStripMenuItem2_Click);
            // 
            // поНомеруToolStripMenuItem
            // 
            this.поНомеруToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.поВозрастаниюНомераToolStripMenuItem3,
            this.поУбываниюНомераToolStripMenuItem3});
            this.поНомеруToolStripMenuItem.Name = "поНомеруToolStripMenuItem";
            this.поНомеруToolStripMenuItem.Size = new System.Drawing.Size(359, 44);
            this.поНомеруToolStripMenuItem.Text = "По номеру";
            // 
            // поВозрастаниюНомераToolStripMenuItem3
            // 
            this.поВозрастаниюНомераToolStripMenuItem3.Name = "поВозрастаниюНомераToolStripMenuItem3";
            this.поВозрастаниюНомераToolStripMenuItem3.Size = new System.Drawing.Size(330, 44);
            this.поВозрастаниюНомераToolStripMenuItem3.Text = "По возрастанию";
            this.поВозрастаниюНомераToolStripMenuItem3.Click += new System.EventHandler(this.поВозрастаниюНомераToolStripMenuItem3_Click);
            // 
            // поУбываниюНомераToolStripMenuItem3
            // 
            this.поУбываниюНомераToolStripMenuItem3.Name = "поУбываниюНомераToolStripMenuItem3";
            this.поУбываниюНомераToolStripMenuItem3.Size = new System.Drawing.Size(330, 44);
            this.поУбываниюНомераToolStripMenuItem3.Text = "По убыванию";
            this.поУбываниюНомераToolStripMenuItem3.Click += new System.EventHandler(this.поУбываниюНомераToolStripMenuItem3_Click);
            // 
            // поУлицеToolStripMenuItem
            // 
            this.поУлицеToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.поВозрастаниюToolStripMenuItem,
            this.поУбыванияToolStripMenuItem});
            this.поУлицеToolStripMenuItem.Name = "поУлицеToolStripMenuItem";
            this.поУлицеToolStripMenuItem.Size = new System.Drawing.Size(359, 44);
            this.поУлицеToolStripMenuItem.Text = "По улице";
            // 
            // поВозрастаниюToolStripMenuItem
            // 
            this.поВозрастаниюToolStripMenuItem.Name = "поВозрастаниюToolStripMenuItem";
            this.поВозрастаниюToolStripMenuItem.Size = new System.Drawing.Size(359, 44);
            this.поВозрастаниюToolStripMenuItem.Text = "По возрастанию";
            this.поВозрастаниюToolStripMenuItem.Click += new System.EventHandler(this.поВозрастаниюУлицыToolStripMenuItem_Click);
            // 
            // поУбыванияToolStripMenuItem
            // 
            this.поУбыванияToolStripMenuItem.Name = "поУбыванияToolStripMenuItem";
            this.поУбыванияToolStripMenuItem.Size = new System.Drawing.Size(359, 44);
            this.поУбыванияToolStripMenuItem.Text = "По убыванию";
            this.поУбыванияToolStripMenuItem.Click += new System.EventHandler(this.поУбываниюУлицыToolStripMenuItem_Click);
            // 
            // saveFileDialog1
            // 
            this.saveFileDialog1.Filter = "XML Files (*.xml)|*.xml|TXT Files (*.txt)|*.txt|Binary Files (*.dat)|*.dat|JSON F" +
    "iles (*.json)|*.json";
            // 
            // openFileDialog1
            // 
            this.openFileDialog1.FileName = "openFileDialog1";
            this.openFileDialog1.Filter = "XML Files (*.xml)|*.xml|TXT Files (*.txt)|*.txt|Binary Files (*.dat)|*.dat|JSON F" +
    "iles (*.json)|*.json";
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(589, 651);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.MainMenuStrip);
            this.Controls.Add(this.NextButton);
            this.Controls.Add(this.PreviousButton);
            this.Controls.Add(this.PhoneMaskedTextBox);
            this.Controls.Add(this.FlatNumericUpDown);
            this.Controls.Add(this.HouseNumericUpDown);
            this.Controls.Add(this.StreetTextBox);
            this.Controls.Add(this.PatronymicTextBox);
            this.Controls.Add(this.NameTextBox);
            this.Controls.Add(this.LastNameTextBox);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Телефонный справочник";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.MainForm_FormClosing);
            ((System.ComponentModel.ISupportInitialize)(this.HouseNumericUpDown)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.FlatNumericUpDown)).EndInit();
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.MainMenuStrip.ResumeLayout(false);
            this.MainMenuStrip.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox LastNameTextBox;
        private System.Windows.Forms.TextBox NameTextBox;
        private System.Windows.Forms.TextBox PatronymicTextBox;
        private System.Windows.Forms.TextBox StreetTextBox;
        private System.Windows.Forms.NumericUpDown HouseNumericUpDown;
        private System.Windows.Forms.NumericUpDown FlatNumericUpDown;
        private System.Windows.Forms.MaskedTextBox PhoneMaskedTextBox;
        private System.Windows.Forms.Button PreviousButton;
        private System.Windows.Forms.Button NextButton;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel Quantity_ToolStripStatusLabel;
        private System.Windows.Forms.ToolStripStatusLabel QuantityToolStripStatusLabel;
        private System.Windows.Forms.ToolStripStatusLabel Number_ToolStripStatusLabel;
        private System.Windows.Forms.ToolStripStatusLabel NumberToolStripStatusLabel;
        private System.Windows.Forms.MenuStrip MainMenuStrip;
        private System.Windows.Forms.ToolStripMenuItem абонентToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem добавитьToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem файлToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem открытьToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem сохранитьToolStripMenuItem;
        private System.Windows.Forms.SaveFileDialog saveFileDialog1;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
        private System.Windows.Forms.ToolStripMenuItem поискToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem поискПоФИОToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem поискПоАдресуToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem поискПоНомеруToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem сортировкаToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem поФамилииToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem поКвартиреToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem поИмениToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem поОтчествуToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem поДомуToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem поНомеруToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem поВозрастаниюФамилииToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem поУбываниюФамилииToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem поВозрастаниюКвартирыToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem поУбываниюКвартирыToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem поВозрастаниюИмениToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem поУбываниюИмениToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem поВозрастаниюОтчестваToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem поУбываниюОтчестваToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem поВозрастаниюДомаToolStripMenuItem2;
        private System.Windows.Forms.ToolStripMenuItem поУбываниюДомаToolStripMenuItem2;
        private System.Windows.Forms.ToolStripMenuItem поВозрастаниюНомераToolStripMenuItem3;
        private System.Windows.Forms.ToolStripMenuItem поУбываниюНомераToolStripMenuItem3;
        private System.Windows.Forms.ToolStripMenuItem изменитьToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem удалитьToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem новыйСписокToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem добавитьКТекущемуToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem поУлицеToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem поВозрастаниюToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem поУбыванияToolStripMenuItem;
    }
}

