using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Constructor_and_Destructor
{
    class clsCarlos{ 
        
        public int ID { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }
        //pramter-less constructor
        public clsCarlos() {
            ID = 1;
            Name = "Carlos Costa";
            Age = 27;
        }
    }
    //prameterized constructor
    class clsPerson
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }

        public clsPerson(int ID, string Name, int Age)
        {
            this.ID = ID;
            this.Name = Name;
            this.Age = Age;

        }
    }
    //default constructor
    //C# will automatically create a default
    //constructor with an empty code and no parameters
    class clsEmployee
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }

       
    }
    //private constructor
    //its perpous is to prevent the user from creating an object from the class
    //the are tow ways to get that outcome: 
    //first: define the class as a static class
    //second: create a private constructor.
    static class clsDate { 
        
        public static int DayNumber {
            get
            {
                return DateTime.Today.Day;
            }
        }
        public static string DayName
        {

            get
            {
                return DateTime.Today.DayOfWeek.ToString();
            }
        }
    }
    //multiple constructors
    class clsStudent
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }

        public clsStudent() {
            this.ID = 0;
            this.Name = "Empty";
            this.Age = 0;
        }
        public clsStudent(int ID, string Name, int Age)
        {
            this.ID = ID;
            this.Name = Name;
            this.Age = Age;

        }
        public static string State {
            get;
            set;
        }
        //static constructor get called only one time in the program life cycle
        static clsStudent() {

            State = "new commer";
        }
    }
    //distructor
    class clsCar {
        clsCar() {
            Console.WriteLine("Wellcome in the car");
        }
        ~clsCar() {
            Console.WriteLine("Good by");
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            clsCarlos Person = new clsCarlos(); 
            Console.WriteLine("ID: {0}", Person.ID);
            Console.WriteLine("Name: {0}", Person.Name);
            Console.WriteLine("Age: {0}", Person.Age);

            Console.WriteLine();

            clsPerson Person1 = new clsPerson(1, "Ricardo", 47);
            Console.WriteLine("ID: {0}", Person1.ID);
            Console.WriteLine("Name: {0}", Person1.Name);
            Console.WriteLine("Age: {0}", Person1.Age);

            Console.WriteLine();

            Console.WriteLine(clsDate.DayName +" "+ clsDate.DayNumber.ToString());

            Console.WriteLine();

            clsStudent Student1 = new clsStudent();
            clsStudent Student2 = new clsStudent(10, "Lua", 10);

            Console.WriteLine("ID: {0}",  Student1.ID);
            Console.WriteLine("Name: {0}",Student1.Name);
            Console.WriteLine("Age: {0}", Student1.Age);

            Console.WriteLine();


            Console.WriteLine("ID: {0}",   Student2.ID);
            Console.WriteLine("Name: {0}", Student2.Name);
            Console.WriteLine("Age: {0}",  Student2.Age);





            Console.ReadKey();  

        }
    }
}
