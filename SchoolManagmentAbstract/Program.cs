using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolManagmentAbstract
{
    
    abstract class Person
    {
        protected string name;
        protected int age;
        public Person(string Name, int Age)
        {
            name = Name;
            age = Age;

        }
        public abstract void roll();
        public void PersonDetails()
        {
            Console.WriteLine("Person name is " + name);
            Console.WriteLine("Person age is " + age);
        }

    }
    class Student : Person
    {
        int RollNo;
        public Student(string name,int age ,int r):base(name,age)
        {
            RollNo = r;
        }
        
        
        public void callStudy()
        {
            Console.WriteLine("Student rollno is "+RollNo);
        }
        public override void roll()
        {
            Console.WriteLine("Person roll is Student");
            
        }
    }
    class Teacher:Person
    {
        public string subject;
        public Teacher(string name, int age, string s) : base(name, age)
        {
            subject = s;
        }
        public void teacherRoll()
        {
            Console.WriteLine("Given subject is "+subject);
        }
        public override void roll()
        {
            Console.WriteLine("Teacher");
        }
        

    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Person obj = new Student("vaani",21,1);
            obj.PersonDetails();
           
            ((Student)obj).callStudy();
            obj.roll();
            obj = new Teacher("Harsha",28,"English");
            obj.PersonDetails();
            ((Teacher)obj).teacherRoll();
            obj.roll();


        }
    }
}
