using Logic;
using System.Windows;

namespace NoteBook3
{
    /// <summary>
    /// Logique d'interaction pour ListExamsWindow.xaml
    /// </summary>
    public partial class ListExamsWindow : Window
    {
        private Notebook notebook;
        public ListExamsWindow(Notebook nb)
        {
            InitializeComponent();
            notebook = nb;
            DrawExams();
        }
        private void DrawExams()
        {
            exams.Items.Clear();
            foreach (Exam e in notebook.ListExams())
            {
                exams.Items.Add(e);
            }
            scores.Items.Clear();
            foreach (AvgScore avg in notebook.ComputeScores())
            {
                scores.Items.Add(avg);
            }
        }
        private void CloseWindow(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
