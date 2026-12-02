//import CustomerEventDetail from "./CustomerEventDetail";

//import CustomerEventDetail from "./CustomerEventDetail";

function ErrorDetailCard({error})
{
    return(
        <div className="error_detail_card">
            <p><strong>{error.RegistrationDate}</strong></p>
            <p><strong>{error.ErrorType}</strong></p>
            <p><strong>Id: {error.Id}</strong></p>
                 
        </div>
        
    );
}
export default ErrorDetailCard;