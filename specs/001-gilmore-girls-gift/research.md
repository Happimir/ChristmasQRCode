# Design decisions for the Secret Santa game

## Run the game in a standalone Blazor WebAssembly app

Use C# and the .NET 10 standalone `blazorwasm` template. The installed SDK is
10.0.302 and supports the empty template. The puzzles need only local input
and feedback. Once loaded, the game can evaluate a move without contacting a
server. A static build also lets the organizer use the same files for rehearsal
and the approved release. Check cold start on phones because the first visit
downloads the .NET runtime. Use a lightweight loading message, local assets,
and a trimmed Release publish. [Blazor hosting guidance](https://learn.microsoft.com/en-us/aspnet/core/blazor/host-and-deploy/webassembly/?view=aspnetcore-10.0)

React and Angular can both serve a static game. Blazor fits the owner's C#
experience and learning goal. Server-side Blazor would add a live connection
throughout play. Client-side answers are inspectable, which is acceptable for
a family honor-system game. Keep the gift itself and personal details off
the site. The reveal is a cue for the person holding the present.

## Keep progress in the current tab

Use browser session storage via a small Blazor JS interop adapter. Save a single
validated count after a correct submission. The sequence is fixed, so this
count identifies all previous solves. Memory alone loses progress on refresh,
while local storage would carry the result into future scans in other tabs.
An independently opened tab starts clean. A duplicate tab or a restored browser
session can inherit state. Use a new tab opened independently for rehearsals.
Storage denial or failure falls back to memory with a visible refresh warning.
[MDN session storage](https://developer.mozilla.org/en-US/docs/Web/API/Window/sessionStorage)
and [Blazor interop](https://learn.microsoft.com/en-us/aspnet/core/blazor/javascript-interoperability/call-javascript-from-dotnet?view=aspnetcore-10.0)

## Generate a PNG on the organizer's computer

Use a local .NET console project with QRCoder 1.10.0 and its PNG byte renderer.
It accepts the approved game URL and produces a printable image without a
third-party QR service or an organizer screen on the recipient's phone. A
browser generator was also considered. The console tool keeps the QR library
out of the game download and fits the developer organizing the exchange.
[QRCoder package and rendering examples](https://www.nuget.org/packages/QRCoder/1.10.0)

## Use one Azure Static Web App managed with Bicep

Propose the Free plan for this small personal project. Use a resource-group
Bicep file with the stable `Microsoft.Web/staticSites@2024-11-01` API,
a site name and supported region as inputs, Free SKU and empty properties.
Output the site hostname only. Review the subscription, group, location, tier,
public access, deployment and cleanup with the owner before provisioning.
The Azure App Service alternative would be useful if server logic became necessary.
[Plan comparison](https://learn.microsoft.com/en-us/azure/static-web-apps/plans)
and [resource definition](https://learn.microsoft.com/en-us/azure/templates/microsoft.web/2024-11-01/staticsites)

Prism focuses on XAML applications. Aspire is a possible interpretation of
the .NET infrastructure option and can generate Bicep. Direct Bicep keeps
the single resource visible without adding an AppHost. Separate resource
creation from content upload. The SWA CLI can upload the local publish folder
to production without a connected repository. Use the deployment token
through a process-scoped secret during the approved walkthrough.
[Prism](https://docs.prismlibrary.com/docs/current/),
[Aspire on Azure](https://aspire.dev/integrations/cloud/azure/overview/),
[Azure Bicep guidance](https://learn.microsoft.com/en-us/azure/static-web-apps/publish-bicep)
and [SWA CLI deployment](https://learn.microsoft.com/en-us/azure/static-web-apps/static-web-apps-cli-deploy)

## Ground the original puzzles in familiar details

Use the former hardware store as the trivia answer, the Dragonfly Inn for
the letter puzzle, and a fictional delivery route through town before the postcard finale.
The route has exactly one solution across 24 permutations. The nine letter
tiles match DRAGONFLY exactly. The finale uses one locally packaged original illustration for the grid, preview and reveal.
Use original Christmas stationery, place names and lettering. The route and
its clues are invented for this gift. [Diner history in season 5, episode 3](https://gilmoregirls.com.br/roteiros/t5/e3/)
and [Warner Bros. on the Stars Hollow locations](https://www.wbstudiotour.com/press-releases/warner-bros-studio-tour-hollywood-brings-stars-hollow-to-life-this-winter-for-the-25th-anniversary-of-gilmore-girls/)
