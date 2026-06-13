import { useEffect, useState } from "react";
import { useParams, useNavigate } from "react-router-dom";
import { getPatronById, updatePatron } from "../../services/patronService";

export const PatronForm = () => {
  const { id } = useParams();
  const navigate = useNavigate();
  const [patron, setPatron] = useState({ address: "", email: "" });
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    // TODO: load patron data
    getPatronById(id).then((patronData) => {
      setPatron(patronData);
      setLoading(false);
    });
  }, [id]);

  const handleSave = (event) => {
    event.preventDefault();

    // TODO: update patron
    updatePatron(patron).then(() => {
      navigate(`/patrons/${id}`);
    });
  };

  if (loading) return <div>Loading...</div>;

  return (
    <form onSubmit={handleSave} className="patron-form">
      <h2>
        Edit {patron.firstName} {patron.lastName}
      </h2>

      <fieldset>
        <div className="form-group">
          <label>Address</label>
          <input
            type="text"
            value={patron.address}
            onChange={(e) => setPatron({ ...patron, address: e.target.value })}
          />
        </div>
      </fieldset>

      <fieldset>
        <div className="form-group">
          <label>Email</label>
          <input
            type="email"
            value={patron.email}
            onChange={(e) => setPatron({ ...patron, email: e.target.value })}
          />
        </div>
      </fieldset>

      <fieldset>
        <div className="form-group">
          <button type="submit" className="btn btn-info">
            Save Changes
          </button>
          <button
            type="button"
            className="btn btn-secondary"
            onClick={() => navigate(`/patrons/${id}`)}
          >
            Cancel
          </button>
        </div>
      </fieldset>
    </form>
  );
};
