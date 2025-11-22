using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_7
{
    public class CompanyUser : User
    {
        public string UnifiedNumber { get; set; }
        public DateTime ExpirDate { get; set; }

        public bool IsExpired { get { 
            if (DateTime.Now.Date < ExpirDate.Date)
                    return false;
            else
                    return true;
            } }

        public override string ShowInfo()
        {
            return $"Id:{Id} | Unified Number:{UnifiedNumber} | Name:{Name} | Phone Number:{PhoneNumber} | Email:{Email} | Expired Date:{ExpirDate.ToString("dd-MM-yyyy")} | Is Expired:{IsExpired}";
        }
    }
}
