import React from 'react';
import { Navigate } from 'react-router-dom';
import ProtectedRoute from '../components/ProtectedRoute';

// HMS pages
import HmsDashboard from '../components/hms/dashboard/hmsSidebar';

// HMS — Patients
import PatientList from '../components/hms/patients/PatientList';
import PatientForm from '../components/hms/patients/PatientForm';
import PatientMergePage from '../components/hms/patients/PatientMergePage';
import PatientDetails from '../components/hms/patients/PatientDetails';

import DoctorList from '../components/hms/doctors/DoctorList';
import DoctorForm from '../components/hms/doctors/DoctorForm';
import DoctorDetails from '../components/hms/doctors/DoctorDetails';
import DoctorSchedulesListPage from '../components/hms/doctors/DoctorSchedulesListPage';
import DoctorLeaveListPage from '../components/hms/doctors/DoctorLeaveListPage';
import DoctorCommissionListPage from '../components/hms/doctors/DoctorCommissionListPage';

import AppointmentListPage from '../components/hms/appointments/AppointmentListPage';
import LiveQueuePage from '../components/hms/queue/LiveQueuePage';
import WalkInPage from '../components/hms/walkin/WalkInPage';
import ConsultationListPage from '../components/hms/clinical/ConsultationListPage';
import ConsultationPage from '../components/hms/clinical/ConsultationPage';

const hmsRoutes = [
  // ─────────────────────────────────────────────────────────────
  // Dashboard
  // ─────────────────────────────────────────────────────────────
  {
    path: '/hms/dashboard',
    element: (
      <ProtectedRoute allowedAccountTypes={['HMS']}>
        <HmsDashboard />
      </ProtectedRoute>
    ),
  },

  // ─────────────────────────────────────────────────────────────
  // Patients
  // ─────────────────────────────────────────────────────────────
  {
    path: '/hms/patients',
    element: (
      <ProtectedRoute allowedAccountTypes={['HMS']}>
        <PatientList />
      </ProtectedRoute>
    ),
  },
  {
    path: '/hms/patients/new',
    element: (
      <ProtectedRoute allowedAccountTypes={['HMS']}>
        <PatientForm />
      </ProtectedRoute>
    ),
  },
  {
    path: '/hms/patients/merge',
    element: (
      <ProtectedRoute allowedAccountTypes={['HMS']}>
        <PatientMergePage />
      </ProtectedRoute>
    ),
  },
  {
    path: '/hms/patients/:id',
    element: (
      <ProtectedRoute allowedAccountTypes={['HMS']}>
        <PatientDetails />
      </ProtectedRoute>
    ),
  },
  {
    path: '/hms/patients/:id/edit',
    element: (
      <ProtectedRoute allowedAccountTypes={['HMS']}>
        <PatientForm />
      </ProtectedRoute>
    ),
  },

  // ─────────────────────────────────────────────────────────────
  // Doctors — specific paths first, then :id
  // ─────────────────────────────────────────────────────────────
  {
    path: '/hms/doctors',
    element: (
      <ProtectedRoute allowedAccountTypes={['HMS']}>
        <DoctorList />
      </ProtectedRoute>
    ),
  },
  {
    path: '/hms/doctors/new',
    element: (
      <ProtectedRoute allowedAccountTypes={['HMS']}>
        <DoctorForm />
      </ProtectedRoute>
    ),
  },
  {
    path: '/hms/doctors/schedules',
    element: (
      <ProtectedRoute allowedAccountTypes={['HMS']}>
        <DoctorSchedulesListPage />
      </ProtectedRoute>
    ),
  },
  {
    path: '/hms/doctors/leave',
    element: (
      <ProtectedRoute allowedAccountTypes={['HMS']}>
        <DoctorLeaveListPage />
      </ProtectedRoute>
    ),
  },
  {
    path: '/hms/doctors/commissions',
    element: (
      <ProtectedRoute allowedAccountTypes={['HMS']}>
        <DoctorCommissionListPage />
      </ProtectedRoute>
    ),
  },
  {
    path: '/hms/doctors/:id',
    element: (
      <ProtectedRoute allowedAccountTypes={['HMS']}>
        <DoctorDetails />
      </ProtectedRoute>
    ),
  },
  {
    path: '/hms/doctors/:id/edit',
    element: (
      <ProtectedRoute allowedAccountTypes={['HMS']}>
        <DoctorForm />
      </ProtectedRoute>
    ),
  },

  // ─────────────────────────────────────────────────────────────
  // Front Desk
  // ─────────────────────────────────────────────────────────────
  {
    path: '/hms/frontdesk/queue',
    element: (
      <ProtectedRoute allowedAccountTypes={['HMS']}>
        <LiveQueuePage />
      </ProtectedRoute>
    ),
  },
  {
    path: '/hms/frontdesk/appointments',
    element: (
      <ProtectedRoute allowedAccountTypes={['HMS']}>
        <AppointmentListPage />
      </ProtectedRoute>
    ),
  },
  {
    path: '/hms/frontdesk/walkin',
    element: (
      <ProtectedRoute allowedAccountTypes={['HMS']}>
        <WalkInPage />
      </ProtectedRoute>
    ),
  },

  // ─────────────────────────────────────────────────────────────
  // Clinical
  // ─────────────────────────────────────────────────────────────
  // {
  //   path: '/hms/clinical/consultation',
  //   element: (
  //     <ProtectedRoute allowedAccountTypes={['HMS']}>
  //       <ConsultationListPage />
  //     </ProtectedRoute>
  //   ),
  // },
  // {
  //   path: '/hms/clinical/consultation/:id',
  //   element: (
  //     <ProtectedRoute allowedAccountTypes={['HMS']}>
  //       <ConsultationPage />
  //     </ProtectedRoute>
  //   ),
  // },

  // ─────────────────────────────────────────────────────────────
// Clinical
// ─────────────────────────────────────────────────────────────

// 1. List — sidebar "Consultations" goes here
{
  path: '/hms/clinical/consultations',        // plural
  element: (
    <ProtectedRoute allowedAccountTypes={['HMS']}>
      <ConsultationListPage />
    </ProtectedRoute>
  ),
},

// 2. Launcher — "Start" button goes here
{
  path: '/hms/clinical/consultation/new',
  element: (
    <ProtectedRoute allowedAccountTypes={['HMS']}>
      <ConsultationPage />
    </ProtectedRoute>
  ),
},

// 3. Workspace — "Open/Resume", refresh, bookmarks
{
  path: '/hms/clinical/consultation/:id',
  element: (
    <ProtectedRoute allowedAccountTypes={['HMS']}>
      <ConsultationPage />
    </ProtectedRoute>
  ),
},

// 4. Safety net: bare singular → plural list
{
  path: '/hms/clinical/consultation',
  element: <Navigate to="/hms/clinical/consultations" replace />,
},
];

export default hmsRoutes;