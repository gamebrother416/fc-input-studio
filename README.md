# FC Input Studio v0.6.0

**지형 제작** · Windows용 키보드 ↔ 패드 입력 오버레이

## 다운로드

**[실행 파일 다운로드](https://github.com/gamebrother416/fc-input-studio/releases/latest/download/FCInputOverlay.exe)** · [사용 안내와 변경 사항](https://github.com/gamebrother416/fc-input-studio/releases/latest)

EXE를 원하는 폴더에 넣고 실행하세요. 설치나 압축 해제, OBS는 필요 없습니다.

**[v0.6.0 개발 소스 ZIP](https://github.com/gamebrother416/fc-input-studio/releases/download/v0.6.0/FCInputStudio-v0.6.0-source.zip)**

최신 개발 소스는 위 별도 ZIP에 있습니다. 저장소의 개별 소스 파일과 GitHub 자동 Source code 압축은 이전 버전입니다.

## 테두리 없는 전체화면

1. 이전 프로그램을 종료하고 FC온라인을 **창모드**로 실행합니다.
2. 프로그램의 배치 편집에서 모니터를 선택합니다.
3. 창모드 확인에 체크하고 **테두리 없는 전체화면 적용**을 누릅니다.
4. 저장 후 게임으로 돌아갑니다. 게임 자체의 전체화면 전환은 사용하지 않습니다.

게임 창의 테두리·크기·위치만 변경합니다. 게임 파일이나 드라이버 설정은 변경하지 않습니다.
원래 창 복원은 **Ctrl+Alt+F11**이며, 프로그램 정상 종료 시에도 복원합니다. 강제 종료 시 게임을 재시작하세요.

## 기능

- 키보드 ↔ 패드 양방향 입력 표시, 각각 켜기/끄기
- Xbox / PlayStation / Nintendo Pro 표시 디자인
- QWE / ASDF / Shift·Z·C / 방향키 배열
- 위치·크기·투명도·강조색 조절
- 경기 배경에서 배치 편집, 키 매핑과 XML 프리셋
- 테두리 없는 전체화면 적용·복원, 표시 복구와 진단 저장

![패드 디자인](controller-designs.png)

## 지원 환경

Windows 10/11 64비트용입니다. 실제 패드 입력은 **XInput**을 지원합니다. 베이더 4 프로·Xbox 등 XInput 장치를 사용할 수 있습니다. PlayStation/Nintendo는 표시 디자인이며 해당 기기의 직접 연결 지원을 뜻하지 않습니다.

사용자 환경에서 테두리 없는 전체화면과 오버레이 동시 표시를 확인했습니다. **FPS·입력 지연·G-SYNC는 아직 비교 검증 전입니다.** 연습장에서 화면 비율과 조작 반응을 먼저 확인해주세요.

키 매핑은 게임에서 자동으로 읽지 않습니다. 이동 입력과 실제 패드 십자키는 분리하여 표시합니다. 게임 입력을 생성하지 않습니다.

## 단축키

| 단축키 | 기능 |
| --- | --- |
| Ctrl+Alt+F6 | 진단 저장 |
| Ctrl+Alt+F7 | 표시 복구 |
| Ctrl+Alt+F8 | 표시 켜기/끄기 |
| Ctrl+Alt+F9 | 위치 편집 |
| Ctrl+Alt+F10 | 설정 열기 |
| Ctrl+Alt+F11 | 게임 창 복원 |

설정 창의 X는 전체 종료입니다. **저장 후 게임으로**는 설정 창만 숨깁니다.
이전 settings.xml을 새 EXE 옆에 복사하거나 프리셋 가져오기로 설정을 옮길 수 있습니다.

## 버그 신고

**gamebrother416@gmail.com**

사용 버전, 패드 모델·연결 방식, 해상도와 재현 순서를 알려주세요.

## 라이선스

Copyright (c) 2026 지형. [MIT License](LICENSE).
사용·수정·상업적 이용·재배포를 허용합니다. 복사·재배포 시 저작권과 라이선스 고지를 유지해주세요.

## 개발

최신 소스 ZIP을 압축 해제하고 Windows에서 build.ps1로 빌드합니다.
FCInputOverlay.exe --self-test로 자체 검사를 실행합니다. 실제 게임 성능을 측정하는 검사는 아닙니다.
