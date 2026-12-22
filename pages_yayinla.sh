#!/usr/bin/env bash
set -euo pipefail

echo "1/2 Web arayüzü (docs/) GitHub'a gönderiliyor..."
git add docs/ SURUM_NOTLARI.md pages_yayinla.sh
if ! git diff --cached --quiet; then
    git commit -m "Update GitHub Pages web app"
fi
git push origin HEAD

echo "2/2 Tamamlandı!"
echo "GitHub'da Repo > Settings > Pages > Source: 'Deploy from a branch' -> Branch: 'main', Folder: '/docs' seçtiğinizde siteniz yayında olacaktır."
