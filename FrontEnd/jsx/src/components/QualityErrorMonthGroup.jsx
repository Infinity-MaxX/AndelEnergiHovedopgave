
function getSeverityText(severityId)
{
    switch (severityId)
    {
        case 1:
            return 'Lav';
        case 2:
            return 'Medium';
        case 3:
            return 'Høj';
        default:
            return 'Ukendt';
    }
}

export default getSeverityText;
