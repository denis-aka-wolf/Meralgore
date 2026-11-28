# METALGORE Art Direction

## Liminal Megastructure

**Core direction:** Industrial Liminalism. The player traverses an immense artificial system whose purpose is not designed around human scale. The environment is active, monumental, cold and strangely sterile rather than ruined or abandoned.

### Spatial composition
- **Playable foreground:** broad, continuous combat territories with clear movement lanes, long accessible ramps, elevated decks and only a few deliberate pieces of cover.
- **Architectural middle distance:** colossal monoliths, support pylons, transfer spans, suspended machinery and vertical shafts. These frame the play space but stay outside its combat footprint.
- **Far distance:** towers, megabridges and structural silhouettes that dissolve into atmospheric perspective. Never place a skyline immediately behind the arena perimeter.
- Preserve open sightlines and generous negative space. Logical encounter territories are not literal rooms; do not build narrow corridor networks between them.
- Verticality should be legible and functional: ground plane, traversable intermediate decks, overhead infrastructure and inaccessible structures disappearing above or below.

### Palette
- Void Graphite: `#171A1D`
- Industrial Steel: `#30363A`
- Cold Concrete: `#555B5D`
- Pale Mineral: `#929796`
- Cold Mint: restrained, used for navigation and selected emissive details
- Muted Amber: rare technical warnings and wayfinding
- Signal Red: exceptional danger and boss states only

Keep most of the image in graphite, concrete and steel. Colored light is an accent, not a decorative coating.

### Lighting and atmosphere
- Cold, diffuse ambient illumination with deep but readable shadows.
- Exponential-squared fog to separate near, middle and far architectural planes.
- Sparse cold-mint emissive strips on selected infrastructure, not on every edge.
- Distant silhouettes should lose contrast gradually; fog must not obscure combat readability.
- Use point lights sparingly and without realtime shadows unless a specific set piece justifies the cost.

### Architecture and materials
- Monumental brutalist masses, broad structural beams, deep openings, giant shafts and long suspended spans.
- Large, calm material surfaces; avoid noisy micro-detail, ubiquitous pipes, rust, neon signage and random industrial clutter.
- The structure is functioning, not a post-apocalyptic ruin. Mechanical movement and biological traces are rare focal events.
- Repeat a small family of large modular forms, then vary their composition and scale to create distinct territories.

### Gameplay and performance constraints
- Combat ground remains continuous and open. No small-room / narrow-corridor layout.
- Platforms and ramps must be physically reachable and connect into useful routes.
- Background architecture has no colliders unless it is intentionally playable.
- Use restrained light counts, no unnecessary realtime shadows, shared materials, LODs and culling for distant geometry.
- Aesthetic changes must not compromise enemy navigation, spawn separation, pickup access or combat sightlines.

### Visual acceptance test
A screenshot from the player's normal camera should show:
1. a readable, spacious combat foreground;
2. at least one convincing middle-distance architectural layer;
3. a far horizon with structures disappearing into fog;
4. visible vertical scale above and beyond the player;
5. a cold mineral palette with rare, purposeful light accents.

The result should feel like a small traversable fragment of an effectively immeasurable machine.
