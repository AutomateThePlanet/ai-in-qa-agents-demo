# _root

> Group: _root | 8 documents | ~19,588 tokens
> Last indexed: 2026-12-14T10:51:38Z

---

### docs/admin-portal.md
- **Title:** QA Testing Requirements - Admin Portal
- **Size:** 12 KB | **Words:** 1,497 | **Tokens:** ~1,946
- **Last Modified:** 2026-12-14
- **Key Entities:** ### Feature Toggles, ### Performance Flags, ### Test Mode Flags, ## Test Data Requirements

### Admin Accounts, admin@city.gov / password123 - System administrator, Testing Requirements, Admin Portal, Overview
This, City Services Portal, The Admin, Admin User Journey Map, Primary User Flows, System Configuration Flow, User Management Flow, Database Management Flow, Functional Testing Requirements, Admin Login, Super Access, Test Scenarios, Admin Authentication

| Section | Summary |
|---------|---------|
| Overview | This document outlines comprehensive testing requirements for the Admin interface of the City Services Portal. The Admin portal provides system configuration, user management, feature flags, database ... |
| Admin User Journey Map |  |
|   ↳ Primary User Flows | 1. **System Configuration Flow** - Login → Admin dashboard → Configure settings → Manage feature flags → Monitor system 2. **User Management Flow** - View users → Create/Edit users → Assign roles → Ma... |
| Functional Testing Requirements |  |
|   ↳ 1. Authentication and Authorization | **Priority**: Critical **Test Scenarios**: 1. **Admin Authentication** - Valid admin credentials (admin@city.gov / password123) - Multi-factor authentication (if enabled) - Session management - Super ... |
|   ↳ 2. Testing Flags Management | **Priority**: Critical **Test Scenarios**: 1. **Flag Categories** - Bug Simulation flags - Feature Toggle flags - Performance Testing flags - Testing Mode flags - Master Control flag 2. **Flag Managem... |
|   ↳ 3. User Management | **Priority**: Critical **Test Scenarios**: 1. **User CRUD Operations** - Create new users - View user details - Edit user information - Deactivate/Delete users - Bulk user operations 2. **Role Assignm... |
|   ↳ 4. Database Management | **Priority**: High **Test Scenarios**: 1. **Data Operations** - View database statistics - Execute queries (read-only) - Export data - Import test data - Data validation 2. **Backup and Restore** - Cr... |
|   ↳ 5. System Configuration | **Priority**: Medium **Test Scenarios**: 1. **Global Settings** - System name and branding - Default language - Time zone settings - Date/time formats - Currency settings 2. **Email Configuration** - ... |
|   ↳ 6. Monitoring and Analytics | **Priority**: High **Test Scenarios**: 1. **Performance Monitoring** - CPU usage graphs - Memory utilization - Database performance - API response times - Error rates 2. **Usage Analytics** - Active u... |
|   ↳ 7. Audit and Compliance | **Priority**: Critical **Test Scenarios**: 1. **Activity Logging** - All admin actions logged - User modifications tracked - Configuration changes recorded - Data access logged - Security events captu... |
|   ↳ 8. Emergency Procedures | **Priority**: Critical **Test Scenarios**: 1. **Emergency Shutdown** - Maintenance mode toggle - Disable all logins - Freeze data changes - Emergency notifications - System lockdown 2. **Recovery Proc... |
| Testing Flag Categories |  |
|   ↳ Bug Simulation Flags | ``` API_Random500 - Random server errors API_SlowRequests - Slow API responses API_UploadIntermittentFail - Upload failures DB_ConnectionTimeout - Database timeouts Auth_SessionExpireEarly - Short ses... |
|   ↳ Feature Toggles | ``` FEATURE_AdvancedSearch - Enhanced search FEATURE_BulkOperations - Bulk actions FEATURE_AIAssistant - AI capabilities FEATURE_DarkMode - Dark theme FEATURE_EmailDigest - Email batching FEATURE_Mobi... |
|   ↳ Performance Flags | ``` PERF_DisableCache - No caching PERF_VerboseLogging - Detailed logs PERF_SimulateHighLoad - Load simulation PERF_LimitConcurrency - Request limiting ``` |
|   ↳ Test Mode Flags | ``` TEST_MockEmails - Email interception TEST_FastAnimations - Speed up UI TEST_ShowTestData - Mark test data TEST_BypassValidation - Skip validation ``` |
| Test Data Requirements |  |
|   ↳ Admin Accounts | ``` admin@city.gov / password123 - System administrator ``` |
|   ↳ Test Users | - Mix of all roles - Various statuses - Different departments - Test permissions |
|   ↳ System Data | - Feature flags configured - Audit logs populated - Test configurations - Backup files |
| Security Considerations |  |
|   ↳ Access Control | - Admin-only endpoints - IP restrictions - Session security - Audit everything - Emergency procedures |
|   ↳ Data Protection | - Sensitive data handling - Encryption requirements - Backup security - Log sanitization - PII protection |
| Performance Requirements |  |
|   ↳ Response Times | - Flag toggle: <500ms - User search: <1 second - Report generation: <5 seconds - Backup creation: Based on size - System stats: Real-time |
|   ↳ Reliability | - 99.99% uptime for admin - Zero data loss - Instant flag effects - Reliable backups - Audit completeness |
| Error Handling | **Priority**: High **Test Scenarios**: 1. **Configuration Errors** - Invalid settings - Conflicting flags - Permission conflicts - Data inconsistencies - System conflicts 2. **Operation Failures** - B... |

---

