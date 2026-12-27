import { UserManager, WebStorageStateStore } from 'oidc-client-ts'

const identityUrl = import.meta.env.VITE_IDENTITY_URL

if (!identityUrl) {
  throw new Error('VITE_IDENTITY_URL is not configured.')
}

const stateStore = new WebStorageStateStore({ store: window.sessionStorage })

export const userManager = new UserManager({
  authority: identityUrl,
  client_id: 'react_spa',
  redirect_uri: `${window.location.origin}/callback`,
  response_type: 'code',
  scope: 'openid email tfa_api',
  stateStore,
  userStore: new WebStorageStateStore({ store: window.sessionStorage }),
  automaticSilentRenew: false,
  monitorSession: false,
})
