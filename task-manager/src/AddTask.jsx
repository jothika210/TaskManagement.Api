import React, { useState } from "react";
import "./AddTask.css";

function AddTask({ onClose, API_BASE }) {
  const [tasks, setTasks] = useState([
    { taskName: "", tags: [""], dueDate: "", color: "#000000", assignedTo: "" },
  ]);
  const [loading, setLoading] = useState(false);

  const handleChange = (index, e) => {
    const { name, value } = e.target;
    const updated = [...tasks];
    updated[index][name] = value;
    setTasks(updated);
  };

  const handleTagChange = (taskIndex, tagIndex, value) => {
    const updated = [...tasks];
    updated[taskIndex].tags[tagIndex] = value;
    setTasks(updated);
  };

  const addTagField = (taskIndex) => {
    const updated = [...tasks];
    updated[taskIndex].tags.push("");
    setTasks(updated);
  };

  const removeTagField = (taskIndex, tagIndex) => {
    const updated = [...tasks];
    updated[taskIndex].tags.splice(tagIndex, 1);
    setTasks(updated);
  };

  const addTaskField = () => {
    setTasks([
      ...tasks,
      { taskName: "", tags: [""], dueDate: "", color: "#000000", assignedTo: "" },
    ]);
  };

  const handleSubmit = async (e) => {
    e.preventDefault();
    setLoading(true);
    try {
      const res = await fetch(`${API_BASE}/api/Task`, {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify(tasks),
      });

      if (!res.ok) throw new Error("Failed to add task");

      // Success, just close modal
      onClose();
    } catch (err) {
      console.error("Error adding task:", err);
      alert("⚠️ Failed to add task. Check console for details.");
    } finally {
      setLoading(false);
    }
  };

  return (
    <div className="modal">
      <div className="modal-content">
        <h2>Add Task</h2>

        <form onSubmit={handleSubmit}>
          {tasks.map((task, taskIndex) => (
            <div key={taskIndex} className="task-card">
              <label>Task Name:</label>
              <input
                type="text"
                name="taskName"
                value={task.taskName}
                onChange={(e) => handleChange(taskIndex, e)}
                required
              />

              <label>Tags:</label>
              {task.tags.map((tag, tagIndex) => (
                <div key={tagIndex} className="tag-row">
                  <input
                    type="text"
                    value={tag}
                    onChange={(e) =>
                      handleTagChange(taskIndex, tagIndex, e.target.value)
                    }
                  />
                  {tagIndex > 0 && (
                    <button
                      type="button"
                      className="btn-delete"
                      onClick={() => removeTagField(taskIndex, tagIndex)}
                    >
                      Remove
                    </button>
                  )}
                </div>
              ))}
              <button
                type="button"
                className="btn-add"
                onClick={() => addTagField(taskIndex)}
              >
                + Add Tag
              </button>

              <label>Due Date:</label>
              <input
                type="datetime-local"
                name="dueDate"
                value={task.dueDate}
                onChange={(e) => handleChange(taskIndex, e)}
                required
              />

              <label>Color:</label>
              <input
                type="color"
                name="color"
                value={task.color}
                onChange={(e) => handleChange(taskIndex, e)}
              />

              <label>Assigned To:</label>
              <input
                type="text"
                name="assignedTo"
                value={task.assignedTo}
                onChange={(e) => handleChange(taskIndex, e)}
                required
              />
            </div>
          ))}

          <div className="form-actions">
            <button type="button" className="btn-secondary" onClick={addTaskField}>
              + Add Another Task
            </button>
            <button type="submit" className="btn-primary" disabled={loading}>
              {loading ? "Submitting..." : "Submit Tasks"}
            </button>
            <button type="button" className="btn-cancel" onClick={onClose}>
              Cancel
            </button>
          </div>
        </form>
      </div>
    </div>
  );
}

export default AddTask;
