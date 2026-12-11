using System.Collections.Generic;
using UnityEngine;

namespace GridEscape
{
    public sealed class GameController : MonoBehaviour
    {
        // Rows are in world-space order, bottom to top.
        static readonly string[] Map = {
            "#############",
            "#P...#......#",
            "#....#......#",
            "#....#...#..#",
            "#....#...#..#",
            "#.G..#...#..#",
            "#....#...#..#",
            "#........#.E#",
            "#############"
        };
        static readonly Vector2Int[] Patrol = { new Vector2Int(2,5), new Vector2Int(4,5), new Vector2Int(4,2), new Vector2Int(2,2) };
        static readonly Color Floor = new Color32(44,57,73,255), Wall = new Color32(104,119,137,255),
            Trail = new Color32(125,86,44,255), ExitColor = new Color32(64,208,141,255);
        GridPathfinder grid;
        GuardBrain brain;
        Vector2Int player, guard, exit, playerStart, guardStart;
        SpriteRenderer[,] tiles;
        SpriteRenderer playerVisual, guardVisual;
        Camera view;
        Texture2D texture;
        Sprite square;
        List<Vector2Int> shownPath;
        float nextPlayer, nextGuard;
        string result = "";
        GridEscapeUI ui;
        bool paused, started;
        public GuardState State => brain.State;
        public string Result => result;
        public bool Paused => paused;
        public bool Started => started;

        void Start()
        {
            int w = Map[0].Length, h = Map.Length;
            var open = new bool[w,h];
            tiles = new SpriteRenderer[w,h];
            texture = new Texture2D(1,1,TextureFormat.RGBA32,false);
            texture.SetPixel(0,0,Color.white); texture.Apply(); texture.filterMode = FilterMode.Point;
            square = Sprite.Create(texture,new Rect(0,0,1,1),new Vector2(.5f,.5f),1);
            for (int y=0; y<h; y++)
            for (int x=0; x<w; x++)
            {
                char c = Map[y][x];
                var p = new Vector2Int(x,y);
                open[x,y] = c != '#';
                if (c=='P') playerStart=p;
                if (c=='G') guardStart=p;
                if (c=='E') exit=p;
                tiles[x,y] = MakeTile("Cell "+x+","+y,p,c=='#'?Wall:c=='E'?ExitColor:Floor,0,.94f);
            }
            grid = new GridPathfinder(open);
            playerVisual = MakeTile("Player",playerStart,new Color32(57,174,255,255),2,.69f);
            guardVisual = MakeTile("Guard",guardStart,Color.yellow,2,.69f);

            var cam = new GameObject("Main Camera");
            cam.transform.SetParent(transform);
            cam.tag = "MainCamera";
            view = cam.AddComponent<Camera>();
            view.orthographic = true;
            view.clearFlags = CameraClearFlags.SolidColor;
            view.backgroundColor = new Color32(15,23,35,255);
            cam.transform.position = new Vector3((w-1)*.5f,(h-1)*.5f,-10);
            FitCamera();
            ResetRun();
            ui = gameObject.AddComponent<GridEscapeUI>();
            ui.Initialize(this);
        }

        SpriteRenderer MakeTile(string label, Vector2Int p, Color color, int order, float size)
        {
            var go = new GameObject(label);
            go.transform.SetParent(transform);
            go.transform.position = new Vector3(p.x,p.y,0);
            go.transform.localScale = new Vector3(size,size,1);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = square; sr.color = color; sr.sortingOrder = order;
            return sr;
        }

        void FitCamera()
        {
            if (view != null) view.orthographicSize = Mathf.Max((Map.Length+3f)/2f,(Map[0].Length+1f)/(2f*Mathf.Max(.01f,view.aspect)));
        }
        void ClearPath()
        {
            if (shownPath != null)
                foreach (var p in shownPath) tiles[p.x,p.y].color = p==exit ? ExitColor : Floor;
            shownPath = null;
        }
        public void ResetRun()
        {
            Time.timeScale = 1f;
            paused = false;
            ClearPath();
            player = playerStart; guard = guardStart;
            brain = new GuardBrain(Patrol);
            result = "";
            nextPlayer = Time.time; nextGuard = Time.time + .4f;
            RefreshActors();
        }

        public void StartRun() { started = true; ResetRun(); }
        public void ShowMenu() { ResetRun(); started = false; }
        public void TogglePause()
        {
            if (!started || result.Length != 0) return;
            paused = !paused;
            Time.timeScale = paused ? 0f : 1f;
        }
        public void Quit() { Application.Quit(); }

        void Update()
        {
            if (grid == null) return;
            FitCamera();
            if (!started) return;
            if (Input.GetKeyDown(KeyCode.Escape)) { TogglePause(); return; }
            if (Input.GetKeyDown(KeyCode.R)) { ResetRun(); return; }
            if (paused || result.Length != 0) return;
            if (Time.time >= nextPlayer)
            {
                Vector2Int d = Vector2Int.zero;
                if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow)) d=Vector2Int.up;
                else if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow)) d=Vector2Int.down;
                else if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow)) d=Vector2Int.left;
                else if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow)) d=Vector2Int.right;
                if (d != Vector2Int.zero)
                {
                    nextPlayer = Time.time+.13f;
                    if (grid.IsWalkable(player+d)) player += d;
                    CheckOutcome();
                }
            }
            if (result.Length == 0 && Time.time >= nextGuard)
            {
                nextGuard = Time.time+.36f;
                var target = brain.Tick(guard,player);
                ClearPath();
                shownPath = grid.FindPath(guard,target);
                if (shownPath != null && shownPath.Count>0)
                {
                    foreach (var p in shownPath)
                        if (p != exit) tiles[p.x,p.y].color = Trail;
                    guard = shownPath[0];
                }
                CheckOutcome();
            }
            RefreshActors();
        }

        void CheckOutcome()
        {
            if (player == guard) result = "CAUGHT";
            else if (player == exit) result = "ESCAPED";
        }
        void RefreshActors()
        {
            playerVisual.transform.position = new Vector3(player.x,player.y,0);
            guardVisual.transform.position = new Vector3(guard.x,guard.y,0);
            guardVisual.color = brain.State==GuardState.Chase ? new Color32(255,86,89,255) :
                brain.State==GuardState.Return ? new Color32(227,180,92,255) : new Color32(255,145,56,255);
        }

        void OnDestroy()
        {
            Time.timeScale = 1f;
            if (square != null) Destroy(square);
            if (texture != null) Destroy(texture);
        }
    }
}
