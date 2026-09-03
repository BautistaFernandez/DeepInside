# =============================================================
# push_to_github.ps1 - Sube DeepInside a GitHub desde cero
#
# PASOS PREVIOS:
#   1) Cre\u00e1 el repo VAC\u00cdO en https://github.com/new
#        - Nombre: DeepInside
#        - SIN README, SIN .gitignore, SIN licencia
#   2) Copi\u00e1 la URL del repo (HTTPS o SSH) y peg\u00e1la abajo en $repoUrl.
#   3) Abr\u00ed PowerShell en D:\Programacion\games_unity\DeepInside
#      y ejecut\u00e1:   .\push_to_github.ps1
# =============================================================

$ErrorActionPreference = "Stop"

# ---- EDITAR ESTA L\u00cdNEA con la URL de tu repo ----
$repoUrl = "https://github.com/BautistaFernandez/DeepInside.git"
# ---------------------------------------------------

$branch = "main"

if ($repoUrl -like "*USUARIO*") {
    Write-Host "ERROR: edit\u00e1 la variable \$repoUrl al principio del script con tu usuario real." -ForegroundColor Red
    exit 1
}

Write-Host ""
Write-Host "== 1/6  Verificando herramientas ==" -ForegroundColor Cyan
foreach ($tool in @("git","git-lfs")) {
    if (-not (Get-Command $tool -ErrorAction SilentlyContinue)) {
        Write-Host "ERROR: '$tool' no est\u00e1 instalado o no est\u00e1 en el PATH." -ForegroundColor Red
        if ($tool -eq "git-lfs") { Write-Host "  Instal\u00e1 desde: https://git-lfs.com" }
        exit 1
    }
}
git --version
git lfs version

Set-Location -Path $PSScriptRoot

Write-Host ""
Write-Host "== 2/6  git init (si no existe) ==" -ForegroundColor Cyan
if (-not (Test-Path ".git")) {
    git init -b $branch
} else {
    Write-Host ".git ya existe, sigo."
    git checkout -B $branch
}

Write-Host ""
Write-Host "== 3/6  Inicializando Git LFS ==" -ForegroundColor Cyan
git lfs install --local

Write-Host ""
Write-Host "== 4/6  git add + commit ==" -ForegroundColor Cyan
git add .gitignore .gitattributes
git add .
Write-Host "Primeros archivos staged:"
git status --short | Select-Object -First 20
Write-Host "..."
git commit -m "Initial commit: DeepInside Unity project"

Write-Host ""
Write-Host "== 5/6  Configurando remote 'origin' ==" -ForegroundColor Cyan
if (git remote | Select-String -Pattern '^origin$') {
    git remote set-url origin $repoUrl
} else {
    git remote add origin $repoUrl
}
git remote -v

Write-Host ""
Write-Host "== 6/6  Push a GitHub (puede tardar por LFS) ==" -ForegroundColor Cyan
git push -u origin $branch

Write-Host ""
Write-Host "Listo. Repo subido a $repoUrl" -ForegroundColor Green
