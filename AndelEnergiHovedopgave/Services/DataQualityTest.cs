using AndelEnergiHovedopgave.Interfaces;
using AndelEnergiHovedopgave.Models;
using System;
using System.Collections.Generic;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace AndelEnergiHovedopgave.Services
{
    /// <summary>
    /// Provides methods for identifying data-quality issues in CustomerEvent
    /// and logs them to the DataQualityError table. Tests are generalised so 
    /// that basic functionality can be expanded upon through inheritance if
    /// DQT is needed for several different classes or business cases.
    /// </summary>
    public class DataQualityTest : IDataQualityTest
    {
        #region Connection string
        private string _connectionString;
        #endregion

        #region Interface Injections
        ICustomerEventService _customerService;
        IDataQualityErrorService _dataErrorService;
        #endregion

        #region Instance Fields
        private CustomerEvent _customerEvent = new CustomerEvent();
        private List<CustomerEvent> _customerEvents = new List<CustomerEvent>();
        private DataQualityError _dataQualityError;
        private List<DataQualityError> _dataQualityErrors = new List<DataQualityError>();
        #endregion

        #region Constructor
        // default constructor
        // used for testing
        public DataQualityTest()
        {
            List<DataQualityError> _dataQualityErrors = new List<DataQualityError>();
            List<CustomerEvent> _customerEvents = new List<CustomerEvent>();
        }
        // constructor with connection string
        public DataQualityTest(string connectionString)
        {
            _connectionString = connectionString
                ?? throw new ArgumentNullException(nameof(connectionString));
            _customerService = new CustomerEventService(_connectionString);
            _dataErrorService = new DataQualityErrorService(_connectionString);
        }
        #endregion

        #region Methods
        // accept month limit
        // will be used for DataFreshness, Outlier (especially), and Validity
        // will need to be used to delete DataQualityErrors that exceed 12
        // months staleness limit
        // EPIPHANY! The "first day of the month" is irrelevant! DateTime is
        // set to 1 for convenience so there is no loss of data in the
        // pipeline! the number of months define the staleness limit!

        // StalenessLimit needs to return a DateTime!
        public virtual DateTime StalenessLimit(int months)
        {
            if (months < 0)
            {
                throw new ArgumentOutOfRangeException("Limit must be positive.");
            }

            DateTime curentDate = DateTime.Today;
            DateTime stalenessLimit = curentDate.AddMonths(-months);
            return stalenessLimit;
        }

        public virtual void PostResult()
        {
            
        }

        /// <summary>
        /// Determines whether at least one customer event is within the configured staleness
        /// limit.
        /// </summary>
        /// <remarks>Adds a data quality error when no fresh event is found.</remarks>
        /// <param name="customerEvents">The customer events to evaluate for freshness.</param>
        /// <returns><see langword="true"/> when at least one event meets the staleness limit; 
        /// otherwise, <see langword="false"/>.</returns>
        public virtual bool DataFreshness(List<CustomerEvent> customerEvents)
        {
            DateTime stalenessLimit = StalenessLimit(1);

            // there exists AT LEAST one fresh entry
            foreach (var customerEvent in customerEvents)
            {
                DateTime latestDate = customerEvent.DateOfEvent;
                if (latestDate >= stalenessLimit) { return true; }
            }

            // this code will only ever run if there is no fresh entry
            _dataQualityError = new DataQualityError(DateTime.Today, 1, $"No new data has been registered since {stalenessLimit}");
            _dataQualityErrors.Add(_dataQualityError);

            return false;

            // DataFreshness: There exists at least ONE fresh entry in the dataset. If none
            // exists, call on DataQualityError to instantiate an object.

            // hvor gammelt må dataen MAX være. Den må max være 1 måned gammel
            // spørgsmålet er: Er dataen PRÆCIS én måned gammel, eller er det okay, hvis det
            // er MERE end én måned gammel?
            // data kan komme ind på forskellige tidspunkter, og kan endda komme sent i
            // månedenisær hvis der er en kampagne igang. så, hvis ny data er registreret d.
            // 17/12, så bliver datoen sat til d. 1/12
            // correction: company works ONLY with months, so the 1st is for convenience

            // don't use DateTime.Today or DateTime.Now. they are not future proof as it
            // will only work once a month. if tests are once a month, then DateTime.Month
            // could work?
        }

        // provide an overload method for DataFreshness. one for testing, one
        // for internal use against the database. the test one will take a
        // parameter, the internal usage will not

        public virtual bool DataFreshness()
        {
            // call on database service
            _customerEvents = _customerService.GetAll();

            DateTime stalenessLimit = StalenessLimit(1);

            // there exists AT LEAST one fresh entry
            foreach (var customerEvent in _customerEvents)
            {
                DateTime latestDate = customerEvent.DateOfEvent;
                if (latestDate >= stalenessLimit) { return true; }
            }

            // this code will only ever run if there is no fresh entry
            _dataQualityError = new DataQualityError(DateTime.Today, 1, $"No new data has been registered since {stalenessLimit}");
            _dataErrorService.Insert(_dataQualityError);

            return false;
        }

        /// <summary>
        /// Completeness test, checks whether there are any null values in the
        /// updated dataset.
        /// </summary>
        /// <param name="customerEvents"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public virtual List<DataQualityError> NullValues(List<CustomerEvent> customerEvents)
        {
            foreach (var customerEvent in customerEvents)
            {
                //if (customerEvent.DateOfEvent is null)
                //{
                //    _dataQualityError = new DataQualityError(DateTime.Today, customerEvent.Id, 1, $"Null value registered in {customerEvent.DateOfEvent}");
                //    _dataQualityErrors.Add(_dataQualityError);
                //}
                //if (customerEvent.CustomerTypeId is null)
                //{
                //    _dataQualityError = new DataQualityError(DateTime.Today, customerEvent.Id, 1, $"Null value registered in {customerEvent.CustomerTypeId}.");
                //    _dataQualityErrors.Add(_dataQualityError);
                //}
                //if (customerEvent.ProductAreaId is null)
                //{
                //    _dataQualityError = new DataQualityError(DateTime.Today, customerEvent.Id, 1, $"Null value registered in {customerEvent.ProductAreaId}.");
                //    _dataQualityErrors.Add(_dataQualityError);
                //}
                if (customerEvent.SalesChannelId is null)
                {
                    _dataQualityError = new DataQualityError(DateTime.Today, customerEvent.Id, 1, $"Null value registered in {customerEvent.SalesChannelId}.");
                    _dataQualityErrors.Add(_dataQualityError);
                }
                //if (customerEvent.EventTypeId is null)
                //{
                //    _dataQualityError = new DataQualityError(DateTime.Today, customerEvent.Id, 1, $"Null value registered in {customerEvent.EventTypeId}.");
                //    _dataQualityErrors.Add(_dataQualityError);
                //}
                //if (customerEvent.EventReasonId is null)
                //{
                //    _dataQualityError = new DataQualityError(DateTime.Today, customerEvent.Id, 1, $"Null value registered in {customerEvent.EventReasonId}.");
                //    _dataQualityErrors.Add(_dataQualityError);
                //}
                //if (customerEvent.Count is null)
                //{
                //    _dataQualityError = new DataQualityError(DateTime.Today, customerEvent.Id, 1, $"Null value registered in {customerEvent.Count}.");
                //    _dataQualityErrors.Add(_dataQualityError);
                //}
                if (customerEvent.OriginalEventType is null)
                {
                    _dataQualityError = new DataQualityError(DateTime.Today, customerEvent.Id, 1, $"Null value registered in {customerEvent.OriginalEventType}.");
                    _dataQualityErrors.Add(_dataQualityError);
                }
                if (customerEvent.OriginalEventReason is null)
                {
                    _dataQualityError = new DataQualityError(DateTime.Today, customerEvent.Id, 1, $"Null value registered in {customerEvent.OriginalEventReason}.");
                    _dataQualityErrors.Add(_dataQualityError);
                }
            }

            return _dataQualityErrors;
        }

        /// <summary>
        /// Accuracy test, checks against outliers by using a statistical model.
        /// </summary>
        /// <param name="customerEvents"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public virtual DataQualityError Outlier(List<CustomerEvent> customerEvents)
        {
            //if (date < DateTime.Today && date > ageLimit) { return error; }
            throw new NotImplementedException();
        }
        
        /// <summary>
        /// Validity tests, checks if updated datasets conform to the system's
        /// standards.
        /// </summary>
        /// <param name="customerEvents"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public virtual DataQualityError Validity(List<CustomerEvent> customerEvents)
        {
            throw new NotImplementedException();
        }
        #endregion

        // Notes: Consistency is important when there are multiple data sources,
        // as it ensures that the data is consistent across all sources. However,
        // since this project only has ONE data source, it becomes UNNECESSARY
        // and IRRELEVANT to implement consistency checks.

        // Notes: Uniqueness is ACCOUNTED FOR through the database itself, using
        // both Primary Key and Unique keys to ensure that no duplicates are
        // allowed. This is a good way to ensure that the data is unique, as it
        // is enforced at the database level. Therefore, NO FURTHER FUNCTIONALITY
        // is needed for Uniqueness.

        // Notes: Accuracy is important to ensure that the data is correct and
        // free from errors. This can be achieved through a STATISTICAL MODEL that
        // checks for outliers and other anomalies in the data. If any errors are
        // found,they should be LOGGED AND REPORTED to the appropriate parties for
        // correction.

        // Notes: Completeness is important to ensure that all required data is
        // present. NULL values would need to be CHECKED FOR IN EACH COLUMN in the
        // database, especially after every update and freshness of the dataset.

        // Notes: Timelessness, or Data Freshness, is especially important for
        // the CustomerEvent table, as it is used to track the customer's energy
        // consumption over time. If the data is not fresh, it can lead to
        // incorrect billing and other issues. Therefore, it is important to
        // ensure that the data is up-to-date and accurate, and functionality
        // needs to be implemented that TRACKS WHEN THE LAST TIME THE DATASET WAS
        // UPDATED. If it is not up-to-date, then the system should SEND AN ERROR
        // WARNING.

        // Notes: Validity can be used to check for system conformity, fx check
        // if the CustomerType is 'GA' XOR 'CH' as no other type is supported by
        // the system. If the CustomerType is neither or both, then it is invalid.
    }
}
