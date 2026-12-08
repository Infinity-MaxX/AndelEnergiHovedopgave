import StaticTable from './StaticTable.jsx';

function StatisticDashboard()
{
    return(
        <div>
            <h1 className='dashboar_title Statistic'>Customer Flow Statistics</h1>
            <StaticTable EventType={1} />
            <StaticTable EventType={2} />
        </div>

    );
}
export default StatisticDashboard;