### docs/api.md
- **Title:** City Services Portal - API Documentation
- **Size:** 26 KB | **Words:** 2,910 | **Tokens:** ~3,783
- **Last Modified:** 2026-12-14
- **Key Entities:** ### API Version
Current Version:, ### Content Type
All requests and responses use, Authorization: Bearer <token>, ### Error Response, ### Pagination Response, **Response:**, **Error Responses:**
-, : Invalid credentials
-, json
{
  "refreshToken": "eyJhbGciOiJIUzI1NiIs..."
}, json
{
  "email": "user@example.com"
}, **Request Body:**, **Request Body (Partial Update):**, json
{
  "enabled": true,
  "value": true
}, ## WebSocket Events

### Connection, #### request:commented
Emitted when a comment is added., #### notification
Personal notifications for user., ### Rate Limit Exceeded Response, ### Postman Collection
Download:, ### Example cURL Commands

**Login:**, **Get Requests:**

| Section | Summary |
|---------|---------|
| Base Information |  |
|   ↳ Base URL | ``` Development: http://localhost:3001/api Staging: https://staging-api.cityservices.gov/api Production: https://api.cityservices.gov/api ``` |
|   ↳ API Version | Current Version: `v1` |
|   ↳ Content Type | All requests and responses use `application/json` unless specified otherwise. |
| Authentication |  |
|   ↳ Overview | The API uses JWT (JSON Web Tokens) for authentication. Tokens must be included in the Authorization header for protected endpoints. |
|   ↳ Token Format | ``` Authorization: Bearer <token> ``` |
|   ↳ Token Lifetime | - Access Token: 30 minutes - Refresh Token: 7 days - Token includes: userId, email, role, iat, exp |
| Common Response Format |  |
|   ↳ Success Response | ```json { "success": true, "data": { // Response data }, "correlationId": "req_1234567890_abc", "timestamp": "2025-01-15T10:30:00Z" } ``` |
|   ↳ Error Response | ```json { "success": false, "error": { "code": "VALIDATION_ERROR", "message": "Invalid input data", "details": [ { "field": "email", "message": "Invalid email format" } ] }, "correlationId": "req_1234... |
|   ↳ Pagination Response | ```json { "success": true, "data": [], "pagination": { "page": 1, "limit": 20, "total": 150, "totalPages": 8, "hasNext": true, "hasPrev": false }, "correlationId": "req_1234567890_abc" } ``` |
| Error Codes | \| Code \| HTTP Status \| Description \| \|------\|------------\|-------------\| \| UNAUTHORIZED \| 401 \| Missing or invalid authentication \| \| FORBIDDEN \| 403 \| Insufficient permissions \| \| NOT_FOUND \| 404 \| R... |
| API Endpoints |  |
|   ↳ Authentication Endpoints | Register a new citizen user account. **Request Body:** ```json { "email": "user@example.com", "password": "SecurePass123!", "firstName": "John", "lastName": "Doe", "phone": "+1234567890" } ``` **Respo... |
|   ↳ Service Request Endpoints | Get list of service requests (filtered by user role). **Headers:** ``` Authorization: Bearer <token> ``` **Query Parameters:** \| Parameter \| Type \| Description \| Default \| \|-----------\|------\|--------... |
|   ↳ User Management Endpoints | Get list of users (Admin only). **Headers:** ``` Authorization: Bearer <token> ``` **Query Parameters:** \| Parameter \| Type \| Description \| \|-----------\|------\|-------------\| \| page \| number \| Page nu... |
|   ↳ Reports Endpoints | Get dashboard statistics. **Headers:** ``` Authorization: Bearer <token> ``` **Query Parameters:** \| Parameter \| Type \| Description \| \|-----------\|------\|-------------\| \| dateFrom \| string \| Start dat... |
|   ↳ Admin Endpoints | Get all feature flags. **Headers:** ``` Authorization: Bearer <token> ``` **Response:** `200 OK` ```json { "success": true, "data": [ { "id": "flag_001", "name": "API_Random500", "description": "Rando... |
|   ↳ Search Endpoints | Global search across requests. **Headers:** ``` Authorization: Bearer <token> ``` **Query Parameters:** \| Parameter \| Type \| Description \| \|-----------\|------\|-------------\| \| q \| string \| Search quer... |
|   ↳ File Management Endpoints | Download file attachment. **Headers:** ``` Authorization: Bearer <token> ``` **Response:** `200 OK` - Content-Type: Based on file type - Content-Disposition: attachment; filename="file.jpg" - Binary f... |
|   ↳ Health Check Endpoints | System health check. **Response:** `200 OK` ```json { "status": "healthy", "timestamp": "2024-01-17T10:00:00Z", "version": "1.0.0", "services": { "database": "connected", "redis": "connected", "email"... |
| WebSocket Events |  |
|   ↳ Connection | ```javascript const socket = io('http://localhost:3001', { auth: { token: 'Bearer <jwt_token>' } }); ``` |
|   ↳ Events | Emitted when a request is updated. ```json { "requestId": "req_123", "changes": { "status": "IN_PROGRESS", "assignedTo": "usr_789" }, "timestamp": "2024-01-17T10:00:00Z" } ``` Emitted when a comment i... |
| Rate Limiting |  |
|   ↳ Limits by Endpoint Type | \| Endpoint Type \| Limit \| Window \| \|--------------\|-------\|---------\| \| Authentication \| 5 requests \| 1 minute \| \| Read (GET) \| 100 requests \| 1 minute \| \| Write (POST/PUT) \| 50 requests \| 1 minute \| ... |
|   ↳ Rate Limit Headers | ``` X-RateLimit-Limit: 100 X-RateLimit-Remaining: 95 X-RateLimit-Reset: 1642416000 ``` |
|   ↳ Rate Limit Exceeded Response | ```json { "success": false, "error": { "code": "RATE_LIMIT_EXCEEDED", "message": "Too many requests", "retryAfter": 60 } } ``` |
| Webhook Configuration |  |
|   ↳ Webhook Events | - request.created - request.updated - request.completed - user.registered - system.alert |
|   ↳ Webhook Payload | ```json { "event": "request.created", "timestamp": "2024-01-17T10:00:00Z", "data": { "requestId": "req_123", "title": "New service request" }, "signature": "sha256=..." } ``` |
|   ↳ Webhook Security | - HMAC signature validation - Retry logic with exponential backoff - Dead letter queue for failed deliveries |
| API Testing |  |
|   ↳ Swagger Documentation | Available at: `http://localhost:3001/api-docs` |
|   ↳ Postman Collection | Download: `http://localhost:3001/api/postman-collection` |
|   ↳ Example cURL Commands | **Login:** ```bash curl -X POST http://localhost:3001/api/auth/login \ -H "Content-Type: application/json" \ -d '{"email":"john@example.com","password":"password123"}' ``` **Get Requests:** ```bash cu... |
| SDK Examples |  |
|   ↳ JavaScript/TypeScript | ```typescript import { CityServicesAPI } from '@cityservices/sdk'; const api = new CityServicesAPI({ baseURL: 'http://localhost:3001/api', token: 'your-jwt-token' }); // Get requests const requests = ... |
|   ↳ Python | ```python from cityservices import CityServicesClient client = CityServicesClient( base_url="http://localhost:3001/api", token="your-jwt-token" ) requests = client.requests.list( status="SUBMITTED", l... |
| Changelog |  |
|   ↳ Version 1.0.0 (Current) | - Initial API release - Authentication system - Request management - User management - Basic reporting - File uploads - WebSocket support |
|   ↳ Planned Features (v2.0) | - GraphQL endpoint - Batch operations - Advanced analytics - AI-powered categorization - Mobile push notifications - Third-party integrations --- *API Version: 1.0.0* *Last Updated: 2025* *For Worksho... |

---

### docs/citizen-portal.md
- **Title:** QA Testing Requirements - Citizen Portal
- **Size:** 15 KB | **Words:** 2,076 | **Tokens:** ~2,698
- **Last Modified:** 2026-12-14
- **Key Entities:** Testing Requirements, Citizen Portal, Overview
This, City Services Portal, The Citizen, Citizen User Journey Map, Primary User Flows, Time User Flow, Returning User Flow, My Requests, Public Browse Flow, Request Lifecycle Flow, Functional Testing Requirements, Account Management, New User Registration, Test Scenarios, Successful Registration, Registration Validation, Error Handling, Expected Results

| Section | Summary |
|---------|---------|
| Overview | This document outlines comprehensive testing requirements specifically for the Citizen user interface and functionality of the City Services Portal. The Citizen portal is the primary public-facing int... |
| Citizen User Journey Map |  |
|   ↳ Primary User Flows | 1. **First-Time User Flow** - Landing page → Registration → Email confirmation → Login → First request submission 2. **Returning User Flow** - Login → My Requests page → View existing requests → Submi... |
| Functional Testing Requirements |  |
|   ↳ 1. Registration and Account Management | **Priority**: Critical **Test Scenarios**: 1. **Successful Registration** - Valid email format - Strong password (8+ chars, uppercase, lowercase, number, special) - First name and last name provided -... |
|   ↳ 2. Service Request Submission | **Priority**: Critical **Test Scenarios**: **Step 1: Basic Information** - Title field (required, min 10 characters) - Description field (required, min 50 characters) - Category selection dropdown (14... |
|   ↳ 3. Request Tracking and Management | **Priority**: High **Test Scenarios**: 1. **Page Layout** - Page title "My Requests" - "Create New Request" button (top right) - Filter panel with collapsible card - Data grid with requests - Paginati... |
|   ↳ 4. Search and Filtering | **Priority**: Medium **Test Scenarios**: 1. **Text Search** - Search field in filter panel - Searches in title and description - Case-insensitive search - Partial word matching - Clear search with X b... |
|   ↳ 5. Navigation and UI Elements | **Priority**: High **Test Scenarios**: 1. **Main Navigation** - App header with logo - User menu (profile icon) - Language selector - Logout option - Responsive hamburger menu (mobile) 2. **Citizen Me... |
|   ↳ 6. Internationalization (i18n) | **Priority**: High **Test Scenarios**: 1. **Language Selection** - Language selector in header - Available languages: English, Spanish, Bulgarian - Language persists in session - Default to browser la... |
|   ↳ 7. Data Grid Features | **Priority**: High **Test Scenarios**: 1. **Grid Operations** - Column sorting (click header) - Column resizing - Column reordering - Row selection - Row click navigation - Pagination controls 2. **Gr... |
|   ↳ 8. Error Handling and Edge Cases | **Priority**: High **Test Scenarios**: 1. **API Errors** - 500 server errors (with feature flag) - 404 not found - 401 unauthorized - Network timeout - Slow responses (with feature flag) 2. **Form Err... |
| Test Data Requirements |  |
|   ↳ User Accounts | ``` john@example.com / password123 - Standard citizen with multiple requests jane@example.com / password123 - New citizen with single request bob@example.com / password123 - Frequent user with 20+ req... |
|   ↳ Test Categories | - roads-transportation - street-lighting - waste-management - water-sewer - parks-recreation - public-safety - building-permits - snow-removal - traffic-signals - sidewalk-maintenance - tree-services ... |
|   ↳ Test Priorities | - LOW - Routine maintenance - MEDIUM - Standard requests - HIGH - Important issues - URGENT - Safety concerns |
|   ↳ Test Statuses | - SUBMITTED - New request - TRIAGED - Reviewed by clerk - IN_PROGRESS - Being worked on - WAITING_ON_CITIZEN - Needs input - RESOLVED - Work completed - CLOSED - Verified and closed - REJECTED - Reque... |

---

### docs/clerk-portal.md
- **Title:** QA Testing Requirements - Clerk Portal
- **Size:** 13 KB | **Words:** 1,687 | **Tokens:** ~2,193
- **Last Modified:** 2026-12-14
- **Key Entities:** Testing Requirements, Clerk Portal, Overview
This, City Services Portal, The Clerk, Clerk User Journey Map, Primary User Flows, Dashboard Access, Clerk Inbox, Request Processing Flow, Bulk Operations Flow, Communication Flow, Functional Testing Requirements, Clerk Login, Access Control, Test Scenarios, Successful Login, Access Control Verification, All Requests, Session Management

| Section | Summary |
|---------|---------|
| Overview | This document outlines comprehensive testing requirements specifically for the Clerk user interface and functionality of the City Services Portal. The Clerk portal provides tools for city staff to pro... |
| Clerk User Journey Map |  |
|   ↳ Primary User Flows | 1. **Login and Dashboard Access** - Login → Clerk Inbox → Split-view interface 2. **Request Processing Flow** - View request list → Select request → Review details → Update status → Assign to departme... |
| Functional Testing Requirements |  |
|   ↳ 1. Authentication and Authorization | **Priority**: Critical **Test Scenarios**: 1. **Successful Login** - Valid clerk credentials (mary.clerk@city.gov / password123) - JWT token generated - Redirect to clerk inbox - Role-based menu items... |
|   ↳ 2. Clerk Inbox Split-View Interface | **Priority**: Critical **Test Scenarios**: 1. **Layout Structure** - Left panel: Request list - Right panel: Request details - Responsive splitting (adjustable width) - Proper scrolling in both panels... |
|   ↳ 3. Filtering and Search | **Priority**: High **Test Scenarios**: 1. **Status Filter** - Dropdown with options: All, SUBMITTED, TRIAGED, IN_PROGRESS, etc. - Filters apply immediately - Request list updates - Count updates accor... |
|   ↳ 4. Request Processing | **Priority**: Critical **Test Scenarios**: 1. **Status Update Dialog** - Opens when status action clicked - Shows current status - Dropdown for new status - Reason/notes field - Confirm and Cancel but... |
|   ↳ 5. Request Details Management | **Priority**: High **Test Scenarios**: 1. **Information Display** - All submitted fields visible - Formatted dates and times - Priority and status badges - Category displayed - Location information - ... |
|   ↳ 6. Bulk Operations | **Priority**: Medium **Test Scenarios**: 1. **Selection Mode** - Checkbox for each request - Select all option - Selection count displayed - Clear selection button 2. **Bulk Status Update** - Select m... |
|   ↳ 7. Quick Actions | **Priority**: Medium **Test Scenarios**: 1. **Triage Button** - One-click to mark as TRIAGED - Available for SUBMITTED requests - Confirmation required - Updates immediately 2. **Reject Button** - Ope... |
|   ↳ 8. Performance and Load Handling | **Priority**: High **Test Scenarios**: 1. **Large Request Lists** - Handle 1000+ requests - Pagination works smoothly - Filters remain responsive - Search performs well 2. **Concurrent Updates** - Mul... |
| Test Data Requirements |  |
|   ↳ User Accounts | ``` mary.clerk@city.gov / password123 - Experienced clerk sarah.clerk@city.gov / password123 - New clerk ``` |
|   ↳ Test Requests | - Mix of all statuses (SUBMITTED, TRIAGED, IN_PROGRESS, etc.) - Various priorities (LOW to URGENT) - Different categories - With and without attachments - Various age of requests |
|   ↳ Departments | - Public Works - Parks & Recreation - Utilities - Waste Management - Public Safety |
|   ↳ Field Agents | ``` agent1@city.gov - Public Works specialist agent2@city.gov - Parks & Recreation agent3@city.gov - Utilities ``` |
| UI Elements and Components |  |
|   ↳ Color Coding | **Priority Colors**: - URGENT: Red (error) - HIGH: Orange (warning) - MEDIUM: Blue (primary) - LOW: Gray (secondary) **Status Colors**: - SUBMITTED: Light Blue (info) - TRIAGED: Blue (primary) - IN_PR... |
|   ↳ Error Handling | **Priority**: High **Test Scenarios**: 1. **Network Errors** - API failures (500 errors) - Network timeout - Retry mechanisms - Error messages displayed - Recovery options 2. **Validation Errors** - I... |
| Accessibility Requirements |  |
|   ↳ Keyboard Navigation | - Tab through all elements - Enter to select/submit - Escape to close dialogs - Arrow keys in dropdowns - Shortcuts for common actions |
|   ↳ Screen Reader Support | - Proper ARIA labels - Role attributes - Status announcements - Error announcements - Focus management |
| Integration Points |  |
|   ↳ API Endpoints Used | - GET /api/service-requests (list) - GET /api/service-requests/:id (details) - PUT /api/service-requests/:id (update) - POST /api/service-requests/:id/comments - GET /api/users (agents list) - GET /ap... |
|   ↳ Real-time Updates | - WebSocket for live updates - Notification system - Status change alerts - New request alerts |
| Performance Benchmarks |  |
|   ↳ Response Times | - Page load: <2 seconds - Request selection: <500ms - Filter application: <300ms - Status update: <1 second - Search results: <500ms |
|   ↳ Capacity | - Handle 100+ concurrent clerks - Process 500+ requests/hour - Support 10,000+ total requests - Maintain performance with filters |
| Security Considerations |  |
|   ↳ Data Protection | - PII handling compliance - Secure image loading - Authentication tokens - Session security - Audit logging |
|   ↳ Authorization | - Role-based access control - API endpoint protection - Data visibility rules - Action permissions --- *Document Version: 1.0* *Last Updated: 2025* *Focus: Clerk Portal Testing* *For Workshop Training... |

---

### docs/field-agent-portal.md
- **Title:** QA Testing Requirements - Field Agent Portal
- **Size:** 12 KB | **Words:** 1,548 | **Tokens:** ~2,012
- **Last Modified:** 2026-12-14
- **Key Entities:** Testing Requirements, Field Agent Portal, Overview
This, Field Agent, City Services Portal, The Field Agent, Field Agent User Journey Map, Primary User Flows, Daily Work Flow, Task Management Flow, Status Management Flow, Time Tracking Flow, Functional Testing Requirements, Dashboard Access, Field Agent Login, Test Scenarios, Successful Login, Mobile Access, Authorization Checks, Agent Tasks

| Section | Summary |
|---------|---------|
| Overview | This document outlines comprehensive testing requirements for the Field Agent interface of the City Services Portal. The Field Agent portal enables mobile workers to manage their assigned tasks, updat... |
| Field Agent User Journey Map |  |
|   ↳ Primary User Flows | 1. **Daily Work Flow** - Login → Check in → View assigned tasks → Start work → Update progress → Complete tasks → Check out 2. **Task Management Flow** - View task list → Select task → Navigate to loc... |
| Functional Testing Requirements |  |
|   ↳ 1. Authentication and Dashboard Access | **Priority**: Critical **Test Scenarios**: 1. **Successful Login** - Valid agent credentials (agent1@city.gov / password123) - JWT token generated - Redirect to agent dashboard - Role-specific menu it... |
|   ↳ 2. Field Agent Dashboard | **Priority**: Critical **Test Scenarios**: 1. **Dashboard Statistics** - Today's assignments count - Completed tasks count - Pending tasks count - Average completion time - Current status display 2. *... |
|   ↳ 3. Task Management | **Priority**: Critical **Test Scenarios**: 1. **Task List Display** - Shows assigned work orders - Priority indicators (color-coded) - Due time/deadline - Location information - Task status badges 2. ... |
|   ↳ 4. Time Tracking | **Priority**: High **Test Scenarios**: 1. **Clock In/Out** - Daily check-in button - Check-out at end of day - Break time tracking - Overtime calculation - Location verification 2. **Task Timer** - St... |
|   ↳ 5. Navigation and Maps | **Priority**: Medium **Test Scenarios**: 1. **Task Navigation** - Get directions button - Opens map application - Shows task location - Distance calculation - Route optimization 2. **Location Updates*... |
|   ↳ 6. Photo and Media Management | **Priority**: High **Test Scenarios**: 1. **Photo Capture** - Camera button accessible - Take multiple photos - Before/after photos - Photo annotations - Automatic timestamp 2. **Photo Upload** - Comp... |
|   ↳ 7. Communication Features | **Priority**: Medium **Test Scenarios**: 1. **Dispatch Communication** - Message dispatch - Receive notifications - Priority alerts - Read receipts - Quick responses 2. **Citizen Contact** - Call citi... |
|   ↳ 8. Offline Functionality | **Priority**: Critical **Test Scenarios**: 1. **Offline Task Access** - View assigned tasks - Access task details - View maps/directions - Take photos - Add notes 2. **Offline Data Storage** - Queue s... |
| Mobile-Specific Testing |  |
|   ↳ Device Compatibility | **Test Devices**: - iPhone 12+ (iOS 14+) - Samsung Galaxy S21+ (Android 11+) - iPad/Android tablets - Various screen sizes |
|   ↳ Performance Requirements | - App launch: <3 seconds - Task load: <2 seconds - Photo upload: Based on size/connection - GPS accuracy: Within 10 meters - Battery usage: <10% per hour active use |
|   ↳ Mobile UI/UX | **Priority**: High **Test Scenarios**: 1. **Touch Optimization** - Large touch targets (44px minimum) - Swipe gestures - Pull to refresh - Pinch to zoom (maps/photos) - Long press actions 2. **Screen ... |
| Test Data Requirements |  |
|   ↳ User Accounts | ``` agent1@city.gov / password123 - Public Works specialist agent2@city.gov / password123 - Parks & Recreation agent3@city.gov / password123 - Utilities specialist ``` |
|   ↳ Work Orders | - Mix of priorities (URGENT, HIGH, MEDIUM, LOW) - Various task types - Different locations - With/without special instructions - Varying complexity levels |
|   ↳ Agent Statuses | - AVAILABLE - BUSY - ON_BREAK - OFF_DUTY - IN_TRANSIT |
|   ↳ Time Entries | - Regular hours - Overtime - Break times - Task durations - Daily/weekly summaries |
| Error Handling | **Priority**: High **Test Scenarios**: 1. **Network Errors** - Lost connection - Slow connection - API failures - Timeout handling - Retry mechanisms 2. **GPS Errors** - Location unavailable - Poor GP... |
| Security and Privacy |  |
|   ↳ Data Protection | - Location data encrypted - Photos secured - Personal info protected - Session management - Secure API calls |
|   ↳ Privacy Controls | - Location sharing settings - Photo permissions - Contact info visibility - Break time privacy - Personal data access |
| Performance Benchmarks |  |
|   ↳ Response Times | - Dashboard load: <2 seconds - Task list refresh: <1 second - Status update: <500ms - Photo upload: <5 seconds (per photo) - Time entry save: <300ms |
|   ↳ Reliability | - 99% uptime - Offline capability - Data sync reliability - Photo upload success rate >95% - Location accuracy >90% --- *Document Version: 1.0* *Last Updated: 2025* *Focus: Field Agent Mobile Portal* ... |

---

### docs/supervisor-portal.md
- **Title:** QA Testing Requirements - Supervisor Portal
- **Size:** 11 KB | **Words:** 1,426 | **Tokens:** ~1,853
- **Last Modified:** 2026-12-14
- **Key Entities:** Testing Requirements, Supervisor Portal, Overview
This, City Services Portal, The Supervisor, Supervisor User Journey Map, Primary User Flows, Daily Management Flow, Performance Management Flow, Quality Review Flow, Resource Allocation Flow, Functional Testing Requirements, Dashboard Access, Supervisor Login, Test Scenarios, Successful Login, Authorization Levels, Staff Performance, Quality Review, Dashboard Initialization

| Section | Summary |
|---------|---------|
| Overview | This document outlines comprehensive testing requirements for the Supervisor interface of the City Services Portal. The Supervisor portal provides management tools for overseeing team performance, qua... |
| Supervisor User Journey Map |  |
|   ↳ Primary User Flows | 1. **Daily Management Flow** - Login → Dashboard overview → Review team performance → Quality checks → Assign resources 2. **Performance Management Flow** - View metrics → Identify issues → Set goals ... |
| Functional Testing Requirements |  |
|   ↳ 1. Authentication and Dashboard Access | **Priority**: Critical **Test Scenarios**: 1. **Successful Login** - Valid supervisor credentials (supervisor1@city.gov / password123) - JWT token generated - Redirect to supervisor dashboard - Superv... |
|   ↳ 2. Supervisor Dashboard | **Priority**: Critical **Test Scenarios**: 1. **Dashboard Tabs** - Overview tab - Team Performance tab - Department Metrics tab - Quality Review tab - Alerts & Notifications tab 2. **Key Metrics Displ... |
|   ↳ 3. Staff Performance Management | **Priority**: Critical **Test Scenarios**: 1. **Team Overview** - List of team members - Current status indicators - Performance scores - Task counts - Availability status 2. **Individual Performance*... |
|   ↳ 4. Quality Review System | **Priority**: High **Test Scenarios**: 1. **Review Queue** - Completed work list - Filter by agent - Filter by date - Priority sorting - Bulk review options 2. **Quality Assessment** - View work detai... |
|   ↳ 5. Task Assignment and Management | **Priority**: High **Test Scenarios**: 1. **Workload View** - Agent task counts - Current assignments - Availability status - Skill matching - Geographic distribution 2. **Task Reassignment** - Select... |
|   ↳ 6. Reporting and Analytics | **Priority**: Medium **Test Scenarios**: 1. **Standard Reports** - Daily performance report - Weekly summary - Monthly metrics - Quality reports - SLA compliance 2. **Custom Reports** - Select metrics... |
|   ↳ 7. Team Communication | **Priority**: Medium **Test Scenarios**: 1. **Team Announcements** - Create announcement - Select recipients - Set priority level - Add attachments - Track read status 2. **Individual Messaging** - Me... |
|   ↳ 8. Alert and Notification Management | **Priority**: High **Test Scenarios**: 1. **Alert Types** - Overdue tasks - Quality issues - SLA violations - Goal deadlines - Team issues 2. **Alert Configuration** - Set thresholds - Choose notifica... |
| Data Visualization Testing | **Priority**: Medium **Test Scenarios**: 1. **Chart Types** - Line charts for trends - Bar charts for comparisons - Pie charts for distribution - Radial charts for goals - Heat maps for patterns 2. **... |
| Test Data Requirements |  |
|   ↳ User Accounts | ``` supervisor1@city.gov / password123 - Department supervisor supervisor2@city.gov / password123 - Cross-department supervisor ``` |
|   ↳ Team Members | - 5-10 agents per supervisor - Mix of performance levels - Various task loads - Different skill sets |
|   ↳ Metrics Data | - Historical data for trends - Current period data - Comparison periods - Goal benchmarks - Quality scores |
|   ↳ Alerts | - Active alerts - Resolved alerts - Scheduled alerts - Escalated issues |
| Performance Requirements |  |
|   ↳ Response Times | - Dashboard load: <3 seconds - Report generation: <5 seconds - Chart rendering: <2 seconds - Data refresh: <1 second - Export operations: <10 seconds |
|   ↳ Data Accuracy | - Real-time metrics - Calculation precision - Historical consistency - Trend accuracy - Aggregation correctness |
| Security and Access Control |  |
|   ↳ Data Visibility | - Department-level isolation - Team member privacy - Sensitive data protection - Audit trail maintenance - Role-based filtering |
|   ↳ Actions Audit | - All actions logged - User attribution - Timestamp recording - Change tracking - Report access logs |
| Error Handling | **Priority**: High **Test Scenarios**: 1. **Data Errors** - Missing data handling - Calculation errors - Timeout scenarios - API failures - Database errors 2. **User Errors** - Invalid input - Unautho... |

---

### docs/test-data-and-feature-flags.md
- **Title:** Seed Data and Feature Flags Documentation
- **Size:** 14 KB | **Words:** 1,866 | **Tokens:** ~2,425
- **Last Modified:** 2026-12-14
- **Key Entities:** password123, john@example.com, jane@example.com, bob@example.com, mary.clerk@city.gov, sarah.clerk@city.gov, agent1@city.gov, agent2@city.gov, agent3@city.gov, supervisor1@city.gov, supervisor2@city.gov, admin@city.gov, /admin/flags, #### Via Database
Flags are stored in the, table:, (500KB)
-, (1MB)
-, (2MB)
-, (9MB)
-, bash
cd city-services-portal/api
npm run db:reset

| Section | Summary |
|---------|---------|
| Overview | This document describes the test data seeded in the City Services Portal database and the available feature flags for testing various scenarios, including bug simulation and performance testing. |
| Seeded User Accounts |  |
|   ↳ Authentication Credentials | All test accounts use the password: `password123` |
|   ↳ User Profiles | **John Doe** - `john@example.com` - Role: CITIZEN - Profile: Active citizen with multiple service requests - Location: Downtown area - Test Scenarios: Standard citizen workflows, request tracking **Ja... |
| Seeded Service Requests |  |
|   ↳ Request Distribution | Total seeded requests: **50+** - DRAFT: 3 requests - SUBMITTED: 8 requests - IN_REVIEW: 7 requests - ASSIGNED: 10 requests - IN_PROGRESS: 12 requests - COMPLETED: 8 requests - CLOSED: 5 requests - **R... |
|   ↳ Sample Request Details | - Status: IN_PROGRESS - Category: Roads & Transportation - Priority: HIGH - Reporter: John Doe - Assigned: Agent One - Description: "Large pothole causing damage to vehicles" - Attachments: 2 photos -... |
| Feature Flags System |  |
|   ↳ Overview | Feature flags allow dynamic enabling/disabling of features and behaviors for testing purposes. They can be managed through the Admin interface at `/admin/flags`. |
|   ↳ Available Feature Flags | **API_Random500** - Type: Boolean - Default: false - Description: Randomly returns HTTP 500 errors on 5% of API calls - Use Case: Testing error handling and retry logic - Impact: Affects all API endpo... |
|   ↳ Feature Flag Management | 1. Navigate to `/admin/flags` 2. Login with admin credentials 3. Toggle flags using the interface 4. Changes take effect immediately ```http PUT /api/admin/feature-flags Authorization: Bearer {admin_t... |
|   ↳ Testing Scenarios with Flags | Enable these flags together: - API_Random500 ✓ - API_SlowRequests ✓ - API_UploadIntermittentFail ✓ - DB_ConnectionTimeout ✓ Expected behavior: System should remain usable despite errors Enable these f... |
| Test Data Patterns |  |
|   ↳ Predictable Test Data | Format: `REQ-YYYY-XXXX` - YYYY: Year - XXXX: Sequential number - Requests created between 30 days ago and today - Updates occur every 2-5 days - Completed requests: 5-10 days old Standard test files a... |
|   ↳ Data Relationships | - John Doe: 10-15 requests (various statuses) - Jane Smith: 1-3 requests (mostly new) - Bob Wilson: 20+ requests (power user) - Agent One: 5-8 active assignments - Agent Two: 3-5 active assignments - ... |
| Database Reset and Seeding |  |
|   ↳ Reset Commands | ```bash cd city-services-portal/api npm run db:reset ``` ```bash cd city-services-portal/api npm run db:seed ``` ```bash npm run db:seed -- --users npm run db:seed -- --requests npm run db:seed -- --c... |
|   ↳ Custom Test Data Generation | ```http POST /api/admin/generate-test-data Authorization: Bearer {admin_token} Content-Type: application/json { "type": "requests", "count": 50, "options": { "category": "Roads & Transportation", "pri... |
| Testing Best Practices |  |
|   ↳ Using Feature Flags | 1. Document which flags are enabled for each test 2. Reset flags to defaults after testing 3. Test both enabled and disabled states 4. Verify flag changes don't affect other tests |
|   ↳ Working with Seed Data | 1. Use consistent test users for scenarios 2. Don't modify core seed data 3. Create test-specific data when needed 4. Clean up test data after test runs |
|   ↳ Bug Simulation Testing | 1. Enable one bug flag at a time initially 2. Combine flags for chaos testing 3. Monitor system behavior and recovery 4. Document unexpected interactions |
|   ↳ Performance Testing Setup | 1. Start with baseline (no flags) 2. Enable performance flags incrementally 3. Measure impact of each flag 4. Run tests during different load conditions |
| Troubleshooting |  |
|   ↳ Common Issues | **Issue**: Feature flag not taking effect - Solution: Check cache, may need to clear browser cache - API cache TTL: 60 seconds **Issue**: Seed data missing - Solution: Run `npm run db:seed` - Check fo... |

---

### docs/user-requirements.md
- **Title:** City Services Portal - User Requirements Documentation
- **Size:** 14 KB | **Words:** 2,060 | **Tokens:** ~2,678
- **Last Modified:** 2026-12-14
- **Key Entities:** City Services Portal, User Requirements Documentation, Executive Summary
The City Services Portal, Business Context, Vision Statement
To, Key Business Drivers, Digital Transformation, Citizen Satisfaction, Operational Efficiency, Driven Decisions, User Personas, Citizen User, Age Range, Technical Proficiency, Primary Goals, City Clerk, Field Agent, System Administrator, Functional Requirements, Service Request Management

| Section | Summary |
|---------|---------|
| Executive Summary | The City Services Portal is a comprehensive digital platform designed to streamline municipal service requests and management. This system enables citizens to submit service requests online, track the... |
| Business Context |  |
|   ↳ Vision Statement | To provide a modern, accessible, and efficient digital gateway for citizens to interact with municipal services, reducing processing time and improving service quality. |
|   ↳ Key Business Drivers | - **Digital Transformation**: Move from paper-based to digital service management - **Citizen Satisfaction**: Improve response times and transparency - **Operational Efficiency**: Reduce manual work f... |
| User Personas |  |
|   ↳ 1. Citizen User | **Profile**: Residents of the city who need to report issues or request services - **Age Range**: 18-75 years - **Technical Proficiency**: Basic to advanced - **Primary Goals**: - Quick issue reportin... |
|   ↳ 2. City Clerk | **Profile**: Front-line staff processing incoming requests - **Technical Proficiency**: Intermediate - **Primary Goals**: - Efficiently process high volumes of requests - Validate and categorize submi... |
|   ↳ 3. Field Agent | **Profile**: Mobile workers handling on-site service delivery - **Technical Proficiency**: Basic to intermediate - **Primary Goals**: - View assigned tasks on mobile devices - Update task status in re... |
|   ↳ 4. Supervisor | **Profile**: Department managers overseeing service delivery - **Technical Proficiency**: Intermediate - **Primary Goals**: - Monitor team performance - Review quality of completed work - Manage resou... |
|   ↳ 5. System Administrator | **Profile**: IT staff managing the platform - **Technical Proficiency**: Advanced - **Primary Goals**: - Configure system settings - Manage user accounts and permissions - Monitor system health - Impl... |
| Functional Requirements |  |
|   ↳ FR1: Service Request Management | - **Description**: Citizens can submit service requests through a multi-step form - **Priority**: Critical - **User Story**: As a citizen, I want to submit a service request online so that I don't hav... |
|   ↳ FR2: User Management and Authentication | - **Description**: Different user roles with specific permissions - **Priority**: Critical **Roles and Permissions**: \| Role \| View Requests \| Submit \| Process \| Assign \| Reports \| Admin \| \|------\|---... |
|   ↳ FR3: Search and Filtering | - **Description**: Powerful search capabilities across all requests - **Priority**: High - **User Story**: As a supervisor, I want to search requests by multiple criteria to analyze patterns **Search ... |
|   ↳ FR4: Communication and Notifications | - **Description**: Automated email updates for request lifecycle - **Priority**: High **Notification Events**: - Request submission confirmation - Status changes - Assignment to agent - Request comple... |
|   ↳ FR5: Reporting and Analytics | - **Description**: Real-time metrics and KPIs - **Priority**: High - **User Story**: As a supervisor, I want to see department performance metrics **Dashboard Widgets**: - Total requests by status - A... |
|   ↳ FR6: Mobile Responsiveness | - **Description**: Full functionality on mobile devices - **Priority**: High - **User Story**: As a field agent, I want to update requests from my phone **Requirements**: - Responsive layouts for all ... |
| Non-Functional Requirements |  |
|   ↳ NFR1: Performance | - Page load time < 3 seconds - API response time < 500ms for 95% of requests - Support 1000 concurrent users - Database query optimization - CDN for static assets - Image optimization and lazy loading |
|   ↳ NFR2: Security | - HTTPS encryption for all traffic - OWASP Top 10 compliance - Input validation and sanitization - SQL injection prevention - XSS protection - CSRF tokens - Rate limiting (100 requests/minute per user... |
|   ↳ NFR3: Availability | - 99.9% uptime SLA - Automated backups every 6 hours - Disaster recovery plan - Graceful degradation for non-critical features - Health monitoring endpoints - Automatic alerting for failures |
|   ↳ NFR4: Usability | - WCAG 2.1 AA compliance - Multi-language support (English, Spanish, Bulgarian) - Contextual help and tooltips - Keyboard navigation support - Screen reader compatibility - User onboarding tour - Erro... |
|   ↳ NFR5: Scalability | - Horizontal scaling capability - Database sharding ready - Microservices architecture - Message queue for async operations - Caching strategy (Redis) - Load balancing support |
|   ↳ NFR6: Maintainability | - Comprehensive API documentation - Code coverage > 80% - Automated testing suite - CI/CD pipeline - Feature flags for gradual rollout - Logging and monitoring - Version control (Git) |
| Integration Requirements |  |
|   ↳ IR1: Email Service | - SMTP integration for notifications - Template management system - Bounce handling - Unsubscribe management |
|   ↳ IR2: Payment Gateway (Future) | - Integration for fee-based services - PCI DSS compliance - Multiple payment methods - Receipt generation |
|   ↳ IR3: GIS System | - Map integration for location selection - Address validation - Service area boundaries - Route optimization for field agents |
|   ↳ IR4: Document Management | - File storage system (S3 compatible) - Virus scanning for uploads - Document preview capability - Version control for attachments |
|   ↳ IR5: Analytics Platform | - Google Analytics integration - Custom event tracking - User behavior analysis - Conversion funnel tracking |
| Data Requirements |  |
|   ↳ DR1: Data Retention | - Active requests: Indefinite - Closed requests: 7 years - Audit logs: 3 years - User sessions: 30 days - Temporary files: 24 hours |
|   ↳ DR2: Data Privacy | - GDPR compliance - Personal data encryption - Right to be forgotten - Data portability - Privacy policy acceptance - Cookie consent management |
|   ↳ DR3: Data Backup | - Daily full backups - Hourly incremental backups - Off-site backup storage - Point-in-time recovery - Backup testing quarterly |
| Acceptance Criteria |  |
|   ↳ System-Wide Criteria | 1. All user interfaces must be intuitive and require minimal training 2. System must handle peak load of 500 simultaneous request submissions 3. All critical user journeys must be completable in under... |
|   ↳ Testing Requirements | 1. Unit test coverage minimum 80% 2. Integration tests for all API endpoints 3. E2E tests for critical user journeys 4. Performance testing for load scenarios 5. Security penetration testing 6. Access... |
| Future Enhancements (Phase 2) |  |
|   ↳ Planned Features | 1. **AI-Powered Features** - Automatic request categorization - Duplicate detection using ML - Predictive text for descriptions - Sentiment analysis for urgent issues - Chatbot for common questions 2.... |
| Glossary | \| Term \| Definition \| \|------\|------------\| \| SLA \| Service Level Agreement - Target time for request resolution \| \| Field Agent \| City employee who performs on-site work \| \| Request \| A citizen's sub... |
| Appendices |  |
|   ↳ Appendix A: Sample Request Categories | - **Roads & Transportation** - Pothole repair - Street light issues - Traffic signal problems - Road marking - Snow removal - **Parks & Recreation** - Park maintenance - Playground repairs - Tree trim... |
|   ↳ Appendix B: Priority Matrix | \| Priority \| Response Time \| Resolution Time \| Examples \| \|----------\|--------------\|-----------------\|-----------\| \| URGENT \| 1 hour \| 24 hours \| Safety hazards, water main breaks \| \| HIGH \| 4 hours ... |

