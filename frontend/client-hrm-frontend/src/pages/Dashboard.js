import React from 'react';
import { Typography } from 'antd';
import '../Dashboard.css';

const { Title, Paragraph } = Typography;

function Dashboard() {
  return (
    <div>
      <Title className="dashboard-title">Dashboard</Title>
      <Paragraph className="welcome-text">
        Welcome to Client HRM Payroll Communication System.
      </Paragraph>
    </div>
  );
}

export default Dashboard;