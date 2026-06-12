var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// Week-1 placeholder. The frameset layout, multi-step order wizard and
// per-row "Add line" postbacks land in Act 1, week 5.
app.MapGet("/", () => Results.Content("""
    <!DOCTYPE html>
    <html>
    <head><title>LedgerMaster 98 - Financial Suite</title></head>
    <body style="font-family: 'Times New Roman', serif; background: #c0c0c0; margin: 40px;">
      <div style="border: 2px inset #808080; background: #ffffe1; padding: 16px; max-width: 560px;">
        <h2 style="margin-top: 0; color: #800000;">LedgerMaster 98&reg;</h2>
        <p>Financial Suite for the Modern Office &mdash; v4.2.1903 (build 98)</p>
        <hr>
        <p><b>Notice:</b> this placeholder will be replaced by the
        full application in Act 1 of <i>Beyond the Bandaid</i>.</p>
      </div>
    </body>
    </html>
    """, "text/html"));

app.MapGet("/healthz", () => Results.Ok("OK"));

app.Run();
