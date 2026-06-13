import { useEffect, useState } from "react";
import { getOverdueCheckouts } from "../../services/checkoutServices";

export const OverdueCheckouts = () => {
  const [checkouts, setCheckouts] = useState([]);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    // TODO: fetch overdue
    getOverdueCheckouts().then((checkoutsData) => {
      setCheckouts(checkoutsData);
      setLoading(false);
    });
  }, []);

  if (loading) return <div>Loading overdue checkouts...</div>;

  return (
    <div className="overdue-checkouts">
      <h2>Overdue Checkouts</h2>
      <p>Total overdue: {checkouts.length}</p>

      {/* TODO: checkouts w late fees */}
      <table className="overdue-table">
        <thead>
          <tr>
            <th>Patron</th>
            <th>Material</th>
            <th>Checkout Date</th>
            <th>Days Overdue</th>
            <th>Late Fee</th>
          </tr>
        </thead>
        <tbody>
          {checkouts.map((checkout) => (
            <tr key={checkout.id}>
              <td>
                {checkout.patron?.firstName} {checkout.patron?.lastName}
              </td>
              <td>{checkout.material?.materialName}</td>
              <td>{new Date(checkout.checkoutDate).toLocaleDateString()}</td>
              <td>
                {Math.floor(
                  (new Date() - new Date(checkout.checkoutDate)) /
                    (1000 * 60 * 60 * 24),
                ) - checkout.material?.materialType?.checkoutDays}
              </td>
              <td>
                {checkout.lateFee ? `$${checkout.lateFee.toFixed(2)}` : "$0.00"}
              </td>
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  );
};
