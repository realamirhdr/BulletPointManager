import {useEffect, useState} from "react";
import axios from "axios";


type BulletPoint = {
    id: number;
    statement: string;
}

export function getBulletPoints(query: string) {
    const [data, setData] = useState<BulletPoint[]>([]);

    useEffect(() => {
        const timer = setTimeout(() => {
            axios.get('http://localhost:8081/api/BulletPoint/Search', {
                params: {
                    q: query,
                    page: '1',
                    page_size: 10,
                }
            }).then(res => setData(res.data));
        }, 300);

        return () => clearTimeout(timer);
    }, [query]);

    return data;
}