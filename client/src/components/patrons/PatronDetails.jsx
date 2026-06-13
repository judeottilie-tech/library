import { useEffect, useState } from "react";
import { useParams, Link } from "react-router-dom";
import { getPatronById } from "../../services/patronsService";

export const PatronDetails = () => {
  const { id } = useParams();
  const [patron, setPatron] = useState(null);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    // TODO: fetch patron by id
    getPatronById(id).then((patronData) => {
      setPatron(patronData);
      setLoading(false);
    });
  }, [id]);

  if (loading) return <div>Loading patron details...</div>;
  if (!patron) return <div>Patron not found</div>;

  return (
    <>
      <div className="patron-details">
        <h2>
          {patron.firstName} {patron.lastName}
        </h2>
        {/* TODO: display patron info */}
        <div className="patron-info">
          <p>
            <strong>Email:</strong> {patron.email}
          </p>
          <p>
            <strong>Address:</strong> {patron.address}
          </p>
          <p>
            <strong>Status:</strong> {patron.isActive ? "Active" : "Inactive"}
          </p>
        </div>

        {/* TODO: show late fee balance */}
        {patron.balance ? (
          <div className="patron-balance">
            <p>
              <strong>Outstanding Balance:</strong> ${patron.balance.toFixed(2)}
            </p>
          </div>
        ) : (
          <p>No outstanding fees</p>
        )}

        {/* TODO: patrons checkouts */}
        <div className="patron-checkouts">
          <h3>Checkouts</h3>
          {patron.checkouts && patron.checkouts.length > 0 ? (
            <ul>
              {patron.checkouts.map((checkout) => (
                <li key={checkout.id}>
                  {/* TODO: checkout details */}
                  <span>{checkout.material?.materialName}</span>
                  <span>{checkout.checkoutDate}</span>
                  <span>
                    {checkout.returnDate ? checkout.returnDate : "Not returned"}
                  </span>
                  {checkout.lateFee && (
                    <span>Late fee: ${checkout.lateFee}</span>
                  )}
                </li>
              ))}
            </ul>
          ) : (
            <p>No checkouts</p>
          )}
        </div>

        {/* TODO: buttons */}
        <div className="patron-actions">
          <Link to={`/patrons/${id}/edit`} className="btn btn-secondary">
            Edit
          </Link>
          <Link to="/patrons" className="btn btn-secondary">
            Back to Patrons
          </Link>
        </div>
      </div>
    </>
  );
};
