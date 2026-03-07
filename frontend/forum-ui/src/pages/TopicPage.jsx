import React, { useEffect, useMemo, useState, useCallback } from "react";
import { useParams } from "react-router-dom";
import { api } from "../api.js";
import CommentNode from "../ui/CommentNode";

const TopicPage = ({me}) => {
  const { id } = useParams();
  const [topic, setTopic] = useState(null)
  const [tree, setTree] = useState(null)
  const [error, setError] = useState("")
  const [newText, setNewText] = useState("");

  const meId = useMemo(() => me?.id ?? null, [me])

  const load = useCallback(async () => {
    setError('')
    try {
      const t = await api.getTopic(id)
      setTopic(t)

      const comments = await api.getTopicComments(id)
      setTree(comments)
    } catch (err) {
      setError(err.message)
    }
  }, [id])

  useEffect(() => {
    load()
  }, [load])

  const handleAddRoot = async (e) => {
    e.preventDefault()
    setError('')

    const text = newText.trim()
    if (!text) return

    try {
      await api.addComment(id, text, null)
      setNewText('')
      await load()
    } catch (err) {
      setError(err.message)
    }
  }


return (
    <div className="col">
      <div className="card col">
        {!topic ? (
          <div className="small">Loading…</div>
        ) : (
          <>
            <h3 style={{ margin: 0 }}>{topic.title}</h3>
            <div className="small">{topic.description}</div>
            <div className="small" style={{ marginTop: 4 }}>
              by {topic.createdByName ?? String(topic.createdBy).slice(0, 8)}
            </div>
          </>
        )}
        {error && <div className="error">{error}</div>}
      </div>

      {me && (
        <div className="card col">
          <h3 style={{ margin: 0 }}>Add comment</h3>
          <form className="col" onSubmit={handleAddRoot}>
            <textarea
              rows={3}
              value={newText}
              onChange={(e) => setNewText(e.target.value)}
              placeholder="Write a comment…"
            />
            <button className="primary" type="submit">
              Send
            </button>
          </form>
        </div>
      )}

      <div className="card col">
        <h3 style={{ margin: 0 }}>Comments</h3>

        {!tree ? (
          <div className="small">Loading…</div>
        ) : tree.length === 0 ? (
          <div className="small">No comments yet</div>
        ) : (
          <div className="col">
            {tree.map((c) => (
              <CommentNode key={c.id} node={c} me={me} meId={meId} onChanged={load} level={0} />
            ))}
          </div>
        )}
      </div>
    </div>
  )
}

export default TopicPage