import React, { useEffect, useState } from 'react';
import { Table } from 'antd';
import api from '../../services/api';

function AttendanceReport() {
  const [data, setData] = useState([]);

  useEffect(() => {
    api.get('/report/attendance').then(res => setData(res.data));
  }, []);

  const columns = [
    { title: 'Employee ID', dataIndex: 'EmployeeID' },
    { title: 'Full Name', dataIndex: 'FullName' },
    { title: 'Pay Period', dataIndex: 'PayPeriod' },
    { title: 'Days Worked', dataIndex: 'DaysWorked' },
    { title: 'Absent Days', dataIndex: 'AbsentDays' },
  ];

  return <Table columns={columns} dataSource={data} />;
}

export default AttendanceReport;