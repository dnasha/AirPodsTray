internal readonly record struct BatteryStatus(byte Pods, byte Case)
{
    public static BatteryStatus? Decode(ReadOnlySpan<byte> data) =>
        data.Length >= 27 && data[0] == 0x07 ? new BatteryStatus(data[6], data[7]) : null;

    private string Level(int value, int flag) =>
        value > 10 ? "N/A" : $"{value * 10}%" + ((Case & flag) != 0 ? " (charging)" : "");

    public override string ToString() =>
        $"Left: {Level(Pods >> 4, 0x40)}\nRight: {Level(Pods & 15, 0x20)}\nCase: {Level(Case & 15, 0x10)}";
}
