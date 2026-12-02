import DataQualityErrorCard from "./DataQualityErrorCard";

function RegistratedQualityError({ errors=[] })
{
    const errorGroupesByMonth = errors.reduce(

        (groups, error) => {

            const date = new Date(error.registrationDate);

            const month = date.getMonth() + 1;
            const year = date.getFullYear();

            const groupName = month + ' ' + year;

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
        <h1>Quality Errors</h1>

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
