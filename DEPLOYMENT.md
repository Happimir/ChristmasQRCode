# ChristmasQrCode deployment guide

The [production game](https://green-hill-06d062f0f.5.azurestaticapps.net/) runs in
the visitor's browser. Azure serves static files, including the .NET WebAssembly
runtime, compiled C# game logic, CSS and postcard image. Progress lives in the
browser's session storage. There is no server-side .NET process, API or database.
Anyone with the link can play and inspect the downloaded content.

**For a game update, use [the GitHub workflow](#publish-from-github-actions) or
[the local upload](#publish-from-powershell).** Both replace the files at the
existing address, so the printed QR keeps working. Provisioning is separate.

| Layer | Tool | Result |
| --- | --- | --- |
| Infrastructure | Bicep and Azure CLI | Resource group, Free Static Web App and HTTPS hostname |
| Application | .NET 10 SDK | Deployable files under `artifacts/site/wwwroot` |
| Delivery | SWA CLI or GitHub Actions | Published files at the production root |
| Gift | [GiftQr](tools/GiftQr/Program.cs) | PNG encoding the verified HTTPS URL |

## How we provisioned Azure

The original release used PowerShell from the repository root, Bicep 0.50.24,
Azure CLI 2.94.1, .NET SDK 10.0.302 and SWA CLI 2.1.0. The following is a record
of the setup. The group and site already exist.

1. **Compiled locally.** `bicep build infra/main.bicep --stdout` shows the ARM JSON
   Azure Resource Manager evaluates. We used the equivalent VS Code Bicep compiler
   locally. The template declares one static site and a hostname output. Compilation
   checks the template without contacting the subscription to allocate resources.
2. **Authenticated and inspected the subscription.** Tenant-specific
   `az login --tenant <tenant-id> --use-device-code` allowed interactive MFA.
   We confirmed `Christmas_Sub` was enabled and selected, found no visible groups,
   and checked that Microsoft.Web listed East US 2 for `staticSites`.
3. **Previewed and created the group.** [resource-group.bicep](infra/resource-group.bicep)
   runs at subscription scope. Its defaults create `rg-christmas-gift-2026` in
   `eastus2`. The CLI's subscription deployment location stores the deployment
   record. The Bicep resource location controls where Azure stores group metadata.
   Both use East US 2 here. We reviewed one addition and confirmed the group
   returned `Succeeded`.
4. **Registered the provider.** Microsoft.Web initially reported `NotRegistered`.
   We explicitly enabled it for this subscription, waited and verified `Registered`.
   This is a subscription-wide change. Leave it in place during game cleanup.
5. **Previewed and created the site.** [main.bicep](infra/main.bicep) targets the
   existing group. We supplied the site name and location. What-if showed one
   `Microsoft.Web/staticSites@2024-11-01` addition with both SKU fields set to
   `Free`. After approval, Azure assigned the hostname. The Bicep expression
   `site.properties.defaultHostname` exposed it through the deployment output.
   The initial HTTPS page was Azure's placeholder.

These are the two **preview** commands. Review additions, modifications and
deletions before applying changes. Stop if the intended scope or SKU changes.
Running these again against existing resources can show no changes.

```powershell
$sub = 'Christmas_Sub'
$group = 'rg-christmas-gift-2026'
$site = 'swa-christmas-gift-2026'

az deployment sub what-if --subscription $sub --location eastus2 --template-file infra/resource-group.bicep
az deployment group what-if --subscription $sub --resource-group $group --template-file infra/main.bicep --parameters siteName=$site location=eastus2
```

For a fresh environment, apply the approved group preview first with
`az deployment sub create` using the same arguments. If required and authorized,
run `az provider register --namespace Microsoft.Web --subscription $sub --wait`.
Then preview the site. Apply the approved group-scoped preview with
`az deployment group create` using its same arguments and append
`--query properties.outputs.hostname.value --output tsv` to retrieve the hostname.
The original deployments were named `christmas-gift-rg` and `christmas-gift-site`.

## Build the Release candidate

Use a fresh output directory for each publish. If `artifacts/site` already contains
a previous release, preserve it elsewhere first. Reusing the folder left 30 obsolete
fingerprinted assets during the original rehearsal.

```powershell
dotnet restore ChristmasQrCode.slnx
dotnet build ChristmasQrCode.slnx -c Release --no-restore -warnaserror
dotnet test --project tests/GiftGame.Tests -c Release --no-build
dotnet publish src/GiftGame -c Release --no-restore -o artifacts/site
```

Restore resolves packages. Build compiles the solution. The test command follows
the Microsoft.Testing.Platform setting in [global.json](global.json). Publish
prepares the standalone app with its fingerprinted framework files. Check each
command succeeds before proceeding. The original release passed all 43 tests
and contained 133 public files. These counts can change in later releases.

Serve and rehearse the published output before release. The upload root must
contain `index.html`, `_framework/` and `images/` directly. Uploading the parent
directory would put the entry page under the wrong path.

## Publish from GitHub Actions

[deploy-gift.yml](.github/workflows/deploy-gift.yml) is an alternative to running
the local build and SWA CLI upload. It targets the existing production site.
It does not run Bicep, register providers, change RBAC, create preview sites or
generate QR codes. It requires no Azure subscription credentials on the runner.

### One-time setup on GitHub.com

1. Commit the solution, source, tests, tools and workflow to the repository's
   default branch. Keep `artifacts/`, credentials and local configuration out of Git.
2. In **Settings → Environments**, create `production`. Restrict deployments to
   the default branch and configure a required reviewer where supported. Check
   [environment availability for your plan](https://docs.github.com/en/actions/how-tos/deploy/configure-and-manage-deployments/manage-environments).
   A named environment alone does not create an approval gate.
3. In Azure Portal open **Static Web Apps → swa-christmas-gift-2026 → Manage
   deployment token**. Copy the token directly into a GitHub **environment
   secret** named `AZURE_STATIC_WEB_APPS_API_TOKEN` under `production`.
   Clear the clipboard afterward. Never place the value in YAML, chat, a commit,
   a command argument or a log. Rotate it in Azure and replace the GitHub secret
   if exposed. The token determines which app receives the files. The URL shown
   in GitHub is a link and verification target, not a deployment selector.
4. Protect the default branch and review workflow edits. Anyone able to change
   trusted workflow code could change how credentials are used. For stricter
   supply-chain controls, pin reviewed action revisions by full commit SHA.

### Each release

1. Open **Actions → Deploy Christmas gift → Run workflow**. Choose the default
   branch and confirm the release. This is a production action. Pushes and
   pull requests do not trigger it. Other branches skip the build.
2. The build job restores, builds, tests and publishes on a clean Ubuntu runner
   with .NET 10. It checks the entry page, Blazor loader, game assembly and
   postcard, plus the intro script, stylesheet and narration. The WAV must match
   the reviewed SHA-256 in the workflow. Update that checksum after listening to
   and testing any replacement. The `gift-wwwroot` artifact contains only public files and is
   retained for seven days. GitHub builds the selected commit from source,
   so this is a new candidate even if you previously published locally.
3. If reviewer protection is configured, download and rehearse that artifact
   before approving the deployment job. Without a reviewer gate, a successful
   build proceeds immediately. Production runs are serialized.
4. The deploy job downloads the same artifact into `site/`. The
   [Azure deployment action](https://learn.microsoft.com/en-us/azure/static-web-apps/build-configuration)
   gets the token only in the upload step. `skip_app_build` prevents a second
   build. `skip_api_build` reflects the absence of an Azure Functions backend.
   The default branch is designated as production.
5. The runner retries HTTPS requests and compares the root HTML, Blazor loader,
   game assembly, intro assets and postcard bytes against the artifact. A failed check after
   upload can mean the public content has already changed. Inspect the failing
   URL and deployment logs before retrying. There is no automatic rollback.

## Publish from PowerShell

Use this path only when deliberately deploying a rehearsed local build instead
of running the workflow. The Azure CLI login authorizes reading the site's
deployment token. The [SWA CLI](https://learn.microsoft.com/en-us/azure/static-web-apps/static-web-apps-cli-deploy)
reads that value from the process environment and uploads the folder to
production. Run in a fresh PowerShell session with Azure CLI and SWA CLI installed.

```powershell
try {
    $env:SWA_CLI_DEPLOYMENT_TOKEN = az staticwebapp secrets list --subscription Christmas_Sub --resource-group rg-christmas-gift-2026 --name swa-christmas-gift-2026 --query properties.apiKey -o tsv
    if ($LASTEXITCODE -ne 0 -or [string]::IsNullOrWhiteSpace($env:SWA_CLI_DEPLOYMENT_TOKEN)) {
        throw 'Unable to retrieve the deployment token.'
    }
    swa deploy ./artifacts/site/wwwroot --env production
    if ($LASTEXITCODE -ne 0) { throw 'Production upload failed.' }
}
finally {
    Remove-Item Env:SWA_CLI_DEPLOYMENT_TOKEN -ErrorAction SilentlyContinue
}
```

Removing the environment variable clears this session's copy. The token remains
valid in Azure until reset. The first SWA CLI run downloaded StaticSitesClient.
The API language default had no effect because this app has no API directory.

## Verify the game and gift

Open the HTTPS root in a fresh tab and tap **Play**. Check that the narration
matches the captions through “to claim your prize.” After the doors open and
the narration ends, choose **C. Friday night dinners**.
Check the answer, read the punchline, then continue and reload that tab.
Expect **The old storefront** with 1 of 18 solved. An independent tab should
start at zero. This browser test exercises WebAssembly
startup and session storage beyond the workflow's file checks.

The original [QR image](artifacts/Christmas-Gift-2026.png) is local and ignored by
Git. It was generated with the Release tool and independently decoded to the
exact root URL including the trailing slash. To make another copy after verifying
the destination, choose an unused filename. GiftQr refuses to overwrite files.

```powershell
dotnet run --project tools/GiftQr -c Release --no-build -- https://green-hill-06d062f0f.5.azurestaticapps.net/ artifacts/Christmas-Gift-2026-copy.png
```

Preserve the white border. Cold-scan the final printed card with an iPhone and
Android phone, verify the destination, try a wrong answer and complete all 18
challenges in portrait on each phone. These physical checks remain open in
[tasks.md](specs/001-gilmore-girls-gift/tasks.md).

## Recovery, cost and cleanup

- **Recovery.** Revert the faulty change on the default branch and rerun the
  manual workflow, or republish a known-good saved web root using the CLI.
  Recheck the production URL and progress. Reuse the existing Azure resource.
- **Cost.** The approved Free SKU targets zero Azure hosting charges within
  [Free plan limits](https://azure.microsoft.com/en-us/pricing/details/app-service/static/).
  Exceeding the bandwidth limit can interrupt service. GitHub runner minutes
  and artifact storage are subject to your GitHub plan.
- **Retirement.** After the exchange, confirm the printed link is no longer
  needed. Disable the workflow and remove its environment secret. Inspect
  `az resource list --subscription Christmas_Sub --resource-group rg-christmas-gift-2026 -o table`.
  With explicit approval, delete the dedicated group only if every resource in
  it can be retired. Deleting the site breaks the printed QR, and recreating it
  can produce a different hostname.
