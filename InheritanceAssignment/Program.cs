using System.Runtime.ConstrainedExecution;
using System.Xml.Linq;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace InheritanceAssignment
{
    internal class Program
    {
       public static void Main()
        {
            Console.WriteLine("Calling Manager:");
            Manager obj= new Manager("Rohit",11000.00M,90,"Developer");
            Console.WriteLine("Name:"+(obj.Name));
            Console.WriteLine("Basic Salary:"+(obj.Basic));
            Console.WriteLine("Department No:"+(obj.DeptNo));
            Console.WriteLine("Employee No:"+(obj.EmpNo));
            Console.WriteLine("Designation:"+(obj.Designation));
            Console.WriteLine($"Net Salary: {obj.CalcNetSalary()}");

            Console.WriteLine("========================");
            Console.WriteLine("Calling General Manager:");
            GeneralManager gobj = new GeneralManager("Salaman", 14000.00M, 40, "Consultant");
            Console.WriteLine("Name:" + (gobj.Name));
            Console.WriteLine("Basic Salary:" + (gobj.Basic));
            Console.WriteLine("Department No:" + (gobj.DeptNo));
            Console.WriteLine("Employee No:" + (gobj.EmpNo));
            Console.WriteLine("Designation:" + (gobj.Designation));
            Console.WriteLine($"Net Salary: {gobj.CalcNetSalary()}");


        }
    }
    public interface Function1
    {
        void insert();
        void update();
        void delete();      
    }
    public abstract class Employee : Function1
    {
        private string name;
        public string Name
        {
            set
            {
                if (value != null)
                    name = value;
                else
                    Console.WriteLine("Invalid Name");
            }
            get
            {
                return name;
            }
        }
        private int empNo;

        private static int lastEmpNo = 0;
        public int EmpNo
        {
         
            get
            {
                return lastEmpNo;
            }
        }

        private short deptNo;
        public short DeptNo
        {
            set
            {
                if (value != 0)
                    deptNo = value;
                else
                    Console.WriteLine("Invalid Department No");
            }
            get
            {
                return deptNo;
            }
        }
        private decimal basic;
        public decimal Basic
        {
            set
            {
                if (value >= 10000 && value <= 20000)
                    basic = value;
                else
                    Console.WriteLine("Invalid Salary");
            }
            get
            {
                return basic;
            }
        }

        public Employee(string Name, decimal Basic, short DeptNo)
        {
            lastEmpNo++;
            empNo = lastEmpNo;
            this.Name = Name;
            this.Basic = Basic;
            this.DeptNo = DeptNo;
        }
        public abstract decimal CalcNetSalary();

        void Function1.delete()
        {
            Console.WriteLine("Delete...");
        }
        void Function1.insert()
        {
            Console.WriteLine("insert...");
        }
        void Function1.update()
        {
            Console.WriteLine("update...");
        }

    }
    public class Manager : Employee, Function1
    {
        private string designation;
        public string Designation
        {
            set
            {
                if (value != null)
                    designation = value;
                else
                    Console.WriteLine("Invalid Designation");
            }
            get
            {
                return designation;
            }
        }
        public Manager(string Name, decimal Basic, short DeptNo, string Designation) : base(Name, Basic, DeptNo)
        {
           this.Designation = Designation;
        }

        void Function1.delete()
        {
            Console.WriteLine("Delete...");
        }
        
        void Function1.insert()
        {
            Console.WriteLine("insert...");
        }
        void Function1.update()
        {
            Console.WriteLine("update...");
        }

        public override decimal CalcNetSalary()
        {
            return Basic + Basic * 0.30M;
        }
    }
    public class GeneralManager : Manager, Function1
        {
        public GeneralManager(string name, decimal basic, short deptNo, string designation) : base(name, basic, deptNo, designation)
        {
            Designation = designation;
        }

        public string perks
        {
           get;
        }
        void Function1.delete()
        {
            Console.WriteLine("Delete...");
        }

        void Function1.insert()
        {
            Console.WriteLine("insert...");
        }
        void Function1.update()
        {
            Console.WriteLine("update...");
        }
    }
    public class CEO : Employee, Function1
    {
        
        public CEO(string name, decimal basic, short deptNo) : base(name, basic, deptNo)
        {
            
        }

        public sealed override decimal CalcNetSalary()
        {
            return Basic + Basic * 0.50M;
        }

        void Function1.delete()
        {
            Console.WriteLine("Delete...");
        }

        void Function1.insert()
        {
            Console.WriteLine("insert...");
        }
        void Function1.update()
        {
            Console.WriteLine("update...");
        }
    }
}


    


  
