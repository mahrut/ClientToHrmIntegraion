// import React from 'react';
// import { Card, Form, Input, Button, message, DatePicker, Switch } from 'antd';
// import axios from 'axios';
// import FileUpload from '../../components/FileUpload';

// const InitialMigrationForm = () => {
//   const [form] = Form.useForm();

//   const onFinish = async (values) => {
//     try {
//       const response = await axios.post('http://localhost:5000/api/DataPush/employees/initial-migration', [values], {
//         headers: {
//           'Content-Type': 'application/json',
//         },
//       });
//       message.success(response.data.message || 'Employee data submitted successfully');
//       form.resetFields();
//     } catch (error) {
//       message.error(error.response?.data?.message || 'Failed to process employee data');
//     }
//   };

//   return (
//     <div className="p-4 InitialMigrationForm">
//       <h1 className="text-2xl font-bold mb-4">Initial Data Migration - Employee Basic Data</h1>
//       <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
//         <Card title="File Upload (Bulk)">
//           <FileUpload endpoint="/api/DataPush/EmployeeMaster" accept=".csv,.xlsx" />
//         </Card>
//         <Card title="Manual Entry">
//           <Form form={form} name="employeeMaster" onFinish={onFinish} layout="vertical">
//             <Form.Item name="employeeID" label="Employee ID " rules={[{ required: true }]}>
//               <Input />
//               </Form.Item>
//             <Form.Item name="employeeName" label="Employee Name" rules={[{ required: true }]}>
//               <Input />
//             </Form.Item>
//             <Form.Item name="employeeDesignationID" label="Employee Designation ID" rules={[{ required: true }]}>
//               <Input type="number" />
//             </Form.Item>
//             <Form.Item name="employeeLedgerID" label="Employee Ledger ID" rules={[{ required: true }]}>
//               <Input />
//             </Form.Item>
//             <Form.Item name="employeeBranch" label="Employee Branch" rules={[{ required: true }]}>
//               <Input />
//               </Form.Item>
//             <Form.Item name="recruitmentModel" label="Recruitment Model" rules={[{ required: true }]}>
//               <Input type="number" />
//             </Form.Item>
//             <Form.Item name="employeeCategoryID" label="Employee Category ID" rules={[{ required: true }]}>
//               <Input type="number" />
//             </Form.Item>
//             <Form.Item name="country" label="Country" rules={[{ required: false }]}>
//               <Input />
//             </Form.Item>
//             <Form.Item name="city" label="City" rules={[{ required: false }]}>
//               <Input />
//             </Form.Item>
//             <Form.Item name="workLocation" label="Work Location" rules={[{ required: false }]}>
//               <Input />
//             </Form.Item>
//             <Form.Item name="mobilePersonal" label="Mobile Personal" rules={[{ required: false }]}>
//               <Input />
//             </Form.Item>
//             <Form.Item name="mobileEmergency" label="Mobile Emergency" rules={[{ required: false }]}>
//               <Input />
//             </Form.Item>
//             <Form.Item name="emailPersonal" label="Email Personal" rules={[{ required: false }]}>
//               <Input />
//             </Form.Item>
//             <Form.Item name="emailOfficial" label="Email Official" rules={[{ required: false }]}>
//               <Input />
//             </Form.Item>
//              <Form.Item name="employeeFigurePrintId" label="EmployeeFigurePrintId" rules={[{ required: true }]}>
//               <Input type="number" />
//             </Form.Item>
//             <Form.Item name="shiftID" label="Shift ID" rules={[{ required: false }]}>
//               <Input type="number" />
//             </Form.Item>
//             <Form.Item name="registrationDate" label="Registration Date" rules={[{ required: true }]}>
//               <DatePicker />
//             </Form.Item>
//             <Form.Item name="isActive" label="Is Active" valuePropName="checked" rules={[{ required: false }]}>
//               <Switch />
//             </Form.Item>
//             <Form.Item>
//               <Button type="primary" htmlType="submit">Submit Manual</Button>
//             </Form.Item>
//           </Form>
//         </Card>
//       </div>
//     </div>
//   );
// };

