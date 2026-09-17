using global::Android.Content;
using global::Android.Opengl;
using global::Android.Views;
using global::Android.OS;
using Java.Nio;
using GameHost.Input;
using GameHost.Runtime;
using System.Globalization;
using GLMatrix = global::Android.Opengl.Matrix;

namespace ToaGame.GameHost.Android;

/// <summary>
/// Real-time OpenGL ES 2.0 3D gameplay surface for Android.
/// Uses the bundled OBJ meshes and a procedural open world so the host has a
/// genuine perspective 3D pipeline without requiring a third-party engine.
/// </summary>
internal sealed class GameSceneView : GLSurfaceView
{
    private readonly SceneRenderer _renderer;
    public GameSessionMode Mode { get => _renderer.Mode; set => _renderer.Mode = value; }
    public event Action<string>? GameplayEvent;
    public event Action<GameSceneSaveState>? SaveStateChanged;
    public void ReloadFromUI() => _renderer.ReloadFromUI();
    public void RequestInteraction() => _renderer.RequestInteraction();
    public void SaveNow() => _renderer.SaveNow();
    public int CurrentAmmo => _renderer.CurrentAmmo;
    public int MaxAmmo => _renderer.MaxAmmo;
    public bool TargetDefeated => _renderer.TargetDefeated;
    public int PlayerHealth => _renderer.PlayerHealth;
    public float Stamina => _renderer.Stamina;
    public float PlayerX => _renderer.PlayerX;
    public float PlayerY => _renderer.PlayerY;
    public float PlayerZ => _renderer.PlayerZ;

    public GameSceneView(Context context, IMobileInputRouter input, GameSceneSaveState? initialState = null) : base(context)
    {
        SetEGLContextClientVersion(2);
        _renderer = new SceneRenderer(context, input, e => GameplayEvent?.Invoke(e), state => SaveStateChanged?.Invoke(state), initialState);
        SetRenderer(_renderer);
        RenderMode = Rendermode.Continuously;
        KeepScreenOn = true;
    }

    protected override void OnDetachedFromWindow()
    {
        QueueEvent(_renderer.Dispose);
        base.OnDetachedFromWindow();
    }

    private sealed class SceneRenderer : Java.Lang.Object, GLSurfaceView.IRenderer
    {
        private readonly Context _context;
        private readonly IMobileInputRouter _input;
        private readonly Action<string> _event;
        private readonly Action<GameSceneSaveState> _saveEvent;
        private readonly Dictionary<string, Mesh> _meshes = new();
        private int _program;
        private int _aPosition, _aNormal, _uMvp, _uColor, _uLighting, _uTime;
        private int _width, _height;
        private float _px, _py = 1.75f, _pz;
        private float _yaw, _pitch;
        private float _jumpVelocity;
        private long _last;
        private float _footstepClock;
        private MobileInputState _previous = default;
        private bool _paused;
        private bool _aim;
        private float _saveClock;
        private float _stamina = 100f;
        private int _health = 100;
        private float _animClock;
        private float _cameraSensitivity = 2.4f;
        private float _npcT;
        private float _attackCooldown;
        private int _ammo = 12;
        private int _maxAmmo = 12;
        private float _targetHealth = 100f;
        private bool _targetDefeated;
        private GameSessionMode _mode = GameSessionMode.NewGame;
        public GameSessionMode Mode { get => _mode; set => _mode = value; }
        public int CurrentAmmo => _ammo;
        public int MaxAmmo => _maxAmmo;
        public bool TargetDefeated => _targetDefeated;
        public int PlayerHealth => _health;
        public float Stamina => _stamina;
        public float PlayerX => _px;
        public float PlayerY => _py;
        public float PlayerZ => _pz;
        public void RequestInteraction() => _event("interact");
        public void SaveNow() => _saveEvent(BuildSaveState());

        public void ReloadFromUI()
        {
            if (_mode == GameSessionMode.FreeWorld) return;
            _ammo = _maxAmmo;
            _event("reload");
            _saveEvent(BuildSaveState());
        }

