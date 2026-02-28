using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_Task_Previous_Semester
{
    internal class CarSpeed
    {
        private float _acceleration;
        private string _engine_number;
        private bool _start;

        public CarSpeed()
        {
            _acceleration = 0;
            _engine_number = "";
            _start = false;
        }

        public CarSpeed(float _acceleration, string _engine_number, bool _start)
        {
            this._acceleration = _acceleration;
            this._engine_number = _engine_number;
            this._start = _start;
        }

        public float Acceleration
        {
            get { return this._acceleration; }
            set { this._acceleration = value; }
        }

        public string Engine_number
        {
            get { return this._engine_number; }
            set { this._engine_number = value; }
        }

        public bool Start
        {
            get { return this._start; }
            set { this._start = value; }
        }

        public void Start_Car()
        {
            Console.WriteLine("Car Started Successfully");
        }

        public void Stop_Car()
        {
            Console.WriteLine("Car Stopped Successfully");
        }
    }
}
