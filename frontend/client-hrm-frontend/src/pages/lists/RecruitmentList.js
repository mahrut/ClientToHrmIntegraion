import React, { useState, useEffect } from 'react';
import { Table, Button } from 'antd';
import axios from 'axios';

const RecruitmentList = () => {
  const [data, setData] = useState([]);
  const [loading, setLoading] = useState(true);

  const fetchData = async () => {
    try {
      const response = await axios.get('http://localhost:5000/api/DataPush/recruitments');
      setData(response.data); // Assume array of RecruitmentDto
    } catch (error) {
      console.error('Failed to fetch recruitments');
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    fetchData();
  }, []);

  const columns = [
    { title: 'Full Name', dataIndex: 'fullName', key: 'fullName' },
    { title: 'Job Title', dataIndex: 'jobTitle', key: 'jobTitle' },
    { title: 'Department', dataIndex: 'department', key: 'department' },
    { title: 'Start Date', dataIndex: 'startDate', key: 'startDate' },
    { title: 'Salary', dataIndex: 'salary', key: 'salary' },
    { title: 'Date of Birth', dataIndex: 'dateOfBirth', key: 'dateOfBirth' },
    { title: 'Contact Information', dataIndex: 'contactInformation', key: 'contactInformation' },
    { title: 'Employment Type', dataIndex: 'employmentType', key: 'employmentType' },
    { title: 'Probation Period', dataIndex: 'probationPeriod', key: 'probationPeriod' },
    { title: 'Reporting Manager', dataIndex: 'reportingManager', key: 'reportingManager' },
    { title: 'Qualifications', dataIndex: 'qualifications', key: 'qualifications' },
    { title: 'Bank Details', dataIndex: 'bankDetails', key: 'bankDetails' },
    { title: 'Tax ID', dataIndex: 'taxId', key: 'taxId' },
    { title: 'Emergency Contact', dataIndex: 'emergencyContact', key: 'emergencyContact' },
    { title: 'Recruitment Letter', dataIndex: 'recruitmentLetter', key: 'recruitmentLetter', render: (text) => text || 'N/A' },
  ];

  return (
    <div className="p-4">
      <h1 className="text-2xl font-bold mb-4">Recruitment List</h1>
      <Button onClick={fetchData} className="mb-4">Refresh</Button>
      <Table columns={columns} dataSource={data} loading={loading} rowKey="id" scroll={{ x: 1500 }} />
    </div>
  );
};

export default RecruitmentList;