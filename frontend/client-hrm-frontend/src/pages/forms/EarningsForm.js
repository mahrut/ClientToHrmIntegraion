// import React from 'react';
// import axios from 'axios';
// import { Form, Input, Button, Switch, Upload, Select, message } from 'antd';
// import { UploadOutlined } from '@ant-design/icons';

// const EarningsForm = () => {
//   const [form] = Form.useForm();

//   const submitEarningsForm = async (values) => {
//     const formData = new FormData();
//     formData.append('earning', JSON.stringify({
//       description: values.description,
//       taxType: values.taxType,
//       taxablePartFormula: parseInt(values.taxablePartFormula) || 0,
//       isBasic: values.isBasic ? 1 : 0
//     }));
//     // Comment out to test without file upload
//     // if (values.attachments) formData.append('attachments', values.attachments.file.originFileObj);

//     console.log('Sending data to backend:', JSON.stringify({
//       description: values.description,
//       taxType: values.taxType,
//       taxablePartFormula: parseInt(values.taxablePartFormula) || 0,
//       isBasic: values.isBasic ? 1 : 0
//     }, null, 2)); // Log payload
//     try {
//       const response = await axios.post('http://localhost:5000/api/DataPush/earnings', {
//         headers: {
//           'Content-Type': 'application/json',
//         },
//       });
//       //   method: 'POST',
//       //   body: formData
//       // });
//       console.log('Response status:', response.status); // Log status
//       const responseData = await response.json();
//       console.log('Response data:', JSON.stringify(responseData, null, 2)); // Log response
//       if (!response.ok) {
//         throw new Error(`HTTP error! Status: ${response.status}, Message: ${responseData.message || 'Unknown error'}`);
//       }
//       form.resetFields(); // Clear form on success
//       return responseData;
//     } catch (error) {
//       console.error('Error sending data:', error.message); // Log error
//       throw error; // Re-throw for form error handling
//     }
//   };

//   const onFinish = async (values) => {
//     try {
//       await submitEarningsForm(values);
//       message.success('Earnings submitted successfully');
//     } catch (error) {
//       message.error('Failed to submit earnings: ' + error.message);
//       console.error('Form submission failed:', error.message);
//     }
//   };

//   return (
//     <div className="form-container">
//       <Form
//         form={form}
//         name="earnings"
//         onFinish={onFinish}
//         layout="vertical"
//       >
//         <Form.Item
//           name="description"
//           label="Description"
//           rules={[{ required: true, message: 'Please input the Description!' }]}
//         >
//           <Input />
//         </Form.Item>
//         <Form.Item
//           name="taxType"
//           label="Tax Type"
//           rules={[{ required: true, message: 'Please select the Tax Type!' }]}
//         >
//           <Select>
//             <Select.Option value="IncomeTax">Income Tax</Select.Option>
//             <Select.Option value="Pension">Pension</Select.Option>
//             <Select.Option value="ProfessionalTax">Professional Tax</Select.Option>
//             <Select.Option value="None">None</Select.Option>
//           </Select>
//         </Form.Item>
//         <Form.Item
//           name="taxablePartFormula"
//           label="Taxable Part Formula"
//           rules={[{ required: true, message: 'Please input the Taxable Part Formula!' }]}
//         >
//           <Input type="number" />
//         </Form.Item>
//         <Form.Item name="isBasic" label="Is Basic" valuePropName="checked">
//           <Switch />
//         </Form.Item>
//         {/* <Form.Item
//           name="attachments"
//           label="Attachments (PDF)"
//           rules={[{ required: false }]}
//         >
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

// export default EarningsForm;


// EarningsForm.js
import React from 'react';
import axios from 'axios';
import { Form, Input, Button, Switch, Select, message } from 'antd';

const EarningsForm = () => {
  const [form] = Form.useForm();

  const submitEarningsForm = async (values) => {
    try {
      const formData = new FormData();
      formData.append('description', values.description || '');
      formData.append('taxType', values.taxType || '');
      formData.append('taxablePartFormula', parseInt(values.taxablePartFormula) || 0);
      formData.append('isBasic', values.isBasic ? '1' : '0');

      console.log('Sending FormData:');
      for (let [key, value] of formData.entries()) {
        console.log(`${key}: ${value}`);
      }

      const response = await axios.post('http://localhost:5000/api/DataPush/earnings', formData, {
         headers: {
          'Content-Type': 'multipart/form-data',
        },
      });

      console.log('Response status:', response.status);
      console.log('Response data:', JSON.stringify(response.data, null, 2));
      form.resetFields();
      message.success('Earnings submitted successfully');
      return response.data;
    } catch (error) {
      console.error('Error sending data:', error.message);
      if (error.response) {
        console.error('Server response:', error.response.data);
        message.error(`Failed to submit earnings: ${error.response.data.error || 'Unknown error'} - ${error.response.data.details || 'Check backend logs'}`);
      } else {
        message.error('Network error: ' + error.message);
      }
      throw error;
    }
  };

  const onFinish = async (values) => {
    try {
      await submitEarningsForm(values);
    } catch (error) {
      console.error('Form submission failed:', error.message);
    }
  };

  return (
    <div className="form-container">
      <Form
        form={form}
        name="earnings"
        onFinish={onFinish}
        layout="vertical"
      >
        <Form.Item
          name="description"
          label="Description"
          rules={[{ required: true, message: 'Please input the Description!' }]}
        >
          <Input placeholder="e.g., BASIC SALARY" />
        </Form.Item>
        <Form.Item
          name="taxType"
          label="Tax Type"
          rules={[{ required: true, message: 'Please select the Tax Type!' }]}
        >
          <Select>
            <Select.Option value="taxable">Taxable</Select.Option>
            <Select.Option value="non-taxable">Non-Taxable</Select.Option>
            <Select.Option value="partially-taxable">Partially Taxable</Select.Option>
          </Select>
        </Form.Item>
        <Form.Item
          name="taxablePartFormula"
          label="Taxable Part Formula"
          rules={[{ required: true, message: 'Please input the Taxable Part Formula!' }]}
        >
          <Input type="number" placeholder="e.g., 0" />
        </Form.Item>
        <Form.Item name="isBasic" label="Is Basic" valuePropName="checked">
          <Switch />
        </Form.Item>
        <Form.Item>
          <Button type="primary" htmlType="submit">
            Submit
          </Button>
        </Form.Item>
      </Form>
    </div>
  );
};

export default EarningsForm;