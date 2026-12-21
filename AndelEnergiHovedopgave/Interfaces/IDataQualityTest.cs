using AndelEnergiHovedopgave.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace AndelEnergiHovedopgave.Interfaces
{
    public interface IDataQualityTest
    {
        public bool DataFreshness();
        public void DataExpiration();
        public void NullValues();
        public void Outlier();
        public void Validity();
    }
}
