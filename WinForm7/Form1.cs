using System;
using System.IO;
using System.Windows.Forms;
using System.Drawing;

namespace WinForm7
{
    public partial class Form1 : Form
    {
        private string settingsPath = "settings.ini";

        public Form1()
        {
            InitializeComponent();
            comboBoxLanguage.Items.Add("Русский");
            comboBoxLanguage.Items.Add("English");
            LoadSettings();
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            string theme = checkBoxDarkMode.Checked ? "Dark" : "Light";
            string language = comboBoxLanguage.SelectedItem?.ToString() ?? "Русский";

            File.WriteAllText(settingsPath, $"Theme={theme}\nLanguage={language}");
            ApplySettings(theme, language);
            MessageBox.Show("Настройки сохранены!", "Успех");
        }

        private void LoadSettings()
        {
            if (File.Exists(settingsPath))
            {
                string[] lines = File.ReadAllLines(settingsPath);
                string theme = "Light";
                string language = "Русский";

                foreach (string line in lines)
                {
                    if (line.StartsWith("Theme="))
                        theme = line.Substring(6);
                    if (line.StartsWith("Language="))
                        language = line.Substring(9);
                }

                checkBoxDarkMode.Checked = (theme == "Dark");
                comboBoxLanguage.SelectedItem = language;
                ApplySettings(theme, language);
            }
            else
            {
                comboBoxLanguage.SelectedIndex = 0;
            }
        }

        private void ApplySettings(string theme, string language)
        {
            if (theme == "Dark")
            {
                this.BackColor = Color.DimGray;
                this.ForeColor = Color.White;
            }
            else
            {
                this.BackColor = SystemColors.Control;
                this.ForeColor = Color.Black;
            }

            if (language == "English")
            {
                buttonSave.Text = "Save";
                checkBoxDarkMode.Text = "Dark theme";
                this.Text = "Settings";
            }
            else
            {
                buttonSave.Text = "Сохранить";
                checkBoxDarkMode.Text = "Тёмная тема";
                this.Text = "Настройки";
            }
        }
    }
}