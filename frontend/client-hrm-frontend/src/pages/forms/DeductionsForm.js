// import React from 'react';
// import { Form, Input, Button, Upload, message, Switch } from 'antd';
// import { UploadOutlined } from '@ant-design/icons';
// import axios from 'axios';

// const DeductionsForm = () => {
//   const [form] = Form.useForm();

//   const onFinish = async (values) => {
//     const formData = new FormData();
//     formData.append('deduction', JSON.stringify(values));
//     if (values.attachments) formData.append('attachments', values.attachments.file.originFileObj);

//     try {
//       const response = await axios.post('http://localhost:5000/api/DataPush/deductions', formData, {
//         headers: {
//           'Content-Type': 'multipart/form-data',
//         },
//       });
//       message.success(response.data.message || 'Deductions submitted successfully');
//       form.resetFields();
//     } catch (error) {
//       message.error(error.response?.data?.message || 'Failed to process deductions');
//     }
//   };

//   return (
//     <div className="form-container">
//       <Form
//         form={form}
//         name="deductions"
//         onFinish={onFinish}
//         layout="vertical"
//       >
//         <Form.Item name="description" label="Description" rules={[{ required: true, message: 'Please input the Description!' }]}>
//           <Input />
//         </Form.Item>
//         <Form.Item name="isIncomeTax" label="Is Income Tax" valuePropName="checked">
//           <Switch />
//         </Form.Item>
//         <Form.Item name="isPension" label="Is Pension" valuePropName="checked">
//           <Switch />
//         </Form.Item>
//         <Form.Item name="isProfessionalTax" label="Is Professional Tax" valuePropName="checked">
//           <Switch />
//         </Form.Item>
//         <Form.Item name="isBasic" label="Is Basic" valuePropName="checked">
//           <Switch />
//         </Form.Item>
//         <Form.Item name="basicSalaryPercentage" label="Basic Salary Percentage" rules={[{ required: false }]}>
//           <Input type="number" step="0.01" />
//         </Form.Item>
//         <Form.Item name="isManual" label="Is Manual" valuePropName="checked">
//           <Switch />
//         </Form.Item>
//         <Form.Item name="isDeductionFromStaff" label="Is Deduction From Staff" valuePropName="checked">
//           <Switch />
//         </Form.Item>
//         {/* <Form.Item name="attachments" label="Attachments (PDF)" rules={[{ required: false }]}>
//           <Upload beforeUpload={() => false} maxCount={1} accept=".pdf">
//             <Button icon={<UploadOutlined />}>Click to Upload</Button>
//           </Upload>
//         </Form.Item> */}
//         <Form.Item>
//           <Button type="primary" htmlType="submit">
//             Submit
//           </Button>
//         </Form.Item>
//       </Form>
//     </div>
//   );
// };

// export default DeductionsForm;




import React from 'react';
import { Form, Input, Button, Upload, message, Switch } from 'antd';
import { UploadOutlined } from '@ant-design/icons';
import axios from 'axios';

const DeductionsForm = () => {
  const [form] = Form.useForm();

  const onFinish = async (values) => {
    console.log('Form values:', values); // Log raw form values

    const formData = new FormData();
    // Append fields matching SalaryComponentDeductionDto exactly
    formData.append('descreption', values.descreption || '');
    formData.append('isIncomeTax', values.isIncomeTax ? '1' : '0');
    formData.append('isPension', values.isPension ? '1' : '0');
    formData.append('isComputed', values.isComputed ? '1' : '0');
    formData.append('basicSalaryPercentage', values.basicSalaryPercentage ? values.basicSalaryPercentage.toString() : '0.0');
    formData.append('isManual', values.isManual ? '1' : '0');
    formData.append('isDeductionFromStaff', values.isDeductionFromStaff ? '1' : '0');

    // Log FormData content
    console.log('FormData entries:');
    for (let [key, value] of formData.entries()) {
      console.log(`${key}: ${value}`);
    }

    try {
      const response = await axios.post('http://localhost:5000/api/DataPush/deductions', formData, {
        headers: {
          'Content-Type': 'multipart/form-data',
        },
      });
      console.log('Server response:', response.data); // Log successful response
      message.success(response.data.message || 'Deductions submitted successfully');
      form.resetFields();
    } catch (error) {
      console.error('Error details:', {
        status: error.response?.status,
        data: error.response?.data,
        headers: error.response?.headers,
        message: error.message,
      }); // Detailed error logging
      message.error(error.response?.data?.message || 'Failed to process deductions');
    }
  };

  return (
    <div className="form-container">
      <Form
        form={form}
        name="deductions"
        onFinish={onFinish}
        layout="vertical"
      >
        <Form.Item name="descreption" label="descreption" rules={[{ required: true, message: 'Please input the Description!' }]}>
          <Input />
        </Form.Item>
        <Form.Item name="isIncomeTax" label="Is Income Tax" valuePropName="checked">
          <Switch />
        </Form.Item>
        <Form.Item name="isPension" label="Is Pension" valuePropName="checked">
          <Switch />
        </Form.Item>
        <Form.Item name="isComputed" label="Is Computed" valuePropName="checked">
          <Switch />
        </Form.Item>
        <Form.Item name="basicSalaryPercentage" label="Basic Salary Percentage" rules={[{ required: false }]}>
          <Input type="number" step="0.01" />
        </Form.Item>
        <Form.Item name="isManual" label="Is Manual" valuePropName="checked">
          <Switch />
        </Form.Item>
        <Form.Item name="isDeductionFromStaff" label="Is Deduction From Staff" valuePropName="checked">
          <Switch />
        </Form.Item>
        {/* <Form.Item name="attachments" label="Attachments (PDF)" rules={[{ required: false }]}>
          <Upload beforeUpload={() => false} maxCount={1} accept=".pdf">
            <Button icon={<UploadOutlined />}>Click to Upload</Button>
          </Upload>
        </Form.Item> */}
        <Form.Item>
          <Button type="primary" htmlType="submit">
            Submit
          </Button>
        </Form.Item>
      </Form>
    </div>
  );
};

export default DeductionsForm;