#!/usr/bin/env bash
# Build the docs site and publish it to the gh-pages branch, without GitHub Actions.
#
#   site/publish.sh              build, commit to gh-pages, push
#   site/publish.sh --no-push    build and commit locally, do not push
#
# Needs ruby with bundler, python3 and git. Safe to re-run: when the built site is identical to what
# gh-pages already holds, nothing is committed. Settings > Pages must use "Deploy from a branch": gh-pages, / (root).
# Environment: REMOTE (default origin), BRANCH (default gh-pages), BASEURL (default /shared.common).
set -euo pipefail

PUSH=1
[ "${1:-}" = "--no-push" ] && PUSH=0
REMOTE=${REMOTE:-origin}
BRANCH=${BRANCH:-gh-pages}
BASEURL=${BASEURL:-/shared.common}
ROOT=$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)
TMP=$(mktemp -d)
cleanup() {
  cd "$ROOT"
  git -C "$ROOT" worktree remove --force "$TMP/pages" 2>/dev/null || true
  git -C "$ROOT" branch -D publish-tmp >/dev/null 2>&1 || true
  rm -rf "$TMP"
}
trap cleanup EXIT

if [ -n "$(git -C "$ROOT" status --porcelain -- site Docs contracts CHANGELOG.md SECURITY.md)" ]; then
  echo "warning: uncommitted changes in the docs sources are included in this build" >&2
fi

echo "==> Generating reference pages"
python3 "$ROOT/site/prepare.py"

echo "==> Building the site (JEKYLL_ENV=production, baseurl $BASEURL)"
cd "$ROOT/site"
bundle install --quiet
JEKYLL_ENV=production bundle exec jekyll build --baseurl "$BASEURL" --destination "$TMP/_site" --quiet
touch "$TMP/_site/.nojekyll"

echo "==> Preparing $BRANCH"
cd "$ROOT"
SRC=$(git rev-parse --short HEAD)
if git fetch -q "$REMOTE" "$BRANCH" 2>/dev/null; then
  git worktree add -q --detach "$TMP/pages" FETCH_HEAD
  cd "$TMP/pages"
else
  echo "    $REMOTE/$BRANCH does not exist yet, creating it"
  git worktree add -q --detach "$TMP/pages" HEAD
  cd "$TMP/pages"
  git checkout -q --orphan publish-tmp
  git rm -rq -f . >/dev/null
fi
find . -mindepth 1 -maxdepth 1 ! -name .git -exec rm -rf {} +
cp -a "$TMP/_site/." .
git add -A
if git diff --cached --quiet; then
  echo "==> $BRANCH is already up to date"
  exit 0
fi

AUTHOR=()
git config user.name >/dev/null 2>&1 || AUTHOR=(-c user.name="docs publisher" -c user.email="noreply@users.noreply.github.com")
git "${AUTHOR[@]}" commit -q -m "Publish docs site built from master $SRC" \
  -m "Static output of site/ (Jekyll, just-the-docs), built with site/publish.sh."
echo "==> Committed $(git rev-parse --short HEAD): $(git show --stat --format= HEAD | tail -1)"

if [ "$PUSH" = 1 ]; then
  git push "$REMOTE" "HEAD:refs/heads/$BRANCH"
  echo "==> Published to $REMOTE/$BRANCH"
else
  echo "==> --no-push: not pushed"
fi
