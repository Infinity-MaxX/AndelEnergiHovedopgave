using AndelEnergiHovedopgave.Interfaces;
using AndelEnergiHovedopgave.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace AndelEnergiHovedopgave.Services
{
    public class CustomerFlowStatistics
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

        public double CalculateProcentageChangeInCustomerBase(int eventTypeId, DateTime date) 
        {
            DateTime convertedDate = new DateTime(date.Year, date.Month, 1);
            List<CustomerEvent> foundEvents = _customerEventService.GetByDate(convertedDate);
            List<CustomerEvent> filteredEvents = foundEvents.FindAll(e => e.EventTypeId == eventTypeId);

            //Calculates the sum og counts for the filtered events
            double totalCount = filteredEvents.Sum(e => e.Count);
            
            // Return the percentage change calculation based on the filtered events
            return (totalCount / _customerBase) * 100;
        }

        public List<double> CalculatePercentageForTheYear(int eventTypeId, int year)
        {
            var percentages = new List<double>();

            for (int month = 1; month <= 12; month++)
            {
                DateTime date = new DateTime(year, month, 1);
                double percentageChange = CalculateProcentageChangeInCustomerBase(eventTypeId, date);
            }
            return percentages;
        }
    }
}
