import React, { useState, useEffect } from 'react';
import { Table, Button } from 'antd';
import axios from 'axios';

const BonusList = () => {
  const [data, setData] = useState([]);
  const [loading, setLoading] = useState(true);

  const fetchData = async () => {
    try {
      const response = await axios.get('http://localhost:5000/api/DataPush/bonuses');
      setData(response.data); // Assume array of BonusDto
    } catch (error) {
      console.error('Failed to fetch bonuses');
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    fetchData();
  }, []);

  const columns = [
    { title: 'Employee ID', dataIndex: 'employeeId', key: 'employeeId' },
    { title: 'Bonus Amount', dataIndex: 'bonusAmount', key: 'bonusAmount' },
    { title: 'Bonus Reason', dataIndex: 'bonusReason', key: 'bonusReason' },
    { title: 'Bonus Date', dataIndex: 'bonusDate', key: 'bonusDate' },
    { title: 'Bonus Letter', dataIndex: 'bonusLetter', key: 'bonusLetter', render: (text) => text || 'N/A' },
  ];

  return (
    <div className="p-4">
      <h1 className="text-2xl font-bold mb-4">Bonus List</h1>
      <Button onClick={fetchData} className="mb-4">Refresh</Button>
      <Table columns={columns} dataSource={data} loading={loading} rowKey="id" />
    </div>
  );
};

export default BonusList;