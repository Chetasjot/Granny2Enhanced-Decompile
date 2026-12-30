// Global "Input" takes priority over UnityEngine.Input in game scripts, so they need no edits.
#if UNITY_ANDROID
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class Input
{
	static readonly (KeyCode key, string label, float x, float y)[] Buttons =
	{
		(KeyCode.E, "USE", .88f, .62f), (KeyCode.Mouse0, "FIRE", .76f, .72f), (KeyCode.F, "DROP", .88f, .42f),
		(KeyCode.Space, "JUMP", .88f, .82f), (KeyCode.C, "CROUCH", .76f, .88f), (KeyCode.R, "LEAVE", .66f, .88f),
		(KeyCode.Escape, "II", .95f, .08f),
	};
	static HashSet<KeyCode> now = new HashSet<KeyCode>(), before = new HashSet<KeyCode>();
	static Vector2 move, look, origin;
	static int stick = -1, frame = -1;

	static bool InGame => SceneManager.GetActiveScene().name == "Scene";
	static float Size => Screen.height * .14f;
	static Rect Area(float x, float y) => new Rect(Screen.width * x - Size / 2, Screen.height * y - Size / 2, Size, Size);

	static void Poll()
	{
		if (frame == Time.frameCount) return;
		frame = Time.frameCount;
		(before, now) = (now, before);
		now.Clear(); look = Vector2.zero;
		bool held = false;
		if (InGame)
			foreach (var t in UnityEngine.Input.touches)
			{
				if (t.phase == TouchPhase.Ended || t.phase == TouchPhase.Canceled) continue;
				var p = new Vector2(t.position.x, Screen.height - t.position.y);
				bool onButton = false;
				if (t.fingerId != stick)
					foreach (var b in Buttons)
						if (Area(b.x, b.y).Contains(p)) { now.Add(b.key); onButton = true; }
				if (onButton) continue;
				if (stick == -1 && t.phase == TouchPhase.Began && p.x < Screen.width * .4f) { stick = t.fingerId; origin = t.position; }
				if (t.fingerId == stick) { move = Vector2.ClampMagnitude((t.position - origin) / Size, 1f); held = true; }
				else look += t.deltaPosition * (40f / Screen.height);
			}
		if (!held) { stick = -1; move = Vector2.zero; }
		if (move.y > .5f) now.Add(KeyCode.W);
		if (move.y < -.5f) now.Add(KeyCode.S);
	}

	// Screen taps also register as Mouse0, so Mouse0 comes only from the FIRE button in game.
	static bool Real(KeyCode k) => !(InGame && k == KeyCode.Mouse0);
	public static bool GetKey(KeyCode k) { Poll(); return now.Contains(k) || (Real(k) && UnityEngine.Input.GetKey(k)); }
	public static bool GetKeyDown(KeyCode k) { Poll(); return (now.Contains(k) && !before.Contains(k)) || (Real(k) && UnityEngine.Input.GetKeyDown(k)); }
	public static bool GetKeyUp(KeyCode k) { Poll(); return (before.Contains(k) && !now.Contains(k)) || (Real(k) && UnityEngine.Input.GetKeyUp(k)); }

	public static float GetAxis(string name)
	{
		Poll();
		if (!InGame) return UnityEngine.Input.GetAxis(name);
		switch (name)
		{
			case "Horizontal": return move.x;
			case "Vertical": return move.y;
			case "Mouse X": return look.x;
			case "Mouse Y": return look.y;
			default: return UnityEngine.Input.GetAxis(name);
		}
	}
	public static float GetAxisRaw(string name) => GetAxis(name);

	[RuntimeInitializeOnLoadMethod]
	static void Install()
	{
		var go = new GameObject("TouchControls");
		Object.DontDestroyOnLoad(go);
		go.AddComponent<TouchControls>();
	}

	public static void Draw()
	{
		if (!InGame) return;
		foreach (var b in Buttons) GUI.Box(Area(b.x, b.y), b.label);
	}
}
#endif
