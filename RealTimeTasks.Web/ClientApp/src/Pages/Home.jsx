import React, { useState, useEffect, useRef } from 'react';
import { useAuth } from '../AuthContext';
import axios from 'axios';
import { HubConnectionBuilder } from '@microsoft/signalr';


const Home = () => {

    const connectionRef = useRef();
    const { user } = useAuth();
    const [tasks, setTasks] = useState([]);
    const [newTask, setNewTask] = useState('');

    useEffect(() => {
        const loadTasks = async () => {
            const { data } = await axios.get('/api/tasks/getall');
            setTasks(data);
        }

        loadTasks();
    }, []);


    useEffect(() => {
        const connectToHub = async () => {
            const connection = new HubConnectionBuilder().withUrl("/api/tasksHub").build();
            await connection.start();
            connectionRef.current = connection;

            connection.on('allTasks', allTasks => {
                setTasks(allTasks);
            })
        }

        connectToHub();
    }, []);

    const onSubmitTaskClick = async () => {
        await axios.post('/api/tasks/addtask', { title: newTask });
        setNewTask('');
    }


    const onImDoingItClick = async (taskId) => {
        await axios.post('/api/tasks/update', { taskId })
    }

    const onDoneClick = async (taskId) => {
        await axios.post('/api/tasks/markcomplete', {taskId})
    }


    return (
        <div style={{ marginTop: 70 }}>
            <div className="row">
                <div className="col-md-10">
                    <input type="text" onChange={e => setNewTask(e.target.value)} className="form-control" placeholder="Task Title" value={newTask} />
                </div>
                <div className="col-md-2">
                    <button onClick={onSubmitTaskClick} className="btn btn-primary w-100">Add Task</button>
                </div>
            </div>
            <table className="table table-hover table-striped table-bordered mt-3">

                <thead>
                    <tr>
                        <th>Title</th>
                        <th>Status</th>
                    </tr>
                </thead>
                <tbody>
                    {tasks.map(t => <tr key={t.id}>
                        <td>{t.title}</td>
                        <td>
                            {t.userId === null && <button className="btn btn-dark" onClick={() => onImDoingItClick(t.id)}>I'm doing this one!</button>}
                            {(!!t.userId && t.userId === user.id) && <button className="btn btn-success" onClick={()=>onDoneClick(t.id) }>I'm done!</button>}
                            {(!!t.userId && t.userId !== user.id) && <button className="btn btn-warning" disabled>Someone else is doing this</button>}
                        </td>
                    </tr>)}

                </tbody>
            </table>
        </div>
    );
};

export default Home;