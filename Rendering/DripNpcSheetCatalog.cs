using System;
using System.Collections.Generic;
using NPCForge.Core;

namespace NPCForge.Rendering;

public enum DripHeldItemPoseMode
{
	None,
	Passive,
	MeleeWindup,
	MeleeSwing,
	MeleeRecover,
	CastHigh,
	CastMid,
	CastLow,
	AimHigh,
	AimMid,
	AimLow,
	AimForward,
	AimSteep,
	ShootHigh,
	ShootMid,
	ShootLow,
	ShootForward,
}

public readonly record struct DripNpcSheetPose(
	int BodyFrame,
	int LegFrame,
	int EyeFrame = 0,
	float? FrontArmRotation = null,
	float? BackArmRotation = null,
	DripHeldItemPoseMode HeldItemPose = DripHeldItemPoseMode.None
);

public readonly record struct DripNpcSheetLayout(
	int IdleFrame,
	int WalkStart,
	int WalkCount,
	int AttackStart,
	int AttackCount,
	int DeathStart,
	int DeathCount
);

public readonly record struct DripNpcSheetDefinition(
	DripNpcSheetPose[] Poses,
	DripNpcSheetLayout Layout
);

public static class DripNpcSheetCatalog
{
	public const int PlayerFrameHeight = 56;
	public const int SheetFrameWidth = 80;
	public const int SheetFrameHeight = 72;
	public const int FrameWidth = SheetFrameWidth;
	public const int FrameHeight = PlayerFrameHeight;

	private const float ArmForwardHigh = -1.02f;
	private const float ArmForwardMid = -0.6f;
	private const float ArmForwardLow = -0.16f;
	private const float ArmRest = -0.24f;
	private const float ArmRaised = -0.44f;
	private const float ArmRecover = 0.12f;

	private static readonly DripNpcSheetPose[] GuidePoses =
	[
		Stand(),
		Walk(6, 6, 5),
		Walk(6),
		Walk(7),
		Walk(8),
		Walk(9),
		Walk(10),
		Walk(11),
		Walk(12),
		Walk(13),
		Walk(14),
		Walk(15),
		Walk(16),
		Walk(17),
		Walk(18),
		Walk(19),
		Stand(),
		Stand(),
		Stand(),
		Stand(),
		Blink(),
		Action(DripHeldItemPoseMode.AimHigh, frontArmRotation: ArmForwardHigh, backArmRotation: -0.82f),
		Action(DripHeldItemPoseMode.AimMid, frontArmRotation: ArmForwardMid, backArmRotation: -0.46f),
		Action(DripHeldItemPoseMode.AimLow, frontArmRotation: ArmForwardLow, backArmRotation: -0.08f),
		Action(DripHeldItemPoseMode.AimMid, frontArmRotation: ArmForwardMid, backArmRotation: -0.46f),
	];

	private static readonly DripNpcSheetPose[] GoblinMeleePoses =
	[
		Stand(frontArmRotation: ArmRest, backArmRotation: -0.12f),
		Walk(6, frontArmRotation: ArmRest, backArmRotation: -0.1f),
		Walk(7, frontArmRotation: ArmRaised, backArmRotation: ArmRest),
		Walk(8, frontArmRotation: ArmRest, backArmRotation: ArmRaised),
		Walk(9, frontArmRotation: ArmRaised, backArmRotation: ArmRest),
		Walk(10, frontArmRotation: ArmRest, backArmRotation: -0.08f),
		Walk(11, frontArmRotation: ArmRest, backArmRotation: ArmRaised),
		Walk(12, frontArmRotation: ArmRaised, backArmRotation: ArmRest),
		Walk(13, frontArmRotation: ArmRest, backArmRotation: ArmRaised),
		Walk(14, frontArmRotation: ArmRaised, backArmRotation: ArmRest),
		Walk(15, frontArmRotation: ArmRest, backArmRotation: -0.08f),
		Walk(16, frontArmRotation: ArmRaised, backArmRotation: ArmRest),
		Walk(17, frontArmRotation: ArmRest, backArmRotation: ArmRaised),
		Walk(18, frontArmRotation: ArmRaised, backArmRotation: ArmRest),
		Walk(19, frontArmRotation: ArmRest, backArmRotation: -0.12f),
		Action(DripHeldItemPoseMode.MeleeWindup, frontArmRotation: ArmForwardHigh, backArmRotation: ArmRaised),
		Action(DripHeldItemPoseMode.MeleeSwing, frontArmRotation: ArmRecover, backArmRotation: ArmForwardLow),
		Action(DripHeldItemPoseMode.MeleeRecover, frontArmRotation: ArmRest, backArmRotation: -0.08f),
	];

	private static readonly DripNpcSheetPose[] GoblinScoutPoses =
	[
		Stand(frontArmRotation: ArmRest, backArmRotation: ArmRest),
		Walk(6, frontArmRotation: ArmRest, backArmRotation: ArmRest),
		Walk(7, frontArmRotation: ArmRaised, backArmRotation: ArmRest),
		Walk(8, frontArmRotation: ArmRest, backArmRotation: ArmRaised),
		Walk(9, frontArmRotation: ArmRaised, backArmRotation: ArmRest),
		Walk(10, frontArmRotation: ArmRest, backArmRotation: ArmRaised),
		Walk(11, frontArmRotation: ArmRaised, backArmRotation: ArmRest),
		Walk(12, frontArmRotation: ArmRest, backArmRotation: ArmRaised),
		Walk(13, frontArmRotation: ArmRaised, backArmRotation: ArmRest),
		Walk(14, frontArmRotation: ArmRest, backArmRotation: ArmRaised),
		Walk(15, frontArmRotation: ArmRaised, backArmRotation: ArmRest),
		Walk(16, frontArmRotation: ArmRest, backArmRotation: ArmRaised),
		Walk(17, frontArmRotation: ArmRaised, backArmRotation: ArmRest),
		Walk(18, frontArmRotation: ArmRest, backArmRotation: ArmRaised),
		Walk(19, frontArmRotation: ArmRaised, backArmRotation: ArmRest),
		Action(DripHeldItemPoseMode.AimHigh, frontArmRotation: ArmForwardHigh, backArmRotation: -0.88f),
		Action(DripHeldItemPoseMode.AimMid, frontArmRotation: ArmForwardMid, backArmRotation: -0.48f),
		Action(DripHeldItemPoseMode.ShootMid, frontArmRotation: -0.5f, backArmRotation: -0.32f),
	];

