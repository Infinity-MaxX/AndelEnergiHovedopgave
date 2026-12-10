using AndelEnergiHovedopgave.Enumerations;
using AndelEnergiHovedopgave.Interfaces;
using AndelEnergiHovedopgave.Models;
using Numerics.NET;
using Numerics.NET.Statistics;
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
        private List<CustomerEvent> _customerEvents = new List<CustomerEvent>();
        private DataQualityError _dataFreshnessError;
        private DataQualityError _completenessError;
        private DataQualityError _outlier;
        private DataQualityError _validityError;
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
        private int GetUpperStartingPoint(int totalCount)
        {
            if (totalCount % 2 == 0) { return totalCount / 2; }
            else { return (totalCount / 2) + 1; }
        }

        private double Median(List<int> sortedList, int startingIndex, int boundLimit)
        {
            int size = boundLimit;
            int median;

            if (size == 0)
            {
                throw new InvalidOperationException("Cannot calculate median on an empty collection.");
            }
            // even split, must take both sides of the median
            else if (size % 2 == 0)
            {
                int leftSide = sortedList[startingIndex + (size / 2) - 1];
                int rightSide = sortedList[startingIndex + (size / 2)];
                median = (leftSide + rightSide) / 2;
                return median;
            }
            else
            {
                median = sortedList[startingIndex + (size / 2)];
                return median;
            }
        }

        private Tuple<double, double, double> Quartile(List<CustomerEvent> customerEvents)
        {
            int totalCount = customerEvents.Count;

            // select the value from the CustomerEvent list and copy them
            // into an <int> specific list. the list is unordered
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

        private double MedianWithDictionary(Dictionary<int, int> dict)
        {
            var sortedDict = dict.OrderBy(kvp => kvp.Value).ToList();
            int size = sortedDict.Count();

            Dictionary<int, int> quartileDict = new Dictionary<int, int>();

            for (int i = 0; i < size; i++)
            {
                dict.Add(quartileDict[i], i);
            }

            if (size == 0)
            {
                throw new InvalidOperationException("Cannot calculate median on an empty collection.");
            }
            // if clauses operate on boolean logic. it has to return true or false
            // take modulus as it can easily determine if the length of a collection
            // is even or odd, and the clauses can do specific operations if true or
            // false
            else if (size % 2 == 0)
            {
                // get the value at the designated position
                // half the size to get the middle index
                double midPointLeft = quartileDict[(size / 2) - 1];
                double midPointRight = quartileDict[(size / 2)];
                double median = (midPointRight + midPointLeft) / 2;
                return median;
            }
            else
            {
                return quartileDict[size / 2];
            }

            //double median = Numerics.NET.Statistics.Stats.Median(quartileDict);
            //(double, double) quartile = (1.0, 1.0);
        }

        private Tuple<int, int, int> QuartileWithList(List<CustomerEvent> customerEvents)
        {
            SortedList<int, int> sortList = new SortedList<int, int>();

            foreach (var customer in customerEvents)
            {
                sortList.Add(customer.Id, customer.Count);
            }

            var orderedList = sortList.OrderBy(x => x.Value);

            int size = sortList.Count;
            int middle = sortList[(size / 2)];
            int index = sortList.IndexOfValue(middle);

            int findQ1 = 0;
            int findQ2 = 0;
            int findQ3 = 0;

            if (size == 0)
            {
                throw new InvalidOperationException("Cannot calculate median on an empty collection.");
            }
            // if clauses operate on boolean logic. it has to return true or false
            // take modulus as it can easily determine if the length of a collection
            // is even or odd, and the clauses can do specific operations if true or
            // false

            // ===== if size is even =====
            else if (size % 2 == 0)
            {
                // compare the two side middle values and get the median between them
                // get the values at the designated positions
                int midPointLeft = sortList[(index)];  // even split always rounds down
                int midPointRight = sortList[(index + 1)];
                findQ2 = (midPointRight + midPointLeft) / 2;

                int midOfMid = sortList[(size / 2) / 2];
                int midIndex = sortList.IndexOfValue(midOfMid);

                // ===== if middle is even =====
                if (index % 2 == 0)
                {
                    int firstHalfLeft = sortList[(midIndex)];
                    int firstHalfRight = sortList[(midIndex + 1)];
                    findQ1 = (firstHalfLeft + firstHalfRight) / 2;

                    int lastHalfLeft = sortList[(index + midIndex)];
                    int lastHalfRight = sortList[(index + midIndex + 1)];
                    findQ3 = (lastHalfLeft + lastHalfRight) / 2;
                }
                // ===== if middle is odd =====
                else
                {
                    findQ1 = midOfMid;
                    findQ3 = middle + midOfMid;
                }
            }
            // ===== if size is odd =====
            else
            {
                findQ2 = middle;
                //return quartileDict[size / 2];
            }

            //double median = Numerics.NET.Statistics.Stats.Median(quartileDict);
            return new Tuple<int, int, int>(findQ1, findQ2, findQ3);
        }

        private Tuple<int, int, int> QuartileWithDictionary(Dictionary<int, int> dict)
        {
            var sortedDict = dict.OrderBy(kvp => kvp.Value).ToList();
            int size = sortedDict.Count();
            int middle = dict[(size / 2)];
            int index = sortedDict.FindIndex(kvp => kvp.Value == middle);

            int findQ1 = 0;
            int findQ2 = 0;
            int findQ3 = 0;

            if (size == 0)
            {
                throw new InvalidOperationException("Cannot calculate median on an empty collection.");
            }
            // if clauses operate on boolean logic. it has to return true or false
            // take modulus as it can easily determine if the length of a collection
            // is even or odd, and the clauses can do specific operations if true or
            // false

            // ===== if size is even =====
            else if (size % 2 == 0)
            {
                // compare the two side middle values and get the median between them
                // get the values at the designated positions
                int midPointLeft = dict[(index)];  // even split always rounds down
                int midPointRight = dict[(index + 1)];
                findQ2 = (midPointRight + midPointLeft) / 2;

                int midOfMid = middle / 2;
                int indexMid = sortedDict.FindIndex(kvp => kvp.Value == midOfMid);

                // ===== if middle is even =====
                if (middle % 2 == 0)
                {
                    int firstHalfLeft = dict[(indexMid - 1)];
                    int firstHalfRight = dict[(indexMid)];
                    findQ1 = (firstHalfLeft + firstHalfRight) / 2;

                    int lastHalfLeft = dict[(index + indexMid - 1)];
                    int lastHalfRight = dict[(index + indexMid)];
                    findQ3 = (lastHalfLeft + lastHalfRight) / 2;
                }
                // ===== if middle is odd =====
                else
                {
                    findQ1 = midOfMid;
                    findQ3 = middle + midOfMid;
                }
            }
            // ===== if size is odd =====
            else
            {
                findQ2 = middle;
                //return quartileDict[size / 2];
            }

            //double median = Numerics.NET.Statistics.Stats.Median(quartileDict);
            return new Tuple<int, int, int>(findQ1, findQ2, findQ3);
        }

        private double IQR1(List<CustomerEvent> customers)
        {
            Dictionary<int, int> dict = new Dictionary<int, int>();
            foreach (var customer in customers)
            {
                dict.Add(customer.Id, customer.Count);
            }

            double quartileOne = MedianWithDictionary(dict);
            double quartileThree = MedianWithDictionary(dict);
            double iqr = quartileThree - quartileOne;
            return iqr;
        }

        private double IQR2(List<CustomerEvent> customers)
        {
            Dictionary<int, int> dict = new Dictionary<int, int>();
            foreach (var customer in customers)
            {
                dict.Add(customer.Id, customer.Count);
            }

            int quartileOne = QuartileWithDictionary(dict).Item1;
            int quartileThree = QuartileWithDictionary(dict).Item3;
            double iqr = quartileThree - quartileOne;
            return iqr;
        }

        //private double ZScore(List<CustomerEvent> customers)
        //{
        //    Dictionary<int, int> dict = new Dictionary<int, int>();
        //    foreach (var customer in customers)
        //    {
        //        dict.Add(customer.Id, customer.Count);
        //    }

        //    int size = dict.Count;
        //    var sortedDict = dict.Keys.OrderBy(kvp => kvp).ToList();
        //    double sum = sortedDict.Sum(kvp => kvp);
        //    double mean = sortedDict.Average(kvp => kvp);
        //    double std = sortedDict.StandardDeviation();
        //    // double std = dict.Values.StandardDeviation();

        //    Dictionary<int, double> zScoreDict = new Dictionary<int, double>();

        //    foreach (var item in sortedDict)
        //    {
        //        double zScore = (item - mean) / std;
        //        zScoreDict.Add(item, zScore);
        //    }

        //}

        // accept month limit
        // will be used for DataFreshness, Outlier (especially), and Validity
        // will need to be used to delete DataQualityErrors that exceed 12
        // months staleness limit
        // EPIPHANY! The "first day of the month" is irrelevant! DateTime is
        // set to 1 for convenience so there is no loss of data in the
        // pipeline! the number of months define the staleness limit!

        // AgeLimit needs to return a DateTime!
        private DateTime AgeLimit(int months)
        {
            if (months < 0)
            {
                throw new ArgumentOutOfRangeException("Limit must be positive.");
            }

            DateTime curentDate = DateTime.Today;
            DateTime ageLimit = curentDate.AddMonths(-months);
            return ageLimit;
        }

        public virtual void PostResult()
        {
            
        }

        public virtual void InsertErrorHelper()
        {
            // help to insert errors and to help with the return List<DataQualityError> dilemma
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

        // provide an overload method for DataFreshness. one for testing, one
        // for internal use against the database. the test one will take a
        // parameter, the internal usage will not

        /// <summary>
        /// Determines whether at least one customer event is within the configured freshness 
        /// limit.
        /// </summary>
        /// <remarks>Retrieves customer events from the database and records a data quality
        /// error when no fresh event exists.</remarks>
        /// <returns><see langword="true"/> if a fresh customer event exists; otherwise, 
        /// <see langword="false"/>.</returns>
        public virtual bool DataFreshness()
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
        /// Identifies customer events with a null sales channel ID and records data quality errors.
        /// </summary>
        /// <param name="customerEvents">The customer events to check.</param>
        /// <returns>The list of recorded data quality errors.</returns>
        public virtual List<DataQualityError> NullValues(List<CustomerEvent> customerEvents)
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
        /// Checks customer events for missing SalesChannelId values and records completeness errors.
        /// </summary>
        /// <returns>The recorded data quality errors.</returns>
        public virtual void NullValues()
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
        /// Accuracy test, checks against outliers by using a statistical model.
        /// </summary>
        /// <param name="customerEvents"></param>
        /// <returns></returns>
        public virtual List<DataQualityError> Outlier(List<CustomerEvent> customerEvents)
        {
            // handling outliers means first deciding whether the extreme value reflects a
            // real phenomenon or a DATA QUALITY ERROR. from there, treat the outlier. the
            // right treatment depends on the cause of the outlier and the goal of the analysis.
            // treatments are usually: removal, capping, transformation, or retention.
            DateTime ageLimit = AgeLimit(1);

            double quartileOne = Quartile(customerEvents).Item1;
            double quartileThree = Quartile(customerEvents).Item3;
            double iqr = quartileThree - quartileOne;

            double lowerLimit = quartileOne - 1.5 * iqr;
            double upperLimit = quartileThree + 1.5 * iqr;

            foreach (var customer in customerEvents)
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

        public virtual void Outlier()
        {
            _customerEvents = _customerService.GetAll();

            DateTime ageLimit = AgeLimit(1);

            double quartileOne = Quartile(_customerEvents).Item1;
            double quartileThree = Quartile(_customerEvents).Item3;
            double iqr = quartileThree - quartileOne;

            double lowerLimit = quartileOne - 1.5 * iqr;
            double upperLimit = quartileThree + 1.5 * iqr;

            foreach (var customer in _customerEvents)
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
                else { continue; }
            }
        }

        /// <summary>
        /// Validates customer events and identifies data quality errors.
        /// </summary>
        /// <param name="customerEvents">The customer events to validate.</param>
        /// <returns>A list of data quality errors found during validation.</returns>
        public virtual List<DataQualityError> Validity(List<CustomerEvent> customerEvents)
        {
            foreach (var cEvent in customerEvents)
            {
                if (cEvent.Count <= 0)
                {
                    _validityError = new DataQualityError(DateTime.Today, 1,
                        $"ValidityError: CustomerEvent with a count of 0 at {cEvent.Id}");
                    _dataQualityErrors.Add(_validityError);
                }
                //if (cEvent.CustomerTypeId != 0 && cEvent.CustomerTypeId != 1)
                //{
                //    _dataQualityError = new DataQualityError(DateTime.Today, 1, 
                //        $"CustomerType must be either {CustomerTypes.Types.Private} or {CustomerTypes.Types.Business}");
                //    _dataQualityErrors.Add(_dataQualityError);
                //}
                //if (cEvent.EventReasonId != 0 && cEvent.EventReasonId != 1 && cEvent.EventReasonId != 2)
                //{
                //    _dataQualityError = new DataQualityError(DateTime.Today, 1,
                //        $"EventReason must be either {EventReasonTypes.EventReasonType.MoveIn}, " +
                //        $"{EventReasonTypes.EventReasonType.MoveOut} or {EventReasonTypes.EventReasonType.ChangeSupplier}");
                //    _dataQualityErrors.Add(_dataQualityError);
                //}
                //if (cEvent.EventTypeId != 0 && cEvent.EventTypeId != 1)
                //{
                //    _dataQualityError = new DataQualityError(DateTime.Today, 1,
                //        $"EventType must be either {EventTypes.Types.GA} or {EventTypes.Types.CH}");
                //    _dataQualityErrors.Add(_dataQualityError);
                //}
                //if (cEvent.ProductAreaId != 0 && cEvent.ProductAreaId != 1 && cEvent.ProductAreaId != 2)
                //{
                //    _dataQualityError = new DataQualityError(DateTime.Today, 1,
                //        $"ProductArea must be either {ProductAreaTypes.ProductType.Gas}, " +
                //        $"{ProductAreaTypes.ProductType.Power} or {ProductAreaTypes.ProductType.PowerAndGas}");
                //    _dataQualityErrors.Add(_dataQualityError);
                //}
                //if (cEvent.SalesChannelId != 1 && cEvent.SalesChannelId != 2 && cEvent.SalesChannelId != 3)
                //{
                //    _dataQualityError = new DataQualityError(DateTime.Today, 1,
                //        $"SalesChannel must be either {SalesChannelTypes.SalesChannelType.Fliers}, " +
                //        $"{SalesChannelTypes.SalesChannelType.Campaign} or " +
                //        $"{SalesChannelTypes.SalesChannelType.Recommendation}");
                //    _dataQualityErrors.Add(_dataQualityError);
                //}
            }
            return _dataQualityErrors;
        }

        /// <summary>
        /// Checks customer event counts and records zero-count validity errors.
        /// </summary>
        // return value is void because every instance found needs to be posted
        public virtual void Validity()
        {
            // call on database service
            _customerEvents = _customerService.GetAll();

            foreach (var cEvent in _customerEvents)
            {
                if (cEvent.Count <= 0)
                {
                    _validityError = new DataQualityError(DateTime.Today, 1,
                        $"ValidityError: CustomerEvent with a count of 0 at {cEvent.Id}");
                    _dataErrorService.Insert(_validityError);
                }
            }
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
