using System;
using System.Runtime.Serialization;

namespace Logic
{
    [DataContract]
    public abstract class EducationalElement
    {
        [DataMember] private string name;
        [DataMember] private float coef = 0;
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
        public override bool Equals(object obj)
        {
            return obj is EducationalElement element &&
                   name == element.name &&
                   coef == element.coef;
        }
    }
}
