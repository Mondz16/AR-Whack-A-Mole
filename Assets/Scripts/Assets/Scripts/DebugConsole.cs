using System.Text;
using UnityEngine;

public class DebugConsole : MonoBehaviour
{
	[SerializeField] private int maxLines = 200;
	[SerializeField] private KeyCode toggleKey = KeyCode.None; // mobile: use button
	[SerializeField] private bool startVisible = true;

	private StringBuilder buffer = new StringBuilder(4096);
	private Vector2 scroll;
	private bool visible;

	private void OnEnable()
	{
		visible = startVisible;
		Application.logMessageReceived += HandleLog;
	}

	private void OnDisable()
	{
		Application.logMessageReceived -= HandleLog;
	}

	private void Update()
	{
		if (toggleKey != KeyCode.None && Input.GetKeyDown(toggleKey))
		{
			visible = !visible;
		}
	}

	private void HandleLog(string condition, string stackTrace, LogType type)
	{
		if (buffer.Length > 0) buffer.Append('\n');
		buffer.Append('[').Append(type).Append("] ").Append(condition);
		TrimToMaxLines();
	}

	private void TrimToMaxLines()
	{
		int lines = 0;
		for (int i = buffer.Length - 1; i >= 0; i--)
		{
			if (buffer[i] == '\n')
			{
				lines++;
				if (lines >= maxLines)
				{
					buffer.Remove(0, i + 1);
					break;
				}
			}
		}
	}

	private void OnGUI()
	{
		if (!visible) return;

		const int margin = 8;
		int width = Screen.width - margin * 2;
		int height = Screen.height / 3;
		Rect window = new Rect(margin, Screen.height - height - margin, width, height);

		GUILayout.BeginArea(window, GUI.skin.box);
		GUILayout.BeginHorizontal();
		if (GUILayout.Button("Clear", GUILayout.Width(80)))
		{
			buffer.Length = 0;
		}
		if (GUILayout.Button(visible ? "Hide" : "Show", GUILayout.Width(80)))
		{
			visible = !visible;
		}
		GUILayout.FlexibleSpace();
		GUILayout.EndHorizontal();

		scroll = GUILayout.BeginScrollView(scroll, GUILayout.ExpandHeight(true));
		GUILayout.Label(buffer.ToString());
		GUILayout.EndScrollView();
		GUILayout.EndArea();
	}
}


