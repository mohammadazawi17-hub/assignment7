using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_7
{
    public class Permission
    {
        public static int nextId = 1000;
        private string _Name;
        public int Id { get; private set; }
        public string Name
        {
            get
            {
                return _Name;
            }
            set
            {
                if (string.IsNullOrEmpty(value))
                    throw new Exception("invalid name");
                else
                    _Name = value;
            }
        }
        public bool IsHold { get; private set; } = false;

        public Permission()
        {
            Id = nextId++;
        }
        public string ShowInfo()
        {
            return $"Id:{Id} | Name:{Name} | Is Hold:{IsHold}";
        }

        public void HoldPermission()
        {
            IsHold = true;
        }
    }
}
