import styles from './BulletPoint.module.css';
import {deleteBulletPoint} from "../../services/DeleteBulletPoint.ts";

type BulletPoint = {
    id: number
    statement: string
}

export default function BulletPoint({id, statement}: BulletPoint)
{
    return (
        <div className={styles.bulletPoint}>
            <ul className={styles.statement}>
                <li key={id} className="">{statement}</li>
            </ul>

            <button type="button" className={styles.deleteButton} onClick={() => {deleteBulletPoint(id)}}>🗑️</button>
        </div>
    )
}