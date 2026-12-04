//import customerEventMock from '../mockdata/customerEventMock';
import { useFetchCustomerEventByIdQuery } from '../store';
import getFormatedDate from "./ToolDateFormating.js";

function CustomerEventDetail(customerEvent)
{
    /**
     * Foundcustomer skal findes gennem servicen
     */
    const { data,error,isLoading } = useFetchCustomerEventByIdQuery(customerEvent.id);
    if (isLoading) {
        return <div>Loading...</div>;
    }
    if (error) {
        return <div>Error: {error.message}</div>;
    }
    console.log(data);
    console.log(data.dateOfEvent);
    return(
        <div className="customer_detail_card">
            <h3>Event Details</h3>
            <p><strong>Date of Event:</strong> {getFormatedDate({ registrationDate: data.Month })}</p>
            <p><strong>Customer:</strong> {data.originalCustomerType}</p>
            <p><strong>Product:</strong> {data.originalProductArea}</p>
            <p><strong>Event:</strong> {data.EventType}, {data.EventReason} </p>
            <p><strong>Sales Channel:</strong> {data.originalSalesChannel}</p>
            <p><strong>Count:</strong> {data.Count}</p>
        </div>
    )
}

export default CustomerEventDetail;