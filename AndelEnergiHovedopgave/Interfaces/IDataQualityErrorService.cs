using AndelEnergiHovedopgave.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace AndelEnergiHovedopgave.Interfaces
{
    public interface IDataQualityErrorService
    {
        public void Delete(int id);
        public List<DataQualityError> GetAll();
        public List<DataQualityError> GetByDate(DateTime date);
        public DataQualityError GetById(int id);
        public List<DataQualityError> GetByType(string type);
        public int GetTypeOfSeverityCount(int severityType);
        public DataQualityError Insert(DataQualityError error);
    }
}
