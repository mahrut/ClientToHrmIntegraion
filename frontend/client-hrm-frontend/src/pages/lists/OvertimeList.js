import React, { useState, useEffect } from 'react';
import { Table, Button } from 'antd';
import axios from 'axios';

const OvertimeList = () => {
  const [data, setData] = useState([]);
  const [loading, setLoading] = useState(true);

  const fetchData = async () => {
    try {
      const response = await axios.get('http://localhost:5000/api/DataPush/overtimes');
      setData(response.data); // Assume array of OvertimeDto
    } catch (error) {
      console.error('Failed to fetch overtime');
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    fetchData();
  }, []);

  const columns = [
    { title: 'Employee ID', dataIndex: 'employeeId', key: 'employeeId' },
    { title: 'Overtime Date', dataIndex: 'overtimeDate', key: 'overtimeDate' },
    { title: 'Overtime Hours', dataIndex: 'overtimeHours', key: 'overtimeHours' },
    { title: 'Overtime Rate', dataIndex: 'overtimeRate', key: 'overtimeRate' },
    { title: 'Overtime Type', dataIndex: 'overtimeType', key: 'overtimeType' },
    { title: 'Approval Status', dataIndex: 'approvalStatus', key: 'approvalStatus' },
    { title: 'Total Overtime Pay', dataIndex: 'totalOvertimePay', key: 'totalOvertimePay' },
    { title: 'Attachments', dataIndex: 'attachments', key: 'attachments', render: (text) => text || 'N/A' },
  ];

  return (
    <div className="p-4">
      <h1 className="text-2xl font-bold mb-4">Overtime List</h1>
      <Button onClick={fetchData} className="mb-4">Refresh</Button>
      <Table columns={columns} dataSource={data} loading={loading} rowKey="id" />
    </div>
  );
};

export default OvertimeList;