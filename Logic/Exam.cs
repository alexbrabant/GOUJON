using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Logic
{
    public class Exam
    {
        private string teacher;
        private DateTime dateExam = DateTime.Now;
        private float coef = 1;
        private bool isAbsent = true;
        private float score = 0;
        private Module module;

        public string Teacher { get => teacher; set => teacher = value; }
        public DateTime DateExam { get => dateExam; set => dateExam = value; }
        public float Coef
        {
            get => coef;
            set
            {
                if (value <= 0) throw new Exception("Coef must be >0");
                coef = value;
            }
        }

        public bool IsAbsent
        {
            get => isAbsent;
            set
            {
                isAbsent = value;
                if (value)
                    Score = 0;
            }
        }

        public float Score
        {
            get => score;
            set
            {
                if (value < 0 || value > 20) throw new Exception("Invalid score : must be between 0 and 20");
                score = value;
            }
        }

        public Module Module
        {
            get => module;
            set
            {
                if (value == null) throw new Exception("Module must be set");
                module = value;
            }
        }

        public override bool Equals(object obj)
        {
            return obj is Exam exam &&
                   teacher == exam.teacher &&
                   dateExam.ToShortDateString().Equals(exam.dateExam.ToShortDateString()) &&
                   coef == exam.coef &&
                   isAbsent == exam.isAbsent &&
                   score == exam.score &&
                   module.Equals(exam.Module);
        }

    }
}
