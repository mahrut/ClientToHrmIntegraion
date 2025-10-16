// import React, { useState, useEffect } from 'react';
// import { Table, Button } from 'antd';
// import axios from 'axios';

// const DeductionsList = () => {
//   const [data, setData] = useState([]);
//   const [loading, setLoading] = useState(true);

//   const fetchData = async () => {
//     try {
//       const response = await axios.get('http://localhost:5000/api/deductions');
//       setData(response.data); // Assume array of SalaryComponentDeductionDto
//     } catch (error) {
//       console.error('Failed to fetch deductions');
//     } finally {
//       setLoading(false);
//     }
//   };

//   useEffect(() => {
//     fetchData();
//   }, []);

//   const columns = [
//     { title: 'Description', dataIndex: 'description', key: 'description' },
//     { title: 'Is Income Tax', dataIndex: 'isIncomeTax', key: 'isIncomeTax', render: (val) => val ? 'Yes' : 'No' },
//     { title: 'Is Pension', dataIndex: 'isPension', key: 'isPension', render: (val) => val ? 'Yes' : 'No' },
//     { title: 'Is Professional Tax', dataIndex: 'isProfessionalTax', key: 'isProfessionalTax', render: (val) => val ? 'Yes' : 'No' },
//     { title: 'Is Basic', dataIndex: 'isBasic', key: 'isBasic', render: (val) => val ? 'Yes' : 'No' },
//     { title: 'Basic Salary Percentage', dataIndex: 'basicSalaryPercentage', key: 'basicSalaryPercentage' },
//     { title: 'Is Manual', dataIndex: 'isManual', key: 'isManual', render: (val) => val ? 'Yes' : 'No' },
//     { title: 'Is Deduction From Staff', dataIndex: 'isDeductionFromStaff', key: 'isDeductionFromStaff', render: (val) => val ? 'Yes' : 'No' },
//     { title: 'Attachments', dataIndex: 'attachments', key: 'attachments', render: (text) => text || 'N/A' },
//   ];

//   return (
//     <div className="p-4">
//       <h1 className="text-2xl font-bold mb-4">Deductions List</h1>
//       <Button onClick={fetchData} className="mb-4">Refresh</Button>
//       <Table columns={columns} dataSource={data} loading={loading} rowKey="id" />
//     </div>
//   );
// };

// export default DeductionsList;


// import React, { useState, useEffect } from 'react';
// import { Table, Button } from 'antd';
// import axios from 'axios';
// import { useNavigate } from 'react-router-dom';

// const DeductionsList = () => {
//   const [data, setData] = useState([]);
//   const [loading, setLoading] = useState(true);
//   const navigate = useNavigate();

//   const fetchData = async () => {
//     try {
//       const response = await axios.get('http://localhost:5000/api/deductions');
//       setData(response.data); // Assume array of SalaryComponentDeductionDto
//     } catch (error) {
//       console.error('Failed to fetch deductions');
//     } finally {
//       setLoading(false);
//     }
//   };

//   useEffect(() => {
//     fetchData();
//   }, []);

//   const columns = [
//     { title: 'Description', dataIndex: 'description', key: 'description' },
//     { title: 'Is Income Tax', dataIndex: 'isIncomeTax', key: 'isIncomeTax', render: (val) => val ? 'Yes' : 'No' },
//     { title: 'Is Pension', dataIndex: 'isPension', key: 'isPension', render: (val) => val ? 'Yes' : 'No' },
//     { title: 'Is Professional Tax', dataIndex: 'isProfessionalTax', key: 'isProfessionalTax', render: (val) => val ? 'Yes' : 'No' },
//     { title: 'Is Basic', dataIndex: 'isBasic', key: 'isBasic', render: (val) => val ? 'Yes' : 'No' },
//     { title: 'Basic Salary Percentage', dataIndex: 'basicSalaryPercentage', key: 'basicSalaryPercentage' },
//     { title: 'Is Manual', dataIndex: 'isManual', key: 'isManual', render: (val) => val ? 'Yes' : 'No' },
//     { title: 'Is Deduction From Staff', dataIndex: 'isDeductionFromStaff', key: 'isDeductionFromStaff', render: (val) => val ? 'Yes' : 'No' },
//     { title: 'Attachments', dataIndex: 'attachments', key: 'attachments', render: (text) => text || 'N/A' },
//   ];

//   return (
//     <div className="p-4">
//       <h1 className="text-2xl font-bold mb-4">Deductions List</h1>
//       <Button onClick={fetchData} className="mb-4 mr-2">Refresh</Button>
//       <Button type="primary" onClick={() => navigate('/deductions-form')} className="mb-4">ADD</Button>
//       <Table columns={columns} dataSource={data} loading={loading} rowKey="id" />
//     </div>
//   );
// };

// export default DeductionsList;

import React, { useState, useEffect } from 'react';
import { Table, Button, message } from 'antd';
import axios from 'axios';
import { useNavigate } from 'react-router-dom';

const DeductionsList = () => {
  const [data, setData] = useState([]);
  const [loading, setLoading] = useState(true);
  const navigate = useNavigate();

  const fetchData = async () => {
    try {
      const response = await axios.get('http://localhost:5000/api/DataPush/deductions');
      console.log('Deductions API response:', response.data);
      setData(response.data); // Expect array of SalaryComponentDeductionDto
    } catch (error) {
      console.error('Failed to fetch deductions:', error.message, error.response?.data);
      message.error('Failed to fetch deductions: ' + (error.response?.data?.error || error.message));
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    fetchData();
  }, []);

  const columns = [
    { title: 'Description', dataIndex: 'descreption', key: 'descreption' },
    { title: 'Is Income Tax', dataIndex: 'isIncomeTax', key: 'isIncomeTax', render: (val) => (val ? 'Yes' : 'No') },
    { title: 'Is Pension', dataIndex: 'isPension', key: 'isPension', render: (val) => (val ? 'Yes' : 'No') },
     { title: 'isComputed ', dataIndex: 'isComputed ', key: 'isComputed ', render: (val) => (val ? 'Yes' : 'No') },
    { title: 'Is Basic', dataIndex: 'isBasic', key: 'isBasic', render: (val) => (val ? 'Yes' : 'No') },
    { title: 'Basic Salary Percentage', dataIndex: 'basicSalaryPercentage', key: 'basicSalaryPercentage' },
    { title: 'Is Manual', dataIndex: 'isManual', key: 'isManual', render: (val) => (val ? 'Yes' : 'No') },
    { title: 'Is Deduction From Staff', dataIndex: 'isDeductionFromStaff', key: 'isDeductionFromStaff', render: (val) => (val ? 'Yes' : 'No') },
  ];

  return (
    <div className="p-4">
      <h1 className="text-2xl font-bold mb-4">Deductions List</h1>
      <Button onClick={fetchData} className="mb-4 mr-2">Refresh</Button>
      <Button type="primary" onClick={() => navigate('/initial-data-migration/deductions')} className="mb-4">ADD</Button>
      <Table columns={columns} dataSource={data} loading={loading} rowKey="Id" />
    </div>
  );
};

export default DeductionsList;