	private static readonly DripNpcSheetPose[] ZombiePoses =
	[
		Stand(frontArmRotation: -0.36f, backArmRotation: -0.2f),
		Walk(6, frontArmRotation: -0.44f, backArmRotation: -0.16f),
		Walk(7, frontArmRotation: -0.34f, backArmRotation: -0.24f),
		Walk(8, frontArmRotation: -0.46f, backArmRotation: -0.18f),
		Walk(9, frontArmRotation: -0.36f, backArmRotation: -0.28f),
		Walk(10, frontArmRotation: -0.48f, backArmRotation: -0.16f),
		Walk(11, frontArmRotation: -0.36f, backArmRotation: -0.24f),
		Walk(12, frontArmRotation: -0.46f, backArmRotation: -0.18f),
		Walk(13, frontArmRotation: -0.34f, backArmRotation: -0.28f),
		Walk(14, frontArmRotation: -0.46f, backArmRotation: -0.18f),
		Walk(15, frontArmRotation: -0.34f, backArmRotation: -0.24f),
		Walk(16, frontArmRotation: -0.44f, backArmRotation: -0.2f),
		Walk(17, frontArmRotation: -0.34f, backArmRotation: -0.24f),
		Walk(18, frontArmRotation: -0.44f, backArmRotation: -0.2f),
		Walk(19, frontArmRotation: -0.36f, backArmRotation: -0.24f),
		Blink(frontArmRotation: -0.4f, backArmRotation: -0.22f),
	];

	private static readonly DripNpcSheetPose[] SkeletonMeleePoses =
	[
		Stand(frontArmRotation: ArmRest, backArmRotation: -0.08f),
		Walk(6, frontArmRotation: ArmRest, backArmRotation: -0.08f),
		Walk(7, frontArmRotation: ArmRaised, backArmRotation: ArmRest),
		Walk(8, frontArmRotation: ArmRest, backArmRotation: ArmRaised),
		Walk(9, frontArmRotation: ArmRaised, backArmRotation: ArmRest),
		Walk(10, frontArmRotation: ArmRest, backArmRotation: ArmRaised),
		Walk(11, frontArmRotation: ArmRaised, backArmRotation: ArmRest),
		Walk(12, frontArmRotation: ArmRest, backArmRotation: ArmRaised),
		Walk(13, frontArmRotation: ArmRaised, backArmRotation: ArmRest),
		Walk(14, frontArmRotation: ArmRest, backArmRotation: ArmRaised),
		Walk(15, frontArmRotation: ArmRaised, backArmRotation: ArmRest),
		Walk(16, frontArmRotation: ArmRest, backArmRotation: ArmRaised),
		Walk(17, frontArmRotation: ArmRaised, backArmRotation: ArmRest),
		Walk(18, frontArmRotation: ArmRest, backArmRotation: ArmRaised),
		Walk(19, frontArmRotation: ArmRaised, backArmRotation: ArmRest),
		Action(DripHeldItemPoseMode.MeleeWindup, frontArmRotation: -1.12f, backArmRotation: -0.58f),
		Action(DripHeldItemPoseMode.MeleeSwing, frontArmRotation: ArmRecover, backArmRotation: -0.02f),
		Action(DripHeldItemPoseMode.MeleeRecover, frontArmRotation: ArmRest, backArmRotation: -0.12f),
	];

	private static readonly DripNpcSheetPose[] AngryBonesPoses =
	[
		Stand(frontArmRotation: -0.42f, backArmRotation: -0.2f),
		Walk(6, frontArmRotation: -0.42f, backArmRotation: -0.18f),
		Walk(7, frontArmRotation: -0.3f, backArmRotation: -0.28f),
		Walk(8, frontArmRotation: -0.46f, backArmRotation: -0.18f),
		Walk(9, frontArmRotation: -0.32f, backArmRotation: -0.28f),
		Walk(10, frontArmRotation: -0.46f, backArmRotation: -0.18f),
		Walk(11, frontArmRotation: -0.3f, backArmRotation: -0.28f),
		Walk(12, frontArmRotation: -0.46f, backArmRotation: -0.18f),
		Walk(13, frontArmRotation: -0.32f, backArmRotation: -0.28f),
		Walk(14, frontArmRotation: -0.46f, backArmRotation: -0.18f),
		Walk(15, frontArmRotation: -0.3f, backArmRotation: -0.28f),
		Walk(16, frontArmRotation: -0.46f, backArmRotation: -0.18f),
		Walk(17, frontArmRotation: -0.32f, backArmRotation: -0.28f),
		Walk(18, frontArmRotation: -0.46f, backArmRotation: -0.18f),
		Walk(19, frontArmRotation: -0.32f, backArmRotation: -0.28f),
		Action(DripHeldItemPoseMode.MeleeWindup, frontArmRotation: -1.18f, backArmRotation: -0.62f),
		Action(DripHeldItemPoseMode.MeleeSwing, frontArmRotation: 0.2f, backArmRotation: 0.02f),
		Action(DripHeldItemPoseMode.MeleeRecover, frontArmRotation: ArmRaised, backArmRotation: -0.1f),
		Blink(frontArmRotation: -0.42f, backArmRotation: -0.22f),
	];

	private static readonly DripNpcSheetPose[] PirateMeleePoses =
	[
		Stand(frontArmRotation: ArmRest, backArmRotation: -0.12f),
		Walk(6, frontArmRotation: ArmRest, backArmRotation: -0.1f),
		Walk(7, frontArmRotation: ArmRaised, backArmRotation: ArmRest),
		Walk(8, frontArmRotation: ArmRest, backArmRotation: ArmRaised),
		Walk(9, frontArmRotation: ArmRaised, backArmRotation: ArmRest),
		Walk(10, frontArmRotation: ArmRest, backArmRotation: -0.08f),
		Walk(11, frontArmRotation: ArmRest, backArmRotation: ArmRaised),
		Walk(12, frontArmRotation: ArmRaised, backArmRotation: ArmRest),
		Walk(13, frontArmRotation: ArmRest, backArmRotation: ArmRaised),
		Walk(14, frontArmRotation: ArmRaised, backArmRotation: ArmRest),
		Walk(15, frontArmRotation: ArmRest, backArmRotation: ArmRaised),
		Walk(16, frontArmRotation: ArmRaised, backArmRotation: ArmRest),
		Walk(17, frontArmRotation: ArmRest, backArmRotation: ArmRaised),
		Walk(18, frontArmRotation: ArmRaised, backArmRotation: ArmRest),
		Walk(19, frontArmRotation: ArmRest, backArmRotation: -0.12f),
		Action(DripHeldItemPoseMode.MeleeWindup, frontArmRotation: -1.08f, backArmRotation: -0.54f),
		Action(DripHeldItemPoseMode.MeleeSwing, frontArmRotation: ArmRecover, backArmRotation: 0f),
		Action(DripHeldItemPoseMode.MeleeRecover, frontArmRotation: ArmRest, backArmRotation: -0.1f),
		Blink(frontArmRotation: ArmRest, backArmRotation: -0.14f),
	];

