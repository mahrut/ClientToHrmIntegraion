 import React from 'react';
import { BrowserRouter as Router, Routes, Route } from 'react-router-dom';
import { Layout } from 'antd';
import Sidebar from './components/Sidebar';
import Dashboard from './pages/Dashboard';
import ReportModule from './pages/ReportModule';
import VoucherApprovalModule from './pages/VoucherApprovalModule';
import DataPushModule from './pages/DataPushModule';
import InitialDataMigrationModule from './pages/InitialDataMigrationModule';
import InitialMigrationForm from './pages/forms/InitialMigrationForm';
import TerminationForm from './pages/forms/TerminationForm';
import RecruitmentForm from './pages/forms/RecruitmentForm';
import WorkingDaysForm from './pages/forms/WorkingDaysForm';
import OvertimeForm from './pages/forms/OvertimeForm';
import PenaltyForm from './pages/forms/PenaltyForm';
import PromotionForm from './pages/forms/PromotionForm';
import BonusForm from './pages/forms/BonusForm';
import EarningsForm from './pages/forms/EarningsForm';
import DeductionsForm from './pages/forms/DeductionsForm';
import EmployeeListReport from './pages/reports/EmployeeListReport';
import AttendanceReport from './pages/reports/AttendanceReport';
import BenefitsDeductionsReport from './pages/reports/BenefitsDeductionsReport';
import SalaryReconciliationReport from './pages/reports/SalaryReconciliationReport';
import VoucherApproval from './pages/vouchers/VoucherApproval';
import BonusList from './pages/lists/BonusList';
import DeductionsList from './pages/lists/DeductionsList';
import EarningsList from './pages/lists/EarningsList';
import EmployeeBasicList from './pages/lists/EmployeeBasicList';
import OvertimeList from './pages/lists/OvertimeList';
import PenaltyList from './pages/lists/PenaltyList';
import PromotionList from './pages/lists/PromotionList';
import RecruitmentList from './pages/lists/RecruitmentList';
import TerminationList from './pages/lists/TerminationList';
import WorkingDaysList from './pages/lists/WorkingDaysList';
import './App.css';

const { Content } = Layout;

const App = () => {
  return (
    <Router>
      <Layout style={{ minHeight: '100vh' }}>
        <Sidebar />
        <Layout>
          <Content style={{ padding: '50px' }}>
            <Routes>
              <Route path="/" element={<Dashboard />} />
              <Route path="/reports" element={<ReportModule />} />
              <Route path="/vouchers" element={<VoucherApprovalModule />} />
              <Route path="/data-push" element={<DataPushModule />} />
              <Route path="/initial-data-migration" element={<InitialDataMigrationModule />} />
              <Route path="/initial-data-migration/basic" element={<InitialMigrationForm />} />
              <Route path="/initial-data-migration/earnings" element={<EarningsForm />} />
              <Route path="/initial-data-migration/deductions" element={<DeductionsForm />} />
              <Route path="/data-push/termination" element={<TerminationForm />} />
              <Route path="/data-push/recruitment" element={<RecruitmentForm />} />
              <Route path="/data-push/working-days" element={<WorkingDaysForm />} />
              <Route path="/data-push/overtime" element={<OvertimeForm />} />
              <Route path="/data-push/penalty" element={<PenaltyForm />} />
              <Route path="/data-push/promotion" element={<PromotionForm />} />
              <Route path="/data-push/bonus" element={<BonusForm />} />
              <Route path="/data-push/earnings" element={<EarningsForm />} />
              <Route path="/data-push/deductions" element={<DeductionsForm />} />
              <Route path="/reports/employee-list" element={<EmployeeListReport />} />
              <Route path="/reports/attendance" element={<AttendanceReport />} />
              <Route path="/reports/benefits-deductions" element={<BenefitsDeductionsReport />} />
              <Route path="/reports/salary-reconciliation" element={<SalaryReconciliationReport />} />
              <Route path="/vouchers/approve/:type" element={<VoucherApproval />} />
              <Route path="/data-push/bonus-list" element={<BonusList />} />
              <Route path="/data-push/deductions-list" element={<DeductionsList />} />
              <Route path="/data-push/earnings-list" element={<EarningsList />} />
              <Route path="/initial-data-migration/basic-list" element={<EmployeeBasicList />} />
              <Route path="/data-push/overtime-list" element={<OvertimeList />} />
              <Route path="/data-push/penalty-list" element={<PenaltyList />} />
              <Route path="/data-push/promotion-list" element={<PromotionList />} />
              <Route path="/data-push/recruitment-list" element={<RecruitmentList />} />
              <Route path="/data-push/termination-list" element={<TerminationList />} />
              <Route path="/data-push/working-days-list" element={<WorkingDaysList />} />
            </Routes>
          </Content>
        </Layout>
        </Layout>
      </Router>
    );
};

export default App;