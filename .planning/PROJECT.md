# Bolero Server-Side Example

## What This Is

Bolero를 사용한 서버 사이드 렌더링 예제 애플리케이션. WASM 없이 클라이언트-서버 간 데이터 왕복 흐름을 보여주는 학습용 프로젝트. F# MVU 패턴으로 폼 입력을 서버에서 처리하고 결과를 반환한다.

## Core Value

**클라이언트 입력 → 서버 처리 → 클라이언트 응답의 전체 흐름을 명확하게 보여준다.**

## Requirements

### Validated

(None yet — ship to validate)

### Active

- [ ] 이름과 메시지를 입력하는 폼 UI
- [ ] 폼 제출 시 서버로 데이터 전송
- [ ] 서버에서 입력값 가공 (인사말 + 메시지 길이 계산)
- [ ] 가공된 결과를 클라이언트에 표시

### Out of Scope

- WASM 클라이언트 — 서버 사이드만 사용
- 데이터베이스 연동 — 순수 요청/응답 예제
- 인증/보안 — 학습용 예제이므로 제외
- 스타일링/CSS — 기능 동작에 집중

## Context

- Bolero: F#으로 웹 UI를 만드는 프레임워크 (Blazor 기반)
- MVU (Model-View-Update) 패턴 사용
- Server-Side 모드: 모든 로직이 서버에서 실행되고 SignalR로 UI 업데이트
- .NET 10 기반

## Constraints

- **Tech stack**: Bolero + F# + .NET 10 — 사용자 요청
- **No WASM**: 서버 사이드 렌더링만 — 명시적 요청
- **Scope**: 최소한의 예제 — 학습 목적

## Key Decisions

| Decision | Rationale | Outcome |
|----------|-----------|---------|
| Server-Side Bolero | WASM 없이 서버 왕복 데모 | — Pending |
| 이름 + 메시지 폼 | 간단하면서 의미있는 입력 예제 | — Pending |

---
*Last updated: 2026-01-28 after initialization*
