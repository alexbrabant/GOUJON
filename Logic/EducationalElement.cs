using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Logic
{
    public class EducationalElement
    {
        private string name;
        public string Name
        {
            get => name;
            set
            {
                if (value == null || value == "") throw new Exception("The name must not be empty");
                name = value;
            }
        }
        public override string ToString()
        {
            return name;
        }
    }
}
