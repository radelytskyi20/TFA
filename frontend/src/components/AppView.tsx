import Actions, { type ActionsProps } from "./Actions";
import ResourceMessage, { type ResourceMessageProps } from "./ResourceMessage";

type AppViewProps = {
    loading: boolean;
    sessionStatus: string;
    actionsProps: ActionsProps;
    resourceMessageProps: ResourceMessageProps;
}

export default function AppView({ loading, sessionStatus, actionsProps, resourceMessageProps }: AppViewProps) {
    if (loading) {
        return (<main className="app-shell"><p>Completing sign-in...</p></main>)
    }

    return (
        <main className="app-shell">
            <section className="app-card">
                <h1>TFA Client</h1>
                <p className="session-status">{sessionStatus}</p>

                <Actions
                    hasAccessToken={actionsProps.hasAccessToken}
                    requestingResource={actionsProps.requestingResource}
                    onLogin={actionsProps.onLogin}
                    onAccessResource={actionsProps.onAccessResource} />

                <ResourceMessage error={resourceMessageProps.error} resource={resourceMessageProps.resource} />
            </section>
        </main>
    )
}