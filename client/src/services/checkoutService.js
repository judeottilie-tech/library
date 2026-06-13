const API = "http://localhost:5173";

export const getCheckouts = () => {
    return fetch(`{${API}/api/checkouts}`).then((res) => res.json())
}

export const getOverdueCheckouts = () => {
    return fetch(`{${API}/api/checkouts/overdue}`).then((res) => res.json())
}

export const createCheckout = (checkout) => {
    return fetch(`{${API}/api/checkouts}`, {
    method: "POST",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify(checkout),
    }).then((res) => res.json())
    }

export const returnCheckout = (checkoutId) => {
    return fetch(`{${API}/api/checkouts/${checkoutId}/return}`, {
    method: "PUT",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify({}),
    })
    }