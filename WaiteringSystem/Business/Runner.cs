using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WaiteringSystem.Business
{
    public class Runner : Role
    {
        private int numberOfShifts;
        private decimal tips;
        private decimal rate;



        public int NumberOfShifts
        {
            get { return numberOfShifts; }
            set { numberOfShifts = value; }
        }
        public decimal Tips
        {
            get { return tips; }
            set { tips = value; }
        }
        public decimal Rate
        {
            get { return rate; }
            set { rate = value; }
        }

        public Runner() : base()
        {
            getRoleValue = RoleType.Runner;
            description = "Runner";
            numberOfShifts = 0;
            tips = 0;
            rate = 0;
        }

        public Runner(int numberOfShifts, decimal tips, decimal rate) : base()
        {
            getRoleValue = RoleType.Runner;
            description = "Runner";
            this.numberOfShifts = numberOfShifts;
            this.tips = tips;
            this.rate = rate;
        }

        public override decimal Payment()
        {
            return (numberOfShifts * rate) + tips;
        }
        public override decimal Payment(decimal amount)
        {
            return (numberOfShifts * rate) + tips + amount;
        }
    }
}
