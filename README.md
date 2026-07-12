# Isekai Runes Use Refinement Component

Isekai RPG Leveling's "Refinement Component Def" setting overrides the component used by the Refinement Forge, but the Runic Station's rune recipes (sharpness, havoc, devastation, etc.) hardcode ComponentIndustrial in XML and ignore it.

This patch makes those rune recipes use the same configured component as the forge. It reads Isekai's own ForgeUtility.RefinementComponent and re-applies whenever the setting changes, so the runic station and the forge always stay in sync. If the configured def is invalid/empty it falls back to ComponentIndustrial, exactly like the forge.

---

A RimWorld 1.6 mod by wishRobber.
