import { useEffect, useState } from "react";
import { getCheckouts, returnCheckout } from "../../service/checkoutService";

export const CheckoutsList = () => {
  const [checkouts, setCheckouts] = useState([]);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    // TODO: fetch
    fetchCheckouts();
  }, []);

  const fetchCheckouts = () => {
    setLoading(true);
    getCheckouts().then((checkoutsData) => {
      setCheckouts(checkoutsData);
      setLoading(false);
    });
  };

  const handleReturn = (checkoutId) => {
    // TODO: return checkout + refresh
    returnCheckout(checkoutId).then(() => {
      fetchCheckouts();
    });
  };

  if (loading) return <div>Loading checkouts...</div>;

  return (
    <div className="checkouts-list">
      <h2>All Checkouts</h2>

      {/* TODO: Display checkouts */}
      <table className="checkouts-table">
        <thead>
          <tr>
            <th>Patron</th>
            <th>Material</th>
            <th>Checkout Date</th>
            <th>Return Date</th>
            <th>Actions</th>
          </tr>
        </thead>
        <tbody>
          {checkouts.map((checkout) => (
            <tr key={checkout.id}>
              <td>
                {checkout.patron?.firstName} {checkout.patron?.lastName}
              </td>
              <td>{checkout.material?.materialName || "N/A"}</td>
              <td>{new Date(checkout.checkoutDate).toLocaleDateString()}</td>
              <td>
                {checkout.returnDate
                  ? new Date(checkout.returnDate).toLocaleDateString()
                  : "Not Returned"}
              </td>
              <td>
                {!checkout.returnDate && (
                  <button
                    className="btn btn-info"
                    onClick={() => handleReturn(checkout.id)}
                  >
                    Return
                  </button>
                )}
              </td>
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  );
};
