# CampusLib image and homepage touch-ups

- Added the supplied cozy illustrations to `wwwroot/images` with descriptive filenames.
- Homepage hero now uses the wide reading-corner illustration. Benefit cards each have a relevant illustration.
- Member dashboards select a relevant image and supporting text based on role and current page (Student, Librarian, Admin).
- Login/register layout now has a more complete illustrated welcome panel.
- Public catalogue heading has a matching catalogue illustration.
- Improved hero paragraph contrast and size for readability.
- Corrected desktop hero alignment so the text and illustration sit alongside each other; the illustration stacks below the text only on mobile widths.

Build and test verification must still be run locally with the .NET 10 SDK. This update does not implement email OTP, and persistent notification history remains a separate unfinished item; real-time SignalR notifications are not the same as a database-backed inbox.
