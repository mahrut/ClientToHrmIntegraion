import React, { useEffect, useState } from 'react';
import { useParams } from 'react-router-dom';
import { Form, Input, Button, Select, message } from 'antd';
import api from '../../services/api';

const { TextArea } = Input;

function VoucherApproval() {
  const { type } = useParams();
  const [vouchers, setVouchers] = useState([]);
  const [form] = Form.useForm();

  useEffect(() => {
    api.get(`/voucher?type=${type}`).then(res => setVouchers(res.data));
  }, [type]);

  const handleApprove = async (values) => {
    try {
      await api.post(`/voucher/approve/${values.voucherId}`, values);
      message.success('Approved');
      // Refresh vouchers
      api.get(`/voucher?type=${type}`).then(res => setVouchers(res.data));
    } catch (error) {
      message.error('Approval failed');
    }
  };

  const handleReject = async (values) => {
    try {
      await api.post(`/voucher/reject/${values.voucherId}`, values);
      message.success('Rejected');
      // Refresh
      api.get(`/voucher?type=${type}`).then(res => setVouchers(res.data));
    } catch (error) {
      message.error('Rejection failed');
    }
  };

  return (
    <div>
      <Form form={form} layout="vertical">
        <Form.Item name="voucherId" label="Select Voucher" rules={[{ required: true }]}>
          <Select>
            {vouchers.map(v => <Select.Option key={v.Id} value={v.Id}>{`ID: ${v.Id} - Status: ${v.Status}`}</Select.Option>)}
          </Select>
        </Form.Item>
        <Form.Item name="Comments" label="Comments">
          <TextArea />
        </Form.Item>
        <Form.Item name="ApprovedBy" label="Approved By" rules={[{ required: true }]}>
          <Input />
        </Form.Item>
        <Button type="primary" onClick={() => form.submit(handleApprove)}>Approve</Button>
        <Button danger style={{ marginLeft: 8 }} onClick={() => form.submit(handleReject)}>Reject</Button>
      </Form>
    </div>
  );
}

export default VoucherApproval;