# METALGORE Construction Kit v0.1

**Статус:** принятая основа для прототипирования  
**Визуальный эталон:** концепт «Туманная арена мегаструктуры» от 2026-11-28  
**Художественное направление:** Industrial Liminalism / Liminal Megastructure

## 1. Назначение

METALGORE Construction Kit — внутренняя модульная система для сборки игровых территорий, арен и архитектурных комплексов мегаструктуры из повторно используемых Prefab-модулей и готовых архитектурных сборок.

Кит должен поддерживать:
- ручную сборку локаций в Unity Editor;
- повторное использование одних и тех же архитектурных семейств в разных композициях;
- создание крупных архитектурных сборок из примитивных модулей;
- последующую процедурную компоновку по архитектурным правилам.

Это не генератор случайных комнат. Он должен помогать создавать спроектированные пространства с контролируемой игровой геометрией и узнаваемым визуальным языком.

## 2. Визуальная основа

Главный эталон — туманная многоуровневая индустриальная арена: тёмные массивные металлические конструкции, широкая открытая площадка, огромные вертикальные пилоны, пересекающиеся эстакады и мосты, холодный рассеянный свет, влажные отражающие поверхности и редкие красные сигналы.

Обязательные признаки:
- монументальные вертикальные объёмы и несущие пилоны;
- широкие мосты и эстакады на нескольких высотах;
- большие открытые игровые платформы и широкие рампы;
- тяжёлые прямоугольные технические блоки;
- металлический пол из крупных панелей, люков и решёток;
- архитектурная глубина: игровой передний план, средний план сооружений и дальняя мегаструктура в тумане;
- холодная графитово-стальная палитра;
- редкие красные предупреждающие огни и нейтральные белые/холодные световые полосы.

Не использовать как основу: маленькие комнаты, узкие коридоры, тонкие декоративные колонны, повсеместные трубы, ржавчину, неоновые контуры и мелкий случайный индустриальный мусор.

## 3. Архитектурные планы

### 3.1 Игровой план — Foreground
- Непрерывная открытая поверхность боя.
- Большие металлические панели и технологические стыки.
- Небольшое число крупных укрытий и технических блоков.
- Широкие рампы и доступные промежуточные платформы.
- Свободные линии обзора и достаточное пространство для движения и навигации врагов.

### 3.2 Средний архитектурный план — Midground
- Монументальные пилоны и вертикальные блоки.
- Массивные опоры, балки и фермы.
- Многоуровневые мосты, переходы и подвесные пролёты.
- Крупные технические сооружения.
- Эти объекты формируют масштаб, но не должны случайно перекрывать игровую территорию.

### 3.3 Дальний план — Background
- Высокие башни, шахты и бесконечные архитектурные пролёты.
- Силуэты постепенно теряют контраст в тумане.
- Фоновая геометрия не получает коллайдеры, если не предназначена для игры.
- Дальние башни не размещаются непосредственно за границей арены.

## 4. Семейства модулей v0.1

Первый набор включает 24 базовых модуля. Количество обозначает стартовый ассортимент, а не ограничение будущего каталога.

| Семейство | Кол-во | Состав |
|---|---:|---|
| FLOOR | 4 | Большая цельная панель; панель со стыками; технический люк; дренажная/решётчатая секция |
| MONOLITH | 4 | Широкий пилон; высокий узкий пилон; массивная шахта; составной вертикальный блок |
| SUPPORT | 3 | Тяжёлая опора; широкая балка; несущая ферма |
| BRIDGE | 3 | Прямой широкий пролёт; длинная эстакада; пересекающий/стыковочный сегмент |
| PLATFORM & RAMP | 3 | Большая платформа; консольная платформа; широкая рампа |
| INDUSTRIAL | 3 | Низкий технический блок; крупный машинный блок; контейнерный/служебный блок |
| RAILING | 2 | Прямой защитный сегмент; угловой/стыковочный сегмент |
| LIGHTING | 2 | Линейный белый светильник; красный сигнальный модуль |
| **Итого** | **24** | |

Декали, маркировка и вариации материалов могут быть отдельными вспомогательными ресурсами и не входят в эти 24 базовых модуля.

## 5. Масштаб и модульность

- Использовать метрическую интерпретацию Unity: 1 Unity unit принимается за 1 метр.
- Базовый шаг привязки — 2 метра; крупные элементы могут использовать кратные шаги 4, 8 и 16 метров.
- Модули должны иметь осмысленные габариты и пропорции, соответствующие концепту, а не подгоняться под размер стандартного куба.
- Крупные монолиты и пролёты допускают несколько размеров и вариаций. Совместимость важнее абсолютной одинаковости габаритов.
- Не масштабировать каждый модуль произвольно по всем осям: деформация силуэта и толщины конструкций должна быть ограничена.
- Повороты и точки соединения должны быть предсказуемыми и документированными.

