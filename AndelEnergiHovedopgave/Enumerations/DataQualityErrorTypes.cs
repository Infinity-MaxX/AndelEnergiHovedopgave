using System;
using System.Collections.Generic;
using System.Text;

namespace AndelEnergiHovedopgave.Enumerations
{
    public class DataQualityErrorTypes
    {
        public enum ErrorTypes
        {
            AccuracyError,
            ConsistencyError,
            DataFreshnessError,
            CompletenessError,
            UniquenessError,
            ValidityError
        }
        public enum SeverityTypes
        {
            High = 1,
            Medium = 2,
            Low = 3
        }
    }
}
