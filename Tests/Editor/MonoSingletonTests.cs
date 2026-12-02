using NUnit.Framework;
using UnityEngine;

namespace tcDahn.Tests
{
    public class MonoSingletonTests
    {
        [TearDown]
        public void TearDown()
        {
            foreach (MonoCallback callback in Object.FindObjectsByType<MonoCallback>(FindObjectsSortMode.None))
                Object.DestroyImmediate(callback.gameObject);
        }

        // Edit mode: AddComponent does not run Awake, so SafeInstance must not rely on it
        [Test]
        public void SafeInstance_CalledTwice_ReturnsOneInstance()
        {
            if (MonoCallback.IsDestroyed)
                Assert.Inconclusive("MonoCallback was destroyed earlier in this editor session.");

            MonoCallback first = MonoCallback.SafeInstance;
            MonoCallback second = MonoCallback.SafeInstance;

            Assert.IsNotNull(first);
            Assert.AreSame(first, second);
            Assert.AreEqual(1, Object.FindObjectsByType<MonoCallback>(FindObjectsSortMode.None).Length);
        }
    }
}