	private static readonly DripNpcSheetPose[] CasterPoses =
	[
		Stand(frontArmRotation: ArmRest, backArmRotation: ArmRest),
		Walk(6, frontArmRotation: ArmRest, backArmRotation: ArmRest),
		Walk(7, frontArmRotation: ArmRaised, backArmRotation: ArmRest),
		Walk(8, frontArmRotation: ArmRest, backArmRotation: ArmRaised),
		Walk(9, frontArmRotation: ArmRaised, backArmRotation: ArmRest),
		Walk(10, frontArmRotation: ArmRest, backArmRotation: ArmRaised),
		Walk(11, frontArmRotation: ArmRaised, backArmRotation: ArmRest),
		Walk(12, frontArmRotation: ArmRest, backArmRotation: ArmRaised),
		Walk(13, frontArmRotation: ArmRaised, backArmRotation: ArmRest),
		Walk(14, frontArmRotation: ArmRest, backArmRotation: ArmRaised),
		Walk(15, frontArmRotation: ArmRaised, backArmRotation: ArmRest),
		Walk(16, frontArmRotation: ArmRest, backArmRotation: ArmRaised),
		Walk(17, frontArmRotation: ArmRaised, backArmRotation: ArmRest),
		Walk(18, frontArmRotation: ArmRest, backArmRotation: ArmRaised),
		Walk(19, frontArmRotation: ArmRaised, backArmRotation: ArmRest),
		Action(DripHeldItemPoseMode.CastHigh, frontArmRotation: -1.18f, backArmRotation: -0.68f),
		Action(DripHeldItemPoseMode.CastMid, frontArmRotation: -0.82f, backArmRotation: -0.42f),
		Action(DripHeldItemPoseMode.CastLow, frontArmRotation: -0.38f, backArmRotation: -0.1f),
	];

	private static readonly DripNpcSheetPose[] ArcherPoses =
	[
		Stand(frontArmRotation: ArmRest, backArmRotation: ArmRest, heldItemPose: DripHeldItemPoseMode.Passive),
		Walk(6, frontArmRotation: ArmRest, backArmRotation: ArmRest, heldItemPose: DripHeldItemPoseMode.Passive),
		Walk(7, frontArmRotation: ArmRaised, backArmRotation: ArmRest, heldItemPose: DripHeldItemPoseMode.Passive),
		Walk(8, frontArmRotation: ArmRest, backArmRotation: ArmRaised, heldItemPose: DripHeldItemPoseMode.Passive),
		Walk(9, frontArmRotation: ArmRaised, backArmRotation: ArmRest, heldItemPose: DripHeldItemPoseMode.Passive),
		Walk(10, frontArmRotation: ArmRest, backArmRotation: ArmRaised, heldItemPose: DripHeldItemPoseMode.Passive),
		Walk(11, frontArmRotation: ArmRaised, backArmRotation: ArmRest, heldItemPose: DripHeldItemPoseMode.Passive),
		Walk(12, frontArmRotation: ArmRest, backArmRotation: ArmRaised, heldItemPose: DripHeldItemPoseMode.Passive),
		Walk(13, frontArmRotation: ArmRaised, backArmRotation: ArmRest, heldItemPose: DripHeldItemPoseMode.Passive),
		Walk(14, frontArmRotation: ArmRest, backArmRotation: ArmRaised, heldItemPose: DripHeldItemPoseMode.Passive),
		Walk(15, frontArmRotation: ArmRaised, backArmRotation: ArmRest, heldItemPose: DripHeldItemPoseMode.Passive),
		Walk(16, frontArmRotation: ArmRest, backArmRotation: ArmRaised, heldItemPose: DripHeldItemPoseMode.Passive),
		Walk(17, frontArmRotation: ArmRaised, backArmRotation: ArmRest, heldItemPose: DripHeldItemPoseMode.Passive),
		Walk(18, frontArmRotation: ArmRest, backArmRotation: ArmRaised, heldItemPose: DripHeldItemPoseMode.Passive),
		Walk(19, frontArmRotation: ArmRaised, backArmRotation: ArmRest, heldItemPose: DripHeldItemPoseMode.Passive),
		Action(DripHeldItemPoseMode.AimHigh, frontArmRotation: ArmForwardHigh, backArmRotation: -0.86f),
		Action(DripHeldItemPoseMode.AimMid, frontArmRotation: ArmForwardMid, backArmRotation: -0.46f),
		Action(DripHeldItemPoseMode.ShootMid, frontArmRotation: -0.48f, backArmRotation: -0.28f),
	];

	private static readonly DripNpcSheetPose[] GunnerPoses =
	[
		Stand(frontArmRotation: ArmRest, backArmRotation: ArmRest),
		Walk(6, frontArmRotation: ArmRest, backArmRotation: ArmRest),
		Walk(7, frontArmRotation: ArmRaised, backArmRotation: ArmRest),
		Walk(8, frontArmRotation: ArmRest, backArmRotation: ArmRaised),
		Walk(9, frontArmRotation: ArmRaised, backArmRotation: ArmRest),
		Walk(10, frontArmRotation: ArmRest, backArmRotation: ArmRaised),
		Walk(11, frontArmRotation: ArmRaised, backArmRotation: ArmRest),
		Walk(12, frontArmRotation: ArmRest, backArmRotation: ArmRaised),
		Walk(13, frontArmRotation: ArmRaised, backArmRotation: ArmRest),
		Walk(14, frontArmRotation: ArmRest, backArmRotation: ArmRaised),
		Walk(15, frontArmRotation: ArmRaised, backArmRotation: ArmRest),
		Walk(16, frontArmRotation: ArmRest, backArmRotation: ArmRaised),
		Walk(17, frontArmRotation: ArmRaised, backArmRotation: ArmRest),
		Walk(18, frontArmRotation: ArmRest, backArmRotation: ArmRaised),
		Walk(19, frontArmRotation: ArmRaised, backArmRotation: ArmRest),
		Action(DripHeldItemPoseMode.AimMid, frontArmRotation: -0.48f, backArmRotation: -0.34f),
		Action(DripHeldItemPoseMode.AimLow, frontArmRotation: -0.12f, backArmRotation: -0.02f),
		Action(DripHeldItemPoseMode.ShootLow, frontArmRotation: -0.06f, backArmRotation: 0.08f),
	];

