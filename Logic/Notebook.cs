using System.Collections.Generic;

namespace Logic
{
    public class Notebook
    {
        private List<Unit> units = new List<Unit>();
        //private List<Exam> exams = new List<Exam>();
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
    }
}
