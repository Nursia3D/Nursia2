using DigitalRiseModel;
using DigitalRiseModel.Animation;
using Microsoft.Xna.Framework;
using Nursia.SceneGraph;

namespace Character;

/// <summary>
/// Owns character movement, jumping, weapon state, sword attachment, and animation updates.
/// </summary>
internal sealed class CharacterController
{
	/// <summary>
	/// Upward speed at takeoff. With the gravity below this gives an apex of about 1.75 m and an
	/// air time of about one second.
	/// </summary>
	private const float JumpSpeed = 7f;

	/// <summary>Downward acceleration while airborne.</summary>
	private const float Gravity = 14f;

	/// <summary>Shortest time the landing pose is held after touch-down.</summary>
	private static readonly TimeSpan MinLandingHold = TimeSpan.FromMilliseconds(120);

	private const float FieldSize = 40f;
	private const float MoveSpeed = 4f;
	private const float FieldMargin = 0.5f;

	// The Mixamo character stands with its back to -Z after the loader's winding fix, so it walks
	// toward +Z. In its own space +X is its left and -X is its right.
	private static readonly Vector3 ModelForward = Vector3.UnitZ;

	/// <summary>
	/// The bone the sword rides while sheathed on the back. Matches the tutorial's <c>StepX</c>
	/// sample, which mounts the sheathed sword to <c>mixamorig:Spine</c>.
	/// </summary>
	private const string SwordBoneName = "mixamorig:Spine";

	/// <summary>
	/// The bone the sword is held in while drawn.
	/// </summary>
	private const string SwordHandBoneName = "mixamorig:RightHand";

	/// <summary>
	/// Sword mount while sheathed on the back, relative to the spine bone: offset (-5, 0, -20),
	/// 16x scale and a 180 degree turn about Z so the pommel rises above the shoulder and the
	/// blade crosses the back.
	/// </summary>
	private static readonly Matrix SwordSheathedMount =
		ToMatrix(new Vector3(-5f, 0f, -20f), new Vector3(16f), 0f, 0f, 180f);

	/// <summary>
	/// Sword mount while drawn in the right hand, relative to the hand bone. Copied from the
	/// tutorial's <c>StepX</c> sample: offset (50, 0, 0), 16x scale and a 270 degree turn about Z.
	/// </summary>
	private static readonly Matrix SwordDrawnMount =
		ToMatrix(new Vector3(50f, 0f, 0f), new Vector3(16f), 0f, 0f, 270f);

	/// <summary>
	/// Where the sword currently is: on the back, moving to the hand, held, or moving back.
	/// </summary>
	private enum WeaponState
	{
		Sheathed,
		Drawing,
		Drawn,
		Sheathing
	}

	private readonly DrModel _characterModel;
	private readonly DrModelInstance _characterInstance;
	private readonly CharacterAnimator _animator;
	private readonly int _spineIndex;
	private readonly int _handIndex;
	private readonly BoneAttachment _swordAttachment;

	private Vector3 _position;
	private float _height;
	private float _facing;
	private bool _swordInHand;

	/// <summary>Current vertical speed while airborne.</summary>
	private float _verticalSpeed;

	/// <summary>True while the character is in the air or playing the landing clip.</summary>
	private bool _isJumping;

	/// <summary>Time spent playing the landing clip after touch-down.</summary>
	private TimeSpan _landingTime;

	/// <summary>True once the character has started descending and the landing clip is playing.</summary>
	private bool _descentStarted;

	/// <summary>Current weapon state; the sword is sheathed on the back by default.</summary>
	private WeaponState _weaponState = WeaponState.Sheathed;

	/// <summary>The upper-body action currently layered over locomotion, if any.</summary>
	private WeaponAction _action;

	/// <summary>Time elapsed in the current layered action, used to end it and to re-seek on a base switch.</summary>
	private TimeSpan _actionElapsed;

	/// <summary>Length of the current layered action.</summary>
	private TimeSpan _actionDuration;

	/// <summary>True while the R key is held, so a press is handled once.</summary>
	private bool _drawWasDown;

	/// <summary>True while Space is held, so a jump starts once.</summary>
	private bool _spaceWasDown;

	/// <summary>Elapsed time of the current frame, used to advance the slash independently of the clip.</summary>
	private TimeSpan _lastDeltaTime;

	public CharacterController(
		DrModel characterModel,
		DrModelInstance characterInstance,
		ModelNode characterNode,
		ModelNode swordNode)
	{
		ArgumentNullException.ThrowIfNull(characterModel);
		ArgumentNullException.ThrowIfNull(characterInstance);
		ArgumentNullException.ThrowIfNull(characterNode);
		ArgumentNullException.ThrowIfNull(swordNode);

		_characterModel = characterModel;
		_characterInstance = characterInstance;
		_animator = new CharacterAnimator(characterModel, characterInstance);

		_spineIndex = RequireBoneIndex(characterModel, SwordBoneName);
		_handIndex = RequireBoneIndex(characterModel, SwordHandBoneName);
		_swordAttachment = characterNode.AttachToBone(swordNode, _spineIndex, SwordSheathedMount);
	}

