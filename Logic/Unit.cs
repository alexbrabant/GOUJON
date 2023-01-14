using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Logic
{
    public class Unit : EducationalElement
    {
        private List<Role> roles = new List<Role>();
        public Role[] ListRoles()
        {
            return roles.ToArray();
        }
        public void AddRole(Role r)
        {
            roles.Add(r);
        }
        public void RemoveRole(Role r)
        {
            roles.Remove(r);
        }        
        public AvgScore[] ComputeAverages(IEnumerable<Exam> exams)
        {
            List<AvgScore> avgScores = new List<AvgScore>();
            foreach (Role r in roles)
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