Точные габариты каждого Prefab утверждаются после сборки первой эталонной арены и проверки масштаба от камеры игрока.

## 6. Требования к Prefab

Каждый базовый модуль должен содержать или явно определять:

- стабильный Pivot и понятную локальную ориентацию;
- визуальную геометрию и назначенные общие материалы;
- физическую геометрию: коллайдер либо явное указание, что объект декоративный;
- точки соединения (Connectors), если модуль стыкуется с другими;
- категорию и уникальный идентификатор модуля;
- допустимые повороты и правила размещения;
- LOD или упрощённую дальнюю версию там, где это оправдано размером и дистанцией.

Для фоновых объектов коллайдеры по умолчанию отсутствуют. Игровые поверхности, рампы и защитные ограждения обязаны иметь проверяемую физическую геометрию.

## 7. Архитектурные сборки

Из базовых модулей формируются повторно используемые Prefab Assemblies:

- **PILLAR ASSEMBLY** — монолит с основанием, опорами и верхними балками.
- **BRIDGE SPAN** — широкий пролёт с несущими элементами и опциональными ограждениями.
- **PLATFORM ASSEMBLY** — игровая или техническая площадка с опорами.
- **RAMP ASSEMBLY** — широкая наклонная поверхность с корректной коллизией.
- **INDUSTRIAL BLOCK** — крупный технический объём с вариациями фасада.
- **BOUNDARY RUN** — протяжённое защитное ограждение с прямыми и угловыми секциями.

Сборки должны сохранять возможность переиспользования и не превращаться в уникальные неразборные объекты без необходимости.

## 8. Материалы и свет

Базовые материалы:
- Void Graphite — `#171A1D`;
- Industrial Steel — `#30363A`;
- Cold Concrete — `#555B5D`;
- Pale Mineral — `#929796`.

Световые акценты:
- холодный белый/минеральный свет — функциональная подсветка;
- холодный mint — навигационные и отдельные технические элементы;
- приглушённый янтарный — редкие предупреждения;
- Signal Red — редкие сигналы опасности и состояния босса.

Материалы должны быть общими и переиспользуемыми. Не создавать уникальный материал для каждого экземпляра модуля. Отражения пола должны быть сдержанными: поверхность может выглядеть влажной, но не превращаться в зеркало.

## 9. Требования к сборке сцен

- Сохранять непрерывное игровое пространство.
- Не превращать логические encounter-зоны в отдельные комнаты.
- Ширина игровых маршрутов должна поддерживать свободное движение и боевые манёвры.
- Рампы и платформы должны физически соединяться и быть достижимыми.
- Укрытия не должны заполнять арену плотной сеткой.
- Архитектурные мосты могут пересекать пространство над игровой зоной, но не должны постоянно закрывать обзор.
- Визуальные границы арены должны быть физически непреодолимыми там, где это требуется геймплеем.
- Фоновая геометрия отделяется от игровой по слоям/категориям ответственности и не вмешивается в навигацию.

## 10. Производительность

- Общие материалы и атласы там, где это оправдано.
- LOD для крупных повторяющихся и дальних конструкций.
- Occlusion/frustum culling для скрытых и удалённых частей мегаструктуры.
- Минимизировать количество realtime lights и realtime shadows.
- Не создавать отдельные GameObject для каждой мелкой декоративной детали, если её можно объединить в меш.
- Не добавлять коллайдеры фоновой архитектуре без игровой необходимости.
- Проверять стоимость сборок на целевой сцене, а не оценивать производительность только по отдельному Prefab.

## 11. План реализации

### Этап 1 — спецификация
Зафиксировать визуальные правила, семейства, требования к Pivot, масштабу, соединениям, коллизиям и производительности. Этот документ является результатом этапа.

### Этап 2 — greybox-набор
Создать простые геометрические прототипы 24 модулей. Проверить реальные габариты, точки соединения, игровые коллизии и совместимость.

### Этап 3 — эталонная арена
Собрать одну арену по визуальному концепту. Проверить вид от камеры игрока, ширину игровой зоны, вертикальную композицию, туман и читаемость боя.

### Этап 4 — художественная доводка
Добавить финальные формы, материалы, панели, световые элементы и декали. Создать несколько вариаций ключевых модулей без нарушения общего архитектурного языка.

### Этап 5 — редактор сборки
После проверки реальных модулей разработать Unity EditorWindow для каталога, предпросмотра, размещения, привязки к сетке и соединителям, дублирования и Undo/Redo.

