using Logic;
using Storage;
using System.Windows;

namespace NoteBook3
{
    /// <summary>
    /// Logique d'interaction pour MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private Notebook notebook;
        private IStorage storage;
        public MainWindow()
        {
            InitializeComponent();
            notebook = new Notebook();
            storage = new JsonStorage("data.json");
            notebook = storage.Load();
        }

        private void GoEditUnits(object sender, RoutedEventArgs e)
        {
            EditUnitsWindow second = new EditUnitsWindow(notebook,storage);
            second.Show();
        }

        private void GoEditExam(object sender, RoutedEventArgs e)
        {
            EditExamWindow second = new EditExamWindow(notebook,storage);
            second.Show();
        }

        private void GoListExams(object sender, RoutedEventArgs e)
        {
            ListExamsWindow second = new ListExamsWindow(notebook);
            second.Show();
        }
    }
}
