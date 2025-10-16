// import React, { useState, useEffect } from 'react';
// import { Table, Button } from 'antd';
// import axios from 'axios';

// const EmployeeBasicList = () => {
//   const [data, setData] = useState([]);
//   const [loading, setLoading] = useState(true);

//   const fetchData = async () => {
//     try {
//       const response = await axios.get('http://localhost:5000/api/hrm/initial-migration');
//       setData(response.data); // Assume array of EmployeeMasterDto
//     } catch (error) {
//       console.error('Failed to fetch employee basic data');
//     } finally {
//       setLoading(false);
//     }
//   };

//   useEffect(() => {
//     fetchData();
//   }, []);

//   const columns = [
//     { title: 'Employee Name', dataIndex: 'employeeName', key: 'employeeName' },
//     { title: 'Employee Designation ID', dataIndex: 'employeeDesignationID', key: 'employeeDesignationID' },
//     { title: 'Employee Ledger ID', dataIndex: 'employeeLedgerID', key: 'employeeLedgerID' },
//     { title: 'Recruitment Model', dataIndex: 'recruitmentModel', key: 'recruitmentModel' },
//     { title: 'Employee Category ID', dataIndex: 'employeeCategoryID', key: 'employeeCategoryID' },
//     { title: 'Country', dataIndex: 'country', key: 'country' },
//     { title: 'City', dataIndex: 'city', key: 'city' },
//     { title: 'Work Location', dataIndex: 'workLocation', key: 'workLocation' },
//     { title: 'Mobile Personal', dataIndex: 'mobilePersonal', key: 'mobilePersonal' },
//     { title: 'Mobile Emergency', dataIndex: 'mobileEmergency', key: 'mobileEmergency' },
//     { title: 'Email Personal', dataIndex: 'emailPersonal', key: 'emailPersonal' },
//     { title: 'Email Official', dataIndex: 'emailOfficial', key: 'emailOfficial' },
//     { title: 'Shift ID', dataIndex: 'shiftID', key: 'shiftID' },
//     { title: 'Registration Date', dataIndex: 'registrationDate', key: 'registrationDate' },
//     { title: 'Is Active', dataIndex: 'isActive', key: 'isActive', render: (val) => val ? 'Yes' : 'No' },
//   ];

//   return (
//     <div className="p-4">
//       <h1 className="text-2xl font-bold mb-4">Employee Basic Data List</h1>
//       <Button onClick={fetchData} className="mb-4">Refresh</Button>
//       <Table columns={columns} dataSource={data} loading={loading} rowKey="id" scroll={{ x: 1500 }} />
//     </div>
//   );
// };

// export default EmployeeBasicList;


// import React, { useState, useEffect } from 'react';
// import { Table, Button } from 'antd';
// import axios from 'axios';
// import { useNavigate } from 'react-router-dom';

// const EmployeeBasicList = () => {
//   const [data, setData] = useState([]);
//   const [loading, setLoading] = useState(true);
//   const navigate = useNavigate();

//   const fetchData = async () => {
//     try {
//       const response = await axios.get('http://localhost:5000/api/DataPush/employees');
//       setData(response.data);
//     } catch (error) {
//       console.error('Failed to fetch employee basic data');
//     } finally {
//       setLoading(false);
//     }
//   };

//   useEffect(() => {
//     fetchData();
//   }, []);

//   const columns = [
//      { title: 'Employee ID', dataIndex: 'EmployeeID', key: 'EmployeeID' },
//     { title: 'Employee Name', dataIndex: 'EmployeeName', key: 'EmployeeName' },
//     { title: 'Employee Designation ID', dataIndex: 'EmployeeDesignationID', key: 'EmployeeDesignationID' },
//     { title: 'Employee Ledger ID', dataIndex: 'EmployeeLedgerID', key: 'EmployeeLedgerID' },
//     { title: 'Recruitment Model', dataIndex: 'RecruitmentModeID', key: 'RecruitmentModeID' },
//     { title: 'Employee Category ID', dataIndex: 'EmployeeCategoryID', key: 'EmployeeCategoryID' },
//     { title: 'Country', dataIndex: 'Country', key: 'Country' },
//     { title: 'City', dataIndex: 'City', key: 'City' },
//     { title: 'Work Location', dataIndex: 'WorkLocation', key: 'WorkLocation' },
//     { title: 'Mobile Personal', dataIndex: 'obilePersonal', key: 'mobilePersonal' },
//     { title: 'Mobile Emergency', dataIndex: 'MobileEmergency', key: 'MobileEmergency' },
//     { title: 'Email Personal', dataIndex: 'EmailPersonal', key: 'EmailPersonal' },
//     { title: 'Email Official', dataIndex: 'EmailOfficial', key: 'EmailOfficial' },
//     { title: 'EmployeeFingurePrintId', dataIndex: 'employeeFingurePrintId', key: 'employeeFingurePrintId' },
//     { title: 'Shift ID', dataIndex: 'shiftID', key: 'shiftID' },
//     { title: 'Registration Date', dataIndex: 'registrationDate', key: 'registrationDate' },
//     { title: 'Employementdate', dataIndex: 'employementdate', key: 'employementdate' },
//     { title: 'Is Active', dataIndex: 'isActive', key: 'isActive', render: (val) => val ? 'Yes' : 'No' },
//   ];