        public SceneRenderer(Context context, IMobileInputRouter input, Action<string> onEvent, Action<GameSceneSaveState> onSave, GameSceneSaveState? initialState)
        {
            _context = context; _input = input; _event = onEvent; _saveEvent = onSave; _previous = default;
            if (initialState is not null) { _px = initialState.X; _py = initialState.Y; _pz = initialState.Z; _yaw = initialState.Yaw; _pitch = initialState.Pitch; _mode = initialState.Mode; _ammo = Math.Clamp(initialState.Ammo, 0, _maxAmmo); _targetDefeated = initialState.TargetDefeated; _health = Math.Clamp(initialState.PlayerHealth, 1, 100); _stamina = Math.Clamp(initialState.Stamina, 0f, 100f); }
            var prefs = context.GetSharedPreferences("the_veil_settings_v1", FileCreationMode.Private);
            _cameraSensitivity = Math.Clamp(prefs?.GetFloat("camera_sensitivity", 2.4f) ?? 2.4f, 0.5f, 5f);
        }

        public void OnSurfaceCreated(Javax.Microedition.Khronos.Opengles.IGL10? gl, Javax.Microedition.Khronos.Egl.EGLConfig? config)
        {
            GLES20.GlClearColor(0.015f, 0.025f, 0.06f, 1f);
            GLES20.GlEnable(GLES20.GlDepthTest);
            GLES20.GlEnable(0x0B44);
            GLES20.GlCullFace(GLES20.GlBack);
            _program = CreateProgram(VertexShader, FragmentShader);
            _aPosition = GLES20.GlGetAttribLocation(_program, "aPosition");
            _aNormal = GLES20.GlGetAttribLocation(_program, "aNormal");
            _uMvp = GLES20.GlGetUniformLocation(_program, "uMvp");
            _uColor = GLES20.GlGetUniformLocation(_program, "uColor");
            _uLighting = GLES20.GlGetUniformLocation(_program, "uLighting");
            _uTime = GLES20.GlGetUniformLocation(_program, "uTime");
            _meshes["npc"] = LoadObj("ThreeD/Assets/npc_character.obj");
            _meshes["world"] = LoadObj("ThreeD/Assets/world_block.obj");
            _meshes["building"] = LoadObj("ThreeD/Assets/building_module.obj");
            _meshes["road"] = LoadObj("ThreeD/Assets/road_tile.obj");
            _meshes["tree"] = LoadObj("ThreeD/Assets/tree.obj");
            _meshes["lamp"] = LoadObj("ThreeD/Assets/street_light.obj");
            _meshes["park"] = LoadObj("ThreeD/Assets/park_block.obj");
            _meshes["toa"] = LoadObj("ThreeD/Assets/toa_character.obj");
            _meshes["nexus"] = LoadObj("ThreeD/Assets/nexus_character.obj");
            _meshes["target"] = LoadObj("ThreeD/Assets/toa_character.obj");
            _meshes["building_detail"] = LoadObj("ThreeD/Assets/building_detail.obj");
            _meshes["window"] = LoadObj("ThreeD/Assets/window_panel.obj");
            _meshes["road_mark"] = LoadObj("ThreeD/Assets/road_mark.obj");
            _meshes["tree_detail"] = LoadObj("ThreeD/Assets/tree_detail.obj");
            _meshes["toa_detail"] = LoadObj("ThreeD/Assets/toa_detail.obj");
            _meshes["nexus_detail"] = LoadObj("ThreeD/Assets/nexus_detail.obj");
        }

        public void OnSurfaceChanged(Javax.Microedition.Khronos.Opengles.IGL10? gl, int width, int height)
        {
            _width = Math.Max(1, width); _height = Math.Max(1, height);
            GLES20.GlViewport(0, 0, _width, _height);
        }

