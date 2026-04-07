using NPCForge.Core;

namespace NPCForge.Rendering;

public readonly record struct DripPreviewFrameRequest(DripAnimationMode Mode, int Direction, int Step);
