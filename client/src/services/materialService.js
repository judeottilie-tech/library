const API = "http://localhost:5173";

export const getMaterials = (genreId, materialTypeId) => {
  let url = `${API}/api/materials`;
  const params = new URLSearchParams();

  if (genreId) params.append("genreId", genreId);
  if (materialTypeId) params.append("materialTypeId", materialTypeId);

  if (params.toString()) url += `${params.toString()}`;

  return fetch(url).then((res) => res.json());
};

export const getAvailableMaterials = () => {
  return fetch(`{${API}/api/materials/available}`).then((res) => res.json());
};

export const getMaterialTypes = () => {
    return fetch(`{${API}/api/materialtypes}`).then((res) => res.json())
};

export const createMaterial = (material) => {
  return fetch(`{${API}/api/materials}`, {
    method: "POST",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify(material),
  }).then((res) => res.json());
};

export const deleteMaterial = (id) => {
    return fetch(`{${API}/api/materials/${id}}`, {
    method: "DELETE",
    })
};
