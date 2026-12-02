// ╔══════════════════════════════════════════════════════════════════╗
// ║  מפת סדר הטעינה של הפרויקט — עקבו אחרי מספרי השלבים בכל הקבצים   ║
// ╠══════════════════════════════════════════════════════════════════╣
// ║  חלק א' — השרת עולה (קורה פעם אחת, כשלוחצים F5 / dotnet run)     ║
// ║    שלב 0  Properties/launchSettings.json  (כתובת + סביבת עבודה)  ║
// ║    שלב 1–7  Program.cs  (הקובץ הזה)                               ║
// ║                                                                  ║
// ║  חלק ב' — הדפדפן מבקש דף (קורה בכל כניסה לאתר)                    ║
// ║    שלב 8   Components/App.razor         (שלד ה-HTML של כל האתר)  ║
// ║    שלב 9   Components/Routes.razor      (איזה דף להציג?)         ║
// ║    שלב 10  Components/Layout/MainLayout.razor  (המסגרת)          ║
// ║    שלב 11  Components/Layout/NavMenu.razor     (התפריט)          ║
// ║    שלב 12  Components/Pages/Home.razor  (או כל דף אחר עם @page)  ║
// ║    שלב 13  Components/Layout/ReconnectModal.razor                ║
// ║                                                                  ║
// ║  חלק ג' — הדף "מתעורר" ונהיה אינטראקטיבי                          ║
// ║    שלב 14  blazor.web.js פותח חיבור קבוע (SignalR) לשרת          ║
// ║    שלב 15  לחיצה על קישור בתפריט — מעבר דף בלי טעינה מחדש        ║
// ║    שלב 16  לחיצה על כפתור (Counter.razor) — הקוד רץ בשרת!        ║
// ║                                                                  ║
// ║  ללא מספר: _Imports.razor — לא "נטען" בזמן ריצה, הוא עובד בזמן   ║
// ║  קומפילציה ומוסיף את ה-using שלו לכל קבצי ה-razor.               ║
// ╚══════════════════════════════════════════════════════════════════╝

using BasicExampleProject.Components;   // כדי שנוכל לכתוב App (בשלב 7) במקום BasicExampleProject.Components.App

namespace BasicExampleProject
{
    public class Program
    {
        // ═══ שלב 1 ═══  נקודת הכניסה של כל התוכנית — כמו בכל תוכנית C#.
        // ⬅️ מי קרא לי: מערכת ההפעלה / dotnet, אחרי שקראה את launchSettings.json (שלב 0)
        //                ושם נקבעו הכתובת (localhost:7179) והסביבה (Development).
        public static void Main(string[] args)
        {
            // 🔍 שורות LoadTrace — הדפסות לקונסול כדי לראות את הסדר בזמן ריצה (ראו LoadTrace.cs)
            LoadTrace.Separator("SERVER STARTING");
            LoadTrace.Startup("1", "Main() started");

            // ═══ שלב 2 ═══  יוצרים "בנאי" (builder) של אפליקציית האינטרנט.
            // בשורה הזו נקראים קבצי ההגדרות: appsettings.json
            // ואחריו appsettings.Development.json (כי הסביבה היא Development).
            var builder = WebApplication.CreateBuilder(args);
            LoadTrace.Startup("2", "builder created, environment = " + builder.Environment.EnvironmentName);

            // ═══ שלב 3 ═══  רושמים שירותים (Services) — "ארגז הכלים" שהאפליקציה תצטרך.
            // AddRazorComponents             ← מאפשר להשתמש בקבצי .razor
            // AddInteractiveServerComponents ← מאפשר לרכיבים להיות אינטראקטיביים,
            //                                   כשהקוד שלהם רץ בשרת (נראה את זה בשלב 14)
            builder.Services.AddRazorComponents()
                .AddInteractiveServerComponents();
            LoadTrace.Startup("3", "services registered (Razor Components + Interactive Server)");

            // ═══ שלב 4 ═══  בונים את האפליקציה מתוך ה-builder.
            // מכאן והלאה אי אפשר להוסיף שירותים — רק להגדיר איך מטפלים בבקשות.
            var app = builder.Build();
            LoadTrace.Startup("4", "app built");

            // 🔍 תוספת לימודית: החוליה הראשונה בצינור — מדפיסה כל בקשה שמגיעה מהדפדפן.
            // context = כל המידע על הבקשה,  next = "העבר את הבקשה לחוליה הבאה בצינור".
            // שימו לב מה *לא* מופיע: מעבר בין דפים בתפריט לא שולח בקשת HTTP חדשה! (שלב 15)
            app.Use(async (context, next) =>
            {
                LoadTrace.Request(context.Request.Method, context.Request.Path + context.Request.QueryString);
                await next();
            });

            // ═══ שלב 5 ═══  בונים את "צינור הבקשות" (Pipeline).
            // כל בקשה מהדפדפן עוברת דרך השורות הבאות לפי הסדר — מלמעלה למטה.
            // חשוב: השורות האלה רק *מגדירות* את הצינור. הן לא רצות עכשיו,
            // אלא בכל פעם שמגיעה בקשה (חלק ב').

            // 5א — טיפול בשגיאות: רק כשלא נמצאים בסביבת פיתוח.
            //       אם קורסת חריגה — מציגים את הדף Components/Pages/Error.razor
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();   // אומר לדפדפן: "מעכשיו תתחבר אליי רק ב-https"
            }

            // 5ב — כתובת שלא קיימת (שגיאה 404)? מציגים את Components/Pages/NotFound.razor
            app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);

            // 5ג — מי שנכנס ב-http מועבר אוטומטית ל-https
            app.UseHttpsRedirection();

            // 5ד — הגנה על טפסים מפני זיוף בקשות (Antiforgery)
            app.UseAntiforgery();
            LoadTrace.Startup("5", "request pipeline configured");

            // ═══ שלב 6 ═══  קבצים סטטיים: כל מה שבתיקייה wwwroot
            // (app.css, bootstrap, favicon.png) + הקובץ BasicExampleProject.styles.css
            // שנוצר אוטומטית מכל קבצי ה-.razor.css.
            // את הקבצים האלה הדפדפן יבקש בשלב 8 (מתוך ה-<head> של App.razor).
            app.MapStaticAssets();
            LoadTrace.Startup("6", "static files mapped (wwwroot)");

            // ═══ שלב 7 ═══  השורה החשובה ביותר בקובץ!
            // קובעים ש-App (הקובץ Components/App.razor) הוא רכיב השורש —
            // כל דף באתר מתחיל ממנו.
            // ➡️ הבא בתור (כשתגיע בקשה): Components/App.razor — שלב 8
            app.MapRazorComponents<App>()
                .AddInteractiveServerRenderMode();   // מאפשר את @rendermode="InteractiveServer"
            LoadTrace.Startup("7", "root component = App.razor. Server is ready, waiting for browser...");

            // השרת מתחיל להאזין לבקשות. השורה הזו "נתקעת" כאן כל עוד האתר רץ,
            // וכל בקשה מהדפדפן עוברת דרך הצינור משלב 5 ← 6 ← 7.
            app.Run();
        }
    }
}
