// import React from 'react';
// import CardList from '../components/CardList';

// function InitialDataMigrationModule() {
//   return (
//     <div>
//       <CardList title="Employee Basic Data" description="Upload employee basic data" link=" " />
//       <CardList title="Employee Earnings and Benefits" description="Submit earnings and benefits details" link="/initial-data-migration/earnings" />
//       <CardList title="Employee Deductions" description="Submit deductions details" link="/initial-data-migration/deductions" />
//     </div>
//   );
// }

// export default InitialDataMigrationModule;

import React from 'react'; 
import CardList from '../components/CardList';

function InitialDataMigrationModule() {
  return (
    <div>
      <CardList title="Employee Basic Data" description="View and manage employee basic data" link="/initial-data-migration/basic-list" />
      <CardList title="Employee Earnings and Benefits" description="View and manage earnings and benefits details" link="/data-push/earnings-list" />
      <CardList title="Employee Deductions" description="View and manage deductions details" link="/data-push/deductions-list" />
    </div>
  );
}

export default InitialDataMigrationModule;