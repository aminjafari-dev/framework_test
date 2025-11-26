@echo off
setlocal EnableDelayedExpansion

rem -----------------------------------------------------------------------------
rem  create_general_readme.bat
rem
rem  Aggregates all Markdown files from the CollectedReadmes directory into a
rem  single README.md located under a sibling GeneralReadme directory.
rem  Each section is prefixed with an H2 heading derived from the source file
rem  name (converted to Title Case).
rem -----------------------------------------------------------------------------

set "SOURCE_DIR=F:\Projects\test projects\cursor_test\cursor_test\.cursor\rules\CollectedReadmes"
set "TARGET_DIR=F:\Projects\test projects\cursor_test\cursor_test\.cursor\rules\GeneralReadme"
set "OUTPUT_FILE=F:\Projects\test projects\cursor_test\cursor_test\.cursor\rules\GeneralReadme\README.md"

if not exist "%SOURCE_DIR%" (
    echo [ERROR] Source directory not found: %SOURCE_DIR%
    exit /b 1
)

if not exist "%TARGET_DIR%" (
    mkdir "%TARGET_DIR%" || (
        echo [ERROR] Failed to create target directory: %TARGET_DIR%
        exit /b 1
    )
)

echo # Entekhab Framework General Guide>"%OUTPUT_FILE%"
echo.>>"%OUTPUT_FILE%"
echo _This document is auto-generated from the files in CollectedReadmes on %DATE% %TIME%._>>"%OUTPUT_FILE%"

for %%F in ("%SOURCE_DIR%\*.md") do (
    for /f "usebackq delims=" %%T in (`powershell -NoProfile -Command "$n = '%%~nF'; $t = $n -replace '[-_]', ' '; $t = (Get-Culture).TextInfo.ToTitleCase($t.ToLower()); $t"` ) do (
        set "TITLE=%%T"
    )

    >>"%OUTPUT_FILE%" echo.
    >>"%OUTPUT_FILE%" echo ## !TITLE!
    >>"%OUTPUT_FILE%" echo.

    type "%%F" >>"%OUTPUT_FILE%"

    >>"%OUTPUT_FILE%" echo.
)

echo [INFO] Combined documentation created at: %OUTPUT_FILE%

endlocal

