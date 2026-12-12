using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Session03
{
    public class Driver
    {
		private string driverId;

		public  string DriverId
        {
			get { return driverId; }
			set { driverId = !string.IsNullOrWhiteSpace(value)? value :"unknown"; }
		}
		private string fullName;

		public string FullName
        {
			get { return fullName; }
			set { fullName = !string.IsNullOrWhiteSpace(value) ? value : "unknown";  }
		}

		private string phoneNumber;

		public string PhoneNumber
        {
			get { return phoneNumber; }
			set { phoneNumber = !string.IsNullOrWhiteSpace(value) ? value : "unknown"; }
		}

		public Driver(string driverId,string fullName, string phoneNumber)
		{
			this.DriverId = driverId;
			this.FullName= fullName;
			this.phoneNumber= phoneNumber;
		}

	}
}
