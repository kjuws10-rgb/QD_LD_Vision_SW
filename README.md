# QD LD Vision

Windows x64에서 실행하는 .NET Framework 4.8 WinForms 프로그램입니다.

## Visual Studio에서 실행

1. Visual Studio 2022의 **.NET 데스크톱 개발** 워크로드와 **.NET Framework 4.8 대상 지정 팩**을 설치합니다.
2. 루트의 `SLD_ALIGN_SW.sln`을 열고 **Debug | x64**를 선택합니다. 이전 사용자 설정이 남아 있으면 솔루션 탐색기에서 **SLD_ALIGN_SW → 시작 프로젝트로 설정**을 선택합니다.
3. **빌드 → 솔루션 다시 빌드** 후 **F5**를 누릅니다. 시작 창에서 **SIMULATION → START**를 선택합니다.

Debug는 SIMULATION, Release는 기존 장비 모드인 AUTO가 기본 선택입니다. 두 구성 모두 START를 누른 뒤 시작합니다.

| 모드 | 동작 |
| --- | --- |
| SIMULATION | `TestImage\Camera1`부터 `TestImage\Camera4`까지 카메라별 BMP를 사용합니다. PLC와 조명 통신, 실제 카메라 연결, 로그 정리 프로그램 실행을 건너뜁니다. 로그는 실행 폴더의 `SimulationLog`에 기록합니다. |
| SIMULATION에서 비전 런타임을 불러오지 못한 경우 | 원인을 표시하고 카메라별 첫 BMP를 읽기 전용으로 보여줍니다. 이 화면에서는 마크 검출과 정렬을 수행하지 않습니다. |
| AUTO | 장비를 초기화합니다. PLC, 카메라, 조명과 현장 설정을 먼저 확인하세요. 보조 프로그램이 `D:\Log` 아래의 보관 기간이 지난 파일을 정리합니다. |

## 준비 사항

- 빌드에 필요한 DLL은 `lib`에서 참조합니다. 실제 영상 처리에는 HALCON 13 x64 네이티브 런타임과 유효한 라이선스가 필요합니다. `halcon.dll`이 해당 프로세스의 PATH에서 검색되어야 합니다.
- EasyAlign에는 Visual C++ 2010 x64 런타임이 필요합니다. ATF 네이티브 모듈을 사용하는 경우 Visual C++ 14 계열 x64 런타임도 확인합니다.
- 장비 운전에는 x64 호환 MELSEC 드라이버(`MdFunc32.dll`), GigEVision2 인터페이스, 카메라 및 조명 연결, D 드라이브와 로그 쓰기 권한이 필요합니다.
- 기존 `Light.ini`의 컨트롤러 수는 1이고 카메라 2·4의 컨트롤러 인덱스는 1입니다. 인덱스는 0부터 시작하므로 실제 장비의 대수와 매핑을 함께 확인합니다.

## 설정과 빌드 결과

실행 파일은 `SLD_ALIGN_SW\bin\x64\Debug\SLD_ALIGN_SW.exe` 또는 `SLD_ALIGN_SW\bin\x64\Release\SLD_ALIGN_SW.exe`입니다. 보조 프로그램 `FolderMangement.exe`가 같은 폴더에 빌드됩니다.

`SLD_ALIGN_SW\RuntimeDefaults`의 CSV, INI, 모델, 보정 파일과 테스트 이미지는 출력 폴더에 해당 파일이 없을 때만 복사합니다. 정리와 다시 빌드 시 기존 설정을 유지합니다. 출력 폴더를 직접 삭제하거나 기존 버전에서 전환하기 전에 현장의 `Camera`, `AlignCore`, `Light`, `Melsec.csv`, `AlarmList.csv`를 백업하고 새 실행 폴더의 값과 대조하세요. 이전 `bin\Debug`의 개별 변경값은 자동으로 이관되지 않습니다.

Visual Studio 개발자 명령 프롬프트에서 아래 명령으로도 빌드할 수 있습니다.

```bat
msbuild SLD_ALIGN_SW.sln /m /t:Rebuild /p:Configuration=Debug /p:Platform=x64
msbuild SLD_ALIGN_SW.sln /m /t:Rebuild /p:Configuration=Release /p:Platform=x64
```
