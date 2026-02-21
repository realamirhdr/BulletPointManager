import axios from "axios";

export function deleteBulletPoint(id: number) {
    console.log("DeleteBulletPointModal");
    axios.delete('http://localhost:8081/api/BulletPoint/Delete', {
            headers: {
                'accept': '*/*',
                'Content-Type': 'application/json'
            },
            data: id
        }
    )
    setTimeout(() => {
        window.location.reload();
    }, 500);
    return;
}