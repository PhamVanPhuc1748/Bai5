using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using System.Drawing.Text;

namespace bai5
{
    public partial class Form1 : Form
    {
        private string currentFilePath = null;

        public Form1()
        {
            InitializeComponent();

            // Populate font families and sizes, set defaults
            PopulateFontList();
            PopulateSizeList();
            SetDefaultFont();

            // Wire events for combo boxes
            this.toolStripComboBox2.SelectedIndexChanged += ToolStripComboBox_FontFamily_SelectedIndexChanged;
            this.toolStripButton3.SelectedIndexChanged += ToolStripComboBox_Size_SelectedIndexChanged;

            // Wire toolbar buttons for text style toggles
            this.toolStripButton5.Click += toolStripButtonBold_Click; // Bold
            this.toolStripButton6.Click += toolStripButtonItalic_Click; // Italic
            this.toolStripButton4.Click += toolStripButtonUnderline_Click; // Underline
        }

        private void PopulateFontList()
        {
            try
            {
                InstalledFontCollection fonts = new InstalledFontCollection();
                foreach (FontFamily family in fonts.Families)
                {
                    try
                    {
                        this.toolStripComboBox2.Items.Add(family.Name);
                    }
                    catch { }
                }
            }
            catch { }
        }

        private void PopulateSizeList()
        {
            for (int i = 8; i <= 72; i++)
            {
                this.toolStripButton3.Items.Add(i.ToString());
            }
        }

        private void SetDefaultFont()
        {
            // Default: Tahoma, 14
            Font defaultFont = new Font("Tahoma", 14f);
            this.richTextBox1.Font = defaultFont;

            // Select items in combos if present
            if (this.toolStripComboBox2.Items.Contains("Tahoma"))
                this.toolStripComboBox2.SelectedItem = "Tahoma";
            else if (this.toolStripComboBox2.Items.Count > 0)
                this.toolStripComboBox2.SelectedIndex = 0;

            string sizeStr = "14";
            if (this.toolStripButton3.Items.Contains(sizeStr))
                this.toolStripButton3.SelectedItem = sizeStr;
            else if (this.toolStripButton3.Items.Count > 0)
                this.toolStripButton3.SelectedIndex = 0;
        }

        private void newToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(richTextBox1.Text))
            {
                var result = MessageBox.Show("Bạn có muốn lưu thay đổi trước khi tạo văn bản mới?", "Xác nhận", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
                if (result == DialogResult.Cancel) return;
                if (result == DialogResult.Yes)
                {
                    SaveFile();
                }
            }

            richTextBox1.Clear();
            currentFilePath = null;

            // Reset to default font and size
            SetDefaultFont();
        }

