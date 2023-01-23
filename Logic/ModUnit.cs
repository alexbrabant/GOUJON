using System.Runtime.Serialization;

namespace Logic
{
    [DataContract]
    public class ModUnit : EducationalElement
    {
        [DataMember] private Unit unit;
        [DataMember] private Module module;
        public Unit Unit { get => unit; set => unit = value; }
        public Module Module { get => module; set => module = value; }        
    }
}
