import ToolSeverityText from "./ToolSeverityText";
import { useFetchSeverityCountQuery } from '../store'

function ErrorCountOverview() {
    const { data:severity1,error1,isLoading3 } = useFetchSeverityCountQuery(1);
    const { data:severity2,error2,isLoading4 } = useFetchSeverityCountQuery(2);
    const { data:severity3,error3,isLoading5 } = useFetchSeverityCountQuery(3);

    if (isLoading3 || isLoading4 || isLoading5) {
        return <div>Indlæser...</div>;
    }
    if (error1 || error2 || error3) {
        return <div>Error: {error1?.message || error2?.message || error3?.message}</div>;
    }

    return (
        <div className="error_count_overview">
            <div className="error_severity_count severity_1_count">
                <p>{severity1} {ToolSeverityText(1)} privoritet </p>
            </div>
            <div className="error_severity_count severity_2_count">
                <p>{severity2} {ToolSeverityText(2)} privoritet </p>
            </div>
            <div className="error_severity_count severity_3_count">
                <p>{severity3} {ToolSeverityText(3)} privoritet </p>
            </div>
        </div>
    );
}

export default ErrorCountOverview;