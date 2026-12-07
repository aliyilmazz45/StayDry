using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;

namespace StayDry.Telemetry
{
    /// <summary>
    /// S22 local event-driven telemetry log (JSONL). Buffers events in memory during active frames
    /// and flushes strictly at non-active boundaries with bounded file retention (<= 256 KB).
    /// Never emits per-frame telemetry.
    /// </summary>
    public sealed class RunTelemetryLog
    {
        public const int MaxFileBytes = 262144;
        private static readonly Encoding Utf8 = new UTF8Encoding(false);
        private readonly string filePath;
        private readonly List<string> pending = new List<string>(32);
        private readonly StringBuilder sb = new StringBuilder(256);

        public string FilePath => filePath;
        public int PendingCount => pending.Count;
        public int TotalRecorded { get; private set; }
        public int FlushCount { get; private set; }

        public RunTelemetryLog(string directory)
        {
            if (string.IsNullOrWhiteSpace(directory)) throw new ArgumentException("Telemetry directory required", nameof(directory));
            filePath = Path.Combine(Path.GetFullPath(directory), "telemetry.jsonl");
        }

        public void RecordRunStart(Guid runId, int seed, string configVersion, string appVersion, int loadoutMask, double capacity)
        {
            sb.Clear();
            sb.Append("{\"event\":\"run_start\",\"utc\":\""); AppendEscaped(DateTime.UtcNow.ToString("O", CultureInfo.InvariantCulture));
            sb.Append("\",\"runId\":\""); sb.Append(runId.ToString("N"));
            sb.Append("\",\"seed\":"); sb.Append(seed);
            sb.Append(",\"configVersion\":\""); AppendEscaped(configVersion ?? "");
            sb.Append("\",\"appVersion\":\""); AppendEscaped(appVersion ?? "");
            sb.Append("\",\"loadoutMask\":"); sb.Append(loadoutMask);
            sb.Append(",\"capacity\":"); sb.Append(capacity.ToString("0.##", CultureInfo.InvariantCulture));
            sb.Append('}');
            Enqueue(sb.ToString());
        }

        public void RecordDamage(Guid runId, double activeSeconds, string waveId, string source, double rawDamage, double appliedDamage, int umbrellaSide, double healthAfter)
        {
            sb.Clear();
            sb.Append("{\"event\":\"damage\",\"utc\":\""); AppendEscaped(DateTime.UtcNow.ToString("O", CultureInfo.InvariantCulture));
            sb.Append("\",\"runId\":\""); sb.Append(runId.ToString("N"));
            sb.Append("\",\"activeSeconds\":"); sb.Append(activeSeconds.ToString("0.###", CultureInfo.InvariantCulture));
            sb.Append(",\"waveId\":\""); AppendEscaped(waveId ?? "");
            sb.Append("\",\"source\":\""); AppendEscaped(source ?? "");
            sb.Append("\",\"rawDamage\":"); sb.Append(rawDamage.ToString("0.##", CultureInfo.InvariantCulture));
            sb.Append(",\"appliedDamage\":"); sb.Append(appliedDamage.ToString("0.##", CultureInfo.InvariantCulture));
            sb.Append(",\"umbrellaSide\":"); sb.Append(umbrellaSide);
            sb.Append(",\"healthAfter\":"); sb.Append(healthAfter.ToString("0.##", CultureInfo.InvariantCulture));
            sb.Append('}');
            Enqueue(sb.ToString());
        }

        public void RecordUmbrella(Guid runId, double activeSeconds, string phase, int side, double cooldownSeconds)
        {
            sb.Clear();
            sb.Append("{\"event\":\"umbrella\",\"utc\":\""); AppendEscaped(DateTime.UtcNow.ToString("O", CultureInfo.InvariantCulture));
            sb.Append("\",\"runId\":\""); sb.Append(runId.ToString("N"));
            sb.Append("\",\"activeSeconds\":"); sb.Append(activeSeconds.ToString("0.###", CultureInfo.InvariantCulture));
            sb.Append(",\"phase\":\""); AppendEscaped(phase ?? "");
            sb.Append("\",\"side\":"); sb.Append(side);
            sb.Append(",\"cooldown\":"); sb.Append(cooldownSeconds.ToString("0.###", CultureInfo.InvariantCulture));
            sb.Append('}');
            Enqueue(sb.ToString());
        }

