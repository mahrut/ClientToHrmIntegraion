import { Layout, Menu } from "antd"
import { DashboardOutlined, FileTextOutlined, CheckCircleOutlined, UploadOutlined } from "@ant-design/icons"
import { Link } from "react-router-dom"
import "../App.css"

const { Sider } = Layout

function Sidebar() {
  return (
    <Sider width={240} className="custom-sidebar">
      <div className="sidebar-logo">
        <h2>HRM System</h2>
      </div>
      <Menu mode="inline" theme="dark" defaultSelectedKeys={["1"]} className="custom-menu">
        <Menu.Item key="1" icon={<DashboardOutlined />} className="custom-menu-item">
          <Link to="/">Dashboard</Link>
        </Menu.Item>
        <Menu.Item key="5" icon={<UploadOutlined />} className="custom-menu-item">
          <Link to="/initial-data-migration">Initial Data Migration</Link>
        </Menu.Item>
        <Menu.Item key="2" icon={<FileTextOutlined />} className="custom-menu-item">
          <Link to="/reports">Report Module</Link>
        </Menu.Item>
        <Menu.Item key="4" icon={<UploadOutlined />} className="custom-menu-item">
          <Link to="/data-push">Data Push Module</Link>
        </Menu.Item>
        <Menu.Item key="3" icon={<CheckCircleOutlined />} className="custom-menu-item">
          <Link to="/vouchers">Voucher Approval Module</Link>
        </Menu.Item>
      </Menu>
    </Sider>
  )
}

export default Sidebar