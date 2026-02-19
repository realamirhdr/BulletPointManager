import styles from './BulletPoint.module.css';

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
        </div>
    )
}