	private static readonly DripNpcSheetPose[] EnemyCasterAttackPoses =
	[
		Hold(DripHeldItemPoseMode.CastLow, frontArmRotation: -0.38f, backArmRotation: -0.1f),
		Hold(DripHeldItemPoseMode.CastMid, frontArmRotation: -0.82f, backArmRotation: -0.42f),
		Hold(DripHeldItemPoseMode.CastHigh, frontArmRotation: -1.18f, backArmRotation: -0.68f),
	];

	private static readonly DripNpcSheetPose[] ArcherAttackPoses5 =
	[
		Hold(DripHeldItemPoseMode.ShootForward, frontArmRotation: -0.08f, backArmRotation: -0.02f),
		Hold(DripHeldItemPoseMode.AimLow, frontArmRotation: -0.24f, backArmRotation: -0.1f),
		Hold(DripHeldItemPoseMode.AimMid, frontArmRotation: -0.58f, backArmRotation: -0.36f),
		Hold(DripHeldItemPoseMode.AimHigh, frontArmRotation: -0.96f, backArmRotation: -0.68f),
		Hold(DripHeldItemPoseMode.AimSteep, frontArmRotation: -1.28f, backArmRotation: -0.94f),
	];

	private static readonly DripNpcSheetPose[] ArcherAttackPoses4 =
	[
		Hold(DripHeldItemPoseMode.ShootForward, frontArmRotation: -0.08f, backArmRotation: -0.02f),
		Hold(DripHeldItemPoseMode.AimMid, frontArmRotation: -0.58f, backArmRotation: -0.36f),
		Hold(DripHeldItemPoseMode.AimHigh, frontArmRotation: -0.96f, backArmRotation: -0.68f),
		Hold(DripHeldItemPoseMode.AimSteep, frontArmRotation: -1.28f, backArmRotation: -0.94f),
	];

	private static readonly DripNpcSheetPose[] CrossbowerAttackPoses4 =
	[
		Hold(DripHeldItemPoseMode.AimSteep, frontArmRotation: -1.16f, backArmRotation: -0.82f),
		Hold(DripHeldItemPoseMode.AimLow, frontArmRotation: -0.28f, backArmRotation: -0.14f),
		Hold(DripHeldItemPoseMode.AimMid, frontArmRotation: -0.56f, backArmRotation: -0.32f),
		Hold(DripHeldItemPoseMode.ShootForward, frontArmRotation: 0f, backArmRotation: 0.08f),
	];

	private static readonly DripNpcSheetPose[] DeadeyeAttackPoses4 =
	[
		Hold(DripHeldItemPoseMode.AimSteep, frontArmRotation: -1.12f, backArmRotation: -0.76f),
		Hold(DripHeldItemPoseMode.AimLow, frontArmRotation: -0.26f, backArmRotation: -0.12f),
		Hold(DripHeldItemPoseMode.AimMid, frontArmRotation: -0.56f, backArmRotation: -0.32f),
		Hold(DripHeldItemPoseMode.ShootForward, frontArmRotation: 0f, backArmRotation: 0.08f),
	];

	private static readonly DripNpcSheetPose[] SniperAttackPoses5 =
	[
		Hold(DripHeldItemPoseMode.AimLow, frontArmRotation: -0.26f, backArmRotation: -0.12f),
		Hold(DripHeldItemPoseMode.AimMid, frontArmRotation: -0.56f, backArmRotation: -0.32f),
		Hold(DripHeldItemPoseMode.ShootForward, frontArmRotation: 0f, backArmRotation: 0.08f),
		Hold(DripHeldItemPoseMode.AimHigh, frontArmRotation: -0.92f, backArmRotation: -0.58f),
		Hold(DripHeldItemPoseMode.AimSteep, frontArmRotation: -1.24f, backArmRotation: -0.88f),
	];

	private static readonly DripNpcSheetPose[] VortexAttackPoses4 =
	[
		Hold(DripHeldItemPoseMode.AimForward, frontArmRotation: -0.08f, backArmRotation: -0.04f),
		Hold(DripHeldItemPoseMode.AimLow, frontArmRotation: -0.2f, backArmRotation: -0.1f),
		Hold(DripHeldItemPoseMode.ShootForward, frontArmRotation: 0f, backArmRotation: 0.06f),
		Hold(DripHeldItemPoseMode.AimMid, frontArmRotation: -0.44f, backArmRotation: -0.24f),
	];

	private static readonly DripNpcSheetPose[] ArmedZombieAttackPoses4 =
	[
		Hold(DripHeldItemPoseMode.AimSteep, frontArmRotation: -1.22f, backArmRotation: -0.82f),
		Hold(DripHeldItemPoseMode.AimMid, frontArmRotation: -0.56f, backArmRotation: -0.32f),
		Hold(DripHeldItemPoseMode.ShootForward, frontArmRotation: 0f, backArmRotation: 0.08f),
		Hold(DripHeldItemPoseMode.AimLow, frontArmRotation: -0.18f, backArmRotation: -0.04f),
	];

	private static readonly DripNpcSheetPose[] PirateCaptainAttackPoses6 =
	[
		Hold(DripHeldItemPoseMode.AimSteep, frontArmRotation: -1.18f, backArmRotation: -0.84f),
		Hold(DripHeldItemPoseMode.AimLow, frontArmRotation: -0.26f, backArmRotation: -0.12f),
		Hold(DripHeldItemPoseMode.AimLow, frontArmRotation: -0.26f, backArmRotation: -0.12f),
		Hold(DripHeldItemPoseMode.ShootForward, frontArmRotation: 0f, backArmRotation: 0.08f),
		Hold(DripHeldItemPoseMode.AimHigh, frontArmRotation: -0.92f, backArmRotation: -0.58f),
		Hold(DripHeldItemPoseMode.AimSteep, frontArmRotation: -1.24f, backArmRotation: -0.88f),
	];

	private static readonly Dictionary<DripNpcTemplateId, DripNpcSheetPose[]> BasePosesByTemplate = BuildPoseLookup();
	private static readonly Dictionary<(DripNpcTemplateId TemplateId, DripNpcAttackStyle AttackStyle), DripNpcSheetDefinition> DefinitionsByKey = new();

