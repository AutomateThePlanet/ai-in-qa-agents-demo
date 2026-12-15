# Execution Report: public-board

**Run ID**: `a4552f82-58fc-4544-b8d4-00b64b6d53ce`
**Status**: Completed
**Environment**: local
**Executed By**: Anton Angelov
**Started**: 2026-12-15 02:57:22 UTC
**Completed**: 2026-12-15 00:58:31 UTC
**Duration**: 1m 8s
**Total Test Time**: 312ms
**Avg per Test**: 52ms

## Summary

| Metric | Count |
|--------|-------|
| Total | 6 |
| Passed | 0 |
| Failed | 4 |
| Skipped | 0 |
| Blocked | 2 |
| Pass Rate | 0% |

## Failed Tests

### TC-300: Anonymous visitor opens /public and sees the public requests list without logging in

- **Duration**: 50ms
- **Component**: citizen-portal
- **Tags**: public-board, happy_path, UC, anonymous
- **Criteria**: AC-CITIZEN-PORTAL-064
- **Source Docs**: docs/citizen-portal.md#req-citizen-011-public-board-access
- **Reason**: Step 3: /public loads anonymously with no redirect to login (URL stays http://localhost:5173/public, heading 'Public Service Requests Board' shown) - that part passes. Expected a list of public requests but none is rendered: [data-testid='cs-public-board-page'] contains only the heading, a welcome paragraph and a 'Login to Submit Request' link. PublicBoardPage.tsx is a static placeholder with no data fetch. Screenshot: .bellatrix/screenshots/public-board-run.png
- **Preconditions**: The visitor is not logged in (no active session). At least one public request exists in the system.

**Steps:**
1. Open a browser with no logged-in session
2. Navigate directly to the /public URL of the portal
3. Observe the page that is displayed
- **Expected Result**: The Public Board page is displayed without redirecting to login or asking for credentials, and it shows the list of public requests.

### TC-301: Public request on the board shows title, description, category, status, submission date and upvote count

- **Duration**: 49ms
- **Component**: citizen-portal
- **Tags**: public-board, happy_path, EP
- **Criteria**: AC-CITIZEN-PORTAL-065
- **Source Docs**: docs/citizen-portal.md#req-citizen-011-public-board-access
- **Reason**: Step 2: no public request can be located on /public - no request entries are rendered (only heading, welcome text, login link). Title, description, category, status, submission date and upvote count cannot be found. Screenshot: .bellatrix/screenshots/public-board-run.png
- **Preconditions**: The visitor is not logged in. At least one public request exists in the system.

**Steps:**
1. Navigate to /public without logging in
2. Locate a public request in the list
3. Check that the request title is shown
4. Check that the request description is shown
5. Check that the category and the status are shown
6. Check that the submission date is shown
7. Check that the upvote count is shown
- **Expected Result**: The public request shows its title and description, category and status, submission date, and its upvote count.

### TC-304: Basic filtering on the public board narrows the list to matching requests

- **Duration**: 46ms
- **Component**: citizen-portal
- **Tags**: public-board, edge_case, EP, filtering
- **Criteria**: AC-CITIZEN-PORTAL-064
- **Source Docs**: docs/citizen-portal.md#req-citizen-011-public-board-access
- **Reason**: Step 1: no requests are shown on /public. Step 2: no filtering control exists. The interactive controls are only 2 links and the language switcher, with no select, input or filter chips. Expected basic filtering by category or status, actual none. Screenshot: .bellatrix/screenshots/public-board-run.png
- **Preconditions**: The visitor is not logged in. Public requests exist in at least two different categories or statuses.

**Steps:**
1. Navigate to /public without logging in and note the requests shown
2. Using the board's basic filtering, select a value that matches only some of the requests (valid class: a category or status present on the board)
3. Observe the list of requests
- **Expected Result**: The list shows only the public requests matching the selected filter; requests that do not match are no longer displayed.

### TC-305: Public board basic filtering is available without login in a read-only view

- **Duration**: 49ms
- **Component**: citizen-portal
- **Tags**: public-board, boundary, BVA, filtering
- **Criteria**: AC-CITIZEN-PORTAL-064
- **Source Docs**: docs/citizen-portal.md#req-citizen-011-public-board-access
- **Reason**: Step 2: basic filtering is not available on /public because the page has no filter control (interactive controls are only 2 links and the language switcher). Partial observations: the page loads without login, is read-only, and shows no personal information. The core expectation 'basic filtering is available and can be applied' fails. Screenshot: .bellatrix/screenshots/public-board-run.png
- **Preconditions**: The visitor is not logged in. Public requests exist on the board.

**Steps:**
1. Navigate to /public without logging in
2. Use the board's basic filtering to apply a filter to the public requests
3. Observe the list of requests
- **Expected Result**: Basic filtering is available and can be applied without logging in; the board remains a read-only view of public requests and no personal information (citizen names or contact info) is visible.

## Blocked Tests

| Test ID | Title | Blocked By | Reason |
|---------|-------|------------|--------|
| TC-302 | Public board does not reveal citizen names or contact information | - | Blocked by the TC-300 defect: step 2 cannot be performed because /public renders no request entries, so John's request cannot be found and its entry cannot be inspected. Observation: the page text contains no names, emails or phone numbers, but this only shows that the empty page leaks nothing. It does not show that a request entry hides personal data. Screenshot: .bellatrix/screenshots/public-board-run.png |
| TC-303 | Public board is a read-only view with no controls to change requests | - | Blocked by the TC-300 defect: steps 1 and 5 (note a request's status before and after reload) cannot be performed because /public renders no requests. Observation for steps 2-4: the only interactive controls are the 'Login to Submit Request' link, the 'City Services Portal' header link and the language switcher (cs-language-switcher), so no edit, status-change or comment controls are offered. Screenshot: .bellatrix/screenshots/public-board-run.png |

## All Results

| Test ID | Title | Status | Priority | Attempt | Duration |
|---------|-------|--------|----------|---------|----------|
| TC-300 | Anonymous visitor opens /public and sees the public requests list without logging in | FAILED | High | 1 | 50ms |
| TC-301 | Public request on the board shows title, description, category, status, submission date and upvote count | FAILED | High | 1 | 49ms |
| TC-302 | Public board does not reveal citizen names or contact information | BLOCKED | High | 1 | 65ms |
| TC-303 | Public board is a read-only view with no controls to change requests | BLOCKED | Medium | 1 | 53ms |
| TC-304 | Basic filtering on the public board narrows the list to matching requests | FAILED | Medium | 1 | 46ms |
| TC-305 | Public board basic filtering is available without login in a read-only view | FAILED | Low | 1 | 49ms |

---
*Generated by SPECTRA*
