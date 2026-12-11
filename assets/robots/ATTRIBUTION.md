# Robot portrait artwork

Astra, Mimo, Forge, Reaper, and Kite were generated for CodexTray with
OpenAI's image-generation tool on 2026-12-11. The bundled artwork is distributed
under this repository's [MIT license](../../LICENSE). No Codex Desktop assets,
downloaded movie stills, or third-party game sprites are included.

Reaper is a chrome endoskeleton concept inspired by Terminator-style robots;
it is not an official or endorsed character asset. The other designs are
a porcelain assistant, an apricot companion, a graphite explorer, and a faceted
sapphire scout, respectively.

Each PNG is a transparent 512 × 512 atlas containing sixteen 128 × 128 frames in
row-major order. Playback samples a frame every 150 ms, moving forward and then
backward without duplicating endpoints: 0…15…1. These thirty steps form a
4.5-second loop with adjacent frames at the cycle seam. The
approved generated sheets were cropped using a shared bounding rectangle per
character and resized with their aspect ratios preserved, retaining their
frame-to-frame movement. Transparent padding prevents neighboring-frame bleed.
PNG metadata was omitted from the prepared atlases.

These are bundled offline assets. CodexTray does not call an image generator or
download artwork at runtime. The thumbnails use one static frame; the widget
uses the full sequence when animation is enabled.