### Этап 6 — архитектурные сборки и процедурная компоновка
Создать библиотеку Assemblies, затем добавить генерацию по архитектурным правилам. Случайность используется для вариативности, но не заменяет композиционные ограничения.

## 12. Критерии приёмки первой эталонной арены

Скриншот с обычной игровой камеры должен одновременно показывать:

1. большую открытую игровую площадку с читаемой металлической поверхностью;
2. несколько массивных вертикальных пилонов;
3. минимум два пересекающихся архитектурных уровня мостов/эстакад;
4. широкую рампу или доступную промежуточную платформу;
5. крупные технические блоки, не загромождающие бой;
6. дальнюю архитектуру, растворяющуюся в холодном тумане;
7. редкие красные сигналы и сдержанные световые акценты;
8. ощущение масштаба, значительно превосходящего игровую арену.

Отдельно проверяются:
- непрерывность и физическая проходимость игрового пола;
- отсутствие случайных провалов и застреваний;
- корректность коллайдеров ограждений, платформ и рамп;
- сохранение читаемости противников и маршрутов;
- отсутствие избыточной нагрузки от света, коллайдеров и мелкой геометрии.

## 13. Что не входит в v0.1

- Полноценный процедурный генератор этажей.
- Автоматическое создание уникальных архитектурных фасадов.
- Сложная система правил на основе графов и constraint solving.
- Финальные художественные модели всех модулей.
- Гарантия готовой производительности без профилирования в Unity.

Сначала создаётся небольшой проверяемый набор и эталонная арена. Инструментарий и процедурная сборка развиваются на основании реальных результатов.

## 14. Greybox Builder implementation

The first editor-side generator is provided in:
- `Assets/METALGORE/ConstructionKit/Runtime/ConstructionKitModule.cs` — prefab metadata component with module ID, family, nominal dimensions and connector identifiers.
- `Assets/METALGORE/ConstructionKit/Editor/ConstructionKitGreyboxBuilder.cs` — Unity EditorWindow and generation commands.

After Unity imports the scripts, run:
- `Tools → METALGORE → Construction Kit → Greybox Builder` to open the tool window; or
- `Tools → METALGORE → Construction Kit → Generate v0.1 Prefabs` to generate immediately.

Generated assets are written to:
- `Assets/METALGORE/ConstructionKit/Generated/Materials/`
- `Assets/METALGORE/ConstructionKit/Generated/Prefabs/`
- `Assets/METALGORE/ConstructionKit/Generated/Assemblies/Arena_Greybox_Preview.prefab`

The builder creates 24 reusable Prefabs, shared industrial materials, basic BoxCollider geometry on physical parts, connector marker transforms and one nested-Prefab arena preview assembly. Decorative light strips and visual trim omit colliders. Existing generated assets with matching names are replaced when the generator is run again.

**Important:** the generator source is committed, but generated Prefab and Material assets are created by Unity Editor when the menu command is executed. The repository change alone does not mean Unity has imported or generated those assets. After generation, inspect the preview Prefab, check Console for import/compile errors, and validate collision and scale in a test scene before using the modules in production levels.

The first greybox is a proportion and assembly test, not final art. In particular, ramp inclination, bridge clearances, connector placement and visual composition must be reviewed from the player camera and adjusted before the kit is considered validated.

## 15. Detailed module expansion v0.2

The first generated catalogue contains 24 Prefabs. The expansion adds 45 more modules without replacing or modifying the existing v0.1 Prefab files.

New families:
- **WALL (6):** solid and reinforced panels, recessed bay, observation window, corner, buttress.
- **DOOR (3):** industrial frame, armoured blast door, segmented shutter.
- **CEILING (3):** structural slab, suspended overhead frame, service hatch.
- **STAIRS (3):** broad flight, landing, split flight.
- **CATWALK (3):** straight walkway, corner junction, wide supported deck.
- **PIPE (4):** main run, elbow, vertical riser, manifold.
- **DUCT (3):** ventilation run, elbow, exhaust grille.
- **CABLE (3):** cable tray, junction, vertical drop.
- **FACADE (4):** vertical rib, horizontal band, inset panel, corner cladding.
- **MACHINE (4):** generator, turbine, cooling stack, control cabinet bank.
- **COVER (3):** barricade, cover block, armoured cover.
- **ACCESS (2):** fixed ladder and caged ladder.
- **LIGHTING (2):** warning beacon and floodlight.
- **SIGNAGE (2):** sector panel and directional sign.

The expansion generator is located at `Assets/METALGORE/ConstructionKit/Editor/ConstructionKitExpansionBuilder.cs`.