        public void OnDrawFrame(Javax.Microedition.Khronos.Opengles.IGL10? gl)
        {
            var now = SystemClock.UptimeMillis();
            var dt = _last == 0 ? 0.016f : Math.Clamp((now - _last) / 1000f, 0.001f, 0.05f);
            _last = now;
            var s = _input.Snapshot();
            HandleInput(s, dt);
            _npcT += dt;
            _attackCooldown = Math.Max(0f, _attackCooldown - dt);
            _saveClock += dt;
            if (_saveClock >= 5f) { _saveClock = 0f; _saveEvent(BuildSaveState()); }
            GLES20.GlClear(GLES20.GlColorBufferBit | GLES20.GlDepthBufferBit);
            if (!_paused) DrawScene();
            else DrawScene();
            _previous = s;
        }

        private void HandleInput(MobileInputState s, float dt)
        {
            if (s.Pause && !_previous.Pause) { _paused = !_paused; _event(_paused ? "pause_on" : "pause_off"); }
            if (_paused) return;

            _animClock += dt;
            var turn = s.Look.X * _cameraSensitivity * dt;
            _yaw += turn;
            _pitch = Math.Clamp(_pitch + s.Look.Y * 1.5f * dt, -0.85f, 0.85f);
            var sprinting = s.Sprint && _stamina > 0.5f && !s.Crouch;
            var speed = s.Crouch ? 1.7f : (sprinting ? 6.0f : (s.Walk ? 2.1f : 3.2f));
            var fx = MathF.Sin(_yaw); var fz = MathF.Cos(_yaw);
            var rx = MathF.Cos(_yaw); var rz = -MathF.Sin(_yaw);
            var moving = s.Move.Magnitude > 0.12f;
            if (sprinting && moving) _stamina = Math.Max(0f, _stamina - 18f * dt); else _stamina = Math.Min(100f, _stamina + 12f * dt);
            _px += (fx * s.Move.Y + rx * s.Move.X) * speed * dt;
            _pz += (fz * s.Move.Y + rz * s.Move.X) * speed * dt;
            _footstepClock = moving ? _footstepClock + dt * (s.Sprint ? 1.45f : 1f) : 0f;
            if (moving && _footstepClock >= 0.48f) { _footstepClock = 0f; _event("footstep"); }
            if (s.Jump && !_previous.Jump && _py <= 1.76f) { _jumpVelocity = 5.3f; _event("jump"); }
            _jumpVelocity -= 14.0f * dt;
            _py = Math.Max(1.75f, _py + _jumpVelocity * dt);

            if (s.Aim && !_previous.Aim) { _aim = true; _event("aim_on"); }
            if (!s.Aim && _previous.Aim) { _aim = false; _event("aim_off"); }
            if (_mode != GameSessionMode.FreeWorld && s.Attack && !_previous.Attack && _attackCooldown <= 0f)
            {
                _attackCooldown = 0.35f;
                if (_ammo > 0)
                {
                    _ammo--;
                    _event("attack");
                    var dx = _px - 5f; var dz = _pz - 11f;
                    if (!_targetDefeated && dx * dx + dz * dz <= 64f)
                    {
                        _targetHealth = Math.Max(0f, _targetHealth - 25f);
                        _event("combat_hit");
                        if (_targetHealth <= 0f) { _targetDefeated = true; _event("combat_defeated"); }
                    }
                }
                else _event("empty_magazine");
            }
            if (_mode != GameSessionMode.FreeWorld && !_targetDefeated && MathF.Sin(_animClock * 0.7f) > 0.995f && MathF.Abs(_px - 5f) < 10f && MathF.Abs(_pz - 11f) < 10f)
            {
                _health = Math.Max(0, _health - 10);
                _event("player_damaged");
                if (_health == 0) { _health = 100; _px = 0; _pz = 0; _ammo = _maxAmmo; _event("player_respawn"); }
            }
            if (s.Reload && !_previous.Reload)
            {
                _ammo = _maxAmmo;
                _event("reload");
            }
            if (s.Interact && !_previous.Interact) { _event("interact"); }
            if (s.Inventory && !_previous.Inventory) _event("inventory");
            if (s.QuestLog && !_previous.QuestLog) _event("quests");
            if (s.Map && !_previous.Map) _event("map");
        }

