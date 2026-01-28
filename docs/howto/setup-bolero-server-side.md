# Bolero Server-Side 프로젝트 설정

F# + Bolero로 서버사이드 렌더링 웹 애플리케이션을 생성한다.

## 상황

- F#으로 풀스택 웹 개발을 하고 싶을 때
- WebAssembly 없이 서버사이드 렌더링을 원할 때
- Elmish (MVU) 패턴으로 UI를 구성하고 싶을 때

## 방법

### Step 1: Bolero 템플릿 설치

```bash
dotnet new -i Bolero.Templates
```

### Step 2: 프로젝트 생성

```bash
dotnet new bolero-app -o MyApp --server --minimal=false
cd MyApp
```

옵션:
- `--server`: 서버사이드 렌더링 모드
- `--minimal=false`: 전체 예제 포함

### Step 3: global.json으로 SDK 버전 고정

Bolero 0.24는 .NET 8과 호환된다. .NET 10에서는 `blazor.web.js` 404 오류 발생.

```json
{
  "sdk": {
    "version": "8.0.417",
    "rollForward": "latestFeature"
  }
}
```

### Step 4: 프로젝트 구조 확인

```
MyApp/
├── src/
│   ├── MyApp.Client/          # 클라이언트 (UI, Elmish)
│   │   ├── Main.fs            # 메인 앱 컴포넌트
│   │   ├── wwwroot/
│   │   │   └── main.html      # HTML 템플릿
│   │   └── MyApp.Client.fsproj
│   └── MyApp.Server/          # 서버 (호스팅, API)
│       ├── Startup.fs         # 서버 설정
│       ├── Index.fs           # 루트 페이지
│       └── MyApp.Server.fsproj
└── global.json
```

### Step 5: 빌드 및 실행

```bash
dotnet build src/MyApp.Server/MyApp.Server.fsproj
dotnet run --project src/MyApp.Server/MyApp.Server.fsproj
```

## 예시

### Good: net8.0 사용

```xml
<!-- .fsproj -->
<TargetFramework>net8.0</TargetFramework>
```

### Bad: net10.0 사용 (Bolero 0.24 비호환)

```xml
<!-- Bolero 0.24와 호환 안됨 -->
<TargetFramework>net10.0</TargetFramework>
```

## 체크리스트

- [ ] .NET 8 SDK 설치됨
- [ ] global.json으로 SDK 버전 고정
- [ ] 프로젝트 빌드 성공
- [ ] 브라우저에서 페이지 로드 확인

## 관련 문서

- `implement-bolero-remote-service.md` - 클라이언트-서버 통신
- `fix-dotnet-version-compatibility.md` - 버전 호환성 문제 해결
