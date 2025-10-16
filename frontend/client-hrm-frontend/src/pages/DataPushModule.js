// import React from 'react';
// import CardList from '../components/CardList';

// function DataPushModule() {
//   return (
//     <div>
//       <CardList title="Recruitment" description="Add new hires" link="/data-push/recruitment" />
//       <CardList title="Termination" description="Submit termination details" link="/data-push/termination" />
//       <CardList title="Working Days" description="Submit attendance data" link="/data-push/working-days" />
//       <CardList title="Overtime Details" description="Submit overtime records" link="/data-push/overtime" />
//       <CardList title="Penalty" description="Submit penalty details" link="/data-push/penalty" />
//       <CardList title="Promotions" description="Submit promotion details" link="/data-push/promotion" />
//       <CardList title="Bonuses/Additional Payments" description="Submit bonus details" link="/data-push/bonus" />
//       <CardList title="Earnings" description="Submit earnings details" link="/data-push/earnings" />
//       <CardList title="Deductions" description="Submit deductions details" link="/data-push/deductions" />
//     </div>
//   );
// }

// export default DataPushModule;



import React from 'react';
import CardList from '../components/CardList';

function DataPushModule() {
  return (
    <div>
      <CardList title="Recruitment" description="Add new hires" link="/data-push/recruitment" />
      <CardList title="Termination" description="Submit termination details" link="/data-push/termination" />
      <CardList title="Working Days" description="Submit attendance data" link="/data-push/working-days" />
      <CardList title="Overtime Details" description="Submit overtime records" link="/data-push/overtime" />
      <CardList title="Penalty" description="Submit penalty details" link="/data-push/penalty" />
      <CardList title="Promotions" description="Submit promotion details" link="/data-push/promotion" />
      <CardList title="Bonuses/Additional Payments" description="Submit bonus details" link="/data-push/bonus" />
      <CardList title="Earnings" description="View and manage earnings details" link="/data-push/earnings-list" />
      <CardList title="Deductions" description="View and manage deductions details" link="/data-push/deductions-list" />
    </div>
  );
}

export default DataPushModule;