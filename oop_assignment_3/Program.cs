using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static oop_assignment_3.employees;

namespace oop_assignment_3
{
    #region Test
    //public class person
    //{
    //    public string Moamen { get; set; }
    //    public string Ahmed { get; set; }
    //    public string Mohamed { get; set; }
    //    public void Display()
    //    {
    //        Console.WriteLine("Person Details:");
    //        Console.WriteLine($"Moamen: {Moamen}");
    //        Console.WriteLine($"Ahmed: {Ahmed}");
    //        Console.WriteLine($"Mohamed: {Mohamed}");
    //    }
    //    public person(int x, int y)
    //    {

    //    }
    //    public person(int z) : this(15,60) 
    //    {

    //    }
    //}


    //public class student : person
    //{
    //    public string Name { get; set; }

    //    public student() : base(0, 0) // Assuming default values for x and y
    //    {
    //            // Constructor logic if needed
    //    }

    //}
    #endregion
    public class employees
    {
        #region att
        private int id;
        private string name;
        private int securitylevel;
        private int salary;
        private DateTime hiredate;
        #endregion

        #region Date employees
        public int Id
        {
            get { return id; }
            set { id = value; }
        }
        public string Name
        {
            get { return name; }
            set { name = value; }
        }
        public int SecurityLevel
        {
            get { return securitylevel; }
            set { securitylevel = value; }

        }
        public int Salary
        {
            get { return salary; }
            set { salary = value; }

        }
        public DateTime HireDate
        {
            get { return hiredate; }
            set { hiredate = value; }
        }
        public enum Gender
        {
            Male, Female


        }
        #region 1
        #region 1Enum
        //public enum Department
        //{
        //    guest, Developer, secretary, DBA
        //}
        #endregion
        #region 1override
        //public override string ToString()
        //{
        //    return $"Salary : {salary:c}";
        //}

        #endregion
        #endregion
        #region 3_over_ride_arr
        //public override string ToString()
        //{
        //    return $" Id: {Id},\n Name: {Name}," +
        //        $"\n Security Level: {SecurityLevel}, \n Salary: {Salary:c}," +
        //        $"\n Hire Date: {HireDate=DateTime.Now}";
        //}
        #endregion

    }
    #endregion


    #region 2 hiredate

    //class hiredate : employees 
    //{
    //    public void DisplayDate()
    //    {
    //        Console.WriteLine(HireDate.Date);

    //    }

    //}
    #endregion
    #region 4

    //public class student : employees
    //{
    //    public student() :base()
    //    {
    //        HireDate = DateTime.Now;
    //    }
    //}
    #endregion

    #region 5 library management system
    //public class Book
    //{
    //    public int ISBN { get; set; }
    //    public string Title { get; set; }
    //    public string Author { get; set; }
    //    public override string ToString()
    //    {
    //        return $"ISBN: {ISBN}, Title: {Title}, Author: {Author}";
    //    }

    //}
    //public class EBook : Book {
    //    public int FileSize { get; set; }
    //    public override string ToString()
    //    {
    //        return $"FileSize:{FileSize},ISBN: {ISBN}, Title: {Title}, Author: {Author}";
    //    }

    //}
    //public class PrintedBook : Book { public int PageCount { get; set; }
    //    public override string ToString()
    //    {
    //        return $"PageCount:{PageCount},ISBN: {ISBN}, Title: {Title}";
    //    }
    //}

    #endregion
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Test
            //student student = new student();
            //student.Moamen = "Moamen";
            //student.Display();
            #endregion
            #region 1
            // employees employee = new employees();
            //Console.WriteLine(employee);
            #endregion
            #region 2
            //hiredate Date = new hiredate();
            //Date.DisplayDate();
            #endregion
            #region 3
            //employees[] employee = new employees[3];
            //employee[0] = new employees 
            //{Id=1,Name="Moamen Osama",
            //    Salary=12000,SecurityLevel=5,
            //    HireDate  =  DateTime.Now,

            //};
            //Console.WriteLine(employee[0]);

            #endregion
            #region 4   
            //student s=new student();
            //Console.WriteLine(s.HireDate);
            #endregion
            #region 5
            //EBook eBook = new EBook
            //{
            //    ISBN = 123456,
            //    Title = "C# Programming",
            //    Author = "Moamen Osama10",
            //    FileSize = 5 
            //};
            //PrintedBook printedBook = new PrintedBook
            //{
            //    ISBN = 789012,
            //    Title = "Learning OOP",
            //    #endregion

            //};
            //Book book = new Book
            //{
            //    ISBN = 345678,
            //    Title = "Introduction to Algorithms",
            //    Author = "Moamen Osama"
            //};
            //Console.WriteLine(book+"\n\n"+ eBook + "\n\n"+ printedBook);
            #endregion
        }
    }
}