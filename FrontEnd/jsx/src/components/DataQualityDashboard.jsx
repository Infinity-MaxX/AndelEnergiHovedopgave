//This components sends the data to the RegistratesQualityError
//import dataQualityErrors from '../mockdata/DataQualityErrors';
import RegistratedQualityError from './RegistratedQualityError';
import { useFetchAllQualityErrorsQuery } from '../store';
import   ErrorCountOverview from './ErrorCountOverview';

function DataQualityDashboard()
{
    const{data, error, isFetching} = useFetchAllQualityErrorsQuery();
    
    if (isFetching) {
        return <div>Loading;</div>
    }
    else if (error) {
        return <div>Error loading quality errors.</div>;
    }
    
    return (

        <div>
            <h1 className="dashboar_title dataQuality">Registered quality errors </h1>
            <ErrorCountOverview />
            <RegistratedQualityError
                errors={data??[]}
            />
        </div>

    );

}

export default DataQualityDashboard;