	public static int GetFrameCount(DripNpcTemplateId templateId)
	{
		return GetFrameCount(templateId, GetDefaultAttackStyle(templateId));
	}

	public static int GetFrameCount(DripNpcTemplateId templateId, DripNpcAttackStyle attackStyle)
	{
		return GetDefinition(templateId, attackStyle).Poses.Length;
	}

	public static IReadOnlyList<DripNpcSheetPose> GetPoses(DripNpcTemplateId templateId)
	{
		return GetPoses(templateId, GetDefaultAttackStyle(templateId));
	}

	public static IReadOnlyList<DripNpcSheetPose> GetPoses(DripNpcTemplateId templateId, DripNpcAttackStyle attackStyle)
	{
		return GetDefinition(templateId, attackStyle).Poses;
	}

	public static DripNpcSheetPose GetPose(DripNpcTemplateId templateId, int index)
	{
		return GetPose(templateId, GetDefaultAttackStyle(templateId), index);
	}

	public static DripNpcSheetPose GetPose(DripNpcTemplateId templateId, DripNpcAttackStyle attackStyle, int index)
	{
		IReadOnlyList<DripNpcSheetPose> poses = GetPoses(templateId, attackStyle);
		int normalized = index % poses.Count;
		if (normalized < 0)
			normalized += poses.Count;

		return poses[normalized];
	}

	public static DripNpcSheetLayout GetLayout(DripNpcTemplateId templateId)
	{
		return GetLayout(templateId, GetDefaultAttackStyle(templateId));
	}

	public static DripNpcSheetLayout GetLayout(DripNpcTemplateId templateId, DripNpcAttackStyle attackStyle)
	{
		return GetDefinition(templateId, attackStyle).Layout;
	}

	public static DripNpcSheetDefinition GetDefinition(DripNpcTemplateId templateId, DripNpcAttackStyle attackStyle)
	{
		var key = (templateId, attackStyle);
		if (!DefinitionsByKey.TryGetValue(key, out DripNpcSheetDefinition definition))
		{
			definition = BuildDefinition(templateId, attackStyle);
			DefinitionsByKey[key] = definition;
		}

		return definition;
	}

	private static DripNpcAttackStyle GetDefaultAttackStyle(DripNpcTemplateId templateId)
	{
		return DripNpcTemplateRuntimeCatalog.Get(templateId).DefaultAttackStyle;
	}

	private static DripNpcSheetDefinition BuildDefinition(DripNpcTemplateId templateId, DripNpcAttackStyle attackStyle)
	{
		DripNpcSheetPose[] basePoses = BasePosesByTemplate.TryGetValue(templateId, out DripNpcSheetPose[]? poses)
			? (DripNpcSheetPose[])poses.Clone()
			: (DripNpcSheetPose[])GuidePoses.Clone();
		DripNpcTemplateFamily family = DripNpcTemplateCatalog.GetDefinition(templateId).Family;

		// These totals come straight from Terraria.Main.npcFrameCount. We were drifting by family
		// before, which is why some saved sheets had the wrong number of frames for the NPC they
		// were trying to impersonate.
		DripNpcSheetDefinition definition = templateId switch
		{
			DripNpcTemplateId.Guide => BuildGuideDefinition(basePoses, attackStyle),
			DripNpcTemplateId.Zombie => BuildZombieDefinition(basePoses),
			DripNpcTemplateId.GoblinPeon or DripNpcTemplateId.GoblinThief or DripNpcTemplateId.GoblinWarrior
				or DripNpcTemplateId.GoblinScout or DripNpcTemplateId.PirateDeckhand or DripNpcTemplateId.PirateCorsair
				=> BuildWalkerDefinition(basePoses, templateId, family, attackStyle, walkCount: 12, attackCount: 3),
			DripNpcTemplateId.Skeleton or DripNpcTemplateId.AngryBones
				=> BuildWalkerDefinition(basePoses, templateId, family, attackStyle, walkCount: 11, attackCount: 3),
			DripNpcTemplateId.PirateCaptain
				=> BuildAttackLeadWalkerDefinition(basePoses, templateId, family, attackStyle, walkCount: 14, attackCount: 6, includeIdleFrame: false),
			DripNpcTemplateId.GoblinSorcerer or DripNpcTemplateId.DarkCaster or DripNpcTemplateId.Tim
				or DripNpcTemplateId.RaggedCaster or DripNpcTemplateId.Necromancer or DripNpcTemplateId.Diabolist
				=> BuildCasterDefinition(templateId, family, attackStyle),
			DripNpcTemplateId.GoblinArcher or DripNpcTemplateId.SkeletonSniper or DripNpcTemplateId.TacticalSkeleton
				=> BuildAttackLeadWalkerDefinition(basePoses, templateId, family, attackStyle, walkCount: 15, attackCount: 5),
			DripNpcTemplateId.SkeletonArcher or DripNpcTemplateId.ElfArcher or DripNpcTemplateId.PirateDeadeye
				or DripNpcTemplateId.PirateCrossbower
				=> BuildAttackLeadWalkerDefinition(basePoses, templateId, family, attackStyle, walkCount: 15, attackCount: 4),
			DripNpcTemplateId.CultistArcherBlue or DripNpcTemplateId.CultistArcherWhite
				=> BuildAttackLeadWalkerDefinition(basePoses, templateId, family, attackStyle, walkCount: 7, attackCount: 4),
			DripNpcTemplateId.VortexRifleman
				=> BuildAttackLeadWalkerDefinition(basePoses, templateId, family, attackStyle, walkCount: 8, attackCount: 4),
			DripNpcTemplateId.ArmedZombie
				=> BuildWalkerDefinition(basePoses, templateId, family, attackStyle, walkCount: 2, attackCount: 4),
			_ => BuildWalkerDefinition(basePoses, templateId, family, attackStyle, walkCount: 14, attackCount: 3),
		};

		return EnsureVanillaFrameCount(templateId, definition);
	}

	private static DripNpcSheetDefinition BuildGuideDefinition(DripNpcSheetPose[] poses, DripNpcAttackStyle attackStyle)
	{
		Array.Resize(ref poses, 26);
		poses[25] = Stand();

		if (attackStyle == DripNpcAttackStyle.None)
		{
			poses[21] = Stand();
			poses[22] = Stand();
			poses[23] = Blink();
			poses[24] = Stand();
			poses[25] = Stand();
		}
		else
		{
			ReplaceAttackFrames(poses, 21, CreateGuideAttackSequence(attackStyle));
		}

		return new DripNpcSheetDefinition(poses, new DripNpcSheetLayout(
			IdleFrame: 0,
			WalkStart: 1,
			WalkCount: 15,
			AttackStart: 21,
			AttackCount: attackStyle == DripNpcAttackStyle.None ? 0 : 5,
			DeathStart: 21,
			DeathCount: 5));
	}