        private GameSceneSaveState BuildSaveState() => new(
            _mode, _px, _py, _pz, _yaw, _pitch, _ammo, _targetDefeated,
            StoryChapter: _targetDefeated ? 2 : 1,
            StoryFlags: _targetDefeated ? new[]{"story.target.defeated"} : Array.Empty<string>(),
            CurrentObjective: _targetDefeated ? "Review combat evidence and continue toward the Nexus sector" : "Investigate the target site and continue toward the Nexus sector",
            QuestProgress: _targetDefeated ? 80 : 40,
            PlayerHealth: _health, Stamina: _stamina);

        private void DrawScene()
        {
            GLES20.GlUseProgram(_program);
            GLES20.GlUniform1f(_uTime, _npcT);
            var projection = new float[16];
            var view = new float[16];
            var vp = new float[16];
            var aspect = Math.Max(0.5f, (float)_width / Math.Max(1, _height));
            const float fov = 0.92f;
            var top = MathF.Tan(fov * 0.5f) * 0.2f;
            var right = top * aspect;
            GLMatrix.FrustumM(projection, 0, -right, right, -top, top, 0.2f, 220f);
            var lookX = _px + MathF.Sin(_yaw) * 4f;
            var lookY = _py + MathF.Sin(_pitch) * 4f;
            var lookZ = _pz + MathF.Cos(_yaw) * 4f;
            GLMatrix.SetLookAtM(view, 0, _px, _py, _pz, lookX, lookY, lookZ, 0, 1, 0);
            GLMatrix.MultiplyMM(vp, 0, projection, 0, view, 0);

            DrawStars(vp);
            DrawGround(vp);

            // City grid: roads, sidewalks/parks, varied buildings, trees and lamps.
            for (int gx = -10; gx <= 10; gx++)
            {
                for (int gz = -10; gz <= 10; gz++)
                {
                    var cx = gx * 12f;
                    var cz = gz * 12f;
                    var roadX = Math.Abs(gx) % 3 == 0;
                    var roadZ = Math.Abs(gz) % 3 == 0;
                    if (roadX || roadZ)
                    {
                        DrawMesh(_meshes["road"], vp, cx, -1.42f, cz, 1.0f, 1.0f, 1.0f, new[]{0.075f,0.08f,0.095f,1});
                        if (roadX) DrawMesh(_meshes["road_mark"], vp, cx, -1.38f, cz, 1.0f, 1.0f, 1.0f, new[]{0.72f,0.70f,0.58f,1});
                        if (roadZ) DrawMesh(_meshes["road_mark"], vp, cx, -1.375f, cz, 1.0f, 1.0f, 1.0f, new[]{0.72f,0.70f,0.58f,1});
                        continue;
                    }
                    var variant = Math.Abs(gx * 17 + gz * 31) % 4;
                    if (variant == 0)
                    {
                        DrawMesh(_meshes["park"], vp, cx, -1.25f, cz, .9f, .8f, .9f, new[]{0.045f,0.11f,0.065f,1});
                        for (int t = 0; t < 4; t++)
                        {
                            var ox = ((t & 1) == 0 ? -2.0f : 2.0f);
                            var oz = ((t & 2) == 0 ? -2.0f : 2.0f);
                            DrawMesh(_meshes["tree"], vp, cx + ox, -1.15f, cz + oz, .65f, .75f, .65f, new[]{0.08f,0.18f,0.10f,1});
                            DrawMesh(_meshes["tree_detail"], vp, cx + ox, 0.15f, cz + oz, .72f, .85f, .72f, new[]{0.10f,0.28f,0.13f,1});
                        }
                    }
                    else
                    {
                        var h = 5.5f + Math.Abs(gx * 13 + gz * 19) % 9;
                        var sx = 1.35f + (Math.Abs(gx * 7 + gz * 3) % 3) * .18f;
                        var sz = 1.35f + (Math.Abs(gx * 5 + gz * 11) % 3) * .18f;
                        var shade = .10f + variant * .018f;
                        DrawMesh(_meshes["building"], vp, cx, 0, cz, sx, h / 10f, sz, new[]{shade,shade + .025f,shade + .055f,1});
                        DrawMesh(_meshes["building_detail"], vp, cx, h * .52f, cz, sx * .96f, h / 10f, sz * .96f, new[]{shade * .70f,shade * .75f,shade * .82f,1});
                        DrawMesh(_meshes["window"], vp, cx, h * .22f, cz - sz * 1.01f, sx * .78f, MathF.Min(.9f, h / 12f), .06f, new[]{0.22f,0.33f,0.42f,1});
                    }
                }
            }
            for (int x = -8; x <= 8; x++)
                for (int z = -8; z <= 8; z++)
                    if ((x + z) % 2 == 0)
                        DrawMesh(_meshes["lamp"], vp, x * 24f + 4f, -1.4f, z * 24f + 4f, .75f, .75f, .75f, new[]{0.28f,0.30f,0.34f,1});
            if (_mode != GameSessionMode.FreeWorld && !_targetDefeated)
            {
                DrawMesh(_meshes["target"], vp, 5, 0, 11, 1.0f, 1.0f, 1.0f, new[]{0.42f,0.44f,0.48f,1});
                DrawMesh(_meshes["toa_detail"], vp, 5, 0, 11, 1.0f, 1.0f, 1.0f, new[]{0.56f,0.10f,0.12f,1});
            }
            // Ambient NPC with deterministic patrol AI; it is present only in Story/Free World as a world actor.
            var npcX = 18f + MathF.Sin(_npcT * 0.35f) * 8f;
            var npcZ = 18f + MathF.Cos(_npcT * 0.35f) * 8f;
            var npcBob = MathF.Abs(MathF.Sin(_npcT * 5f)) * 0.05f;
            DrawMesh(_meshes["npc"], vp, npcX, -1.55f + npcBob, npcZ, .65f, .65f, .65f, new[]{0.32f,0.34f,0.38f,1});
            var nexusBob = MathF.Sin(_animClock * 2f) * 0.08f;
            DrawMesh(_meshes["nexus"], vp, -4, nexusBob, 15, 1.0f, 1.0f, 1.0f, new[]{0.15f,0.55f,0.82f,1});
            DrawMesh(_meshes["nexus_detail"], vp, -4, nexusBob, 15, 1.0f, 1.0f, 1.0f, new[]{0.25f,0.72f,0.95f,1});
            DrawCrosshair();
        }

