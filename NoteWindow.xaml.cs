using System.Windows;

namespace NotatkiWPF
{
    public partial class NoteWindow : Window
    {
        public string Tresc { get; set; } = "";

        public NoteWindow()
        {
            InitializeComponent();
        }

        private void btnOk_Click(object sender, RoutedEventArgs e)
        {
            if (txtTresc.Text.Trim() == "")
            {
                MessageBox.Show("Wpisz treść notatki.");
                return;
            }
            Tresc = txtTresc.Text;
            DialogResult = true;
        }
    }
}