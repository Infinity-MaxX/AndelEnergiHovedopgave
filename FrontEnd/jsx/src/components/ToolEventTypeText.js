function getEventTypeText({eventTypeId}) {
    switch (eventTypeId) {
        case 1:
            return "GA";
        case 2:
            return "CH";
        default:
            return "Unknown";
    }
}

export default getEventTypeText;