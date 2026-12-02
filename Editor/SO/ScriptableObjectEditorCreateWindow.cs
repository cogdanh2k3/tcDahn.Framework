// Ported from LazyCoder (MIT) — see THIRD_PARTY_NOTICES.md
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace tcDahn.SO.Editor
{
    public class ScriptableObjectEditorCreateWindow : EditorWindow
    {
        private const string AssemblyAny = "Any Assemblies";

        private static readonly string PrefsKeyAssemblyName = $"{nameof(tcDahn.SO.Editor)}_AssemblyName";

        private static readonly string PrefsKeyTypeName = $"{nameof(tcDahn.SO.Editor)}_TypeName";

        private string _assemblyName = AssemblyAny;

        private string _typeName = null;

        private string[] _assemblyNames;
        
        private string[] _typeNames;

        private Dictionary<string, Type[]> _typesByAssemblyName;

        private void OnEnable()
        {
            minSize = new Vector2(500f, 170f);
            maxSize = minSize;
            maxSize = new Vector2(1000f, 170f);

            _typesByAssemblyName = new Dictionary<string, Type[]>();

            foreach (Assembly assembly in GetAllScriptAssemblies())
            {
                Type[] types = assembly.ExportedTypes
                    .Where(SelectType)
                    .ToArray();

                if (types.Length == 0)
                    continue;

                string assemblyName = assembly.GetName().Name;

                _typesByAssemblyName[assemblyName] = types;
            }

            _assemblyNames = new string[_typesByAssemblyName.Count + 1];
            _assemblyNames[0] = AssemblyAny;
            _typesByAssemblyName.Keys.CopyTo(_assemblyNames, 1);

            LoadPreferences();

            bool SelectType(Type type)
            {
                return type.IsSubclassOf(typeof(ScriptableObject)) &&
                       !type.IsAbstract &&
                       !type.IsSubclassOf(typeof(StateMachineBehaviour)) &&
                       !type.IsSubclassOf(typeof(UnityEditor.Editor)) &&
                       !type.IsSubclassOf(typeof(EditorWindow));
            }
        }

        private void OnGUI()
        {
            EditorGUI.BeginChangeCheck();

            using (new EditorGUILayout.HorizontalScope())
            {
                using (new EditorGUILayout.VerticalScope(EditorStyles.helpBox))
                {
                    GUILayout.Label("Assembly", EditorStyles.centeredGreyMiniLabel);
                    _assemblyName = Popup(_assemblyName, _assemblyNames);
                }

                using (new EditorGUILayout.VerticalScope(EditorStyles.helpBox))
                {
                    GUILayout.Label("Type", EditorStyles.centeredGreyMiniLabel);
                    _typeName = Popup(_typeName, _typeNames);
                }
            }

            if (EditorGUI.EndChangeCheck())
            {
                UpdateTypeName();
                SavePreferences();
            }

            GUILayout.Space(6f);
            GUILayout.Label("Create ScriptableObject Asset", EditorStyles.boldLabel);

            using (new EditorGUI.DisabledScope(string.IsNullOrEmpty(_typeName)))
            {
                if (GUILayout.Button("Create", GUILayout.Height(24f)))
                    CreateScriptableObjectInstance();

                if (GUILayout.Button("Create And Close", GUILayout.Height(40f)))
                {
                    CreateScriptableObjectInstance();
                    Close();
                }
            }
        }

        private static string Popup(string current, string[] options)
        {
            if (options == null || options.Length == 0)
            {
                EditorGUILayout.LabelField("(none)");
                return current;
            }

            int index = Mathf.Max(0, Array.IndexOf(options, current));
            return options[EditorGUILayout.Popup(index, options)];
        }

        private void UpdateTypeName()
        {
            Type[] types = null;

            if (_assemblyName == AssemblyAny)
            {
                types = _typesByAssemblyName.Values
                    .SelectMany(item => item)
                    .ToArray();
            }
            else
            {
                _typesByAssemblyName.TryGetValue(_assemblyName, out types);
            }

            _typeNames = types?.Select(GetTypeDisplayName).ToArray();

            // Update TypeName selection
            if (_typeNames == null)
                _typeName = null;
            else if (!_typeNames.Contains(_typeName))
                _typeName = _typeNames.FirstOrDefault();
        }

        private string GetTypeDisplayName(Type type)
        {
            return $"({type.Namespace}) {type.Name}";
        }
        
        private IEnumerable<Assembly> GetAllScriptAssemblies()
        {
            return Directory.EnumerateFiles($"Library/ScriptAssemblies/", "*.dll", SearchOption.AllDirectories)
                .Select(Assembly.LoadFrom);
        }

        private void LoadPreferences()
        {
            // Load saved assembly name
            _assemblyName = EditorPrefs.GetString(PrefsKeyAssemblyName, AssemblyAny);

            // Load saved type name
            _typeName = EditorPrefs.GetString(PrefsKeyTypeName, null);

            if (!_assemblyNames.Contains(_assemblyName))
                _assemblyName = AssemblyAny;

            UpdateTypeName();
        }

        private void SavePreferences()
        {
            EditorPrefs.SetString(PrefsKeyAssemblyName, _assemblyName);
            EditorPrefs.SetString(PrefsKeyTypeName, _typeName);
        }

        private void CreateScriptableObjectInstance()
        {
            Type[] types = null;

            if (_assemblyName == AssemblyAny)
            {
                types = _typesByAssemblyName.Values
                    .SelectMany(item => item)
                    .ToArray();
            }
            else
            {
                _typesByAssemblyName.TryGetValue(_assemblyName, out types);
            }

            Type targetType = types?.FirstOrDefault(x => GetTypeDisplayName(x) == _typeName);

            if (targetType == null)
            {
                Debug.LogError($"Cannot find type: {_typeName} in assembly: {_assemblyName}");
                return;
            }

            var asset = ScriptableObject.CreateInstance(targetType);

            ProjectWindowUtil.CreateAsset(asset, $"{targetType.FullName}.asset");
        }
        
        [MenuItem("Assets/Create/Scriptable Object", false, 0)]
        public static void ShowWindow()
        {
            var window = GetWindow<ScriptableObjectEditorCreateWindow>(true, "Create new ScriptableObject", true);
            window.ShowPopup();
        }
    }
}
