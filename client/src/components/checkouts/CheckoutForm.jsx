import { useState } from "react";
import { useParams, useNavigate } from "react-router-dom";
import { createCheckout } from "../../services/checkoutService";

export const CheckoutForm = () => {
  const { materialId } = useParams();
  const navigate = useNavigate();
  const [patronId, setPatronId] = useState("");
  const [loading, setLoading] = useState(false);

  const handleSubmit = (event) => {
    event.preventDefault();

    if (!patronId) {
      alert("Please enter a patron ID");
      return;
    }

    setLoading(true);
    // TODO: Create checkout
    createCheckout({
      materialId: parseInt(materialId),
      patronId: parseInt(patronId),
    })
      .then(() => {
        navigate("/checkouts");
      })
      .catch((error) => {
        alert("Error creating checkout: " + error);
        setLoading(false);
      });
  };

  return (
    <form onSubmit={handleSubmit} className="checkout-form">
      <h2>Check Out Material</h2>
      <p>Material ID: {materialId}</p>

      <fieldset>
        <div className="form-group">
          <label>Patron ID</label>
          <input
            type="number"
            value={patronId}
            onChange={(e) => setPatronId(e.target.value)}
            placeholder="Enter patron ID"
          />
        </div>
      </fieldset>

      <fieldset>
        <div className="form-group">
          <button type="submit" className="btn btn-info" disabled={loading}>
            {loading ? "Creating..." : "Create Checkout"}
          </button>
          <button
            type="button"
            className="btn btn-secondary"
            onClick={() => navigate("/materials/available")}
          >
            Cancel
          </button>
        </div>
      </fieldset>
    </form>
  );
};
