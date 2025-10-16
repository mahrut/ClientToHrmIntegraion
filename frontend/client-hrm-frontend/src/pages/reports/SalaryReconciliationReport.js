import React, { useEffect, useState } from 'react';
import { Table } from 'antd';
import api from '../../services/api';

function SalaryReconciliationReport() {
  const [data, setData] = useState([]);

  useEffect(() => {
    api.get('/report/salary-reconciliation').then(res => setData(res.data));
  }, []);

  const columns = [
    { title: 'Employee ID', dataIndex: 'EmployeeID' },
    { title: 'Expected Salary', dataIndex: 'ExpectedSalary' },
    { title: 'Actual Paid', dataIndex: 'ActualPaid' },
  ];

  return <Table columns={columns} dataSource={data} />;
}

export default SalaryReconciliationReport;