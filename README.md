# 귀야행 · 일곱 번째 매듭

**[안드로이드 APK 다운로드](https://github.com/deersoul/GYH/releases/download/v0.1.0-preview.1/GYH-0.1.0-preview.1-arm64.apk)** · [버전 정보와 파일 확인](https://github.com/deersoul/GYH/releases/tag/v0.1.0-preview.1)

등불을 든 퇴마사 윤소하가 나루터에서 사라진 이름을 쫓는 조선풍 3D 액션 RPG입니다. 주막의 주모에게 의뢰를 받고, 강가를 탐색하며 물귀와 나루지기를 상대하세요.

## 휴대폰에서 시작하기

1. Android 8.0 이상을 사용하는 ARM64 기기에서 이 저장소에 접근할 수 있는 GitHub 계정으로 로그인합니다.
2. 위 링크로 미리보기 APK를 내려받아 엽니다. 설치 권한이 필요하면 다운로드에 사용한 앱에만 잠시 허용하고 설치 후 해제하세요.
3. 게임을 가로로 열고 서장을 읽어 보세요. 화면을 누르면 다음 장으로 넘어갑니다.

이 APK는 테스트용 키로 서명한 미리보기입니다. Google Play 배포용 빌드와 서명이 다를 수 있습니다.

## 나루터 조작법

| 동작 | 터치 조작 |
| --- | --- |
| 이동과 시점 회전 | 화면 왼쪽을 끌어 이동하고 오른쪽 빈 곳을 끌어 시점을 돌립니다. |
| 의뢰 받기 | 머리 위에 **!** 표시가 있는 주모에게 다가가 대화 버튼을 누르고 의뢰를 선택합니다. |
| 수련장 | 주막 건너편 수련장 표시를 따라가세요. 허수아비 6m 안에서 공격할 수 있고, 세 개 모두 4m 안에 두면 금련진으로 한꺼번에 맞힐 수 있습니다. 수련은 경험치와 의뢰 진행에 영향을 주지 않습니다. |
| 전투 | 부적 버튼을 길게 눌러 연속 공격하고 구르기로 피합니다. |
| 기술 | 금련진은 주변 여러 적을 공격하고 홍염부는 지속 피해를 줍니다. 각각 7초 뒤 다시 쓸 수 있습니다. |
| 보상 받기 | 의뢰를 마치고 **?** 표시가 뜬 주모에게 돌아가 완료한 의뢰를 선택합니다. |

## Unity에서 열기

- Unity Hub에서 **6000.3.28f1**과 Android Build Support, SDK 및 NDK 도구, OpenJDK를 설치합니다. Android SDK 플랫폼 36이 필요합니다.
- 저장소 루트를 Unity 프로젝트로 열고 **GYH → Open Ferry**로 나루터 장면을 엽니다.
- **File → Build Profiles**에서 Android로 전환한 후 **GYH → Build Android APK**를 선택하면 `Builds/Android/GYH.apk`가 생성됩니다. 이 메뉴는 미리보기용 ARM64, IL2CPP, 기본 테스트 서명을 설정합니다.
- Windows 빌드는 Windows 플랫폼으로 전환한 다음 **GYH → Build Windows**에서 만듭니다.

실행에 필요한 모델 데이터, 텍스처, 음원은 `Assets`에 포함합니다. APK는 GitHub Releases에 따로 배포합니다. Unity 캐시, 빌드 결과물, 미리보기 영상과 압축 파일은 Git에서 제외합니다.

## 음악

배경음악 〈달이 잠긴 물길〉은 Alexander Holm의 Salamander Grand Piano v3 샘플을 가공해 사용했습니다. [음원 출처와 변경 내역](art/audio/Salamander/CREDITS.txt) · [CC BY 3.0](https://creativecommons.org/licenses/by/3.0/)

게임 실행에는 원본 피아노 샘플이 필요 없습니다. `tools/moonlit_passage.py`로 음원을 다시 합성할 때는 출처에 기재된 원본 MP3 샘플을 `art/audio/Salamander/`에 별도로 준비하세요.
