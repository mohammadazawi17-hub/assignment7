using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_7
{
    public abstract class User
    {
        private static int nextId = 1000;
        private string _Name;
        private string _PhoneNumber;
        private string _Email;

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

        public string PhoneNumber
        {
            get { return _PhoneNumber; }
            set
            {
                if (value.Length == 10)
                    _PhoneNumber = value;
                else
                    throw new Exception("invalid phone number");
            }
        }

        public string Email
        {
            get { return _Email; }
            set
            {
                if (value.Contains('@') && value.Contains('.'))
                    _Email = value;
                else
                    throw new Exception("invalid email");
            }
        }

        public List<Permission> Permissions;

        public User()
        {
            Permissions = new List<Permission>();
            Id = nextId++;
        }

        public void AddPermission(Permission permission)
        {
            Permissions.Add(permission);
        }

        public void AddPermission(List<Permission> permissions)
        {
            Permissions.AddRange(permissions);
        }
        public void RemovePermission(int id)
        {
            Permissions.RemoveAll(x => x.Id  == id);
        }
        public abstract string ShowInfo();

        public List<Permission> Search(string name, bool? hold)
        {
            return Permissions.Where(x => (string.IsNullOrEmpty(name) || x.Name.Trim().ToLower().Contains(name.Trim().ToLower())) &&
            (!hold.HasValue || x.IsHold == hold)).ToList();
        }

        public void HoldPermission(int id)
        {
            Permissions.First(x => x.Id == id).HoldPermission();
        }
    }
}