import styles from './SearchInput.module.css';
type SearchInputProps = {
    onQueryChange: (value: string) => void;
}
export default function SearchInput({onQueryChange} : SearchInputProps) {
    return (
        <>
            <div className={styles.searchInput}>
                <div className={styles.term}>
                    <input placeholder="Enter keywords..."
                           type="text"
                           className={styles.query}
                           onChange={e => onQueryChange(e.target.value)}/>
                </div>

                {/*<div className={styles.pageInfo}>*/}
                {/*    <input placeholder="Page number" type="text" className={styles.pageField}/>*/}
                {/*    <input placeholder="Page size" type="text" className={styles.pageField}/>*/}
                {/*</div>*/}
            </div>

        </>
    )
}