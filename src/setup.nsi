Unicode true
!include MUI2.nsh
Name "KNM Atlas"
OutFile "..\KNM-Atlas-Setup-0.7.exe"
InstallDir "$LOCALAPPDATA\Programs\KNM Atlas"
RequestExecutionLevel user
SetCompressor /SOLID lzma
VIProductVersion 0.7.0.0
VIAddVersionKey ProductName "KNM Atlas"
VIAddVersionKey FileDescription "KNM Atlas Setup"
VIAddVersionKey FileVersion "0.7.0.0"
VIAddVersionKey LegalCopyright "KNM Atlas contributors, MIT licence"
!define MUI_ICON atlas.ico
!define MUI_UNICON atlas.ico
!define MUI_WELCOMEPAGE_TEXT "This will install KNM Atlas 0.7 for your Windows account. No administrator password is needed.$\r$\n$\r$\nPlease close KNM Atlas first if it is open.$\r$\n$\r$\nFree and open source (MIT licence)."
!define MUI_FINISHPAGE_RUN "$INSTDIR\KNM Atlas.exe"
!define MUI_FINISHPAGE_RUN_TEXT "Open KNM Atlas"
!define MUI_FINISHPAGE_SHOWREADME "$INSTDIR\KNM Atlas Guide - AI Videos with Wan.pdf"
!define MUI_FINISHPAGE_SHOWREADME_TEXT "Open the guide (PDF)"
!define MUI_FINISHPAGE_SHOWREADME_NOTCHECKED
!insertmacro MUI_PAGE_WELCOME
!insertmacro MUI_PAGE_INSTFILES
!insertmacro MUI_PAGE_FINISH
!insertmacro MUI_UNPAGE_CONFIRM
!insertmacro MUI_UNPAGE_INSTFILES
!insertmacro MUI_LANGUAGE English
!macro CLOSED un
Function ${un}WaitClosed
 again:
 IfFileExists "$INSTDIR\KNM Atlas.exe" 0 ok
 ClearErrors
 FileOpen $0 "$INSTDIR\KNM Atlas.exe" a
 IfErrors 0 free
 MessageBox MB_RETRYCANCEL|MB_ICONEXCLAMATION "KNM Atlas is open. Save your work, close it, then press Retry." /SD IDCANCEL IDRETRY again
 Abort
 free:
 FileClose $0
 ok:
FunctionEnd
!macroend
!insertmacro CLOSED ""
!insertmacro CLOSED "un."
!define UK "Software\Microsoft\Windows\CurrentVersion\Uninstall\KNM Atlas"
Section
 Call WaitClosed
 SetOutPath "$INSTDIR"
 File "..\KNM Atlas.exe"
 File "/oname=How to use KNM Atlas.txt" "..\HOW_TO_USE.txt"
 File /oname=LICENSE.txt "..\LICENSE"
 File "..\notebooks\KNM-Atlas-Kaggle.ipynb"
 File "..\notebooks\KNM-Atlas-Wan-Video.ipynb"
 File "/oname=KNM Atlas Guide - AI Videos with Wan.pdf" "..\docs\KNM-Atlas-Guide.pdf"
 WriteUninstaller "$INSTDIR\Uninstall.exe"
 CreateDirectory "$SMPROGRAMS\KNM Atlas"
 CreateShortcut "$SMPROGRAMS\KNM Atlas\KNM Atlas.lnk" "$INSTDIR\KNM Atlas.exe"
 CreateShortcut "$SMPROGRAMS\KNM Atlas\KNM Atlas Guide.lnk" "$INSTDIR\KNM Atlas Guide - AI Videos with Wan.pdf"
 CreateShortcut "$DESKTOP\KNM Atlas.lnk" "$INSTDIR\KNM Atlas.exe"
 WriteRegStr HKCU "${UK}" DisplayName "KNM Atlas"
 WriteRegStr HKCU "${UK}" DisplayVersion "0.7"
 WriteRegStr HKCU "${UK}" Publisher "KNM Atlas contributors"
 WriteRegStr HKCU "${UK}" DisplayIcon "$INSTDIR\KNM Atlas.exe"
 WriteRegStr HKCU "${UK}" UninstallString '"$INSTDIR\Uninstall.exe"'
 WriteRegDWORD HKCU "${UK}" NoModify 1
 WriteRegDWORD HKCU "${UK}" NoRepair 1
SectionEnd
Section Uninstall
 Call un.WaitClosed
 Delete "$INSTDIR\KNM Atlas.exe"
 Delete "$INSTDIR\How to use KNM Atlas.txt"
 Delete "$INSTDIR\KNM-Atlas-Kaggle.ipynb"
 Delete "$INSTDIR\KNM-Atlas-Wan-Video.ipynb"
 Delete "$INSTDIR\KNM Atlas Guide - AI Videos with Wan.pdf"
 Delete "$INSTDIR\LICENSE.txt"
 Delete "$INSTDIR\Uninstall.exe"
 RMDir "$INSTDIR"
 Delete "$SMPROGRAMS\KNM Atlas\KNM Atlas.lnk"
 Delete "$SMPROGRAMS\KNM Atlas\KNM Atlas Guide.lnk"
 RMDir "$SMPROGRAMS\KNM Atlas"
 Delete "$DESKTOP\KNM Atlas.lnk"
 DeleteRegKey HKCU "${UK}"
SectionEnd
