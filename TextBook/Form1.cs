using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace TextBook
{
    public partial class NotePad : Form
    {
        private string currentFilePath = string.Empty;
        private bool isModified = false;
        private string textToPrint = string.Empty;
        private StatusStrip statusStrip1;
        private ToolStripStatusLabel statusLabel;

        public NotePad()
        {
            InitializeComponent();

            printDialog1.Document = printDocument1;
            pageSetupDialog1.Document = printDocument1;
            printDocument1.PrintPage += printDocument1_PrintPage;
            richTextBox1.TextChanged += (s, e) => isModified = true;
            this.FormClosing += NotePad_FormClosing;
            printDocument1.BeginPrint += (s, e) => textToPrint = richTextBox1.Text;
            statusStrip1 = new StatusStrip();
            statusLabel = new ToolStripStatusLabel("Стр 1, Стлб 1");
            statusStrip1.Items.Add(statusLabel);
            this.Controls.Add(statusStrip1);
            richTextBox1.BringToFront();
            seToolStripMenuItem.Checked = richTextBox1.WordWrap;
            statusBarToolStripMenuItem.Checked = statusStrip1.Visible;
            seToolStripMenuItem.Click += WordWrapToolStripMenuItem_Click;
            fontToolStripMenuItem1.Click += FontToolStripMenuItem_Click;
            settingsToolStripMenuItem.Click += ZoomToolStripMenuItem_Click;
            statusBarToolStripMenuItem.Click += StatusBarToolStripMenuItem_Click;
            richTextBox1.SelectionChanged += (s, e) => UpdateStatusBar();
        }

        private void NotePad_Load(object sender, EventArgs e)
        {

        }

        private void saveFileDialog1_FileOk(object sender, CancelEventArgs e)
        {

        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void saveAsToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            SaveFileAs();
        }

        private void openToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!ConfirmSaveIfNeeded()) return;
            openFileDialog1.Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*";
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                currentFilePath = openFileDialog1.FileName;
                richTextBox1.Text = File.ReadAllText(currentFilePath);
                this.Text = Path.GetFileName(currentFilePath) + " - NotePad";
                isModified = false;
            }
        }

        private void infoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveFile();
        }

        private void saveAsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!ConfirmSaveIfNeeded()) return;
            richTextBox1.Clear();
            currentFilePath = string.Empty;
            this.Text = "Безымянный - NotePad";
            isModified = false;
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void NotePad_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!ConfirmSaveIfNeeded())
            {
                e.Cancel = true;
            }
        }

        private void pageSetupToolStripMenuItem_Click(object sender, EventArgs e)
        {
            pageSetupDialog1.ShowDialog();
        }

        private void printToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (printDialog1.ShowDialog() == DialogResult.OK)
            {
                printDocument1.Print();
            }
        }

        private void printDocument1_PrintPage(object sender, PrintPageEventArgs e)
        {
            e.Graphics.MeasureString(
        textToPrint,
        richTextBox1.Font,
        e.MarginBounds.Size,
        StringFormat.GenericTypographic,
        out int charsFitted,
        out int linesFilled);
            if (charsFitted == 0)
            {
                e.HasMorePages = false;
                return;
            }
            e.Graphics.DrawString(
                textToPrint.Substring(0, charsFitted),
                richTextBox1.Font,
                Brushes.Black,
                e.MarginBounds,
                StringFormat.GenericTypographic);
            textToPrint = textToPrint.Substring(charsFitted);
            e.HasMorePages = textToPrint.Length > 0;
        }

        private void copyToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (richTextBox1.CanUndo)
                richTextBox1.Undo();
        }

        private void cutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (richTextBox1.SelectionLength > 0)
                richTextBox1.Cut();
        }

        private void pasteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (richTextBox1.SelectionLength > 0)
                richTextBox1.Copy();
        }

        private void selectAllToolStripMenuItem_Click(object sender, EventArgs e)
        {
            richTextBox1.Paste();
        }

        private void clearToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (richTextBox1.SelectionLength > 0)
                richTextBox1.SelectedText = "";
        }

        private void selectAllToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            richTextBox1.SelectAll();
        }

        private void timeDateToolStripMenuItem_Click(object sender, EventArgs e)
        {
            richTextBox1.SelectedText = DateTime.Now.ToString("HH:mm dd.MM.yyyy");
        }

        private string lastSearchText = string.Empty;

        private string ShowInputDialog(string prompt, string title, string defaultValue = "")
        {
            using (Form inputForm = new Form()
            {
                Width = 350,
                Height = 150,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                Text = title,
                StartPosition = FormStartPosition.CenterParent,
                MaximizeBox = false,
                MinimizeBox = false
            })
            {
                Label textLabel = new Label() { Left = 15, Top = 15, Width = 300, Text = prompt };
                TextBox textBox = new TextBox() { Left = 15, Top = 40, Width = 300, Text = defaultValue };
                Button okButton = new Button() { Text = "ОК", Left = 155, Width = 75, Top = 75, DialogResult = DialogResult.OK };
                Button cancelButton = new Button() { Text = "Отмена", Left = 240, Width = 75, Top = 75, DialogResult = DialogResult.Cancel };

                inputForm.Controls.Add(textLabel);
                inputForm.Controls.Add(textBox);
                inputForm.Controls.Add(okButton);
                inputForm.Controls.Add(cancelButton);
                inputForm.AcceptButton = okButton;
                inputForm.CancelButton = cancelButton;

                return inputForm.ShowDialog() == DialogResult.OK ? textBox.Text : null;
            }
        }

        private void findToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string query = ShowInputDialog("Что найти:", "Найти", lastSearchText);
            if (!string.IsNullOrEmpty(query))
            {
                lastSearchText = query;
                FindNextOccurrence();
            }
        }

        private void findNextToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(lastSearchText))
                findToolStripMenuItem_Click(sender, e);
            else
                FindNextOccurrence();
        }

        private void FindNextOccurrence()
        {
            int startIndex = richTextBox1.SelectionStart + richTextBox1.SelectionLength;
            int foundIndex = richTextBox1.Find(lastSearchText, startIndex, RichTextBoxFinds.None);

            if (foundIndex == -1 && startIndex > 0)
            {
                foundIndex = richTextBox1.Find(lastSearchText, 0, RichTextBoxFinds.None);
            }

            if (foundIndex == -1)
            {
                MessageBox.Show($"Не удаётся найти \"{lastSearchText}\"", "NotePad", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void replaceToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string findText = ShowInputDialog("Что заменить:", "Заменить", lastSearchText);
            if (string.IsNullOrEmpty(findText)) return;

            string replaceText = ShowInputDialog("Чем заменить:", "Заменить");
            if (replaceText == null) return;

            lastSearchText = findText;
            richTextBox1.Text = richTextBox1.Text.Replace(findText, replaceText);
        }

        private void goToToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string input = ShowInputDialog("Номер строки:", "Перейти к строке", "1");
            if (input == null) return; // Нажата Отмена
            if (!int.TryParse(input, out int lineNumber) || lineNumber <= 0)
            {
                MessageBox.Show("Введите корректный номер строки (целое число больше 0).",
                    "NotePad - Переход на строку", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            int totalLines = Math.Max(1, richTextBox1.Lines.Length);
            if (lineNumber > totalLines)
            {
                MessageBox.Show("Номер строки превышает общее число строк.",
                    "NotePad - Переход на строку", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            int targetLine = lineNumber - 1;
            int charIndex = richTextBox1.Lines.Length == 0
                ? 0
                : richTextBox1.GetFirstCharIndexFromLine(targetLine);
            richTextBox1.SelectionStart = charIndex;
            richTextBox1.SelectionLength = 0;
            richTextBox1.ScrollToCaret();
            richTextBox1.Focus();
        }
        private bool SaveFile()
        {
            if (string.IsNullOrEmpty(currentFilePath))
            {
                return SaveFileAs();
            }
            File.WriteAllText(currentFilePath, richTextBox1.Text);
            isModified = false;
            return true;
        }
        private bool SaveFileAs()
        {
            saveFileDialog1.Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*";
            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                currentFilePath = saveFileDialog1.FileName;
                File.WriteAllText(currentFilePath, richTextBox1.Text);
                this.Text = Path.GetFileName(currentFilePath) + " - NotePad";
                isModified = false;
                return true;
            }
            return false;
        }
        private bool ConfirmSaveIfNeeded()
        {
            if (!isModified) return true;
            DialogResult result = MessageBox.Show(
                "Сохранить изменения в файле?",
                "NotePad",
                MessageBoxButtons.YesNoCancel,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
                return SaveFile();

            if (result == DialogResult.No)
                return true;

            return false;
        }
        private void WordWrapToolStripMenuItem_Click(object sender, EventArgs e)
        {
            richTextBox1.WordWrap = !richTextBox1.WordWrap;
            seToolStripMenuItem.Checked = richTextBox1.WordWrap;
        }
        private void FontToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (FontDialog fontDialog = new FontDialog())
            {
                fontDialog.Font = richTextBox1.Font;
                if (fontDialog.ShowDialog() == DialogResult.OK)
                {
                    richTextBox1.Font = fontDialog.Font;
                }
            }
        }
        private void ZoomToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int currentPercent = (int)Math.Round(richTextBox1.ZoomFactor * 100);
            string input = ShowInputDialog("Масштаб в % (от 10 до 500):", "Масштаб", currentPercent.ToString());
            if (input == null) return;
            if (int.TryParse(input, out int percent) && percent >= 10 && percent <= 500)
            {
                richTextBox1.ZoomFactor = percent / 100f;
            }
            else
            {
                MessageBox.Show("Введите число от 10 до 500.", "NotePad - Масштаб",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        private void StatusBarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            statusStrip1.Visible = !statusStrip1.Visible;
            statusBarToolStripMenuItem.Checked = statusStrip1.Visible;
        }
        private void UpdateStatusBar()
        {
            int index = richTextBox1.SelectionStart;
            int line = richTextBox1.GetLineFromCharIndex(index) + 1;
            int col = index - richTextBox1.GetFirstCharIndexOfCurrentLine() + 1;
            statusLabel.Text = $"Стр {line}, Стлб {col}";
        }
    }
}
