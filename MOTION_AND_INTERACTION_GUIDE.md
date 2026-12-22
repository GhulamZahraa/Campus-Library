# CampusLib Motion & Interaction Polish

This update strengthens the existing Cozy Academia UI with a consistent motion and interaction layer.

## Motion
- Scroll reveal effects fade and slide cards, headings, illustrations, catalogue panels and dashboard sections into view.
- Reveal effects replay when an element leaves and re-enters the viewport, including scrolling back upwards.
- Cozy illustrations gently float.
- Cards lift on hover, book covers zoom slightly, and buttons respond with a soft press.
- Page content enters gently on navigation.

## Search and form feedback
- Search panels have a visible border, soft raised shadow and a green focus halo.
- Search fields and other form controls gain a stronger border and glow on keyboard or pointer focus.
- Placeholder text is darker for readability.
- Search controls visibly respond to hover and focus.

## Navigation
- Public navigation links include styled icon tiles.
- Authenticated navigation links have individual rounded icon chips with hover lift, colour change and subtle rotation.
- The signed-in greeting has a small decorative sparkle tile.

## Accessibility
- Keyboard focus indicators remain visible.
- The site respects `prefers-reduced-motion` and disables non-essential animation for users who request reduced motion.

## Files updated
- `wwwroot/css/campuslib.css`
- `wwwroot/js/campus-motion.js`
- `Views/Shared/_MemberNavbar.cshtml`
- `Views/Shared/_Navbar.cshtml`
- `Views/Shared/_Layout.cshtml`
- `Views/Shared/_DashboardLayout.cshtml`
- `Views/Shared/_AuthLayout.cshtml`

No controllers, repositories, database entities, or business workflows were changed in this motion/UI-only pass.
