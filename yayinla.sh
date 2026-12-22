#!/usr/bin/env bash
set -euo pipefail

if [ $# -lt 1 ]; then
    echo "Kullanım: ./yayinla.sh <sürüm_numarası>"
    echo "Örnek:    ./yayinla.sh v1.0.0"
    exit 1
fi

SURUM="$1"
NOT_DOSYASI="SURUM_NOTLARI.md"

if [ ! -f "$NOT_DOSYASI" ]; then
    echo "Hata: $NOT_DOSYASI bulunamadı!"
    exit 1
fi

echo "1/3 Değişiklikler GitHub'a gönderiliyor..."
git add .
if ! git diff --cached --quiet; then
    git commit -m "Release $SURUM"
fi
git push origin HEAD

echo "2/3 GitHub Release ($SURUM) oluşturuluyor..."
gh release create "$SURUM" \
    --title "Sürüm $SURUM" \
    --notes-file "$NOT_DOSYASI"

echo "3/3 Tamamlandı! $SURUM sürümü GitHub Releases üzerinde yayınlandı."
