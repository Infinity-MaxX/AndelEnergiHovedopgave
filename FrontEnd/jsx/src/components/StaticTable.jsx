import {useFetchCustomerFlowStatisticsQuery} from '../store/apis/CustomerFlowStatisticsAPI'
import getFormatedDate from "./ToolDateFormating.js";


function StatisticDashboard({EventType})
{
    const{data, error, isFetching} = useFetchCustomerFlowStatisticsQuery(EventType);
    if (isFetching) {
        return <div>Loading...</div>;
    }
    if (error) {
        return <div>Error loading statistics.</div>;
    }
    return(
            <div>
            <table className="statistics_table">
                <thead>
                    <tr>
                        <th></th>
                        {Object.entries(data || {}).map(([month]) => (
                            <th key={month}>{getFormatedDate({registrationDate:month})}</th>
                        ))}
                    </tr>
                </thead>
                <tbody>
                    <tr className="statistics_table_percentage">
                        <td className="statistics_table_EventType">
                            Event Type: {EventType}
                        </td>
                        {Object.entries(data || {}).map(([month,percentage]) => (
                        <td>
                        {
                             percentage === 0? "No data available" : percentage.toFixed(4) + "%"
                        }
                        </td>
                        ))}
                    </tr>
                </tbody>
            </table>
        </div>
    );
}

export default StatisticDashboard;
