using global::Android.Content;
using global::Android.Graphics;
using global::Android.Views;

namespace ToaGame.GameHost.Android;

internal sealed class WorldMapView : View
{
    private readonly Paint _paint = new() { AntiAlias = true };
    private Func<(float x, float z)> _player = () => (0, 0);
    private Func<string> _waypoint = () => "Evidence site";
    private float _zoom = 1f;

    public WorldMapView(Context context) : base(context) { SetBackgroundColor(Color.Rgb(8, 14, 24)); }
    public void Configure(Func<(float x, float z)> player, Func<string> waypoint, float zoom) { _player = player; _waypoint = waypoint; _zoom = Math.Clamp(zoom, .5f, 3f); Invalidate(); }
    public void SetZoom(float zoom) { _zoom = Math.Clamp(zoom, .5f, 3f); Invalidate(); }
    protected override void OnDraw(Canvas canvas)
    {
        base.OnDraw(canvas); var w = Width; var h = Height; if (w <= 0 || h <= 0) return;
        _paint.SetStyle(Paint.Style.Stroke); _paint.StrokeWidth = 2; _paint.Color = Color.Rgb(70, 85, 105);
        var step = Math.Max(28f, 48f * _zoom); for (float x = w / 2f % step; x < w; x += step) canvas.DrawLine(x, 0, x, h, _paint); for (float y = h / 2f % step; y < h; y += step) canvas.DrawLine(0, y, w, y, _paint);
        _paint.Color = Color.Rgb(130, 135, 145); _paint.StrokeWidth = Math.Max(4, 7 * _zoom); canvas.DrawLine(0, h * .5f, w, h * .5f, _paint); canvas.DrawLine(w * .5f, 0, w * .5f, h, _paint);
        var p = _player(); var scale = 2.0f * _zoom; var px = w / 2f + p.x * scale; var py = h / 2f + p.z * scale;
        _paint.SetStyle(Paint.Style.Fill); _paint.Color = Color.White; canvas.DrawCircle(Math.Clamp(px, 8, w - 8), Math.Clamp(py, 8, h - 8), 9, _paint);
        DrawMarker(canvas, w*.72f, h*.30f, "NEXUS"); DrawMarker(canvas, w*.28f, h*.70f, "TOA"); DrawMarker(canvas, w*.50f, h*.50f, "EVIDENCE");
        _paint.Color = Color.White; _paint.TextSize = 24; canvas.DrawText("THE VEIL — WORLD MAP", 20, 32, _paint);
        _paint.TextSize = 17; canvas.DrawText($"Player  X {p.x:0.0}  Z {p.z:0.0}   •   {_waypoint()}   •   {_zoom:0.00}x", 20, h - 18, _paint);
    }
    private void DrawMarker(Canvas c, float x, float y, string label) { _paint.Color = label == "NEXUS" ? Color.Cyan : label == "TOA" ? Color.Rgb(235,80,90) : Color.Rgb(230,200,100); c.DrawCircle(x,y,8,_paint); _paint.TextSize=14; c.DrawText(label,x+12,y+5,_paint); }
}
