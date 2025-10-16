import React from 'react';
import { Form, Input, Button, Upload, message, Select, DatePicker } from 'antd';
import { UploadOutlined } from '@ant-design/icons';
import axios from 'axios';

const OvertimeForm = () => {
  const [form] = Form.useForm();

  const onFinish = async (values) => {
    const formData = new FormData();
    formData.append('overtime', JSON.stringify(values));
    if (values.attachments) formData.append('attachments', values.attachments.file.originFileObj);

    try {
      const response = await axios.post('http://localhost:5000/api/DataPush/overtimes', formData, {
        headers: {
          'Content-Type': 'multipart/form-data',
        },
      });
      message.success(response.data.message || 'Overtime submitted successfully');
      form.resetFields();
    } catch (error) {
      message.error(error.response?.data?.message || 'Failed to process overtime');
    }
  };

  return (
    <div className="form-container">
      <Form
        form={form}
        name="overtime"
        onFinish={onFinish}
        layout="vertical"
      >
        <Form.Item name="employeeId" label="Employee ID" rules={[{ required: true, message: 'Please input the Employee ID!' }]}>
          <Input type="number" />
        </Form.Item>
        <Form.Item name="overtimeDate" label="Overtime Date" rules={[{ required: true, message: 'Please input the Overtime Date!' }]}>
          <DatePicker />
        </Form.Item>
        <Form.Item name="overtimeHours" label="Overtime Hours" rules={[{ required: true, message: 'Please input the Overtime Hours!' }]}>
          <Input type="number" step="0.01" />
        </Form.Item>
        <Form.Item name="overtimeRate" label="Overtime Rate" rules={[{ required: false }]}>
          <Input type="number" step="0.01" />
        </Form.Item>
        <Form.Item name="overtimeType" label="Overtime Type" rules={[{ required: false }]}>
          <Select>
            <Select.Option value="regular">Regular</Select.Option>
            <Select.Option value="holiday">Holiday</Select.Option>
          </Select>
        </Form.Item>
        <Form.Item name="approvalStatus" label="Approval Status" rules={[{ required: false }]}>
          <Select>
            <Select.Option value="pending">Pending</Select.Option>
            <Select.Option value="approved">Approved</Select.Option>
          </Select>
        </Form.Item>
        <Form.Item name="totalOvertimePay" label="Total Overtime Pay" rules={[{ required: false }]}>
          <Input type="number" step="0.01" />
        </Form.Item>
        <Form.Item name="attachments" label="Attachments" rules={[{ required: false }]}>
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

export default OvertimeForm;