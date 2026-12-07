import './App.css';
import DataQualityDashboard from './components/DataQualityDashboard';
//import StatisticDashboard from './components/StatisticDashboard';
//This file starts the front end aplication
function App() {

    return (
        <DataQualityDashboard />
        //<StatisticDashboard eventTypeId={1} />
    );

}

export default App;