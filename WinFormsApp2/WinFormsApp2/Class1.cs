using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinFormsApp2
{
    public class Student : Person
    {

        public StudentGrade Grade { get; set; }      
        public Department Dept { get; set; }        

        public Student(string id, string name, int age, string phone,
                     StudentGrade grade, Department dept)
            : base(id, name, age, phone)  
        {
            Grade = grade;
            Dept = dept;
        }

        public override string GetInfo()
        {
            return base.GetInfo() + $" | Grade: {Grade} | Dept: {Dept}";
        }


        public string ToFileString()
        {
            return $"{ID}|{Name}|{Age}|{Phone}|{Grade}|{Dept}";
        }

        public static Student FromFileString(string line)
        {
            string[] parts = line.Split('|');
            return new Student(
                parts[0],                                           
                parts[1],                                           
                int.Parse(parts[2]),
                parts[3],
                (StudentGrade)Enum.Parse(typeof(StudentGrade), parts[4]),  
                (Department)Enum.Parse(typeof(Department), parts[5]));     
            
        }
    }
}