	private static DripNpcSheetDefinition BuildZombieDefinition(DripNpcSheetPose[] poses)
	{
		DripNpcSheetPose[] finalPoses =
		[
			poses[0],
			poses[1],
			poses[2],
		];

		return new DripNpcSheetDefinition(finalPoses, new DripNpcSheetLayout(
			IdleFrame: 0,
			WalkStart: 0,
			WalkCount: 3,
			AttackStart: 0,
			AttackCount: 0,
			DeathStart: 0,
			DeathCount: 3));
	}

	private static DripNpcSheetDefinition BuildCasterDefinition(DripNpcTemplateId templateId, DripNpcTemplateFamily family, DripNpcAttackStyle attackStyle)
	{
		DripNpcSheetPose[] attackSource = CreateEnemyAttackSequence(
			templateId,
			attackStyle == DripNpcAttackStyle.None ? DripNpcAttackStyle.Magic : attackStyle,
			family);
		DripNpcSheetPose[] finalPoses = TakeRepeatingTail(attackSource, 3);

		return new DripNpcSheetDefinition(finalPoses, new DripNpcSheetLayout(
			IdleFrame: 0,
			WalkStart: 0,
			WalkCount: 0,
			AttackStart: 0,
			AttackCount: 3,
			DeathStart: 0,
			DeathCount: 3));
	}

	private static DripNpcSheetDefinition BuildWalkerDefinition(
		DripNpcSheetPose[] poses,
		DripNpcTemplateId templateId,
		DripNpcTemplateFamily family,
		DripNpcAttackStyle attackStyle,
		int walkCount,
		int attackCount)
	{
		DripNpcSheetPose[] walkFrames = TakeLoopingWalkFrames(poses, walkCount);
		DripNpcSheetPose[] attackFrames = attackStyle == DripNpcAttackStyle.None
			? Array.Empty<DripNpcSheetPose>()
			: TakeRepeatingTail(CreateEnemyAttackSequence(templateId, attackStyle, family), attackCount);
		DripNpcSheetPose[] finalPoses = new DripNpcSheetPose[1 + walkFrames.Length + attackFrames.Length];
		finalPoses[0] = poses[0];

		if (walkFrames.Length > 0)
			Array.Copy(walkFrames, 0, finalPoses, 1, walkFrames.Length);

		if (attackFrames.Length > 0)
			Array.Copy(attackFrames, 0, finalPoses, 1 + walkFrames.Length, attackFrames.Length);

		int attackStart = attackFrames.Length > 0 ? 1 + walkFrames.Length : 0;

		return new DripNpcSheetDefinition(finalPoses, new DripNpcSheetLayout(
			IdleFrame: 0,
			WalkStart: walkFrames.Length > 0 ? 1 : 0,
			WalkCount: walkFrames.Length,
			AttackStart: attackStart,
			AttackCount: attackFrames.Length,
			DeathStart: attackFrames.Length > 0 ? attackStart : 0,
			DeathCount: attackFrames.Length > 0 ? attackFrames.Length : Math.Min(finalPoses.Length, 3)));
	}

	private static DripNpcSheetDefinition BuildAttackLeadWalkerDefinition(
		DripNpcSheetPose[] poses,
		DripNpcTemplateId templateId,
		DripNpcTemplateFamily family,
		DripNpcAttackStyle attackStyle,
		int walkCount,
		int attackCount,
		bool includeIdleFrame = true)
	{
		if (attackStyle == DripNpcAttackStyle.None)
			return BuildWalkerDefinition(poses, templateId, family, attackStyle, walkCount, attackCount);

		DripNpcSheetPose[] attackFrames = TakeRepeatingTail(CreateEnemyAttackSequence(templateId, attackStyle, family), attackCount);
		DripNpcSheetPose[] walkFrames = TakeLoopingWalkFrames(poses, walkCount);
		int idleCount = includeIdleFrame ? 1 : 0;
		DripNpcSheetPose[] finalPoses = new DripNpcSheetPose[attackFrames.Length + idleCount + walkFrames.Length];

		if (attackFrames.Length > 0)
			Array.Copy(attackFrames, 0, finalPoses, 0, attackFrames.Length);

		int walkStart;
		int idleFrame;
		if (includeIdleFrame)
		{
			finalPoses[attackFrames.Length] = poses[0];
			walkStart = attackFrames.Length + 1;
			idleFrame = attackFrames.Length;
		}
		else
		{
			walkStart = attackFrames.Length;
			idleFrame = Math.Clamp(walkStart, 0, Math.Max(0, finalPoses.Length - 1));
		}

		if (walkFrames.Length > 0)
			Array.Copy(walkFrames, 0, finalPoses, walkStart, walkFrames.Length);

		return new DripNpcSheetDefinition(finalPoses, new DripNpcSheetLayout(
			IdleFrame: idleFrame,
			WalkStart: walkFrames.Length > 0 ? walkStart : idleFrame,
			WalkCount: walkFrames.Length,
			AttackStart: 0,
			AttackCount: attackFrames.Length,
			DeathStart: 0,
			DeathCount: attackFrames.Length > 0 ? attackFrames.Length : Math.Min(finalPoses.Length, 3)));
	}

	private static void ReplaceAttackFrames(DripNpcSheetPose[] poses, int startIndex, DripNpcSheetPose[] replacements)
	{
		for (int index = 0; index < replacements.Length && startIndex + index < poses.Length; index++)
			poses[startIndex + index] = replacements[index];
	}

