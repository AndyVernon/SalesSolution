# Shop
Naming conventions
Branch shall be created and named from the issue

Pull requests 
You cannot commit direct to development branch, must be via a pull request

## Continuous integration

The repository uses GitHub Actions for continuous integration. The workflow is
defined in [ci.yml](.github/workflows/ci.yml) and is discovered automatically
from `.github/workflows/`; GitHub Actions does not discover workflows from other
folders.

The workflow is triggered when:

- code is pushed to `main` or `development`;
- a pull request targets `main` or `development`;
- it is started manually from the Actions tab with **Run workflow**.

Pushing a feature branch alone does not trigger this workflow because the push
filter is limited to `main` and `development`. To run it for a feature branch,
open a pull request targeting `main` or `development`, or update the workflow's
push branch filters.

The pipeline contains two jobs:

- **.NET build and test**: restores the solution, builds it in Release
  configuration, and runs the solution tests.
- **React lint and build**: installs the dashboard dependencies with `npm ci`,
  runs ESLint, and creates the production frontend build.

The pipeline currently provides CI only. It does not publish or deploy the APIs,
Azure Functions, or dashboard.
