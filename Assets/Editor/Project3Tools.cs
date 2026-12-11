using System;
using System.IO;
using GridEscape;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class Project3Tools
{
    static readonly string[] Scenes = { "Assets/Scenes/MainMenu.unity", "Assets/Scenes/Game.unity", "Assets/Scenes/Win.unity" };
    static void Require(bool value, string message) { if (!value) throw new Exception(message); }

    [MenuItem("Project 3/Run Logic Checks")]
    public static void Check()
    {
        var grid = new bool[5,5];
        for (int x=0;x<5;x++) for (int y=0;y<5;y++) grid[x,y]=true;
        for (int y=0;y<4;y++) grid[2,y]=false;
        var pathfinder = new GridPathfinder(grid);
        var start = new Vector2Int(1,1); var goal = new Vector2Int(3,1);
        var path = pathfinder.FindPath(start,goal);
        Require(path != null && path.Count == 8 && path[path.Count-1] == goal,"Expected optimal eight-step detour");
        foreach (var p in path) { Require(pathfinder.IsWalkable(p) && GridPathfinder.Distance(start,p)==1,"Illegal step"); start=p; }
        Require(pathfinder.FindPath(goal,goal).Count==0,"Same cell must have empty route");
        Require(pathfinder.FindPath(goal,new Vector2Int(-1,0))==null,"Out-of-bounds must fail");
        grid[2,4]=false;
        Require(pathfinder.FindPath(new Vector2Int(1,1),goal)==null,"Disconnected path must fail");
        var home = Vector2Int.zero;
        var brain = new GuardBrain(new[]{home,new Vector2Int(1,0)});
        brain.Tick(home,new Vector2Int(9,0)); Require(brain.State==GuardState.Patrol,"Patrol");
        brain.Tick(home,new Vector2Int(4,0)); Require(brain.State==GuardState.Chase,"Enter chase");
        brain.Tick(new Vector2Int(1,0),new Vector2Int(7,0)); Require(brain.State==GuardState.Chase,"Hysteresis");
        brain.Tick(new Vector2Int(1,0),new Vector2Int(9,0)); Require(brain.State==GuardState.Return,"Return");
        brain.Tick(home,new Vector2Int(9,0)); Require(brain.State==GuardState.Patrol,"Resume patrol");
        Debug.Log("Project 3 logic checks passed.");
    }

    [MenuItem("Project 3/Build Windows")]
    public static void BuildWindows()
    {
        Check();
        Directory.CreateDirectory("Builds/Windows");
        var report = BuildPipeline.BuildPlayer(Scenes,"Builds/Windows/GridEscape.exe",
            BuildTarget.StandaloneWindows64,BuildOptions.None);
        if (report.summary.result != BuildResult.Succeeded)
            throw new Exception("Build failed: "+report.summary.result);
        Directory.CreateDirectory("Builds/Windows/licenses");
        File.Copy("licenses/DotGothic16-OFL.txt","Builds/Windows/licenses/DotGothic16-OFL.txt",true);
        File.Copy("THIRD_PARTY_NOTICES.md","Builds/Windows/THIRD_PARTY_NOTICES.md",true);
        Debug.Log("Build succeeded: "+report.summary.outputPath);
    }
}
