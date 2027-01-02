using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Globalization;
using System.Web.Script.Serialization;

namespace Ritmo {
    static class Dates {
        public static CultureInfo Culture { get {return Locale.Culture;} }
        static readonly string[][] DayNames={
            new[]{"Seg","Ter","Qua","Qui","Sex","Sáb","Dom"},
            new[]{"Mon","Tue","Wed","Thu","Fri","Sat","Sun"},
            new[]{"Lun","Mar","Mié","Jue","Vie","Sáb","Dom"}
        };
        public static string[] Days {get{return DayNames[Array.IndexOf(Locale.Codes,Locale.Code)];}}
        public static int Index(DateTime d) { return ((int)d.DayOfWeek + 6) % 7; }
        public static DateTime Monday(DateTime d) { return d.Date.AddDays(-Index(d)); }
        public static string Key(DateTime d) { return d.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture); }
        public static DateTime Parse(string key) { return DateTime.ParseExact(key, "yyyy-MM-dd", CultureInfo.InvariantCulture); }
        public static int Percent(int done, int total) { return total == 0 ? 0 : (int)Math.Round(100.0 * done / total); }
        public static string Capital(string text) { return char.ToUpper(text[0], Culture) + text.Substring(1); }
        public static string Frequency(int mask) {
            if (mask == 127) return Locale.Pick("Todos os dias","Every day","Todos los días");
            if (mask == 31) return Locale.Pick("Segunda a sexta","Monday to Friday","De lunes a viernes");
            if (mask == 96) return Locale.Pick("Fim de semana","Weekends","Fin de semana");
            return string.Join(", ", Days.Where((d,i) => (mask & (1 << i)) != 0));
        }
    }

    public sealed class Plan {
        public string From { get; set; }
        public int Mask { get; set; }
    }

    public sealed class Habit {
        public string Name { get; set; }
        public int Icon { get; set; }
        public int Color { get; set; }
        public HabitAlarm Alarm { get; set; }
        public int ArchivedMask { get; set; }
        public List<Plan> Plans { get; set; }
        readonly HashSet<string> Done = new HashSet<string>();
        public string[] Log { get { return Done.ToArray(); } set { Done.Clear(); Done.UnionWith(value); } }
        public Habit() { Plans = new List<Plan>(); }
        [ScriptIgnore] public int Mask { get { return Plans.Last().Mask; } }
        public void Schedule(DateTime date, int mask) {
            var key = Dates.Key(date);
            if (mask==0 && Plans.Count>0 && Mask!=0) ArchivedMask=Mask;
            Plans.RemoveAll(p => string.CompareOrdinal(p.From,key) >= 0);
            if (Plans.Count == 0 || Mask != mask) Plans.Add(new Plan { From = key, Mask = mask });
        }
        public bool Has(DateTime date) { return Done.Contains(Dates.Key(date)); }
        public bool Due(DateTime date) {
            string key = Dates.Key(date);
            return Done.Contains(key) || Scheduled(date);
        }
        public bool Scheduled(DateTime date) {
            string key = Dates.Key(date);
            var p = Plans.LastOrDefault(x => string.CompareOrdinal(x.From,key) <= 0);
            return p != null && (p.Mask & (1 << Dates.Index(date))) != 0;
        }
        public bool Toggle(DateTime d, DateTime today) {
            if (d.Date > today || !Due(d)) return false;
            string key = Dates.Key(d);
            if (!Done.Remove(key)) Done.Add(key);
            return true;
        }
        public int Streak(DateTime today) {
            int n = 0;
            var start = Dates.Parse(Plans[0].From);
            for (var d = today; d >= start; d = d.AddDays(-1)) {
                if (Has(d)) n++;
                else if (d != today && Due(d)) break;
            }
            return n;
        }
    }

    public sealed class Data {
        public int Version { get; set; }
        public List<Habit> Habits { get; set; }
        public int Theme { get; set; }
        public int Size { get; set; }
        public bool Visible { get; set; }
        public string Language { get; set; }
        public int TitleSize { get; set; }
        public bool ShowDates { get; set; }
        public double? Left { get; set; }
        public double? Top { get; set; }
        public bool Configured { get; set; }
        public Data() { Version=1; Language=Locale.Default; TitleSize=14; Habits=new List<Habit>(); Size=1; Visible=true; }
        [ScriptIgnore] public IEnumerable<Habit> Active { get { return Habits.Where(h => h.Mask != 0); } }
        public void Validate() {
            if (!Locale.Codes.Contains(Language) || TitleSize<12 || TitleSize>20 || TitleSize%2!=0 || Version!=1 || Habits==null || Theme<0 || Theme>=6 || Size<0 || Size>=3 ||
                Left.HasValue!=Top.HasValue || Math.Abs(Left.GetValueOrDefault())>100000 || Math.Abs(Top.GetValueOrDefault())>100000 ||
                double.IsNaN(Left.GetValueOrDefault()) || double.IsNaN(Top.GetValueOrDefault())) throw new InvalidDataException();
            foreach(var h in Habits) {
                if (h==null || string.IsNullOrWhiteSpace(h.Name) || h.Name.Length>60 || h.Name.Any(char.IsControl) ||
                    h.Icon<0 || h.Icon>=12 || h.Color<0 || h.Color>=6 || h.ArchivedMask<0 || h.ArchivedMask>127 || h.Plans==null ||
                    h.Plans.Count==0) throw new InvalidDataException();
                if(h.Alarm!=null && !h.Alarm.Valid()) throw new InvalidDataException();
                var last = new DateTime(1899,12,31);
                foreach(var p in h.Plans) {
                    var date=Dates.Parse(p.From);
                    if (date<=last || p.Mask<0 || p.Mask>127) throw new InvalidDataException();
                    last=date;
                }
                foreach(string key in h.Log) Dates.Parse(key);
            }
        }
    }

    sealed class Store {
        public readonly string FileName;
        public Store(string directory) { FileName=Path.Combine(directory,"ritmo.json"); }
        static JavaScriptSerializer Json() { return new JavaScriptSerializer { MaxJsonLength=16777216 }; }
        public static string Encode(Data data) { data.Validate(); return Json().Serialize(data); }
        public static Data Decode(string json) {
            if (!json.Contains("\"Habits\"") || !json.Contains("\"Version\"")) throw new InvalidDataException();
            var data=Json().Deserialize<Data>(json);
            data.Validate();
            return data;
        }
        public Data Read() { return File.Exists(FileName) ? Decode(File.ReadAllText(FileName)) : new Data(); }
        public void Save(Data data) {
            string json=Encode(data);
            Directory.CreateDirectory(Path.GetDirectoryName(FileName));
            string temp=FileName+".tmp";
            File.WriteAllText(temp,json);
            if (File.Exists(FileName)) File.Replace(temp,FileName,FileName+".bak");
            else File.Move(temp,FileName);
        }
    }
}
