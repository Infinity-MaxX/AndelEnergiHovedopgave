import{LineChart, Line, XAxis, CartesianGrid, ResponsiveContainer, Tooltip} from "recharts"

function CustomerFlowChart({title,data,datakeys}){
    return(
        <div className="statistics_chart_card">
            <h2>{title}</h2>
            <ResponsiveContainer
            width={"100%"}
            height={350}
            >
                <LineChart
                data={data}
                >
                <XAxis dataKey="month"/>
                <CartesianGrid strokeDasharray="3 3"/>
                /**Tooltip: Shows information when you hover over a point
                Legend: Shows a description of diffrent lines */
                <Tooltip></Tooltip>
                <legend></legend>
                {
                    datakeys.map(
                        line=>(
                            <Line
                            key={line.key}
                            /**monotone: The lines will be curved instead of having sharp turns */
                            type="monotone"
                            dataKey={line.key}
                            stroke={line.color}
                            strokeWidth={3}
                            />
                            
                        )
                    )
                }

                </LineChart>

            </ResponsiveContainer>
        </div>
    );

}

export default CustomerFlowChart;