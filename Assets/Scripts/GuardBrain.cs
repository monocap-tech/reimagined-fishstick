using System;
using UnityEngine;
using Unity.Profiling;

namespace GridEscape
{
    public enum GuardState { Patrol, Chase, Return }

    // A decision tree is evaluated afresh; its leaves are intents, not movement.
    public sealed class GuardDecisionTree
    {
        abstract class Node { public abstract GuardState Evaluate(int distance, GuardState state, bool home); }
        sealed class Question : Node
        {
            readonly Func<int, GuardState, bool, bool> test;
            readonly Node yes, no;
            public Question(Func<int, GuardState, bool, bool> test, Node yes, Node no)
            { this.test = test; this.yes = yes; this.no = no; }
            public override GuardState Evaluate(int d, GuardState s, bool h) => (test(d,s,h) ? yes : no).Evaluate(d,s,h);
        }
        sealed class Leaf : Node
        {
            readonly GuardState intent;
            public Leaf(GuardState intent) { this.intent = intent; }
            public override GuardState Evaluate(int d, GuardState s, bool h) => intent;
        }

        readonly Node root = new Question(
            (d,s,h) => d <= 4 || (s == GuardState.Chase && d <= 6),
            new Leaf(GuardState.Chase),
            new Question((d,s,h) => s != GuardState.Patrol && !h,
                new Leaf(GuardState.Return), new Leaf(GuardState.Patrol)));
        public GuardState Decide(int distance, GuardState current, bool atHome) => root.Evaluate(distance,current,atHome);
    }

    // FSM owns the persistent state and chooses a movement destination.
    public sealed class GuardBrain
    {
        static readonly ProfilerMarker DecideMarker = new ProfilerMarker("GridEscape.GuardDecision");
        readonly GuardDecisionTree tree = new GuardDecisionTree();
        readonly Vector2Int[] patrol;
        int waypoint;
        public GuardState State { get; private set; } = GuardState.Patrol;
        public Vector2Int Home => patrol[0];

        public GuardBrain(Vector2Int[] patrol) { this.patrol = patrol; }

        public Vector2Int Tick(Vector2Int guard, Vector2Int player)
        {
            using (DecideMarker.Auto())
            {
                GuardState intent = tree.Decide(GridPathfinder.Distance(guard,player), State, guard == Home);
                GuardState old = State;
                switch (State)
                {
                    case GuardState.Patrol:
                        if (intent == GuardState.Chase) State = GuardState.Chase;
                        break;
                    case GuardState.Chase:
                        if (intent != GuardState.Chase) State = guard == Home ? GuardState.Patrol : GuardState.Return;
                        break;
                    case GuardState.Return:
                        if (intent == GuardState.Chase) State = GuardState.Chase;
                        else if (guard == Home) { State = GuardState.Patrol; waypoint = 0; }
                        break;
                }
                if (old != State) Debug.Log("Guard: " + old + " -> " + State);
                switch (State)
                {
                    case GuardState.Chase: return player;
                    case GuardState.Return: return Home;
                    default:
                        if (guard == patrol[waypoint]) waypoint = (waypoint + 1) % patrol.Length;
                        return patrol[waypoint];
                }
            }
        }
    }
}
