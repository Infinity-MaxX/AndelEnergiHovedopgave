//This components sends the data to the RegistratesQualityError
//import dataQualityErrors from '../mockdata/DataQualityErrors';
import RegistratedQualityError from './RegistratedQualityError';
import { useFetchAllQualityErrorsQuery } from '../store';

function DataQualityDashboard()
{
    const{data, error, isFetching} = useFetchAllQualityErrorsQuery();
    let content;
    console.log(data);

    if (isFetching) {
        content = <div>Loading;</div>
    }
    else if (error) {
        content = <div>Error loading movies.</div>;
    }
  else {
    content = data}
    return (

        <div>

            <h1>Datakvalitet Resultater</h1>
            <RegistratedQualityError
                errors={content.$values}
            />

        </div>

    );

}

export default DataQualityDashboard;