        private void openToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(richTextBox1.Text))
            {
                var result = MessageBox.Show("Bạn có muốn lưu thay đổi trước khi mở tệp?", "Xác nhận", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
                if (result == DialogResult.Cancel) return;
                if (result == DialogResult.Yes)
                {
                    SaveFile();
                }
            }

            openFileDialog1.Filter = "Text files (*.txt)|*.txt|Rich Text Format (*.rtf)|*.rtf|All files (*.*)|*.*";
            openFileDialog1.Title = "Mở tập tin";
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                var path = openFileDialog1.FileName;
                try
                {
                    if (Path.GetExtension(path).ToLower() == ".rtf")
                    {
                        richTextBox1.LoadFile(path, RichTextBoxStreamType.RichText);
                    }
                    else
                    {
                        richTextBox1.Text = File.ReadAllText(path);
                        // preserve default font for plain text
                        SetDefaultFont();
                    }
                    currentFilePath = path;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Không thể mở tệp: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void saveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveFile();
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void fontToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fontDialog1.Font = richTextBox1.Font;
            if (fontDialog1.ShowDialog() == DialogResult.OK)
            {
                richTextBox1.Font = fontDialog1.Font;
                // update combos
                if (this.toolStripComboBox2.Items.Contains(fontDialog1.Font.Name))
                    this.toolStripComboBox2.SelectedItem = fontDialog1.Font.Name;
                if (this.toolStripButton3.Items.Contains(((int)fontDialog1.Font.Size).ToString()))
                    this.toolStripButton3.SelectedItem = ((int)fontDialog1.Font.Size).ToString();
            }
        }

        private void SaveFile()
        {
            if (!string.IsNullOrEmpty(currentFilePath))
            {
                try
                {
                    if (Path.GetExtension(currentFilePath).ToLower() == ".rtf")
                    {
                        richTextBox1.SaveFile(currentFilePath, RichTextBoxStreamType.RichText);
                    }
                    else
                    {
                        File.WriteAllText(currentFilePath, richTextBox1.Text);
                    }

                    MessageBox.Show("Lưu thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Không thể lưu tệp: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                // For new files default to RTF
                saveFileDialog1.Filter = "Rich Text Format (*.rtf)|*.rtf|Text files (*.txt)|*.txt|All files (*.*)|*.*";
                saveFileDialog1.DefaultExt = "rtf";
                saveFileDialog1.AddExtension = true;
                saveFileDialog1.Title = "Lưu tập tin";
                saveFileDialog1.FileName = "Document.rtf";

                if (saveFileDialog1.ShowDialog() == DialogResult.OK)
                {
                    var path = saveFileDialog1.FileName;
                    try
                    {
                        if (Path.GetExtension(path).ToLower() == ".rtf")
                        {
                            richTextBox1.SaveFile(path, RichTextBoxStreamType.RichText);
                        }
                        else
                        {
                            File.WriteAllText(path, richTextBox1.Text);
                        }
                        currentFilePath = path;
                        MessageBox.Show("Lưu thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Không thể lưu tệp: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void ToolStripComboBox_FontFamily_SelectedIndexChanged(object sender, EventArgs e)
        {
            string fontName = this.toolStripComboBox2.SelectedItem as string;
            if (string.IsNullOrEmpty(fontName)) return;

            ApplyFontChange(fontName: fontName, fontSize: null);
        }

        private void ToolStripComboBox_Size_SelectedIndexChanged(object sender, EventArgs e)
        {
            string sizeStr = this.toolStripButton3.SelectedItem as string;
            if (string.IsNullOrEmpty(sizeStr)) return;
            if (!float.TryParse(sizeStr, out float size)) return;

            ApplyFontChange(fontName: null, fontSize: size);
        }

        private void ApplyFontChange(string fontName, float? fontSize)
        {
            Font current = richTextBox1.SelectionFont ?? richTextBox1.Font;
            string newName = fontName ?? current.Name;
            float newSize = fontSize ?? current.Size;

            FontStyle style = current.Style;

            Font newFont = new Font(newName, newSize, style);

            if (richTextBox1.SelectionLength > 0)
            {
                richTextBox1.SelectionFont = newFont;
            }
            else
            {
                richTextBox1.Font = newFont;
            }
        }

        private void toolStripButtonBold_Click(object sender, EventArgs e)
        {
            ToggleSelectionFontStyle(FontStyle.Bold);
        }

        private void toolStripButtonItalic_Click(object sender, EventArgs e)
        {
            ToggleSelectionFontStyle(FontStyle.Italic);
        }

        private void toolStripButtonUnderline_Click(object sender, EventArgs e)
        {
            ToggleSelectionFontStyle(FontStyle.Underline);
        }

        private void ToggleSelectionFontStyle(FontStyle style)
        {
            Font selFont = richTextBox1.SelectionFont ?? richTextBox1.Font;
            FontStyle newStyle;
            if (selFont.Style.HasFlag(style))
                newStyle = selFont.Style & ~style; // unset
            else
                newStyle = selFont.Style | style; // set

            Font newFont = new Font(selFont.FontFamily, selFont.Size, newStyle);

            if (richTextBox1.SelectionLength > 0)
                richTextBox1.SelectionFont = newFont;
            else
                richTextBox1.Font = newFont;
        }
    }
}
