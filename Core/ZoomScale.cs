using System.Globalization;

namespace TableNote;

/// <summary>
/// 2.8.0: table zoom, 10–400%, like Excel's status-bar slider.
/// 100% sits in the middle of the slider (the left half is 10–100, the right half is 100–400).
/// Dragging snaps to 10%. A typed percent (85) is kept exactly. +/- , Ctrl+wheel and Ctrl++ / Ctrl+− move by 10.
/// A saved value outside 10–400 is treated as a broken settings file and becomes 100.
/// </summary>
public static class ZoomScale
{
    public const int Min = 10, Max = 400, Step = 10, Default = 100;
    /// <summary>Slider position 0 = 10%, <see cref="SliderMax"/> / 2 = 100%, <see cref="SliderMax"/> = 400%.</summary>
    public const double SliderMax = 1000;
    /// <summary>Pop-up windows follow the table zoom but stay inside the size they were built for (50–200%).</summary>
    public const double PopupMin = 0.5, PopupMax = 2;

    /// <summary>What the user asked for: anything outside 10–400 becomes the nearest end.</summary>
    public static int Clamp(int percent) => Math.Clamp(percent, Min, Max);

    /// <summary>settings.json: a value outside 10–400 (or not an integer) is a broken file → 100. 85 is kept.</summary>
    public static int NormalizeStored(int percent) => percent < Min || percent > Max ? Default : percent;

    /// <summary>Nearest 10%, still inside 10–400. Halves round away from zero (85 → 90, 15 → 20).</summary>
    public static int Snap(int percent)
    {
        var c = Clamp(percent);
        var snapped = (int)Math.Round(c / (double)Step, MidpointRounding.AwayFromZero) * Step;
        return Math.Clamp(snapped, Min, Max);
    }

    /// <summary>One click of + or −, one wheel notch, or Ctrl++ / Ctrl+−. From 85, + goes to 95.</summary>
    public static int Nudge(int current, int direction)
    {
        if (direction == 0) return Clamp(current);
        return Clamp(Clamp(current) + Math.Sign(direction) * Step);
    }

    /// <summary>Continuous percent for a slider position, rounded to a whole number and clamped. Not snapped.</summary>
    public static int SliderToPercent(double slider)
    {
        var t = Math.Clamp(slider, 0, SliderMax) / SliderMax;
        var percent = t <= 0.5
            ? Min + (t / 0.5) * (Default - Min)
            : Default + ((t - 0.5) / 0.5) * (Max - Default);
        return Clamp((int)Math.Round(percent, MidpointRounding.AwayFromZero));
    }

    /// <summary>Slider position for an exact percent (85 sits between 80 and 90, 100 is the middle).</summary>
    public static double PercentToSlider(int percent)
    {
        var p = Clamp(percent);
        var t = p <= Default
            ? (p - Min) / (double)(Default - Min) * 0.5
            : 0.5 + (p - Default) / (double)(Max - Default) * 0.5;
        return t * SliderMax;
    }

    /// <summary>The scale pop-up windows use. The table itself may be 10–400%; a reminder or the sound dialog stays 50–200%.</summary>
    public static double PopupFactor(int percent) => Math.Clamp(Clamp(percent) / 100.0, PopupMin, PopupMax);

    /// <summary>"85", "85%", " 85 % " are 85. "5" is 10 and "900" is 400. Anything that is not a whole number is refused.</summary>
    public static bool TryParse(string? text, out int percent)
    {
        percent = Default;
        if (string.IsNullOrWhiteSpace(text)) return false;
        var s = text.Trim().TrimEnd('%', '\uFF05').Trim();
        if (!int.TryParse(s, NumberStyles.Integer, CultureInfo.InvariantCulture, out var n)) return false;
        percent = Clamp(n);
        return true;
    }
}
