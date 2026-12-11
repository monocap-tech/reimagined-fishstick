using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

namespace GridEscape
{
    // Relay Yard-inspired retained-mode Canvas HUD and overlays.
    // One scene, generated at runtime; no external font or prefab dependencies.
    public sealed class GridEscapeUI : MonoBehaviour
    {
        static readonly Color Ink = new Color(.90f,.93f,.94f,1f);
        static readonly Color Muted = new Color(.62f,.72f,.78f,1f);
        static readonly Color Accent = new Color(.32f,.80f,.82f,1f);
        static readonly Color Amber = new Color(1f,.718f,.302f,1f);
        static readonly Color Panel = new Color(.086f,.133f,.19f,.97f);
        static readonly Color ButtonColor = new Color(.12f,.27f,.37f,1f);
        GameController game;
        Font font;
        Text state, title, detail, actionLabel;
        GameObject hud, overlay;
        Button action, menu, quit;
        string previousMode, previousState;

        public void Initialize(GameController controller)
        {
            game = controller;
            font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            var canvasObject = new GameObject("Grid Escape Canvas", typeof(RectTransform),typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster));
            canvasObject.transform.SetParent(transform,false);
            var canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1280,720);
            scaler.matchWidthOrHeight = .5f;
            if (FindAnyObjectByType<EventSystem>() == null)
            {
                var events = new GameObject("EventSystem",typeof(EventSystem),typeof(StandaloneInputModule));
                events.transform.SetParent(transform,false);
            }
            var root = canvasObject.transform;
            hud = new GameObject("Gameplay HUD",typeof(RectTransform));
            hud.transform.SetParent(root,false);
            Stretch((RectTransform)hud.transform);
            var top = Surface(hud.transform,"Status Band",Panel,new Vector2(0,1),new Vector2(1,1),new Vector2(16,-64),new Vector2(-16,-12));
            Label(top,"Title","GRID ESCAPE",new Vector2(0,0),new Vector2(.5f,1),new Vector2(16,0),new Vector2(-4,0),24,Accent,TextAnchor.MiddleLeft);
            state = Label(top,"Guard Status","",new Vector2(.5f,0),new Vector2(1,1),new Vector2(0,0),new Vector2(-180,0),20,Ink,TextAnchor.MiddleRight);
            MakeButton(top,"PAUSE",new Vector2(1,.5f),new Vector2(1,.5f),new Vector2(-158,-18),new Vector2(-12,18),game.TogglePause);
            var bottom = Surface(hud.transform,"Objective Band",Panel,new Vector2(0,0),new Vector2(1,0),new Vector2(16,12),new Vector2(-16,64));
            Label(bottom,"Objective","WASD / ARROWS   ·   REACH GREEN   ·   AVOID GUARD",Vector2.zero,Vector2.one,new Vector2(16,0),new Vector2(-180,0),18,Muted,TextAnchor.MiddleLeft);
            MakeButton(bottom,"RESTART",new Vector2(1,.5f),new Vector2(1,.5f),new Vector2(-158,-18),new Vector2(-12,18),game.ResetRun);

