using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Logic
{
    public abstract class EducationalElement
    {
        private string name;
        private float coef = 0;
        public string Name
        {
            get => name;
            set
            {
                if (value == null || value == "") throw new Exception("The name must not be empty");
                name = value;
            }
        }
        public float Coef
        {
            get => coef;
            set
            {
                if (value < 0) throw new Exception("The coef must not be less or equal to 0");
                coef = value;
            }
        }
        public override string ToString()
        {
            return Name + " (" + coef.ToString() + ")";
        }
    }
}
