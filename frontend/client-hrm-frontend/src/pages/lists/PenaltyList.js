import React, { useState, useEffect } from 'react';
import { Table, Button } from 'antd';
import axios from 'axios';

const PenaltyList = () => {
  const [data, setData] = useState([]);
  const [loading, setLoading] = useState(true);

  const fetchData = async () => {
    try {
      const response = await axios.get('http://localhost:5000/api/DataPush/penalties');
      setData(response.data); // Assume array of PenaltyDto
    } catch (error) {
      console.error('Failed to fetch penalties');
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    fetchData();
  }, []);

  const columns = [
    { title: 'Employee ID', dataIndex: 'employeeId', key: 'employeeId' },
    { title: 'Penalty Date', dataIndex: 'penaltyDate', key: 'penaltyDate' },
    { title: 'Penalty Amount', dataIndex: 'penaltyAmount', key: 'penaltyAmount' },
    { title: 'Reason', dataIndex: 'reason', key: 'reason' },
    { title: 'Penalty Type', dataIndex: 'penaltyType', key: 'penaltyType' },
    { title: 'Penalty Duration', dataIndex: 'penaltyDuration', key: 'penaltyDuration' },
    { title: 'Appeal Status', dataIndex: 'appealStatus', key: 'appealStatus' },
    { title: 'Supporting Evidence', dataIndex: 'supportingEvidence', key: 'supportingEvidence' },
    { title: 'Penalty Letter', dataIndex: 'penaltyLetter', key: 'penaltyLetter', render: (text) => text || 'N/A' },
  ];

  return (
    <div className="p-4">
      <h1 className="text-2xl font-bold mb-4">Penalty List</h1>
      <Button onClick={fetchData} className="mb-4">Refresh</Button>
      <Table columns={columns} dataSource={data} loading={loading} rowKey="id" />
    </div>
  );
};

export default PenaltyList;