import React, { useState, useEffect } from 'react';
import { Table, Button } from 'antd';
import axios from 'axios';

const PromotionList = () => {
  const [data, setData] = useState([]);
  const [loading, setLoading] = useState(true);

  const fetchData = async () => {
    try {
      const response = await axios.get('http://localhost:5000/api/DataPush/promotions');
      setData(response.data); // Assume array of PromotionDto
    } catch (error) {
      console.error('Failed to fetch promotions');
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    fetchData();
  }, []);

  const columns = [
    { title: 'Employee ID', dataIndex: 'employeeId', key: 'employeeId' },
    { title: 'New Job Title', dataIndex: 'newJobTitle', key: 'newJobTitle' },
    { title: 'Promotion Date', dataIndex: 'promotionDate', key: 'promotionDate' },
    { title: 'New Salary', dataIndex: 'newSalary', key: 'newSalary' },
    { title: 'Department Change', dataIndex: 'departmentChange', key: 'departmentChange' },
    { title: 'Promotion Letter', dataIndex: 'promotionLetter', key: 'promotionLetter', render: (text) => text || 'N/A' },
  ];

  return (
    <div className="p-4">
      <h1 className="text-2xl font-bold mb-4">Promotion List</h1>
      <Button onClick={fetchData} className="mb-4">Refresh</Button>
      <Table columns={columns} dataSource={data} loading={loading} rowKey="id" />
    </div>
  );
};

export default PromotionList;