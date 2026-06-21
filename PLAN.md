# YK.LanguageLearn — Project Plan

> Language-learning website — Blazor Server, .NET 10, Clean Architecture, PostgreSQL, Roundhouse, Docker.
> **UI language: Vietnamese** (the learner's native language). This plan document itself is written in English.

---

## 1. Architecture Overview

**Architecture:** Clean Architecture (Onion) + Repository + UnitOfWork + DI via interfaces (no statics, no direct `DbContext` usage in upper layers) + MediatR (CQRS) + FluentValidation.

```
                ┌─────────────────────────┐
                │   YK.Presentation         │  Blazor Server (Razor Components, Pages)
                │   (UI, Components, JS)    │
                └───────────▲──────────────┘
                            │ depends on
                ┌───────────┴──────────────┐
                │   YK.Application           │  CQRS (Commands/Queries), MediatR Handlers,
                │   (Use Cases, DTOs, Rules) │  FluentValidation, Interfaces (IRepository, IUnitOfWork)
                └───────────▲──────────────┘
                            │ depends on
                ┌───────────┴──────────────┐
                │   YK.Domain                │  Entities, Value Objects, Enums, Domain Events,
                │   (no dependencies)        │  Specifications (no infra, no EF)
                └───────────▲──────────────┘
                            │ implemented by
                ┌───────────┴──────────────┐
                │   YK.Infrastructure        │  EF Core (Npgsql) for QUERIES only (no migrations),
                │                            │  Repository/UnitOfWork impl, external services
                │                            │  (Dictionary API, TTS, File storage), Identity
                └───────────────────────────┘

      ┌─────────────────────────┐      ┌──────────────────────────┐
      │   YK.Migration             │      │   YK.SharedKernel /        │
      │   (Roundhouse console)     │      │   YK.Common (cross-cutting │
      │   Scripts/SeedData/        │      │   helpers: UUIDv7 gen,     │
      │   SampleData                │      │   Result<T>, Guard, etc.)  │
      └─────────────────────────┘      └──────────────────────────┘
```

> Note: EF Core is **only** used to map entities ⇄ tables and to query data (Code-First mapping; `HasNoKey()` is not needed since we manage the schema ourselves). `dotnet ef migrations` is **never** used — all DDL/DML is owned by Roundhouse. At startup, EF's `EnsureCreated`/`Migrate` is **completely disabled**; EF only needs mappings that match the schema Roundhouse already created.

### 1.1. Mandatory Principles
- **No static classes holding state**, no Service Locator. Everything is injected via constructor (interface-based).
- **No** `DbContext` is ever exposed outside `YK.Infrastructure`. The Application layer only knows `IRepository<T>`, `IUnitOfWork`, and specialized interfaces (`IWordRepository`, `IUserStatisticsQuery`, …).
- **CQRS**: each use case = 1 `Command`/`Query` + 1 `Handler` + 1 `Validator` (FluentValidation) + 1 result DTO.
- **MediatR Pipeline Behaviors**: `ValidationBehavior`, `LoggingBehavior`, `UnitOfWorkBehavior` (auto SaveChanges after a successful Command), `ExceptionHandlingBehavior`.
- **UUIDv7** for every primary key (`Guid`), generated at the Domain/Application layer via `IIdGenerator` (wraps `Guid.CreateVersion7()` per RFC 9562) — **never** call `Guid.NewGuid()` directly scattered across the codebase.
- **Repository pattern**: generic `IRepository<TEntity>` (Add/Update/Remove/GetByIdAsync/ListAsync(spec)) plus specialized repositories for complex queries (e.g. `IVocabularyRepository.GetWordsForReviewAsync(...)`).
- **UnitOfWork**: `IUnitOfWork.SaveChangesAsync()` — transaction boundary decided by the MediatR pipeline or the handler.
- **Specification pattern** (optional, advanced) to avoid leaking `IQueryable` outside Infrastructure.

---

## 2. Solution Structure & Naming (prefix `YK.`)

```
YK.LanguageLearn.sln
│
├── src/
│   ├── YK.Domain/                         # Entities, Enums, Value Objects, Domain Events, Exceptions
│   ├── YK.Application/                    # CQRS, Interfaces, DTOs, Validators, Mapping (Mapster/AutoMapper)
│   ├── YK.Infrastructure/                 # EF Core DbContext (mapping-only), Repositories, UoW,
│   │                                       # External services (Dictionary API, TTS, FileStorage), Identity
│   ├── YK.Infrastructure.Persistence/      # (optional split) DbContext + Configurations + Repositories
│   ├── YK.Presentation/                   # Blazor Server App (host), Components, Pages, wwwroot
│   ├── YK.Migration/                      # Roundhouse console app + SQL scripts (NO EF Migrations)
│   └── YK.SharedKernel/                   # IIdGenerator (UUIDv7), Result<T>, Guard, PagedList, Constants
│
├── tests/
│   ├── YK.Domain.Tests/
│   ├── YK.Application.Tests/
│   ├── YK.Infrastructure.Tests/
│   └── YK.Presentation.Tests/             # bUnit for component testing
│
├── docker/
│   ├── Dockerfile.app
│   ├── Dockerfile.migration
│   └── docker-compose.yml
│
├── .env.example
├── .dockerignore
└── PLAN.md
```

### 2.1. Project References
```
YK.Domain            -> (no dependencies)
YK.SharedKernel       -> (no dependencies, or BCL only)
YK.Application        -> YK.Domain, YK.SharedKernel
YK.Infrastructure     -> YK.Application, YK.Domain, YK.SharedKernel
YK.Presentation       -> YK.Application, YK.Infrastructure (only at Composition Root/Program.cs for DI), YK.SharedKernel
YK.Migration          -> YK.SharedKernel (only to read connection string/constants if needed)
```

---

## 3. Domain Model (Core Entities)

All entities inherit `BaseEntity` (Id: `Guid` UUIDv7, `CreatedAtUtc`, `CreatedBy`, `UpdatedAtUtc`, `UpdatedBy`, `IsDeleted` — soft delete).

| Entity | Description |
|---|---|
| `AppUser` (extended ASP.NET Identity) | User account, linked via `UserId` |
| `Language` | Id, `Code` (en/zh/ja…), `Name`, `NativeName`, `FlagEmoji`, `IsActive` |
| `Category` | Id, `LanguageId` (nullable if shared across languages), `Name`, `Icon`, `ParentCategoryId` (for hierarchy) |
| `WordType` | Part of speech (combobox): Noun, Verb, Adjective... (labels shown in Vietnamese on the UI) |
| `Word` | Id, `LanguageId`, `CategoryId`, `Text`, `Ipa`, `AudioFilePath`, `ImageFilePath`, `Note`, `CreatedByUserId` |
| `WordMeaning` | Id, `WordId`, `WordTypeId`, `MeaningVi` (Vietnamese meaning, multiple entries, added via a "+" icon) |
| `WordExampleSentence` | Id, `WordId`, `SentenceText`, `SentenceMeaningVi` |
| `UserWordProgress` | Id, `UserId`, `WordId`, `Status` (`NotLearned`/`Learning`/`Learned`/`Known`), `IsMarkedKnown`, `SrsLevel`, `NextReviewAtUtc`, `LastReviewedAtUtc`, `CorrectStreak` |
| `ReviewSession` | Id, `UserId`, `Mode` (Flashcard/Quiz/TypeAnswer), `SubMode`, `WordCount`, `StartedAtUtc`, `FinishedAtUtc`, `ScorePercent` |
| `ReviewSessionItem` | Id, `ReviewSessionId`, `WordId`, `IsCorrect`, `UserAnswer`, `AnsweredAtUtc` |
| `GrammarTopic` | Id, `LanguageId`, `Title`, `Explanation`, `Note` |
| `SentenceStructure` | Id, `LanguageId`, `GrammarTopicId` (nullable), `StructurePattern` (e.g. "S + have no + N"), `MeaningVi` |
| `SentenceStructureExample` | Id, `SentenceStructureId`, `ExampleText`, `MeaningVi` |
| `UserGrammarProgress` | Same idea as `UserWordProgress`, applied to `GrammarTopic`/`SentenceStructure` |
| `Test` | Id, `UserId`, `LanguageId`, `QuestionCount`, `DurationSeconds`, `ScorePercent`, `StartedAtUtc`, `FinishedAtUtc` |
| `TestQuestion` | Id, `TestId`, `QuestionType` (Word/Grammar/SentenceStructure), `RefId`, `Choices(json)`, `CorrectAnswer`, `UserAnswer`, `IsCorrect` |
| `UserSettings` | Id, `UserId`, `DefaultTestQuestionCount=15`, `DefaultTestDurationSeconds=300`, `CurrentLearningLanguageId` |
| `ChineseRadical` | Id, `RadicalChar`, `StrokeCount` (1–17, 214 radicals total), `MeaningVi`, `PinYin` |
| `RadicalExampleWord` | Id, `RadicalId`, `WordText`, `MeaningVi` |
| `UserRadicalPractice` | Id, `UserId`, `RadicalId`, `Status`, `LastPracticedAtUtc` |
| `StrokeDrawingAttempt` | Id, `UserId`, `RadicalId` or `WordId`, `StrokeDataJson` (drawn coordinates), `Score`, `AttemptedAtUtc` |
| `DailyStudyStat` | Id, `UserId`, `Date`, `MinutesStudied`, `NewWordsLearned` (used by Dashboard charts, aggregated via a background job or computed real-time) |

### 3.1. Value Objects / Enums
- `WordStatus` enum: `NotLearned, Learning, Learned, Known`
- `ReviewMode` enum: `Flashcard, Quiz, TypeAnswer`
- `TypeAnswerSubMode` enum: `WordToVi, ViToWord, SoundOrIpaToWord`
- `QuestionType` enum: `Word, Grammar, SentenceStructure`

---

## 4. Application Layer (CQRS)

Organized by **feature folder**, each feature has `Commands/` and `Queries/`:

```
YK.Application/
├── Common/
│   ├── Interfaces/        (IRepository<T>, IUnitOfWork, IWordRepository, IFileStorageService,
│   │                        IDictionaryApiService, ITextToSpeechService, ICurrentUserService,
│   │                        IIdGenerator, IDateTimeProvider)
│   ├── Behaviors/         (ValidationBehavior, UnitOfWorkBehavior, LoggingBehavior)
│   ├── Mappings/          (Mapster IRegister or AutoMapper Profile)
│   └── Models/            (Result<T>, PagedResult<T>, ErrorCodes)
│
├── Languages/
│   ├── Commands/CreateLanguage, UpdateLanguage
│   └── Queries/GetActiveLanguages, GetLanguageById
│
├── Categories/ (Commands: Create/Update/Delete, Queries: GetByLanguage)
│
├── Words/
│   ├── Commands/CreateWord, UpdateWord, DeleteWord, MarkWordAsKnown,
│   │            AutoFetchIpaAndAudio (calls external service, stores file)
│   └── Queries/GetWordsByCategory, GetWordDetail, SearchWords
│
├── Review/
│   ├── Commands/StartReviewSession, SubmitReviewAnswer, FinishReviewSession
│   └── Queries/GetWordsForReview (priority order: NotLearned > Learning > Learned, excluding Known)
│
├── Grammars/ (Commands/Queries for GrammarTopic + SentenceStructure)
│
├── Tests/
│   ├── Commands/CreateTest (randomly generates questions based on config), SubmitTestAnswer, FinishTest
│   └── Queries/GetTestResult, GetUserTestHistory
│
├── Radicals/
│   ├── Commands/SubmitStrokeDrawingAttempt, MarkRadicalPracticed
│   └── Queries/GetRadicalsByStroke, GetRadicalQuiz
│
├── Statistics/
│   └── Queries/GetDailyStudyTime, GetWordStatusDistribution, GetExamScoreHistogram
│
└── Users/ (Settings, custom Identity-related commands if needed)
```

### 4.1. Example Flow — "Auto-load IPA + audio when the word input loses focus"
1. The Blazor component listens for `@onfocusout` on the "Word" input.
2. It sends `Command: AutoFetchPronunciationCommand(WordText, LanguageCode)`.
3. The handler calls `IDictionaryApiService` (Infrastructure):
   - If `LanguageCode == "en"` → call `https://api.dictionaryapi.dev/api/v2/entries/en/{word}`, extract `phonetic` (IPA) + `audio` URL → download the file and store it at `wwwroot/uploads/audio/{guid}.mp3`.
   - If `zh`/`ja` → no stable free IPA API exists → return empty, and the front end calls the **Web Speech API** (`speechSynthesis`, JS interop) for direct pronunciation playback (no file needs to be stored), or lets the user record audio manually or type the IPA/Pinyin/Furigana by hand.
4. The `Result { Ipa, AudioFilePath }` is returned to the front end to populate the form (the user can still edit it manually).

---

## 5. Infrastructure Layer

```
YK.Infrastructure/
├── Persistence/
│   ├── ApplicationDbContext.cs        # mapping only, NO migrations
│   ├── Configurations/                # IEntityTypeConfiguration<T> for each entity
│   ├── Repositories/                  # GenericRepository<T>, WordRepository, ReviewRepository...
│   └── UnitOfWork.cs
│
├── ExternalServices/
│   ├── DictionaryApiService.cs        # HttpClient -> dictionaryapi.dev (Polly retry/fallback)
│   ├── WebSpeechFallbackService.cs    # metadata telling the front end to use the Web Speech API (zh/ja)
│   └── FileStorageService.cs          # save/read files under wwwroot/uploads (IFileStorageService)
│
├── Identity/
│   ├── ApplicationUser.cs (ASP.NET Core Identity IdentityUser<Guid>)
│   └── CurrentUserService.cs
│
├── Common/
│   ├── UuidV7Generator.cs             # implements IIdGenerator (RFC 9562 UUIDv7)
│   └── SystemDateTimeProvider.cs
│
└── DependencyInjection.cs             # AddInfrastructure(IServiceCollection, IConfiguration)
```

> `ApplicationDbContext` is registered with Npgsql, and `Database.Migrate()`/`EnsureCreated()` are **never** called in `Program.cs`. The schema is entirely owned by the Roundhouse migration project, run before the app starts (enforced by service ordering in `docker-compose.yml`: `db` → `migrate` (runs to completion & exits 0) → `app`).

### 5.1. UUIDv7 Generator (example interface)
```csharp
// YK.SharedKernel
public interface IIdGenerator
{
    Guid NewId();
}

// YK.Infrastructure.Common
public sealed class UuidV7Generator : IIdGenerator
{
    public Guid NewId() => Guid.CreateVersion7(); // built into .NET 9+/10 BCL
}
```
> .NET 9 and later already provide `Guid.CreateVersion7()` in the BCL — no external library required.

---

## 6. Database Schema & Roundhouse Migration (`YK.Migration`)

### 6.1. Console Project Structure
```
YK.Migration/
├── YK.Migration.csproj           # console app invoking the RoundhousE library (or rh.exe CLI via Docker image)
├── Program.cs                    # configures the RoundhousE Migrator (NuGet: roundhouse)
├── rh.json / appsettings.json    # ConnectionString, Database name, Environment
└── db/
    ├── Scripts/                  # DDL: schema, tables, indexes, FKs, views, functions (run once, numbered 001_, 002_...)
    │   ├── 001_create_schema.sql
    │   ├── 002_create_table_languages.sql
    │   ├── 003_create_table_categories.sql
    │   ├── 004_create_table_word_types.sql
    │   ├── 005_create_table_words.sql
    │   ├── 006_create_table_word_meanings.sql
    │   ├── 007_create_table_word_example_sentences.sql
    │   ├── 008_create_table_user_word_progress.sql
    │   ├── 009_create_table_review_sessions.sql
    │   ├── 010_create_table_grammar_topics.sql
    │   ├── 011_create_table_sentence_structures.sql
    │   ├── 012_create_table_tests.sql
    │   ├── 013_create_table_chinese_radicals.sql
    │   ├── 014_create_table_user_settings.sql
    │   ├── 015_create_indexes.sql
    │   └── 999_create_aspnet_identity_tables.sql
    ├── SeedData/                  # Mandatory system data (idempotent, MERGE/UPSERT)
    │   ├── 001_seed_languages.sql         # default en, zh, ja + flag emoji
    │   ├── 002_seed_word_types.sql        # Noun, Verb, Adjective, etc.
    │   ├── 003_seed_categories_default.sql
    │   ├── 004_seed_chinese_radicals_214.sql   # 214 radicals + Vietnamese meanings
    │   └── 005_seed_default_admin_user.sql
    └── SampleData/                # Demo/dev sample data (NOT run in Production if env=Prod)
        ├── 001_sample_words_en.sql
        ├── 002_sample_words_zh.sql
        ├── 003_sample_grammar_topics.sql
        └── 004_sample_sentence_structures.sql
```

> RoundhousE's default convention includes folders such as `Up`, `Functions`, `Views`, `Sprocs`, `Indexes`, `Permissions`, `BeforeMigration`, `AfterMigration`, `RunFirstAfterUp`, `RunBeforeUp`, etc. As required, we **only use 3 custom folders**: `Scripts` (equivalent to `Up`, DDL), `SeedData`, and `SampleData`, configuring the Roundhouse migrator (`ConfigurationPropertyHolder.CustomCreateScripts` / `EnvironmentName`) to **run in this fixed order: Scripts → SeedData → SampleData**, and set `Environment` so that `SampleData` is **skipped when `ASPNETCORE_ENVIRONMENT=Production`** (using the `/* Environment:local,staging */` comment syntax supported by RoundhousE).

### 6.2. Run Command (Program.cs using the RoundhousE .NET API)
```csharp
var migrator = new RoundhouseMigrationRunner(new FileSystemAccess(), new Logger())
    .WithConnectionString(connectionString)
    .WithSqlFilesDirectory("db")
    .WithCustomFolder("Scripts", order: 1)
    .WithCustomFolder("SeedData", order: 2)
    .WithCustomFolder("SampleData", order: 3, environmentFilter: env)
    .Run();
```
*(API names are illustrative — implement based on the actual `roundhouse` NuGet package version in use, using `ConfigurationPropertyHolder` + `RunUnattended()`.)*

### 6.3. Idempotency
- Every script under `Scripts/` uses `CREATE TABLE IF NOT EXISTS`, `CREATE INDEX IF NOT EXISTS`.
- Every script under `SeedData/` and `SampleData/` uses `INSERT ... ON CONFLICT (id) DO NOTHING` or `MERGE`.
- RoundhousE tracks each file by checksum in a `_ReplayableMigrations` / `_Scripts` table to avoid unnecessary re-runs (unless a file changes → "modified script" warning; system data scripts in `SeedData`/`SampleData` can be configured to allow replay when re-sync is needed).

---

## 7. Features by Module (mapped to the Vietnamese UI)

### 7.1. Multi-user Authentication
- ASP.NET Core Identity (Guid key) + Blazor Server `AuthenticationStateProvider`.
- Pages: **Login**, **Register**, **Forgot Password**, **Profile**.
- Roles: `User`, `Admin` (Admin manages system-level Languages/Categories/Radicals).

### 7.2. Dashboard (`/dashboard`)
- **"Language being learned"** combobox: shows flag emoji 🇬🇧/🇨🇳/🇯🇵 + name (displayed in Vietnamese, e.g. "Tiếng Anh", "Tiếng Trung", "Tiếng Nhật") — loaded from the `Languages` table (DB), not hardcoded.
- **Line chart**: daily study time (minutes) — last 7/30 days.
- **Pie chart**: word counts by status — New/Not Learned, Learning, Learned, Already Known — for the selected language.
- **Histogram**: distribution of test scores.
- Charting library: dedicated Blazor charting component (recommended: `Blazor-ApexCharts` NuGet — lightweight JS interop, good line/pie/bar support; alternatives: ChartJs.Blazor, Plotly.Blazor).

### 7.3. Language Management (`/languages`)
- Default seed: 🇬🇧 English (en), 🇨🇳 中文 (zh), 🇯🇵 日本語 (ja).
- CRUD to add a new language (Admin): language code, display name, flag emoji/icon, active status.
- The "choose learning language" combobox uses a shared, reusable `LanguageSelector.razor` component across the site.

### 7.4. Vocabulary Categories (`/categories`)
- CRUD for categories (Hobby, Farm, Season, …), per language or shared.
- Supports a parent-child hierarchy if needed for future expansion.

### 7.5. Add New Word (`/words/create`)
Form fields:
- **Word** — text input.
- **IPA** + **🔊 speaker icon** for pronunciation — auto-filled on `onfocusout` of the Word field (triggers `AutoFetchPronunciationCommand`).
- **Word type** (combobox: Noun/Verb/Adjective/Adverb/Preposition...) — loaded from `WordType`, labels shown in Vietnamese.
- **Vietnamese meaning(s)** — a list; a **"+" icon** lets the user add more meanings (each meaning can have its own word type if needed).
- **Example sentence(s)** — a list; users can add multiple sentences (original text + Vietnamese translation).
- **Illustration image** — upload, stored at `wwwroot/uploads/words/{guid}.{ext}`, path saved in DB.
- **Note** — free-text area.
- **"Already known" checkbox** (`IsMarkedKnown`) — immediately sets status to `Known` upon creation, removing it from the priority review queue.

### 7.6. Vocabulary Review (`/review`)
Pre-session configuration:
- Number of words to review: numeric input, **default 10**.
- Mode selection:
  1. **Flashcard** — flip card: front side (Word + IPA + pronunciation button), back side (Vietnamese meaning).
  2. **Quiz** — 4 multiple-choice answers.
  3. **Type Answer**, with a selectable sub-mode:
     - Word → Vietnamese
     - Vietnamese → Word
     - Sound/IPA → Word
- After finishing: show a **detailed description for each word** (correct/incorrect, meaning, examples).
- **Word loading priority** for review, in order: `NotLearned` → `Learning` → excluding `Known` (only pull in `Learned`/`Known` words if there aren't enough `NotLearned`+`Learning` words to fill the requested count).

### 7.7. Grammar Learning (`/grammar`)
- Add a grammar topic (`GrammarTopic`): title, explanation, notes.
- Review grammar topics using a flashcard/quiz mode similar to vocabulary review.

### 7.8. Sentence Structures (`/sentence-structures`)
Add form:
- **Sentence structure** (e.g. `S + have no + N`).
- **Meaning** (Vietnamese).
- **Examples** — can **add multiple examples** ("+" icon), each with original sentence + Vietnamese meaning.
- A **Sentence Structure Review** page, similar to flashcard/quiz.

### 7.9. Create a Test (`/tests/create`)
- Configuration: **number of questions** (default 15), **duration** (default 300 seconds) — stored in `UserSettings`, overridable per test creation.
- Randomly mixes questions from: Vocabulary (4-choice), Grammar, Sentence Structures — filtered by the language being learned.
- Countdown timer (JS interop), auto-submits when time runs out.
- Results page: score, per-question correct/incorrect breakdown.

### 7.10. Chinese Radicals (`/radicals`) — shown only when the learning language is Chinese/Japanese (Kanji shares the same Han radicals)
- List of all **214 radicals**, grouped by **stroke count** (1 stroke, 2 strokes, ..., 17 strokes) — filterable via combobox/tabs.
- Each radical: character, **Vietnamese meaning**, **example word(s)** + Vietnamese meaning.
- **Stroke practice**: an HTML5 canvas (JS interop) lets the user draw each stroke in the correct order, with simple matching (stroke order + direction) for an approximate score.
- **Radical quiz**: multiple-choice on meaning/stroke count/character shape.

### 7.11. User Settings (`/settings`)
- Default question count & duration for tests.
- Current learning language.
- Change password, account info.

---

## 8. Pronunciation & IPA Data Sources

| Language | IPA | Audio |
|---|---|---|
| English (en) | `https://api.dictionaryapi.dev/api/v2/entries/en/{word}` — `phonetic`/`phonetics[].text` field | `phonetics[].audio` (mp3), downloaded and stored locally |
| Chinese (zh) | Manual entry (Pinyin) — fallback | **Web Speech API** (`window.speechSynthesis`, `lang='zh-CN'`) via JS interop, no file stored |
| Japanese (ja) | Manual entry (Furigana/Romaji) — fallback | **Web Speech API** (`lang='ja-JP'`) via JS interop |

- `IDictionaryApiService` (Infrastructure) uses `HttpClientFactory` + **Polly** (3 retries, timeout, circuit breaker) — if the API errors out or the word isn't found, it returns `null` and the front end allows manual entry.
- JS interop module `pronunciation.js`:
  ```js
  export function speak(text, lang) {
      const u = new SpeechSynthesisUtterance(text);
      u.lang = lang; // 'zh-CN' | 'ja-JP' | 'en-US'
      window.speechSynthesis.speak(u);
  }
  ```

---

## 9. Image/Audio File Storage

- Physical storage: `wwwroot/uploads/{words|radicals|avatars}/yyyy/MM/{uuid}.{ext}`.
- The DB stores only the **relative path** (e.g. `uploads/words/2026/06/0190xxxx.mp3`), never an absolute path.
- `IFileStorageService`:
  ```csharp
  public interface IFileStorageService
  {
      Task<string> SaveAsync(Stream content, string subFolder, string fileExtension, CancellationToken ct);
      Task DeleteAsync(string relativePath, CancellationToken ct);
      string GetPublicUrl(string relativePath);
  }
  ```
- In Docker deployments, mount a **volume** for `wwwroot/uploads` so data persists across container restarts (see Docker section).
- File type restrictions (jpg/png/webp for images, mp3/wav for audio) and size limits (e.g. 5MB), validated via FluentValidation at the Command level.

---

## 10. Docker

### 10.1. `docker/Dockerfile.app` (YK.Presentation)
```dockerfile
# syntax=docker/dockerfile:1
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ["YK.LanguageLearn.sln", "./"]
COPY ["src/YK.Domain/YK.Domain.csproj", "src/YK.Domain/"]
COPY ["src/YK.SharedKernel/YK.SharedKernel.csproj", "src/YK.SharedKernel/"]
COPY ["src/YK.Application/YK.Application.csproj", "src/YK.Application/"]
COPY ["src/YK.Infrastructure/YK.Infrastructure.csproj", "src/YK.Infrastructure/"]
COPY ["src/YK.Presentation/YK.Presentation.csproj", "src/YK.Presentation/"]
RUN dotnet restore "src/YK.Presentation/YK.Presentation.csproj"
COPY . .
WORKDIR /src/src/YK.Presentation
RUN dotnet publish -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
RUN groupadd -r appgroup && useradd -r -g appgroup appuser
COPY --from=build /app/publish .
RUN mkdir -p /app/wwwroot/uploads && chown -R appuser:appgroup /app
USER appuser
EXPOSE 8080
ENTRYPOINT ["dotnet", "YK.Presentation.dll"]
```

### 10.2. `docker/Dockerfile.migration` (YK.Migration — Roundhouse)
```dockerfile
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ["src/YK.Migration/YK.Migration.csproj", "src/YK.Migration/"]
COPY ["src/YK.SharedKernel/YK.SharedKernel.csproj", "src/YK.SharedKernel/"]
RUN dotnet restore "src/YK.Migration/YK.Migration.csproj"
COPY . .
WORKDIR /src/src/YK.Migration
RUN dotnet publish -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/runtime:10.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
COPY src/YK.Migration/db ./db
ENTRYPOINT ["dotnet", "YK.Migration.dll"]
```

### 10.3. `docker/docker-compose.yml`
```yaml
name: yk-languagelearn

services:
  db:
    image: postgres:16-alpine
    container_name: yk-db
    restart: unless-stopped
    environment:
      POSTGRES_DB: ${POSTGRES_DB}
      POSTGRES_USER: ${POSTGRES_USER}
      POSTGRES_PASSWORD: ${POSTGRES_PASSWORD}
    ports:
      - "${POSTGRES_PORT:-5432}:5432"
    volumes:
      - yk_pgdata:/var/lib/postgresql/data
    healthcheck:
      test: ["CMD-SHELL", "pg_isready -U ${POSTGRES_USER} -d ${POSTGRES_DB}"]
      interval: 5s
      timeout: 5s
      retries: 10

  migrate:
    build:
      context: ..
      dockerfile: docker/Dockerfile.migration
    container_name: yk-migrate
    depends_on:
      db:
        condition: service_healthy
    environment:
      ConnectionStrings__Default: "Host=db;Port=5432;Database=${POSTGRES_DB};Username=${POSTGRES_USER};Password=${POSTGRES_PASSWORD}"
      ASPNETCORE_ENVIRONMENT: ${ASPNETCORE_ENVIRONMENT:-Development}
    restart: "no"

  app:
    build:
      context: ..
      dockerfile: docker/Dockerfile.app
    container_name: yk-app
    depends_on:
      migrate:
        condition: service_completed_successfully
    environment:
      ConnectionStrings__Default: "Host=db;Port=5432;Database=${POSTGRES_DB};Username=${POSTGRES_USER};Password=${POSTGRES_PASSWORD}"
      ASPNETCORE_ENVIRONMENT: ${ASPNETCORE_ENVIRONMENT:-Development}
      ASPNETCORE_URLS: "http://+:8080"
    ports:
      - "${APP_PORT:-8080}:8080"
    volumes:
      - yk_uploads:/app/wwwroot/uploads
    restart: unless-stopped

volumes:
  yk_pgdata:
  yk_uploads:
```

### 10.4. `.env.example`
```env
# Postgres
POSTGRES_DB=yk_languagelearn
POSTGRES_USER=yk_user
POSTGRES_PASSWORD=ChangeMe_StrongPassword!
POSTGRES_PORT=5432

# App
APP_PORT=8080
ASPNETCORE_ENVIRONMENT=Development

# External APIs
DICTIONARY_API_BASE_URL=https://api.dictionaryapi.dev/api/v2/entries
```

### 10.5. `.dockerignore`
```
**/bin/
**/obj/
**/.vs/
**/.vscode/
**/node_modules/
**/wwwroot/uploads/*
!**/wwwroot/uploads/.gitkeep
**/*.user
.env
.git/
.gitignore
**/TestResults/
```

---

## 11. System Startup Pipeline (required order)
1. The `db` container starts and waits for the PostgreSQL healthcheck to pass.
2. The `migrate` container runs Roundhouse: **Scripts → SeedData → SampleData** (SampleData is skipped when `ASPNETCORE_ENVIRONMENT=Production`), exits with code 0 on success.
3. The `app` container only starts after `migrate` has completed successfully (`condition: service_completed_successfully`).
4. The Blazor Server app connects to the DB **only to read/write data**, never to touch the schema.

---

## 12. Expected NuGet Packages / Libraries

| Layer | Package |
|---|---|
| Domain | (no external dependencies, .NET BCL only) |
| Application | `MediatR`, `FluentValidation`, `FluentValidation.DependencyInjectionExtensions`, `Mapster` (or `AutoMapper`) |
| Infrastructure | `Microsoft.EntityFrameworkCore`, `Npgsql.EntityFrameworkCore.PostgreSQL`, `Microsoft.AspNetCore.Identity.EntityFrameworkCore`, `Polly`, `Microsoft.Extensions.Http.Polly` |
| Migration | `roundhouse` (NuGet) or `roundhouse.console` invoked as a process, `Npgsql` |
| Presentation | `Blazor-ApexCharts` (charts), `Microsoft.AspNetCore.Components.Authorization` |
| Common | `Serilog.AspNetCore`, `Serilog.Sinks.Console` (structured logging) |
| Tests | `xUnit`, `Moq`/`NSubstitute`, `FluentAssertions`, `bUnit`, `Testcontainers.PostgreSql` |

---

## 13. Implementation Roadmap (suggested by Sprint)

1. **Sprint 0 — Foundation**: Set up the solution/projects per the structure above, configure DI, `BaseEntity`, `IIdGenerator` (UUIDv7), MediatR pipeline, FluentValidation, Serilog. Set up `YK.Migration` + Roundhouse + docker-compose so `db + migrate` run successfully.
2. **Sprint 1 — Auth & Languages/Categories**: Identity, login/register, Language CRUD (seed en/zh/ja), Category CRUD, `LanguageSelector` component.
3. **Sprint 2 — Vocabulary**: Word CRUD (full form), integrate dictionaryapi.dev + Web Speech API, image/audio upload, `UserWordProgress`.
4. **Sprint 3 — Vocabulary Review**: Flashcard, Quiz, Type Answer (3 sub-modes), word-priority selection algorithm, results screen.
5. **Sprint 4 — Grammar & Sentence Structures**: CRUD + review, similar to Sprint 3.
6. **Sprint 5 — Tests**: configuration, random question generation, countdown timer, scoring, history.
7. **Sprint 6 — Chinese Radicals**: seed 214 radicals, listing by stroke count, stroke practice (canvas), quiz.
8. **Sprint 7 — Dashboard & Statistics**: Line/Pie/Histogram charts, `DailyStudyStat` aggregation.
9. **Sprint 8 — Docker hardening, CI, testing, Vietnamese UI/UX polish.**

---

## 14. Vietnamese UI Labels (reference)

The website's UI is in Vietnamese; below is a reference mapping from internal/English concept names to the Vietnamese labels shown to users.

| Area | Vietnamese Label |
|---|---|
| Dashboard | Bảng điều khiển |
| Add Word | Thêm từ mới |
| Review | Ôn tập |
| Flashcard | Thẻ ghi nhớ |
| Quiz | Trắc nghiệm |
| Type Answer | Nhập đáp án |
| Grammar | Ngữ pháp |
| Sentence Structure | Cấu trúc câu |
| Test | Bài kiểm tra |
| Radical | Bộ thủ |
| Settings | Cài đặt |
| Already Known | Đã biết |
| Not Learned / Learning / Learned / Known | Chưa học / Đang học / Đã học / Đã thuộc |

---

## 15. Risks & Technical Notes

- **dictionaryapi.dev** only reliably supports English — a clear manual-entry fallback is required for zh/ja so it never blocks the data-entry flow.
- **Web Speech API** runs **client-side** (in the browser); voice quality depends on the user's OS/browser — the UI should notify the user if their browser doesn't support it.
- **Roundhouse** with PostgreSQL: confirm provider support (RoundhousE supports multiple databases via `WithProvider("postgresql")`/the Npgsql ADO provider) — verify NuGet package version compatibility with .NET 10.
- **UUIDv7 + PostgreSQL**: the Id column should be `uuid` type; ensure efficient indexing (UUIDv7 is time-sortable, which performs better than UUIDv4 for B-tree indexes).
- **Stroke drawing practice**: scoring should remain approximate (matching stroke count + order + bounding-box direction), not full OCR-level accuracy in the initial phase.
- The **`wwwroot/uploads` volume** must be mounted outside the container to avoid data loss on image rebuilds.
