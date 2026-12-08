//The primary dashboard component that renders the main dashboard view for the application. It includes various widgets and panels to display user data, statistics, and other relevant information.
import {useState} from 'react';
import DataQualityDashboard from './DataQualityDashboard';
import StatisticDashboard from './StatisticDashboard';

function Dashboard() {
  const [activeView, setActiveView] = useState("statistics");

  return (
    <div>
        <div className="dashboard_header">
            <div className="dashboard_logo">
                <p>Andel Energi</p> Overview
            </div>
            <div className="dashboard_navbar">
                <button 
                    className={activeView === "statistics" ? "dashboard_tab active" : ""}
                    onClick={() => setActiveView("statistics")}>Statistics
                </button>
                <button 
                    className={activeView === "qualityErrors" ? "dashboard_tab active" : ""}
                    onClick={() => setActiveView("qualityErrors")}>Error Registration
                </button>
            </div>
        </div>
        <div className="dashboard-content">
            {activeView === "statistics" && <StatisticDashboard />}
            {activeView === "qualityErrors" && <DataQualityDashboard />}
        </div>

        
    </div>
  );
}

export default Dashboard;