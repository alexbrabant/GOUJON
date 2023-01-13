using Logic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace NoteBook3
{
    /// <summary>
    /// Logique d'interaction pour MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private Notebook notebook;
        public MainWindow()
        {
            InitializeComponent();
            notebook = new Notebook();
        }

        private void GoEditUnits(object sender, RoutedEventArgs e)
        {
            EditUnitsWindow second = new EditUnitsWindow(notebook);
            second.Show();
        }

        private void GoEditExam(object sender, RoutedEventArgs e)
        {
            EditExamWindow second = new EditExamWindow(notebook);
            second.Show();
        }

        private void GoListExams(object sender, RoutedEventArgs e)
        {
            ListExamsWindow second = new ListExamsWindow(notebook);
            second.Show();
        }
    }
}
