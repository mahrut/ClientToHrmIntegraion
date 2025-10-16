import React from 'react';
import { Form, Input, Button, Upload, Select, message, DatePicker } from 'antd';
import { UploadOutlined } from '@ant-design/icons';
import axios from 'axios';

const { TextArea } = Input;
const { Option } = Select;

const TerminationForm = () => {
  const [form] = Form.useForm();

  const onFinish = async (values) => {
    const formData = new FormData();
    formData.append('termination', JSON.stringify(values));
    if (values.terminationLetter) formData.append('terminationLetter', values.terminationLetter.file.originFileObj);

    try {
      const response = await axios.post('http://localhost:5000/api/DataPush/terminations', formData, {
        headers: {
          'Content-Type': 'multipart/form-data',
        },
      });
      message.success(response.data.message || 'Termination submitted successfully');
      form.resetFields();
    } catch (error) {
      message.error(error.response?.data?.message || 'Failed to process termination');
    }
  };

  return (
    <div className="form-container">
      <Form
        form={form}
        name="termination"
        onFinish={onFinish}
        layout="vertical"
      >
        <Form.Item name="employeeId" label="Employee ID" rules={[{ required: true, message: 'Please input the Employee ID!' }]}>
          <Input type="number" />
        </Form.Item>
        <Form.Item name="fullName" label="Full Name" rules={[{ required: true, message: 'Please input the Full Name!' }]}>
          <Input />
        </Form.Item>
        <Form.Item name="terminationDate" label="Termination Date" rules={[{ required: true, message: 'Please input the Termination Date!' }]}>
          <DatePicker />
        </Form.Item>
        <Form.Item name="reason" label="Reason for Termination" rules={[{ required: true, message: 'Please select the Reason!' }]}>
          <Select>
            <Option value="Resignation">Resignation</Option>
            <Option value="Dismissal">Dismissal</Option>
            <Option value="Layoff">Layoff</Option>
            <Option value="Retirement">Retirement</Option>
            <Option value="Mutual Agreement">Mutual Agreement</Option>
          </Select>
        </Form.Item>
        <Form.Item name="lastWorkingDay" label="Last Working Day" rules={[{ required: true, message: 'Please input the Last Working Day!' }]}>
          <DatePicker />
        </Form.Item>
        <Form.Item name="noticePeriodServed" label="Notice Period Served" rules={[{ required: true, message: 'Please input the Notice Period!' }]}>
          <Input />
        </Form.Item>
        <Form.Item name="severancePay" label="Severance Pay Amount" rules={[{ required: false }]}>
          <Input type="number" step="0.01" />
        </Form.Item>
        <Form.Item name="unusedLeaveBalance" label="Unused Leave Balance" rules={[{ required: false }]}>
          <Input type="number" />
        </Form.Item>
        <Form.Item name="outstandingDues" label="Outstanding Dues" rules={[{ required: false }]}>
          <Input type="number" step="0.01" />
        </Form.Item>
        <Form.Item name="benefitsTerminationDetails" label="Benefits Termination Details" rules={[{ required: false }]}>
          <Input />
        </Form.Item>
        <Form.Item name="rehireEligibility" label="Rehire Eligibility" valuePropName="checked" rules={[{ required: false }]}>
          <Input type="checkbox" />
        </Form.Item>
        <Form.Item name="terminationLetter" label="Termination Letter (PDF)" rules={[{ required: true, message: 'Please upload the Termination Letter!' }]}>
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

export default TerminationForm;