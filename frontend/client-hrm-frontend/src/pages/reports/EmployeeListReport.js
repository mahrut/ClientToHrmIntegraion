import React, { useEffect, useState } from 'react';
import { Table } from 'antd';
import api from '../../services/api';

function EmployeeListReport() {
  const [data, setData] = useState([]);

  useEffect(() => {
    api.get('/report/employee-list').then(res => setData(res.data));
  }, []);

  const columns = [
    { title: 'Employee ID', dataIndex: 'EmployeeID' },
    { title: 'Full Name', dataIndex: 'FullName' },
    { title: 'Job Title', dataIndex: 'Position' },
    { title: 'Department', dataIndex: 'Department' },
    { title: 'Status', dataIndex: 'Status' },
  ];

  return <Table columns={columns} dataSource={data} />;
}

export default EmployeeListReport;