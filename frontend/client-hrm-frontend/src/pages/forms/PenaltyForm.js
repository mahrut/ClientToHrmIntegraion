import React from 'react';
import { Form, Input, Button, Upload, message, DatePicker, Select } from 'antd';
import { UploadOutlined } from '@ant-design/icons';
import axios from 'axios';

const { TextArea } = Input;

const PenaltyForm = () => {
  const [form] = Form.useForm();

  const onFinish = async (values) => {
    const formData = new FormData();
    formData.append('penalty', JSON.stringify(values));
    if (values.penaltyLetter) formData.append('penaltyLetter', values.penaltyLetter.file.originFileObj);

    try {
      const response = await axios.post('http://localhost:5000/api/DataPush/penalties', formData, {
        headers: {
          'Content-Type': 'multipart/form-data',
        },
      });
      message.success(response.data.message || 'Penalty submitted successfully');
      form.resetFields();
    } catch (error) {
      message.error(error.response?.data?.message || 'Failed to process penalty');
    }
  };

  return (
    <div className="form-container">
      <Form
        form={form}
        name="penalty"
        onFinish={onFinish}
        layout="vertical"
      >
        <Form.Item name="employeeId" label="Employee ID" rules={[{ required: true, message: 'Please input the Employee ID!' }]}>
          <Input type="number" />
        </Form.Item>
        <Form.Item name="penaltyDate" label="Penalty Date" rules={[{ required: true, message: 'Please input the Penalty Date!' }]}>
          <DatePicker />
        </Form.Item>
        <Form.Item name="penaltyAmount" label="Penalty Amount" rules={[{ required: true, message: 'Please input the Penalty Amount!' }]}>
          <Input type="number" step="0.01" />
        </Form.Item>
        <Form.Item name="reason" label="Reason" rules={[{ required: true, message: 'Please input the Reason!' }]}>
          <TextArea />
        </Form.Item>
        <Form.Item name="penaltyType" label="Penalty Type" rules={[{ required: false }]}>
          <Input />
        </Form.Item>
        <Form.Item name="penaltyDuration" label="Penalty Duration" rules={[{ required: false }]}>
          <Input />
        </Form.Item>
        <Form.Item name="appealStatus" label="Appeal Status" rules={[{ required: false }]}>
          <Select>
            <Select.Option value="pending">Pending</Select.Option>
            <Select.Option value="approved">Approved</Select.Option>
            <Select.Option value="rejected">Rejected</Select.Option>
          </Select>
        </Form.Item>
        <Form.Item name="supportingEvidence" label="Supporting Evidence" rules={[{ required: false }]}>
          <TextArea />
        </Form.Item>
        <Form.Item name="penaltyLetter" label="Penalty Letter" rules={[{ required: false }]}>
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

export default PenaltyForm;