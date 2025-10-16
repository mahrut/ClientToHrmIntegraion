import React from 'react';
import CardList from '../components/CardList';

function ReportModule() {
  return (
    <div>
      <CardList title="Payroll Sheet" description="View employee Payroll Sheet details" link="/reports/employee-list" />
      <CardList title="Payroll Slip" description="View employee Payroll Slip" link="/reports/attendance" />
      <CardList title="Employee List and Status" description="View employee details" link="/reports/employee-list" />
      <CardList title="Employee Attendance Report" description="Attendance summary" link="/reports/attendance" />
      <CardList title="Benefits and Deductions Report" description="Earnings and deductions" link="/reports/benefits-deductions" />
      <CardList title="Salary Reconciliation Report" description="Expected vs actual payroll" link="/reports/salary-reconciliation" />
    </div>
  );
}
export default ReportModule;