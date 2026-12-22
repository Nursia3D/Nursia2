using DigitalRiseModel;
using DigitalRiseModel.Animation;

namespace Character;

internal enum WeaponAction
{
	None,
	Drawing,
	Sheathing,
	Slashing
}

/// <summary>
/// Owns the character animation controller, clip playback, and layered weapon action blends.
/// </summary>
internal sealed class CharacterAnimator
{
	public const string IdleClip = "Idle";
	public const string RunClip = "Run";
	public const string JumpStartClip = "JumpStart";
	public const string JumpEndClip = "JumpEnd";
	public const string IdleGreatSwordClip = "IdleGreatSword";
	public const string RunGreatSwordClip = "RunGreatSword";
	public const string DrawGreatSwordClip = "DrawGreatSword";
	public const string SlashGreatSwordClip = "SlashGreatSword";

	/// <summary>
	/// Bone whose subtree is the upper body: the spine, arms, hands and head. Everything outside it
	/// is the hips and legs. Note that the hips themselves must not anchor this filter, because their
	/// subtree also contains the spine and therefore the whole body.
	/// </summary>
	private const string UpperBodyBoneName = "mixamorig:Spine";

	/// <summary>Blend time when switching between the idle and run clips.</summary>
	private static readonly TimeSpan CrossfadeDuration = TimeSpan.FromMilliseconds(200);

	/// <summary>Blend time when entering or leaving a layered slash.</summary>
	private static readonly TimeSpan SlashTransition = TimeSpan.FromMilliseconds(120);

	/// <summary>
	/// One action, in the two forms it plays: layered over the run cycle while moving, or the
	/// action clip alone while standing still.
	/// </summary>
	private sealed class ActionBlend
	{
		private readonly AnimationBlendLayer _runAction;
		private readonly AnimationClipNode _idleClip;

		public ActionBlend(
			AnimationBlendNode overRun,
			AnimationClipNode idleClip,
			AnimationBlendLayer runAction)
		{
			OverRun = overRun;
			_idleClip = idleClip;
			_runAction = runAction;
			Duration = TimeSpan.FromSeconds(idleClip.Clip.Duration);
		}

		/// <summary>Gets the action layered over the run cycle.</summary>
		public AnimationBlendNode OverRun { get; }

		/// <summary>Gets the action alone while standing still.</summary>
		public AnimationClipNode IdleClip => _idleClip;

		/// <summary>Gets the action's own length, which can be shorter than a looping base.</summary>
		public TimeSpan Duration { get; }

		/// <summary>Gets the tree that matches whether the character is moving.</summary>
		public AnimationTreeNode For(bool moving)
		{
			return moving ? OverRun : _idleClip;
		}

		/// <summary>
		/// Returns this action with its clip played backwards, which turns the draw into the
		/// sheath. Both forms are flipped, so switching between running and standing mid-action
		/// does not change its direction.
		/// </summary>
		public ActionBlend WithReversedAction()
		{
			_runAction.Flags = AnimationFlags.PlayBackwards;
			_idleClip.Flags = AnimationFlags.PlayBackwards;
			return this;
		}
	}

	private readonly AnimationController _animation;
	private readonly ActionBlend _drawBlend;
	private readonly ActionBlend _sheathBlend;
	private readonly ActionBlend _slashBlend;
	private string _currentClip = string.Empty;

	public CharacterAnimator(DrModel model, DrModelInstance instance)
	{
		ArgumentNullException.ThrowIfNull(model);
		ArgumentNullException.ThrowIfNull(instance);

		_animation = new AnimationController(instance);

		AnimationClip draw = model.Animations[DrawGreatSwordClip];
		AnimationClip slash = model.Animations[SlashGreatSwordClip];
		AnimationClip run = model.Animations[RunClip];
		AnimationClip runGreatSword = model.Animations[RunGreatSwordClip];

		// The spine subtree is exactly the upper body: spine, arms, hands and head. Everything
		// outside it is the hips and legs, which keep running underneath the action.
		HashSet<int> upperBody = model.CreateBoneFilter(UpperBodyBoneName)
			?? throw new InvalidOperationException($"The model has no bone named '{UpperBodyBoneName}'.");
		HashSet<int> lowerBody = model.CreateInverseBoneFilter(upperBody);

		// Drawing starts sheathed, so its run blend uses the plain run clip; sheathing and the
		// slash need the greatsword in hand, so they use the greatsword run clip.
		_drawBlend = CreateActionBlend(draw, run, lowerBody, upperBody);
		_sheathBlend = CreateActionBlend(draw, runGreatSword, lowerBody, upperBody)
			.WithReversedAction();
		_slashBlend = CreateActionBlend(slash, runGreatSword, lowerBody, upperBody);
	}

