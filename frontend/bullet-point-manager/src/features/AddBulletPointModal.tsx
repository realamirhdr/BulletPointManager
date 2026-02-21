// features/users/modals/DeleteUserModal.tsx
import Modal from "../components/Modal/Modal.tsx";
import {useState} from "react";

interface AddBulletPointModalProps {
    isOpen: boolean;
    onClose: () => void;
    onConfirm: (value: string) => void;
}

export default function AddBulletPointModal({ isOpen, onClose, onConfirm }: AddBulletPointModalProps) {
    const [value, setValue] = useState('');
    return (
        <div style={{backgroundColor: "black"}}>
            <Modal isOpen={isOpen} onClose={onClose} title="Add bullet point?">
                <input type="text" name="statement" onChange={(e) => setValue(e.target.value)} value={value} />
                <div className="modal-footer">
                    <button onClick={() => { onClose(); onConfirm(value); }}>Add</button>
                </div>
            </Modal>
        </div>

    );
}