namespace Tyuiu.ZipunovIM.Sprint6.Task7.V19
{
    partial class FormMain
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMain));
            groupBox1 = new GroupBox();
            textBox1 = new TextBox();
            groupBox2 = new GroupBox();
            dataGridViewIn_ZIM = new DataGridView();
            groupBox3 = new GroupBox();
            dataGridViewOut_ZIM = new DataGridView();
            buttonOpenFile_ZIM = new Button();
            buttonDone_ZIM = new Button();
            buttonSaveFile_ZIM = new Button();
            buttonHelp_ZIM = new Button();
            openFileDialogTask_ZIM = new OpenFileDialog();
            saveFileDialogMatrix_ZIM = new SaveFileDialog();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewIn_ZIM).BeginInit();
            groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewOut_ZIM).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(textBox1);
            groupBox1.Location = new Point(12, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(1399, 261);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Условия";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(22, 40);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.ReadOnly = true;
            textBox1.Size = new Size(495, 127);
            textBox1.TabIndex = 0;
            textBox1.Text = resources.GetString("textBox1.Text");
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(dataGridViewIn_ZIM);
            groupBox2.Location = new Point(12, 295);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(652, 312);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Ввод данных";
            // 
            // dataGridViewIn_ZIM
            // 
            dataGridViewIn_ZIM.AllowUserToAddRows = false;
            dataGridViewIn_ZIM.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewIn_ZIM.ColumnHeadersVisible = false;
            dataGridViewIn_ZIM.Location = new Point(31, 61);
            dataGridViewIn_ZIM.Name = "dataGridViewIn_ZIM";
            dataGridViewIn_ZIM.ReadOnly = true;
            dataGridViewIn_ZIM.RowHeadersVisible = false;
            dataGridViewIn_ZIM.Size = new Size(323, 223);
            dataGridViewIn_ZIM.TabIndex = 0;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(dataGridViewOut_ZIM);
            groupBox3.Location = new Point(776, 295);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(626, 312);
            groupBox3.TabIndex = 2;
            groupBox3.TabStop = false;
            groupBox3.Text = "Вывод данных";
            // 
            // dataGridViewOut_ZIM
            // 
            dataGridViewOut_ZIM.AllowUserToAddRows = false;
            dataGridViewOut_ZIM.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewOut_ZIM.ColumnHeadersVisible = false;
            dataGridViewOut_ZIM.Location = new Point(64, 45);
            dataGridViewOut_ZIM.Name = "dataGridViewOut_ZIM";
            dataGridViewOut_ZIM.ReadOnly = true;
            dataGridViewOut_ZIM.RowHeadersVisible = false;
            dataGridViewOut_ZIM.Size = new Size(455, 238);
            dataGridViewOut_ZIM.TabIndex = 0;
            // 
            // buttonOpenFile_ZIM
            // 
            buttonOpenFile_ZIM.Location = new Point(686, 329);
            buttonOpenFile_ZIM.Name = "buttonOpenFile_ZIM";
            buttonOpenFile_ZIM.Size = new Size(75, 23);
            buttonOpenFile_ZIM.TabIndex = 3;
            buttonOpenFile_ZIM.Text = "Открыть";
            buttonOpenFile_ZIM.UseVisualStyleBackColor = true;
            buttonOpenFile_ZIM.Click += buttonOpenFile_ZIM_Click_1;
            // 
            // buttonDone_ZIM
            // 
            buttonDone_ZIM.Enabled = false;
            buttonDone_ZIM.Location = new Point(686, 375);
            buttonDone_ZIM.Name = "buttonDone_ZIM";
            buttonDone_ZIM.Size = new Size(75, 23);
            buttonDone_ZIM.TabIndex = 4;
            buttonDone_ZIM.Text = "Выполнить";
            buttonDone_ZIM.UseVisualStyleBackColor = true;
            buttonDone_ZIM.Click += buttonDone_ZIM_Click_1;
            // 
            // buttonSaveFile_ZIM
            // 
            buttonSaveFile_ZIM.Enabled = false;
            buttonSaveFile_ZIM.Location = new Point(686, 423);
            buttonSaveFile_ZIM.Name = "buttonSaveFile_ZIM";
            buttonSaveFile_ZIM.Size = new Size(75, 23);
            buttonSaveFile_ZIM.TabIndex = 5;
            buttonSaveFile_ZIM.Text = "Сохранить";
            buttonSaveFile_ZIM.UseVisualStyleBackColor = true;
            buttonSaveFile_ZIM.Click += buttonSaveFile_ZIM_Click_1;
            // 
            // buttonHelp_ZIM
            // 
            buttonHelp_ZIM.Location = new Point(686, 476);
            buttonHelp_ZIM.Name = "buttonHelp_ZIM";
            buttonHelp_ZIM.Size = new Size(75, 23);
            buttonHelp_ZIM.TabIndex = 6;
            buttonHelp_ZIM.Text = "?";
            buttonHelp_ZIM.UseVisualStyleBackColor = true;
            buttonHelp_ZIM.Click += buttonHelp_ZIM_Click_1;
            // 
            // openFileDialogTask_ZIM
            // 
            openFileDialogTask_ZIM.FileName = "openFileDialog1";
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1414, 619);
            Controls.Add(buttonHelp_ZIM);
            Controls.Add(buttonSaveFile_ZIM);
            Controls.Add(buttonDone_ZIM);
            Controls.Add(buttonOpenFile_ZIM);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт 6 | Таск 7 | Вариант 19 | Зипунов И. М.";
            Load += FormMain_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewIn_ZIM).EndInit();
            groupBox3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewOut_ZIM).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private GroupBox groupBox3;
        private TextBox textBox1;
        private DataGridView dataGridViewIn_ZIM;
        private DataGridView dataGridViewOut_ZIM;
        private Button buttonOpenFile_ZIM;
        private Button buttonDone_ZIM;
        private Button buttonSaveFile_ZIM;
        private Button buttonHelp_ZIM;
        private OpenFileDialog openFileDialogTask_ZIM;
        private SaveFileDialog saveFileDialogMatrix_ZIM;
    }
}
