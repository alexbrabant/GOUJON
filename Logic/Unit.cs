using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Logic
{
    [DataContract]
    public class Unit : EducationalElement
    {
        [DataMember] private List<ModUnit> modUnit = new List<ModUnit>();
        public ModUnit[] ListModUnits()
        {
            return modUnit.ToArray();
        }
        public void AddModUnit(ModUnit r)
        {
            modUnit.Add(r);
        }
        public void RemoveModUnit(ModUnit r)
        {
            modUnit.Remove(r);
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
