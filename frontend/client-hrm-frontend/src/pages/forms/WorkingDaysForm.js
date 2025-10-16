import React from 'react';
import { Form, Input, Button, Upload, message } from 'antd';
import { UploadOutlined } from '@ant-design/icons';
import axios from 'axios';

const WorkingDaysForm = () => {
  const [form] = Form.useForm();

  const onFinish = async (values) => {
    const formData = new FormData();
    formData.append('workingDays', JSON.stringify(values));
    if (values.attachments) formData.append('attachments', values.attachments.file.originFileObj);

    try {
      const response = await axios.post('http://localhost:5000/api/DataPush/working-days', formData, {
        headers: {
          'Content-Type': 'multipart/form-data',
        },
      });
      message.success(response.data.message || 'Working days submitted successfully');
      form.resetFields();
    } catch (error) {
      message.error(error.response?.data?.message || 'Failed to process working days');
    }
  };

  return (
    <div className="form-container">
      <Form
        form={form}
        name="working-days"
        onFinish={onFinish}
        layout="vertical"
      >
        <Form.Item name="employeeId" label="Employee ID" rules={[{ required: true, message: 'Please input the Employee ID!' }]}>
          <Input type="number" />
        </Form.Item>
        <Form.Item name="payPeriod" label="Pay Period" rules={[{ required: true, message: 'Please input the Pay Period!' }]}>
          <Input />
        </Form.Item>
        <Form.Item name="daysWorked" label="Days Worked" rules={[{ required: true, message: 'Please input the Days Worked!' }]}>
          <Input type="number" />
        </Form.Item>
        <Form.Item name="totalWorkingDays" label="Total Working Days" rules={[{ required: false }]}>
          <Input type="number" />
        </Form.Item>
        <Form.Item name="absentDays" label="Absent Days" rules={[{ required: false }]}>
          <Input type="number" />
        </Form.Item>
        <Form.Item name="leaveTaken" label="Leave Taken" rules={[{ required: false }]}>
          <Input type="number" />
        </Form.Item>
        <Form.Item name="holidaysObserved" label="Holidays Observed" rules={[{ required: false }]}>
          <Input type="number" />
        </Form.Item>
        <Form.Item name="shiftDetails" label="Shift Details" rules={[{ required: false }]}>
          <Input />
        </Form.Item>
        <Form.Item name="remoteWorkDays" label="Remote Work Days" rules={[{ required: false }]}>
          <Input type="number" />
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

export default WorkingDaysForm;