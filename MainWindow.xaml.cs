using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Text.Json;
using System.Windows;

namespace NotatkiWPF
{
    public partial class MainWindow : Window
    {
        ObservableCollection<string> notatki = new ObservableCollection<string>();
        string plik = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "notatki.json");

        public MainWindow()
        {
            InitializeComponent();
            listaNotatek.ItemsSource = notatki;
            WczytajNotatki();
        }

        private void WczytajNotatki()
        {
            if (File.Exists(plik))
            {
                try
                {
                    string json = File.ReadAllText(plik);
                    List<string> lista = JsonSerializer.Deserialize<List<string>>(json);
                    if (lista != null)
                    {
                        foreach (string n in lista)
                        {
                            notatki.Add(n);
                        }
                    }
                }
                catch
                {
                    MessageBox.Show("Nie udało się wczytać pliku z notatkami.");
                }
            }
        }

        private void btnDodaj_Click(object sender, RoutedEventArgs e)
        {
            NoteWindow okno = new NoteWindow();
            okno.Owner = this;
            if (okno.ShowDialog() == true)
            {
                notatki.Add(okno.Tresc);
            }
        }

        private void btnZapisz_Click(object sender, RoutedEventArgs e)
        {
            SaveFileDialog dialog = new SaveFileDialog();
            dialog.Filter = "Plik JSON (*.json)|*.json";
            dialog.FileName = "notatki.json";
            dialog.InitialDirectory = AppDomain.CurrentDomain.BaseDirectory;
            if (dialog.ShowDialog() == true)
            {
                string json = JsonSerializer.Serialize(new List<string>(notatki));
                File.WriteAllText(dialog.FileName, json);
                MessageBox.Show("Zapisano.");
            }
        }
    }
}