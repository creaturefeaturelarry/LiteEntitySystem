using System;
using System.Collections.Generic;
using System.Text;

namespace LiteEntitySystem
{
    // counts the entity diffs that make up LiteEntitySystem traffic.
    // the game turns this on with mpverbose and prints it once a second.
    public static class DiffTrace
    {
        public static bool Enabled;

        sealed class Kind
        {
            public int N;
            public int Bytes;
            public int BaseN;
            public int BaseBytes;
        }

        struct FieldKey : IEquatable<FieldKey>
        {
            public Type Type;
            public string Name;

            public bool Equals(FieldKey other) => Type == other.Type && Name == other.Name;

            public override bool Equals(object obj) => obj is FieldKey other && Equals(other);

            public override int GetHashCode()
            {
                int typeHash = Type != null ? Type.GetHashCode() : 0;
                int nameHash = Name != null ? Name.GetHashCode() : 0;
                return (typeHash * 397) ^ nameHash;
            }
        }

        static readonly Dictionary<Type, Kind> Kinds = new Dictionary<Type, Kind>();
        static readonly Dictionary<FieldKey, int> FieldBytes = new Dictionary<FieldKey, int>();
        static readonly Dictionary<FieldKey, int> FieldN = new Dictionary<FieldKey, int>();

        internal static void Note(Type type, int wireBytes, bool baseline)
        {
            if (!Enabled || type == null)
                return;
            if (!Kinds.TryGetValue(type, out Kind kind))
            {
                kind = new Kind();
                Kinds.Add(type, kind);
            }
            if (baseline)
            {
                kind.BaseN++;
                kind.BaseBytes += wireBytes;
            }
            else
            {
                kind.N++;
                kind.Bytes += wireBytes;
            }
        }

        internal static void NoteField(Type type, string name, int bytes)
        {
            if (!Enabled || type == null || bytes <= 0)
                return;
            var key = new FieldKey { Type = type, Name = name };
            FieldBytes.TryGetValue(key, out int soFar);
            FieldBytes[key] = soFar + bytes;
            FieldN.TryGetValue(key, out int n);
            FieldN[key] = n + 1;
        }

        public static void Write(Action<string> line)
        {
            if (Kinds.Count == 0)
                return;
            if (line != null)
            {
                var kinds = new List<KeyValuePair<Type, Kind>>(Kinds);
                kinds.Sort((a, b) => (b.Value.Bytes + b.Value.BaseBytes).CompareTo(a.Value.Bytes + a.Value.BaseBytes));
                int shown = 0;
                for (int i = 0; i < kinds.Count && shown < 8; i++)
                {
                    Kind kind = kinds[i].Value;
                    int total = kind.Bytes + kind.BaseBytes;
                    if (total <= 0)
                        continue;
                    shown++;
                    line("les " + kinds[i].Key.Name
                        + " wire=" + (kind.Bytes / 1024) + "KB"
                        + " n=" + kind.N
                        + " avg=" + (kind.N > 0 ? kind.Bytes / kind.N : 0)
                        + " base=" + (kind.BaseBytes / 1024) + "KB"
                        + " baseN=" + kind.BaseN);
                }

                var fields = new List<KeyValuePair<FieldKey, int>>(FieldBytes);
                fields.Sort((a, b) => b.Value.CompareTo(a.Value));
                var text = new StringBuilder("les field");
                int fieldShown = 0;
                for (int i = 0; i < fields.Count && fieldShown < 12; i++)
                {
                    if (fields[i].Value < 1024)
                        break;
                    fieldShown++;
                    FieldN.TryGetValue(fields[i].Key, out int n);
                    text.Append(' ');
                    text.Append(fields[i].Key.Type.Name);
                    text.Append('.');
                    text.Append(fields[i].Key.Name);
                    text.Append(' ');
                    text.Append(fields[i].Value / 1024);
                    text.Append("KB n=");
                    text.Append(n);
                }
                if (fieldShown > 0)
                    line(text.ToString());
            }
            Kinds.Clear();
            FieldBytes.Clear();
            FieldN.Clear();
        }
    }
}
