import React from 'react';
import { Form, Input, Button, Upload, message, DatePicker } from 'antd';
import { UploadOutlined } from '@ant-design/icons';
import axios from 'axios';

const { TextArea } = Input;

const RecruitmentForm = () => {
  const [form] = Form.useForm();

  const onFinish = async (values) => {
    const formData = new FormData();
    formData.append('recruitment', JSON.stringify(values));
    if (values.recruitmentLetter) formData.append('recruitmentLetter', values.recruitmentLetter.file.originFileObj);

    try {
      const response = await axios.post('http://localhost:5000/api/DataPush/recruitments', formData, {
        headers: {
          'Content-Type': 'multipart/form-data',
        },
      });
      message.success(response.data.message || 'Recruitment submitted successfully');
      form.resetFields();
    } catch (error) {
      message.error(error.response?.data?.message || 'Failed to process recruitment');
    }
  };

  return (
    <div className="form-container">
      <Form
        form={form}
        name="recruitment"
        onFinish={onFinish}
        layout="vertical"
      >
        <Form.Item name="fullName" label="Full Name" rules={[{ required: true, message: 'Please input the Full Name!' }]}>
          <Input />
        </Form.Item>
        <Form.Item name="jobTitle" label="Job Title" rules={[{ required: true, message: 'Please input the Job Title!' }]}>
          <Input />
        </Form.Item>
        <Form.Item name="department" label="Department" rules={[{ required: true, message: 'Please input the Department!' }]}>
          <Input />
        </Form.Item>
        <Form.Item name="startDate" label="Start Date" rules={[{ required: true, message: 'Please input the Start Date!' }]}>
          <DatePicker />
        </Form.Item>
        <Form.Item name="salary" label="Salary" rules={[{ required: true, message: 'Please input the Salary!' }]}>
          <Input type="number" step="0.01" />
        </Form.Item>
        <Form.Item name="dateOfBirth" label="Date of Birth" rules={[{ required: false }]}>
          <DatePicker />
        </Form.Item>
        <Form.Item name="contactInformation" label="Contact Information" rules={[{ required: false }]}>
          <Input />
        </Form.Item>
        <Form.Item name="employmentType" label="Employment Type" rules={[{ required: false }]}>
          <Input />
        </Form.Item>
        <Form.Item name="probationPeriod" label="Probation Period" rules={[{ required: false }]}>
          <Input />
        </Form.Item>
        <Form.Item name="reportingManager" label="Reporting Manager" rules={[{ required: false }]}>
          <Input />
        </Form.Item>
        <Form.Item name="qualifications" label="Qualifications" rules={[{ required: false }]}>
          <TextArea />
        </Form.Item>
        <Form.Item name="bankDetails" label="Bank Details" rules={[{ required: false }]}>
          <TextArea />
        </Form.Item>
        <Form.Item name="taxId" label="Tax ID" rules={[{ required: false }]}>
          <Input />
        </Form.Item>
        <Form.Item name="emergencyContact" label="Emergency Contact" rules={[{ required: false }]}>
          <Input />
        </Form.Item>
        <Form.Item name="recruitmentLetter" label="Recruitment Letter" rules={[{ required: false }]}>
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

export default RecruitmentForm;