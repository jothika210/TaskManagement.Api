import React, { useState, useEffect } from "react";
import AddTask from "./AddTask";
import AddEditTask from "./AddEditTask";
import Activities from "./Activities";
import "./App.css";

const API_BASE = "https://localhost:4000";

function App() {
  const [tasks, setTasks] = useState([]);
  const [selectedTask, setSelectedTask] = useState(null);
  const [showAddTask, setShowAddTask] = useState(false);
  const [showEditTask, setShowEditTask] = useState(false);
  const [showActivities, setShowActivities] = useState(false);
  const [searchName, setSearchName] = useState("");

  const fetchTasks = async () => {
    try {
      const url = searchName
        ? `${API_BASE}/api/Task/search?name=${searchName}`
        : `${API_BASE}/api/Task`;
      const res = await fetch(url);
      const data = await res.json();
      setTasks(data);
    } catch (err) {
      console.error(err);
    }
  };

  useEffect(() => {
    fetchTasks();
  }, []);

  const handleAddTaskClick = () => {
    setShowAddTask(true);
  };

  const handleEditTaskClick = (task) => {
    setSelectedTask(task);
    setShowEditTask(true);
  };

  const handleDeleteTask = async (id) => {
    if (!window.confirm("Are you sure you want to delete this task?")) return;
    await fetch(`${API_BASE}/api/Task/${id}`, { method: "DELETE" });
    fetchTasks();
  };

  const handleCompleteTask = async (id) => {
    await fetch(`${API_BASE}/api/Task/${id}/complete`, { method: "POST" });
    fetchTasks();
  };

  const handleShowActivities = (task) => {
    setSelectedTask(task);
    setShowActivities(true);
  };

  const handleSearch = (e) => {
    e.preventDefault();
    fetchTasks();
  };

  return (
    <div className="app-container">
      <h1>Task Management 📝</h1>

      <div className="actions-bar">
        <button className="btn-primary" onClick={handleAddTaskClick}>Add Task</button>
        <form onSubmit={handleSearch}>
          <input
            type="text"
            placeholder="Search by task name..."
            value={searchName}
            onChange={(e) => setSearchName(e.target.value)}
          />
          <button type="submit" className="btn-secondary">Search</button>
        </form>
      </div>

      <table className="task-table">
        <thead>
          <tr>
            <th>Name</th>
            <th>Tags</th>
            <th>Assigned To</th>
            <th>Due Date</th>
            <th>Status</th>
            <th>Color</th>
            <th>Actions</th>
          </tr>
        </thead>
        <tbody>
          {tasks.map((task) => (
            <tr key={task.id}>
              <td>{task.taskName}</td>
              <td>{(task.tags || []).join(", ")}</td>
              <td>{task.assignedTo}</td>
              <td>{new Date(task.dueDate).toLocaleString()}</td>
              <td>{task.status}</td>
              <td>
                <span
                  style={{
                    display: "inline-block",
                    width: "20px",
                    height: "20px",
                    backgroundColor: task.color,
                    border: "1px solid #000",
                  }}
                />
              </td>
              <td>
                <button className="btn-edit" onClick={() => handleEditTaskClick(task)}>Edit</button>
                <button className="btn-delete" onClick={() => handleDeleteTask(task.id)}>Delete</button>
                <button className="btn-complete" onClick={() => handleCompleteTask(task.id)}>Complete</button>
                <button className="btn-activities" onClick={() => handleShowActivities(task)}>Activities</button>
              </td>
            </tr>
          ))}
        </tbody>
      </table>

      {showAddTask && (
        <AddTask
          onClose={() => { setShowAddTask(false); fetchTasks(); }}
          API_BASE={API_BASE}
        />
      )}

      {showEditTask && selectedTask && (
        <AddEditTask
          task={selectedTask}
          onClose={() => { setShowEditTask(false); fetchTasks(); }}
          API_BASE={API_BASE}
        />
      )}

      {showActivities && selectedTask && (
        <Activities
          task={selectedTask}
          onClose={() => { setShowActivities(false); fetchTasks(); }}
          API_BASE={API_BASE}
        />
      )}
    </div>
  );
}

export default App;
