using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sports_Club_Management_System
{
    internal class Address
    {
        private int _houseNo;
        private int _roadNo;
        private string _area;
        private string _district;

        public Address()
        {

        }

        public Address(int _houseNo,int _roadNo,string _area,string _district)
        {
            this._houseNo = _houseNo;
            this._roadNo = _roadNo;
            this._area = _area;
            this._district = _district;
        }

        public int HouseNo
        {
            get
            {
                return this._houseNo;
            }

            set
            {
                this._houseNo= value;
            }
        }

        public int RoadNo
        {
            get
            {
                return this._roadNo;
            }

            set
            {
                this._roadNo= value;
            }
        }

        public string Area
        {
            get
            {
                return this._area;
            }

            set
            {
                this._area= value; 
            }
        }

        public string District
        {
            get
            {
                return this._district;
            }

            set
            {
                this._district= value;
            }
        }

        public override string ToString()
        {
            return HouseNo + ", " + RoadNo + ", " + Area + ", " + District;
        }


    }
}
