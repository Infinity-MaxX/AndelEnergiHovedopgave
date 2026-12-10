import StaticTable from './StaticTable.jsx';
import StatisticsLineChart from './StatisticsLineChart.jsx';

function StatisticDashboard()
{
    return(
        <div>
            <h1 className='dashboar_title Statistic'>Kunde bevægelse</h1>

            <StatisticsLineChart></StatisticsLineChart>

            <StaticTable EventType={1} />
            <StaticTable EventType={2} />
        </div>

    );
}
export default StatisticDashboard;