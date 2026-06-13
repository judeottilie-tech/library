import React from "react";
import { BrowserRouter, Routes, Route } from "react-router-dom";
import { NavBar } from "./components/nav/NavBar";
import { PatronsList } from "./components/patrons/PatronList";
import { PatronDetails } from "./components/patrons/PatronDetails";
import { PatronForm } from "./components/patrons/PatronForm";
import { MaterialsList } from "./components/materials/MaterialList";
import { BrowseAvailable } from "./components/materials/BrowseAvailable";
import { CheckoutsList } from "./components/checkouts/CheckoutList";
import { CheckoutForm } from "./components/checkouts/CheckoutForm";
import { OverdueCheckouts } from "./components/checkouts/OverdueCheckouts";
import "./App.css";

export const App = () => {
  return (
    <BrowserRouter>
      <NavBar />
      <main className="app-container">
        <Routes>

          <Route path="/patrons" element={<PatronsList />} />
          <Route path="/patrons/:id" element={<PatronDetails />} />
          <Route path="/patrons/:id/edit" element={<PatronForm />} />

          <Route path="/materials" element={<MaterialsList />} />
          <Route path="/materials/available" element={<BrowseAvailable />} />
          <Route path="/materials/:id/checkout" element={<CheckoutForm />} />

          <Route path="/checkouts" element={<CheckoutsList />} />
          <Route path="/checkouts/overdue" element={<OverdueCheckouts />} />

          <Route path="/" element={<PatronsList />} />
        </Routes>
      </main>
    </BrowserRouter>
  );
};
