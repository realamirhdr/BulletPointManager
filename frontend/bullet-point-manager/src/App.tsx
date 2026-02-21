import './App.css'
import BulletPoint from "./components/BulletPoint/BulletPoint.tsx";
import {getBulletPoints} from "./hooks/GetBulletPoints.tsx";
import SearchInput from "./components/SearchInput/SearchInput.tsx";
import {useState} from "react";
import AddBulletPointModal from "./features/AddBulletPointModal.tsx";
import {addBulletPoint} from "./services/AddBulletPoint.ts";

function App() {
    const [query, setQuery] = useState('');
    const users = getBulletPoints(query);

    const [isModalOpen, setIsModalOpen] = useState(false);
  return (
    <>

        <AddBulletPointModal
            isOpen={isModalOpen}
            onClose={() => setIsModalOpen(false)}
            onConfirm={(value) => {
                addBulletPoint(value)
                setIsModalOpen(false);
            }}
        />
        <div style={{ display: "flex", flexDirection: "row", alignItems:"center", justifyContent:"center", backgroundColor: "white", gap: '10px',padding: '10px' }}>
            <SearchInput onQueryChange={setQuery} >

            </SearchInput>

            <button style={{}} onClick={() => setIsModalOpen(true)}>+</button>
        </div>

        {users.map(u => (
            <BulletPoint key={u.id} id={u.id} statement={u.statement} />
        ))}
    </>
  )
}

export default App
