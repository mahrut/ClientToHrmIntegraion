// import React from 'react';
// import { Card, Button } from 'antd';
// import { Link } from 'react-router-dom';

// function CardList({ title, description, link, icon = null, buttonText = `Go to ${title}` }) {
//   return (
//     <Card
//       title={
//         <span className="flex items-center">
//           {icon && <span className="mr-2">{icon}</span>}
//           {title}
//         </span>
//       }
//       className="w-full max-w-sm mx-4 my-4 shadow-lg hover:shadow-xl transition-shadow duration-200"
//       role="region"
//       aria-label={`${title} card`}
//     >
//       <p className="text-gray-600 mb-4">{description}</p>
//       <Link to={link} aria-label={`Navigate to ${title}`}>
//         <Button type="primary" className="bg-blue-500 hover:bg-blue-600">
//           {buttonText}
//         </Button>
//       </Link>
//     </Card>
//   );
// }

// export default CardList;



import React from 'react';
import { Card, Button } from 'antd';
import { Link } from 'react-router-dom';
import "../index.css"

function CardList({ title, description, link, icon = null, buttonText = `View ${title} List` }) {
  return (
    <Card
      title={
        <span className="flex items-center">
          {icon && <span className="mr-2">{icon}</span>}
          {title}
        </span>
      }
      className="w-full max-w-sm mx-4 my-4 shadow-lg hover:shadow-xl transition-shadow duration-200"
      role="region"
      aria-label={`${title} card`}
    >
      <p className="text-gray-600 mb-4">{description}</p>
      <Link to={link} aria-label={`Navigate to ${title} List`}>
        <Button type="primary" className="bg-blue-500 hover:bg-blue-600">
          {buttonText}
        </Button>
      </Link>
    </Card>
  );
}

export default CardList;