After Unity imports the new editor script, run:
`Tools → METALGORE → Construction Kit → Generate Expansion v0.2`.

It writes new Prefabs into the existing `Generated/Prefabs` folder and creates a separate `Generated/Assemblies/ConstructionKit_Expansion_Preview.prefab`. The generator explicitly skips any Prefab whose path already exists, so it does not overwrite the original 24 modules or user-adjusted Prefabs.

The new modules reuse the five existing MKG materials and the existing `ConstructionKitModule` metadata component. Physical geometry receives primitive colliders; decorative trim and light surfaces omit colliders. The preview is a separate assembly and leaves `Arena_Greybox_Preview.prefab` untouched.

This remains a greybox expansion: it adds more architectural vocabulary and assembly detail, not final production meshes. Inspect connector alignment, stairs and ladder traversal, door clearances, pipe intersections, and collider fit in Unity before treating the modules as production-ready.


## 16. Typed connector contract v0.3

The v0.3 connector foundation adds `ConstructionKitConnector` to connector marker GameObjects. A connector now stores:
- a stable connector ID;
- a connector type (for example `WALKWAY`, `STRUCTURAL`, `PIPE`, `DUCT`, or `SERVICE`);
- a geometric profile (currently `RECTANGULAR`);
- a two-dimensional mating size;
- its transform position and forward direction.

`IsCompatibleWith` checks connector type, profile, and dimensions with a small tolerance. `TryGetSnapPose` calculates the module root pose required to align two compatible connectors with opposing forward directions. Both v0.1 and v0.2 generator sources now author this metadata for newly generated Prefabs.

The connector contract is a foundation for the upcoming junction-node catalogue and editor assembly workflow. It does not yet provide an interactive scene placement tool or automatically retrofit already-generated Prefab assets. Existing generated assets are not modified by these source changes. The v0.1 generator replaces matching generated Prefabs when run, so do not rerun it on a customized catalogue without backing up those assets. A dedicated non-destructive migration step is required before relying on typed connector checks across previously generated assets.

Connector dimensions are currently derived from nominal module dimensions and are a first-pass mating rule. Before production use, connector placement and mating dimensions must be validated against actual mesh geometry, especially for modules with different pivot conventions or non-rectangular ports.


### v0.3 junction generator

Unity menu: `Tools → METALGORE → Construction Kit → Generate Junctions v0.3`.

The command creates up to 12 structural junction Prefabs in the existing `Generated/Prefabs` folder:
- T, X and corner structural nodes;
- pillar-to-beam node, pillar footing and pillar cap;
- bridge transition and cantilever platform node;
- beam cross, shaft collar and structural transfer node;
- expansion joint.

Existing Prefabs with matching names are preserved. The generator requires the shared `MKG_Concrete`, `MKG_Steel`, and `MKG_DarkSteel` materials to exist. It adds typed structural connector markers to the generated nodes. This is a first catalogue pass; connector mating dimensions and geometry still require validation in Unity before treating every junction as production-ready.


## 17. One-click full rebuild

Unity menu: `Tools → METALGORE → Construction Kit → Rebuild Construction Kit`.

This command rebuilds the standard generated catalogue in sequence:
- v0.1: 24 base modules, five shared materials and `Arena_Greybox_Preview.prefab`;
- v0.2: 45 expansion modules and `ConstructionKit_Expansion_Preview.prefab`;
- v0.3: 12 structural junction modules.

Before changing anything, the command copies all existing Prefabs and Materials found under `Generated/Prefabs`, `Generated/Materials` and `Generated/Assemblies` into a timestamped folder under `Generated/RebuildBackups`. It then regenerates the standard catalogue IDs, including Prefabs that the standalone v0.2 and v0.3 commands normally skip.

Files with custom names are not deleted or overwritten. However, edits made directly to a standard generated Prefab or shared generated Material are replaced by the generator; use the timestamped backup to recover a previous version. The rebuild is not transactional: if a generator throws after earlier stages have completed, the backup remains available and some standard assets may already have been updated.

The command source is `Assets/METALGORE/ConstructionKit/Editor/ConstructionKitRebuildCommand.cs`. Generated assets and backups are created by Unity Editor, not by the repository commit. After running the command, inspect both preview assemblies, review the Console, and validate geometry, colliders and connector mating in Unity.

## 18. Connector standardization and validation v0.4

v0.4 replaces nominal-size connector placement with geometry-derived interface markers.

### Connector authoring

`ConstructionKitConnectorAuthoring` is an Editor-side authoring helper shared by the v0.1, v0.2 and v0.3 generators. It calculates a root-local bounds from the transformed mesh bounds and places each requested face connector at the corresponding outer boundary:

