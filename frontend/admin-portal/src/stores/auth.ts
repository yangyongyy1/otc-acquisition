import { defineStore } from 'pinia'
import { login } from '../api/auth'

export interface CurrentUser {
  id: string
  userName: string
  displayName: string
  userType: 'Platform' | 'Merchant'
  merchantId: string | null
  status: string
  roles: string[]
  permissions: string[]
}

interface AuthState {
  accessToken: string
  refreshToken: string
  user: CurrentUser | null
}

const accessTokenKey = 'admin.accessToken'
const refreshTokenKey = 'admin.refreshToken'
const userKey = 'admin.user'

export const useAuthStore = defineStore('auth', {
  state: (): AuthState => ({
    accessToken: localStorage.getItem(accessTokenKey) ?? '',
    refreshToken: localStorage.getItem(refreshTokenKey) ?? '',
    user: readUser(),
  }),
  getters: {
    isAuthenticated: (state) => Boolean(state.accessToken && state.user),
  },
  actions: {
    async signIn(userName: string, password: string) {
      const response = await login({ userName, password })
      this.accessToken = response.accessToken
      this.refreshToken = response.refreshToken
      this.user = response.user

      localStorage.setItem(accessTokenKey, response.accessToken)
      localStorage.setItem(refreshTokenKey, response.refreshToken)
      localStorage.setItem(userKey, JSON.stringify(response.user))
    },
    signOut() {
      this.accessToken = ''
      this.refreshToken = ''
      this.user = null

      localStorage.removeItem(accessTokenKey)
      localStorage.removeItem(refreshTokenKey)
      localStorage.removeItem(userKey)
    },
  },
})

function readUser(): CurrentUser | null {
  const raw = localStorage.getItem(userKey)
  if (!raw) {
    return null
  }

  try {
    return JSON.parse(raw) as CurrentUser
  } catch {
    localStorage.removeItem(userKey)
    return null
  }
}