        public void RecordContinue(Guid runId, double activeSeconds, double distance, int gemsAfter)
        {
            sb.Clear();
            sb.Append("{\"event\":\"continue\",\"utc\":\""); AppendEscaped(DateTime.UtcNow.ToString("O", CultureInfo.InvariantCulture));
            sb.Append("\",\"runId\":\""); sb.Append(runId.ToString("N"));
            sb.Append("\",\"activeSeconds\":"); sb.Append(activeSeconds.ToString("0.###", CultureInfo.InvariantCulture));
            sb.Append(",\"distance\":"); sb.Append(distance.ToString("0.##", CultureInfo.InvariantCulture));
            sb.Append(",\"gemsAfter\":"); sb.Append(gemsAfter);
            sb.Append('}');
            Enqueue(sb.ToString());
        }

        public void RecordRunEnd(Guid runId, int seed, string configVersion, string reason, double activeSeconds, double distance, double bestDistance, bool isNewRecord, long runGold, long totalGold, int loadoutMask, bool continueUsed, int hitCount, string lastHitSource)
        {
            sb.Clear();
            sb.Append("{\"event\":\"run_end\",\"utc\":\""); AppendEscaped(DateTime.UtcNow.ToString("O", CultureInfo.InvariantCulture));
            sb.Append("\",\"runId\":\""); sb.Append(runId.ToString("N"));
            sb.Append("\",\"seed\":"); sb.Append(seed);
            sb.Append(",\"configVersion\":\""); AppendEscaped(configVersion ?? "");
            sb.Append("\",\"reason\":\""); AppendEscaped(reason ?? "");
            sb.Append("\",\"activeSeconds\":"); sb.Append(activeSeconds.ToString("0.###", CultureInfo.InvariantCulture));
            sb.Append(",\"distance\":"); sb.Append(distance.ToString("0.##", CultureInfo.InvariantCulture));
            sb.Append(",\"bestDistance\":"); sb.Append(bestDistance.ToString("0.##", CultureInfo.InvariantCulture));
            sb.Append(",\"isNewRecord\":"); sb.Append(isNewRecord ? "true" : "false");
            sb.Append(",\"runGold\":"); sb.Append(runGold);
            sb.Append(",\"totalGold\":"); sb.Append(totalGold);
            sb.Append(",\"loadoutMask\":"); sb.Append(loadoutMask);
            sb.Append(",\"continueUsed\":"); sb.Append(continueUsed ? "true" : "false");
            sb.Append(",\"hitCount\":"); sb.Append(hitCount);
            sb.Append(",\"lastHitSource\":\""); AppendEscaped(lastHitSource ?? "");
            sb.Append("\"}");
            Enqueue(sb.ToString());
        }

        private void Enqueue(string line)
        {
            if (pending.Count >= 512) pending.RemoveAt(0);
            pending.Add(line);
            TotalRecorded++;
        }

        public bool Flush()
        {
            if (pending.Count == 0) return true;
            try
            {
                string dir = Path.GetDirectoryName(filePath);
                if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);
                int start = pending.Count;
                int remaining = MaxFileBytes;
                while (start > 0)
                {
                    int bytes = LineBytes(pending[start - 1]);
                    if (bytes > remaining) break;
                    remaining -= bytes;
                    start--;
                }

                string temporary = filePath + ".tmp";
                bool exists = File.Exists(filePath);
                bool copyExisting = exists && start == 0 && new FileInfo(filePath).Length <= remaining;
                if (copyExisting) File.Copy(filePath, temporary, true);
                using (var writer = new StreamWriter(temporary, copyExisting, Utf8))
                {
                    if (exists && start == 0 && !copyExisting)
                    {
                        var retained = new Queue<string>();
                        int retainedBytes = 0;
                        foreach (string line in File.ReadLines(filePath, Utf8))
                        {
                            int bytes = LineBytes(line);
                            if (bytes > remaining) { retained.Clear(); retainedBytes = 0; continue; }
                            while (retainedBytes + bytes > remaining) retainedBytes -= LineBytes(retained.Dequeue());
                            retained.Enqueue(line);
                            retainedBytes += bytes;
                        }
                        foreach (string line in retained) writer.WriteLine(line);
                    }
                    for (int i = start; i < pending.Count; i++) writer.WriteLine(pending[i]);
                }
                if (exists) File.Replace(temporary, filePath, null);
                else File.Move(temporary, filePath);
                pending.Clear();
                FlushCount++;
                return true;
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException || ex is NotSupportedException)
            {
                return false;
            }
        }

        private static int LineBytes(string line) => Utf8.GetByteCount(line) + Environment.NewLine.Length;

        private void AppendEscaped(string value)
        {
            for (int i = 0; i < value.Length; i++)
            {
                char c = value[i];
                if (c == '\\') sb.Append("\\\\");
                else if (c == '"') sb.Append("\\\"");
                else if (c == '\n') sb.Append("\\n");
                else if (c == '\r') sb.Append("\\r");
                else if (c >= 32) sb.Append(c);
            }
        }
    }
}
