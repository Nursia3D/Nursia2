using Microsoft.Xna.Framework;

namespace Nursia.SceneGraph.Landscape;

/// <summary>
/// Stores height values on a regular grid for a terrain.
/// </summary>
public sealed class HeightField
{
	private readonly float[] _heights;

	/// <summary>
	/// Initializes a new instance of the <see cref="HeightField"/> class.
	/// </summary>
	/// <param name="columns">The number of columns in the height field.</param>
	/// <param name="rows">The number of rows in the height field.</param>
	/// <exception cref="ArgumentOutOfRangeException">
	/// <paramref name="columns"/> or <paramref name="rows"/> is less than 2.
	/// </exception>
	public HeightField(int columns, int rows)
	{
		if (columns < 2)
		{
			throw new ArgumentOutOfRangeException(nameof(columns), "Columns must be at least 2.");
		}

		if (rows < 2)
		{
			throw new ArgumentOutOfRangeException(nameof(rows), "Rows must be at least 2.");
		}

		Columns = columns;
		Rows = rows;
		_heights = new float[columns * rows];
	}

	/// <summary>
	/// Initializes a new instance of the <see cref="HeightField"/> class from height data.
	/// </summary>
	/// <param name="heights">Row-major height data.</param>
	/// <param name="columns">The number of columns in the height field.</param>
	/// <param name="rows">The number of rows in the height field.</param>
	/// <exception cref="ArgumentNullException">
	/// <paramref name="heights"/> is <see langword="null"/>.
	/// </exception>
	/// <exception cref="ArgumentOutOfRangeException">
	/// <paramref name="columns"/> or <paramref name="rows"/> is less than 2.
	/// </exception>
	/// <exception cref="ArgumentException">
	/// The length of <paramref name="heights"/> does not match the dimensions.
	/// </exception>
	public HeightField(float[] heights, int columns, int rows)
		: this(columns, rows)
	{
		ArgumentNullException.ThrowIfNull(heights);

		if (heights.Length != columns * rows)
		{
			throw new ArgumentException("Height data length must equal columns multiplied by rows.", nameof(heights));
		}

		Array.Copy(heights, _heights, heights.Length);
	}

	/// <summary>
	/// Gets the number of columns in the height field.
	/// </summary>
	public int Columns { get; }

	/// <summary>
	/// Gets the number of rows in the height field.
	/// </summary>
	public int Rows { get; }

	/// <summary>
	/// Gets or sets the height at the specified grid cell.
	/// </summary>
	/// <param name="column">The column index.</param>
	/// <param name="row">The row index.</param>
	/// <exception cref="ArgumentOutOfRangeException">
	/// <paramref name="column"/> or <paramref name="row"/> is outside the height field.
	/// </exception>
	public float this[int column, int row]
	{
		get
		{
			if (column < 0 || column >= Columns)
			{
				throw new ArgumentOutOfRangeException(nameof(column));
			}

			if (row < 0 || row >= Rows)
			{
				throw new ArgumentOutOfRangeException(nameof(row));
			}

			return _heights[column + row * Columns];
		}
		set
		{
			if (column < 0 || column >= Columns)
			{
				throw new ArgumentOutOfRangeException(nameof(column));
			}

			if (row < 0 || row >= Rows)
			{
				throw new ArgumentOutOfRangeException(nameof(row));
			}

			_heights[column + row * Columns] = value;
		}
	}

	internal float[] Data => _heights;

	/// <summary>
	/// Gets the interpolated height at the specified grid coordinates.
	/// </summary>
	/// <param name="column">The column coordinate.</param>
	/// <param name="row">The row coordinate.</param>
	/// <returns>
	/// The bilinearly interpolated height, clamped to the height field boundaries.
	/// </returns>
	public float GetHeight(float column, float row)
	{
		column = Math.Clamp(column, 0f, Columns - 1);
		row = Math.Clamp(row, 0f, Rows - 1);

		int x1 = (int)column;
		int y1 = (int)row;
		int x2 = x1 + 1;
		int y2 = y1 + 1;
		float xFactor = column - x1;
		float yFactor = row - y1;
		float xFactorInverse = 1f - xFactor;
		float yFactorInverse = 1f - yFactor;

		if (x2 >= Columns && y2 >= Rows)
		{
			return _heights[x1 + y1 * Columns];
		}

		if (x2 >= Columns)
		{
			return _heights[x1 + y1 * Columns] * yFactorInverse
				+ _heights[x1 + y2 * Columns] * yFactor;
		}

		if (y2 >= Rows)
		{
			return _heights[x1 + y1 * Columns] * xFactorInverse
				+ _heights[x2 + y1 * Columns] * xFactor;
		}

		return _heights[x1 + y1 * Columns] * xFactorInverse * yFactorInverse
			+ _heights[x1 + y2 * Columns] * xFactorInverse * yFactor
			+ _heights[x2 + y2 * Columns] * xFactor * yFactor
			+ _heights[x2 + y1 * Columns] * xFactor * yFactorInverse;
	}

	/// <summary>
	/// Computes the surface normal at the specified grid cell from the height field gradient.
	/// </summary>
	/// <param name="sampleX">The sample column.</param>
	/// <param name="sampleZ">The sample row.</param>
	/// <param name="scale">The terrain scale applied to height field cells.</param>
	/// <returns>The normalized surface normal at the sample.</returns>
	public Vector3 ComputeNormal(int sampleX, int sampleZ, Vector3 scale)
	{
		int leftX = Math.Max(0, sampleX - 1);
		int rightX = Math.Min(Columns - 1, sampleX + 1);
		int upZ = Math.Max(0, sampleZ - 1);
		int downZ = Math.Min(Rows - 1, sampleZ + 1);

		float dx = (_heights[rightX + sampleZ * Columns] - _heights[leftX + sampleZ * Columns]) * scale.Y /
			MathF.Max((rightX - leftX) * scale.X, scale.X);
		float dz = (_heights[sampleX + downZ * Columns] - _heights[sampleX + upZ * Columns]) * scale.Y /
			MathF.Max((downZ - upZ) * scale.Z, scale.Z);
		return Vector3.Normalize(new Vector3(-dx, 1f, -dz));
	}
}
