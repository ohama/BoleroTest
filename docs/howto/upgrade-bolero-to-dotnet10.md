# Bolero .NET 10 마이그레이션

Bolero 프로젝트를 .NET 8에서 .NET 10으로 업그레이드한다.

## 상황

- Bolero 0.24 프로젝트가 .NET 8에서 실행 중
- .NET 10으로 업그레이드하고 싶을 때
- 업그레이드 후 `blazor.web.js` 404 오류 발생 시

## 원인

.NET 10에서 `blazor.web.js`가 embedded resource에서 static web asset으로 변경됨:
- 파일 크기 76% 감소 (183KB → 43KB)
- 자동 압축 및 fingerprinting 적용
- `UseStaticFiles()` 대신 `MapStaticAssets()` 사용 필요

## 방법

### Step 1: global.json 수정

```json
{
  "sdk": {
    "version": "10.0.100",
    "rollForward": "latestMinor"
  }
}
```

### Step 2: Client.fsproj 수정

```xml
<TargetFramework>net10.0</TargetFramework>
```

### Step 3: Server.fsproj 수정

```xml
<PropertyGroup>
  <TargetFramework>net10.0</TargetFramework>
  <RequiresAspNetWebAssets>true</RequiresAspNetWebAssets>
</PropertyGroup>

<ItemGroup>
  <PackageReference Include="Microsoft.AspNetCore.Components.WebAssembly.Server" Version="10.0.*" />
</ItemGroup>
```

> **중요**: `RequiresAspNetWebAssets`가 없으면 `blazor.web.js`가 404 반환

### Step 4: Startup.fs 수정

**이전 (.NET 8):**
```fsharp
app
    .UseBlazorFrameworkFiles()
    .UseStaticFiles()
    .UseAuthentication()
    .UseRouting()
    .UseAuthorization()
    .UseAntiforgery()
|> ignore
```

**이후 (.NET 10):**
```fsharp
app
    .UseAuthentication()
    .UseRouting()
    .UseAuthorization()
    .UseAntiforgery()
|> ignore

app.MapStaticAssets() |> ignore
```

### Step 5: 클린 빌드

```bash
rm -rf src/*/bin src/*/obj
dotnet build src/MyApp.Server/MyApp.Server.fsproj -c Release
```

### Step 6: 검증

```bash
dotnet run -c Release --urls "http://localhost:5555" &
sleep 5
curl -s http://localhost:5555/_framework/blazor.web.js | head -c 50
```

JavaScript 코드가 반환되면 성공:
```
!function(){"use strict";var e;let t;var n,o;!func
```

HTML이 반환되면 실패 (RequiresAspNetWebAssets 확인 필요):
```
<!DOCTYPE html>
```

## 예시

### Good: .NET 10 설정

```xml
<!-- Server.fsproj -->
<PropertyGroup>
  <TargetFramework>net10.0</TargetFramework>
  <RequiresAspNetWebAssets>true</RequiresAspNetWebAssets>
</PropertyGroup>
```

```fsharp
// Startup.fs
app.MapStaticAssets() |> ignore
app.MapRazorComponents<Index.Page>()
    .AddInteractiveServerRenderMode()
```

### Bad: RequiresAspNetWebAssets 누락

```xml
<!-- blazor.web.js 404 발생 -->
<PropertyGroup>
  <TargetFramework>net10.0</TargetFramework>
  <!-- RequiresAspNetWebAssets 없음! -->
</PropertyGroup>
```

### Bad: UseStaticFiles 사용 (.NET 10에서)

```fsharp
// .NET 10에서 blazor.web.js 서빙 안됨
app
    .UseBlazorFrameworkFiles()
    .UseStaticFiles()
```

## 체크리스트

- [ ] global.json에 .NET 10 지정
- [ ] Client/Server fsproj에 net10.0
- [ ] Server.fsproj에 `RequiresAspNetWebAssets` 추가
- [ ] Package 버전 10.0.* 으로 업데이트
- [ ] `UseBlazorFrameworkFiles().UseStaticFiles()` → `MapStaticAssets()`
- [ ] blazor.web.js가 JavaScript 반환 확인

## 관련 문서

- `fix-dotnet-version-compatibility.md` - .NET 8 다운그레이드 방법
- `setup-bolero-server-side.md` - Bolero 프로젝트 설정

## 참고

- [blazor.web.js not found after migrating to .NET 10 (GitHub Issue #63962)](https://github.com/dotnet/aspnetcore/issues/63962)
- [ASP.NET Core Blazor static files (.NET 10)](https://learn.microsoft.com/en-us/aspnet/core/blazor/fundamentals/static-files?view=aspnetcore-10.0)
- [Bolero 0.24 released](https://fsbolero.io/blog/20241209-bolero-0-24-released)
