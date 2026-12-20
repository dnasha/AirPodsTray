var frame = new byte[27];
if (BatteryStatus.Decode(frame) != null) throw new Exception("Unrelated data");
frame[0] = 7;
if (BatteryStatus.Decode(frame.AsSpan(0, 26)) != null) throw new Exception("Short frame");
frame[6] = 0xA3;
frame[7] = 0x5F;
if (BatteryStatus.Decode(frame)?.ToString() != "Left: 100% (charging)\nRight: 30%\nCase: N/A")
    throw new Exception("Levels or disconnected case");
frame[7] = 0x35;
if (BatteryStatus.Decode(frame)?.ToString() != "Left: 100%\nRight: 30% (charging)\nCase: 50% (charging)")
    throw new Exception("Charging flags");
Console.WriteLine("Four decoder checks passed.");
