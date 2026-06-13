import { useEffect, useState } from "react";
import { useParams, useNavigate, NavLink } from "react-router-dom";

export const NavBar = () => {

    return (
      <>
        <NavLink to="/patrons">Patrons</NavLink>
        <NavLink to="/materials">Materials</NavLink>
        <NavLink to="/materials/available">Browse</NavLink>
        <NavLink to="/checkouts">Checkouts</NavLink>
        <NavLink to="/checkouts/overdue">Overdue Checkouts</NavLink>
      </>
    );
};
