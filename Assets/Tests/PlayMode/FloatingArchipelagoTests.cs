using System.Collections;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using WebXR;

public sealed class FloatingArchipelagoTests
{
    private ArchipelagoLocomotion player;
    private Keyboard keyboard;
    private const BindingFlags PrivateInstance = BindingFlags.Instance | BindingFlags.NonPublic;

    [UnitySetUp]
    public IEnumerator SetUp()
    {
        yield return SceneManager.LoadSceneAsync("MainPlayground");
        yield return null;
        player = Object.FindFirstObjectByType<ArchipelagoLocomotion>();
        Assert.That(player, Is.Not.Null);
        Assert.That(player.enabled, Is.True);
    }

    [UnityTearDown]
    public IEnumerator TearDown()
    {
        if (player != null)
            player.GetComponent<CharacterController>().enabled = true;
        if (keyboard != null)
            InputSystem.RemoveDevice(keyboard);
        yield return null;
    }

    private static object Invoke(object target, string method, params object[] args)
    {
        return target.GetType().GetMethod(method, PrivateInstance).Invoke(target, args);
    }

    [Test]
    public void SnapTurnRequiresThresholdAndRecenteringAndPreservesHeadPosition()
    {
        player.PlayerCamera.transform.localPosition += new Vector3(0.3f, 0f, 0.2f);
        Vector3 head = player.PlayerCamera.transform.position;
        Invoke(player, "SnapTurn", 0.69f);
        Assert.That(Mathf.DeltaAngle(0f, player.transform.eulerAngles.y), Is.EqualTo(0f).Within(0.01f));
        Invoke(player, "SnapTurn", 0.7f);
        Assert.That(Mathf.DeltaAngle(0f, player.transform.eulerAngles.y), Is.EqualTo(45f).Within(0.01f));
        Invoke(player, "SnapTurn", 1f);
        Assert.That(Mathf.DeltaAngle(0f, player.transform.eulerAngles.y), Is.EqualTo(45f).Within(0.01f));
        Invoke(player, "SnapTurn", 0.2f);
        Invoke(player, "SnapTurn", -0.8f);
        Assert.That(Mathf.DeltaAngle(0f, player.transform.eulerAngles.y), Is.EqualTo(0f).Within(0.01f));
        Assert.That(Vector3.Distance(head, player.PlayerCamera.transform.position), Is.LessThan(0.001f));
    }

    [UnityTest]
    public IEnumerator DesktopWASDMovesAndFallingReturnsToSpawn()
    {
        keyboard = InputSystem.AddDevice<Keyboard>();
        Vector3 spawn = player.transform.position;
        InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.W));
        InputSystem.Update();
        Invoke(player, "Update");
        Assert.That(player.transform.position.z, Is.GreaterThan(spawn.z));
        InputSystem.QueueStateEvent(keyboard, new KeyboardState());
        InputSystem.Update();
        yield return null;
        CharacterController body = player.GetComponent<CharacterController>();
        body.enabled = false;
        player.transform.position = new Vector3(100f, -20f, 100f);
        body.enabled = true;
        yield return null;
        Assert.That(Vector2.Distance(new Vector2(player.transform.position.x, player.transform.position.z),
            new Vector2(spawn.x, spawn.z)), Is.LessThan(0.01f));
        Assert.That(player.transform.position.y, Is.GreaterThan(-1f));
    }

    [Test]
    public void VRThumbstickUsesHeadHeadingDeadzoneAndNormalizedDiagonalSpeed()
    {
        Invoke(player, "SetImmersive", true);
        player.PlayerCamera.transform.localRotation = Quaternion.Euler(0f, 90f, 0f);
        WebXRController controller = player.LeftController;
        typeof(WebXRController).GetField("controllerActive", PrivateInstance).SetValue(controller, true);
        typeof(WebXRController).GetField("thumbstickY", PrivateInstance).SetValue(controller, 1f);
        Vector3 before = player.transform.position;
        Invoke(player, "Update");
        Assert.That(player.transform.position.x, Is.GreaterThan(before.x));
        Assert.That(player.transform.position.z, Is.EqualTo(before.z).Within(0.001f));
        typeof(WebXRController).GetField("thumbstickY", PrivateInstance).SetValue(controller, 0.1f);
        before = player.transform.position;
        Invoke(player, "Update");
        Assert.That(player.transform.position.x, Is.EqualTo(before.x).Within(0.001f));
        typeof(WebXRController).GetField("thumbstickY", PrivateInstance).SetValue(controller, 1f);
        typeof(WebXRController).GetField("thumbstickX", PrivateInstance).SetValue(controller, 1f);
        before = player.transform.position;
        Invoke(player, "Update");
        Vector3 movement = player.transform.position - before;
        Assert.That(new Vector2(movement.x, movement.z).magnitude,
            Is.EqualTo(3f * Time.deltaTime).Within(0.001f));
    }

    [Test]
    public void BeaconsActivateOnlyWithinApproachRadiusOrTrackedControllerTouch()
    {
        EnergyBeacon[] beacons = Object.FindObjectsByType<EnergyBeacon>(FindObjectsSortMode.None);
        Assert.That(beacons.Length, Is.EqualTo(3));
        CharacterController body = player.GetComponent<CharacterController>();
        body.enabled = false;
        EnergyBeacon proximity = beacons[0];
        player.transform.position = proximity.transform.position + new Vector3(2.51f, 0f, 0f);
        Invoke(proximity, "Update");
        Assert.That(proximity.IsActivated, Is.False);
        player.transform.position = proximity.transform.position + new Vector3(2.49f, 0f, 0f);
        Invoke(proximity, "Update");
        Assert.That(proximity.IsActivated, Is.True);
        Assert.That(proximity.GetComponent<Light>().enabled, Is.True);
        Assert.That(proximity.GetComponent<AudioSource>().isPlaying, Is.True);
        Invoke(proximity, "Update");
        Assert.That(proximity.IsActivated, Is.True);

        EnergyBeacon touch = beacons[1];
        player.transform.position = Vector3.zero;
        WebXRController controller = player.LeftController;
        Renderer crystal = touch.GetComponentsInChildren<Renderer>().Single(r => r.name == "Beacon Crystal");
        controller.transform.position = crystal.transform.position;
        typeof(WebXRController).GetField("controllerActive", PrivateInstance).SetValue(controller, false);
        Invoke(touch, "Update");
        Assert.That(touch.IsActivated, Is.False);
        typeof(WebXRController).GetField("controllerActive", PrivateInstance).SetValue(controller, true);
        Invoke(touch, "Update");
        Assert.That(touch.IsActivated, Is.True);
        Assert.That(touch.GetComponent<Light>().enabled, Is.True);
        Assert.That(touch.GetComponent<AudioSource>().isPlaying, Is.True);
        Assert.That(beacons[2].IsActivated, Is.False);
    }
}
