using AndelEnergiHovedopgave;
using AndelEnergiHovedopgave.Models;
using AndelEnergiHovedopgave.Interfaces;
using AndelEnergiHovedopgave.Services;

// DataFreshness testing
IDataQualityTest dataQualityTestOne = new DataQualityTest();

List<CustomerEvent> customerEventsDFSuccess = new List<CustomerEvent>();
List<CustomerEvent> customerEventsDFFailure = new List<CustomerEvent>();

CustomerEvent customerEventDFOne = new CustomerEvent(new DateTime(2026, 11, 1), 1, 1, 1, 1, 6, 101);
CustomerEvent customerEventDFTwo = new CustomerEvent(new DateTime(2026, 12, 1), 1, 1, 1, 1, 6, 101);
CustomerEvent customerEventDFThree = new CustomerEvent(new DateTime(2025, 12, 1), 1, 1, 1, 1, 6, 101);
CustomerEvent customerEventDFFour = new CustomerEvent(new DateTime(2026, 10, 1), 1, 1, 1, 1, 6, 101);

customerEventsDFSuccess.Add(customerEventDFOne);
customerEventsDFSuccess.Add(customerEventDFTwo);

customerEventsDFFailure.Add(customerEventDFThree);
customerEventsDFFailure.Add(customerEventDFFour);

Console.WriteLine(dataQualityTestOne.DataFreshness(customerEventsDFSuccess));
Console.WriteLine(dataQualityTestOne.DataFreshness(customerEventsDFFailure));


// Completeness testing
IDataQualityTest dataQualityTestTwo = new DataQualityTest();

List<CustomerEvent> completeness = new List<CustomerEvent>();

CustomerEvent customerEventCOne = new CustomerEvent(new DateTime(2026, 11, 1), 1, 1, 1, 1, 6, 101);
CustomerEvent customerEventCTwo = new CustomerEvent(new DateTime(2026, 11, 1), 1, 1, 1, null, 6, 101);
CustomerEvent customerEventCThree = new CustomerEvent(new DateTime(2026, 12, 1), 1, 1, 1, null, 6, 101);

completeness.Add(customerEventCOne);
completeness.Add(customerEventCTwo);
completeness.Add(customerEventCThree);

foreach (CustomerEvent customerEvent in completeness)
    Console.WriteLine(customerEvent);

foreach(DataQualityError dataQualityError in dataQualityTestTwo.NullValues(completeness))
    Console.WriteLine(dataQualityError);
