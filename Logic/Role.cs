using System;

namespace Logic
{
    public class Role
    {
        private float coef;
        private Unit unit;
        private Module module;
        public float Coef
        {
            get => coef;
            set
            {
                if (value <= 0) throw new Exception("The coef must not be less or equal to 0");
                coef = value;
            }
        }
    }
}
