import React, { useState, useEffect } from 'react';
import { Table, Button } from 'antd';
import axios from 'axios';

const TerminationList = () => {
  const [data, setData] = useState([]);
  const [loading, setLoading] = useState(true);

  const fetchData = async () => {
    try {
      const response = await axios.get('http://localhost:5000/api/DataPush/terminations');
      setData(response.data); // Assume array of TerminationDto
    } catch (error) {
      console.error('Failed to fetch terminations');
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    fetchData();
  }, []);

  const columns = [
    { title: 'Employee ID', dataIndex: 'employeeId', key: 'employeeId' },
    { title: 'Full Name', dataIndex: 'fullName', key: 'fullName' },
    { title: 'Termination Date', dataIndex: 'terminationDate', key: 'terminationDate' },
    { title: 'Reason', dataIndex: 'reason', key: 'reason' },
    { title: 'Last Working Day', dataIndex: 'lastWorkingDay', key: 'lastWorkingDay' },
    { title: 'Notice Period Served', dataIndex: 'noticePeriodServed', key: 'noticePeriodServed' },
    { title: 'Severance Pay', dataIndex: 'severancePay', key: 'severancePay' },
    { title: 'Unused Leave Balance', dataIndex: 'unusedLeaveBalance', key: 'unusedLeaveBalance' },
    { title: 'Outstanding Dues', dataIndex: 'outstandingDues', key: 'outstandingDues' },
    { title: 'Benefits Termination Details', dataIndex: 'benefitsTerminationDetails', key: 'benefitsTerminationDetails' },
    { title: 'Rehire Eligibility', dataIndex: 'rehireEligibility', key: 'rehireEligibility', render: (val) => val ? 'Yes' : 'No' },
    { title: 'Termination Letter', dataIndex: 'terminationLetter', key: 'terminationLetter', render: (text) => text || 'N/A' },
  ];

  return (
    <div className="p-4">
      <h1 className="text-2xl font-bold mb-4">Termination List</h1>
      <Button onClick={fetchData} className="mb-4">Refresh</Button>
      <Table columns={columns} dataSource={data} loading={loading} rowKey="id" scroll={{ x: 1500 }} />
    </div>
  );
};

export default TerminationList;