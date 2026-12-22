using AndelEnergiHovedopgave;
using AndelEnergiHovedopgave.Models;
using AndelEnergiHovedopgave.Interfaces;
using AndelEnergiHovedopgave.Services;

//// DataFreshness testing
//DataQualityTest dataQualityTest = new DataQualityTest();
//List<DataQualityError> dataQualityErrors = new List<DataQualityError>();

//List<CustomerEvent> customerEventsDFSuccess = new List<CustomerEvent>();
//List<CustomerEvent> customerEventsDFFailure = new List<CustomerEvent>();

//CustomerEvent customerEventDFOne = new CustomerEvent(new DateTime(2026, 11, 1), 1, 1, 1, 1, 6, 101);
//CustomerEvent customerEventDFTwo = new CustomerEvent(new DateTime(2026, 12, 1), 1, 1, 1, 1, 6, 101);
//CustomerEvent customerEventDFThree = new CustomerEvent(new DateTime(2025, 12, 1), 1, 1, 1, 1, 6, 101);
//CustomerEvent customerEventDFFour = new CustomerEvent(new DateTime(2026, 10, 1), 1, 1, 1, 1, 6, 101);

//customerEventsDFSuccess.Add(customerEventDFOne);
//customerEventsDFSuccess.Add(customerEventDFTwo);

//customerEventsDFFailure.Add(customerEventDFThree);
//customerEventsDFFailure.Add(customerEventDFFour);

//Console.WriteLine("========= DATA FRESHNESS TESTING =========");
//Console.WriteLine(dataQualityTest.DataFreshness(customerEventsDFSuccess));
//Console.WriteLine(dataQualityTest.DataFreshness(customerEventsDFFailure));
//Console.WriteLine();

//// Completeness testing
//List<CustomerEvent> completeness = new List<CustomerEvent>();

//CustomerEvent customerEventCOne = new CustomerEvent(new DateTime(2026, 11, 1), 1, 1, 1, 1, 6, 101);
//CustomerEvent customerEventCTwo = new CustomerEvent(new DateTime(2026, 11, 1), 1, 1, 1, null, 6, 101);
//CustomerEvent customerEventCThree = new CustomerEvent(new DateTime(2026, 12, 1), 1, 1, 1, null, 6, 101);

//completeness.Add(customerEventCOne);
//completeness.Add(customerEventCTwo);
//completeness.Add(customerEventCThree);

//Console.WriteLine("========= COMPLETENESS TESTING =========");
//foreach (CustomerEvent customerEvent in completeness)
//    Console.WriteLine(customerEvent);
//Console.WriteLine();

//// Validity testing
//List<CustomerEvent> validity = new List<CustomerEvent>();

//CustomerEvent customerEventVOne = new CustomerEvent(DateTime.Today, 4, 1, 1, 1, 1, 0);
//CustomerEvent customerEventVTwo = new CustomerEvent(DateTime.Today, 1, 3, 1, 1, 1, 0);
//CustomerEvent customerEventVThree = new CustomerEvent(DateTime.Today, 1, 1, 3, 1, 1, 55);
//CustomerEvent customerEventVFour = new CustomerEvent(DateTime.Today, 1, 1, 1, 4, 1, 55);
//CustomerEvent customerEventVFive = new CustomerEvent(DateTime.Today, 1, 1, 1, 1, 5, 55);

//validity.Add(customerEventVOne);
//validity.Add(customerEventVTwo);
//validity.Add(customerEventVThree);
//validity.Add(customerEventVFour);
//validity.Add(customerEventVFive);

//Console.WriteLine("========= VALIDITY TESTING =========");
//Console.WriteLine();
//Console.WriteLine("The list contains the following data quality errors.");
//Console.WriteLine();
//foreach (DataQualityError dataQualityError in dataQualityTest.Validity(validity))
//    Console.WriteLine(dataQualityError);
//Console.WriteLine();

//// Outlier testing
//List<CustomerEvent> outlier = new List<CustomerEvent>();

//CustomerEvent customerEventOZero = new CustomerEvent(0, new DateTime(2026, 12, 1), 1, 1, 1, 1, 1, 78);
//CustomerEvent customerEventOOne = new CustomerEvent(1, new DateTime(2026, 11, 1), 1, 1, 1, 1, 1, 101);
//CustomerEvent customerEventOTwo = new CustomerEvent(2, new DateTime(2026, 12, 1), 1, 1, 1, 1, 1, 3);
//CustomerEvent customerEventOThree = new CustomerEvent(3, new DateTime(2026, 11, 1), 1, 1, 1, 1, 1, 126);
//CustomerEvent customerEventOFour = new CustomerEvent(4, new DateTime(2026, 11, 1), 1, 1, 1, 1, 1, 97);
//CustomerEvent customerEventOFive = new CustomerEvent(5, new DateTime(2026, 12, 1), 1, 1, 1, 1, 1, 54);
//CustomerEvent customerEventOSix = new CustomerEvent(6, new DateTime(2026, 11, 1), 1, 1, 1, 1, 1, 173);
//CustomerEvent customerEventOSeven = new CustomerEvent(7, new DateTime(2026, 12, 1), 1, 1, 1, 1, 1, 111);
//CustomerEvent customerEventOEight = new CustomerEvent(8, new DateTime(2026, 11, 1), 1, 1, 1, 1, 1, 81);
//CustomerEvent customerEventONine = new CustomerEvent(9, new DateTime(2026, 11, 1), 1, 1, 1, 1, 1, 115);
//CustomerEvent customerEventOTen = new CustomerEvent(10, new DateTime(2025, 11, 1), 1, 1, 1, 1, 1, 1112);

//outlier.Add(customerEventOZero);
//outlier.Add(customerEventOOne);
//outlier.Add(customerEventOTwo);
//outlier.Add(customerEventOThree);
//outlier.Add(customerEventOFour);
//outlier.Add(customerEventOFive);
//outlier.Add(customerEventOSix);
//outlier.Add(customerEventOSeven);
//outlier.Add(customerEventOEight);
//outlier.Add(customerEventONine);
//outlier.Add(customerEventOTen);

//Console.WriteLine("========= OUTLIER TESTING =========");
//Console.WriteLine();
//Console.WriteLine("The list contains the following data quality errors.");
//Console.WriteLine();

//foreach (DataQualityError dataQualityError in dataQualityTest.Outlier(outlier))
//    Console.WriteLine(dataQualityError);
//Console.WriteLine();

//Console.WriteLine("========= DATA EXPIRATION TESTING =========");
//foreach (DataQualityError error in dataQualityTest.DataExpiration(dataQualityErrors))
//    Console.WriteLine(error);
//Console.WriteLine();
//Console.WriteLine("The list contains the following data quality errors.");
//Console.WriteLine();

Console.WriteLine("Starting the tests");

try
{
    Console.WriteLine("Creating DataQualityTest");

    DataQualityTest dqt = new DataQualityTest(Secret.ConnectionString);

    Console.WriteLine("DataQualityTest created successfully");

    //dqt.DataFreshness();
    //Console.WriteLine("Done: Freshness");

    //dqt.Validity();
    //Console.WriteLine("Done: Validity");

    //dqt.Outlier();
    //Console.WriteLine("Done: Outlier");

    dqt.NullValues();
    Console.WriteLine("Done: NullValues");
}
catch (Exception ex)
{
    Console.WriteLine("ERROR:");
    Console.WriteLine(ex.ToString());
}

