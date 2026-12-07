using System;
using System.Globalization;

public static class NumberFormatter
{
	private static readonly string[] Suffixes = { "", "K", "M", "B", "T", "Qa", "Qi", "Sx", "Sp", "Oc", "No", "Dc" };

	public static string Format(double number, string suffix = "")
	{
		if (double.IsNaN(number) || double.IsInfinity(number))
			return "0" + suffix;

		bool neg = number < 0;
		double abs = Math.Abs(number);

		int idx = 0;
		while (abs >= 1000.0 && idx < Suffixes.Length - 1)
		{
			abs /= 1000.0;
			idx++;
		}

		string numStr;
		if (idx == 0)
			numStr = Math.Floor(abs).ToString("0", CultureInfo.InvariantCulture);
		else if (abs >= 100.0)
			numStr = abs.ToString("0.#", CultureInfo.InvariantCulture);
		else
			numStr = abs.ToString("0.##", CultureInfo.InvariantCulture);

		return (neg ? "-" : "") + numStr + Suffixes[idx] + suffix;
	}

	public static string Format(int number, string suffix = "")
	{
		return Format((double)number, suffix);
	}
}
