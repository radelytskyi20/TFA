import { useEffect, useState } from 'react'
import type { User } from 'oidc-client-ts'
import { userManager } from './auth'

type ResourceResponse = {
  message: string
  subject: string | null
  email: string | null
}

const apiUrl = import.meta.env.VITE_API_URL

if (!apiUrl) {
  throw new Error('VITE_API_URL is not configured.')
}

function App() {
  const [user, setUser] = useState<User | null>(null)
  const [loading, setLoading] = useState(true)
  const [requestingResource, setRequestingResource] = useState(false)
  const [resource, setResource] = useState<ResourceResponse | null>(null)
  const [error, setError] = useState<string | null>(null)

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
          setError(caught instanceof Error ? caught.message : 'Unable to complete sign-in.')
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
  }, [])

  const hasAccessToken = Boolean(user?.access_token) && !user?.expired

  const login = async () => {
    setError(null)
    setResource(null)

    try {
      await userManager.signinRedirect()
    } catch (caught) {
      setError(caught instanceof Error ? caught.message : 'Unable to start sign-in.')
    }
  }

  const accessResource = async () => {
    if (!user?.access_token || user.expired) {
      return
    }

    setRequestingResource(true)
    setError(null)
    setResource(null)

    try {
      const response = await fetch(`${apiUrl}/api/resource`, {
        headers: {
          Authorization: `Bearer ${user.access_token}`,
        },
      })

      if (!response.ok) {
        throw new Error(`Resource request failed with status ${response.status}.`)
      }

      setResource(await response.json() as ResourceResponse)
    } catch (caught) {
      setError(caught instanceof Error ? caught.message : 'Unable to access the resource.')
    } finally {
      setRequestingResource(false)
    }
  }

  if (loading) {
    return <main className="app-shell"><p>Completing sign-in...</p></main>
  }

  return (
    <main className="app-shell">
      <section className="app-card">
        <h1>TFA Client</h1>
        <p className="session-status">
          {hasAccessToken ? `Signed in as ${user?.profile.email ?? user?.profile.sub}` : 'Not signed in'}
        </p>

        <div className="actions">
          <button type="button" onClick={() => void login()} disabled={hasAccessToken}>
            Login
          </button>
          <button
            type="button"
            onClick={() => void accessResource()}
            disabled={!hasAccessToken || requestingResource}
          >
            {requestingResource ? 'Loading...' : 'Access resource'}
          </button>
        </div>

        {error && <p className="message error">{error}</p>}
        {resource && (
          <div className="message success">
            <strong>{resource.message}</strong>
            <span>Subject: {resource.subject}</span>
            <span>Email: {resource.email}</span>
          </div>
        )}
      </section>
    </main>
  )
}

export default App
