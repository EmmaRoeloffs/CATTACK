const tokenKey = 'catattack.token'

// One token belongs to either this tab or a remembered session, never both.
export function getStoredToken(): string | null {
  return localStorage.getItem(tokenKey) ?? sessionStorage.getItem(tokenKey)
}

export function storeToken(token: string | null, remember = false) {
  localStorage.removeItem(tokenKey)
  sessionStorage.removeItem(tokenKey)
  if (token) (remember ? localStorage : sessionStorage).setItem(tokenKey, token)
}
