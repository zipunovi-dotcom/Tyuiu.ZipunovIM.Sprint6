using System;
using System.IO;
using System.Windows.Forms;
using Tyuiu.ZipunovIM.Sprint6.Task7.V19.Lib;

namespace Tyuiu.ZipunovIM.Sprint6.Task7.V19
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
            openFileDialogTask_ZIM.Filter = "Значения, разделённые запятыми(*.csv)|*.csv|Все файлы(*.*)|*.*";
            saveFileDialogMatrix_ZIM.Filter = "Значения, разделённые запятыми(*.csv)|*.csv|Все файлы(*.*)|*.*";
        }

        static int rows;
        static int colums;
        static string openFilePath = "";

        DataService ds = new DataService();

        public static int[,] LoadFromFileData(string filePath)
        {
            string fileData = File.ReadAllText(filePath);
            fileData = fileData.Replace('\n', '\r');
            string[] lines = fileData.Split(new char[] { '\r' }, StringSplitOptions.RemoveEmptyEntries);

            rows = lines.Length;
            colums = lines[0].Split(';').Length;

            int[,] arrayValues = new int[rows, colums];

            for (int r = 0; r < rows; r++)
            {
                string[] lineValues = lines[r].Split(';');
                for (int c = 0; c < colums; c++)
                {
                    arrayValues[r, c] = Convert.ToInt32(lineValues[c]);
                }
            }
            return arrayValues;
        }

        private void buttonOpenFile_ZIM_Click(object sender, EventArgs e)
        {
            if (openFileDialogTask_ZIM.ShowDialog() == DialogResult.OK)
            {
                openFilePath = openFileDialogTask_ZIM.FileName;
                int[,] arrayValues = LoadFromFileData(openFilePath);

                dataGridViewIn_ZIM.ColumnCount = colums;
                dataGridViewIn_ZIM.RowCount = rows;
                dataGridViewOut_ZIM.ColumnCount = colums;
                dataGridViewOut_ZIM.RowCount = rows;

                for (int i = 0; i < colums; i++)
                {
                    dataGridViewIn_ZIM.Columns[i].Width = 35;
                    dataGridViewOut_ZIM.Columns[i].Width = 35;
                }

                for (int r = 0; r < rows; r++)
                {
                    for (int c = 0; c < colums; c++)
                    {
                        dataGridViewIn_ZIM.Rows[r].Cells[c].Value = arrayValues[r, c];
                    }
                }

                buttonDone_ZIM.Enabled = true;
            }
        }

        private void buttonDone_ZIM_Click(object sender, EventArgs e)
        {
            int[,] arrayValues = ds.GetMatrix(openFilePath);

            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < colums; c++)
                {
                    dataGridViewOut_ZIM.Rows[r].Cells[c].Value = arrayValues[r, c];
                }
            }

            buttonSaveFile_ZIM.Enabled = true;
        }

        private void buttonSaveFile_ZIM_Click(object sender, EventArgs e)
        {
            saveFileDialogMatrix_ZIM.FileName = "OutPutFileTask7.csv";
            saveFileDialogMatrix_ZIM.InitialDirectory = Directory.GetCurrentDirectory();
            if (saveFileDialogMatrix_ZIM.ShowDialog() == DialogResult.OK)
            {
                string path = saveFileDialogMatrix_ZIM.FileName;

                if (File.Exists(path))
                {
                    File.Delete(path);
                }

                int rowsCount = dataGridViewOut_ZIM.RowCount;
                int columnsCount = dataGridViewOut_ZIM.ColumnCount;
                string str = "";

                for (int i = 0; i < rowsCount; i++)
                {
                    for (int j = 0; j < columnsCount; j++)
                    {
                        if (j != columnsCount - 1)
                        {
                            str = str + dataGridViewOut_ZIM.Rows[i].Cells[j].Value + ";";
                        }
                        else
                        {
                            str = str + dataGridViewOut_ZIM.Rows[i].Cells[j].Value;
                        }
                    }
                    File.AppendAllText(path, str + Environment.NewLine);
                    str = "";
                }
            }
        }

        private void buttonHelp_ZIM_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 7 выполнил студент группы ИИПб-26-1 Зипунов И. М.", "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void FormMain_Load(object sender, EventArgs e) { }

        private void buttonOpenFile_ZIM_Click_1(object sender, EventArgs e) => buttonOpenFile_ZIM_Click(sender, e);

        private void buttonDone_ZIM_Click_1(object sender, EventArgs e) => buttonDone_ZIM_Click(sender, e);

        private void buttonSaveFile_ZIM_Click_1(object sender, EventArgs e) => buttonSaveFile_ZIM_Click(sender, e);

        private void buttonHelp_ZIM_Click_1(object sender, EventArgs e) => buttonHelp_ZIM_Click(sender, e);
    }
}