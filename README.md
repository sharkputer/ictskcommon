# ictskcommon

## 백업 정보

- **한 줄 설명**: 회사 C# 프로젝트들이 같이 쓰는 공용 라이브러리(`IctSkCommon`)예요. 여러 제조사 카메라 제어, 문자열 전광판 프로토콜, TCP·HTTP 통신, 설정·로그·암호화 유틸리티가 들어 있어요.
- **소속과 시기**: ㈜서경산업 R&D 부서 재직 중(2020–2024) 개발. 커밋 기간 2021-02-17 ~ 2024-07-09.
- **내 기여**: 전체 커밋 113개 중 55개(작성자 이름 `최성훈`, `shark667`, `sunghun`, `shark667@ictsk.com`). 나머지는 같은 부서 동료들의 커밋이에요.
- **브랜치**: `master`(기본), `feature/gdg`.
- 공개 전환(2026-12-06): 비밀번호·토큰 값은 ********로 가렸어요.

### 주요 구성

| 위치 | 하는 일 |
|---|---|
| `IctSkCommon/Camera/` | 카메라 제어 — Hikvision, Honeywell, Techwin, Truen, Novitec, LiveSecu, WonWoo, ONVIF, 서경 등 제조사별 클래스와 영역(Zone)·이벤트 규칙 |
| `IctSkCommon/LED/` | 문자열 전광판 프로토콜 — 애드트로닉, CF시스템, 다빛, 드림테크, PC 전광판(IctSKLEDDisplay) |
| `IctSkCommon/Network/`, `Tcp/`, `Client/` | 비동기 TCP 소켓 서버·클라이언트, HTTP 요청과 멀티파트 업로드 |
| `IctSkCommon/Utils/`, `Sys/` | 로그, INI·설정, AES 암호화, Digest 인증, 이미지 처리, 파일·프로세스·네트워크·하드웨어 정보 |
| `IctSkCommon/Display/`, `Dialog/` | 화면 보조(글꼴, 색 편집, 리치 텍스트 등) |
| `IctSkCommon/Connected Services/` | ONVIF(PTZ·Media2·Imaging) 서비스 참조 |
| `SimpleHttpServer/` | 간단한 HTTP 서버 라이브러리 |
| `EncryptionTest/` | 암호화 시험 프로그램 |
| `DLL/Novitec Camera SDK/` | Novitec 카메라 SDK DLL |

### 기술

- C#, .NET Framework 4.6.1 클래스 라이브러리(`SimpleHttpServer`는 4.5), Visual Studio 2017 솔루션(`IctSkCommon.sln`)
- Telerik UI for WPF(R2 2019), MySqlConnector, OpenCvSharp3, WatsonTcp, HttpMultipartParser, IniFileParser, Newtonsoft.Json, log4net

### 빌드 메모

- 다른 저장소(`ictskled`, `ictskscw`, `DFS`, `ictskaisvr`, `thirdpartylib`)의 솔루션이 이 저장소를 `..\ictskcommon\...` 같은 상대 경로로 참조해요. 같은 상위 폴더에 나란히 두면 돼요.
- Telerik UI for WPF R2 2019(상용)가 `C:\Program Files (x86)\Progress\` 아래에 설치돼 있어야 해요(csproj의 HintPath 기준).

### 백업 메모

- 원본 위치: Google Drive `내 드라이브/main_archive/2026-11-05/원본파일/ictsk/Main/Git/ictskcommon` (회사 Git 서버에서 받아 둔 작업 사본)
- 백업일: 2026-12-06 — 전체 커밋 113개를 그대로 옮겼어요. `master`는 원본 PC 쪽이 서버보다 4커밋 앞서 있어서 그쪽 기준으로 올렸어요.
- 이력에서 뺀 파일: `IctSkCommon.zip`(약 117MB, 저장소 맨 위) — GitHub의 파일당 100MB 제한 때문에 모든 커밋에서 뺐어요. 원본에는 그대로 있어요. 이 파일이 들어 있던 커밋부터는 커밋 ID가 원본과 달라요.
- 공개 저장소예요(2026-12-06 공개). 원본 이력은 비공개 보관본에 따로 있어요.
