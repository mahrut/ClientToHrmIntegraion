import React from 'react';
import { Form, Input, Button, Upload, message, DatePicker } from 'antd';
import { UploadOutlined } from '@ant-design/icons';
import axios from 'axios';

const PromotionForm = () => {
  const [form] = Form.useForm();

  const onFinish = async (values) => {
    const formData = new FormData();
    formData.append('promotion', JSON.stringify(values));
    if (values.promotionLetter) formData.append('promotionLetter', values.promotionLetter.file.originFileObj);

    try {
      const response = await axios.post('http://localhost:5000/api/DataPush/promotions', formData, {
        headers: {
          'Content-Type': 'multipart/form-data',
        },
      });
      message.success(response.data.message || 'Promotion submitted successfully');
      form.resetFields();
    } catch (error) {
      message.error(error.response?.data?.message || 'Failed to process promotion');
    }
  };

  return (
    <div className="form-container">
      <Form
        form={form}
        name="promotion"
        onFinish={onFinish}
        layout="vertical"
      >
        <Form.Item name="employeeId" label="Employee ID" rules={[{ required: true, message: 'Please input the Employee ID!' }]}>
          <Input type="number" />
        </Form.Item>
        <Form.Item name="newJobTitle" label="New Job Title" rules={[{ required: true, message: 'Please input the New Job Title!' }]}>
          <Input />
        </Form.Item>
        <Form.Item name="promotionDate" label="Promotion Date" rules={[{ required: true, message: 'Please input the Promotion Date!' }]}>
          <DatePicker />
        </Form.Item>
        <Form.Item name="newSalary" label="New Salary" rules={[{ required: false }]}>
          <Input type="number" step="0.01" />
        </Form.Item>
        <Form.Item name="departmentChange" label="Department Change" rules={[{ required: false }]}>
          <Input />
        </Form.Item>
        <Form.Item name="promotionLetter" label="Promotion Letter" rules={[{ required: false }]}>
          <Upload beforeUpload={() => false} maxCount={1} accept=".pdf">
            <Button icon={<UploadOutlined />}>Click to Upload</Button>
          </Upload>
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

export default PromotionForm;