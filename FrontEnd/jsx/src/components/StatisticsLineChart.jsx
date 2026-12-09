import{LineChart, Line, XAxis, CartesianGrid} from "recharts"
import { useFetchCustomerFlowStatisticsQuery } from "../store";
import FlowChart from "./FlowChart"

function StatisticsLineChart(){

    

    const{data:gaStatistics,error:gaError,isFetching:gaIsFetching} = useFetchCustomerFlowStatisticsQuery(1);
    const{data:chStatistics,error:chError, isFetching:chIsFetching} = useFetchCustomerFlowStatisticsQuery(2);
    const chartData = 
    Object.keys(gaStatistics||{}).map(month=>{
        return{
            month: new Date(month).toLocaleDateString("da-DK",{month:"short",year:"2-digit"}),
            GA:gaStatistics[month],
            CH: chStatistics[month]??0
        };
    });

    if(gaIsFetching||chIsFetching){
        return <div>Loading;</div>
    }
    if(gaError||chError){
        return <div>Error: {error}</div>
    }
    console.log("GA",gaStatistics)
    console.log("CH", chStatistics)
    console.log("combined chartData",chartData)
    return (
        <div className="flow_chart_collection">
            <FlowChart 
            title="GA"
            data={chartData}
            datakeys={[{key:"GA",color:"#00cc99"}]}
            />
            <FlowChart 
            title="CH"
            data={chartData}
            datakeys={[{key:"CH",color:"#00aacc"}]}
            />
            <FlowChart 
            title="GA"
            data={chartData}
            datakeys={[{key:"CH",color:"#00aacc"},{key:"GA",color:"#00cc99"}]}
            />

        </div>

    )

}

export default StatisticsLineChart;