using AndelEnergiHovedopgave;
using AndelEnergiHovedopgave.Models;
using AndelEnergiHovedopgave.Interfaces;
using AndelEnergiHovedopgave.Services;

IDataQualityTest dataQualityTest = new DataQualityTest();

List<CustomerEvent> customerEventsSuccess = new List<CustomerEvent>();
List<CustomerEvent> customerEventsFailure = new List<CustomerEvent>();

CustomerEvent customerEventOne = new CustomerEvent(new DateTime(2026, 11, 1), 1, 1, 1, 1, 6, 101);
CustomerEvent customerEventTwo = new CustomerEvent(new DateTime(2026, 12, 1), 1, 1, 1, 1, 6, 101);
CustomerEvent customerEventThree = new CustomerEvent(new DateTime(2025, 12, 1), 1, 1, 1, 1, 6, 101);
CustomerEvent customerEventFour = new CustomerEvent(new DateTime(2026, 10, 1), 1, 1, 1, 1, 6, 101);

customerEventsSuccess.Add(customerEventOne);
customerEventsSuccess.Add(customerEventTwo);

customerEventsFailure.Add(customerEventThree);
customerEventsFailure.Add(customerEventFour);

Console.WriteLine(dataQualityTest.DataFreshness(customerEventsSuccess));
Console.WriteLine(dataQualityTest.DataFreshness(customerEventsFailure));