// export default InitialMigrationForm;




// Modified InitialMigrationForm.js
import React from 'react';
import { Card, Form, Input, Button, message, DatePicker, Switch } from 'antd';
import axios from 'axios';
import FileUpload from '../../components/FileUpload';

const InitialMigrationForm = () => {
  const [form] = Form.useForm();

  const onFinish = async (values) => {
    try {
      const response = await axios.post('http://localhost:5000/api/DataPush/employees/initial-migration', [values], {
        headers: {
          'Content-Type': 'application/json',
        },
      });   
      message.success(response.data.message || 'Employee data submitted successfully');
      form.resetFields();
    } catch (error) {
      message.error(error.response?.data?.message || 'Failed to process employee data');
    }
  };

  return (
    <div className="p-4 InitialMigrationForm">
      <h1 className="text-2xl font-bold mb-4">Initial Data Migration - Employee Basic Data</h1>
      <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
        <Card title="File Upload (Bulk)">
          <FileUpload endpoint="/api/DataPush/EmployeeMaster" accept=".csv,.xlsx" />
        </Card>
        <Card title="Manual Entry">
          <Form form={form} name="employeeMaster" onFinish={onFinish} layout="vertical">
            <Form.Item name="EmployeeName" label="Employee Name" rules={[{ required: true }]}>
              <Input />
            </Form.Item>
            <Form.Item name="EmployeeID" label="Employee ID " rules={[{ required: true }]}>
              <Input />
            </Form.Item>
            <Form.Item name="EmployeeDesignationID" label="Employee Designation ID" rules={[{ required: true }]}>
              <Input type="number" />
            </Form.Item>
            <Form.Item name="EmployeeLedgerID" label="Employee Ledger ID" rules={[{ required: true }]}>
              <Input />
            </Form.Item>
            <Form.Item name="EmployeeBranch" label="Employee Branch" rules={[{ required: true }]}>
              <Input />
            </Form.Item>
            <Form.Item name="RecruitmentModeID" label="Recruitment Model" rules={[{ required: true }]}>
              <Input type="number" />
            </Form.Item>
            <Form.Item name="EmployeeCategoryID" label="Employee Category ID" rules={[{ required: true }]}>
              <Input type="number" />
            </Form.Item>
            <Form.Item name="Country" label="Country" rules={[{ required: false }]}>
              <Input />
            </Form.Item>
            <Form.Item name="Region" label="Region" rules={[{ required: false }]}>
              <Input />
            </Form.Item>
            <Form.Item name="City" label="City" rules={[{ required: false }]}>
              <Input />
            </Form.Item>
            <Form.Item name="Woreda" label="Woreda" rules={[{ required: false }]}>
              <Input />
            </Form.Item>
            <Form.Item name="HouseNo" label="House No" rules={[{ required: false }]}>
              <Input />
            </Form.Item>
            <Form.Item name="MobilePersonal" label="Mobile Personal" rules={[{ required: false }]}>
              <Input />
            </Form.Item>
            <Form.Item name="MobileEmergency" label="Mobile Emergency" rules={[{ required: false }]}>
              <Input />
            </Form.Item>
            <Form.Item name="employeeFigurePrintId" label="EmployeeFigurePrintId" rules={[{ required: true }]}>
              <Input type="number" />
            </Form.Item>
            <Form.Item name="shiftId" label="Shift Id" rules={[{ required: false }]}>
              <Input type="number" />
            </Form.Item>
            <Form.Item name="registrationdate" label="Registration Date" rules={[{ required: true }]}>
              <DatePicker />
            </Form.Item>
            <Form.Item name="employmentdate" label="Employment Date" rules={[{ required: true }]}>
              <DatePicker />
            </Form.Item>
            <Form.Item name="isActive" label="Is Active" valuePropName="checked" rules={[{ required: false }]}>
              <Switch />
            </Form.Item>
            <Form.Item>
              <Button type="primary" htmlType="submit">Submit Manual</Button>
            </Form.Item>
          </Form>
        </Card>
      </div>
    </div>
  );
};

export default InitialMigrationForm;