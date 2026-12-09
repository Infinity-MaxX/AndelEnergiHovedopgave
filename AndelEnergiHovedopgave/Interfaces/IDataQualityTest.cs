using AndelEnergiHovedopgave.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace AndelEnergiHovedopgave.Interfaces
{
    public interface IDataQualityTest
    {
        public bool DataFreshness();
        public void NullValues();
        //public void Outlier();
        public void Validity();

        public DataQualityError DataFreshness(List<CustomerEvent> customerEvents);
        //public DataQualityError NullValues(List<CustomerEvent> customerEvents);
        public List<DataQualityError> NullValues(List<CustomerEvent> customerEvents);
        public List<DataQualityError> Outlier(List<CustomerEvent> customerEvents);
        public List<DataQualityError> Validity(List<CustomerEvent> customerEvents);
    }
}
