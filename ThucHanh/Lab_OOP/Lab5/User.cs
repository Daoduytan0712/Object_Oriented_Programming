using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab5
{
    internal class User
    {
        public string Name { get; set; }
        public string Pass { get; set; }
        //khoi tao
        public User(string name = "", string pass = "")
        {
            Name = name;
            Pass = pass;
        }   
    }
}
