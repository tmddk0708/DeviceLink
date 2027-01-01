\# DeviceLink



가상 진단장비와 WPF 수신 프로그램 사이의 \*\*장비 연동 프로그램\*\*입니다.

장비가 보낸 검사 결과를 Serial/TCP로 받아 ASTM 프로토콜로 해석하고, Oracle에 저장합니다.



> 진행 중인 개인 프로젝트입니다. (2026.12 \~)



\## 솔루션 구조



| 프로젝트 | 역할 |

| --- | --- |

| `DeviceSimulator` | 가상 장비 콘솔 앱. ASTM 메시지 송신, 오류 주입 |

| `DeviceLink.Core` | 통신 계층과 프로토콜 계층. UI와 무관한 라이브러리 |

| `DeviceLink.App` | WPF 수신 프로그램 (MVVM) |

| `DeviceLink.Tests` | Core를 검증하는 xUnit 테스트 |



App, Simulator, Tests는 모두 Core만 참조합니다. 통신 방식이나 프로토콜이 바뀌어도 화면 코드는 바뀌지 않도록 나눴습니다.



\## 기술 스택



C#, .NET 10 (LTS), WPF, System.IO.Ports, TcpListener/TcpClient, Oracle, xUnit, GitHub Actions



\## 개발 환경



\- Windows 11 ARM (Apple Silicon Mac의 UTM 가상머신)

\- Visual Studio 2026 Community

\- 가상 COM 포트: VSPE (arm64) Virtual Pair, COM5 ↔ COM6



\## 실행 방법



```powershell

dotnet build

dotnet run --project src/DeviceSimulator

dotnet run --project src/DeviceLink.App

dotnet test

```



\## 진행 기록



| 주차 | 내용 | 상태 |

| --- | --- | --- |

| 0주차 | 개발 환경, 솔루션 구조 | 진행 중 |

| 1주차 | Serial 통신 기초 | 예정 |

| 2주차 | ASTM 프로토콜 | 예정 |

| 3주차 | TCP/IP, 다중 장비 | 예정 |

| 4주차 | Oracle 저장, 조회 화면 | 예정 |

| 5주차 | 오류 처리와 안정성 | 예정 |

| 6주차 | 문서화, CI | 예정 |

