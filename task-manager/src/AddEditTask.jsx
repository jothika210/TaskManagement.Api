import React, { useState, useEffect } from "react";
import "./AddEditTask.css";

function AddEditTask({ task, onClose, API_BASE }) {
  const [taskData, setTaskData] = useState({
    taskName: "",
    tags: [""],
    dueDate: "",
    color: "#000000",
    assignedTo: "",
  });

  useEffect(() => {
    if (task) {
      setTaskData({
        taskName: task.taskName || "",
        tags: task.tags || [""],
        dueDate: new Date(task.dueDate).toISOString().slice(0, 16),
        color: task.color || "#000000",
        assignedTo: task.assignedTo || "",
      });
    }
  }, [task]);

  const handleChange = (name, value) => {
    setTaskData((prev) => ({ ...prev, [name]: value }));
  };

  const handleTagChange = (index, value) => {
    const newTags = [...taskData.tags];
    newTags[index] = value;
    setTaskData((prev) => ({ ...prev, tags: newTags }));
  };

  const addTag = () => {
    setTaskData((prev) => ({ ...prev, tags: [...prev.tags, ""] }));
  };

  const removeTag = (index) => {
    const newTags = [...taskData.tags];
    newTags.splice(index, 1);
    setTaskData((prev) => ({ ...prev, tags: newTags }));
  };

  const handleSubmit = async (e) => {
    e.preventDefault();
    try {
      await fetch(`${API_BASE}/api/Task/${task.id}`, {
        method: "PUT",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify({ ...taskData, id: task.id }),
      });
      onClose();
    } catch (err) {
      console.error("Error updating task:", err);
      alert("Failed to update task.");
    }
  };

  return (
    <div className="modal">
      <div className="modal-content">
        <h2>Edit Task</h2>
        <form onSubmit={handleSubmit}>
          <label>Task Name:</label>
          <input
            type="text"
            value={taskData.taskName}
            onChange={(e) => handleChange("taskName", e.target.value)}
            required
          />

          <label>Tags:</label>
          {taskData.tags.map((tag, index) => (
            <div key={index} className="tag-row">
              <input
                type="text"
                value={tag}
                onChange={(e) => handleTagChange(index, e.target.value)}
              />
              {index > 0 && (
                <button
                  type="button"
                  className="btn-delete"
                  onClick={() => removeTag(index)}
                >
                  Remove
                </button>
              )}
            </div>
          ))}
          <button type="button" className="btn-add" onClick={addTag}>
            + Add Tag
          </button>

          <label>Due Date:</label>
          <input
            type="datetime-local"
            value={taskData.dueDate}
            onChange={(e) => handleChange("dueDate", e.target.value)}
            required
          />

          <label>Color:</label>
          <input
            type="color"
            value={taskData.color}
            onChange={(e) => handleChange("color", e.target.value)}
          />

          <label>Assigned To:</label>
          <input
            type="text"
            value={taskData.assignedTo}
            onChange={(e) => handleChange("assignedTo", e.target.value)}
            required
          />

          <div className="modal-actions">
            <button type="submit" className="btn-primary">
              Update
            </button>
            <button type="button" className="btn-secondary" onClick={onClose}>
              Cancel
            </button>
          </div>
        </form>
      </div>
    </div>
  );
}

export default AddEditTask;
