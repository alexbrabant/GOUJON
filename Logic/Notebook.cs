using System;
using System.Collections.Generic;

namespace Logic
{
    public class Notebook
    {
        private List<Unit> units = new List<Unit>();
        private List<Module> modules = new List<Module>();
        private List<Exam> exams = new List<Exam>();
        public Unit[] ListUnits()
        {
            return units.ToArray();
        }
        public void AddUnit(Unit unit)
        {
            units.Add(unit);
        }
        public void RemoveUnit(Unit unit)
        {
            units.Remove(unit);
        }
        public Module[] ListModules()
        {
            return modules.ToArray();
        }
        public void AddModule(string name)
        {
            // teste si le module n'existe pas encore
            if (modules.Find((m) => { return m.Name == name; }) == null)
            {
                Module module = new Module();
                module.Name = name;
                modules.Add(module);
            }
                //throw new Exception("A module with this name already exists");
        }
        
        public Exam[] ListExams()
        {
            return exams.ToArray();
        }
        public void AddExam(Exam exam) => exams.Add(exam);
    }
}