//   return (
//     <div className="p-4">
//       <h1 className="text-2xl font-bold mb-4">Employee Basic Data List</h1>
//       <Button onClick={fetchData} className="mb-4 mr-2">Refresh</Button>
//       <Button type="primary" onClick={() => navigate('/initial-data-migration/basic')} className="mb-4">ADD</Button>
//       <Table columns={columns} dataSource={data} loading={loading} rowKey="id" scroll={{ x: 1500 }} />
//     </div>
//   );
// };
      
// export default EmployeeBasicList;

import React, { useState, useEffect } from 'react';
import { Table, Button, message } from 'antd';
import axios from 'axios';
import { useNavigate } from 'react-router-dom';

const EmployeeBasicList = () => {
  const [data, setData] = useState([]);
  const [loading, setLoading] = useState(true);
  const navigate = useNavigate();

  const fetchData = async () => {
    try {
      const response = await axios.get('http://localhost:5000/api/DataPush/employees');
      console.log('Employee API response:', response.data);
      setData(response.data);
    } catch (error) {
      console.error('Failed to fetch employee basic data:', error.message, error.response?.data);
      message.error('Failed to fetch employee data: ' + (error.response?.data?.error || error.message));
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    fetchData();
  }, []);

  const columns = [
    { title: 'Employee ID', dataIndex: 'EmployeeID', key: 'EmployeeID' },
    { title: 'Employee Name', dataIndex: 'EmployeeName', key: 'EmployeeName' },
    { title: 'Employee Designation ID', dataIndex: 'EmployeeDesignationID', key: 'EmployeeDesignationID', render: (val) => val ?? 'N/A' },
    { title: 'Employee Ledger ID', dataIndex: 'EmployeeLedgerID', key: 'EmployeeLedgerID' },
    { title: 'Recruitment Mode ID', dataIndex: 'RecruitmentModeID', key: 'RecruitmentModeID', render: (val) => val ?? 'N/A' },
    { title: 'Employee Category ID', dataIndex: 'EmployeeCategoryID', key: 'EmployeeCategoryID', render: (val) => val ?? 'N/A' },
    { title: 'Country', dataIndex: 'Country', key: 'Country', render: (val) => val ?? 'N/A' },
    { title: 'City', dataIndex: 'City', key: 'City', render: (val) => val ?? 'N/A' },
    { title: 'Work Location', dataIndex: 'Woreda', key: 'Woreda', render: (val) => val ?? 'N/A' },
    { title: 'Mobile Personal', dataIndex: 'MobilePersonal', key: 'MobilePersonal', render: (val) => val ?? 'N/A' },
    { title: 'Mobile Emergency', dataIndex: 'MobileEmergency', key: 'MobileEmergency', render: (val) => val ?? 'N/A' },
    { title: 'Fingerprint ID', dataIndex: 'employeeFingurePrintId', key: 'employeeFingurePrintId', render: (val) => val ?? 'N/A' },
    { title: 'Shift ID', dataIndex: 'shiftId', key: 'shiftId', render: (val) => val ?? 'N/A' },
    { title: 'Registration Date', dataIndex: 'registrationdate', key: 'registrationdate', render: (val) => val ?? 'N/A' },
    { title: 'Employment Date', dataIndex: 'employementdate', key: 'employementdate', render: (val) => val ?? 'N/A' },
    { title: 'Is Active', dataIndex: 'isActive', key: 'isActive', render: (val) => val === 1 ? 'Yes' : 'No' },
  ];

  return (
    <div className="p-4">
      <h1 className="text-2xl font-bold mb-4">Employee Basic Data List</h1>
      <Button onClick={fetchData} className="mb-4 mr-2">Refresh</Button>
      <Button type="primary" onClick={() => navigate('/initial-data-migration/basic')} className="mb-4">ADD</Button>
      <Table columns={columns} dataSource={data} loading={loading} rowKey="Id" scroll={{ x: 1500 }} />
    </div>
  );
};

export default EmployeeBasicList;