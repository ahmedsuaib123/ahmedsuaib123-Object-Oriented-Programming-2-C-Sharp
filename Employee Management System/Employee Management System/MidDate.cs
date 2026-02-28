using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_Management_System
{
    internal class MidDate
    {
        private int _dd;
        private int _mm;
        private int _yyyy;

        public MidDate(int _dd,int _mm,int _yyyy)
        {
            this._dd = _dd;
            this._mm = _mm;
            this._yyyy = _yyyy;
        }

        public int Dd
        {
            get { return this._dd; }
            set { this._dd = value; }
        }

        public int Mm
        {
            get { return this._mm; }
            set { this._mm = value; }
        }

        public int Yyyy
        {
            get { return this._yyyy; }
            set { this._yyyy = value; }
        }

        public override string ToString()
        {
            return "{Dd},{Mm},{Yyyy}";
        }


    }
}
