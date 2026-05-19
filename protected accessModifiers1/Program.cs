using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace protected_accessModifiers1
{
    class MyClass
    {
        public static int CollegeID;
        internal string Collegename;
        protected int sid;
        private int stdMarks;
        public MyClass(int collegeid,string collegename,int Sid, int stdmarks)
        {
            CollegeID = collegeid;
            Collegename = collegename;
            sid = Sid;
            stdMarks = stdmarks;
        }
      
    }
    class NewClass : MyClass
    {
        public NewClass(int collegeid,string collegename,int Sid,int stdmarks):base(collegeid,collegename,Sid,stdmarks)
        {
            Console.WriteLine("College id :" + collegeid);
            Console.WriteLine("Collegename :" + collegename);
            Console.WriteLine("student id :"+sid);
            Console.WriteLine("student marks :"+stdmarks);
        }
        
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            NewClass nc = new NewClass(111, "srirama", 12, 600);
            Console.WriteLine("college name :"+nc.Collegename);
            string collegename=nc.Collegename;   
        }
    }
}
