using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using NPCForge.Core;
using Terraria;
using Terraria.Graphics;
using Terraria.ID;
using Terraria.ModLoader;

namespace NPCForge.Rendering;

public sealed class PlayerPreviewRenderer : IDisposable
{
	public const int WalkCycleFrameCount = 14;

	private RenderTarget2D? previewTarget;
	private SpriteViewMatrix? previewViewMatrix;
	private int cachedHeight = -1;
	private DripPreviewFrameRequest cachedRequest;
	private int cachedSessionVersion = -1;
	private int cachedWidth = -1;
	private string? lastErrorMessage;
	private Rectangle previewOpaqueBounds;
	private Color[]? previewPixels;

	public Texture2D? PreviewTexture => previewTarget;
	public string? LastErrorMessage => lastErrorMessage;
	public Rectangle PreviewOpaqueBounds => previewOpaqueBounds;

	public void Dispose()
	{
		RenderTarget2D? target = previewTarget;
		previewTarget = null;
		previewViewMatrix = null;
		cachedWidth = -1;
		cachedHeight = -1;
		cachedSessionVersion = -1;
		previewOpaqueBounds = Rectangle.Empty;
		previewPixels = null;

		if (target == null)
			return;

		try
		{
			Main.QueueMainThreadAction(() =>
			{
				try
				{
					target.Dispose();
				}
				catch
				{
					// Mod unload can happen while tML is shutting graphics down.
				}
			});
		}
		catch
		{
			// Mod unload can happen while tML is shutting graphics down.
			// Releasing the reference is enough to avoid hard unload failures here.
		}
	}

	public void Invalidate()
	{
		cachedSessionVersion = -1;
	}

	public Color[] CaptureFramePixels(DripEditorSession session, DripNpcAttackStyle attackStyle, DripPreviewFrameRequest request, int width, int height, float scale)
	{
		using var target = CreateRenderTarget(width, height);
		RenderIntoTarget(target, session, attackStyle, request, scale);

		Color[] pixels = new Color[width * height];
		target.GetData(pixels);
		return pixels;
	}

	public Color[] CaptureSheetFramePixels(DripEditorSession session, DripNpcAttackStyle attackStyle, DripPreviewFrameRequest request, int width, int height)
	{
		using var target = CreateRenderTarget(width, height);
		RenderIntoTarget(target, session, attackStyle, request, 1f, fixedSheetFrame: true);

		Color[] pixels = new Color[width * height];
		target.GetData(pixels);
		return pixels;
	}

	public DripPreviewFrameRequest CreatePreviewRequest(DripEditorSession session, DripNpcAttackStyle attackStyle, double totalTimeSeconds)
	{
		int step = session.AnimationMode switch
		{
			DripAnimationMode.Walk => (int)(totalTimeSeconds * 10d) % WalkCycleFrameCount,
			DripAnimationMode.GuideSheet => (int)(totalTimeSeconds * 6d) % DripNpcSheetCatalog.GetFrameCount(session.NpcTemplate, attackStyle),
			_ => 0,
		};

		return new DripPreviewFrameRequest(session.AnimationMode, session.Direction, step);
	}

	public void UpdatePreview(DripEditorSession session, DripNpcAttackStyle attackStyle, int width, int height, double totalTimeSeconds)
	{
		if (Main.dedServ || width <= 0 || height <= 0 || Main.instance?.GraphicsDevice == null)
			return;

		try
		{
			DripPreviewFrameRequest request = CreatePreviewRequest(session, attackStyle, totalTimeSeconds);

			if (previewTarget == null || cachedWidth != width || cachedHeight != height)
			{
				previewTarget?.Dispose();
				previewTarget = CreateRenderTarget(width, height);
				cachedWidth = width;
				cachedHeight = height;
				cachedSessionVersion = -1;
				previewOpaqueBounds = Rectangle.Empty;
				previewPixels = null;
			}

			if (cachedSessionVersion == session.Version && cachedRequest.Equals(request))
				return;

			RenderIntoTarget(previewTarget, session, attackStyle, request, session.Zoom);
			UpdateOpaqueBounds(previewTarget);
			cachedSessionVersion = session.Version;
			cachedRequest = request;
			lastErrorMessage = null;
		}
		catch (Exception exception)
		{
			string error = $"{exception.GetType().Name}: {exception.Message}";
			if (!string.Equals(lastErrorMessage, error, StringComparison.Ordinal))
				NPCForge.Instance?.Logger.Error($"NPC Forge preview render failure: {exception}");

			lastErrorMessage = error;
			cachedSessionVersion = -1;
			previewOpaqueBounds = Rectangle.Empty;
		}
	}

