import { http } from './http'
import type { CurrentUser } from '../stores/auth'

export interface LoginRequest {
  userName: string
  password: string
}

export interface LoginResponse {
  accessToken: string
  accessTokenExpiresAtUtc: string
  refreshToken: string
  refreshTokenExpiresAtUtc: string
  user: CurrentUser
}

export interface UserSummary {
  id: string
  userName: string
  displayName: string
  userType: 'Platform' | 'Merchant'
  merchantId: string | null
  email: string | null
  phoneNumber: string | null
  status: string
  roles: string[]
  createdAtUtc: string
}

export interface RoleSummary {
  id: string
  code: string
  name: string
  scope: 'Platform' | 'Merchant'
  merchantId: string | null
  isSystem: boolean
  isEnabled: boolean
  permissions: string[]
}

export interface PermissionSummary {
  id: string
  code: string
  name: string
  module: string
  isEnabled: boolean
}

export function login(payload: LoginRequest) {
  return http.post<LoginResponse>('/auth/login', payload).then((res) => res.data)
}

export function getUsers() {
  return http.get<UserSummary[]>('/admin/auth/users').then((res) => res.data)
}

export function createUser(payload: {
  userName: string
  password: string
  displayName: string
  email?: string
  phoneNumber?: string
  roleIds: string[]
}) {
  return http.post<UserSummary>('/admin/auth/users', payload).then((res) => res.data)
}

export function getRoles() {
  return http.get<RoleSummary[]>('/admin/auth/roles').then((res) => res.data)
}

export function createRole(payload: {
  code: string
  name: string
  description?: string
  scope: 'Platform' | 'Merchant'
  merchantId?: string | null
}) {
  return http.post<RoleSummary>('/admin/auth/roles', payload).then((res) => res.data)
}

export function assignRolePermissions(roleId: string, permissionIds: string[]) {
  return http.post(`/admin/auth/roles/${roleId}/permissions`, { permissionIds })
}

export function getPermissions() {
  return http.get<PermissionSummary[]>('/admin/auth/permissions').then((res) => res.data)
}
