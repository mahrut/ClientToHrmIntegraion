import React, { useEffect, useState } from 'react';
import { Table } from 'antd';
import api from '../../services/api';

function BenefitsDeductionsReport() {
  const [data, setData] = useState([]);

  useEffect(() => {
    api.get('/report/benefits-deductions').then(res => setData(res.data));
  }, []);

  const columns = [
    { title: 'Employee ID', dataIndex: 'EmployeeID' },
    { title: 'Full Name', dataIndex: 'FullName' },
    { title: 'Salary', dataIndex: 'Salary' },
    { title: 'Deductions', dataIndex: 'Deductions' },
    { title: 'Benefits', dataIndex: 'Benefits' },
  ];

  return <Table columns={columns} dataSource={data} />;
}

export default BenefitsDeductionsReport;