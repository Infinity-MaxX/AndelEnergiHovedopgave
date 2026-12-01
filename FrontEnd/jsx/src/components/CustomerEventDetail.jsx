import customerEventMock from '../mockdata/customerEventMock';

function CustomerEventDetail(customer)
{
    /**
     * Foundcustomer skal findes gennem servicen
     */
    const foundCustomer = null;
    return(
        <div className="customer_detail_card">
            <p><strong>Date of Event: {foundCustomer.DateOfEvent}</strong></p>
            <p><strong>{foundCustomer.SalesChannelId}</strong></p>
            <p><strong>{foundCustomer.EventTypeId}: {foundCustomer.EventReasonId} </strong></p>
            <p><strong>{foundCustomer.EventCount}</strong></p>        
        </div>
    )
}

export default CustomerEventDetail;