using AndelEnergiHovedopgave.Interfaces;
using AndelEnergiHovedopgave.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace AndelEnergiHovedopgave.Services
{
    public class CustomerFlowStatistics:ICustomerFlowStatistics
    {
        private string _connectionString;
        //The calculations use 1.2 milion as the count
        private readonly int _customerBase = 1200000;
        private ICustomerEventService _customerEventService;
        public CustomerFlowStatistics(string connectionstring)
        {
            _connectionString = connectionstring ?? throw new ArgumentNullException(nameof(connectionstring));
            _customerEventService = new CustomerEventService(_connectionString);
        }

        /// <summary>
        /// Calculates the percentage change in the customer base for the specified event type and month.
        /// </summary>
        /// <param name="eventTypeId">The identifier of the event type to include.</param>
        /// <param name="date">The date whose year and month determine the period.</param>
        /// <returns>The total event count for the event type, expressed as a percentage of the customer base.</returns>
        private double CalculateProcentageChangeInCustomerBase(int eventTypeId, DateTime date) 
        {
            DateTime convertedDate = new DateTime(date.Year, date.Month, 1);
            List<CustomerEvent> foundEvents = _customerEventService.GetByDate(convertedDate);
            List<CustomerEvent> filteredEvents = foundEvents.FindAll(e => e.EventTypeId == eventTypeId);

            //Calculates the sum og counts for the filtered events
            double totalCount = filteredEvents.Sum(e => e.Count);
            
            // Return the percentage change calculation based on the filtered events
            return (totalCount / _customerBase) * 100;
        }

        /// <summary>
        /// Calculates the customer-base percentage change for each of the last 12 complete months.
        /// </summary>
        /// <remarks>Each key represents the first day of a month within the 12-month period ending with
        /// the most recently completed month.</remarks>
        /// <param name="eventTypeId">The identifier of the event type used to calculate the percentages.</param>
        /// <returns>A dictionary mapping each month start date to the percentage change in the customer base.</returns>
        public Dictionary<DateTime, double> CalculatePercentageForLast12Months(int eventTypeId)
        {
            var percentages = new Dictionary<DateTime, double>();

            DateTime latestCompleteMonth = new DateTime (DateTime.Now.Year, DateTime.Now.Month, 1).AddMonths(-1);

            for (int monthsBack= 11; monthsBack >= 0; monthsBack--)
            {
                DateTime month = latestCompleteMonth.AddMonths(-monthsBack);
                double percentageChange = CalculateProcentageChangeInCustomerBase(eventTypeId, month);
                percentages.Add(month, percentageChange);
            }
            return percentages;
        }
    }
}
