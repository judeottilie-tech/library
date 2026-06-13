import { useEffect, useState } from "react";
import { Link } from "react-router-dom";
import { getAvailableMaterials } from "../../service/materialService";

export const BrowseAvailable = () => {
  const [materials, setMaterials] = useState([]);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    // TODO: fetch
    getAvailableMaterials().then((materialsData) => {
      setMaterials(materialsData);
      setLoading(false);
    });
  }, []);

  if (loading) return <div>Loading available materials...</div>;

  return (
    <div className="browse-available">
      <h2>Available Materials</h2>

      {/* TODO: available materials */}
      <div className="materials-container">
        {materials.map((material) => (
          <div key={material.id} className="material-card">
            <div className="material-info">
              <h3>{material.materialName}</h3>
              <p className="material-type">{material.materialType?.name}</p>
              <p className="material-genre">{material.genre?.name}</p>
            </div>

            <div className="material-actions">
              <Link
                to={`/materials/${material.id}/checkout`}
                className="btn btn-info"
              >
                Check Out
              </Link>
            </div>
          </div>
        ))}
      </div>
    </div>
  );
};
