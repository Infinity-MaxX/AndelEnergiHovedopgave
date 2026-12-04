//import CustomerEventDetail from "./CustomerEventDetail";
import CustomerEventDetail from "./CustomerEventDetail";
import getFormatedDate from "./ToolDateFormating.js";

function ErrorDetailCard({error})
{
    return(
        <div className="error_detail_card">
            <p><strong>Date:</strong> {getFormatedDate({ registrationDate: error.registrationDate })}</p>
            <p><strong>Error Type:</strong> {error.errorType}</p>
            <p><strong>Id:</strong> {error.id}</p>
            {error.customerEventId && (
                <CustomerEventDetail id={error.customerEventId} />
            )}
        </div>
        
    );
}
export default ErrorDetailCard;