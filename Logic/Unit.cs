using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Logic
{
    [DataContract]
    public class Unit : EducationalElement
    {
        [DataMember] private List<ModUnit> modUnits = new List<ModUnit>();
        private IEnumerable<ModUnit> modUnit;

        public ModUnit[] ListModUnits()
        {
            return modUnits.ToArray();
        }
        public void AddModUnit(ModUnit r)
        {
            modUnits.Add(r);
        }
        public void RemoveModUnit(ModUnit r)
        {
            modUnits.Remove(r);
        }        
        public AvgScore[] ComputeAverages(IEnumerable<Exam> exams)
        {
            List<AvgScore> avgScores = new List<AvgScore>();
            foreach (ModUnit r in modUnit)
            {
                Module m = new Module();
                m.Name = r.Name;
                m.Coef = r.Coef;
                AvgScore avg = m.ComputeAverage(exams);
                if (avg != null)
                {
                    avgScores.Add(avg);
                }
            }
            return avgScores.ToArray();
        }
    }
}
