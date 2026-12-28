import { useState } from 'react'
import AppView from './components/AppView'
import { useAuth } from './hooks/useAuth'

export type ResourceResponse = {
  message: string
  subject: string | null
  email: string | null
}

const apiUrl = import.meta.env.VITE_API_URL

if (!apiUrl) {
  throw new Error('VITE_API_URL is not configured.')
}

function App() {
  const [requestingResource, setRequestingResource] = useState(false)
  const [resource, setResource] = useState<ResourceResponse | null>(null)
  const [error, setError] = useState<string | null>(null)
  const { user, loading, login } = useAuth(setError);

  const hasAccessToken = Boolean(user?.access_token) && !user?.expired
  const sessionStatus = hasAccessToken ? `Signed in as ${user?.profile.email ?? user?.profile.sub}` : 'Not signed in'

  const handleLogin = async () => {
    setError(null)
    setResource(null)

    await login();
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

  return (
    <AppView
      loading={loading}
      sessionStatus={sessionStatus}
      actionsProps={{
        hasAccessToken: hasAccessToken,
        requestingResource: requestingResource,
        onLogin: handleLogin,
        onAccessResource: accessResource
      }}
      resourceMessageProps={{
        error: error,
        resource: resource
      }} />
  )
}

export default App
