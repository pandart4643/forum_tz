import { useEffect, useState, useCallback, useMemo } from "react";
import { api } from "../api";
import { useNavigate } from "react-router-dom";

const TopicsPage = () => {
  const nav = useNavigate()

  const [page, setPage] = useState(1)
  const pageSize = 10
  const [data, setData] = useState({ items: [], total: 0, page: 1, pageSize})
  const [error, setError] = useState('')

  const [createOpen, setCreateOpen] = useState(false)
  const [title, setTitle] = useState('')
  const [description, setDescription] = useState('')
  const [createError, setCreateError] = useState('')

  const canPrev = useMemo(() => page > 1, [page])
  const canNext = useMemo(() => page * pageSize < (data.total || 0), [page, pageSize, data.total])

  const loadTopics = useCallback(async () => {
    setError('')
    try {
      const res = await api.getTopics(page, pageSize)
      setData(res)
    } catch (e) {
      setError(e.message || 'Failed to login topics')
    }
  }, [page, pageSize])

  useEffect(() => {
    loadTopics()

  }, [loadTopics])

  const handleCreateToggle = () => setCreateOpen((v) => !v)

  const handleCreateCancel = () => {
    setCreateOpen(false)
    setCreateError('')
  }

  const handlePrev = () => setPage((p) => Math.max(1, p - 1))
  const handleNext = () => setPage((p) => p + 1)

  const handleCreateTopic = async (e) => {
    e.preventDefault()
    setCreateError('')
    const t = title.trim()
    const d = description.trim()

    if (!t || !d) {
      setCreateError('Fill title and description')
      return
    }

    try {
      const created = await api.createTopic(t, d)
      setCreateOpen(false)
      setTitle('')
      setDescription('')

      await loadTopics()
      nav(`/topics/${created.id}`)
    } catch (err) {
      setCreateError(err.message || 'Failed to create topic')
    }
  }


  return (
    <div>
      <div style={{ display: "flex", justifyContent: "space-between", alignItems: "center", gap: 12 }}>
        <h2 style={{ margin: 0 }}>Topics</h2>

        <div style={{ display: "flex", gap: 8, alignItems: "center" }}>
          <button onClick={() => setCreateOpen((v) => !v)}>{createOpen ? "Close" : "New topic"}</button>

          <button disabled={!canPrev} onClick={handlePrev}>
            Prev
          </button>
          <span style={{ opacity: 0.7 }}>Page {page}</span>
          <button disabled={!canNext} onClick={handleNext}>
            Next
          </button>
        </div>
      </div>

      {createOpen && (
        <div style={{ border: "1px solid #ddd", borderRadius: 10, padding: 12, marginTop: 12 }}>
          <div style={{ fontWeight: 700, marginBottom: 8 }}>Create topic</div>

          {createError && <div style={{ color: "crimson", marginBottom: 8 }}>{createError}</div>}

          <form onSubmit={handleCreateTopic} style={{ display: "grid", gap: 10 }}>
            <label>
              Title
              <input value={title} onChange={(e) => setTitle(e.target.value)} style={{ width: "100%" }} />
            </label>

            <label>
              Description
              <textarea
                value={description}
                onChange={(e) => setDescription(e.target.value)}
                rows={3}
                style={{ width: "100%", resize: "vertical" }}
              />
            </label>

            <div style={{ display: "flex", gap: 8 }}>
              <button type="submit">Create</button>
              <button
                type="button"
                onClick={handleCreateCancel}>
                Cancel
              </button>
            </div>

            <div style={{ opacity: 0.7, fontSize: 12 }}>
              Note: only logged-in users can create topics (backend returns 401 otherwise).
            </div>
          </form>
        </div>
      )}

      {error && <div style={{ color: "crimson", marginTop: 12 }}>{error}</div>}

      <div style={{ display: "grid", gap: 10, marginTop: 12 }}>
        {data.items?.map((t) => (
          <div key={t.id} style={{ border: "1px solid #ddd", borderRadius: 10, padding: 12 }}>
            <div style={{ display: "flex", justifyContent: "space-between", gap: 10 }}>
              <div>
                <div style={{ fontWeight: 700 }}>{t.title}</div>
                <div style={{ opacity: 0.8 }}>{t.description}</div>
                <div className="small" style={{marginTop: 4}}>
                  by{t.createdByName ?? String(t.createdBy).slice(0, 8)}
                </div>
              </div>
              <button onClick={() => nav(`/topics/${t.id}`)}>Open</button>
            </div>
          </div>
        ))}

        {!data.items?.length && !error && <div style={{ opacity: 0.7 }}>No topics</div>}
      </div>
    </div>
  )
}
export default TopicsPage