	private static Player BuildPlayer(DripEditorSession session, DripNpcAttackStyle attackStyle, DripPreviewFrameRequest request, int width, int height, float scale, bool fixedSheetFrame = false)
	{
		var player = new Player();
		session.ApplyTo(player);

		player.whoAmI = Main.myPlayer >= 0 ? Main.myPlayer : 0;
		player.isDisplayDollOrInanimate = true;
		player.socialIgnoreLight = true;
		player.position = fixedSheetFrame
			? new Vector2(
				width * 0.5f - player.width * 0.5f,
				height - player.height)
			: new Vector2(
				width * 0.5f - player.width * 0.5f,
				height * 0.5f - player.height * scale * 0.5f);
		player.bodyFrameCounter = 0d;
		player.legFrameCounter = 0d;
		player.headFrameCounter = 0d;
		player.direction = request.Direction;
		player.itemAnimation = 0;
		player.itemAnimationMax = 0;
		player.itemTime = 0;
		player.itemTimeMax = 0;
		player.itemRotation = 0f;
		player.velocity = Vector2.Zero;
		player.headRotation = 0f;
		player.headPosition = Vector2.Zero;
		player.bodyPosition = Vector2.Zero;
		player.legPosition = Vector2.Zero;
		player.fullRotation = 0f;
		player.mount.Reset();
		player.ResetEffects();
		player.ResetVisibleAccessories();
		player.ResetAdvancedShadows();

		ApplyEquipmentVisuals(player);
		player.DisplayDollUpdate();
		player.UpdateSocialShadow();
		ApplyAnimation(player, session, attackStyle, request);

		return player;
	}

	private static RenderTarget2D CreateRenderTarget(int width, int height)
	{
		return new RenderTarget2D(
			Main.instance.GraphicsDevice,
			width,
			height,
			false,
			SurfaceFormat.Color,
			DepthFormat.None,
			0,
			RenderTargetUsage.DiscardContents);
	}

	private static void ApplyAnimation(Player player, DripEditorSession session, DripNpcAttackStyle attackStyle, DripPreviewFrameRequest request)
	{
		if (request.Mode == DripAnimationMode.GuideSheet)
		{
			ApplySheetPose(player, session, attackStyle, request.Step, allowHeldItem: attackStyle != DripNpcAttackStyle.None);
			return;
		}

		int iterations = request.Mode switch
		{
			DripAnimationMode.Idle => 1,
			DripAnimationMode.Walk => Math.Max(1, request.Step + 1),
			DripAnimationMode.Jump => 2,
			_ => 1,
		};

		for (int tick = 0; tick < iterations; tick++)
		{
			switch (request.Mode)
			{
			case DripAnimationMode.Idle:
				player.velocity = Vector2.Zero;
				break;

			case DripAnimationMode.Walk:
				player.velocity = new Vector2(1.85f * request.Direction, 0f);
				break;

			case DripAnimationMode.Jump:
				player.velocity = new Vector2(0f, -5f);
				break;
			}

			player.PlayerFrame();
		}

		ApplyHeldItemPose(player, DripHeldItemPoseMode.Passive);
	}

	private static void ApplySheetPose(Player player, DripEditorSession session, DripNpcAttackStyle attackStyle, int frameIndex, bool allowHeldItem)
	{
		DripNpcSheetPose pose = DripNpcSheetCatalog.GetPose(session.NpcTemplate, attackStyle, frameIndex);
		player.velocity = Vector2.Zero;
		player.PlayerFrame();
		player.bodyFrame.Y = pose.BodyFrame * DripNpcSheetCatalog.PlayerFrameHeight;
		player.legFrame.Y = pose.LegFrame * DripNpcSheetCatalog.PlayerFrameHeight;
		player.headFrame.Y = 0;
		player.eyeHelper.CurrentEyeFrame = (Terraria.GameContent.PlayerEyeHelper.EyeFrame)pose.EyeFrame;

		DripHeldItemPoseMode heldItemPose = pose.HeldItemPose;
		if (heldItemPose == DripHeldItemPoseMode.None && attackStyle == DripNpcAttackStyle.Swing)
			heldItemPose = DripHeldItemPoseMode.Passive;

		bool appliedHeldItem = allowHeldItem && heldItemPose != DripHeldItemPoseMode.None && ApplyHeldItemPose(player, heldItemPose);
		if (appliedHeldItem)
			return;

		if (HasVisibleBodyOutfit(player))
			return;

		if (pose.FrontArmRotation.HasValue)
			player.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, pose.FrontArmRotation.Value * player.direction);

