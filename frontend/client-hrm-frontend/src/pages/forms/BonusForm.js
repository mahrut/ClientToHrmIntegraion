import React from 'react';
import { Form, Input, Button, Upload, message, DatePicker } from 'antd';
import { UploadOutlined } from '@ant-design/icons';
import axios from 'axios';

const { TextArea } = Input;

const BonusForm = () => {
  const [form] = Form.useForm();

  const onFinish = async (values) => {
    const formData = new FormData();
    formData.append('bonus', JSON.stringify(values));
    if (values.bonusLetter) formData.append('bonusLetter', values.bonusLetter.file.originFileObj);

    try {
      const response = await axios.post('http://localhost:5000/api/DataPush/bonuses', formData, {
        headers: {
          'Content-Type': 'multipart/form-data',
        },
      });
      message.success(response.data.message || 'Bonus submitted successfully');
      form.resetFields();
    } catch (error) {
      message.error(error.response?.data?.message || 'Failed to process bonus');
    }
  };

  return (
    <div className="form-container">
      <Form
        form={form}
        name="bonus"
        onFinish={onFinish}
        layout="vertical"
      >
        <Form.Item name="employeeId" label="Employee ID" rules={[{ required: true, message: 'Please input the Employee ID!' }]}>
          <Input type="number" />
        </Form.Item>
        <Form.Item name="bonusAmount" label="Bonus Amount" rules={[{ required: true, message: 'Please input the Bonus Amount!' }]}>
          <Input type="number" step="0.01" />
        </Form.Item>
        <Form.Item name="bonusReason" label="Bonus Reason" rules={[{ required: true, message: 'Please input the Bonus Reason!' }]}>
          <Input />
        </Form.Item>
        <Form.Item name="bonusDate" label="Bonus Date" rules={[{ required: false }]}>
          <DatePicker />
        </Form.Item>
        <Form.Item name="bonusLetter" label="Bonus Letter" rules={[{ required: false }]}>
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

export default BonusForm;