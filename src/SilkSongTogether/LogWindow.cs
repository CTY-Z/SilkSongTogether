using System;
using System.Collections.Generic;
using BepInEx.Logging;
using UnityEngine;

namespace SilkSongTogether;

internal sealed class LogWindow
{
    private const int Capacity = 200;
    private readonly Queue<(LogLevel Level, string Text)> messages = new(Capacity);
    private (LogLevel Level, string Text)[] rows = Array.Empty<(LogLevel, string)>();
    private bool dirty;
    private bool visible;
    private bool oldCursorVisible;
    private CursorLockMode oldCursorLock;
    private Rect bounds = new(24, 48, 720, 360);
    private Vector2 scroll;
    private GUIStyle? lineStyle;

    // Log events may come from worker threads. Keep all Unity calls in the UI.
    public void OnLog(object sender, LogEventArgs entry)
    {
        string text = $"[{DateTime.Now:HH:mm:ss}] [{entry.Level}] {entry.Data}";
        if (text.Length > 2048)
            text = text.Substring(0, 2048) + " ...";
        lock (messages)
        {
            if (messages.Count == Capacity)
                messages.Dequeue();
            messages.Enqueue((entry.Level, text));
            dirty = true;
        }
    }

    public void Toggle()
    {
        if (visible)
        {
            Close();
            return;
        }

        oldCursorVisible = Cursor.visible;
        oldCursorLock = Cursor.lockState;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        scroll = Vector2.zero;
        visible = true;
    }

    public void Close()
    {
        if (!visible) return;
        visible = false;
        Cursor.lockState = oldCursorLock;
        Cursor.visible = oldCursorVisible;
    }

    public void Draw(int id, ManualLogSource logger)
    {
        if (!visible) return;

        // Keep the controls identical between IMGUI's layout and repaint passes.
        if (Event.current.type == EventType.Layout)
        {
            lock (messages)
            {
                if (dirty)
                {
                    rows = messages.ToArray();
                    dirty = false;
                }
            }
        }

        bounds.width = Mathf.Min(720, Screen.width);
        bounds.height = Mathf.Min(360, Screen.height);
        bounds.x = Mathf.Clamp(bounds.x, 0, Screen.width - bounds.width);
        bounds.y = Mathf.Clamp(bounds.y, 0, Screen.height - bounds.height);
        bounds = GUILayout.Window(id, bounds, _ => DrawContents(logger), "SilkSongTogether  /  Logs");
    }

    private void DrawContents(ManualLogSource logger)
    {
        GUILayout.BeginHorizontal();
        if (GUILayout.Button("Test log", GUILayout.Height(26)))
        {
            logger.LogInfo("Test log from SilkSongTogether.");
            scroll = Vector2.zero;
        }
        if (GUILayout.Button("Clear", GUILayout.Height(26)))
        {
            lock (messages)
            {
                messages.Clear();
                dirty = true;
            }
            scroll = Vector2.zero;
        }
        GUILayout.FlexibleSpace();
        GUILayout.Label($"{rows.Length} / {Capacity}    Newest first");
        if (GUILayout.Button("Close", GUILayout.Height(26)))
            Close();
        GUILayout.EndHorizontal();

        lineStyle ??= new GUIStyle(GUI.skin.label) { wordWrap = true, richText = false, fontSize = 15 };
        scroll = GUILayout.BeginScrollView(scroll, GUI.skin.box);
        if (rows.Length == 0)
            GUILayout.Label("No messages. Click Test log to write one.");
        for (int i = rows.Length - 1; i >= 0; i--)
        {
            lineStyle.normal.textColor = rows[i].Level switch
            {
                LogLevel.Error or LogLevel.Fatal => new Color(1f, 0.45f, 0.4f),
                LogLevel.Warning => new Color(1f, 0.8f, 0.3f),
                LogLevel.Debug => new Color(0.55f, 0.8f, 1f),
                _ => Color.white
            };
            GUILayout.Label(rows[i].Text, lineStyle);
        }
        GUILayout.EndScrollView();
        GUI.DragWindow(new Rect(0, 0, bounds.width, 20));
    }
}
