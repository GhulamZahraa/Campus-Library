# CampusLib Motion Upgrade

This update adds a consistent motion system across public, authenticated and Identity pages.

## Included
- Scroll-triggered fade/slide reveals for hero sections, illustrations, benefit cards, catalogue panels, dashboard cards, tables and forms.
- Reveal transitions replay when an element leaves and re-enters the viewport, so the effect works while scrolling both down and back up.
- Gentle floating motion for the cozy illustrations.
- Lift, shadow and subtle cover-zoom interactions for cards.
- Soft navigation hover feedback and button press feedback.
- A subtle page entrance transition.
- A restrained pointer tilt on larger pointer devices.
- `prefers-reduced-motion` support for accessibility.

## Files changed
- `wwwroot/css/campuslib.css`
- `wwwroot/js/campus-motion.js` (new)
- `Views/Shared/_Layout.cshtml`
- `Views/Shared/_DashboardLayout.cshtml`
- `Views/Shared/_AuthLayout.cshtml`

No controller, database, repository, Identity, or business logic was changed by this motion-only update.

## Verify
Run `dotnet build .\CampusLib.csproj`, then `dotnet run --project .\CampusLib.csproj`.
Scroll down and back up on the home, Explore Books, login, student, librarian and admin pages.
