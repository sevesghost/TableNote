using System.Globalization;

namespace TableNote;

/// <summary>
/// 2.8.0: table zoom, 10–400%, like Excel's status-bar slider.
/// 100% sits in the middle of the slider (the left half is 10–100, the right half is 100–400).
/// Dragging snaps to 10%, and a band around 100% sticks to 100%. A typed percent (85) is kept exactly.
/// The + and − buttons move to the next multiple of 10. Ctrl+wheel and Ctrl++ / Ctrl+− add or subtract 10.
/// A saved value outside 10–400 is treated as a broken settings file and becomes 100.
/// </summary>
public static class ZoomScale
{
    public const int Min = 10, Max = 400, Step = 10, Default = 100;
    /// <summary>While dragging, a percent this close to 100% (either side) sticks to 100%.</summary>
    public const int CenterMagnet = 8;
    /// <summary>How long a typed or button zoom waits before settings.json is written. A slider drag saves once, when the pointer is released.</summary>
    public const int SaveDebounceMs = 400;
    /// <summary>Slider position <see cref="SliderMin"/> = 10%, the middle = 100%, <see cref="SliderMax"/> = 400%.</summary>
    public const double SliderMin = 0, SliderMax = 1000;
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

    /// <summary>Snap used while the slider is dragged: nearest 10%, and anything within <see cref="CenterMagnet"/> of 100% sticks to 100%.</summary>
    public static int SnapDrag(int percent)
    {
        var c = Clamp(percent);
        if (Math.Abs(c - Default) <= CenterMagnet) return Default;
        return Snap(c);
    }

    /// <summary>+ or − button: the next multiple of 10 in that direction. 85 goes to 90 or 80. 90 goes to 100 or 80. The ends stay put.</summary>
    public static int GridStep(int current, int direction)
    {
        if (direction == 0) return Clamp(current);
        var c = Clamp(current);
        var next = direction > 0 ? (c / Step + 1) * Step : (c - 1) / Step * Step;
        return Clamp(next);
    }

    /// <summary>One wheel notch, or Ctrl++ / Ctrl+−. From 85, + goes to 95. The ends stay put.</summary>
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

    /// <summary>
    /// "85", "85%", "  85 % ", Thai digits "๘๕" are 85. "5" is 10 and "900" or "99999999999" is 400.
    /// A fraction or a word is refused. Whitespace and a trailing % are ignored.
    /// </summary>
    public static bool TryParse(string? text, out int percent)
    {
        percent = Default;
        if (string.IsNullOrWhiteSpace(text)) return false;
        var s = string.Concat(text.Where(c => !char.IsWhiteSpace(c))).TrimEnd('%', '\uFF05');
        if (s.Length == 0) return false;
        var sign = 1;
        var i = 0;
        if (s[0] == '+') i++;
        else if (s[0] == '-') { sign = -1; i++; }
        if (i >= s.Length) return false;
        var digits = new System.Text.StringBuilder(s.Length - i);
        for (; i < s.Length; i++)
        {
            var c = s[i];
            if (c is >= '0' and <= '9') digits.Append(c);
            else if (c is >= '\u0E50' and <= '\u0E59') digits.Append((char)('0' + (c - '\u0E50')));
            else return false;
        }
        if (digits.Length == 0) return false;
        var body = digits.ToString().TrimStart('0');
        if (body.Length == 0) body = "0";
        // Four or more significant digits is at least 1000, past 400%. A value int cannot hold is the same.
        if (sign > 0 && body.Length >= 4) { percent = Max; return true; }
        if (sign < 0) { percent = Min; return true; }
        percent = Clamp(int.Parse(body, CultureInfo.InvariantCulture));
        return true;
    }
}
