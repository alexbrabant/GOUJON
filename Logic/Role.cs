using System;
using System.Xml.Linq;

namespace Logic
{
    public class Role : EducationalElement
    {
        private Unit unit;
        private Module module;
        public Unit Unit { get => unit; set => unit = value; }
        public Module Module { get => module; set => module = value; }        
    }
}