	private static DripNpcSheetPose[] CreateGuideAttackSequence(DripNpcAttackStyle attackStyle)
	{
		return attackStyle switch
		{
			DripNpcAttackStyle.Swing =>
			[
				Action(DripHeldItemPoseMode.MeleeWindup, frontArmRotation: ArmForwardHigh, backArmRotation: ArmRaised),
				Action(DripHeldItemPoseMode.MeleeSwing, frontArmRotation: ArmRecover, backArmRotation: ArmForwardLow),
				Action(DripHeldItemPoseMode.MeleeRecover, frontArmRotation: ArmRest, backArmRotation: -0.08f),
				Action(DripHeldItemPoseMode.MeleeRecover, frontArmRotation: ArmRest, backArmRotation: -0.08f),
				Action(DripHeldItemPoseMode.MeleeRecover, frontArmRotation: ArmRest, backArmRotation: -0.08f),
			],
			DripNpcAttackStyle.Magic =>
			[
				Action(DripHeldItemPoseMode.CastHigh, frontArmRotation: -1.18f, backArmRotation: -0.68f),
				Action(DripHeldItemPoseMode.CastMid, frontArmRotation: -0.82f, backArmRotation: -0.42f),
				Action(DripHeldItemPoseMode.CastLow, frontArmRotation: -0.38f, backArmRotation: -0.1f),
				Action(DripHeldItemPoseMode.CastMid, frontArmRotation: -0.82f, backArmRotation: -0.42f),
				Action(DripHeldItemPoseMode.CastLow, frontArmRotation: -0.38f, backArmRotation: -0.1f),
			],
			DripNpcAttackStyle.Throw =>
			[
				Action(DripHeldItemPoseMode.AimHigh, frontArmRotation: ArmForwardHigh, backArmRotation: -0.82f),
				Action(DripHeldItemPoseMode.AimMid, frontArmRotation: ArmForwardMid, backArmRotation: -0.46f),
				Action(DripHeldItemPoseMode.ShootMid, frontArmRotation: -0.46f, backArmRotation: -0.22f),
				Action(DripHeldItemPoseMode.AimMid, frontArmRotation: ArmForwardMid, backArmRotation: -0.46f),
				Action(DripHeldItemPoseMode.AimMid, frontArmRotation: ArmForwardMid, backArmRotation: -0.46f),
			],
			DripNpcAttackStyle.Shoot =>
			[
				Action(DripHeldItemPoseMode.AimHigh, frontArmRotation: ArmForwardHigh, backArmRotation: -0.82f),
				Action(DripHeldItemPoseMode.AimMid, frontArmRotation: ArmForwardMid, backArmRotation: -0.46f),
				Action(DripHeldItemPoseMode.ShootLow, frontArmRotation: ArmForwardLow, backArmRotation: -0.08f),
				Action(DripHeldItemPoseMode.AimMid, frontArmRotation: ArmForwardMid, backArmRotation: -0.46f),
				Action(DripHeldItemPoseMode.AimMid, frontArmRotation: ArmForwardMid, backArmRotation: -0.46f),
			],
			_ =>
			[
				Stand(),
				Stand(),
				Blink(),
				Stand(),
				Stand(),
			],
		};
	}

	private static DripNpcSheetPose[] CreateEnemyAttackSequence(DripNpcTemplateId templateId, DripNpcAttackStyle attackStyle, DripNpcTemplateFamily family)
	{
		switch (templateId)
		{
			case DripNpcTemplateId.PirateCaptain:
				return PirateCaptainAttackPoses6;
			case DripNpcTemplateId.PirateCrossbower:
				return CrossbowerAttackPoses4;
			case DripNpcTemplateId.PirateDeadeye:
				return DeadeyeAttackPoses4;
			case DripNpcTemplateId.SkeletonSniper:
			case DripNpcTemplateId.TacticalSkeleton:
				return SniperAttackPoses5;
			case DripNpcTemplateId.VortexRifleman:
				return VortexAttackPoses4;
			case DripNpcTemplateId.ArmedZombie:
				return ArmedZombieAttackPoses4;
		}

		return attackStyle switch
		{
			DripNpcAttackStyle.Swing =>
			[
				Action(DripHeldItemPoseMode.MeleeWindup, frontArmRotation: ArmForwardHigh, backArmRotation: ArmRaised),
				Action(DripHeldItemPoseMode.MeleeSwing, frontArmRotation: ArmRecover, backArmRotation: ArmForwardLow),
				Action(DripHeldItemPoseMode.MeleeRecover, frontArmRotation: ArmRest, backArmRotation: -0.08f),
			],
			DripNpcAttackStyle.Magic => EnemyCasterAttackPoses,
			DripNpcAttackStyle.Throw => family == DripNpcTemplateFamily.Gunner
				?
				[
					Action(DripHeldItemPoseMode.AimMid, frontArmRotation: -0.48f, backArmRotation: -0.34f),
					Action(DripHeldItemPoseMode.AimLow, frontArmRotation: -0.12f, backArmRotation: -0.02f),
					Action(DripHeldItemPoseMode.ShootLow, frontArmRotation: -0.06f, backArmRotation: 0.08f),
				]
				:
				[
					Action(DripHeldItemPoseMode.AimHigh, frontArmRotation: ArmForwardHigh, backArmRotation: -0.86f),
					Action(DripHeldItemPoseMode.AimMid, frontArmRotation: ArmForwardMid, backArmRotation: -0.46f),
					Action(DripHeldItemPoseMode.ShootMid, frontArmRotation: -0.48f, backArmRotation: -0.28f),
				],
			DripNpcAttackStyle.Shoot => family switch
			{
				DripNpcTemplateFamily.Archer when templateId == DripNpcTemplateId.GoblinArcher => ArcherAttackPoses5,
				DripNpcTemplateFamily.Archer => ArcherAttackPoses4,
				DripNpcTemplateFamily.Gunner => SniperAttackPoses5,
				_ =>
				[
					Action(DripHeldItemPoseMode.AimHigh, frontArmRotation: ArmForwardHigh, backArmRotation: -0.86f),
					Action(DripHeldItemPoseMode.AimMid, frontArmRotation: ArmForwardMid, backArmRotation: -0.46f),
					Action(DripHeldItemPoseMode.ShootMid, frontArmRotation: -0.48f, backArmRotation: -0.28f),
				],
			},
			_ => Array.Empty<DripNpcSheetPose>(),
		};
	}

