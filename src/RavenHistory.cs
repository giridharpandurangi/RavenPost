using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace RavenPost
{
    /// <summary>One flight in a perch's log: a raven it sent, or one it received.</summary>
    internal class FlightRecord
    {
        public bool Sent;          // true = this perch sent it, false = this perch received it
        public double SentAt;
        public double ArriveAt;
        public string OtherPerch = "";
        public string Player = ""; // who sent it
        public string Cargo = "";  // short summary, e.g. "30 Wood, 24 Iron +1 more"
        public bool Letter;

        public bool Delivered(double now) => now >= ArriveAt;
    }

    /// <summary>
    /// The flight log shown in the perch window's Log tab, stored on each perch's saved data.
    /// Sent flights are logged by the sending perch when the raven leaves; received ones by the
    /// destination perch when the delivery is unpacked (which works even if nobody was there to see it land).
    /// </summary>
    internal static class RavenHistory
    {
        public const string HistoryKey = "ravenpost_history";
        public const int MaxRecords = 30;
        private const int Version = 1;

        public static List<FlightRecord> Read(ZDO zdo)
        {
            var list = new List<FlightRecord>();
            byte[] data = zdo?.GetByteArray(HistoryKey);
            if (data == null || data.Length == 0)
            {
                return list;
            }
            var pkg = new ZPackage(data);
            if (pkg.ReadInt() != Version)
            {
                return list;
            }
            int count = pkg.ReadInt();
            for (int i = 0; i < count; i++)
            {
                list.Add(new FlightRecord
                {
                    Sent = pkg.ReadBool(),
                    SentAt = pkg.ReadDouble(),
                    ArriveAt = pkg.ReadDouble(),
                    OtherPerch = pkg.ReadString(),
                    Player = pkg.ReadString(),
                    Cargo = pkg.ReadString(),
                    Letter = pkg.ReadBool(),
                });
            }
            return list;
        }

        /// <summary>Adds a record, keeping the newest MaxRecords. Callers make sure they own the perch.</summary>
        public static void Add(ZDO zdo, FlightRecord record)
        {
            var list = Read(zdo);
            list.Add(record);
            if (list.Count > MaxRecords)
            {
                list.RemoveRange(0, list.Count - MaxRecords);
            }

            var pkg = new ZPackage();
            pkg.Write(Version);
            pkg.Write(list.Count);
            foreach (var r in list)
            {
                pkg.Write(r.Sent);
                pkg.Write(r.SentAt);
                pkg.Write(r.ArriveAt);
                pkg.Write(r.OtherPerch ?? "");
                pkg.Write(r.Player ?? "");
                pkg.Write(r.Cargo ?? "");
                pkg.Write(r.Letter);
            }
            zdo.Set(HistoryKey, pkg.GetArray());
        }

        /// <summary>"30 Wood, 24 Iron +2 more" from a list of stacks (same item names merged).</summary>
        public static string Summarize(IEnumerable<ItemDrop.ItemData> items)
        {
            var totals = new List<KeyValuePair<string, int>>();
            foreach (var group in items.GroupBy(i => i.m_shared.m_name))
            {
                totals.Add(new KeyValuePair<string, int>(group.Key, group.Sum(i => i.m_stack)));
            }
            if (totals.Count == 0)
            {
                return "";
            }
            totals.Sort((a, b) => b.Value.CompareTo(a.Value));
            var shown = totals.Take(2).Select(t => $"{t.Value} {Localization.instance.Localize(t.Key)}");
            string text = string.Join(", ", shown);
            return totals.Count > 2 ? $"{text} +{totals.Count - 2} more" : text;
        }

        /// <summary>One row of the Log tab.</summary>
        public static string Describe(FlightRecord r, double now)
        {
            string what = r.Cargo;
            if (r.Letter)
            {
                what = string.IsNullOrEmpty(what) ? "letter" : $"{what} + letter";
            }
            if (string.IsNullOrEmpty(what))
            {
                what = "empty";
            }

            if (r.Sent)
            {
                string status = r.Delivered(now)
                    ? $"<color=#9be07a>delivered Day {RavenMail.Day(r.ArriveAt)}</color>"
                    : $"<color=#ffd45a>in flight, {PostOffice.FormatDuration(r.ArriveAt - now)} left</color>";
                return $"<color=#c8c0b0>↑</color> To {r.OtherPerch}  <size=12>{what}</size>\n<size=12>sent Day {RavenMail.Day(r.SentAt)} · {status}</size>";
            }

            string who = string.IsNullOrEmpty(r.Player) ? r.OtherPerch : $"{r.OtherPerch} ({r.Player})";
            return $"<color=#9be07a>↓</color> From {who}  <size=12>{what}</size>\n<size=12>landed Day {RavenMail.Day(r.ArriveAt)}</size>";
        }
    }
}
