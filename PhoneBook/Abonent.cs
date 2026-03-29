using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PhoneBook
{
    [Serializable]
    public class Abonent
    {
        public string Name { get; set; }
        public string PhoneNumber { get; set; }

        public Abonent(string name, string phone)
        {
            Name = name;
            PhoneNumber = phone;
        }

        public override string ToString()
        {
            return $"{Name} : {PhoneNumber}";
        }
    }
}
