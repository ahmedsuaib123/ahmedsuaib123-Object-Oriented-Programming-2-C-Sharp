using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Lab_Exam
{
    internal class ClubCommittee
    {
        Member[] mem;

        public void AddMember(Member mem)
        {
            Console.WriteLine("ID : " + mem.Id);
            Console.WriteLine("Name : " + mem.Name);
            Console.WriteLine("Address : "+mem.Address);
        }
    }
}
