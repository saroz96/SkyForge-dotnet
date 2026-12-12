import React from 'react';
import { Outlet } from 'react-router-dom';
import HmsSidebar from './hmsSidebar';
import { useAuth } from '../../../context/AuthContext';

const HmsLayout = () => {
  const { currentUser } = useAuth();

  return (
    <div style={{ display: 'flex', minHeight: '100vh', background: '#f8fafc' }}>
      <HmsSidebar currentUser={currentUser} />

      <div
        style={{
          flex: 1,
          display: 'flex',
          flexDirection: 'column',
          minWidth: 0,
          overflow: 'hidden',
        }}
      >
        {/* Optional top bar — add <HmsHeader /> here if you build one */}
        {/* <HmsHeader currentUser={currentUser} /> */}

        <main
          style={{
            flex: 1,
            overflow: 'auto',
            padding: 0,
          }}
        >
          <Outlet />
        </main>
      </div>
    </div>
  );
};

export default HmsLayout;