	public AnimationTreeNode? CurrentTree => _animation.CurrentTree;

	public TimeSpan Time => _animation.Time;

	public TimeSpan Duration => _animation.Duration;

	public bool IsPlaying => _animation.IsPlaying;

	public void Update(TimeSpan elapsedTime)
	{
		_animation.Update(elapsedTime);
	}

	public void PlayLocomotion(bool moving, bool swordInHand)
	{
		string clipName = swordInHand
			? moving ? RunGreatSwordClip : IdleGreatSwordClip
			: moving ? RunClip : IdleClip;

		PlayClip(clipName, AnimationFlags.Loop);
	}

	public TimeSpan GetActionDuration(WeaponAction action)
	{
		return GetBlend(action).Duration;
	}

	public void StartAction(WeaponAction action, bool moving)
	{
		// PlayClip tracks the current clip by name, and a blend is not in that table, so clear it
		// or the return to locomotion after the action would be treated as a no-op.
		_currentClip = string.Empty;
		_animation.Crossfade(GetBlend(action).For(moving), SlashTransition, AnimationFlags.None);
	}

	public void PlayAction(WeaponAction action, bool moving, TimeSpan actionElapsed)
	{
		AnimationTreeNode target = GetBlend(action).For(moving);

		// PendingTree, not CurrentTree: during a crossfade CurrentTree is the blend node, so
		// comparing against it would restart the blend every frame.
		if (ReferenceEquals(_animation.PendingTree, target))
		{
			return;
		}

		_animation.Crossfade(target, SlashTransition, AnimationFlags.None);
		_animation.Seek(actionElapsed);
	}

	public void PlayClip(
		string clipName,
		AnimationFlags flags,
		bool hardCut = false)
	{
		if (_currentClip == clipName)
		{
			return;
		}

		bool applied = hardCut
			? _animation.Play(clipName, flags)
			: _animation.Crossfade(clipName, CrossfadeDuration, flags);

		if (applied)
		{
			_currentClip = clipName;
		}
	}

	private ActionBlend GetBlend(WeaponAction action)
	{
		return action switch
		{
			WeaponAction.Drawing => _drawBlend,
			WeaponAction.Sheathing => _sheathBlend,
			WeaponAction.Slashing => _slashBlend,
			_ => throw new ArgumentOutOfRangeException(
				nameof(action),
				action,
				"There is no layered blend for this action.")
		};
	}

	private static ActionBlend CreateActionBlend(
		AnimationClip actionClip,
		AnimationClip runBase,
		HashSet<int> lowerBody,
		HashSet<int> upperBody)
	{
		AnimationBlendNode overRun = CreateBlend(actionClip, runBase, lowerBody, upperBody, out AnimationBlendLayer runAction);

		// Standing still, the action clip plays on its own. The clip node carries its own flags, so
		// nothing is layered and no blend node is needed.
		return new ActionBlend(overRun, new AnimationClipNode(actionClip), runAction);
	}

	private static AnimationBlendNode CreateBlend(
		AnimationClip actionClip,
		AnimationClip baseClip,
		HashSet<int> lowerBody,
		HashSet<int> upperBody,
		out AnimationBlendLayer actionLayer)
	{
		var baseLayer = new AnimationBlendLayer(baseClip)
		{
			Flags = AnimationFlags.Loop
		};
		baseLayer.AddToBoneFilter(lowerBody);

		actionLayer = new AnimationBlendLayer(actionClip);
		actionLayer.AddToBoneFilter(upperBody);

		var blended = new AnimationBlendNode();
		blended.AddLayer(baseLayer);
		blended.AddLayer(actionLayer);

		return blended;
	}
}
