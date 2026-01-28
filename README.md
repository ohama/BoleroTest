# BoleroTest

F# + Bolero를 사용한 Server-Side Rendering 웹 애플리케이션 예제.

클라이언트에서 입력한 데이터가 서버로 전송되고, 서버에서 처리된 결과가 다시 클라이언트에 표시되는 흐름을 보여준다.

## 기능

- **Greeting Form**: 이름과 메시지를 입력하면 서버에서 인사말 생성 + 메시지 길이 계산
- **Counter**: 간단한 카운터 (Elmish 패턴 데모)
- **Data**: 서버 데이터 조회 (인증 필요)

## 기술 스택

- **F#** + **Bolero 0.24**
- **.NET 8.0** (필수 - .NET 10과 호환되지 않음)
- **Blazor Server** (Server-Side Rendering)
- **Elmish** (MVU 패턴)

---

## 서버 설치 (Ubuntu 24.04)

### 1. .NET 8.0 SDK 설치

```bash
# Microsoft 패키지 저장소 추가
wget https://packages.microsoft.com/config/ubuntu/24.04/packages-microsoft-prod.deb -O packages-microsoft-prod.deb
sudo dpkg -i packages-microsoft-prod.deb
rm packages-microsoft-prod.deb

# 패키지 목록 업데이트 및 SDK 설치
sudo apt-get update
sudo apt-get install -y dotnet-sdk-8.0

# 설치 확인
dotnet --list-sdks
# 출력: 8.0.xxx [/usr/share/dotnet/sdk]
```

### 2. 프로젝트 클론

```bash
git clone <repository-url> BoleroTest
cd BoleroTest
```

### 3. 빌드

```bash
dotnet build src/BoleroTest.Server/BoleroTest.Server.fsproj -c Release
```

### 4. 실행

```bash
cd src/BoleroTest.Server
dotnet run -c Release --urls "http://0.0.0.0:5555"
```

> **Note**: `0.0.0.0`으로 바인딩해야 외부에서 접속 가능

### 5. 방화벽 설정 (필요시)

```bash
sudo ufw allow 5555/tcp
```

### 6. 백그라운드 실행 (선택)

```bash
# systemd 서비스로 등록하거나 nohup 사용
nohup dotnet run -c Release --urls "http://0.0.0.0:5555" > /var/log/bolerotest.log 2>&1 &
```

---

## 내 PC에서 테스트

서버가 실행 중이면 브라우저에서 접속:

```
http://<서버-IP>:5555
```

### 테스트 페이지

| URL | 설명 |
|-----|------|
| `http://<서버-IP>:5555/` | 홈 |
| `http://<서버-IP>:5555/greeting` | Greeting Form (메인 기능) |
| `http://<서버-IP>:5555/counter` | Counter |
| `http://<서버-IP>:5555/data` | Data (로그인 필요) |

### Greeting Form 테스트

1. `http://<서버-IP>:5555/greeting` 접속
2. **Name** 필드에 이름 입력 (예: "홍길동")
3. **Message** 필드에 메시지 입력 (예: "안녕하세요")
4. **Submit** 버튼 클릭
5. 결과 확인:
   - `Hello, 홍길동!`
   - `Your message has 5 characters.`

---

## 로컬 개발

### 요구사항

- .NET 8.0 SDK

### 실행

```bash
cd src/BoleroTest.Server
dotnet run --urls "http://localhost:5555"
```

브라우저에서 `http://localhost:5555` 접속

### 빌드만

```bash
dotnet build src/BoleroTest.Server/BoleroTest.Server.fsproj
```

---

## 프로젝트 구조

```
BoleroTest/
├── src/
│   ├── BoleroTest.Client/           # 클라이언트 (UI)
│   │   ├── Main.fs                  # Elmish 앱, 모델, 뷰
│   │   ├── wwwroot/
│   │   │   └── main.html            # HTML 템플릿
│   │   └── BoleroTest.Client.fsproj
│   └── BoleroTest.Server/           # 서버
│       ├── Startup.fs               # 서버 설정
│       ├── Index.fs                 # 루트 페이지
│       ├── GreetingService.fs       # Greeting API
│       ├── BookService.fs           # Book API
│       └── BoleroTest.Server.fsproj
├── docs/
│   └── howto/                       # 개발 가이드
├── global.json                      # SDK 버전 고정 (8.0)
└── README.md
```

---

## 문제 해결

### blazor.web.js 404 오류

**증상**: 버튼 클릭해도 반응 없음, 콘솔에 `Unexpected token '<'` 오류

**원인**: .NET 10 사용 시 Bolero 0.24와 호환되지 않음

**해결**: .NET 8.0 사용 확인
```bash
dotnet --version
# 8.0.xxx 이어야 함
```

### 외부에서 접속 불가

**확인 사항**:
1. `--urls "http://0.0.0.0:5555"` 옵션으로 실행했는지
2. 방화벽에서 5555 포트 열렸는지
3. 서버 IP 주소가 맞는지

```bash
# 서버에서 확인
curl http://localhost:5555
# 성공하면 HTML 반환

# 포트 리스닝 확인
ss -tlnp | grep 5555
```

---

## 관련 문서

- [docs/howto/setup-bolero-server-side.md](docs/howto/setup-bolero-server-side.md) - 프로젝트 설정
- [docs/howto/implement-bolero-remote-service.md](docs/howto/implement-bolero-remote-service.md) - Remote Service 구현
- [docs/howto/fix-dotnet-version-compatibility.md](docs/howto/fix-dotnet-version-compatibility.md) - 버전 호환성 문제
