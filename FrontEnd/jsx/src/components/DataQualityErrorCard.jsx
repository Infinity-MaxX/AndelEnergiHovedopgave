import getSeverityText from "./ToolSeverityText";

function ErrorCard({ error })
{
    return(
    <div key={error.Id} className="error_card">
        <div className={`error_information Severity_${error.ErrorSeverity}`}>
            <span>
                {error.ErrorType}
            </span>
            <span>
                {error.RegistrationDate}
            </span>
            <span>
                severity: {getSeverityText(error.ErrorSeverity)}
            </span>
        </div>
    </div>
    );
}

export default ErrorCard;