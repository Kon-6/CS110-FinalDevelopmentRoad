using NUnit.Framework;
using UnityEngine;
using System;
using System.Reflection;

public class FlashlightTests
{
    private GameObject testObject;
    private Component flashlightScript;
    private Light flashlight;
    private Type scriptType;

    [SetUp]
    public void Setup()
    {
        testObject = new GameObject("TestFlashlight");

        scriptType = Type.GetType(
            "FlashLightToggle, Assembly-CSharp");

        Assert.IsNotNull(scriptType,
            "FlashLightToggle script was not found.");
    }

    private void InitializeFlashlight()
    {
        flashlightScript = testObject.AddComponent(scriptType);

        scriptType.GetMethod("Awake",
            BindingFlags.NonPublic | BindingFlags.Instance)
            .Invoke(flashlightScript, null);
    }

    private void CollectFlashlight()
    {
        scriptType.GetMethod("CollectFlashlight")
            .Invoke(flashlightScript, null);
    }

    // Test 1 - Normal behavior
    [Test]
    public void CollectFlashlight_TurnsLightOn()
    {
        flashlight = testObject.AddComponent<Light>();
        InitializeFlashlight();

        Assert.IsFalse(flashlight.enabled);

        CollectFlashlight();

        Assert.IsTrue(flashlight.enabled);
    }

    // Test 2 - Boundary behavior
    [Test]
    public void CollectFlashlightTwice_StaysOn()
    {
        flashlight = testObject.AddComponent<Light>();
        InitializeFlashlight();

        CollectFlashlight();
        CollectFlashlight();

        Assert.IsTrue(flashlight.enabled);
    }

    // Test 3 - Missing component
    [Test]
    public void MissingLight_DoesNotCrash()
    {
        Assert.DoesNotThrow(() =>
        {
            InitializeFlashlight();
            CollectFlashlight();
        });
    }

    [TearDown]
    public void Cleanup()
    {
        UnityEngine.Object.DestroyImmediate(testObject);
    }
}