using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day02_Solution
{
    internal struct Person
    {
		#region Attributes
		string name;
		private int age;

        #endregion

        #region Properites
        public string Name
		{
			get { return name; }
			set { name = value; }
		}

		public int Age

		{
			get { return age; }
			set { age = value; }
		}
		#endregion

		#region Constructors
		public Person(string name, int age)
		{
			this.name = name;
			this.age = age;
		}
		#endregion

		#region Getters & Setters
		public string GetName() => name;
		public void SetName(string name) => this.name = name;

		public int GetAge()
		{
			return age;
		}

		public void SetAge(int age)
		{
			this.age = age;
		}

        #endregion

        public override string ToString()
        {
			return $"Name is: {name}, Age is {Age}";
        }



    }
}
