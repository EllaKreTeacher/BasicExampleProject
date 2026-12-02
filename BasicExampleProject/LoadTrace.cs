namespace BasicExampleProject
{
    // ════════════════════════════════════════════════════════════════════
    //  LoadTrace — מחלקת עזר לימודית (לא חלק מהתבנית המקורית של Blazor).
    //  כל קובץ בפרויקט קורא ל-LoadTrace.Log(...) כשהוא נטען,
    //  וכך בחלון הקונסול (החלון השחור שנפתח עם F5) רואים את סדר הטעינה בפועל.
    //
    //  ההודעות באנגלית בכוונה: הקונסול של Windows לא יודע להציג עברית
    //  מימין לשמאל, והמילים היו מופיעות הפוכות.
    //
    //  צבעים בקונסול:
    //    תכלת  = השרת עולה (Program.cs)
    //    אפור  = בקשת HTTP שהגיעה מהדפדפן
    //    צהוב  = רכיב שנבנה ב-Prerender (השרת מכין HTML ראשוני)
    //    ירוק  = רכיב אינטראקטיבי (מחובר לשרת דרך SignalR)
    //    סגול  = אירוע (לחיצה על כפתור, טעינת נתונים)
    //
    //  רוצים לכבות את כל ההדפסות? שנו את Enabled ל-false.
    // ════════════════════════════════════════════════════════════════════
    public static class LoadTrace
    {
        public static bool Enabled = true;

        // השרת עולה — Program.cs
        public static void Startup(string step, string message)
        {
            Write(ConsoleColor.Cyan, "[Step " + step + "] Program.cs".PadRight(32) + "| " + message);
        }

        // בקשת HTTP שהגיעה מהדפדפן
        public static void Request(string method, string path)
        {
            Write(ConsoleColor.DarkGray, "        HTTP request".PadRight(32) + "| " + method + " " + path);
        }

        // רכיב Razor נוצר. isInteractive מגיע מ-RendererInfo.IsInteractive:
        //   false = Prerender (השרת בונה HTML ראשוני ושולח אותו)
        //   true  = הרכיב חי ומחובר לשרת
        public static void Component(string step, string file, string what, bool isInteractive)
        {
            string mode;
            ConsoleColor color;
            if (isInteractive)
            {
                mode = "INTERACTIVE";
                color = ConsoleColor.Green;
            }
            else
            {
                mode = "PRERENDER / STATIC";
                color = ConsoleColor.Yellow;
            }
            Write(color, ("[Step " + step + "] " + file).PadRight(32) + "| " + what.PadRight(22) + "| " + mode);
        }

        // אירוע בתוך רכיב — לחיצה, טעינת נתונים וכו'
        public static void Event(string step, string file, string message)
        {
            Write(ConsoleColor.Magenta, ("[Step " + step + "] " + file).PadRight(32) + "| " + message);
        }

        // קו מפריד — כדי לראות בבירור איפה מתחילה בקשה חדשה
        public static void Separator(string title)
        {
            Write(ConsoleColor.White, "──────── " + title + " ────────");
        }

        private static readonly object consoleLock = new object();

        private static void Write(ConsoleColor color, string text)
        {
            if (!Enabled)
            {
                return;
            }
            // lock — כי כמה בקשות יכולות להגיע בו-זמנית, ושלא יתערבבו הצבעים
            lock (consoleLock)
            {
                ConsoleColor old = Console.ForegroundColor;
                Console.ForegroundColor = color;
                Console.WriteLine(DateTime.Now.ToString("HH:mm:ss.fff") + "  " + text);
                Console.ForegroundColor = old;
            }
        }
    }
}
