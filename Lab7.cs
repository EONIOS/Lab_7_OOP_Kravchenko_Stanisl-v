MainForm
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lab7_Kravchenko_OOP
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void створитиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ChildForm child = new ChildForm();
            child.MdiParent = this;
            child.Text = "Новий документ";
            child.Show();
        }

        private void відкритиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            openFileDialog1.Filter = "RTF Files|*.rtf|All Files|*.*";
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                ChildForm child = new ChildForm();
                child.MdiParent = this;
                child.LoadFile(openFileDialog1.FileName);
                child.Show();
            }
        }

        private void зберегтиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ChildForm activeChild = this.ActiveMdiChild as ChildForm;
            if (activeChild != null)
            {
                saveFileDialog1.Filter = "RTF Files|*.rtf";
                if (saveFileDialog1.ShowDialog() == DialogResult.OK)
                {
                    activeChild.SaveFile(saveFileDialog1.FileName);
                }
            }
        }

        private void шрифтToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ChildForm activeChild = this.ActiveMdiChild as ChildForm;
            if (activeChild != null && fontDialog1.ShowDialog() == DialogResult.OK)
            {
                activeChild.ChangeFont(fontDialog1.Font);
            }
        }

        private void поЦентруToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ChildForm activeChild = this.ActiveMdiChild as ChildForm;
            if (activeChild != null)
            {
                activeChild.SetAlignment(HorizontalAlignment.Center);
            }
        }

        private void зображенняToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ChildForm activeChild = this.ActiveMdiChild as ChildForm;
            if (activeChild != null)
            {
                openFileDialog1.Filter = "Images|*.jpg;*.png;*.bmp";
                if (openFileDialog1.ShowDialog() == DialogResult.OK)
                {
                    activeChild.InsertImage(openFileDialog1.FileName);
                }
            }
        }

        private void englishToolStripMenuItem_Click(object sender, EventArgs e)
        {
            файлToolStripMenuItem.Text = "File";
            створитиToolStripMenuItem.Text = "New";
            відкритиToolStripMenuItem.Text = "Open";
            зберегтиToolStripMenuItem.Text = "Save";

            форматToolStripMenuItem.Text = "Format";
            шрифтToolStripMenuItem.Text = "Font";
            поЦентруToolStripMenuItem.Text = "Center";

            вставкаToolStripMenuItem.Text = "Insert";
            зображенняToolStripMenuItem.Text = "Image";

            моваToolStripMenuItem.Text = "Language";
            englishToolStripMenuItem.Text = "English";
        }

        private void українськаToolStripMenuItem_Click(object sender, EventArgs e)
        {
            файлToolStripMenuItem.Text = "Файл";
            створитиToolStripMenuItem.Text = "Створити";
            відкритиToolStripMenuItem.Text = "Відкрити";
            зберегтиToolStripMenuItem.Text = "Зберегти";

            форматToolStripMenuItem.Text = "Формат";
            шрифтToolStripMenuItem.Text = "Шрифт";
            поЦентруToolStripMenuItem.Text = "По центру";

            вставкаToolStripMenuItem.Text = "Вставка";
            зображенняToolStripMenuItem.Text = "Зображення";

            моваToolStripMenuItem.Text = "Мова";
            englishToolStripMenuItem.Text = "English";
        }
    }
}
ChildForm
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Text.RegularExpressions;

namespace Lab7Editor
{
    public partial class ChildForm : Form
    {
        private string[] keywords = { "int", "float", "double", "char", "string", "void", "public", "private", "class", "if", "else", "for", "while" };

        public ChildForm()
        {
            InitializeComponent();

            rtbDoc.TextChanged += RtbDoc_TextChanged;
        }

        public void SaveFile(string path)
        {
            rtbDoc.SaveFile(path, RichTextBoxStreamType.RichText);
            this.Text = path;
        }

        public void LoadFile(string path)
        {
            rtbDoc.LoadFile(path, RichTextBoxStreamType.RichText);
            this.Text = path;
        }

        public void InsertImage(string imagePath)
        {
            Image img = Image.FromFile(imagePath);
            Clipboard.SetImage(img);
            rtbDoc.Paste();
        }

        public void ChangeFont(Font newFont)
        {
            rtbDoc.SelectionFont = newFont;
        }

        public void SetAlignment(HorizontalAlignment alignment)
        {
            rtbDoc.SelectionAlignment = alignment;
        }

        private void RtbDoc_TextChanged(object sender, EventArgs e)
        {
            int currentSelStart = rtbDoc.SelectionStart;
            int currentSelLength = rtbDoc.SelectionLength;

            rtbDoc.TextChanged -= RtbDoc_TextChanged;

            rtbDoc.Select(0, rtbDoc.Text.Length);
            rtbDoc.SelectionColor = Color.Black;

            foreach (string word in keywords)
            {
                MatchCollection matches = Regex.Matches(rtbDoc.Text, @"\b" + word + @"\b");
                foreach (Match match in matches)
                {
                    rtbDoc.Select(match.Index, match.Length);
                    rtbDoc.SelectionColor = Color.Blue;
                }
            }

            rtbDoc.Select(currentSelStart, currentSelLength);
            rtbDoc.SelectionColor = Color.Black;
            rtbDoc.TextChanged += RtbDoc_TextChanged;
        }
    }
}
