using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;

namespace NoteTakerWPF
{
    public partial class MainWindow : Window
    {
        string notesFolder;
        string currentFilePath = "";

        public MainWindow()
        {
            InitializeComponent();
            dpDate.SelectedDate = DateTime.Now;

            notesFolder = AppDomain.CurrentDomain.BaseDirectory + "Notes";

            LoadNotesList();
        }

        // Load saved notes into ListBox
        private void LoadNotesList()
        {
            lstNotes.Items.Clear();

            if (!Directory.Exists(notesFolder))
                Directory.CreateDirectory(notesFolder);

            string[] files = Directory.GetFiles(notesFolder, "*.txt");

            foreach (string file in files)
            {
                lstNotes.Items.Add(System.IO.Path.GetFileName(file));
            }
        }

        // When a note is selected
        private void lstNotes_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (lstNotes.SelectedItem == null)
                return;

            string fileName = lstNotes.SelectedItem.ToString();
            currentFilePath = System.IO.Path.Combine(notesFolder, fileName);

            string[] lines = File.ReadAllLines(currentFilePath);

            if (lines.Length >= 3)
            {
                txtTitle.Text = lines[0].Replace("Title: ", "");
                dpDate.SelectedDate = DateTime.Parse(lines[1].Replace("Date: ", ""));

                txtNotes.Text = string.Join(Environment.NewLine, lines, 3, lines.Length - 3);
            }
        }

        // Save or Update Note
        private void SaveNote_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text) ||
                string.IsNullOrWhiteSpace(txtNotes.Text))
            {
                MessageBox.Show("Please enter title and notes.", "Warning");
                return;
            }

            if (string.IsNullOrEmpty(currentFilePath))
            {
                string fileName =
                    txtTitle.Text.Replace(" ", "_") + "_" +
                    dpDate.SelectedDate.Value.ToString("ddMMyyyy") +
                    ".txt";

                currentFilePath = System.IO.Path.Combine(notesFolder, fileName);
            }

            string content =
                "Title: " + txtTitle.Text + Environment.NewLine +
                "Date: " + dpDate.SelectedDate.Value.ToShortDateString() + Environment.NewLine +
                "----------------------------" + Environment.NewLine +
                txtNotes.Text;

            File.WriteAllText(currentFilePath, content);

            MessageBox.Show("Note saved successfully!", "Success");

            LoadNotesList();
        }

        // Clear editor
        private void Clear_Click(object sender, RoutedEventArgs e)
        {
            txtTitle.Clear();
            txtNotes.Clear();
            dpDate.SelectedDate = DateTime.Now;
            lstNotes.SelectedItem = null;
            currentFilePath = "";
        }
    }
}
