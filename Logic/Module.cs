using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Logic
{
    public class Module : EducationalElement
    {
        public override string ToString()
        {
            return Name;
        }
        public AvgScore ComputeAverage(IEnumerable<Exam> exams)
        {
            AvgScore avg = null;
            float score = 0;
            float coefs = 0;
            foreach (Exam e in exams)
            {
                if (e.Module.Name == this.Name)
                {
                    score += e.Score * e.Coef;
                    coefs += e.Coef;
                }
            }
            if (coefs != 0)
            {
                float average = score / coefs;
                avg = new AvgScore(average, this);
            }
            return avg;
        }
    }
}
