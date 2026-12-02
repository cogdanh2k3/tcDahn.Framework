using System;
using System.IO;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using Object = UnityEngine.Object;

namespace tcDahn.Tests
{
    public class DataBlockTests
    {
        private const string TestRootFolder = "tcDahn.Tests.Data";

        [Serializable]
        public class TestData : DataBlock<TestData>
        {
            public static int InitCount;

            public int value;

            protected override void Init()
            {
                base.Init();
                InitCount++;
            }
        }

        [Serializable]
        public class PlainData : DataBlock<PlainData>
        {
        }

        private string _previousRootFolder;

        private static string TestDataPath =>
            Path.Combine(Application.persistentDataPath, TestRootFolder, typeof(TestData).ToString());

        [SetUp]
        public void SetUp()
        {
            _previousRootFolder = DataFileHandler.RootFolderName;
            DataFileHandler.RootFolderName = TestRootFolder;
            ResetInstance<TestData>();
            TestData.InitCount = 0;
        }

        [TearDown]
        public void TearDown()
        {
            ResetInstance<TestData>();
            DataFileHandler.RootFolderName = _previousRootFolder;

            string folder = Path.Combine(Application.persistentDataPath, TestRootFolder);
            if (Directory.Exists(folder))
                Directory.Delete(folder, true);

            foreach (MonoCallback callback in Object.FindObjectsByType<MonoCallback>(FindObjectsSortMode.None))
                Object.DestroyImmediate(callback.gameObject);
        }

        [Test]
        public void Save_ThenReload_RestoresValue()
        {
            TestData.Instance.value = 42;
            TestData.Save();

            ResetInstance<TestData>();

            Assert.AreEqual(42, TestData.Instance.value);
        }

        [Test]
        public void Save_WritesFileUnderRootFolder_WithoutExtension()
        {
            TestData.Save();

            Assert.IsTrue(File.Exists(TestDataPath), TestDataPath);
            Assert.IsFalse(File.Exists(TestDataPath + ".json"));
        }

        [Test]
        public void Instance_RunsInitOnce()
        {
            _ = TestData.Instance;
            _ = TestData.Instance;

            Assert.AreEqual(1, TestData.InitCount);
        }

        // steal-an-egg's SaveProfile calls Init through reflection with these flags
        [Test]
        public void Init_IsFoundAsNonPublicInstanceMethod()
        {
            const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;

            Assert.IsNotNull(typeof(TestData).GetMethod("Init", flags));
            Assert.IsNotNull(typeof(PlainData).GetMethod("Init", flags));
        }

        private static void ResetInstance<T>() where T : DataBlock<T>
        {
            typeof(DataBlock<T>)
                .GetField("_instance", BindingFlags.NonPublic | BindingFlags.Static)
                .SetValue(null, null);
        }
    }
}
