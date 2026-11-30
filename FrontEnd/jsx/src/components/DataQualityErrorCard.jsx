function ErrorCard({ error })
{
    return(
    <div key={error.Id} className="error_card">
        <div className="error_information">
            <span>
                {error.ErrorType}
            </span>
            <span>
                {error.RegistrationDate}
            </span>
            <span>
                severity:
            </span>
        </div>
    </div>
    );
}

export default ErrorCard;