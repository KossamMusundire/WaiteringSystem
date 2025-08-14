using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WaiteringSystem.Business
{
    public class Employee:Person
    {
        private string employeeid;
        private Role role;


        public string EmployeeID
        {
            get { return employeeid; }
            set { employeeid = value; }
        }
        
        public  Role Role
        {
            get { return role; }
            set { role = value; }
        }

        public Employee(Role.RoleType roleValue)
        {
            switch (roleValue)
            {
                case Role.RoleType.noRole:
                    role = new Role();
                break;
              case Role.RoleType.HeadWaiter:
                role = new HeadWaiter();
                break;
              case Role.RoleType.Waiter:
                role = new Waiter();
                break;
              case Role.RoleType.Runner:
                role = new Runner();
                break;
              default:
                throw new ArgumentException("Invalid role type");   


            }
        }
    }
}
