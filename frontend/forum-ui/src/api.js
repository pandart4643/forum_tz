const API_BASE = (import.meta.env.VITE_API_BASE || "https://localhost:7185").replace(/\/+$/, "");

function joinUrl(base, path) {
  const p = path.startsWith("/") ? path : `/${path}`
  return `${base}${p}`
}

const tryJson = (text) => {
  try {
    return JSON.parse(text)
  } catch {
    return null
  }
}

const request = async (path, {method = 'GET', body } = {}) => {
  const url = joinUrl(API_BASE, path)
  const hasBody = body !== undefined && body !== null
  const res = await fetch(url, {
    method,
    credentials: 'include',
    headers: hasBody ? {'Content-Type': 'application/json'} : undefined,
    body: hasBody ? JSON.stringify(body) : undefined,
  })

  if (res.status == 204) return null

  const text = await res.text()
  const data = text ? tryJson(text) : null

  if (!res.ok) {
    const msg = (data && (data.error || data.message || JSON.stringify(data))) || text ||
      `HTTP ${res.status}`
  throw new Error(msg)
  }

  return data
}

export const api = {
  // auth
  register: (payload) => request('api/auth/register', { method: 'POST', body: payload}),
  login: (payload) => request('api/auth/login', { method: 'POST', body: payload}),
  logout: () => request('api/auth/logout', { method: 'POST'}),
  me: () => request('api/auth/me'),

  // topics
  getTopics: (page = 1, pageSize = 10) => request(`api/topics?page=${page}&pageSize=${pageSize}`),
  getTopic: (id) => request(`api/topics/${id}`),
  createTopic: (title, description) => request('api/topics', {method: 'POST', body: { title, description} }),

  // comments
  getTopicComments: (topicId) => request(`api/topics/${topicId}/comments`),
  addComment: (topicId, content, parentCommentId = null) => 
    request(`api/topics/${topicId}/comments`, {
      method: 'POST',
      body: {content, parentCommentId}
    }),
    deleteComment: (id) => request(`api/comments/${id}`, {method: 'DELETE'}),
    updateComment: (id, content) => 
      request(`api/comments/${id}`, {method: 'PUT', body: {content}}),
}

export const API_BASE_URL = API_BASE