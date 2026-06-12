var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// Week-1 placeholder. The full WebForms-era pastiche (postbacks, generated
// control IDs, session timeouts, paginated exact-match search) lands in
// Act 1, weeks 3-4.
app.MapGet("/", () => Results.Content("""
    <!DOCTYPE html>
    <html>
    <head><title>VeteranERP 6.5 - Enterprise Item Master</title></head>
    <body style="font-family: Tahoma, sans-serif; background: #d4d0c8; margin: 40px;">
      <div style="border: 2px outset #fff; background: #ece9d8; padding: 16px; max-width: 560px;">
        <h2 style="margin-top: 0; color: #003399;">VeteranERP&trade; 6.5</h2>
        <p>Enterprise Item Master &mdash; Licensed to Demo Corp NV</p>
        <hr>
        <p><b>System notice:</b> this placeholder will be replaced by the
        full application in Act 1 of <i>Beyond the Bandaid</i>.</p>
      </div>
    </body>
    </html>
    """, "text/html"));

app.MapGet("/healthz", () => Results.Ok("OK"));

app.Run();
