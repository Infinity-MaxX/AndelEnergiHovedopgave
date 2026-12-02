//This components sends the data to the RegistratesQualityError
//import dataQualityErrors from '../mockdata/DataQualityErrors';
import RegistratedQualityError from './RegistratedQualityError';
import { useFetchAllQualityErrorsQuery } from '../store';

function DataQualityDashboard()
{
    const{data, error, isFetching} = useFetchAllQualityErrorsQuery();
    
    if (isFetching) {
        return <div>Loading;</div>
    }
    else if (error) {
        return <div>Error loading movies.</div>;
    }
    
    return (

        <div>

            <h1>Datakvalitet Resultater</h1>
            <RegistratedQualityError
                errors={data??[]}
            />

        </div>

    );

}

export default DataQualityDashboard;