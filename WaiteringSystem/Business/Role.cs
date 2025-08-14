using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WaiteringSystem.Business
{
    public class Role:Employee
    {
       

   
        public enum RoleType
        {     noRole=0,
            HeadWaiter=1,
            Waiter=2,
            Runner=3,
        }
        protected RoleType roleVal;
        protected string description;

        public RoleType getRoleValue
        {
            get { return roleVal;}
            set { roleVal = value;}
        }


        public Role()
        {

        roleVal =RoleType.noRole;
            description = "No role";

        }

        public virtual decimal Payment()
        {
            return 0;
        }
        public virtual decimal Payment(decimal amount)
        {
            return 0;
        }
    }
}
