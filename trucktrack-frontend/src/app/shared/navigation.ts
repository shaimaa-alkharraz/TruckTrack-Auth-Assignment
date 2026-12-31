export type WorkspaceRole = 'dispatcher' | 'admin' | 'driver' | 'registereduser';

export const roleLabels: Record<WorkspaceRole, string> = {
  dispatcher: 'Dispatcher',
  admin: 'Admin',
  driver: 'Driver',
  registereduser: 'Registered User'
};

export function workspaceRole(value: string | null): WorkspaceRole {
  return value === 'admin' || value === 'driver' || value === 'registereduser'
    ? value
    : 'dispatcher';
}

export interface NavItem {
  label: string;
  path: string;
  icon: string;
}

const operations: NavItem[] = [
  {label:'Dashboard',path:'dashboard',icon:'home'},
  {label:'Live Map',path:'live-tracking',icon:'map'},
  {label:'Trips',path:'trips',icon:'route'},
  {label:'Fleet',path:'trucks',icon:'truck'},
  {label:'Customers',path:'customers',icon:'users'},
  {label:'Zones',path:'zones',icon:'pin'},
  {label:'Alerts',path:'alerts',icon:'warn'},
  {label:'Reports',path:'reports',icon:'chart'}
];

const personal: NavItem[] = [
  {label:'Notifications',path:'notifications',icon:'bell'},
  {label:'Profile',path:'profile',icon:'user'}
];

export function navigationFor(role: WorkspaceRole): NavItem[] {
  if (role === 'registereduser') return [];

  if (role === 'driver') return [
    {label:'Dashboard',path:'dashboard',icon:'home'},
    {label:'My Trips',path:'my-trips',icon:'route'},
    {label:'Tracking',path:'tracking',icon:'map'}, ...personal
  ];

  return [...operations, ...(role === 'admin'
    ? [{label:'Users',path:'users',icon:'shield'}]
    : []), ...personal];
}