        private void DrawStars(float[] vp)
        {
            var data = new float[180 * 3];
            for (int i = 0; i < 180; i++)
            {
                var a = i * 0.75487766f; var r = 75f;
                data[i*3] = MathF.Cos(a) * r;
                data[i*3+1] = 30f + (i % 23) * 1.7f;
                data[i*3+2] = MathF.Sin(a) * r;
            }
            using var stars = new Mesh(data);
            // Keep stars in the world while drawing them as efficient GL points.
            var model = new float[16]; GLMatrix.TranslateM(model,0,_px,0,_pz);
            var mvp = new float[16]; GLMatrix.MultiplyMM(mvp,0,vp,0,model,0);
            GLES20.GlUniformMatrix4fv(_uMvp,1,false,mvp,0);
            GLES20.GlUniform4fv(_uColor,1,new[]{0.82f,0.88f,1f,1f},0);
            GLES20.GlUniform1f(_uLighting, 0f);
            stars.Bind(_aPosition, _aNormal);
            GLES20.GlDrawArrays(GLES20.GlPoints,0,stars.VertexCount);
            stars.Unbind(_aPosition, _aNormal);
        }

        private void DrawGround(float[] vp)
        {
            DrawMesh(_meshes["world"], vp, 0, -1.55f, 0, 70f, .12f, 70f, new[]{0.035f,0.055f,0.045f,1});
        }

        private void DrawCrosshair()
        {
            // Crosshair is intentionally omitted from GL world geometry; Android controls remain above this surface.
        }

