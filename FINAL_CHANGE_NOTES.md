# CampusLib final enhancement pass

## Implemented in this source update
- Replaced the logged-in dashboard sidebar with a responsive role-aware top navigation.
- Added a personalised member welcome banner and shared fluffy book illustration to dashboard pages.
- Added the fluffy illustration to the shared authentication layout.
- Added a custom CampusLib SVG brand mark and used it in public/member navigation.
- Added a global wait overlay for form submissions and internal page navigation, with task text derived from form/button labels or `data-loading-text`.
- Added dismissible live SignalR toast popups and a live notification dropdown list.
- Added three descriptive benefits sections to the public home page.
- Moved Admin People & Permissions and Categories into vertically stacked full-width sections.
- Added safe Admin user deletion. Accounts with requests/loan history cannot be deleted; deactivate them instead. An Admin cannot delete their own account.
- Added Open Library ISBN cover lookup to catalogue cards and book details, with local fallback artwork.

## Important remaining setup / limitations
- The notification dropdown and popups are live SignalR notifications in the current browser session; they are not yet persisted in the database and therefore are not a durable notification inbox after refresh/relogin.
- Email verification by numeric code is not enabled in this package. The current project checks the university email domain, which does not prove mailbox ownership. A real OTP flow requires a configured transactional email sender (SMTP, Azure Communication Services Email, etc.), rate limiting, expiring one-time codes, and a registration page that blocks account creation until code verification. See `OPEN_LIBRARY_AND_EMAIL_SETUP.md` for the implementation and deployment requirements. Do not describe email OTP as implemented until that work and provider configuration are complete.
- Open Library cover availability depends on ISBN/edition coverage by Open Library. Local cover paths still take priority and a local fallback is used if a cover cannot be loaded.
- The .NET SDK is not available in the packaging environment. Run restore/build/test locally before replacing your current working project.
