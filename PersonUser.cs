using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_7
{
    public enum Status
    {
        Married,
        Single
    }
    public class PersonUser : User
    {
        public DateTime BirthDate { get; set; }
        public int Age { get {
            return DateTime.Now.Year - BirthDate.Year;
            }  }
        public Status Status { get; set; }

        public override string ShowInfo()
        {
            return $"Id:{Id} | Name:{Name} | Phone Number:{PhoneNumber} | Email:{Email} | Birthdate:{BirthDate.ToString("dd-MM-yyyy")} | Age:{Age} | Status:{Status}";
        }
    }
}
