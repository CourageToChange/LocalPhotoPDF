# Changelog

All notable changes to LocalPhotoPDF are recorded here.

This project follows [Semantic Versioning](https://semver.org/spec/v2.0.0.html), and the format is
based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/).

## [1.1.4] — 2026-12-24

### Fixed

- **Light mode did not work.** Choosing Light left the window dark with black text on it, so
  most of it could not be read. Light now gives you a bright window.
- **One damaged photo could close the app.** A photo that was damaged further in than its first
  few bytes got past the checks, and the app closed and took your list with it. The damaged
  photo is now named in a message and everything else stays where it was.
- **Alt+Up and Alt+Down now move the selected photo.** The shortcut was there but never did
  anything.
- **A PC with no app for opening PDFs no longer closes LocalPhotoPDF** when you ask to open the
  finished file. You get a message instead.
- **Clicking Install twice could start two installers**, and installing an update while a PDF
  was being made threw that PDF away.
- **Closing Settings with the X kept a theme you were only trying out.** It now goes back to
  the one you had.
- In dark mode, buttons you cannot use yet were white boxes, and the details of the selected
  photo were hard to read. At the smallest window size the settings ran off the right edge.
- If a photo has been moved or deleted since you added it, the message now says which one.

### Changed

- **The drop area shrinks to one line once you have added photos**, so the list gets the room.
- Buttons have rounded corners, and phone photos say HEIC where they used to say "Microsoft
  HEIF Decoder".

### Security

- **The bundled .NET runtime moves from 10.0.14 up to 10.0.16**, which carries Microsoft's
  November and December security fixes. LocalPhotoPDF has its own copy of the runtime, so they
  can only reach you through a new release.

## [1.1.3] — 2026-11-01

### Fixed

- **An update that failed part way could leave LocalPhotoPDF half old and half new.** Setup
  wrote the new files straight over the installed ones, so if it stopped part way through, for
  example because another program had one of the files open, some files were the new version
  and some the old. Setup now writes the new version into a separate folder first and swaps it
  in only once every file is there. If anything goes wrong before that, your installed copy is
  left exactly as it was.

### Changed

- **Setup no longer runs as administrator.** LocalPhotoPDF installs for your own Windows
  account, so setup never needed it. If you start it that way it now stops and says so, without
  changing anything.

### Security

- **The bundled .NET runtime moves from 10.0.12 up to 10.0.14.** LocalPhotoPDF carries its own
  copy of the runtime, so a runtime patch can only reach you through a new release.

## [1.1.2] — 2026-09-29

### Changed

- **Making a PDF is much faster.** Thirty photos used to take about 4.9 seconds and now take
  about 1.1 on the same PC, and the PDF that comes out is byte for byte the same. Most of that
  time went on painting every photo onto a white page before adding it, which only matters for a
  photo with transparent areas. Ordinary photos from a camera or a phone have none, so they now
  skip that step. A photo that does have transparency is still put on white, exactly as before.

### Fixed

- **Closing the window while a PDF was being made raised an error as the app shut down.** Closing
  now cancels the build cleanly.
- **Removing a photo after a build left "Your PDF is ready" on screen,** describing a PDF that no
  longer matched your list. Removing a photo now clears it, the same as every other change to the
  list already did.

### Security

- **This release was built and published by the repository's own release workflow,** so its
  files carry a build provenance attestation linking them to the exact source commit. 1.1.0 and
  1.1.1 were uploaded by hand after that workflow failed, which means they have published
  checksums but no attestation for the files you actually download. You can check this one with
  `gh attestation verify <file> --repo CourageToChange/LocalPhotoPDF`.

## [1.1.1] — 2026-09-18

### Security

- **The bundled .NET runtime moves from 10.0.12's predecessor up to 10.0.12.** Nothing in the app
  itself changed, and nobody reported a problem. LocalPhotoPDF is self contained, which means you
  run the runtime that was packaged with the download rather than whatever is installed on your
  PC, so a runtime patch cannot reach you through Windows Update. The only way you get it is a new
  release, and that is what this is.

  A scheduled check in the repository is what noticed. Its entire job is to compare the runtime
  inside the last release against the newest one Microsoft has published, and it went red on its
  own months after 1.1.0 shipped. Fixing what it found took an afternoon. Noticing it without that
  check would have taken somebody thinking to look.

## [1.1.0] — 2026-08-24

### Fixed

