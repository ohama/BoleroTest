# .NET 버전 호환성 문제 해결

Bolero에서 `blazor.web.js` 404 오류가 발생할 때 해결한다.

## 상황

- 브라우저 콘솔에 `Uncaught SyntaxError: Unexpected token '<'` 오류
- `/_framework/blazor.web.js` 요청이 404 또는 HTML 반환
- 버튼 클릭해도 아무 반응 없음

## 원인

Bolero 0.24는 .NET 8용으로 설계됨. .NET 10에서는:
- `blazor.web.js` 엔드포인트가 제대로 등록되지 않음
- Blazor Server 인터랙티비티가 작동하지 않음

## 방법

### Step 1: 문제 확인

브라우저 개발자 도구(F12)에서:

**Console 탭:**
```
Uncaught SyntaxError: Unexpected token '<' (at blazor.web.js:1:1)
```

**Network 탭:**
- `_framework/blazor.web.js` 요청 확인
- Status가 404이거나 Response가 HTML인지 확인

### Step 2: .NET 8 SDK 설치

Ubuntu/WSL:
```bash
# Microsoft 저장소 추가
wget https://packages.microsoft.com/config/ubuntu/22.04/packages-microsoft-prod.deb
sudo dpkg -i packages-microsoft-prod.deb

# .NET 8 SDK 설치
sudo apt-get update
sudo apt-get install -y dotnet-sdk-8.0
```

설치 확인:
```bash
dotnet --list-sdks
```

### Step 3: global.json 생성

프로젝트 루트에 `global.json` 생성:

```json
{
  "sdk": {
    "version": "8.0.417",
    "rollForward": "latestFeature"
  }
}
```

### Step 4: 프로젝트 파일 수정

**Client.fsproj:**
```xml
<TargetFramework>net8.0</TargetFramework>
```

**Server.fsproj:**
```xml
<TargetFramework>net8.0</TargetFramework>

<PackageReference Include="Microsoft.AspNetCore.Components.WebAssembly.Server" Version="8.0.*" />
```

### Step 5: 클린 빌드

```bash
rm -rf src/*/bin src/*/obj
dotnet build src/MyApp.Server/MyApp.Server.fsproj -c Release
```

### Step 6: 검증

```bash
curl -s -o /dev/null -w "%{http_code}" http://localhost:5555/_framework/blazor.web.js
```

결과가 `200`이면 성공.

## 진단 체크리스트

| 증상 | 원인 | 해결 |
|------|------|------|
| blazor.web.js 404 | .NET 버전 불일치 | .NET 8로 다운그레이드 |
| blazor.web.js가 HTML 반환 | catch-all 라우트 문제 | Route 패턴 확인 |
| WebSocket 연결 안됨 | SignalR 설정 누락 | AddInteractiveServerComponents 확인 |

## 예시

### Good: .NET 8 사용

```bash
$ dotnet --version
8.0.417

$ curl -s http://localhost:5555/_framework/blazor.web.js | head -c 50
(()=>{"use strict";var e,t,n;!function(e){const t=
```

### Bad: .NET 10 사용 (Bolero 0.24 비호환)

```bash
$ dotnet --version
10.0.102

$ curl -s http://localhost:5555/_framework/blazor.web.js | head -c 50
<!DOCTYPE html>
<html><head>...
```

## 체크리스트

- [ ] .NET 8 SDK 설치됨
- [ ] global.json에 SDK 버전 지정
- [ ] 프로젝트 TargetFramework가 net8.0
- [ ] blazor.web.js가 200 반환
- [ ] 브라우저 콘솔에 에러 없음

## 관련 문서

- `setup-bolero-server-side.md` - 프로젝트 설정
