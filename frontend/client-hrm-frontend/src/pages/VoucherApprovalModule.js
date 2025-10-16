import React from 'react';
import CardList from '../components/CardList';

function VoucherApprovalModule() {
  return (
    <div>
      <CardList title="Payroll data Approval" link="/vouchers/approve/InitialMigration" />
      <CardList title="Payroll Sheet Approval" link="/vouchers/approve/Termination" />
      <CardList title="Data Migrated Approval" link="/vouchers/approve/Recruitment" />
      <CardList title="Staff WorkingDays Approval" link="/vouchers/approve/WorkingDays" />
      <CardList title="Staff OverTime Approval " link="/vouchers/approve/Overtime" />
    </div>
  );
}

export default VoucherApprovalModule;