	/// <summary>
	/// Gets the character's position on the field. The Y component is always zero; use
	/// <see cref="Height"/> for the vertical offset.
	/// </summary>
	public Vector3 Position => _position;

	/// <summary>
	/// Gets the character's height above the field, used while jumping.
	/// </summary>
	public float Height => _height;

	/// <summary>
	/// Gets the character's facing direction in world space.
	/// </summary>
	public Vector3 Forward => Vector3.TransformNormal(ModelForward, Matrix.CreateRotationY(_facing));

	public AnimationTreeNode? AnimationTree => _animator.CurrentTree;

	public TimeSpan AnimationTime => _animator.Time;

	/// <summary>
	/// Turns the character by the given angle in radians.
	/// </summary>
	public void Turn(float angle)
	{
		_facing += angle;
	}

	public void PlayLocomotion(bool moving)
	{
		_animator.PlayLocomotion(moving, _swordInHand);
	}

	public void Update(
		float deltaSeconds,
		TimeSpan deltaTime,
		Vector2 moveInput,
		bool drawDown,
		bool slashPressed,
		bool jumpDown)
	{
		_lastDeltaTime = deltaTime;
		bool moving = moveInput != Vector2.Zero;

		HandleWeaponInput(drawDown, _isJumping, moving);

		if (slashPressed)
		{
			StartAction(WeaponAction.Slashing, _isJumping, moving);
		}

		UpdateWeaponState();

		UpdateJump(jumpDown, moving, deltaTime, deltaSeconds);

		Move(moveInput, deltaSeconds);

		// A layered action owns the upper body while locomotion keeps the legs moving, so the
		// character keeps travelling; a jump clip owns the whole body and replaces the pose.
		if (!_isJumping)
		{
			if (_action != WeaponAction.None)
			{
				_animator.PlayAction(_action, moving, _actionElapsed);
			}
			else
			{
				_animator.PlayLocomotion(moving, _swordInHand);
			}
		}

		_animator.Update(deltaTime);

		// The clip drives local transforms, so movement is applied afterwards.
		ApplyTransform();
	}

	private bool SwordInHand
	{
		get => _swordInHand;
		set
		{
			if (_swordInHand == value)
			{
				return;
			}

			_swordInHand = value;
			_swordAttachment.BoneIndex = value ? _handIndex : _spineIndex;
			_swordAttachment.LocalTransform = value ? SwordDrawnMount : SwordSheathedMount;
		}
	}

	private void UpdateJump(
		bool spaceDown,
		bool moving,
		TimeSpan deltaTime,
		float deltaSeconds)
	{
		// A draw or sheath transition owns the upper body, so jumping only starts once the sword
		// has settled in the back or the hand, matching the tutorial sample.
		bool weaponSettled = _weaponState is WeaponState.Sheathed or WeaponState.Drawn;

		if (spaceDown && !_spaceWasDown && !_isJumping && weaponSettled)
		{
			// A jump replaces the whole body, so an upper-body action cannot continue over it.
			// Ending it settles the weapon state so the sword stays where it actually is.
			CancelAction();

			_isJumping = true;
			_verticalSpeed = JumpSpeed;
			_landingTime = TimeSpan.Zero;
			_descentStarted = false;
			_animator.PlayClip(CharacterAnimator.JumpStartClip, AnimationFlags.None);
		}

		_spaceWasDown = spaceDown;

		if (!_isJumping)
		{
			return;
		}

		if (_height > 0f || _verticalSpeed > 0f)
		{
			// Airborne: integrate the arc.
			_verticalSpeed -= Gravity * deltaSeconds;
			_height = MathF.Max(0f, _height + _verticalSpeed * deltaSeconds);

			// JumpEnd is itself the fall-and-land animation, so it starts at the apex where the
			// physical descent begins. Starting it at touch-down would show the descent twice:
			// once from gravity, then again from the clip.
			if (!_descentStarted && _verticalSpeed <= 0f)
			{
				_descentStarted = true;
				_animator.PlayClip(CharacterAnimator.JumpEndClip, AnimationFlags.None);
			}

			if (_height <= 0f && _verticalSpeed <= 0f)
			{
				_height = 0f;
				_verticalSpeed = 0f;
				_landingTime = TimeSpan.Zero;

				// The arc ended without passing through an apex (for example a tiny delta time),
				// so the landing clip still has to be started.
				if (!_descentStarted)
				{
					_descentStarted = true;
					_animator.PlayClip(CharacterAnimator.JumpEndClip, AnimationFlags.None, hardCut: true);
				}

				// Running landings hand straight back to the run cycle. Holding the landing pose
				// while the character keeps travelling would drag planted feet across the ground.
				if (moving)
				{
					EndJump(moving: true);
				}
			}

			return;
		}

		// On the ground: let the landing clip settle, then hand back to idle. A player who starts
		// moving during the settle resumes the run immediately instead of sliding on planted feet.
		_landingTime += deltaTime;

		if (moving)
		{
			EndJump(moving: true);
			return;
		}

		bool landingFinished = !_animator.IsPlaying
			|| _animator.Time >= _animator.Duration;

		if (_landingTime >= MinLandingHold && landingFinished)
		{
			EndJump(moving: false);
		}
	}

