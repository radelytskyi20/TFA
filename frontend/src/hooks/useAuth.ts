import type { User } from "oidc-client-ts"
import { useEffect, useState } from "react"
import { userManager } from "../auth"

export const useAuth = (onError: (message: string) => void) => {
    const [user, setUser] = useState<User | null>(null)
    const [loading, setLoading] = useState(true)

    useEffect(() => {
        let active = true

        const initialize = async () => {
            try {
                const currentUser = window.location.pathname === '/callback'
                    ? await userManager.signinRedirectCallback()
                    : await userManager.getUser()

                if (window.location.pathname === '/callback') {
                    window.history.replaceState({}, document.title, '/')
                }

                if (active) {
                    setUser(currentUser?.expired ? null : currentUser)
                }
            } catch (caught) {
                if (active) {
                    onError(caught instanceof Error ? caught.message : 'Unable to complete sign-in.')
                }
            } finally {
                if (active) {
                    setLoading(false)
                }
            }
        }

        void initialize()

        return () => {
            active = false
        }
    }, [onError])

    const login = async () => {
        try {
            await userManager.signinRedirect()
        } catch (caught) {
            onError(caught instanceof Error ? caught.message : 'Unable to start sign-in.')
        }
    }

    return {
        user,
        loading,
        login
    }
}