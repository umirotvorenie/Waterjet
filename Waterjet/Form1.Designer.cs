namespace Waterjet
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            tabControl1 = new TabControl();
            tabPage1 = new TabPage();
            buttonUpdatePartner = new Button();
            buttonAddPartner = new Button();
            buttonDeletePartner = new Button();
            dataGridViewPartners = new DataGridView();
            info = new DataGridViewTextBoxColumn();
            id = new DataGridViewTextBoxColumn();
            tabPage2 = new TabPage();
            buttonUpdateEmployee = new Button();
            buttonAddEmployee = new Button();
            buttonDeleteEmployee = new Button();
            dataGridViewEmployees = new DataGridView();
            infoColumn = new DataGridViewTextBoxColumn();
            passportColumn = new DataGridViewTextBoxColumn();
            idColumn = new DataGridViewTextBoxColumn();
            tabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewPartners).BeginInit();
            tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewEmployees).BeginInit();
            SuspendLayout();
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Location = new Point(12, 12);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(952, 597);
            tabControl1.TabIndex = 0;
            tabControl1.SelectedIndexChanged += tabControl1_SelectedIndexChanged;
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(buttonUpdatePartner);
            tabPage1.Controls.Add(buttonAddPartner);
            tabPage1.Controls.Add(buttonDeletePartner);
            tabPage1.Controls.Add(dataGridViewPartners);
            tabPage1.Location = new Point(4, 24);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(944, 569);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Контрагенты";
            tabPage1.UseVisualStyleBackColor = true;
            // 
            // buttonUpdatePartner
            // 
            buttonUpdatePartner.Location = new Point(646, 116);
            buttonUpdatePartner.Name = "buttonUpdatePartner";
            buttonUpdatePartner.Size = new Size(75, 23);
            buttonUpdatePartner.TabIndex = 3;
            buttonUpdatePartner.Text = "Обновить";
            buttonUpdatePartner.UseVisualStyleBackColor = true;
            buttonUpdatePartner.Click += buttonUpdatePartner_Click;
            // 
            // buttonAddPartner
            // 
            buttonAddPartner.Location = new Point(646, 74);
            buttonAddPartner.Name = "buttonAddPartner";
            buttonAddPartner.Size = new Size(75, 23);
            buttonAddPartner.TabIndex = 2;
            buttonAddPartner.Text = "Добавить";
            buttonAddPartner.UseVisualStyleBackColor = true;
            buttonAddPartner.Click += buttonAddPartner_Click;
            // 
            // buttonDeletePartner
            // 
            buttonDeletePartner.Location = new Point(646, 35);
            buttonDeletePartner.Name = "buttonDeletePartner";
            buttonDeletePartner.Size = new Size(75, 23);
            buttonDeletePartner.TabIndex = 1;
            buttonDeletePartner.Text = "Удалить";
            buttonDeletePartner.UseVisualStyleBackColor = true;
            buttonDeletePartner.Click += buttonDeletePartner_Click;
            // 
            // dataGridViewPartners
            // 
            dataGridViewPartners.AllowUserToAddRows = false;
            dataGridViewPartners.AllowUserToDeleteRows = false;
            dataGridViewPartners.AllowUserToResizeColumns = false;
            dataGridViewPartners.AllowUserToResizeRows = false;
            dataGridViewPartners.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewPartners.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.DisplayedCells;
            dataGridViewPartners.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewPartners.ColumnHeadersVisible = false;
            dataGridViewPartners.Columns.AddRange(new DataGridViewColumn[] { info, id });
            dataGridViewPartners.Location = new Point(59, 35);
            dataGridViewPartners.Name = "dataGridViewPartners";
            dataGridViewPartners.ReadOnly = true;
            dataGridViewPartners.RowHeadersVisible = false;
            dataGridViewPartners.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewPartners.Size = new Size(560, 327);
            dataGridViewPartners.TabIndex = 0;
            dataGridViewPartners.CellDoubleClick += dataGridViewPartners_CellDoubleClick;
            // 
            // info
            // 
            info.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dataGridViewCellStyle1.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 204);
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            info.DefaultCellStyle = dataGridViewCellStyle1;
            info.HeaderText = "Column1";
            info.Name = "info";
            info.ReadOnly = true;
            // 
            // id
            // 
            id.HeaderText = "Column2";
            id.Name = "id";
            id.ReadOnly = true;
            id.Visible = false;
            // 
            // tabPage2
            // 
            tabPage2.Controls.Add(buttonUpdateEmployee);
            tabPage2.Controls.Add(buttonAddEmployee);
            tabPage2.Controls.Add(buttonDeleteEmployee);
            tabPage2.Controls.Add(dataGridViewEmployees);
            tabPage2.Location = new Point(4, 24);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(944, 569);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Сотрудники";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // buttonUpdateEmployee
            // 
            buttonUpdateEmployee.Location = new Point(714, 146);
            buttonUpdateEmployee.Name = "buttonUpdateEmployee";
            buttonUpdateEmployee.Size = new Size(75, 23);
            buttonUpdateEmployee.TabIndex = 3;
            buttonUpdateEmployee.Text = "Обновить";
            buttonUpdateEmployee.UseVisualStyleBackColor = true;
            // 
            // buttonAddEmployee
            // 
            buttonAddEmployee.Location = new Point(714, 101);
            buttonAddEmployee.Name = "buttonAddEmployee";
            buttonAddEmployee.Size = new Size(75, 23);
            buttonAddEmployee.TabIndex = 2;
            buttonAddEmployee.Text = "Добавить";
            buttonAddEmployee.UseVisualStyleBackColor = true;
            buttonAddEmployee.Click += buttonAddEmployee_Click;
            // 
            // buttonDeleteEmployee
            // 
            buttonDeleteEmployee.Location = new Point(714, 59);
            buttonDeleteEmployee.Name = "buttonDeleteEmployee";
            buttonDeleteEmployee.Size = new Size(75, 23);
            buttonDeleteEmployee.TabIndex = 1;
            buttonDeleteEmployee.Text = "Удалить";
            buttonDeleteEmployee.UseVisualStyleBackColor = true;
            // 
            // dataGridViewEmployees
            // 
            dataGridViewEmployees.AllowUserToAddRows = false;
            dataGridViewEmployees.AllowUserToDeleteRows = false;
            dataGridViewEmployees.AllowUserToResizeColumns = false;
            dataGridViewEmployees.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewEmployees.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.DisplayedCells;
            dataGridViewEmployees.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewEmployees.ColumnHeadersVisible = false;
            dataGridViewEmployees.Columns.AddRange(new DataGridViewColumn[] { infoColumn, passportColumn, idColumn });
            dataGridViewEmployees.Location = new Point(63, 48);
            dataGridViewEmployees.Name = "dataGridViewEmployees";
            dataGridViewEmployees.RowHeadersVisible = false;
            dataGridViewEmployees.RowTemplate.Height = 30;
            dataGridViewEmployees.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewEmployees.Size = new Size(603, 318);
            dataGridViewEmployees.TabIndex = 0;
            dataGridViewEmployees.CellDoubleClick += dataGridViewEmployees_CellDoubleClick;
            // 
            // infoColumn
            // 
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            infoColumn.DefaultCellStyle = dataGridViewCellStyle2;
            infoColumn.FillWeight = 111.928932F;
            infoColumn.HeaderText = "Column1";
            infoColumn.Name = "infoColumn";
            // 
            // passportColumn
            // 
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            passportColumn.DefaultCellStyle = dataGridViewCellStyle3;
            passportColumn.FillWeight = 111.928932F;
            passportColumn.HeaderText = "Column2";
            passportColumn.Name = "passportColumn";
            // 
            // idColumn
            // 
            idColumn.HeaderText = "Column1";
            idColumn.Name = "idColumn";
            idColumn.Visible = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(976, 621);
            Controls.Add(tabControl1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            tabControl1.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewPartners).EndInit();
            tabPage2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewEmployees).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabControl1;
        private TabPage tabPage1;
        private DataGridView dataGridViewPartners;
        private TabPage tabPage2;
        private Button buttonDeletePartner;
        private Button buttonUpdatePartner;
        private Button buttonAddPartner;
        private DataGridViewTextBoxColumn info;
        private DataGridViewTextBoxColumn id;
        private Button buttonUpdateEmployee;
        private Button buttonAddEmployee;
        private Button buttonDeleteEmployee;
        private DataGridView dataGridViewEmployees;
        private DataGridViewTextBoxColumn infoColumn;
        private DataGridViewTextBoxColumn passportColumn;
        private DataGridViewTextBoxColumn idColumn;
    }
}