	private void EndJump(bool moving)
	{
		_isJumping = false;
		_animator.PlayLocomotion(moving, _swordInHand);
	}

	private void HandleWeaponInput(bool drawDown, bool isJumping, bool moving)
	{
		if (drawDown && !_drawWasDown && !isJumping)
		{
			if (_weaponState == WeaponState.Sheathed)
			{
				_weaponState = WeaponState.Drawing;
				StartAction(WeaponAction.Drawing, isJumping, moving);
			}
			else if (_weaponState == WeaponState.Drawn)
			{
				_weaponState = WeaponState.Sheathing;
				StartAction(WeaponAction.Sheathing, isJumping, moving);
			}
		}

		_drawWasDown = drawDown;
	}

	private void StartAction(WeaponAction action, bool isJumping, bool moving)
	{
		if (isJumping
			|| _action != WeaponAction.None
			|| !CanStart(action))
		{
			return;
		}

		_action = action;
		_actionElapsed = TimeSpan.Zero;
		_actionDuration = _animator.GetActionDuration(action);
		_animator.StartAction(action, moving);
	}

	private bool CanStart(WeaponAction action)
	{
		return action switch
		{
			WeaponAction.Drawing => _weaponState == WeaponState.Drawing,
			WeaponAction.Sheathing => _weaponState == WeaponState.Sheathing,
			WeaponAction.Slashing => _weaponState == WeaponState.Drawn,
			_ => false
		};
	}

	private void CancelAction()
	{
		if (_action == WeaponAction.None)
		{
			return;
		}

		_action = WeaponAction.None;
		_weaponState = SwordInHand ? WeaponState.Drawn : WeaponState.Sheathed;
	}

	private void UpdateWeaponState()
	{
		if (_action == WeaponAction.None)
		{
			return;
		}

		_actionElapsed += _lastDeltaTime;

		// Draw and sheath run the same clip in opposite directions. In the forward draw the sword
		// reaches the hand a third of the way in; playing it backwards, that moment is two thirds
		// of the way through, so the sheath must keep the sword in hand that long.
		if (_action is WeaponAction.Drawing or WeaponAction.Sheathing)
		{
			bool drawing = _action == WeaponAction.Drawing;
			TimeSpan switchPoint = TimeSpan.FromTicks((_actionDuration.Ticks / 3) * (drawing ? 1 : 2));
			bool pastSwitchPoint = _actionElapsed >= switchPoint;

			if (drawing && !SwordInHand && pastSwitchPoint)
			{
				SwordInHand = true;
			}
			else if (!drawing && SwordInHand && pastSwitchPoint)
			{
				SwordInHand = false;
			}
		}

		if (_actionElapsed < _actionDuration)
		{
			return;
		}

		WeaponAction finished = _action;
		_action = WeaponAction.None;

		if (finished == WeaponAction.Drawing)
		{
			SwordInHand = true;
			_weaponState = WeaponState.Drawn;
		}
		else if (finished == WeaponAction.Sheathing)
		{
			SwordInHand = false;
			_weaponState = WeaponState.Sheathed;
		}
		else if (finished == WeaponAction.Slashing)
		{
			_weaponState = WeaponState.Drawn;
		}
	}

	private void Move(Vector2 input, float deltaSeconds)
	{
		if (input == Vector2.Zero)
		{
			return;
		}

		input.Normalize();

		Vector3 forward = Forward;
		Vector3 right = Vector3.Cross(Vector3.Up, forward);

		_position += (forward * input.Y + right * input.X) * (MoveSpeed * deltaSeconds);

		float limit = FieldSize * 0.5f - FieldMargin;
		_position = new Vector3(
			Math.Clamp(_position.X, -limit, limit),
			0f,
			Math.Clamp(_position.Z, -limit, limit));
	}

	private void ApplyTransform()
	{
		if (_characterModel.Root is not { } root)
		{
			return;
		}

		Matrix transform =
			Matrix.CreateRotationY(_facing)
			* Matrix.CreateTranslation(_position + Vector3.Up * _height);

		_characterInstance.SetLocalTransform(root.Index, transform);
	}

	private static int RequireBoneIndex(DrModel model, string name)
	{
		return model.FindBoneByName(name)?.Index
			?? throw new InvalidOperationException($"The model has no bone named '{name}'.");
	}

	private static Matrix ToMatrix(
		Vector3 position,
		Vector3 scale,
		float yaw,
		float pitch,
		float roll)
	{
		Matrix scaleTransform = Matrix.CreateScale(scale);
		Matrix rotation = Matrix.CreateFromYawPitchRoll(
			MathHelper.ToRadians(yaw),
			MathHelper.ToRadians(pitch),
			MathHelper.ToRadians(roll));
		Matrix translation = Matrix.CreateTranslation(position);

		return scaleTransform * rotation * translation;
	}
}
