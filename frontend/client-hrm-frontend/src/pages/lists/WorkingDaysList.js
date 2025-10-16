import React, { useState, useEffect } from 'react';
import { Table, Button } from 'antd';
import axios from 'axios';

const WorkingDaysList = () => {
  const [data, setData] = useState([]);
  const [loading, setLoading] = useState(true);

  const fetchData = async () => {
    try {
      const response = await axios.get('http://localhost:5000/api/DataPush/working-days');
      setData(response.data); // Assume array of WorkingDaysDto
    } catch (error) {
      console.error('Failed to fetch working days');
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    fetchData();
  }, []);

  const columns = [
    { title: 'Employee ID', dataIndex: 'employeeId', key: 'employeeId' },
    { title: 'Pay Period', dataIndex: 'payPeriod', key: 'payPeriod' },
    { title: 'Days Worked', dataIndex: 'daysWorked', key: 'daysWorked' },
    { title: 'Total Working Days', dataIndex: 'totalWorkingDays', key: 'totalWorkingDays' },
    { title: 'Absent Days', dataIndex: 'absentDays', key: 'absentDays' },
    { title: 'Leave Taken', dataIndex: 'leaveTaken', key: 'leaveTaken' },
    { title: 'Holidays Observed', dataIndex: 'holidaysObserved', key: 'holidaysObserved' },
    { title: 'Shift Details', dataIndex: 'shiftDetails', key: 'shiftDetails' },
    { title: 'Remote Work Days', dataIndex: 'remoteWorkDays', key: 'remoteWorkDays' },
    { title: 'Attachments', dataIndex: 'attachments', key: 'attachments', render: (text) => text || 'N/A' },
  ];

  return (
    <div className="p-4">
      <h1 className="text-2xl font-bold mb-4">Working Days List</h1>
      <Button onClick={fetchData} className="mb-4">Refresh</Button>
      <Table columns={columns} dataSource={data} loading={loading} rowKey="id" />
    </div>
  );
};

export default WorkingDaysList;