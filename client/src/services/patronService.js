const API = "http://localhost:5173";

export const getPatrons = () => {
  return fetch(`${API}/api/patrons`).then((res) => res.json());
};

export const getPatronById = (id) => {
  return fetch(`${API}/api/patrons/${id}`).then((res) => res.json());
};

export const updatePatron = (patron) => {
  return fetch(`${API}/api/patrons/${patron.id}`, {
    method: "PUT",
    headers: {
      "Content-Type": "application/json",
    },
    body: JSON.stringify(patron),
  }).then((res) => res.json());
};

export const deactivatePatron = (id) => {
  return fetch(`${API}/api/patrons/${id}/deactivate`, {
    method: "PUT",
    headers: {
      "Content-Type": "application/json",
    },
    body: JSON.stringify({}),
  });
};

export const reactivatePatron = (id) => {
  return fetch(`${API}/api/patrons/${id}/reactivate`, {
    method: "PUT",
    headers: {
      "Content-Type": "application/json",
    },
    body: JSON.stringify({}),
  });
};