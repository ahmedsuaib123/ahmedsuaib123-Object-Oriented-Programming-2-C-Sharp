using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_Exam
{
    internal class Address
    {
        private int _houseNO;
        private int _roadNo;
        private string _area;
        private string _district;

        public Address()
        {
            _houseNO = 0;
            _roadNo = 0;
            _area = null;
            _district = null;
        }

        public Address(int _houseN0,int _roadNo,string _area,string _district)
        {
            this._houseNO = _houseN0;
            this._roadNo = _roadNo;
            this._area = _area;
            this._district = _district;
        }

        public int HouseNO
        {
            get
            {
                return this._houseNO;
            }

            set
            {
                this._houseNO= value;
            }
        }

        private int RoadNo
        {
            get
            {
                return this._roadNo;
            }

            set
            {
                this.RoadNo= value;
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
                this._district = value;
            }
        }

        public override string ToString()
        {
            return HouseNO+", "+RoadNo+", "+Area+", "+District;
        }
    }
}
