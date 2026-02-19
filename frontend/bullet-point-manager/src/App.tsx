import './App.css'
import BulletPoint from "./components/BulletPoint/BulletPoint.tsx";
import {useUsers} from "./hooks/GetBulletPoints.tsx";
import SearchInput from "./components/SearchInput/SearchInput.tsx";
import {useState} from "react";

function App() {
    const [query, setQuery] = useState('');
    const users = useUsers(query);
  return (
    <>
        <div style={{ display: "flex", flexDirection: "column", alignItems: "center" }}>
            <SearchInput onQueryChange={setQuery} >

            </SearchInput>
        </div>

        {users.map(u => (
            <BulletPoint key={u.id} id={u.id} statement={u.statement} />
        ))}
    </>
  )
}

export default App
