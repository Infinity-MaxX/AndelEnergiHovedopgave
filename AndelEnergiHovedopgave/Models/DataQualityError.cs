using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text;

namespace AndelEnergiHovedopgave.Models
{
    public class DataQualityError
    {
        #region Properties
        [NotNull]
        public int Id { get; set; }
        [NotNull]
        public DateTime RegistrationDate { get; set; }
        public int? CustomerEventId { get; set; }
        [NotNull]
        public int SeverityId { get; set; }
        [NotNull]
        public string ErrorType { get; set; }
        #endregion

        #region Constructor
        // default constructor
        public DataQualityError() { }

        // parameterized constructor
        public DataQualityError(DateTime registrationDate)
        {
            RegistrationDate = registrationDate;
        }

        public DataQualityError(DateTime registrationDate, int severityId)
        {
            RegistrationDate = registrationDate;
            SeverityId = severityId;
        }

        public DataQualityError(DateTime registrationDate, int? customerEventId, int severityId)
        {
            RegistrationDate = registrationDate;
            CustomerEventId = customerEventId;
            SeverityId = severityId;
        }
        public DataQualityError(DateTime registrationDate, int severityId, string errorType)
        {
            RegistrationDate = registrationDate;
            SeverityId = severityId;
            ErrorType = errorType;
        }

        public DataQualityError(DateTime registrationDate, int? customerEventId, int severityId, string errorType)
        {
            RegistrationDate = registrationDate;
            CustomerEventId = customerEventId;
            SeverityId = severityId;
            ErrorType = errorType;
        }

        public DataQualityError(int id, DateTime registrationDate, int? customerEventId, int severityId, string errorType)
        {
            Id = id;
            RegistrationDate = registrationDate;
            CustomerEventId = customerEventId;
            SeverityId = severityId;
            ErrorType = errorType;
        }
        #endregion

        #region Methods
        public override string ToString()
        {
            return $"ID: {Id}. Registration Date: {RegistrationDate}. CustomerEvent: {CustomerEventId}. Severity: {SeverityId}. Error Type: {ErrorType}.";
        }
        #endregion
    }
}
