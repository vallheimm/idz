using EventListener;
using FileLibrary;
using System.Reflection.Emit;
using System.Text;
using System.Text.RegularExpressions;
using static EventListener.Subject;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace idz
{
    public partial class Form1 : Form
    {
        long sizeBytes = 0;
        private string oldText = "";
        private bool isLoading = false;
        string? currentPath = null;
        public Form1()
        {
            InitializeComponent();

            openFileDialog.Filter =
        "Підтримувані файли|*.html;*.txt;*.bin|" +
        "HTML файли (*.html)|*.html|" +
        "TXT файли (*.txt)|*.txt|" +
        "BIN файли (*.bin)|*.bin";

            observer = new ParagraphObserver(message => label2.Text = message);

            autoSaveObserver = new AutoSaveObserver(AutoSave);

            subject.Attach(observer);
            subject.Attach(autoSaveObserver);

            oldText = source.Text;

            source.TextChanged += source_TextChanged;
        }

        private Subject subject = new Subject();
        private ParagraphObserver observer;
        private AutoSaveObserver autoSaveObserver;

        private void ShowStats()
        {
            string text = source.Text;

            string cyrglas = "аеєиіїоуюяыэёАЕЄИІЇОУЮЯЫЭЁ";
            string cyrneglas = "бвгґджзйклмнпрстфхцчшщБВГҐДЖЗЙКЛМНПРСТФХЦЧШЩ";
            string latglas = "aeiouAEIOU";
            string latneglas = "bcdfghjklmnpqrstvwxyzBCDFGHJKLMNPQRSTVWXYZ";

            int chars = 0, words = 0, digits = 0, punct = 0, special = 0;
            int cyrV = 0, cyrC = 0, latV = 0, latC = 0;
            bool inWord = false;

            int i = 0;
            while (i < text.Length)
            {
                char c = text[i];

                if (c != '\r' && c != '\n') chars++;

                if (char.IsLetterOrDigit(c))
                {
                    if (!inWord) words++;
                    inWord = true;
                }
                else inWord = false;

                if (char.IsDigit(c)) digits++;
                else if (char.IsPunctuation(c)) punct++;
                else if (!char.IsLetter(c) && !char.IsWhiteSpace(c)) special++;

                if (cyrglas.IndexOf(c) >= 0) cyrV++;
                else if (cyrneglas.IndexOf(c) >= 0) cyrC++;
                else if (latglas.IndexOf(c) >= 0) latV++;
                else if (latneglas.IndexOf(c) >= 0) latC++;

                i++;
            }

            string[] lines = text.Split('\n');
            int paragraphs = 0, empty = 0;
            int k = 0;
            while (k < lines.Length)
            {
                if (lines[k].Trim() == "") empty++;
                else paragraphs++;
                k++;
            }

            MessageBox.Show(
                "Розмір: " + (sizeBytes / 1024.0).ToString("F2") + " КБ" + Environment.NewLine +
                "Символів: " + chars + Environment.NewLine +
                "Слів: " + words + Environment.NewLine +
                "Абзаців: " + paragraphs + Environment.NewLine +
                "Порожніх рядків: " + empty + Environment.NewLine +
                "Авторських сторінок: " + (chars / 1800.0).ToString("F2") + Environment.NewLine +
                "Кирилиця: голосних " + cyrV + ", приголосних " + cyrC + Environment.NewLine +
                "Латиниця: голосних " + latV + ", приголосних " + latC + Environment.NewLine +
                "Кириличних літер: " + (cyrV + cyrC) + Environment.NewLine +
                "Латинських літер: " + (latV + latC) + Environment.NewLine +
                "Цифр: " + digits + Environment.NewLine +
                "Розділових знаків: " + punct + Environment.NewLine +
                "Спецсимволів: " + special);
        }

        private void AutoSave()
        {
            Save();
        }

        private void source_TextChanged(object sender, EventArgs e)
        {
            if (isLoading)
                return;

            string newText = source.Text;

            int oldCount = oldText.Count(c => c == '\n');
            int newCount = newText.Count(c => c == '\n');

            oldText = newText;

            subject.State = newCount + 1;

            if (newCount > oldCount)
            {
                subject.Notify();
            }
        }

        private void openFileDialog_FileOk(object sender, System.ComponentModel.CancelEventArgs e)
        {
            try
            {
                isLoading = true;

                string fullPathname = openFileDialog.FileName;

                IFileFactory factory =
                    FactoryProvider.GetFactory(fullPathname);

                ILoader loader = factory.CreateLoader();

                source.Text = loader.Load(fullPathname);

                currentPath = fullPathname;

                oldText = source.Text;

                FileInfo src = new FileInfo(fullPathname);
                sizeBytes = src.Length;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                e.Cancel = true;
            }
            finally
            {
                isLoading = false;
            }
        }

        private void openfileinteract_Click(object sender, EventArgs e)
        {
            openFileDialog.ShowDialog();
        }

        private void about_menu_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Designed in Zaporizhia");
        }

        private void file_new_Click(object sender, EventArgs e)
        {
            source.Clear();
            currentPath = null;
            sizeBytes = 0;
        }

        private void file_save_Click(object sender, EventArgs e)
        {
            Save();
        }

        private void file_save_as_Click(object sender, EventArgs e)
        {
            SaveAs();
        }
        private void Save()
        {
            if (currentPath == null) SaveAs();
            else WriteToFile(currentPath);
        }

        private void SaveAs()
        {
            saveFileDialog.Filter =
                "HTML файли (*.html)|*.html|" +
                "TXT файли (*.txt)|*.txt|" +
                "BIN файли (*.bin)|*.bin";

            saveFileDialog.AddExtension = true;

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                WriteToFile(saveFileDialog.FileName);
            }
        }

        private void WriteToFile(string path)
        {
            try
            {
                IFileFactory factory =
                    FactoryProvider.GetFactory(path);

                ISaver saver = factory.CreateSaver();

                saver.Save(source.Text, path);

                currentPath = path;

                FileInfo file = new FileInfo(path);
                sizeBytes = file.Length;

                MessageBox.Show("Дані у файлі оновлено.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void edit_clear_Click(object sender, EventArgs e)
        {
            string[] lines = source.Text.Split('\n');
            StringBuilder result = new StringBuilder();

            int n = 0;
            while (n < lines.Length)
            {
                string line = lines[n].Replace('\t', ' ').Replace("\r", "").Trim();

                while (line.Contains("  "))
                    line = line.Replace("  ", " ");

                if (line != "")
                    result.AppendLine(line);

                n++;
            }

            source.Text = result.ToString();
            sizeBytes = Encoding.UTF8.GetByteCount(source.Text);
        }

        private void edit_undo_Click(object sender, EventArgs e)
        {
            source.Undo();
        }

        private void edit_copy_Click(object sender, EventArgs e)
        {
            source.Copy();
        }

        private void edit_paste_Click(object sender, EventArgs e)
        {
            source.Paste();
        }

        private void edit_cut_Click(object sender, EventArgs e)
        {
            source.Cut();
        }

        private void edit_select_all_Click(object sender, EventArgs e)
        {
            source.SelectAll();
        }

        private void stats_mainstats_Click(object sender, EventArgs e)
        {
            if (currentPath == null)
            {
                MessageBox.Show("File doesnt exist.");
            }
            else
            {
                ShowStats();
            }
        }
    }
}