        private void DrawMesh(Mesh mesh, float[] vp, float x, float y, float z, float sx, float sy, float sz, float[] color)
        {
            var model = new float[16]; var mvp = new float[16];
            GLMatrix.SetIdentityM(model, 0);
            GLMatrix.TranslateM(model, 0, x, y, z);
            GLMatrix.ScaleM(model, 0, sx, sy, sz);
            GLMatrix.MultiplyMM(mvp, 0, vp, 0, model, 0);
            GLES20.GlUniformMatrix4fv(_uMvp, 1, false, mvp, 0);
            GLES20.GlUniform4fv(_uColor, 1, color, 0);
            GLES20.GlUniform1f(_uLighting, 1f);
            mesh.Bind(_aPosition, _aNormal);
            GLES20.GlDrawArrays(GLES20.GlTriangles, 0, mesh.VertexCount);
            mesh.Unbind(_aPosition, _aNormal);
        }

        private Mesh LoadObj(string assetPath)
        {
            using var stream = _context.Assets!.Open(assetPath);
            using var reader = new StreamReader(stream);
            var vertices = new List<float>();
            var output = new List<float>();
            var normals = new List<float>();
            string? line;
            while ((line = reader.ReadLine()) is not null)
            {
                var p = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                if (p.Length == 0) continue;
                if (p[0] == "v" && p.Length >= 4)
                {
                    vertices.Add(float.Parse(p[1], CultureInfo.InvariantCulture));
                    vertices.Add(float.Parse(p[2], CultureInfo.InvariantCulture));
                    vertices.Add(float.Parse(p[3], CultureInfo.InvariantCulture));
                }
                else if (p[0] == "f" && p.Length >= 4)
                {
                    var ids = new int[p.Length - 1];
                    for (var i = 1; i < p.Length; i++) ids[i - 1] = int.Parse(p[i].Split('/')[0], CultureInfo.InvariantCulture) - 1;
                    for (var i = 1; i < ids.Length - 1; i++)
                    {
                        AddTriangle(vertices, output, normals, ids[0], ids[i], ids[i + 1]);
                    }
                }
            }
            if (output.Count == 0) throw new InvalidDataException($"OBJ has no faces: {assetPath}");
            return new Mesh(output.ToArray(), normals.ToArray());
        }

        private static void AddTriangle(List<float> source, List<float> target, List<float> normals, int ia, int ib, int ic)
        {
            var a = GetVertex(source, ia); var b = GetVertex(source, ib); var c = GetVertex(source, ic);
            var ux = b[0]-a[0]; var uy = b[1]-a[1]; var uz = b[2]-a[2];
            var vx = c[0]-a[0]; var vy = c[1]-a[1]; var vz = c[2]-a[2];
            var nx = uy*vz-uz*vy; var ny = uz*vx-ux*vz; var nz = ux*vy-uy*vx;
            var len = MathF.Sqrt(nx*nx+ny*ny+nz*nz); if (len < 0.0001f) { nx=0; ny=1; nz=0; } else { nx/=len; ny/=len; nz/=len; }
            foreach (var id in new[]{ia,ib,ic}) { AddVertex(source,target,id); normals.Add(nx); normals.Add(ny); normals.Add(nz); }
        }

        private static float[] GetVertex(List<float> source, int index)
        {
            var o=index*3; if(o<0||o+2>=source.Count) throw new InvalidDataException("OBJ vertex index out of range.");
            return new[]{source[o],source[o+1],source[o+2]};
        }

        private static void AddVertex(List<float> source, List<float> target, int index)
        {
            var o = index * 3;
            if (o < 0 || o + 2 >= source.Count) throw new InvalidDataException("OBJ vertex index out of range.");
            target.Add(source[o]); target.Add(source[o + 1]); target.Add(source[o + 2]);
        }

