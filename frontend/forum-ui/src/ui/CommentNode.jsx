import { useMemo, useState } from "react"
import { api } from "../api.js"

const lower = (v) => String(v ?? "").toLowerCase()
const isSameGuid = (a, b) => lower(a) === lower(b)

const CommentNode = ({ node, level, onChanged, me, meId }) => {
  const [collapsed, setCollapsed] = useState(false)
  const [replyOpen, setReplyOpen] = useState(false)
  const [replyText, setReplyText] = useState("")

  const [editOpen, setEditOpen] = useState(false)
  const [editText, setEditText] = useState(node.content)

  const [error, setError] = useState("")

  const isOwner = useMemo(() => isSameGuid(node.createdBy, meId), [node.createdBy, meId])
  const isAdmin = me?.role === "Admin"
  const canEditOrDelete = !!me && (isAdmin || isOwner)

  const author = node.createdByName ?? String(node.createdBy).slice(0, 8)

  const handleSendReply = async () => {
    setError("")
    try {
      const text = replyText.trim()
      if (!text) return

      await api.addComment(node.topicId, text, node.id)
      setReplyText("")
      setReplyOpen(false)
      await onChanged?.()
    } catch (err) {
      setError(err.message)
    }
  };

  const handleSaveEdit = async () => {
    setError("");
    try {
      const text = editText.trim()
      if (!text) return

      await api.updateComment(node.id, text)
      setEditOpen(false)
      await onChanged?.()
    } catch (err) {
      setError(err.message);
    }
  };

  const handleDelete = async () => {
    if (!confirm("Delete comment?")) return
    setError("");
    try {
      await api.deleteComment(node.id);
      await onChanged?.();
    } catch (err) {
      setError(err.message)
    }
  };

  const handleCancelEdit = () => {
    setEditOpen(false)
    setEditText(node.content)
  };

  return (
    <div style={{ marginLeft: level * 18 }} className="col">
      <div className="row" style={{ justifyContent: "space-between" }}>
        <div className="col" style={{ gap: 6, flex: 1 }}>
          <div className="row" style={{ gap: 8 }}>
            <button onClick={() => setCollapsed((v) => !v)} title="Collapse/Expand">
              {collapsed ? "+" : "-"}
            </button>

            <div style={{ fontWeight: 600 }}>
              Comment
              <span className="small" style={{ marginLeft: 8 }}>
                replies: {node.directRepliesCount}
              </span>
              {node.isEdited && (
                <span className="small" style={{ marginLeft: 8 }}>
                  (edited)
                </span>
              )}
            </div>
          </div>

          <div className="small" style={{ marginTop: 4 }}>
            by {author}
            {isOwner ? " (you)" : ""}
          </div>

          {!editOpen ? (
            <div>{node.content}</div>
          ) : (
            <div className="col">
              <textarea rows={3} value={editText} onChange={(e) => setEditText(e.target.value)} />
              <div className="row">
                <button className="primary" onClick={handleSaveEdit}>
                  Save
                </button>
                <button onClick={handleCancelEdit}>Cancel</button>
              </div>
            </div>
          )}

          <div className="row">
            {me && (
              <button onClick={() => setReplyOpen((v) => !v)}>
                {replyOpen ? "Cancel reply" : "Reply"}
              </button>
            )}

            {canEditOrDelete && (
              <>
                <button onClick={() => setEditOpen((v) => !v)}>
                  {editOpen ? "Cancel edit" : "Edit"}
                </button>
                <button onClick={handleDelete}>Delete</button>
              </>
            )}
          </div>

          {replyOpen && (
            <div className="col">
              <textarea
                rows={2}
                value={replyText}
                onChange={(e) => setReplyText(e.target.value)}
                placeholder="Your reply…"
              />
              <button className="primary" onClick={handleSendReply}>
                Send reply
              </button>
            </div>
          )}

          {error && <div className="error">{error}</div>}
        </div>
      </div>

      {!collapsed && node.children?.length > 0 && (
        <div className="col">
          {node.children.map((ch) => (
            <CommentNode
              key={ch.id}
              node={ch}
              level={level + 1}
              onChanged={onChanged}
              me={me}
              meId={meId}
            />
          ))}
        </div>
      )}

      <hr />
    </div>
  )
}

export default CommentNode