	private static Dictionary<DripNpcTemplateId, DripNpcSheetPose[]> BuildPoseLookup()
	{
		return new Dictionary<DripNpcTemplateId, DripNpcSheetPose[]>
		{
			[DripNpcTemplateId.Guide] = GuidePoses,
			[DripNpcTemplateId.GoblinPeon] = GoblinMeleePoses,
			[DripNpcTemplateId.GoblinThief] = GoblinMeleePoses,
			[DripNpcTemplateId.GoblinWarrior] = GoblinMeleePoses,
			[DripNpcTemplateId.GoblinScout] = GoblinScoutPoses,
			[DripNpcTemplateId.Zombie] = ZombiePoses,
			[DripNpcTemplateId.Skeleton] = SkeletonMeleePoses,
			[DripNpcTemplateId.AngryBones] = AngryBonesPoses,
			[DripNpcTemplateId.PirateDeckhand] = PirateMeleePoses,
			[DripNpcTemplateId.PirateCorsair] = PirateMeleePoses,
			[DripNpcTemplateId.PirateCaptain] = PirateMeleePoses,
			[DripNpcTemplateId.GoblinSorcerer] = CasterPoses,
			[DripNpcTemplateId.DarkCaster] = CasterPoses,
			[DripNpcTemplateId.Tim] = CasterPoses,
			[DripNpcTemplateId.RaggedCaster] = CasterPoses,
			[DripNpcTemplateId.Necromancer] = CasterPoses,
			[DripNpcTemplateId.Diabolist] = CasterPoses,
			[DripNpcTemplateId.GoblinArcher] = ArcherPoses,
			[DripNpcTemplateId.SkeletonArcher] = ArcherPoses,
			[DripNpcTemplateId.ElfArcher] = ArcherPoses,
			[DripNpcTemplateId.CultistArcherBlue] = ArcherPoses,
			[DripNpcTemplateId.CultistArcherWhite] = ArcherPoses,
			[DripNpcTemplateId.PirateCrossbower] = ArcherPoses,
			[DripNpcTemplateId.PirateDeadeye] = GunnerPoses,
			[DripNpcTemplateId.SkeletonSniper] = GunnerPoses,
			[DripNpcTemplateId.TacticalSkeleton] = GunnerPoses,
			[DripNpcTemplateId.VortexRifleman] = GunnerPoses,
			[DripNpcTemplateId.ArmedZombie] = GunnerPoses,
		};
	}

	private static DripNpcSheetDefinition EnsureVanillaFrameCount(DripNpcTemplateId templateId, DripNpcSheetDefinition definition)
	{
		int targetFrameCount = DripNpcTemplateRuntimeCatalog.Get(templateId).VanillaFrameCount;
		if (definition.Poses.Length == targetFrameCount)
			return definition;

		DripNpcSheetPose[] resized = TakeRepeatingTail(definition.Poses, targetFrameCount);
		DripNpcSheetLayout layout = definition.Layout;
		int attackStart = Math.Clamp(layout.AttackStart, 0, Math.Max(0, resized.Length - 1));
		int attackCount = Math.Clamp(layout.AttackCount, 0, Math.Max(0, resized.Length - attackStart));
		int deathStart = attackCount > 0 ? attackStart : Math.Clamp(layout.DeathStart, 0, Math.Max(0, resized.Length - 1));
		int deathCount = attackCount > 0
			? attackCount
			: Math.Clamp(layout.DeathCount, 0, Math.Max(1, resized.Length - deathStart));

		return new DripNpcSheetDefinition(resized, new DripNpcSheetLayout(
			IdleFrame: Math.Clamp(layout.IdleFrame, 0, Math.Max(0, resized.Length - 1)),
			WalkStart: Math.Clamp(layout.WalkStart, 0, Math.Max(0, resized.Length - 1)),
			WalkCount: Math.Clamp(layout.WalkCount, 0, Math.Max(0, resized.Length - Math.Clamp(layout.WalkStart, 0, Math.Max(0, resized.Length - 1)))),
			AttackStart: attackStart,
			AttackCount: attackCount,
			DeathStart: deathStart,
			DeathCount: deathCount));
	}

	private static DripNpcSheetPose[] TakeLoopingWalkFrames(DripNpcSheetPose[] poses, int count)
	{
		if (count <= 0)
			return Array.Empty<DripNpcSheetPose>();

		int walkStart = poses.Length > 20 ? 1 : 1;
		int walkLength = poses.Length > 20 ? 15 : 14;
		DripNpcSheetPose[] walkSeed = poses[walkStart..Math.Min(poses.Length, walkStart + walkLength)];
		return TakeLooping(walkSeed, count);
	}

	private static DripNpcSheetPose[] TakeLooping(IReadOnlyList<DripNpcSheetPose> source, int count)
	{
		if (count <= 0 || source.Count == 0)
			return Array.Empty<DripNpcSheetPose>();

		DripNpcSheetPose[] result = new DripNpcSheetPose[count];
		for (int index = 0; index < count; index++)
			result[index] = source[index % source.Count];

		return result;
	}

	private static DripNpcSheetPose[] TakeRepeatingTail(IReadOnlyList<DripNpcSheetPose> source, int count)
	{
		if (count <= 0 || source.Count == 0)
			return Array.Empty<DripNpcSheetPose>();

		DripNpcSheetPose[] result = new DripNpcSheetPose[count];
		for (int index = 0; index < count; index++)
			result[index] = source[Math.Min(index, source.Count - 1)];

		return result;
	}

	private static DripNpcSheetPose Action(
		DripHeldItemPoseMode heldItemPose,
		int eyeFrame = 0,
		float? frontArmRotation = null,
		float? backArmRotation = null)
	{
		return new DripNpcSheetPose(3, 2, eyeFrame, frontArmRotation, backArmRotation, heldItemPose);
	}

	private static DripNpcSheetPose Hold(
		DripHeldItemPoseMode heldItemPose,
		int eyeFrame = 0,
		float? frontArmRotation = null,
		float? backArmRotation = null)
	{
		return new DripNpcSheetPose(6, 6, eyeFrame, frontArmRotation, backArmRotation, heldItemPose);
	}

	private static DripNpcSheetPose Blink(float? frontArmRotation = null, float? backArmRotation = null)
	{
		// The saved sheets kept looking one frame short because the old standing pair was exporting
		// almost fully transparent in row 0. Using the same visible body+legs frame as the walk seed
		// keeps the idle row real instead of giving us a ghost frame at the top of every sheet.
		return new DripNpcSheetPose(6, 6, 7, frontArmRotation, backArmRotation);
	}

	private static DripNpcSheetPose Stand(
		float? frontArmRotation = null,
		float? backArmRotation = null,
		DripHeldItemPoseMode heldItemPose = DripHeldItemPoseMode.None)
	{
		return new DripNpcSheetPose(6, 6, 0, frontArmRotation, backArmRotation, heldItemPose);
	}

	private static DripNpcSheetPose Walk(
		int bodyFrame,
		int legFrame = -1,
		int eyeFrame = 0,
		float? frontArmRotation = null,
		float? backArmRotation = null,
		DripHeldItemPoseMode heldItemPose = DripHeldItemPoseMode.None)
	{
		return new DripNpcSheetPose(
			bodyFrame,
			legFrame >= 0 ? legFrame : bodyFrame,
			eyeFrame,
			frontArmRotation,
			backArmRotation,
			heldItemPose);
	}
}
