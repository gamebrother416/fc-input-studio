# FC Input Studio v0.7.1

**지형 제작** · Windows용 키보드 ↔ 패드 입력 오버레이

## 다운로드

[실행 파일 EXE](https://github.com/gamebrother416/fc-input-studio/releases/latest/download/FCInputOverlay.exe) · [사용 안내](https://github.com/gamebrother416/fc-input-studio/releases/latest)

원하는 폴더에 넣고 실행하세요. 설치나 압축 해제는 필요 없습니다.

[최신 개발 소스 ZIP](https://github.com/gamebrother416/fc-input-studio/releases/download/v0.7.1/FCInputStudio-v0.7.1-source.zip)

최신 소스는 별도 첨부 ZIP입니다. 저장소의 개별 소스 파일과 자동 생성 Source code 압축은 이전 버전입니다.

## v0.7 변경 사항

- 알림 영역 우클릭 메뉴를 설정 열기 / 표시 켜기·끄기 / 종료로 정리했습니다.
- 배치 편집에서 게임 창 이동·크기 추적 옵션과 전체화면 표시 복구 카드를 제거했습니다.
- 테두리 없는 전체화면 적용·복원 기능을 유지하고 시험 기능 문구를 제거했습니다.
- 기본값: 키보드 크기 100 / 패드 크기 100 / 불투명도 70 / 테두리 두께 1.
- 모니터 해상도에 따라 최초 기본 크기를 자동 변경하던 동작을 제거했습니다.

## 테두리 없는 전체화면

1. 이전 프로그램을 종료하고 FC온라인을 창모드로 실행합니다.
2. 배치 편집에서 모니터를 선택합니다.
3. 창모드 확인에 체크하고 테두리 없는 전체화면 적용을 누릅니다.
4. 저장 후 게임으로 돌아갑니다. 게임 자체의 전체화면 전환은 사용하지 않습니다.

원래 창 복원은 배치 편집의 복원 버튼 또는 Ctrl+Alt+F11입니다. 정상 종료 시에도 복원합니다. 강제 종료되면 게임을 재시작하세요.

## 주요 기능

키보드 ↔ 패드 양방향 입력 표시, Xbox / PlayStation / Nintendo Pro 디자인, 위치·크기·투명도·강조색 조절, 키 매핑과 XML 프리셋을 지원합니다.

Windows 10/11 64비트용입니다. 실제 패드 입력은 XInput을 지원합니다. PlayStation/Nintendo는 표시 디자인입니다.
사용자 환경에서 테두리 없는 전체화면의 오버레이 표시를 확인했습니다. FPS·입력 지연·G-SYNC는 비교 검증 전입니다.

## 설정과 단축키

기존 settings.xml을 EXE 옆에 복사하거나 프리셋 가져오기를 사용하면 기존 설정을 유지합니다. 저장된 표시값이 기본값보다 우선합니다.

- Ctrl+Alt+F8: 표시 켜기/끄기
- Ctrl+Alt+F9: 위치 편집
- Ctrl+Alt+F10: 설정 열기
- Ctrl+Alt+F11: 게임 창 복원

설정 창의 X는 전체 종료입니다. 저장 후 게임으로는 설정 창만 숨깁니다.

## 버그 신고와 라이선스

gamebrother416@gmail.com

Copyright (c) 2026 지형. MIT License. 사용·수정·상업적 이용·재배포를 허용합니다. 복사·재배포 시 저작권과 라이선스 고지를 유지해주세요. 전체 라이선스는 소스 ZIP의 LICENSE에 있습니다.

## 개발

소스 ZIP을 압축 해제하고 Windows에서 build.ps1로 빌드합니다. FCInputOverlay.exe --self-test로 자체 검사를 실행합니다. 실제 게임 성능을 측정하는 검사는 아닙니다.


## v0.7.1 관리자 권한
실행 시 Windows 관리자 권한 요청 창이 나타납니다. 승인해야 실행되며 취소하면 실행되지 않습니다. 일반 사용자 계정은 관리자 계정 인증이 필요할 수 있습니다.

