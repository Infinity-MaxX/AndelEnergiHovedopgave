using AndelEnergiHovedopgave.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace AndelEnergiHovedopgave.Interfaces
{
    public interface IDataQualityTest
    {
        public DataQualityError DataFreshness(List<CustomerEvent> customerEvents);
        public DataQualityError NullValues(List<CustomerEvent> customerEvents);
        public DataQualityError Outlier(List<CustomerEvent> customerEvents);
        public DataQualityError Validity(List<CustomerEvent> customerEvents);
    }
}
