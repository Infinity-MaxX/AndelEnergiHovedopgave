import getSeverityText from "./ToolSeverityText";
import ErrorDetailCard from './ErrorDetailCard.jsx';
import { useState } from 'react';


function ErrorCard({ error })
{
    const [expanded, setExpanded] = useState(false);

    return(
    <div key={error.id} className="error_card">
        <div className={`error_information Severity_${error.severityId}`}
        onClick={() => setExpanded(!expanded)}
        >
            <span>
                {error.errorType}
            </span>
            <span>
                {error.registrationDate}
            </span>
            <span>
                severity: {getSeverityText(error.severityId)}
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