- **The Page size, Margin and Quality dropdowns showed nothing.** Open one and the list was
  blank, though the options were still there and could still be chosen. That is worse than a
  control that plainly does not work, because you could change a setting without being able to
  read what you were changing.
  One mistake caused this and the brightness complaint below. The app asked Windows for its
  theme, then painted every surface with a much older set of Windows colours that are fixed to
  light regardless of your theme. The two ignore each other. On a PC set to dark mode the window
  forced itself bright while the dropdown list stayed dark and took its text colour from the
  window, so the text came out black on a near black background. Measured, that is a contrast
  ratio of 1.48 to 1, where readable text needs 4.5 to 1. Dropdown text now measures 11.44 to 1.
  Every colour in the app is now checked against that requirement by a test, so this particular
  fault cannot come back quietly.

- **Screen readers now read the dropdown options properly.** They previously announced the
  internal record behind each option, so instead of hearing "A4, automatic orientation" you would
  hear something closer to `OptionChoice { Value = A4, Label = A4 ... }`. Each option now announces
  its name, and its explanation is available as help text. The dropdowns looked entirely correct on
  screen while this was happening, which is why it went unnoticed.

### Added

- **Dark mode, and it is on by default.** Light mode is one click away in Settings.
- **A Settings screen.** Choose a folder to save PDFs to, so the save dialog opens where you
  actually keep things instead of Documents every time. Switch theme, with the change previewed
  live and undone if you press Cancel. Optionally open the containing folder when an export
  finishes. Your choices are remembered between sessions, in the same local settings file the
  app already used, and nothing is sent anywhere.

## [1.0.0] — 2026-08-16

First public release.

### Added

- Turn photos, in the order you put them in, into a single PDF, entirely on your own PC.
- Drag and drop, or add photos through the file picker. Reorder by dragging, or with
  <kbd>Alt</kbd> + <kbd>↑</kbd> / <kbd>↓</kbd>.
- Page size, margin and quality settings. An A4 or Letter page turns sideways to suit a landscape
  photo, and nothing is ever cropped to fit.
- The same picture saved under two different filenames is stored once in the PDF, not twice.
- EXIF orientation is honoured, so photos are not sideways.
- Cancel a long import or a long conversion without losing the rest of your list.
- Import safety limits: 500 photos, 250 MiB per file, 200 megapixels per image. Anything rejected
  is reported, never silently dropped.
- Portable ZIP and a per-user installer that needs no administrator rights.
- A CycloneDX SBOM and SHA-256 checksums published with every release.

### Security and privacy

- **The app never contacts the internet on its own.** No account, no adverts, no telemetry, no
  background poll, no check at startup. Photos never leave the machine. See [PRIVACY.md](PRIVACY.md).
- **Check for updates** along the bottom of the window is the only feature that uses the network,
  and only while you are pressing it. It asks GitHub for the newest published release, tells you
  what it found, and asks before downloading. GitHub sees your IP address and a user agent that
  says `LocalPhotoPDF-update-check`, the same as any browser opening a page. There is no account,
  no machine name and no installation identifier, and the app does not send the version you are
  running either: the comparison happens on your PC.
- A downloaded update is checked against the SHA-256 published with that release before it is run,
  and deleted if it does not match. Update links are accepted only from GitHub, only over HTTPS,
  and a redirect anywhere else is refused rather than followed.
- Releases are **not code-signed**, so Windows SmartScreen shows a warning on first run. Verify the
  SHA-256 checksum against `SHA256SUMS.txt` before running anything you download. See
  [SECURITY.md](SECURITY.md).

### Notes on how this was built

I built the first version with AI coding agents, then went through the result myself before
releasing it. That turned up seven defects the tests had not caught: one that could leave the
window permanently unresponsive, with Task Manager the only way out; a "Show in Folder" button
that opened the wrong folder and reported success either way; and a leak that grew every time the
imaging work landed on a new thread. The test suite went from 23 to 28 in the process.

An eighth turned up later, and it is the one I would have hated to ship: the released binary
embedded the full path it was built from, so anyone who ran `strings` on a download would have
seen the account name and folder layout of the machine that produced it. No checksum or provenance
attestation catches that, because both will happily attest a file that leaks. The build now refuses to
package a binary containing that path.

I would rather have that written down than not.

[1.1.4]: https://github.com/CourageToChange/LocalPhotoPDF/releases/tag/v1.1.4
[1.1.3]: https://github.com/CourageToChange/LocalPhotoPDF/releases/tag/v1.1.3
[1.1.2]: https://github.com/CourageToChange/LocalPhotoPDF/releases/tag/v1.1.2
[1.1.1]: https://github.com/CourageToChange/LocalPhotoPDF/releases/tag/v1.1.1
[1.1.0]: https://github.com/CourageToChange/LocalPhotoPDF/releases/tag/v1.1.0
[1.0.0]: https://github.com/CourageToChange/LocalPhotoPDF/releases/tag/v1.0.0