		if (pose.BackArmRotation.HasValue)
			player.SetCompositeArmBack(true, Player.CompositeArmStretchAmount.Full, pose.BackArmRotation.Value * player.direction);
	}

	private static bool HasVisibleBodyOutfit(Player player)
	{
		return !player.armor[1].IsAir || !player.armor[11].IsAir;
	}

	private static bool ApplyHeldItemPose(Player player, DripHeldItemPoseMode poseMode)
	{
		if (poseMode == DripHeldItemPoseMode.None || player.HeldItem.IsAir || !CanPreviewHeldItem(player.HeldItem))
			return false;

		Item heldItem = player.HeldItem;
		if (poseMode != DripHeldItemPoseMode.Passive && heldItem.useStyle <= ItemUseStyleID.None)
			poseMode = DripHeldItemPoseMode.Passive;

		player.lastVisualizedSelectedItem = heldItem.Clone();
		player.itemRotation = 0f;
		Rectangle heldItemFrame = Item.GetDrawHitbox(heldItem.type, player);

		if (poseMode == DripHeldItemPoseMode.Passive && heldItem.holdStyle > 0)
		{
			ApplyPassiveHoldPose(player, heldItem, heldItemFrame);
			return true;
		}

		if (poseMode is DripHeldItemPoseMode.MeleeWindup or DripHeldItemPoseMode.MeleeSwing or DripHeldItemPoseMode.MeleeRecover)
		{
			float progress = poseMode switch
			{
				DripHeldItemPoseMode.MeleeWindup => 0.12f,
				DripHeldItemPoseMode.MeleeSwing => 0.5f,
				_ => 0.82f,
			};

			ApplyMeleeHoldPose(player, heldItem, heldItemFrame, progress);
			return true;
		}

		(float animationFraction, float rotationAngle) = GetHeldItemAnimationProfile(poseMode);
		ApplyUseStyleHoldPose(player, heldItem, heldItemFrame, animationFraction, rotationAngle);
		return true;
	}

	private static bool CanPreviewHeldItem(Item item)
	{
		if (item.IsAir)
			return false;

		return item.useStyle > ItemUseStyleID.None
			|| item.holdStyle > 0
			|| item.fishingPole > 0
			|| item.shoot > ProjectileID.None
			|| Item.staff[item.type];
	}

	private static void ApplyPassiveHoldPose(Player player, Item heldItem, Rectangle heldItemFrame)
	{
		player.itemAnimation = 0;
		player.itemAnimationMax = 0;
		player.itemTime = 0;
		player.itemTimeMax = 0;
		player.itemRotation = 0f;

		if (heldItem.holdStyle == 2)
		{
			player.itemRotation = 0.79f * -player.direction;
			player.itemLocation = new Vector2(
				player.position.X + player.width * 0.5f + 6f * player.direction,
				player.position.Y + 16f);
			return;
		}

		if (heldItem.holdStyle is 3 or 5 or 8)
		{
			float armRotation = heldItem.holdStyle == 5
				? -0.39269912f * player.direction
				: -MathF.PI * 2f / 5f * player.direction;
			player.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, armRotation);
			player.SetCompositeArmBack(true, Player.CompositeArmStretchAmount.ThreeQuarters, armRotation);
			player.itemLocation = new Vector2(
				player.position.X + player.width * 0.5f + 6f * player.direction,
				player.position.Y + 30f);
			return;
		}

		if (heldItem.useStyle > ItemUseStyleID.None)
		{
			ApplyUseStyleHoldPose(player, heldItem, heldItemFrame, 0.55f, -0.18f);
			return;
		}

		player.itemLocation = new Vector2(
			player.position.X + player.width * 0.5f + (heldItemFrame.Width * 0.5f + 2f) * player.direction,
			player.position.Y + 24f + (heldItem.fishingPole > 0 ? 4f : 0f));
	}

	private static void ApplyMeleeHoldPose(Player player, Item heldItem, Rectangle heldItemFrame, float progress)
	{
		player.itemAnimationMax = Math.Max(Math.Max(heldItem.useAnimation, heldItem.useTime), 18);
		player.itemTimeMax = player.itemAnimationMax;
		player.itemAnimation = Math.Clamp((int)MathF.Round(player.itemAnimationMax * (1f - progress)), 1, player.itemAnimationMax);
		player.itemTime = Math.Max(1, player.itemAnimation);
		player.itemRotation = MathHelper.Lerp(-1.2f, 1.1f, progress) * -player.direction;

		float armRotation = player.itemRotation - MathF.PI / 2f * player.direction;
		player.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, armRotation);
		player.SetCompositeArmBack(true, Player.CompositeArmStretchAmount.ThreeQuarters, armRotation - 0.22f * player.direction);
		Vector2 handPosition = player.GetFrontHandPosition(Player.CompositeArmStretchAmount.Full, armRotation);
		player.itemLocation = handPosition - new Vector2(heldItemFrame.Width * 0.12f * player.direction, heldItemFrame.Height * 0.7f);
	}

	private static void ApplyUseStyleHoldPose(Player player, Item heldItem, Rectangle heldItemFrame, float animationFraction, float fallbackRotationAngle)
	{
		int maxFrames = Math.Max(Math.Max(heldItem.useAnimation, heldItem.useTime), 18);
		int currentFrames = Math.Clamp((int)MathF.Round(maxFrames * animationFraction), 1, maxFrames);

		player.itemAnimationMax = maxFrames;
		player.itemTimeMax = maxFrames;
		player.itemAnimation = currentFrames;
		player.itemTime = currentFrames;
		player.itemRotation = fallbackRotationAngle * player.direction;

		// Let Terraria drive ranged/magic use state so bows, guns, and staffs keep their
		// normal holdout behavior instead of us trying to fake the whole thing by hand.
		int previousMouseX = Main.mouseX;
		int previousMouseY = Main.mouseY;
		try
		{
			SetPreviewAimTarget(player, fallbackRotationAngle);
			player.ItemCheck_ApplyUseStyle(0f, heldItem, heldItemFrame);
		}
		finally
		{
			Main.mouseX = previousMouseX;
			Main.mouseY = previousMouseY;
		}

		if (player.itemAnimation <= 0)
			player.itemAnimation = currentFrames;

		if (player.itemTime <= 0)
			player.itemTime = currentFrames;
	}

	private static void SetPreviewAimTarget(Player player, float fallbackRotationAngle)
	{
		Vector2 aimDirection = new(MathF.Cos(fallbackRotationAngle) * player.direction, MathF.Sin(fallbackRotationAngle));
		if (aimDirection.LengthSquared() <= 0.001f)
			aimDirection = new Vector2(player.direction, 0f);
		else
			aimDirection.Normalize();

		Vector2 aimWorld = player.MountedCenter + aimDirection * 160f;
		Main.mouseX = (int)MathF.Round(aimWorld.X - Main.screenPosition.X);
		Main.mouseY = (int)MathF.Round(aimWorld.Y - Main.screenPosition.Y);
	}

	private static (float AnimationFraction, float RotationAngle) GetHeldItemAnimationProfile(DripHeldItemPoseMode poseMode)
	{
		return poseMode switch
		{
			DripHeldItemPoseMode.Passive => (0.55f, -0.18f),
			DripHeldItemPoseMode.CastHigh => (0.84f, -1.05f),
			DripHeldItemPoseMode.CastMid => (0.66f, -0.68f),
			DripHeldItemPoseMode.CastLow => (0.48f, -0.3f),
			DripHeldItemPoseMode.AimHigh => (0.88f, -0.92f),
			DripHeldItemPoseMode.AimMid => (0.68f, -0.44f),
			DripHeldItemPoseMode.AimLow => (0.52f, -0.1f),
			DripHeldItemPoseMode.AimForward => (0.8f, -0.02f),
			DripHeldItemPoseMode.AimSteep => (0.74f, -1.22f),
			DripHeldItemPoseMode.ShootHigh => (0.34f, -0.78f),
			DripHeldItemPoseMode.ShootMid => (0.28f, -0.36f),
			DripHeldItemPoseMode.ShootLow => (0.22f, -0.04f),
			DripHeldItemPoseMode.ShootForward => (0.3f, 0.04f),
			_ => (0.55f, 0f),
		};
	}

	private static void ApplyEquipmentVisuals(Player player)
	{
		for (int index = 0; index <= 2; index++)
		{
			if (!player.armor[index].IsAir)
			{
				player.ApplyEquipFunctional(player.armor[index], false);

				if (player.armor[10 + index].IsAir)
					player.ApplyEquipVanity(player.armor[index]);
			}
		}

		for (int index = 10; index <= 12; index++)
		{
			if (!player.armor[index].IsAir)
				player.ApplyEquipVanity(player.armor[index]);
		}

		for (int index = 3; index <= 9; index++)
		{
			if (player.armor[index].IsAir)
				continue;

			bool hideVisual = player.hideVisibleAccessory[index - 3];
			player.ApplyEquipFunctional(player.armor[index], hideVisual);
			player.UpdateVisibleAccessory(index, player.armor[index], hideVisual);

			if (player.armor[index + 10].IsAir && !hideVisual)
				player.ApplyEquipVanity(player.armor[index]);
		}

		for (int index = 13; index <= 19; index++)
		{
			if (!player.armor[index].IsAir)
				player.ApplyEquipVanity(player.armor[index]);
		}

		ApplyLookSlots(player);
		player.UpdateDyes();
		EquipLoader.EquipFrameEffects(player);
	}

	private static void ApplyLookSlots(Player player)
	{
		player.head = player.armor[0].headSlot;
		player.body = player.armor[1].bodySlot;
		player.legs = player.armor[2].legSlot;

		if (player.armor[10].headSlot >= 0)
			player.head = player.armor[10].headSlot;

		if (player.armor[11].bodySlot >= 0)
			player.body = player.armor[11].bodySlot;

		if (player.armor[12].legSlot >= 0)
			player.legs = player.armor[12].legSlot;
	}

	private void EnsureViewMatrix(int width, int height)
	{
		previewViewMatrix ??= new SpriteViewMatrix(Main.instance.GraphicsDevice);
		previewViewMatrix.Zoom = Vector2.One;
		previewViewMatrix.SetViewportOverride(new Viewport(0, 0, width, height));
	}

	private void RenderIntoTarget(RenderTarget2D target, DripEditorSession session, DripNpcAttackStyle attackStyle, DripPreviewFrameRequest request, float scale, bool fixedSheetFrame = false)
	{
		GraphicsDevice graphicsDevice = Main.instance.GraphicsDevice;
		SpriteViewMatrix previousViewMatrix = Main.GameViewMatrix;
		Vector2 previousScreenPosition = Main.screenPosition;
		RenderTargetBinding[] previousTargets = graphicsDevice.GetRenderTargets();
		bool began = false;

		try
		{
			EnsureViewMatrix(target.Width, target.Height);

			Main.GameViewMatrix = previewViewMatrix!;
			Main.screenPosition = Vector2.Zero;

			Player player = BuildPlayer(session, attackStyle, request, target.Width, target.Height, scale, fixedSheetFrame);

			graphicsDevice.SetRenderTarget(target);
			graphicsDevice.Clear(Color.Transparent);

			Main.spriteBatch.Begin(
				SpriteSortMode.Deferred,
				BlendState.AlphaBlend,
				SamplerState.LinearClamp,
				DepthStencilState.None,
				RasterizerState.CullCounterClockwise,
				null,
				Main.GameViewMatrix.TransformationMatrix);
			began = true;

			Main.PlayerRenderer.DrawPlayer(Main.Camera, player, player.position, 0f, Vector2.Zero, 0f, scale);
		}
		finally
		{
			if (began)
			{
				try
				{
					Main.spriteBatch.End();
				}
				catch
				{
					// Preserve the caller's ability to recover even if the preview draw failed.
				}
			}

			graphicsDevice.SetRenderTargets(previousTargets);
			Main.GameViewMatrix = previousViewMatrix;
			Main.screenPosition = previousScreenPosition;
			previewViewMatrix?.ClearViewportOverride();
		}
	}

	private void UpdateOpaqueBounds(RenderTarget2D target)
	{
		int pixelCount = target.Width * target.Height;
		if (previewPixels == null || previewPixels.Length != pixelCount)
			previewPixels = new Color[pixelCount];

		target.GetData(previewPixels);

		previewOpaqueBounds = DripOpaqueBoundsHelper.FindPrimaryOpaqueBounds(previewPixels, target.Width, target.Height);
	}
}
