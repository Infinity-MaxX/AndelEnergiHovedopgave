function getFormatedDate({ registrationDate })
{
    const formattedDate = new Date(registrationDate).toLocaleString('da-DK', { year: 'numeric', month: 'short',day: 'numeric' });
    return formattedDate;
}
export default getFormatedDate;
    
