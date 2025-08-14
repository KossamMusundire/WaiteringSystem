using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WaiteringSystem.Business
{
    public class HeadWaiter:Role
    {
        private decimal salary;

        public decimal Salary
        {
            get { return salary; }
            set {  salary = value; }
        }

        
        public HeadWaiter():base()
        {
            getRoleValue = RoleType.HeadWaiter;
            description = "HeadWaiter";
            salary = 0; 
        }

        public override decimal Payment()
        {
            return Salary;
        }
    }
}
