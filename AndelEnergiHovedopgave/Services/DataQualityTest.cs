using AndelEnergiHovedopgave.Interfaces;
using AndelEnergiHovedopgave.Models;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Numerics;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace AndelEnergiHovedopgave.Services
{
    /// <summary>
    /// Provides methods for identifying data-quality issues in CustomerEvent
    /// and logs them to the DataQualityError table.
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
        private DataQualityError _dataFreshnessError;
        private DataQualityError _completenessError;
        private DataQualityError _outlier;
        private DataQualityError _validityError;
        private List<CustomerEvent> _customerEvents = new List<CustomerEvent>();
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

        public DataQualityTest(List<CustomerEvent> customerEvents, List<DataQualityError> dataQualityErrors)
        {
            _customerEvents = customerEvents;
            _dataQualityErrors = dataQualityErrors;
        }

        // parameterised constructor
        // constructor with connection string
        public DataQualityTest(string connectionString)
        {
            _connectionString = connectionString
                ?? throw new ArgumentNullException(nameof(connectionString));
            _customerService = new CustomerEventService(_connectionString);
            _dataErrorService = new DataQualityErrorService(_connectionString);

            _customerEvents = _customerService.GetAll();
            _dataQualityErrors = _dataErrorService.GetAll();
        }
        #endregion

        #region Helper Methods
        /// <summary>
        /// Calculates the date limit by subtracting the specified number of months 
        /// from today.
        /// </summary>
        /// <param name="months">The number of months to subtract.</param>
        /// <returns>A <see cref="T:System.DateTime"/> representing the calculated date limit.</returns>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="months"/> 
        /// is negative.</exception>
        private DateTime AgeLimit(int months)
        {
            if (months < 0)
            {
                throw new ArgumentOutOfRangeException("Limit must be positive.");
            }

            DateTime curentDate = DateTime.Today;
            DateTime ageLimit = curentDate.AddMonths(-months);
            return ageLimit;

            // will be used for DataFreshness and Outlier, and to delete
            // DataQualityErrors that exceed 12 months age limit
        }

        /// <summary>
        /// Calculates the starting index for the upper half of a collection.
        /// </summary>
        /// <param name="totalCount">The number of items in the collection.</param>
        /// <returns>The midpoint index for an even count, or the index immediately 
        /// after the midpoint for an odd count.</returns>
        private int GetUpperStartingPoint(int totalCount)
        {
            if (totalCount % 2 == 0) { return totalCount / 2; }
            else { return (totalCount / 2) + 1; }
        }

        /// <summary>
        /// Calculates the median of a contiguous range within a sorted list.
        /// </summary>
        /// <param name="sortedList">The sorted list containing the values.</param>
        /// <param name="startingIndex">The starting position of the range.</param>
        /// <param name="boundLimit">The number of values in the range.</param>
        /// <returns>The median of the specified range.</returns>
        /// <exception cref="InvalidOperationException">Thrown when boundLimit is zero.</exception>
        private double Median(List<int> sortedList, int startingIndex, int boundLimit)
        {
            if (boundLimit == 0)
            {
                throw new InvalidOperationException("Cannot calculate median on an empty collection.");
            }
            // even split, must take both sides of the median
            else if (boundLimit % 2 == 0)
            {
                int leftSide = sortedList[startingIndex + (boundLimit / 2) - 1];
                int rightSide = sortedList[startingIndex + (boundLimit / 2)];
                return (leftSide + rightSide) / 2;
            }
            else { return sortedList[startingIndex + (boundLimit / 2)]; }
        }

        /// <summary>
        /// Calculates the first, second, and third quartiles for customer event counts.
        /// </summary>
        /// <param name="customerEvents">The customer events containing the counts to analyze.</param>
        /// <returns>A tuple containing the first quartile, median, and third quartile.</returns>
        private Tuple<double, double, double> Quartile(List<CustomerEvent> customerEvents)
        {
            int totalCount = customerEvents.Count;

            // select the value from the CustomerEvent list and copy them
            // into an <int> specific list. the list is then ordered afterwards
            List<int> listOfCounts = customerEvents.Select(x => x.Count).ToList();
            List<int> sortedList = listOfCounts.OrderBy(x => x).ToList();

            double foundQ2 = Median(sortedList, 0, totalCount);

            int lowerLimit = totalCount / 2;    // where do we stop in the list to calculate Q1
            int upperStartingPoint = GetUpperStartingPoint(totalCount); // where do we start in the list to calculate Q3
            int countLeft = totalCount - upperStartingPoint;    // how many items to examine to calculate Q3

            double foundQ1 = Median(sortedList, 0, lowerLimit);
            double foundQ3 = Median(sortedList, upperStartingPoint, countLeft);

            return new Tuple<double, double, double>(foundQ1, foundQ2, foundQ3);
        }
        #endregion

        #region Methods
        /// <summary>
        /// Determines whether at least one customer event is within the configured 
        /// freshness limit.
        /// </summary>
        /// <remarks>Retrieves customer events from the database and records a data 
        /// quality error when no fresh event exists.</remarks>
        /// <returns><see langword="true"/> if at least one event meets the freshness
        /// limit; otherwise, <see langword="false"/>.</returns>
        public bool DataFreshness()
        {
            // call on database service
            _customerEvents = _customerService.GetAll();

            DateTime ageLimit = AgeLimit(1);

            // there exists AT LEAST one fresh entry
            foreach (var cEvent in _customerEvents)
            {
                DateTime latestDate = cEvent.DateOfEvent;
                if (latestDate >= ageLimit) { return true; }
            }

            // this code will only ever run if there is no fresh entry
            _dataFreshnessError = new DataQualityError(DateTime.Today, 1, 
                $"DataFreshnessError: No new data has been registered since {ageLimit}");
            _dataErrorService.Insert(_dataFreshnessError);

            return false;
        }

        /// <summary>
        /// Deletes data quality errors older than 12 months.
        /// </summary>
        public void DataExpiration()
        {
            // call on database
            _dataQualityErrors = _dataErrorService.GetAll();

            // a data quality error should be deleted after 12 months
            DateTime ageLimit = AgeLimit(12);

            foreach (var error in _dataQualityErrors)
            {
                DateTime latestDate = error.RegistrationDate;
                if (latestDate < ageLimit) { _dataErrorService.Delete(error.Id); }
            }
        }

        /// <summary>
        /// Checks customer events for null sales channel identifiers and records 
        /// completeness errors.
        /// </summary>
        /// <remarks>Only the SalesChannelId property is validated; null values for 
        /// other properties are ignored as they are non-nullable.</remarks>
        public void NullValues()
        {
            // call on database service
            _customerEvents = _customerService.GetAll();

            foreach (var cEvent in _customerEvents)
            {
                // only SalesChannelId is allowed to be nullable, so check only that
                if (cEvent.SalesChannelId is null)
                {
                    _completenessError = new DataQualityError(DateTime.Today, cEvent.Id, 1,
                        $"CompletenessError: Null value registered in {cEvent.Id}");
                    _dataErrorService.Insert(_completenessError);
                }
                // OrignalEventReason and OriginalEventType are technically nullable but
                // are unimportant, and so tests are unnecessary for those properties
            }
        }

        /// <summary>
        /// Identifies recent customer events outside the calculated interquartile 
        /// range limits and adds a data quality error for each outlier.
        /// </summary>
        /// <remarks>Values outside 1.5 times the interquartile range are considered 
        /// outliers. Only events from the last year are evaluated.</remarks>
        public void Outlier()
        {
            _customerEvents = _customerService.GetAll();
            DateTime referenceLimit = AgeLimit(36);
            List<CustomerEvent> delimitedCustomerEvents = new List<CustomerEvent>();
            //List<CustomerEvent> delimitedCustomerEventssss = _customerEvents.Select(x => x.DateOfEvent >= referenceLimit).ToList();

            foreach (var customer in _customerEvents)
            {
                if (customer.DateOfEvent >= referenceLimit)
                { delimitedCustomerEvents.Add(customer); }
            }

            double quartileOne = Quartile(delimitedCustomerEvents).Item1;
            double quartileThree = Quartile(delimitedCustomerEvents).Item3;
            double iqr = quartileThree - quartileOne;

            double lowerLimit = quartileOne - 1.5 * iqr;
            double upperLimit = quartileThree + 1.5 * iqr;

            DateTime ageLimit = AgeLimit(1);
            foreach (var customer in delimitedCustomerEvents)
            {
                if (customer.DateOfEvent >= ageLimit)
                {
                    if (customer.Count < lowerLimit || customer.Count > upperLimit)
                    {
                        _outlier = new DataQualityError(DateTime.Today, customer.Id, 1,
                            $"OutlierError: Outlier registered at {customer.Id}");
                        _dataQualityErrors.Add(_outlier);
                    }
                }
            }
        }

        /// <summary>
        /// Validates customer event and records events with a count of zero or less.
        /// </summary>
        public void Validity()
        {
            // call on database service
            _customerEvents = _customerService.GetAll();

            foreach (var cEvent in _customerEvents)
            {
                // only the count is relevant to validate as every other validation
                // check is done against the database and the SQL scritp
                if (cEvent.Count <= 0)
                {
                    _validityError = new DataQualityError(DateTime.Today, 1,
                        $"ValidityError: CustomerEvent with a count of 0 at {cEvent.Id}");
                    _dataErrorService.Insert(_validityError);
                }
            }
        }
        #endregion

        // provide an overload methods for the test. one set for testing, one
        // set for internal use against the database. the tests will take a
        // single parameter, the internal usage will take none

        #region Methods adjusted for testing
        /// <summary>
        /// Determines whether at least one customer event is within the configured
        /// freshness limit.
        /// </summary>
        /// <remarks>Adds a data quality error when no fresh event is found.</remarks>
        /// <param name="customerEvents">The customer events to evaluate for freshness.</param>
        /// <returns><see langword="true"/> if at least one event meets the freshness
        /// limit; otherwise, <see langword="false"/>.</returns>
        public bool DataFreshness(List<CustomerEvent> customerEvents)
        {
            DateTime ageLimit = AgeLimit(1);

            // there exists AT LEAST one fresh entry
            foreach (var cEvent in customerEvents)
            {
                DateTime latestDate = cEvent.DateOfEvent;
                if (latestDate >= ageLimit) { return true; }
            }

            // this code will only ever run if there is no fresh entry
            _dataFreshnessError = new DataQualityError(DateTime.Today, 1,
                $"DataFreshnessError: No new data has been registered since {ageLimit}");
            _dataQualityErrors.Add(_dataFreshnessError);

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

        /// <summary>
        /// Removes data quality errors older than 12 months.
        /// </summary>
        /// <param name="dataQualityErrors">The data quality errors to evaluate for 
        /// expiration.</param>
        public List<DataQualityError> DataExpiration(List<DataQualityError> dataQualityErrors)
        {
            // a data quality error should be deleted after 12 months
            DateTime ageLimit = AgeLimit(12);

            foreach (var error in dataQualityErrors)
            {
                DateTime latestDate = error.RegistrationDate;
                if (latestDate < ageLimit) { dataQualityErrors.Remove(error); }
            }
            return dataQualityErrors;
        }

        /// <summary>
        /// Checks customer events for null SalesChannelId values and records completeness 
        /// errors.
        /// </summary>
        /// <remarks>Only SalesChannelId is checked for null values.</remarks>
        /// <param name="customerEvents">The customer events to validate.</param>
        /// <returns>A list of data quality errors found for the customer events.</returns>
        public List<DataQualityError> NullValues(List<CustomerEvent> customerEvents)
        {
            foreach (var cEvent in customerEvents)
            {
                // only SalesChannelId is allowed to be nullable, so check only that
                if (cEvent.SalesChannelId is null)
                {
                    _completenessError = new DataQualityError(DateTime.Today, cEvent.Id, 1,
                        $"CompletenessError: Null value registered in {cEvent.Id}");
                    _dataQualityErrors.Add(_completenessError);
                }
                // OrignalEventReason and OriginalEventType are technically nullable but
                // are unimportant, and so tests are unnecessary for those properties
            }
            return _dataQualityErrors;
        }

        /// <summary>
        /// Identifies data quality outliers among recent customer events.
        /// </summary>
        /// <remarks>A customer event is an outlier when its count is below or above
        /// 1.5 times the interquartile range outside the first and third quartiles
        /// and its event date is within the applicable age limit.</remarks>
        /// <param name="customerEvents">The customer events to analyze for outliers.</param>
        /// <returns>The list of data quality errors for detected outliers.</returns>
        public List<DataQualityError> Outlier(List<CustomerEvent> customerEvents)
        {
            // handling outliers means first deciding whether the extreme value reflects a
            // real phenomenon or a DATA QUALITY ERROR. from there, treat the outlier. the
            // right treatment depends on the cause of the outlier and the goal of the analysis.
            // treatments are usually: removal, capping, transformation, or retention.
            DateTime referenceLimit = AgeLimit(36);
            List<CustomerEvent> delimitedCustomerEvents = new List<CustomerEvent>();

            foreach (var customer in customerEvents)
            {
                if (customer.DateOfEvent >= referenceLimit)
                { delimitedCustomerEvents.Add(customer); }
            }

            double quartileOne = Quartile(delimitedCustomerEvents).Item1;
            double quartileThree = Quartile(delimitedCustomerEvents).Item3;
            double iqr = quartileThree - quartileOne;

            double lowerLimit = quartileOne - 1.5 * iqr;
            double upperLimit = quartileThree + 1.5 * iqr;

            DateTime ageLimit = AgeLimit(1);
            foreach (var customer in delimitedCustomerEvents)
            {
                DateTime latestDate = customer.DateOfEvent;
                if (latestDate >= ageLimit)
                {
                    if (customer.Count < lowerLimit || customer.Count > upperLimit)
                    {
                        _outlier = new DataQualityError(DateTime.Today, customer.Id, 1,
                            $"OutlierError: Outlier registered at {customer.Id}");
                        _dataQualityErrors.Add(_outlier);
                    }
                }
            }

            return _dataQualityErrors;
        }
        /// <summary>
        /// Validates customer events and reports events with a count of zero or less.
        /// </summary>
        /// <param name="customerEvents">The customer events to validate.</param>
        /// <returns>The collection of data quality errors found during validation.</returns>
        public List<DataQualityError> Validity(List<CustomerEvent> customerEvents)
        {
            foreach (var cEvent in customerEvents)
            {
                // only the count is relevant to validate as every other validation
                // check is done against the database and the SQL scritp
                if (cEvent.Count <= 0)
                {
                    _validityError = new DataQualityError(DateTime.Today, 1,
                        $"ValidityError: CustomerEvent with a count of 0 at {cEvent.Id}");
                    _dataQualityErrors.Add(_validityError);
                }
            }
            return _dataQualityErrors;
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
        // found, they should be LOGGED AND REPORTED to the appropriate parties for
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