            overlay = Surface(root,"Screen Overlay",new Color(.01f,.02f,.05f,.88f),Vector2.zero,Vector2.one,Vector2.zero,Vector2.zero).gameObject;
            var card = Surface(overlay.transform,"Menu Panel",Panel,new Vector2(.5f,.5f),new Vector2(.5f,.5f),new Vector2(-250,-188),new Vector2(250,188));
            Surface(card,"Accent Rule",Accent,new Vector2(0,1),new Vector2(1,1),new Vector2(0,-4),Vector2.zero);
            title = Label(card,"Screen Title","GRID ESCAPE",new Vector2(0,1),new Vector2(1,1),new Vector2(20,-78),new Vector2(-20,-18),36,Accent,TextAnchor.MiddleCenter);
            detail = Label(card,"Instructions","",new Vector2(0,1),new Vector2(1,1),new Vector2(24,-153),new Vector2(-24,-83),19,Muted,TextAnchor.MiddleCenter);
            action = MakeButton(card,"START",new Vector2(0,1),new Vector2(1,1),new Vector2(48,-215),new Vector2(-48,-167),Primary);
            actionLabel = action.GetComponentInChildren<Text>();
            menu = MakeButton(card,"MAIN MENU",new Vector2(0,1),new Vector2(1,1),new Vector2(48,-273),new Vector2(-48,-225),game.ShowMenu);
            quit = MakeButton(card,"QUIT",new Vector2(0,1),new Vector2(1,1),new Vector2(48,-331),new Vector2(-48,-283),game.Quit);
            Update();
        }

        void Primary()
        {
            if (!game.Started) game.StartRun();
            else if (game.Paused) game.TogglePause();
            else game.ResetRun();
        }
        void Update()
        {
            if (game == null) return;
            string mode = !game.Started ? "Menu" : game.Result.Length != 0 ? game.Result : game.Paused ? "Pause" : "Game";
            if (mode != previousMode)
            {
                previousMode = mode;
                hud.SetActive(game.Started);
                overlay.SetActive(mode != "Game");
                title.text = mode == "Menu" ? "GRID ESCAPE" : mode == "Pause" ? "PAUSED" : mode;
                title.color = mode == "CAUGHT" ? Amber : Accent;
                detail.text = mode == "Menu" ? "Navigate the maze. Reach the green exit.\nAvoid the guard." :
                    mode == "Pause" ? "Escape to resume." :
                    mode == "ESCAPED" ? "You reached the exit." : "The guard caught you.";
                actionLabel.text = mode == "Menu" ? "START" : mode == "Pause" ? "RESUME" : "PLAY AGAIN";
                menu.gameObject.SetActive(mode != "Menu");
                quit.gameObject.SetActive(mode == "Menu");
                if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(null);
            }
            string s = game.State.ToString();
            if (s != previousState)
            {
                previousState = s;
                state.text = "GUARD / "+s.ToUpperInvariant();
                state.color = s == "Chase" ? Amber : Accent;
            }
        }

        static void Stretch(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero; rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero; rect.offsetMax = Vector2.zero;
        }
        static RectTransform Rect(Transform parent,string name,Vector2 min,Vector2 max,Vector2 lo,Vector2 hi)
        {
            var go = new GameObject(name,typeof(RectTransform));
            var rt = (RectTransform)go.transform;
            rt.SetParent(parent,false);
            rt.anchorMin=min; rt.anchorMax=max; rt.offsetMin=lo; rt.offsetMax=hi;
            return rt;
        }
        static RectTransform Surface(Transform parent,string name,Color color,Vector2 min,Vector2 max,Vector2 lo,Vector2 hi)
        {
            var rt=Rect(parent,name,min,max,lo,hi);
            rt.gameObject.AddComponent<Image>().color=color;
            return rt;
        }
        Text Label(Transform parent,string name,string value,Vector2 min,Vector2 max,Vector2 lo,Vector2 hi,int size,Color color,TextAnchor align)
        {
            var rt=Rect(parent,name,min,max,lo,hi);
            var text=rt.gameObject.AddComponent<Text>();
            text.font=font; text.text=value; text.fontSize=size; text.color=color; text.alignment=align;
            text.raycastTarget=false; text.resizeTextForBestFit=true; text.resizeTextMinSize=12; text.resizeTextMaxSize=size;
            return text;
        }
        Button MakeButton(Transform parent,string name,Vector2 min,Vector2 max,Vector2 lo,Vector2 hi,UnityEngine.Events.UnityAction callback)
        {
            var rt=Surface(parent,name+" Button",ButtonColor,min,max,lo,hi);
            var button=rt.gameObject.AddComponent<Button>();
            button.targetGraphic=rt.GetComponent<Image>();
            var colors=button.colors;
            colors.highlightedColor=new Color(.72f,.95f,1f,1f);
            colors.pressedColor=new Color(.6f,.78f,.85f,1f);
            button.colors=colors;
            var navigation=button.navigation; navigation.mode=Navigation.Mode.None; button.navigation=navigation;
            Label(rt,"Label",name,Vector2.zero,Vector2.one,new Vector2(5,2),new Vector2(-5,-2),20,Ink,TextAnchor.MiddleCenter);
            button.onClick.AddListener(callback);
            return button;
        }
    }
}
