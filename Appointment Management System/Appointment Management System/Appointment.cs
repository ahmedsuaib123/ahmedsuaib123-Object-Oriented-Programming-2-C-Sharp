using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Appointment_Management_System
{
    internal class Appointment
    {
        readonly string NRIC;
        string name;
        double fees;
        Date visit;
        Date nextVisit;

        public Appointment(string NRIC, string name, double fees, Date visit, Date nextVisit)
        {
            //this.NRIC = NRIC;
            this.name = name;
            this.fees = fees;
            this.visit = visit;
            this.nextVisit = nextVisit;
        }

        

        public Appointment(string NRIC)
        {
            this.NRIC = NRIC;
        }

        public string getNRIC
        {
            get { return this.NRIC; }
        }

        public string getName
        {
            get { return this.name; }
            set { this.name = value; }
        }

        public double getFees
        {
            get { return this.fees; }
            set { this.fees = value; }
        }

        public Date getVisit
        {
            get { return this.visit; }
            set { this.visit = value; }
        }

        public Date getNextVisit
        {
            get { return this.nextVisit; }
            set { this.nextVisit = value; }
        }

        public void setAppt(string NRIC,string name,double fees,Date visit,Date nextVisit)
        {
            this.NRIC = NRIC;
            this.name = name;
            this.fees = fees;
            this.visit = visit;
            this.nextVisit = nextVisit;
        }

        public void displayAppt()
        {
            Console.WriteLine("Patient ID      : "+getNRIC);
            Console.WriteLine("Name            : "+getName);
            Console.WriteLine("FEES            : "+getFees);
            Console.WriteLine("Date of Visit   : "+getVisit);
            if (nextVisit==0) {
                Console.WriteLine("Date Next Visit : " + getNextVisit);
            }
        }
    }
}
