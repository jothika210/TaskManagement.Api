import React, { useState, useEffect } from "react";
import "./Activities.css";

function Activities({ task, onClose, API_BASE }) {
  const [activities, setActivities] = useState([]);
  const [newActivity, setNewActivity] = useState({ description: "", doneBy: "", activityDate: "" });

  const fetchActivities = async () => {
    try {
     
      const res = await fetch(`${API_BASE}/api/Task/${task.id}/activities`);
      const data = await res.json();
      setActivities(data);
    } catch (err) {
      console.error(err);
    }
  };

  useEffect(()=>{ fetchActivities(); }, [task]);

  const handleAddActivity = async () => {
    try {
      await fetch(`${API_BASE}/api/Task/${task.id}/activities`, {
        method: "POST",
        headers: {"Content-Type":"application/json"},
        body: JSON.stringify([newActivity])
      });
      setNewActivity({ description: "", doneBy: "", activityDate: "" });
      fetchActivities();
    } catch(err) { console.error(err); }
  };

  return (
    <div className="modal">
      <div className="modal-content">
        <h2>Activities for: {task.taskName}</h2>
        <table className="activity-table">
          <thead>
            <tr><th>Description</th><th>Done By</th><th>Date</th></tr>
          </thead>
          <tbody>
            {activities.map(a => (
              <tr key={a.id}>
                <td>{a.description}</td>
                <td>{a.doneBy}</td>
                <td>{new Date(a.activityDate).toLocaleString()}</td>
              </tr>
            ))}
          </tbody>
        </table>

        <h3>Add Activity</h3>
        <input type="text" placeholder="Description" value={newActivity.description} onChange={e=>setNewActivity({...newActivity, description:e.target.value})} />
        <input type="text" placeholder="Done By" value={newActivity.doneBy} onChange={e=>setNewActivity({...newActivity, doneBy:e.target.value})} />
        <input type="datetime-local" value={newActivity.activityDate} onChange={e=>setNewActivity({...newActivity, activityDate:e.target.value})} />
        <button onClick={handleAddActivity} className="btn-primary">Add Activity</button>

        <button onClick={onClose} className="btn-secondary">Close</button>
      </div>
    </div>
  );
}

export default Activities;
