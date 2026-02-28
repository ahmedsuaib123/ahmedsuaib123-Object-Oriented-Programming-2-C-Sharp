using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Appointment_Management_System
{
    internal class Date
    {
        int dd;
        int mm;
        int yy;

        public Date()
        {
            dd = 01;
            mm = 01;
            yy = 2017;
        }

        public Date(int dd, int mm, int yy)
        {
            this.dd = dd;
            this.mm = mm;
            this.yy = yy;
        }

        public int getDD
        {
            get { 
                return this.dd;
            }
            set { 
                this.dd = value;
            }
        }

        public int getMM
        {
            get
            {
                return this.mm;
            }
            set
            {
                this.mm = value;
            }
        }

        public int getYY
        {
            get
            {
                return this.yy; ;
            }

            set
            {
                this.yy = value;
            }
        }
    }
}
