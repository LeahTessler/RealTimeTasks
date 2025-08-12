import React, { createContext, useState, useEffect,useContext } from 'react';
import axios from 'axios';


const AuthContext = createContext();

const AuthContextComponent = ({ children }) => {
    const [user, setUser] = useState(null);

    useEffect(() => {
        const getCurrentUser = async () => {
            const { data } = await axios.get('/api/account/getCurrentUser');
            setUser(data);
        }
        getCurrentUser();
    }, []);

    return (
        <AuthContext.Provider value={{ user, setUser }}>
            {children}
        </AuthContext.Provider>

    )

}

const useAuth = () => useContext(AuthContext);

export { useAuth, AuthContextComponent };