        private static int CreateProgram(string vertex, string fragment)
        {
            var vs = Compile(GLES20.GlVertexShader, vertex); var fs = Compile(GLES20.GlFragmentShader, fragment);
            var program = GLES20.GlCreateProgram(); GLES20.GlAttachShader(program, vs); GLES20.GlAttachShader(program, fs); GLES20.GlLinkProgram(program);
            var status = new int[1]; GLES20.GlGetProgramiv(program, GLES20.GlLinkStatus, status, 0);
            GLES20.GlDeleteShader(vs); GLES20.GlDeleteShader(fs);
            if (status[0] == 0) throw new InvalidOperationException("OpenGL program link failed: " + GLES20.GlGetProgramInfoLog(program));
            return program;
        }

        private static int Compile(int type, string source)
        {
            var shader = GLES20.GlCreateShader(type); GLES20.GlShaderSource(shader, source); GLES20.GlCompileShader(shader);
            var status = new int[1]; GLES20.GlGetShaderiv(shader, GLES20.GlCompileStatus, status, 0);
            if (status[0] == 0) throw new InvalidOperationException("OpenGL shader compile failed: " + GLES20.GlGetShaderInfoLog(shader));
            return shader;
        }

        public new void Dispose()
        {
            foreach (var mesh in _meshes.Values) mesh.Dispose();
            _meshes.Clear();
            if (_program != 0) { GLES20.GlDeleteProgram(_program); _program = 0; }
        }

        private const string VertexShader = "attribute vec4 aPosition; attribute vec3 aNormal; uniform mat4 uMvp; varying vec3 vNormal; void main(){ gl_Position=uMvp*aPosition; vNormal=aNormal; }";
        private const string FragmentShader = "precision mediump float; uniform vec4 uColor; uniform float uLighting; uniform float uTime; varying vec3 vNormal; void main(){ vec3 L=normalize(vec3(-0.45+0.18*sin(uTime*0.15),0.85,0.35+0.12*cos(uTime*0.15))); float d=max(dot(normalize(vNormal),L),0.0); float light=0.30+0.70*d; if(uLighting<0.5) light=1.0; gl_FragColor=vec4(uColor.rgb*light,uColor.a); }";
    }

    private sealed class Mesh : IDisposable
    {
        private FloatBuffer _vertexBuffer = null!;
        private FloatBuffer _normalBuffer = null!;
        private int _vertexCount;
        public int VertexCount => _vertexCount;
        public Mesh(float[] data)
        {
            var normals = new float[data.Length];
            for (var i=0;i<normals.Length;i+=3) { normals[i]=0; normals[i+1]=1; normals[i+2]=0; }
            Initialize(data,normals);
        }
        public Mesh(float[] data, float[] normals) { Initialize(data,normals); }
        private void Initialize(float[] data,float[] normals)
        {
            if(data.Length%3!=0 || normals.Length!=data.Length) throw new ArgumentException("Mesh position/normal buffers must match.");
            // VertexCount is derived from the immutable vertex data.
            _vertexCount = data.Length / 3;
            _vertexBuffer=ByteBuffer.AllocateDirect(data.Length*4)!.Order(ByteOrder.NativeOrder()!).AsFloatBuffer()!;
            _vertexBuffer.Put(data); _vertexBuffer.Position(0);
            _normalBuffer=ByteBuffer.AllocateDirect(normals.Length*4)!.Order(ByteOrder.NativeOrder()!).AsFloatBuffer()!;
            _normalBuffer.Put(normals); _normalBuffer.Position(0);
        }
        public void Bind(int positionLocation,int normalLocation)
        {
            _vertexBuffer.Position(0); GLES20.GlEnableVertexAttribArray(positionLocation); GLES20.GlVertexAttribPointer(positionLocation,3,GLES20.GlFloat,false,12,_vertexBuffer);
            _normalBuffer.Position(0); GLES20.GlEnableVertexAttribArray(normalLocation); GLES20.GlVertexAttribPointer(normalLocation,3,GLES20.GlFloat,false,12,_normalBuffer);
        }
        public void Unbind(int positionLocation,int normalLocation) { GLES20.GlDisableVertexAttribArray(positionLocation); GLES20.GlDisableVertexAttribArray(normalLocation); }
        public void Dispose() { _vertexBuffer.Dispose(); _normalBuffer.Dispose(); }
    }

}
