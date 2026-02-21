import { useEffect, useState } from "react";

interface ModalProps {
    isOpen: boolean;
    onClose: () => void;
    title?: string;
    children: React.ReactNode;
}

export default function Modal({ isOpen, onClose, title, children }: ModalProps) {
    useEffect(() => {
        if (!isOpen) return;
        const onKey = (e: KeyboardEvent) => e.key === "Escape" && onClose();
        document.addEventListener("keydown", onKey);
        document.body.style.overflow = "hidden";
        return () => {
            document.removeEventListener("keydown", onKey);
            document.body.style.overflow = "";
        };
    }, [isOpen, onClose]);

    if (!isOpen) return null;

    return (
        <div
            onClick={(e) => e.target === e.currentTarget && onClose()}
            style={{
                position: "fixed", inset: 0, background: "rgba(0,0,0,0.5)",
                display: "flex", alignItems: "center", justifyContent: "center",
                zIndex: 9999, padding: "16px",
            }}
        >
            <div style={{
                background: "black", borderRadius: "8px", padding: "24px",
                width: "100%", maxWidth: "480px", boxShadow: "0 4px 24px rgba(0,0,0,0.15)", display: "flex", flexDirection: "column", gap: "16px",
            }}>
                <div style={{ display: "flex", justifyContent: "space-between", alignItems: "center", marginBottom: "16px" }}>
                    {title && <h2 style={{ margin: 0, fontSize: "18px" }}>{title}</h2>}
                    {/*<button onClick={onClose} style={{ marginLeft: "auto", background: "none", border: "none", fontSize: "20px", cursor: "pointer", lineHeight: 1 }}>*/}
                    {/*    ×*/}
                    {/*</button>*/}

                </div>
                {children}
            </div>
        </div>
    );
}

// --- Demo ---
export function App() {
    const [open, setOpen] = useState(false);
    return (
        <div style={{ padding: "40px" }}>
            <button onClick={() => setOpen(true)}>Open Modal</button>
            <Modal isOpen={open} onClose={() => setOpen(false)} title="Hello">
                <p>Modal content goes here.</p>
                <button onClick={() => setOpen(false)}>Close</button>
            </Modal>
        </div>
    );
}