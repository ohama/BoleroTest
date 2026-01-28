# Roadmap: Bolero Server-Side Example

## Overview

This roadmap delivers a minimal Bolero server-side rendering example demonstrating the complete client-server data flow. Phase 1 establishes the project foundation, Phase 2 implements the core input-process-response cycle that shows how form data travels from client to server and back.

## Phases

- [x] **Phase 1: Project Setup** - Bootstrap Bolero project and verify build
- [x] **Phase 2: Client-Server Flow** - Implement complete form submission and response cycle

## Phase Details

### Phase 1: Project Setup
**Goal**: Working Bolero server-side project that builds and runs
**Depends on**: Nothing (first phase)
**Requirements**: SETUP-01, SETUP-02
**Success Criteria** (what must be TRUE):
  1. Bolero server-side project exists with correct .NET 10 + F# configuration
  2. Project builds without errors
  3. Project runs and serves a basic page on localhost
**Plans**: 1 plan

Plans:
- [x] 01-01-PLAN.md — Bootstrap Bolero server-side project and verify build/run

### Phase 2: Client-Server Flow
**Goal**: Complete demonstration of client input → server processing → client response
**Depends on**: Phase 1
**Requirements**: UI-01, UI-02, UI-03, UI-04, SRV-01, SRV-02, SRV-03
**Success Criteria** (what must be TRUE):
  1. User can enter name and message in form fields
  2. User can click submit button to send data to server
  3. Server receives form data via Remote Service
  4. Server processes input (generates greeting from name, calculates message length)
  5. User sees processed results displayed on page (greeting text + message length)
**Plans**: 1 plan

Plans:
- [x] 02-01-PLAN.md — Implement GreetingService remote interface and form UI for complete client-server flow

## Progress

| Phase | Plans Complete | Status | Completed |
|-------|----------------|--------|-----------|
| 1. Project Setup | 1/1 | Complete | 2026-01-28 |
| 2. Client-Server Flow | 1/1 | Complete | 2026-01-28 |
