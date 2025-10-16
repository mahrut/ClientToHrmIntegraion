// import React from 'react';
// import { Upload, Button, message } from 'antd';
// import { UploadOutlined } from '@ant-design/icons';
// import axios from 'axios';

// const FileUpload = ({ accept }) => {
//   const onChange = async ({ file }) => {
//     const formData = new FormData();
//     formData.append('file', file.originFileObj);

//     try {
//       const response = await axios.post('http://localhost:5000/api/DataPush/employees/initial-migration', formData, {
//         headers: {
//           'Content-Type': 'multipart/form-data',
//         },
//       });
//       message.success(response.data.message || 'File uploaded successfully');
//     } catch (error) {
//       message.error(error.response?.data?.message || 'Failed to upload file');
//     }
//   };

//   return (
//     <Upload
//       accept={accept}
//       beforeUpload={() => false}
//       onChange={onChange}
//       maxCount={1}
//     >
//       <Button icon={<UploadOutlined />}>Upload File</Button>
//     </Upload>
//   );
// };

// export default FileUpload;


import React from 'react';
import { Upload, Button, message } from 'antd';
import { UploadOutlined } from '@ant-design/icons';
import axios from 'axios';

const FileUpload = ({ accept }) => {
  const onChange = async ({ file }) => {
    const formData = new FormData();
    formData.append('file', file.originFileObj);

    try {
      const response = await axios.post('http://localhost:5000/api/DataPush/EmployeeMaster', formData, {
        headers: {
          'Content-Type': 'multipart/form-data',
        },
      });
      message.success(response.data.message || 'File uploaded successfully');
    } catch (error) {
      console.error('Error uploading file:', error.message, error.response?.data);
      message.error(error.response?.data?.message || 'Failed to upload file');
    }
  };

  return (
    <Upload
      accept={accept}
      beforeUpload={() => false}
      onChange={onChange}
      maxCount={1}
    >
      <Button icon={<UploadOutlined />}>Upload File</Button>
    </Upload>
  );
};

export default FileUpload;