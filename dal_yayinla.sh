#!/usr/bin/env bash
set -euo pipefail

if [ $# -lt 1 ]; then
    echo "Kullanım: ./dal_yayinla.sh <dal-adi>"
    echo "Örnek:    ./dal_yayinla.sh ozellik/arka-plan-rengi"
    exit 1
fi

DAL_ADI="$1"

echo "1/4 Mevcut dallar:"
git branch -a

echo "2/4 '$DAL_ADI' dalına geçiliyor..."
if git show-ref --verify --quiet "refs/heads/$DAL_ADI"; then
    git checkout "$DAL_ADI"
else
    git checkout -b "$DAL_ADI"
fi

echo "3/4 Değişiklikler commit edilip GitHub'a gönderiliyor..."
git add .
if ! git diff --cached --quiet; then
    git commit -m "Güncelleme ($DAL_ADI)"
fi
git push -u origin "$DAL_ADI"

echo "4/4 Dallanma (Branch) Grafiği:"
git log --oneline --graph --decorate --all -n 10
