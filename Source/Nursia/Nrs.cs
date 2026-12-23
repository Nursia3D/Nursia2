using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Nursia;

/// <summary>
/// Provides global access to the running MonoGame game and its graphics device.
/// </summary>
public static partial class Nrs
{
	private static Game? _game;

	/// <summary>
	/// Gets or sets the game instance. Set this before using Nursia.
	/// </summary>
	/// <exception cref="ArgumentNullException">
	/// The assigned value is <see langword="null"/>.
	/// </exception>
	/// <exception cref="InvalidOperationException">
	/// The property is read before a game has been assigned.
	/// </exception>
	public static Game Game
	{
		get => _game ?? throw new InvalidOperationException("Nrs.Game must be set before using Nursia.");
		set
		{
			ArgumentNullException.ThrowIfNull(value);

			if (!ReferenceEquals(_game, value))
			{
				Effects.EffectCache.DisposeAll();
				_game = value;
			}
		}
	}

	/// <summary>
	/// Gets the graphics device of the current game.
	/// </summary>
	/// <exception cref="InvalidOperationException">
	/// <see cref="Game"/> has not been set.
	/// </exception>
	public static GraphicsDevice GraphicsDevice => Game.GraphicsDevice;
}
