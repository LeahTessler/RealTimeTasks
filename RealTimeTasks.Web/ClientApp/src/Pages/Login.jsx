import { useState } from 'react';
import { useNavigate, Link } from 'react-router-dom';
import axios from 'axios';
import { useAuth } from '../AuthContext';

const Login = () => {

    const [userInfo, setUserInfo] = useState({
        email: '',
        password: ''

    });
    const [validLogin, setValidLogin] = useState(true);
    const { setUser } = useAuth();
    const navigate = useNavigate();

    const onTextChange = e => {
        const copy = { ...userInfo };
        copy[e.target.name] = e.target.value;
        setUserInfo(copy);

    }

    const onFormSubmit = async e => {
        e.preventDefault();
        const { data } = await axios.post('/api/account/login', userInfo);
        const isValidLogin = !!data;
        setValidLogin(isValidLogin);
        if (validLogin) {
            setUser(data);
            navigate('/');

        }

    }



    return (
        <div className="row" style={{ minHeight: "80vh", display: "flex", alignItems: "center" }}>
            <div className="col-md-6 offset-md-3 bg-light p-4 rounded shadow">
                <h3>Log in to your account</h3>
                {!validLogin && <span className='text-danger'>Invalid username or password. Please try again.</span>}
                <form onSubmit={onFormSubmit}>
                    <input onChange={onTextChange} value={userInfo.email} type="text" name="email" placeholder="Email" className="form-control" />
                    <br />
                    <input onChange={onTextChange} value={userInfo.password} type="password" name="password" placeholder="Password" className="form-control" />
                    <br />
                    <button className="btn btn-primary">Login</button>
                </form>
                <Link to="/signup">Sign up for a new account</Link>
            </div>
        </div>
    )

}

export default Login;
