namespace AutoInformationSystem
{
    partial class CarCategoryAdmin
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CarCategoryAdmin));
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.panel3 = new System.Windows.Forms.Panel();
            this.panel4 = new System.Windows.Forms.Panel();
            this.label16 = new System.Windows.Forms.Label();
            this.ResetCriteriaButton = new System.Windows.Forms.Button();
            this.ApplyCriteriaButton = new System.Windows.Forms.Button();
            this.ComboBox = new System.Windows.Forms.ComboBox();
            this.panel5 = new System.Windows.Forms.Panel();
            this.ClearButton = new System.Windows.Forms.Button();
            this.SearchButton = new System.Windows.Forms.Button();
            this.panel17 = new System.Windows.Forms.Panel();
            this.label13 = new System.Windows.Forms.Label();
            this.textSearchBar = new System.Windows.Forms.TextBox();
            this.ExitButton = new System.Windows.Forms.Button();
            this.DeleteButton = new System.Windows.Forms.Button();
            this.UpdateButton = new System.Windows.Forms.Button();
            this.CarCatGridView = new System.Windows.Forms.DataGridView();
            this.categoryIDDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.carIDDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.bodyTypeDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.numberofSeatsDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.carClassDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.carCategoryBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.car_InformationDataSet1 = new AutoInformationSystem.Car_InformationDataSet1();
            this.panel16 = new System.Windows.Forms.Panel();
            this.CarCatPictureBox = new System.Windows.Forms.PictureBox();
            this.AddButton = new System.Windows.Forms.Button();
            this.textNumberofSeats = new System.Windows.Forms.TextBox();
            this.textCarClass = new System.Windows.Forms.TextBox();
            this.textBodyType = new System.Windows.Forms.TextBox();
            this.textCarID = new System.Windows.Forms.TextBox();
            this.panel13 = new System.Windows.Forms.Panel();
            this.label9 = new System.Windows.Forms.Label();
            this.panel14 = new System.Windows.Forms.Panel();
            this.label7 = new System.Windows.Forms.Label();
            this.panel7 = new System.Windows.Forms.Panel();
            this.label3 = new System.Windows.Forms.Label();
            this.panel6 = new System.Windows.Forms.Panel();
            this.label2 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.car_CategoryTableAdapter = new AutoInformationSystem.Car_InformationDataSet1TableAdapters.Car_CategoryTableAdapter();
            this.panel1.SuspendLayout();
            this.panel3.SuspendLayout();
            this.panel4.SuspendLayout();
            this.panel5.SuspendLayout();
            this.panel17.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.CarCatGridView)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.carCategoryBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.car_InformationDataSet1)).BeginInit();
            this.panel16.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.CarCatPictureBox)).BeginInit();
            this.panel13.SuspendLayout();
            this.panel14.SuspendLayout();
            this.panel7.SuspendLayout();
            this.panel6.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Firebrick;
            this.panel1.Controls.Add(this.panel2);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Location = new System.Drawing.Point(0, -2);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1072, 37);
            this.panel1.TabIndex = 1;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.Orange;
            this.panel2.Location = new System.Drawing.Point(155, 3);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(917, 18);
            this.panel2.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Orange;
            this.label1.Location = new System.Drawing.Point(12, 7);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(131, 24);
            this.label1.TabIndex = 1;
            this.label1.Text = "Car Category";
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.Firebrick;
            this.panel3.Controls.Add(this.panel4);
            this.panel3.Location = new System.Drawing.Point(0, 32);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(137, 563);
            this.panel3.TabIndex = 2;
            // 
            // panel4
            // 
            this.panel4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.panel4.Controls.Add(this.label16);
            this.panel4.Controls.Add(this.ResetCriteriaButton);
            this.panel4.Controls.Add(this.ApplyCriteriaButton);
            this.panel4.Controls.Add(this.ComboBox);
            this.panel4.Location = new System.Drawing.Point(3, 3);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(126, 540);
            this.panel4.TabIndex = 3;
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.BackColor = System.Drawing.Color.Transparent;
            this.label16.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label16.ForeColor = System.Drawing.Color.Firebrick;
            this.label16.Location = new System.Drawing.Point(3, 6);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(62, 16);
            this.label16.TabIndex = 12;
            this.label16.Text = "Sort By:";
            // 
            // ResetCriteriaButton
            // 
            this.ResetCriteriaButton.BackColor = System.Drawing.Color.Firebrick;
            this.ResetCriteriaButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ResetCriteriaButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ResetCriteriaButton.ForeColor = System.Drawing.Color.Orange;
            this.ResetCriteriaButton.Location = new System.Drawing.Point(3, 96);
            this.ResetCriteriaButton.Name = "ResetCriteriaButton";
            this.ResetCriteriaButton.Size = new System.Drawing.Size(120, 38);
            this.ResetCriteriaButton.TabIndex = 5;
            this.ResetCriteriaButton.Text = "Reset";
            this.ResetCriteriaButton.UseVisualStyleBackColor = false;
            this.ResetCriteriaButton.Click += new System.EventHandler(this.ResetCriteriaButton_Click);
            // 
            // ApplyCriteriaButton
            // 
            this.ApplyCriteriaButton.BackColor = System.Drawing.Color.Firebrick;
            this.ApplyCriteriaButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ApplyCriteriaButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ApplyCriteriaButton.ForeColor = System.Drawing.Color.Orange;
            this.ApplyCriteriaButton.Location = new System.Drawing.Point(3, 52);
            this.ApplyCriteriaButton.Name = "ApplyCriteriaButton";
            this.ApplyCriteriaButton.Size = new System.Drawing.Size(120, 38);
            this.ApplyCriteriaButton.TabIndex = 4;
            this.ApplyCriteriaButton.Text = "Apply";
            this.ApplyCriteriaButton.UseVisualStyleBackColor = false;
            this.ApplyCriteriaButton.Click += new System.EventHandler(this.ApplyCriteriaButton_Click);
            // 
            // ComboBox
            // 
            this.ComboBox.FormattingEnabled = true;
            this.ComboBox.Location = new System.Drawing.Point(2, 25);
            this.ComboBox.Name = "ComboBox";
            this.ComboBox.Size = new System.Drawing.Size(121, 21);
            this.ComboBox.TabIndex = 3;
            // 
            // panel5
            // 
            this.panel5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.panel5.Controls.Add(this.ClearButton);
            this.panel5.Controls.Add(this.SearchButton);
            this.panel5.Controls.Add(this.panel17);
            this.panel5.Controls.Add(this.textSearchBar);
            this.panel5.Controls.Add(this.ExitButton);
            this.panel5.Controls.Add(this.DeleteButton);
            this.panel5.Controls.Add(this.UpdateButton);
            this.panel5.Controls.Add(this.CarCatGridView);
            this.panel5.Controls.Add(this.panel16);
            this.panel5.Controls.Add(this.AddButton);
            this.panel5.Controls.Add(this.textNumberofSeats);
            this.panel5.Controls.Add(this.textCarClass);
            this.panel5.Controls.Add(this.textBodyType);
            this.panel5.Controls.Add(this.textCarID);
            this.panel5.Controls.Add(this.panel13);
            this.panel5.Controls.Add(this.panel14);
            this.panel5.Controls.Add(this.panel7);
            this.panel5.Controls.Add(this.panel6);
            this.panel5.Controls.Add(this.label8);
            this.panel5.Location = new System.Drawing.Point(135, 35);
            this.panel5.Name = "panel5";
            this.panel5.Size = new System.Drawing.Size(940, 557);
            this.panel5.TabIndex = 3;
            // 
            // ClearButton
            // 
            this.ClearButton.BackColor = System.Drawing.Color.Firebrick;
            this.ClearButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ClearButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ClearButton.ForeColor = System.Drawing.Color.Orange;
            this.ClearButton.Location = new System.Drawing.Point(555, 485);
            this.ClearButton.Name = "ClearButton";
            this.ClearButton.Size = new System.Drawing.Size(164, 40);
            this.ClearButton.TabIndex = 42;
            this.ClearButton.Text = "Clear Input";
            this.ClearButton.UseVisualStyleBackColor = false;
            this.ClearButton.Click += new System.EventHandler(this.ClearButton_Click);
            // 
            // SearchButton
            // 
            this.SearchButton.BackColor = System.Drawing.Color.Firebrick;
            this.SearchButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.SearchButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.SearchButton.ForeColor = System.Drawing.Color.Orange;
            this.SearchButton.Location = new System.Drawing.Point(654, 340);
            this.SearchButton.Name = "SearchButton";
            this.SearchButton.Size = new System.Drawing.Size(164, 40);
            this.SearchButton.TabIndex = 41;
            this.SearchButton.Text = "Search Record";
            this.SearchButton.UseVisualStyleBackColor = false;
            this.SearchButton.Click += new System.EventHandler(this.SearchButton_Click);
            // 
            // panel17
            // 
            this.panel17.BackColor = System.Drawing.Color.Firebrick;
            this.panel17.Controls.Add(this.label13);
            this.panel17.Location = new System.Drawing.Point(67, 174);
            this.panel17.Name = "panel17";
            this.panel17.Size = new System.Drawing.Size(140, 29);
            this.panel17.TabIndex = 39;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.ForeColor = System.Drawing.Color.Orange;
            this.label13.Location = new System.Drawing.Point(24, 9);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(85, 16);
            this.label13.TabIndex = 0;
            this.label13.Text = "Search Bar";
            // 
            // textSearchBar
            // 
            this.textSearchBar.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textSearchBar.Location = new System.Drawing.Point(206, 174);
            this.textSearchBar.Name = "textSearchBar";
            this.textSearchBar.Size = new System.Drawing.Size(219, 29);
            this.textSearchBar.TabIndex = 38;
            // 
            // ExitButton
            // 
            this.ExitButton.BackColor = System.Drawing.Color.Firebrick;
            this.ExitButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ExitButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ExitButton.ForeColor = System.Drawing.Color.Orange;
            this.ExitButton.Location = new System.Drawing.Point(742, 485);
            this.ExitButton.Name = "ExitButton";
            this.ExitButton.Size = new System.Drawing.Size(164, 40);
            this.ExitButton.TabIndex = 37;
            this.ExitButton.Text = "Exit to Main Menu";
            this.ExitButton.UseVisualStyleBackColor = false;
            this.ExitButton.Click += new System.EventHandler(this.ExitButton_Click);
            // 
            // DeleteButton
            // 
            this.DeleteButton.BackColor = System.Drawing.Color.Firebrick;
            this.DeleteButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.DeleteButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.DeleteButton.ForeColor = System.Drawing.Color.Orange;
            this.DeleteButton.Location = new System.Drawing.Point(742, 416);
            this.DeleteButton.Name = "DeleteButton";
            this.DeleteButton.Size = new System.Drawing.Size(164, 40);
            this.DeleteButton.TabIndex = 35;
            this.DeleteButton.Text = "Delete Record";
            this.DeleteButton.UseVisualStyleBackColor = false;
            this.DeleteButton.Click += new System.EventHandler(this.DeleteButton_Click);
            // 
            // UpdateButton
            // 
            this.UpdateButton.BackColor = System.Drawing.Color.Firebrick;
            this.UpdateButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.UpdateButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.UpdateButton.ForeColor = System.Drawing.Color.Orange;
            this.UpdateButton.Location = new System.Drawing.Point(555, 416);
            this.UpdateButton.Name = "UpdateButton";
            this.UpdateButton.Size = new System.Drawing.Size(164, 40);
            this.UpdateButton.TabIndex = 34;
            this.UpdateButton.Text = "Update Record";
            this.UpdateButton.UseVisualStyleBackColor = false;
            this.UpdateButton.Click += new System.EventHandler(this.UpdateButton_Click);
            // 
            // CarCatGridView
            // 
            this.CarCatGridView.AllowUserToOrderColumns = true;
            this.CarCatGridView.AutoGenerateColumns = false;
            this.CarCatGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.CarCatGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.categoryIDDataGridViewTextBoxColumn,
            this.carIDDataGridViewTextBoxColumn,
            this.bodyTypeDataGridViewTextBoxColumn,
            this.numberofSeatsDataGridViewTextBoxColumn,
            this.carClassDataGridViewTextBoxColumn});
            this.CarCatGridView.DataSource = this.carCategoryBindingSource;
            this.CarCatGridView.Location = new System.Drawing.Point(4, 328);
            this.CarCatGridView.Name = "CarCatGridView";
            this.CarCatGridView.Size = new System.Drawing.Size(527, 222);
            this.CarCatGridView.TabIndex = 33;
            // 
            // categoryIDDataGridViewTextBoxColumn
            // 
            this.categoryIDDataGridViewTextBoxColumn.DataPropertyName = "Category_ID";
            this.categoryIDDataGridViewTextBoxColumn.HeaderText = "Category ID";
            this.categoryIDDataGridViewTextBoxColumn.Name = "categoryIDDataGridViewTextBoxColumn";
            this.categoryIDDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // carIDDataGridViewTextBoxColumn
            // 
            this.carIDDataGridViewTextBoxColumn.DataPropertyName = "Car_ID";
            this.carIDDataGridViewTextBoxColumn.HeaderText = "Car ID";
            this.carIDDataGridViewTextBoxColumn.Name = "carIDDataGridViewTextBoxColumn";
            // 
            // bodyTypeDataGridViewTextBoxColumn
            // 
            this.bodyTypeDataGridViewTextBoxColumn.DataPropertyName = "Body_Type";
            this.bodyTypeDataGridViewTextBoxColumn.HeaderText = "Body Type";
            this.bodyTypeDataGridViewTextBoxColumn.Name = "bodyTypeDataGridViewTextBoxColumn";
            // 
            // numberofSeatsDataGridViewTextBoxColumn
            // 
            this.numberofSeatsDataGridViewTextBoxColumn.DataPropertyName = "Number_of_Seats";
            this.numberofSeatsDataGridViewTextBoxColumn.HeaderText = "Number of Seats";
            this.numberofSeatsDataGridViewTextBoxColumn.Name = "numberofSeatsDataGridViewTextBoxColumn";
            // 
            // carClassDataGridViewTextBoxColumn
            // 
            this.carClassDataGridViewTextBoxColumn.DataPropertyName = "Car_Class";
            this.carClassDataGridViewTextBoxColumn.HeaderText = "Car Class";
            this.carClassDataGridViewTextBoxColumn.Name = "carClassDataGridViewTextBoxColumn";
            // 
            // carCategoryBindingSource
            // 
            this.carCategoryBindingSource.DataMember = "Car_Category";
            this.carCategoryBindingSource.DataSource = this.car_InformationDataSet1;
            // 
            // car_InformationDataSet1
            // 
            this.car_InformationDataSet1.DataSetName = "Car_InformationDataSet1";
            this.car_InformationDataSet1.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // panel16
            // 
            this.panel16.BackColor = System.Drawing.Color.Firebrick;
            this.panel16.Controls.Add(this.CarCatPictureBox);
            this.panel16.Location = new System.Drawing.Point(521, 6);
            this.panel16.Name = "panel16";
            this.panel16.Size = new System.Drawing.Size(403, 307);
            this.panel16.TabIndex = 32;
            // 
            // CarCatPictureBox
            // 
            this.CarCatPictureBox.BackColor = System.Drawing.Color.WhiteSmoke;
            this.CarCatPictureBox.Image = ((System.Drawing.Image)(resources.GetObject("CarCatPictureBox.Image")));
            this.CarCatPictureBox.Location = new System.Drawing.Point(13, 9);
            this.CarCatPictureBox.Name = "CarCatPictureBox";
            this.CarCatPictureBox.Size = new System.Drawing.Size(375, 287);
            this.CarCatPictureBox.TabIndex = 0;
            this.CarCatPictureBox.TabStop = false;
            // 
            // AddButton
            // 
            this.AddButton.BackColor = System.Drawing.Color.Firebrick;
            this.AddButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.AddButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.AddButton.ForeColor = System.Drawing.Color.Orange;
            this.AddButton.Location = new System.Drawing.Point(182, 241);
            this.AddButton.Name = "AddButton";
            this.AddButton.Size = new System.Drawing.Size(127, 40);
            this.AddButton.TabIndex = 29;
            this.AddButton.Text = "Add Record";
            this.AddButton.UseVisualStyleBackColor = false;
            this.AddButton.Click += new System.EventHandler(this.AddButton_Click);
            // 
            // textNumberofSeats
            // 
            this.textNumberofSeats.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.carCategoryBindingSource, "Number_of_Seats", true));
            this.textNumberofSeats.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textNumberofSeats.Location = new System.Drawing.Point(347, 44);
            this.textNumberofSeats.Name = "textNumberofSeats";
            this.textNumberofSeats.Size = new System.Drawing.Size(157, 21);
            this.textNumberofSeats.TabIndex = 21;
            // 
            // textCarClass
            // 
            this.textCarClass.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.carCategoryBindingSource, "Car_Class", true));
            this.textCarClass.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textCarClass.Location = new System.Drawing.Point(3, 109);
            this.textCarClass.Name = "textCarClass";
            this.textCarClass.Size = new System.Drawing.Size(157, 21);
            this.textCarClass.TabIndex = 20;
            // 
            // textBodyType
            // 
            this.textBodyType.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.carCategoryBindingSource, "Body_Type", true));
            this.textBodyType.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBodyType.Location = new System.Drawing.Point(176, 44);
            this.textBodyType.Name = "textBodyType";
            this.textBodyType.Size = new System.Drawing.Size(157, 21);
            this.textBodyType.TabIndex = 19;
            // 
            // textCarID
            // 
            this.textCarID.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.carCategoryBindingSource, "Car_ID", true));
            this.textCarID.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textCarID.Location = new System.Drawing.Point(3, 44);
            this.textCarID.Name = "textCarID";
            this.textCarID.Size = new System.Drawing.Size(157, 21);
            this.textCarID.TabIndex = 18;
            // 
            // panel13
            // 
            this.panel13.BackColor = System.Drawing.Color.Firebrick;
            this.panel13.Controls.Add(this.label9);
            this.panel13.Location = new System.Drawing.Point(347, 6);
            this.panel13.Name = "panel13";
            this.panel13.Size = new System.Drawing.Size(145, 32);
            this.panel13.TabIndex = 14;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.ForeColor = System.Drawing.Color.Orange;
            this.label9.Location = new System.Drawing.Point(13, 9);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(118, 15);
            this.label9.TabIndex = 7;
            this.label9.Text = "Number of Seats:";
            // 
            // panel14
            // 
            this.panel14.BackColor = System.Drawing.Color.Firebrick;
            this.panel14.Controls.Add(this.label7);
            this.panel14.Location = new System.Drawing.Point(4, 71);
            this.panel14.Name = "panel14";
            this.panel14.Size = new System.Drawing.Size(91, 32);
            this.panel14.TabIndex = 15;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.Orange;
            this.label7.Location = new System.Drawing.Point(8, 9);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(72, 15);
            this.label7.TabIndex = 5;
            this.label7.Text = "Car Class:";
            // 
            // panel7
            // 
            this.panel7.BackColor = System.Drawing.Color.Firebrick;
            this.panel7.Controls.Add(this.label3);
            this.panel7.Location = new System.Drawing.Point(176, 6);
            this.panel7.Name = "panel7";
            this.panel7.Size = new System.Drawing.Size(105, 32);
            this.panel7.TabIndex = 12;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.Orange;
            this.label3.Location = new System.Drawing.Point(13, 9);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(76, 15);
            this.label3.TabIndex = 1;
            this.label3.Text = "Body Type:";
            // 
            // panel6
            // 
            this.panel6.BackColor = System.Drawing.Color.Firebrick;
            this.panel6.Controls.Add(this.label2);
            this.panel6.ForeColor = System.Drawing.SystemColors.ControlText;
            this.panel6.Location = new System.Drawing.Point(4, 6);
            this.panel6.Name = "panel6";
            this.panel6.Size = new System.Drawing.Size(79, 32);
            this.panel6.TabIndex = 11;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Orange;
            this.label2.Location = new System.Drawing.Point(13, 9);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(51, 15);
            this.label2.TabIndex = 2;
            this.label2.Text = "Car ID:";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(169, 158);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(0, 13);
            this.label8.TabIndex = 6;
            // 
            // car_CategoryTableAdapter
            // 
            this.car_CategoryTableAdapter.ClearBeforeFill = true;
            // 
            // CarCategoryAdmin
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1071, 587);
            this.Controls.Add(this.panel5);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.panel1);
            this.Name = "CarCategoryAdmin";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "CarCategoryAdmin";
            this.Load += new System.EventHandler(this.CarCategoryAdmin_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.panel4.ResumeLayout(false);
            this.panel4.PerformLayout();
            this.panel5.ResumeLayout(false);
            this.panel5.PerformLayout();
            this.panel17.ResumeLayout(false);
            this.panel17.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.CarCatGridView)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.carCategoryBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.car_InformationDataSet1)).EndInit();
            this.panel16.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.CarCatPictureBox)).EndInit();
            this.panel13.ResumeLayout(false);
            this.panel13.PerformLayout();
            this.panel14.ResumeLayout(false);
            this.panel14.PerformLayout();
            this.panel7.ResumeLayout(false);
            this.panel7.PerformLayout();
            this.panel6.ResumeLayout(false);
            this.panel6.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Panel panel5;
        private System.Windows.Forms.Button SearchButton;
        private System.Windows.Forms.Panel panel17;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.TextBox textSearchBar;
        private System.Windows.Forms.Button ExitButton;
        private System.Windows.Forms.Button DeleteButton;
        private System.Windows.Forms.Button UpdateButton;
        private System.Windows.Forms.DataGridView CarCatGridView;
        private System.Windows.Forms.Panel panel16;
        private System.Windows.Forms.PictureBox CarCatPictureBox;
        private System.Windows.Forms.Button AddButton;
        private System.Windows.Forms.TextBox textNumberofSeats;
        private System.Windows.Forms.TextBox textCarClass;
        private System.Windows.Forms.TextBox textBodyType;
        private System.Windows.Forms.TextBox textCarID;
        private System.Windows.Forms.Panel panel13;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Panel panel14;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Panel panel7;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Panel panel6;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Button ClearButton;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.Button ResetCriteriaButton;
        private System.Windows.Forms.Button ApplyCriteriaButton;
        private System.Windows.Forms.ComboBox ComboBox;
        private Car_InformationDataSet1 car_InformationDataSet1;
        private System.Windows.Forms.BindingSource carCategoryBindingSource;
        private Car_InformationDataSet1TableAdapters.Car_CategoryTableAdapter car_CategoryTableAdapter;
        private System.Windows.Forms.DataGridViewTextBoxColumn categoryIDDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn carIDDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn bodyTypeDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn numberofSeatsDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn carClassDataGridViewTextBoxColumn;
    }
}