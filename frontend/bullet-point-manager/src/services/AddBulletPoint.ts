import axios from "axios";

export function addBulletPoint(statement: string) {
    console.log("AddBulletPointModal");
        axios.post('http://localhost:8081/api/BulletPoint/Create', {statement: statement}
        )

// refresh after successful delete
    setTimeout(() => {
        window.location.reload();
    }, 500);
    return;
}