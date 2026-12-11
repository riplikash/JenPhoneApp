# Library

The Library lets the owner browse and read grimoires that live as Google Docs in Google Drive. It is read-only: editing stays in Google Docs.

## Modules

| Project | Role | Depends on |
|---|---|---|
| `Jen.Library` | Library bounded context: shelves, grimoires, offline copies, rendering, and the ports `IGrimoireSource`, `IGrimoireCache` and `ILibraryConnection` | Markdig only |
| `Jen.Library.GoogleDrive` | Drive adapter implementing `IGrimoireSource` and `ILibraryConnection`; defines `IGoogleAccessTokenProvider` | `Jen.Library` |
| `Jen.App` | Host: Library screen, sample shelf, Android Google authorization, composition in `MauiProgram` | both, plus the animation modules |

The Library screen depends only on `Jen.Library` ports. The Library and Animation modules do not reference each other. `ModuleBoundaryTests` checks the library assemblies' references. Rendering Markdown lives in `Jen.Library` for now because it is pure and small; move it out if a second renderer appears.

## How it works

- `Jen.Library` owns shelves, grimoires, offline copies and rendering. `LibraryShelves` lists a shelf or opens a grimoire from an `IGrimoireSource`. It saves each result through `IGrimoireCache`, and it falls back to the saved copy when the source is unreachable or signed out. A grimoire is downloaded again only when Drive reports a newer edit than the saved copy.
- Shelves list subfolders first, then grimoires by name. Titles ending in `(backup YYYY-MM-DD)` show the name without the suffix, and when several backups of one grimoire share a shelf, only the newest is listed.
- `GrimoireRenderer` turns Markdown into HTML with raw HTML escaped, and keeps only web, mail and in-page links plus embedded or HTTPS images.
- `Jen.Library.GoogleDrive` is the Drive adapter. Folders become shelves, Google Docs become grimoires, and shortcuts to either are followed. Docs are exported as Markdown, which embeds their images. It needs an `IGoogleAccessTokenProvider` from the host.
- The Android host implements that port with Play services `AuthorizationClient`, scope `drive.readonly`. No client ID or secret is in the app or the repository: Google matches the app's package name and signing certificate to an Android OAuth client.
- On first open, the Library looks for a Drive folder named `Grimoires`, preferring one at the top of My Drive. The settings screen accepts a pasted folder link instead. The folder ID is stored only in the app's preferences on the device.
- A built-in sample shelf with placeholder text lets the reader be tried before Google sign-in is set up.

## Google Cloud setup (owner, once)

1. In the [Google Cloud console](https://console.cloud.google.com/), create a project, for example "Pocket Jen".
2. Under APIs & Services, enable the **Google Drive API**.
3. Under Google Auth Platform: in **Branding**, set an app name and support email. In **Audience**, choose External, leave it in Testing, and add your own Google account as a test user. In **Data access**, add the scope `https://www.googleapis.com/auth/drive.readonly`.
4. Under **Clients**, create an **Android** client with package name `com.riplikash.jenphoneapp` and the SHA-1 fingerprint of the certificate that signed the APK you install.
   - For a locally built debug APK on Windows, the certificate is the local debug keystore:
     `keytool -list -v -keystore "%LOCALAPPDATA%\Xamarin\Mono for Android\debug.keystore" -alias androiddebugkey -storepass android -keypass android`
     (`keytool` is in the JDK's `bin` folder.)
   - For any APK file: `apksigner verify --print-certs <apk>` from the Android SDK build-tools.
   - You can add more than one Android client, one per signing certificate.
5. Nothing from this setup goes into the repository.

GitHub Actions currently signs each debug APK with a fresh keystore, so a CI-built APK will not match a registered fingerprint. Use a locally built APK for sign-in until CI signs with a stable keystore kept in a repository secret.

While the app stays in Testing, Google may ask for consent again about once a week.

## Troubleshooting

- "Google sign-in failed (status 10)" means the Android client's package name or SHA-1 does not match the installed APK.
- A grimoire that is very large may exceed Drive's 10 MB export limit; Drive then answers with an error instead of the text.

## Not yet done

- Search within and across grimoires, a table of contents, and reading position memory.
- Android back button handling inside the Library.
- Device checks on Fold and Flip.
