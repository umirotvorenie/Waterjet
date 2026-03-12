namespace Waterjet
{
    partial class PartnerForm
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
            namePartner = new TextBox();
            phonePartner = new TextBox();
            emailPartner = new TextBox();
            addressPartner = new TextBox();
            innPartner = new TextBox();
            comboBoxPartner_type = new ComboBox();
            buttonSavePartner = new Button();
            buttonExitPartner = new Button();
            SuspendLayout();
            // 
            // namePartner
            // 
            namePartner.Location = new Point(77, 67);
            namePartner.Name = "namePartner";
            namePartner.Size = new Size(195, 23);
            namePartner.TabIndex = 0;
            // 
            // phonePartner
            // 
            phonePartner.Location = new Point(77, 106);
            phonePartner.Name = "phonePartner";
            phonePartner.Size = new Size(195, 23);
            phonePartner.TabIndex = 1;
            // 
            // emailPartner
            // 
            emailPartner.Location = new Point(77, 148);
            emailPartner.Name = "emailPartner";
            emailPartner.Size = new Size(195, 23);
            emailPartner.TabIndex = 2;
            // 
            // addressPartner
            // 
            addressPartner.Location = new Point(77, 189);
            addressPartner.Name = "addressPartner";
            addressPartner.Size = new Size(195, 23);
            addressPartner.TabIndex = 3;
            // 
            // innPartner
            // 
            innPartner.Location = new Point(77, 231);
            innPartner.Name = "innPartner";
            innPartner.Size = new Size(195, 23);
            innPartner.TabIndex = 4;
            // 
            // comboBoxPartner_type
            // 
            comboBoxPartner_type.FormattingEnabled = true;
            comboBoxPartner_type.Location = new Point(77, 278);
            comboBoxPartner_type.Name = "comboBoxPartner_type";
            comboBoxPartner_type.Size = new Size(195, 23);
            comboBoxPartner_type.TabIndex = 5;
            // 
            // buttonSavePartner
            // 
            buttonSavePartner.Location = new Point(77, 357);
            buttonSavePartner.Name = "buttonSavePartner";
            buttonSavePartner.Size = new Size(75, 23);
            buttonSavePartner.TabIndex = 6;
            buttonSavePartner.Text = "Сохранить";
            buttonSavePartner.UseVisualStyleBackColor = true;
            buttonSavePartner.Click += buttonSavePartner_Click;
            // 
            // buttonExitPartner
            // 
            buttonExitPartner.Location = new Point(197, 357);
            buttonExitPartner.Name = "buttonExitPartner";
            buttonExitPartner.Size = new Size(75, 23);
            buttonExitPartner.TabIndex = 7;
            buttonExitPartner.Text = "Закрыть";
            buttonExitPartner.UseVisualStyleBackColor = true;
            buttonExitPartner.Click += buttonExitPartner_Click;
            // 
            // PartnerForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(buttonExitPartner);
            Controls.Add(buttonSavePartner);
            Controls.Add(comboBoxPartner_type);
            Controls.Add(innPartner);
            Controls.Add(addressPartner);
            Controls.Add(emailPartner);
            Controls.Add(phonePartner);
            Controls.Add(namePartner);
            Name = "PartnerForm";
            Text = "PartnerForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox namePartner;
        private TextBox phonePartner;
        private TextBox emailPartner;
        private TextBox addressPartner;
        private TextBox innPartner;
        private ComboBox comboBoxPartner_type;
        private Button buttonSavePartner;
        private Button buttonExitPartner;
    }
}