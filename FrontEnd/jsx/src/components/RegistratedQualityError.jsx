import DataQualityErrorCard from "./DataQualityErrorCard";
import ToolMonthName from "./ToolMonthName";

function RegistratedQualityError({ errors=[] })
{
    // Sort the errors by registration date in descending order
    const sortedErrors = [...errors].sort((a, b) => new Date(b.registrationDate) - new Date(a.registrationDate));
    const errorGroupesByMonth = sortedErrors.reduce(

        (groups, error) => {

            const date = new Date(error.registrationDate);

            const month = date.getMonth() + 1;
            const year = date.getFullYear();

            const groupName = ToolMonthName(month) + ' ' + year;

            if (!groups[groupName]) {
                groups[groupName] = [];
            }

            groups[groupName].push(error);

            return groups;

        },

        {}

    );
    console.log("month"+errorGroupesByMonth);
    return (
    <div>
        {Object.entries(errorGroupesByMonth).map(
            ([groupName, errorsInGroup]) => (

                <div key={groupName} className="month_group">
                    <h2 className="group_title">{groupName}</h2>

                    {errorsInGroup.map(error => (
                        <DataQualityErrorCard key={error.id} error={error}>  
                        </DataQualityErrorCard>
                    ))}

                </div>
            )
        )}

    </div>
    );

}

export default RegistratedQualityError;
