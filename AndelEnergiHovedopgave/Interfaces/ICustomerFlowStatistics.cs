using System;
using System.Collections.Generic;
using System.Text;

namespace AndelEnergiHovedopgave.Interfaces
{
    public interface ICustomerFlowStatistics
    {
        public Dictionary<DateTime, double> CalculatePercentageForLast12Months(int eventTypeId);

    }
}
