export type ActionsProps = {
    hasAccessToken: boolean;
    requestingResource: boolean;
    onLogin: () => Promise<void>;
    onAccessResource: () => Promise<void>;
}

export default function Actions({ hasAccessToken, requestingResource, onLogin, onAccessResource }: ActionsProps) {
    return (
        <div className="actions">
            <button type="button" onClick={onLogin} disabled={hasAccessToken}>
                Login
            </button>
            <button
                type="button"
                onClick={onAccessResource}
                disabled={!hasAccessToken || requestingResource}
            >
                {requestingResource ? 'Loading...' : 'Access resource'}
            </button>
        </div>
    )
}