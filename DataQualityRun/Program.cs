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

Console.WriteLine("========= DATA FRESHNESS TESTING =========");
Console.WriteLine(dataQualityTestOne.DataFreshness(customerEventsDFSuccess));
Console.WriteLine(dataQualityTestOne.DataFreshness(customerEventsDFFailure));
Console.WriteLine();

// Completeness testing
IDataQualityTest dataQualityTestTwo = new DataQualityTest();

List<CustomerEvent> completeness = new List<CustomerEvent>();

CustomerEvent customerEventCOne = new CustomerEvent(new DateTime(2026, 11, 1), 1, 1, 1, 1, 6, 101);
CustomerEvent customerEventCTwo = new CustomerEvent(new DateTime(2026, 11, 1), 1, 1, 1, null, 6, 101);
CustomerEvent customerEventCThree = new CustomerEvent(new DateTime(2026, 12, 1), 1, 1, 1, null, 6, 101);

completeness.Add(customerEventCOne);
completeness.Add(customerEventCTwo);
completeness.Add(customerEventCThree);

Console.WriteLine("========= COMPLETENESS TESTING =========");
foreach (CustomerEvent customerEvent in completeness)
    Console.WriteLine(customerEvent);

foreach(DataQualityError dataQualityError in dataQualityTestTwo.NullValues(completeness))
    Console.WriteLine(dataQualityError);
Console.WriteLine();


// Validity testing
IDataQualityTest dataQualityTestFour = new DataQualityTest();

List<CustomerEvent> validity = new List<CustomerEvent>();

CustomerEvent customerEventVOne = new CustomerEvent(DateTime.Today, 4, 1, 1, 1, 1, 55);
CustomerEvent customerEventVTwo = new CustomerEvent(DateTime.Today, 1, 3, 1, 1, 1, 55);
CustomerEvent customerEventVThree = new CustomerEvent(DateTime.Today, 1, 1, 3, 1, 1, 55);
CustomerEvent customerEventVFour = new CustomerEvent(DateTime.Today, 1, 1, 1, 4, 1, 55);
CustomerEvent customerEventVFive = new CustomerEvent(DateTime.Today, 1, 1, 1, 1, 5, 55);

validity.Add(customerEventVOne);
validity.Add(customerEventVTwo);
validity.Add(customerEventVThree);
validity.Add(customerEventVFour);
validity.Add(customerEventVFive);

Console.WriteLine("========= VALIDITY TESTING =========");
foreach (DataQualityError dataQualityError in dataQualityTestFour.Validity(validity))
    Console.WriteLine(dataQualityError);
