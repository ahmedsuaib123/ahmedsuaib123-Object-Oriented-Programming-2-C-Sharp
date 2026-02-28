using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Property
{
    internal class Person
    {
        private int _id;
        private string _name;
        private string _schoolName;
        private string _teacherName;

        public Person() { }

        public Person(int _id,string _name)
        {
            this._id = _id;
            this._name = _name;

        }

        // get-set Accessor
        public int Id
        {
            get {
                return this._id;
            }

            set {
               this._id = value;
            }
        }

        public string Name
        {
            get
            {
                if (string.IsNullOrEmpty(_name))
                {
                    return "There is no name";
                }
                else 
                {
                    return this._name;
                }
                    
            }

            set
            {
                this._name = value;
            }
        }

        // set Accessor
        public string SchoolName
        {
            private get
            {
                return this._schoolName;
            }

            set
            {
                this._schoolName = value;
            }
        }

        // get Accessor
        public string TeacherName
        {
            get
            {
                return this._teacherName;
            }

            private set
            {
                this._teacherName = value;
            }
        }

        // Auto Implemented Property 
        public double Cgpa
        {
            get; set;
        }

        // Auto-Property Initializer
        public int Grade
        {
            get;
        } = 7;
    }
}
