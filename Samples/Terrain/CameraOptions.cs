using System.Globalization;
using Microsoft.Xna.Framework;

namespace Terrain;

internal readonly record struct CameraOptions(Vector3 Position, float Yaw, float Pitch, float Roll)
{
	public static bool TryParse(string? value, out CameraOptions options)
	{
		options = default;

		if (string.IsNullOrWhiteSpace(value))
		{
			return false;
		}

		string[] parts = value.Split(',');
		if (parts.Length != 6)
		{
			return false;
		}

		var values = new float[6];
		for (int i = 0; i < values.Length; ++i)
		{
			if (!float.TryParse(
				parts[i].Trim(),
				NumberStyles.Float,
				CultureInfo.InvariantCulture,
				out values[i]))
			{
				return false;
			}
		}

		options = new CameraOptions(
			new Vector3(values[0], values[1], values[2]),
			values[3],
			values[4],
			values[5]);
		return true;
	}
}
