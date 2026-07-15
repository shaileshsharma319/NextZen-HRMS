import { computed, ref } from 'vue'
import { defineStore } from 'pinia'
import { api } from '../services/api'

type Profile = { firstName: string; lastName: string; roles: string[]; permissions: string[] }
export const hasPermission = (profile: Profile | null, permission: string) => !!profile && (profile.roles.includes('SuperAdmin') || profile.permissions.includes(permission))
export const useAuthStore = defineStore('auth', () => {
  const profile = ref<Profile | null>(JSON.parse(sessionStorage.getItem('profile') ?? 'null'))
  const authenticated = computed(() => !!sessionStorage.getItem('accessToken'))
  const initials = computed(() => profile.value ? `${profile.value.firstName[0] ?? ''}${profile.value.lastName[0] ?? ''}` : 'U')
  const can = (permission: string) => hasPermission(profile.value, permission)
  async function login(email: string, password: string, tenantSlug: string) {
    const result = await api<any>('/auth/login', { method: 'POST', body: JSON.stringify({ email, password, tenantSlug }) })
    sessionStorage.setItem('accessToken', result.accessToken); sessionStorage.setItem('refreshToken', result.refreshToken)
    profile.value = await api<Profile>('/auth/me'); sessionStorage.setItem('profile', JSON.stringify(profile.value))
  }
  async function logout() { try { await api('/auth/logout', { method: 'POST', body: JSON.stringify({ refreshToken: sessionStorage.getItem('refreshToken') }) }) } finally { sessionStorage.clear(); profile.value = null; location.assign('/login') } }
  return { profile, authenticated, initials, can, login, logout }
})
