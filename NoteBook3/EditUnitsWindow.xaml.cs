using Logic;
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace NoteBook3
{
    /// <summary>
    /// Logique d'interaction pour EditUnitsWindow.xaml
    /// </summary>
    public partial class EditUnitsWindow : Window
    {
        private Notebook notebook;
        private IStorage storage;
        public EditUnitsWindow(Notebook notebook, IStorage storage)
        {
            InitializeComponent();
            this.notebook = notebook;
            this.storage = storage;
            DrawUnits();
        }
        private void DrawUnits()
        {
            var list = notebook.ListUnits();
            units.Items.Clear();
            foreach (var item in list)
                units.Items.Add(item);
            modules.Items.Clear();
        }
        private void EditUnit(object sender, MouseButtonEventArgs e)
        {
            if (units.SelectedItem is Unit unit)
            {
                EditElementWindow third = new EditElementWindow(unit);
                if (third.ShowDialog() == true)
                {
                    DrawUnits();
                    storage.Save(notebook);
                }
            }
        }
        private void AddUnit(object sender, RoutedEventArgs e)
        {
            try
            {
                Unit newUnit = new Unit();
                EditElementWindow third = new EditElementWindow(newUnit);
                if (third.ShowDialog() == true)
                {
                    notebook.AddUnit(newUnit);
                    DrawUnits();
                    storage.Save(notebook);
                }
            }
            catch (Exception x)
            {
                MessageBox.Show(x.Message);
            }
        }
        private void RemoveUnit(object sender, RoutedEventArgs e)
        {
            try
            {
                if (units.SelectedItem is Unit unit)
                {
                    notebook.RemoveUnit(unit);
                    DrawUnits();
                    storage.Save(notebook);
                }
            }
            catch (Exception x)
            {
                MessageBox.Show(x.Message);
            }
        }
        private void SelectUnit(object sender, SelectionChangedEventArgs e)
        {
            DrawModules();
        }
        private void DrawModules()
        {
            if (units.SelectedItem is Unit unit)
            {
                var list = unit.ListRoles();
                modules.Items.Clear();
                foreach (Role m in list)
                    modules.Items.Add(m);
            }
        }
        private void EditModule(object sender, MouseButtonEventArgs e)
        {
            if (modules.SelectedItem is Role r)
            {
                EditElementWindow window = new EditElementWindow(r);
                if (window.ShowDialog() == true)
                    DrawModules();
                    storage.Save(notebook);
            }
        }
        private void AddModule(object sender, RoutedEventArgs e)
        {
            if (units.SelectedItem is Unit unit)
            {
                Role m = new Role();
                EditElementWindow window = new EditElementWindow(m);
                if (window.ShowDialog() == true)
                {
                    unit.AddRole(m);
                    notebook.AddModule(m.Name);// Vérifiera si doublon
                    DrawModules();
                    storage.Save(notebook);
                }
            }
        }
        private void RemoveModule(object sender, RoutedEventArgs e)
        {
            if (modules.SelectedItem is Role r)
            {
                if (units.SelectedItem is Unit u)
                {
                    u.RemoveRole(r);
                    DrawModules();
                    storage.Save(notebook);
                }
            }
        }        
    }
}
