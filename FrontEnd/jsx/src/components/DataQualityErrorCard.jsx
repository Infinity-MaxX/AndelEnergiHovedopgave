import getSeverityText from "./ToolSeverityText";
import ErrorDetailCard from './ErrorDetailCard.jsx';
import getFormatedDate from "./ToolDateFormating.js";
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
                {getFormatedDate({ registrationDate: error.registrationDate })}
            </span>
            <span>
                Risikoniveau: {getSeverityText(error.severityId)}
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