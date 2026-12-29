using System.Collections;
using System.Diagnostics;
using System.IO;
using NUnit.Framework;
using PlaneRaper;
using Unity.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using TouchPhase = UnityEngine.InputSystem.TouchPhase;

// Not part of the game: record.sh copies this file into a temporary copy of the project and runs it there in Play mode.
// A bot holds a finger down and lines the ship up with the nearest enemy, while every frame is written as a JPG and the sound as raw samples.
public class GameplayRecorder
{
    const int Fps = 30, Width = 720, Height = 1280;
    const float BotSpeed = 8f; // world units per second

    RenderTexture target;

    [TearDown]
    public void ResetTime()
    {
        AudioRenderer.Stop();
        Time.captureDeltaTime = 0f;
        Time.timeScale = 1f;
    }

    [UnityTest, Timeout(100000)]
    public IEnumerator Record()
    {
        string frames = System.Environment.GetEnvironmentVariable("RECORD_FRAMES");
        int count = int.Parse(System.Environment.GetEnvironmentVariable("RECORD_SECONDS")) * Fps;

        Application.runInBackground = true;
        InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
        InputSystem.settings.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
        var touch = InputSystem.AddDevice<Touchscreen>();
        target = new RenderTexture(Width, Height, 24);
        var pixels = new Texture2D(Width, Height, TextureFormat.RGB24, false);
        Random.InitState(3); // close to the same waves in every recording; real-time effects shift them a little

        SceneManager.sceneLoaded += RenderToTarget;
        SceneManager.LoadScene(0);
        yield return null;
        SceneManager.sceneLoaded -= RenderToTarget;
        Time.captureDeltaTime = 1f / Fps;
        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = -1;
        InputSystem.QueueStateEvent(touch, new TouchState { touchId = 1, phase = TouchPhase.Began, position = new Vector2(100, 100) });

        var ship = Object.FindFirstObjectByType<HealthController>().transform;
        var run = Object.FindFirstObjectByType<ComboManager>().Run;
        using var sound = new BinaryWriter(File.Create($"{frames}/sound.f32"));
        File.WriteAllText($"{frames}/sound.rate", AudioSettings.outputSampleRate.ToString());
        UnityEditor.EditorUtility.audioMasterMute = false; // the editor starts muted in batch mode
        Assert.IsTrue(AudioRenderer.Start(), "the sound cannot be recorded");
        var clock = Stopwatch.StartNew();
        for (int i = 0; i < count; i++)
        {
            Steer(ship);
            yield return null;
            Canvas.ForceUpdateCanvases();
            Camera.main.Render();
            RenderTexture.active = target;
            pixels.ReadPixels(new Rect(0, 0, Width, Height), 0, 0);
            RenderTexture.active = null;
            File.WriteAllBytes($"{frames}/{i:0000}.jpg", pixels.EncodeToJPG(92));

            using (var samples = new NativeArray<float>(AudioRenderer.GetSampleCountForCaptureFrame() * 2, Allocator.Temp)) // stereo
            {
                AudioRenderer.Render(samples);
                sound.Write(System.Runtime.InteropServices.MemoryMarshal.AsBytes(samples.AsReadOnlySpan()));
            }

            // captureDeltaTime only fixes game time. Holding the frame keeps effects on unscaled time at their true length too.
            while (clock.Elapsed.TotalSeconds < 1.0 / Fps) System.Threading.Thread.Sleep(1);
            clock.Restart();
        }

        Camera.main.targetTexture = null;
        InputSystem.RemoveDevice(touch);
        TestContext.WriteLine($"score {run.Score}, combo {run.Combo}");
        Assert.Greater(run.Score, 0, "the bot did not destroy a single enemy");
    }

    void RenderToTarget(Scene scene, LoadSceneMode mode)
    {
        var camera = Camera.main;
        ((Behaviour)camera.GetComponent("PixelPerfectCamera")).enabled = false; // it follows the size of the Game view, not of the target
        camera.targetTexture = target;
        camera.orthographicSize = 10f;

        var hud = GameObject.Find("HUD").GetComponent<Canvas>(); // an overlay canvas would not be in the target
        hud.renderMode = RenderMode.ScreenSpaceCamera;
        hud.worldCamera = camera;
        hud.planeDistance = 5f;
        hud.sortingOrder = 100;
    }

    static void Steer(Transform ship)
    {
        Vector3 at = ship.position;
        EnemyController best = null;
        float lowestCost = float.MaxValue;
        foreach (var enemy in Object.FindObjectsByType<EnemyController>(FindObjectsSortMode.None))
        {
            Vector3 offset = enemy.transform.position - at;
            if (enemy.transform.position.y > 11f || offset.y < 1f) continue; // not on screen yet, or already passed
            float cost = Mathf.Abs(offset.x) / BotSpeed + offset.y / 20f;
            if (cost >= lowestCost) continue;
            lowestCost = cost;
            best = enemy;
        }

        if (best != null) ship.position = new Vector3(Mathf.MoveTowards(at.x, best.transform.position.x, BotSpeed * Time.deltaTime), -6.5f);
    }
}
