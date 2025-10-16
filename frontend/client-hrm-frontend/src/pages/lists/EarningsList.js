// // import React, { useState, useEffect } from 'react';
// // import { Table, Button } from 'antd';
// // import axios from 'axios';

// // const EarningsList = () => {
// //   const [data, setData] = useState([]);
// //   const [loading, setLoading] = useState(true);

// //   const fetchData = async () => {
// //     try {
// //       const response = await axios.get('http://localhost:5000/api/DataPush/earnings');
// //       setData(response.data); // Assume array of SalaryComponentEarningDto
// //     } catch (error) {
// //       console.error('Failed to fetch earnings');
// //     } finally {
// //       setLoading(false); 
// //     }
// //   };

// //   useEffect(() => {
// //     fetchData();
// //   }, []);

// //   const columns = [
// //     { title: 'Description', dataIndex: 'description', key: 'description' },
// //     { title: 'Tax Type', dataIndex: 'taxType', key: 'taxType' },
// //     { title: 'Taxable Part Formula', dataIndex: 'taxablePartFormula', key: 'taxablePartFormula' },
// //     { title: 'Is Basic', dataIndex: 'isBasic', key: 'isBasic' },
// //     { title: 'Attachments', dataIndex: 'attachments', key: 'attachments', render: (text) => text || 'N/A' },
// //   ];

// //   return (
// //     <div className="p-4">
// //       <h1 className="text-2xl font-bold mb-4">Earnings List</h1>
// //       <Button onClick={fetchData} className="mb-4">Refresh</Button>
// //       <Table columns={columns} dataSource={data} loading={loading} rowKey="id" />
// //     </div>
// //   );
// // };

// // export default EarningsList;


// // EarningsList.js
// import React, { useState, useEffect } from 'react';
// import { Table, Button } from 'antd';
// import axios from 'axios';

// const EarningsList = () => {
//   const [data, setData] = useState([]);
//   const [loading, setLoading] = useState(true);

//   const fetchData = async () => {
//     try {
//       const response = await axios.get('http://localhost:5000/api/DataPush/earnings');
//       setData(response.data); // Assume array of SalaryComponentEarningDto
//     } catch (error) {
//       console.error('Failed to fetch earnings:', error.message);
//     } finally {
//       setLoading(false);
//     }
//   };

//   useEffect(() => {
//     fetchData();
//   }, []);

//   const columns = [
//     { title: 'Description', dataIndex: 'description', key: 'description' },
//     { title: 'Tax Type', dataIndex: 'taxType', key: 'taxType' },
//     { title: 'Taxable Part Formula', dataIndex: 'taxablePartFormula', key: 'taxablePartFormula' },
//     {
//       title: 'Is Basic',
//       dataIndex: 'isBasic',
//       key: 'isBasic',
//       render: (value) => (value === 1 ? 'Yes' : 'No'), // Display Yes/No instead of 0/1
//     },
//   ];

//   return (
//     <div className="p-4">
//       <h1 className="text-2xl font-bold mb-4">Earnings List</h1>
//       <Button onClick={fetchData} className="mb-4">Refresh</Button>
//       <Table columns={columns} dataSource={data} loading={loading} rowKey="id" />
//     </div>
//   );
// };

// export default EarningsList;


// import React, { useState, useEffect } from 'react';
// import { Table, Button } from 'antd';
// import axios from 'axios';
// import { useNavigate } from 'react-router-dom';

// const EarningsList = () => {
//   const [data, setData] = useState([]);
//   const [loading, setLoading] = useState(true);
//   const navigate = useNavigate();

//   const fetchData = async () => {
//     try {
//       const response = await axios.get('http://localhost:5000/api/DataPush/earnings');
//       setData(response.data);
//     } catch (error) {
//       console.error('Failed to fetch earnings:', error.message);
//     } finally {
//       setLoading(false);
//     }
//   };

//   useEffect(() => {
//     fetchData();
//   }, []);

//   const columns = [
//     { title: 'Description', dataIndex: 'description', key: 'description' },
//     { title: 'Tax Type', dataIndex: 'taxType', key: 'taxType' },
//     { title: 'Taxable Part Formula', dataIndex: 'taxablePartFormula', key: 'taxablePartFormula' },
//     {
//       title: 'Is Basic',
//       dataIndex: 'isBasic',
//       key: 'isBasic',
//       render: (value) => (value === 1 ? 'Yes' : 'No'),
//     },
//   ];

//   return (
//     <div className="p-4">
//       <h1 className="text-2xl font-bold mb-4">Earnings List</h1>
//       <Button onClick={fetchData} className="mb-4 mr-2">Refresh</Button>
//       <Button type="primary" onClick={() => navigate('/earnings-form')} className="mb-4">ADD</Button>
//       <Table columns={columns} dataSource={data} loading={loading} rowKey="id" />
//     </div>
//   );
// };

// export default EarningsList;

import React, { useState, useEffect } from 'react';
import { Table, Button, message } from 'antd';
import axios from 'axios';
import { useNavigate } from 'react-router-dom';

const EarningsList = () => {
  const [data, setData] = useState([]);
  const [loading, setLoading] = useState(true);
  const navigate = useNavigate();

  const fetchData = async () => {
    try {
      const response = await axios.get('http://localhost:5000/api/DataPush/earnings');
      console.log('Earnings API response:', response.data);
      setData(response.data); // Expect array of SalaryComponentEarningDto
    } catch (error) {
      console.error('Failed to fetch earnings:', error.message, error.response?.data);
      message.error('Failed to fetch earnings: ' + (error.response?.data?.error || error.message));
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    fetchData();
  }, []);

  const columns = [
    { title: 'descreption', dataIndex: 'description', key: 'description' },
    { title: 'Tax Type', dataIndex: 'taxType', key: 'taxType' },
    { title: 'Taxable Part Formula', dataIndex: 'taxablePartFormula', key: 'taxablePartFormula' },
    {
      title: 'Is Basic',
      dataIndex: 'IsBasic',
      key: 'IsBasic',
      render: (value) => (value === 1 ? 'Yes' : 'No'),
    },
  ];

  return (
    <div className="p-4">
      <h1 className="text-2xl font-bold mb-4">Earnings List</h1>
      <Button onClick={fetchData} className="mb-4 mr-2">Refresh</Button>
      <Button type="primary" onClick={() => navigate('/initial-data-migration/earnings')} className="mb-4">ADD</Button>
      <Table columns={columns} dataSource={data} loading={loading} rowKey="Id" />
    </div>
  );
};

export default EarningsList;