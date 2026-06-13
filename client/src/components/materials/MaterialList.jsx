import { useEffect, useState } from "react";
import { Link } from "react-router-dom";
import {
  getMaterials,
  getMaterialTypes,
  getGenres,
  deleteMaterial,
} from "../../managers/materialsManager";

export const MaterialsList = () => {
  const [materials, setMaterials] = useState([]);
  const [materialTypes, setMaterialTypes] = useState([]);
  const [genres, setGenres] = useState([]);
  const [selectedGenreId, setSelectedGenreId] = useState(null);
  const [selectedTypeId, setSelectedTypeId] = useState(null);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    // TODO: fetch
    getMaterialTypes().then(setMaterialTypes);
    getGenres().then(setGenres);
    fetchMaterials();
  }, []);

  const fetchMaterials = (genreId = null, typeId = null) => {
    setLoading(true);
    getMaterials(genreId, typeId).then((materialsData) => {
      setMaterials(materialsData);
      setLoading(false);
    });
  };

  const handleFilterChange = (genreId = null, typeId = null) => {
    setSelectedGenreId(genreId);
    setSelectedTypeId(typeId);
    fetchMaterials(genreId, typeId);
  };

  const handleDelete = (materialId) => {
    if (window.confirm("Remove this material from circulation?")) {
      // TODO: delete material + refresh list
      deleteMaterial(materialId).then(() => {
        fetchMaterials(selectedGenreId, selectedTypeId);
      });
    }
  };

  if (loading) return <div>Loading materials...</div>;

  return (
    <div className="materials-list">
      <h2>Library Materials</h2>

      {/* TODO: add filters */}
      <div className="filters">
        <select
          value={selectedGenreId || ""}
          onChange={(e) =>
            handleFilterChange(e.target.value || null, selectedTypeId)
          }
        >
          <option value="">All Genres</option>
          {genres.map((genre) => (
            <option key={genre.id} value={genre.id}>
              {genre.name}
            </option>
          ))}
        </select>

        <select
          value={selectedTypeId || ""}
          onChange={(e) =>
            handleFilterChange(selectedGenreId, e.target.value || null)
          }
        >
          <option value="">All Types</option>
          {materialTypes.map((type) => (
            <option key={type.id} value={type.id}>
              {type.name}
            </option>
          ))}
        </select>
      </div>

      {/* TODO: Display materials */}
      <div className="materials-container">
        {materials.map((material) => (
          <div key={material.id} className="material-card">
            <div className="material-info">
              <Link to={`/materials/${material.id}`} className="material-title">
                {material.materialName}
              </Link>
              <p className="material-type">{material.materialType?.name}</p>
              <p className="material-genre">{material.genre?.name}</p>
            </div>

            <div className="material-actions">
              <Link
                to={`/materials/${material.id}`}
                className="btn btn-secondary"
              >
                View
              </Link>
              <button
                className="btn btn-warning"
                onClick={() => handleDelete(material.id)}
              >
                Remove from Circulation
              </button>
            </div>
          </div>
        ))}
      </div>
    </div>
  );
};
