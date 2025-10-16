import React from 'react';
import { Form, Input, DatePicker, Select, Upload, Button, message } from 'antd';
import { UploadOutlined } from '@ant-design/icons';

const { Option } = Select;
const { TextArea } = Input;

function DataForm({ fields, onSubmit, isBulk = false }) {
  const [form] = Form.useForm();

  const handleSubmit = async (values) => {
    const formData = new FormData();
    Object.keys(values).forEach(key => {
      if (values[key] && values[key].fileList) {
        formData.append(key, values[key].fileList[0].originFileObj);
      } else {
        formData.append(key, values[key]);
      }
    });
    try {
      await onSubmit(formData);
      message.success('Submitted successfully');
      form.resetFields();
    } catch (error) {
      message.error('Submission failed');
    }
  };

  return (
    <Form form={form} onFinish={handleSubmit} layout="vertical">
      {fields.map(field => (
        <Form.Item key={field.name} name={field.name} label={field.label} rules={[{ required: field.required, message: `${field.label} is required` }]}>
          {field.type === 'date' ? <DatePicker style={{ width: '100%' }} /> :
           field.type === 'select' ? <Select>{field.options.map(opt => <Option key={opt} value={opt}>{opt}</Option>)}</Select> :
           field.type === 'number' ? <Input type="number" /> :
           field.type === 'textarea' ? <TextArea /> :
           field.type === 'file' ? <Upload name={field.name} beforeUpload={() => false}><Button icon={<UploadOutlined />}>Upload {field.label}</Button></Upload> :
           <Input />}
        </Form.Item>
      ))}
      <Form.Item>
        <Button type="primary" htmlType="submit">Submit</Button>
      </Form.Item>
    </Form>
  );
}

export default DataForm;