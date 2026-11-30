import getSeverityText from "./ToolSeverityText";
import ErrorDetailCard from './ErrorDetailCard.jsx';
import { useState } from 'react';


function ErrorCard({ error })
{
    const [expanded, setExpanded] = useState(false);

    return(
    <div key={error.Id} className="error_card">
        <div className={`error_information Severity_${error.ErrorSeverity}`}
        onClick={() => setExpanded(!expanded)}
        >
            <span>
                {error.ErrorType}
            </span>
            <span>
                {error.RegistrationDate}
            </span>
            <span>
                severity: {getSeverityText(error.ErrorSeverity)}
            </span>
            <span>
                {expanded ? '▲' : '▼'}
            </span>
        </div>
            {expanded && (
                <ErrorDetailCard error={error} />
            )}
    </div>
    );
}

export default ErrorCard;