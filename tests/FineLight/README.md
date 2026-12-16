# Fine Light 오프라인 회귀 검사

실제 프로그램을 먼저 빌드한 뒤 PowerShell에서 실행한다.

```powershell
.\tests\FineLight\run.ps1 -AssemblyDirectory .\SLD_ALIGN_SW\bin\x64\Debug
.\tests\FineLight\run.ps1 -AssemblyDirectory .\SLD_ALIGN_SW\bin\x64\Release
```

출력 구조가 다르면 실제 EXE가 있는 폴더를 지정한다. 스크립트는 프로그램을 다시 빌드하지 않고 기존 .NET Framework 컴파일러와 빌드된 QD 클래스로 임시 콘솔 검사를 만든다. 프로그램 Main과 UI 생성자는 호출하지 않는다. EXE/DLL만 복사하며 설정·모델·운영 데이터는 복사하지 않는다.

드라이버를 만들기 전에 IP를 모두 `127.0.0.1`로 지정하고 운영체제가 할당한 임시 포트를 사용한다. 통신 검사에서는 자동 저장을 끄고, 저장 검사에서만 임시 INI를 만들어 수동 변경과 자동 소등, 수신 응답이 설정값에 미치는 영향을 확인한다. 운영 설정과 실제 장비에 접근하지 않는다. 성공과 실패 모두 임시 파일을 정리한다.

밝기 범위 제한·ON/OFF·RET/nRT·A/B 일괄 명령의 STX/ETX 포함 ASCII 바이트를 정확히 비교한다. 밝기 명령의 ON/OFF 보존, 잘못된 채널 무송신, ACK/NAK, 분할·연속 수신, A/B 응답 캐시 갱신, 잡음·잘못된 수신 채널 복구, Simulation·비활성 무통신을 검사한다. A 송신 직후에는 보고된 밝기 캐시가 유지되고 A 응답 이후 갱신되는 IT 동작을 검증한다. Simulation은 공통 `CVar.PathVariable.SimulationMode`를 사용한다. 실패하면 해당 조건과 0이 아닌 종료 코드를 반환한다.
