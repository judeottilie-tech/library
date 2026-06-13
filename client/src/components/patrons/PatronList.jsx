import { useEffect, useState } from "react"
import { getPatrons, deactivatePatron } from "../../services/patronService"

export const PatronList = () => {
    const [patrons, setPatrons] = useState([])

    useEffect(() => {
        getPatrons().then(setPatrons)
    }, [])

    const handleDeactivate = (patronId) => {
        deactivatePatron(patronId).then(() => {
            getPatrons().then(setPatrons)
        })
    }

    return (
      <div>
        {patrons.map((patron) => (
          <div key={patron.id}>
            <span>
              {patron.firstName} {patron.lastName}
            </span>
            {patron.isActive && (
              <button onClick={() => handleDeactivate(patron.id)}>
                Deactivate
              </button>
            )}
          </div>
        ))}
      </div>
    );
}