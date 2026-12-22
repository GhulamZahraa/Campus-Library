# CampusLib: Open Library covers and email verification setup

## Open Library book-cover integration

Open Library's Covers API supports ISBN lookup. For a book with ISBN `9780132350884`, the cover image URL is:

`https://covers.openlibrary.org/b/isbn/9780132350884-M.jpg`

Use the ISBN already stored on each `Book` record. A small thumbnail is `-S`, medium is `-M`, and large is `-L`. The cover service may not have every edition; always keep a local fallback image.

In a Razor book card, render the cover like this (adjust the wrapper class to the existing card):

```cshtml
<img src="https://covers.openlibrary.org/b/isbn/@Uri.EscapeDataString(book.ISBN)-M.jpg"
     alt="Cover of @book.Title" loading="lazy"
     onerror="this.onerror=null;this.src='/images/books/literature.jpg';" />
```

If your loop variable is named `item` instead of `book`, replace the variable accordingly. The URL is based on ISBN, not title, which avoids many incorrect matches. For production, cache successful cover URLs and avoid repeatedly requesting missing covers. Open Library is a third-party service; availability and rate limits are outside CampusLib's control.

## Email verification before registration

The current project uses ASP.NET Core Identity's built-in account system, but the current registration flow is not yet an email-code OTP workflow. Do not claim that email-code verification is active until an SMTP/email provider is configured and the registration page is changed to require the code before creating or confirming the account.

For a reliable implementation, use a short-lived, one-time numeric code (e.g. 6 digits), store only a hash of the code with an expiry (5–10 minutes), limit resend/attempts, and send it through a configured provider such as university SMTP, Azure Communication Services Email, or another transactional email service. Keep SMTP credentials in User Secrets locally and App Service environment variables in Azure; never commit them. In production, use a distributed cache or database-backed token store rather than in-process memory so codes survive app restarts and multiple instances.

Recommended flow: collect registration details -> send code -> verify code -> create the Identity account with `EmailConfirmed = true` -> assign Student role -> sign in. Do not expose whether an email address is already registered in the code-send response.