- `NORTH` / `SOUTH`: center of the positive/negative Z face;
- `EAST` / `WEST`: center of the positive/negative X face;
- `UP` / `DOWN`: center of the positive/negative Y face.

The two-dimensional interface size is derived from the actual face extents, not from `ConstructionKitModule.NominalDimensions`. The module metadata receives the exact connector ID list created for that Prefab. Rotated child meshes are included in the bounds calculation.

### Compatibility rules

Connector types are normalized to uppercase. The current compatibility matrix is:

| Type A | Compatible with |
|---|---|
| `WALKWAY` | `WALKWAY`, `STRUCTURAL`, `SERVICE` |
| `STRUCTURAL` | `STRUCTURAL`, `WALKWAY`, `SERVICE` |
| `SERVICE` | `SERVICE`, `WALKWAY`, `STRUCTURAL` |
| `PIPE` | `PIPE` only |
| `DUCT` | `DUCT` only |

Both connectors must also use the same profile and have matching interface dimensions within 0.02 metres per axis. The type matrix deliberately prevents pipes and ducts from snapping to structural or walkway interfaces. A future transition module must provide an explicit interface where different systems meet.

`TryGetSnapPose` now aligns the complete connector frame: forward axes oppose one another and up axes remain aligned. This removes the roll ambiguity left by forward-only alignment.

### Validation

After importing the updated scripts, run:

`Tools → METALGORE → Construction Kit → Validate Connectors v0.4`

The validator scans every Prefab under `Generated/Prefabs` and checks:

- root `ConstructionKitModule` metadata and declared connector IDs;
- missing and duplicate connector IDs;
- known connector types, profiles and positive finite dimensions;
- connector orientation and unit scale;
- connector placement against the corresponding generated mesh boundary;
- the number of compatible connector pairs across different modules.

A timestamped text report is written under `Generated/Reports/` and the full report is also sent to the Unity Console.

### Applying v0.4 to generated Prefabs

Run `Tools → METALGORE → Construction Kit → Rebuild Construction Kit` to regenerate the standard v0.1, v0.2 and v0.3 catalogue using geometry-derived connector markers. The existing rebuild backup behavior remains in effect. Standard generated Prefabs are replaced; custom-named Prefabs are preserved.

The validator is a structural metadata and bounds check, not a complete geometric mating simulation. It does not prove that two meshes have collision-free contact, that a support can physically carry a load, or that a nominal opening is a real hole. In particular, the existing shaft-collar greybox still needs a genuine opening mesh before it can be considered a valid hollow collar. Pipe and duct modules also still use generic face markers; dedicated end-only ports and elbow-specific interfaces are a later refinement.



## 19. Interactive Assembly Editor

The Assembly Editor is available at:

`Tools → METALGORE → Construction Kit → Assembly Editor`

It reads module Prefabs directly from `Generated/Prefabs` and uses each Prefab's `ConstructionKitModule` metadata to build a searchable catalogue grouped by family. Newly generated modules appear after refreshing the catalogue.

### Scene placement

- Create or assign a scene-level Assembly Root to collect placed modules.
- Select a module from the catalogue and activate Scene Placement.
- Click a collider surface to place the module at the hit point. If no collider is hit, placement falls back to the world ground plane at Y = 0.
- Rotate free placement in 90-degree increments with Q/E or the rotation buttons.
- Press Escape to leave placement mode.
- Unity Undo/Redo tracks module creation and parenting under the active Assembly Root.

### Connector snapping

To snap a new module to an existing one:

1. Select the target `ConstructionKitConnector` marker GameObject in the Hierarchy.
2. Keep `Snap to selected Connector when compatible` enabled.
3. Choose a module and activate Scene Placement.
4. The editor finds the first compatible connector on the source Prefab and uses `TryGetSnapPose` to align the connector frames.

An incompatible selected connector blocks placement and reports the reason in the Scene view rather than silently placing the module without a snap.

### Saving

Use `Save Assembly Prefab` to save the assigned scene root as a reusable Prefab. The default destination is `Generated/Assemblies`, but another project location can be selected. The scene root remains in the scene after saving.

The first Assembly Editor pass provides catalogue browsing, surface placement, connector-to-connector snapping, 90-degree free rotation, duplicate/delete/rotate controls for a selected placed module, assembly grouping, Undo/Redo and Prefab saving. It does not yet provide a rendered ghost preview, automatic collision/intersection solving, multi-connector alignment or graph-wide validation. These are follow-up improvements after validating the basic authoring loop in Unity.
