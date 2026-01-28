# Bolero Remote Service 구현

Bolero에서 클라이언트-서버 간 데이터 통신을 구현한다.

## 상황

- 클라이언트에서 서버로 데이터를 보내고 응답을 받고 싶을 때
- 폼 제출 → 서버 처리 → 결과 표시 패턴이 필요할 때

## 방법

### Step 1: 요청/응답 타입 정의 (Client)

`Main.fs`에 데이터 타입을 정의한다:

```fsharp
type GreetingRequest = { name: string; message: string }
type GreetingResponse = { greeting: string; messageLength: int }
```

### Step 2: Remote Service 인터페이스 정의 (Client)

```fsharp
type GreetingService =
    {
        processGreeting: GreetingRequest -> Async<GreetingResponse>
    }
    interface IRemoteService with
        member this.BasePath = "/greeting"
```

### Step 3: Model에 필드 추가 (Client)

```fsharp
type Model =
    {
        // ... 기존 필드
        greetingName: string
        greetingMessage: string
        greetingResult: GreetingResponse option
    }
```

### Step 4: Message 정의 (Client)

```fsharp
type Message =
    // ... 기존 메시지
    | SetGreetingName of string
    | SetGreetingMessage of string
    | SubmitGreeting
    | RecvGreeting of GreetingResponse
```

### Step 5: Update 함수 구현 (Client)

```fsharp
let update greetingService message model =
    match message with
    | SetGreetingName s ->
        { model with greetingName = s }, Cmd.none
    | SetGreetingMessage s ->
        { model with greetingMessage = s }, Cmd.none
    | SubmitGreeting ->
        let req = { name = model.greetingName; message = model.greetingMessage }
        model, Cmd.OfAsync.either greetingService.processGreeting req RecvGreeting Error
    | RecvGreeting resp ->
        { model with greetingResult = Some resp }, Cmd.none
```

### Step 6: Server에서 Handler 구현

`GreetingService.fs` 생성:

```fsharp
namespace MyApp.Server

open Bolero.Remoting.Server
open MyApp

type GreetingService(ctx: IRemoteContext) =
    inherit RemoteHandler<Client.Main.GreetingService>()

    override this.Handler =
        {
            processGreeting = fun req -> async {
                let greeting = sprintf "Hello, %s!" req.name
                let length = req.message.Length
                return { greeting = greeting; messageLength = length }
            }
        }
```

### Step 7: Server에 서비스 등록

`Startup.fs`:

```fsharp
builder.Services.AddBoleroRemoting<GreetingService>() |> ignore
```

### Step 8: HTML 템플릿 작성

`wwwroot/main.html`:

```html
<template id="GreetingForm">
  <h1 class="title">Greeting Form</h1>
  <div class="field">
    <input class="input" bind="${Name}" placeholder="Name" />
  </div>
  <div class="field">
    <input class="input" bind="${Message}" placeholder="Message" />
  </div>
  <button type="button" onclick="${Submit}" class="button is-primary">
    Submit
  </button>
  ${Result}
</template>
```

> **주의**: `<form onsubmit>`이 아닌 `<button onclick>`을 사용한다. form submit은 페이지 리로드를 유발한다.

### Step 9: View 함수 구현

```fsharp
let greetingPage model dispatch =
    Main.GreetingForm()
        .Name(model.greetingName, fun s -> dispatch (SetGreetingName s))
        .Message(model.greetingMessage, fun s -> dispatch (SetGreetingMessage s))
        .Submit(fun _ -> dispatch SubmitGreeting)
        .Result(
            cond model.greetingResult <| function
            | None -> empty()
            | Some r ->
                div { $"Hello {r.greeting}! Length: {r.messageLength}" }
        )
        .Elt()
```

## 예시

### Good: button onclick 사용

```html
<button type="button" onclick="${Submit}">Submit</button>
```

### Bad: form onsubmit 사용 (페이지 리로드됨)

```html
<form onsubmit="${Submit}">
  <button type="submit">Submit</button>
</form>
```

## 체크리스트

- [ ] Request/Response 타입 정의
- [ ] IRemoteService 인터페이스 구현
- [ ] Server에 RemoteHandler 구현
- [ ] Startup.fs에 서비스 등록
- [ ] HTML에서 `button onclick` 사용 (form submit 아님)

## 관련 문서

- `setup-bolero-server-side.md` - 프로젝트 설정
