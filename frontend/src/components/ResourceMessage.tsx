import type { ResourceResponse } from "../App";

export type ResourceMessageProps = {
    error: string | null;
    resource: ResourceResponse | null;
}

export default function ResourceMessage({ error, resource }: ResourceMessageProps) {
    return (
        <>
            {error && <p className="message error">{error}</p>}
            {resource && (
                <div className="message success">
                    <strong>{resource.message}</strong>
                    <span>Subject: {resource.subject}</span>
                    <span>Email: {resource.email}</span>
                </div>
            )}
        </>
    )
}