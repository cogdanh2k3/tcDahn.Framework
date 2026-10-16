# tcDahn.Framework — bổ sung phần còn thiếu so với LazyCoder (hướng dẫn chi tiết)

## Context
Repo LazyCoder (Core, Data, SO, AnimationSequencer) đã private → không cài lại được qua git URL.
Source vẫn còn trong `C:\tc_Unity\Projects\steal-an-egg\Library\PackageCache\lazycoder.*` — giấy phép **MIT**
→ được phép copy/sửa, **bắt buộc giữ ghi công**. Cache này **mất** khi xóa dòng `lazycoder.*` khỏi manifest
hoặc xóa thư mục Library → phải backup trước tiên.

Quyết định đã chốt:
- **Chỉ bổ sung phần thiếu** — giữ code tcDahn hiện có, thêm những gì LazyCoder có mà tcDahn chưa có.
- Module: **Core, Data, SO, AnimationSequencer**.
- **1 package, nhiều asmdef**; asmdef phụ thuộc bên thứ 3 chỉ compile khi project có thư viện đó.
- Data: **JSON mặc định + MemoryPack tùy chọn** (define `TCDAHN_MEMORYPACK`), root folder đổi được.
- **Dùng được 2 cách**: cài như UPM package, hoặc copy nguyên thư mục vào `Assets/` của project khác (xem mục bên dưới).
- Ngoài phạm vi: migrate steal-an-egg sang framework (làm sau).

## Hai cách cài đặt (cùng một thư mục, không cần bản build riêng)
Unity coi thư mục có `package.json` + asmdef + `.meta` là package khi nằm trong `Packages/`/manifest,
và coi là asset thường khi nằm trong `Assets/` (`package.json` khi đó chỉ là TextAsset vô hại).

**A. Package (UPM)** — sửa `Packages/manifest.json` của project:
```json
"com.tcdahn.framework": "https://github.com/cogdanh2k3/tcDahn.Framework.git#v1.0.0"   // git, khóa theo tag
"com.tcdahn.framework": "file:C:/tc_Unity/Packages/tcDahn.Framework"                  // local, sửa trực tiếp được
```
(Git package là read-only; muốn vừa dùng vừa sửa thì dùng `file:`.)

**B. Folder** — copy (hoặc `git submodule add https://github.com/cogdanh2k3/tcDahn.Framework.git Assets/tcDahn.Framework`)
vào `Assets/tcDahn.Framework/`. Copy **kèm `.meta`** để giữ GUID.

**Quy tắc bắt buộc để cả 2 cách đều chạy** (áp dụng cho mọi bước bên dưới):
1. **Không hardcode đường dẫn** `Packages/com.tcdahn.framework/...` hay `Assets/tcDahn.Framework/...`.
   Cần tìm asset của framework (preset, template...) thì dùng `AssetDatabase.FindAssets("t:Preset", ...)`
   hoặc lấy thư mục từ một script mốc: `AssetDatabase.GetAssetPath(MonoScript.FromScriptableObject(...))`.
2. **Mọi code đều nằm trong asmdef** (kể cả Editor) — không dựa vào thư mục đặc biệt `Editor/` của Assembly-CSharp.
   Asmdef reference **theo tên** (`"tcDahn"`), không theo GUID.
3. Asmdef test phải có `"defineConstraints": ["UNITY_INCLUDE_TESTS"]`, references `UnityEngine.TestRunner`,
   `UnityEditor.TestRunner`, `overrideReferences: true` + `precompiledReferences: ["nunit.framework.dll"]` — nếu không, khi kéo vào `Assets/` test bị compile vào project người dùng.
4. Asset framework tạo ra cho người dùng (vd `ScriptableObjectSingleton`) luôn ghi vào `Assets/Resources/...` của project,
   **không** ghi vào thư mục framework (git package là read-only).
5. Tài liệu/mẫu để trong thư mục có dấu `~` (`Documentation~/`, `Samples~/`) — Unity bỏ qua ở cả 2 cách.
   → chuyển file này thành `Documentation~/PORTING_GUIDE.md`.
6. **Commit đủ `.meta`** (`.gitignore` hiện tại không ignore `.meta` — giữ nguyên).
7. **Không cài cả 2 cách trong cùng 1 project** — trùng GUID + trùng tên asmdef → lỗi compile.
8. `versionDefines` (TCDAHN_UNITASK, TCDAHN_ADDRESSABLES) kiểm tra package có trong project, nên
   hoạt động như nhau ở cả 2 cách.

Quy ước port: `namespace LazyCoder.Core/Data` → `tcDahn`; `LazyCoder.SO` → `tcDahn.SO`;
`LazyCoder.AnimationSequencer` → `tcDahn.AnimationSequencer`; `LzDebug` → `DDebug`; `LzValue` → `DValue`;
define `LAZYCODER_*` → `TCDAHN_*`; menu `"LazyCoder/..."` → `"tcDahn/..."`. Đầu mỗi file port thêm 1 dòng:
`// Ported from LazyCoder (MIT) — see THIRD_PARTY_NOTICES.md`.

Đường dẫn viết tắt: `FW` = `C:\tc_Unity\Packages\tcDahn.Framework`, `LC` = thư mục backup ở bước 0.

---

## Bước 0 — Backup + ghi công
1. Backup ra `LC` = `C:/tc_Unity/Backup/LazyCoder` (ngoài mọi project Unity và ngoài FW — nằm trong `Assets/` sẽ trùng asmdef `LazyCoder.Core`):
   `mkdir -p C:/tc_Unity/Backup/LazyCoder` → `cp -r C:/tc_Unity/Projects/steal-an-egg/Library/PackageCache/lazycoder.* C:/tc_Unity/Backup/LazyCoder/`
   → thêm bản zip: `Compress-Archive -Path C:/tc_Unity/Backup/LazyCoder/* -DestinationPath C:/tc_Unity/Backup/LazyCoder.zip`.
   **Chưa** xóa `lazycoder.*` khỏi manifest steal-an-egg.
2. Tạo `FW/THIRD_PARTY_NOTICES.md`: bảng package gốc → phần dùng → copyright
   (Core **(c) 2023**, Data/SO/AnimationSequencer **(c) 2025** LazyCoder), link repo cũ, toàn văn MIT copy từ `LC/lazycoder.unity.core*/LICENSE`.
3. (Tùy chọn, nếu public) `FW/LICENSE`: copy LICENSE LazyCoder, đổi dòng thành `Copyright (c) 2026 tcDahn`; `package.json` thêm `"license": "MIT"`.
4. Commit `[Add] License notices` (kèm `.meta` nếu Unity đã tạo).
→ verify: `LC/` có đủ 4 thư mục — core 33 .cs/97 file, data 3/15, so 3/18, animationsequencer 17/47; FW có commit chứa `THIRD_PARTY_NOTICES.md`.

## Bước 1 — Sửa nền tảng package (`package.json`, asmdef)
- `FW/package.json`: `"unity": "6000.0"`, thêm `"license": "MIT"`, `"samples"` không cần.
- `FW/Editor/tcDahn.Editor.asmdef` **đang sai**: `excludePlatforms: ["Editor"]` → compile mọi nơi *trừ* Editor (vào cả build!). Sửa:
  ```json
  { "name": "tcDahn.Editor", "rootNamespace": "tcDahn.Editor",
    "references": ["tcDahn"], "includePlatforms": ["Editor"], "excludePlatforms": [],
    "autoReferenced": true }
  ```
- `FW/Runtime/tcDahn.asmdef`: **giữ nguyên**. Bỏ ALINE (asset trả phí, chỉ `MonoBaseGizmos` dùng; steal-an-egg không có ALINE và không dùng `MonoBaseGizmos`).
  Cần lại sau này: thêm `versionDefines` `com.arongranberg.aline` → `TCDAHN_ALINE` + `"references": ["ALINE"]`, rồi port `MonoBaseGizmos.cs` từ backup.

## Bước 2 — Core: vá file đã có
| File | Việc làm |
|---|---|
| `Runtime/Mono/MonoBase.cs` | `private void OnEnable/OnDisable` → `protected virtual` (subclass override được, như LazyCoder). |
| `Runtime/Mono/MonoSingleton.cs` | Thêm `public static T SafeInstance` (nếu `Instance == null` và chưa `IsDestroyed` → `new GameObject($"[Singleton] {typeof(T).Name}").AddComponent<T>()`). Đổi base `MonoBehaviour` → `MonoBase` để có `GameObjectCached` như LazyCoder. |
| `Runtime/Mono/MonoCallback.cs` | Xóa property `SafeInstance` riêng (đã có ở base). |
| `Runtime/Diagnostics/DDebug.cs` | `public class DDebug : MonoBehaviour` → `public static class DDebug`. Thêm từ `LzDebug`: tham số `Color? color`, overload `Log(header, msg)`, `Log<T>(msg)` (header = `typeof(T).Name`), tương tự cho Warning/Error, `LogException`, bảng màu header cache theo tên. Giữ `[Conditional("UNITY_EDITOR"), Conditional("DEVELOPMENT_BUILD")]`. Lưu ý: LazyCoder dùng `Color.softRed/yellowNice/...` (API Unity 6.3) — nếu cần chạy Unity cũ hơn thì thay bằng `new Color(...)`. |
| `Runtime/Extensions/ExtensionTransform.cs` | Thêm 9 method thiếu (copy từ `LC/.../ExtensionsTransform.cs`): `DestroyChildren`, `DestroyChildrenImmediate`, `GetUIPosition`, `RecursiveAction`, `RecursiveAction<T>`, `SetActiveChildren`, `SetLayersRecursively`, `Sort`, `SortAlphabetically`. |
| `Runtime/Patterns/StateMachine/*` | Đã khớp 100% với LazyCoder (chỉ khác whitespace) → **không đổi**. |
| `Runtime/Patterns/EventBus/*` | Khớp → **không đổi**. |

Bug phát hiện, **chưa sửa** (hỏi lại khi làm): `ExtensionTransform.ScaleByXYZ(x,y,z)` gán thẳng scale thay vì nhân.

## Bước 3 — Core: thêm file mới (port nguyên logic)
Tất cả trong asmdef `tcDahn`:
- `Runtime/Extensions/`: `ExtensionsAnimator`, `ExtensionsArray`, `ExtensionsBounds`, `ExtensionsCamera`, `ExtensionsColor`, `ExtensionsGameObject`, `ExtensionsList`, `ExtensionsRectTransform`, `ExtensionsRigidbody2D`, `ExtensionsScrollRect`, `ExtensionsSprite`, `ExtensionsSpriteRenderer`, `ExtensionsString`, `ExtensionsVector2`, `ExtensionsVector2Int`, `ExtensionsVector3` (đặt tên theo style hiện có: `Extension<Tên>.cs`, vd `ExtensionGameObject.cs`).
- `Runtime/Utilities/CancelToken.cs`, `Runtime/Utilities/LifetimeBinding/LifetimeBinding.cs`: copy, đổi namespace.
- `Runtime/Utilities/DValue.cs` (= `LzValue<T>`): attribute MemoryPack bọc điều kiện:
  ```csharp
  #if TCDAHN_MEMORYPACK
  [MemoryPack.MemoryPackable]
  #endif
  [System.Serializable]
  public partial class DValue<T> { [SerializeField]
  #if TCDAHN_MEMORYPACK
      [MemoryPack.MemoryPackInclude]
  #endif
      private T _value; ... }
  ```
  Sửa luôn chỗ `_value.Equals(value)` → `EqualityComparer<T>.Default.Equals(_value, value)` (bản gốc NullReference khi T là class và `_value == null`).
- `Presets/` (5 preset import audio BGM/SFX): copy nguyên cả `.meta`.

Asmdef mới **`Runtime/Async/tcDahn.Async.asmdef`** (cần UniTask + Addressables):
```json
{ "name": "tcDahn.Async", "rootNamespace": "tcDahn",
  "references": ["tcDahn", "UniTask", "Unity.Addressables", "Unity.ResourceManager"],
  "defineConstraints": ["TCDAHN_UNITASK", "TCDAHN_ADDRESSABLES"],
  "versionDefines": [
    { "name": "com.cysharp.unitask", "expression": "", "define": "TCDAHN_UNITASK" },
    { "name": "com.unity.addressables", "expression": "", "define": "TCDAHN_ADDRESSABLES" } ] }
```
Chứa: `GameObjectAutoDestruct.cs` (bỏ attribute Odin hoặc bọc `#if ODIN_INSPECTOR`), `LifetimeBindingAddressable.cs`.

Editor (`FW/Editor/`, asmdef `tcDahn.Editor`): `EditorFileBrowser.cs`, `EditorUtilities.cs` (menu → `tcDahn/...`; "Clear Game Data" xóa `persistentDataPath/<DataFileHandler.RootFolderName>`).

→ verify: Unity compile 0 lỗi.

## Bước 4 — Data (`Runtime/Data/`, vẫn trong asmdef `tcDahn`)
1. **Mới** `DataSerializer.cs`:
   ```csharp
   public static class DataSerializer {
   #if TCDAHN_MEMORYPACK
       public static byte[] Serialize<T>(T data) where T : class => MemoryPack.MemoryPackSerializer.Serialize(data);
       public static T Deserialize<T>(byte[] bytes) where T : class => MemoryPack.MemoryPackSerializer.Deserialize<T>(bytes);
   #else
       public static byte[] Serialize<T>(T data) where T : class => Encoding.UTF8.GetBytes(JsonUtility.ToJson(data));
       public static T Deserialize<T>(byte[] bytes) where T : class => JsonUtility.FromJson<T>(Encoding.UTF8.GetString(bytes));
   #endif
   }
   ```
   Không dùng BinaryFormatter (bản LazyCoder fallback) — deprecated, có lỗ hổng deserialize.
2. **Viết lại** `DataFileHandler.cs` theo API LazyCoder: `public static string RootFolderName = "tcDahn.Data";`
   `SaveToDevice/LoadFromDevice/DeleteInDevice/DeleteAllInDevice`, `SaveToProject/LoadFromProject/DeleteInProject`, `Load<T>(TextAsset)`; mọi thao tác file bọc try/catch + `DDebug.LogError`; tạo thư mục trước khi ghi. (Hiện `RootFolderName`/`GetDevicePath` khai báo nhưng không dùng, file ghi thẳng vào gốc persistentDataPath — đây là bug.)
3. **Sửa** `DataBlock.cs`:
   - key file: `typeof(T).Name` → `typeof(T).ToString()` (khớp LazyCoder).
   - Thêm `protected virtual void Init()`; trong `Init` đăng ký `MonoCallback.SafeInstance` Pause(true)/Focus(false)/Quit → `Save()`; bỏ qua nếu `MonoCallback.IsDestroyed` (tránh tạo lại GameObject khi thoát Play Mode).
   - `Instance` getter gọi `_instance.Init()` sau khi load/tạo mới.
   - Lưu ý cho người dùng: lớp con phải `[Serializable]` (JSON) hoặc `[MemoryPackable] partial` (MemoryPack).
4. **Xóa** `DataAutoSave.cs` (+ `.meta`) — thay bằng MonoCallback.
5. Bật MemoryPack trong project: Player Settings > Scripting Define Symbols thêm `TCDAHN_MEMORYPACK` (MemoryPack cài bằng NuGet DLL nên versionDefines không tự phát hiện được). Project nào cần đọc save LazyCoder cũ: gọi `DataFileHandler.RootFolderName = "LazyCoder.Data";` ở `[RuntimeInitializeOnLoadMethod(BeforeSceneLoad)]`.

→ verify: test bước 7.

## Bước 5 — SO
- `Runtime/SO/tcDahn.SO.asmdef`: `references: ["tcDahn"]`, namespace `tcDahn.SO`.
  - `ScriptableObjectSingleton.cs`: giữ đường dẫn `Resources/ScriptableObjectSingleton/{typeof(T)}` (tương thích asset cũ như `Game.GameDatabaseSO`); trong Editor tự tạo asset nếu thiếu.
  - `ScriptableObjectHelper.cs` (`#if UNITY_EDITOR`), log → `DDebug`.
- `Editor/SO/tcDahn.SO.Editor.asmdef`: `references: ["tcDahn", "tcDahn.SO"]`, `includePlatforms: ["Editor"]`, `defineConstraints: ["ODIN_INSPECTOR"]` (Odin tự thêm define này; DLL Sirenix auto-referenced).
  - `ScriptableObjectEditorCreateWindow.cs` (OdinEditorWindow, menu `Assets/Create/Scriptable Object`).

## Bước 6 — AnimationSequencer
- `AnimationSequencer/Runtime/tcDahn.AnimationSequencer.asmdef`: `references: ["tcDahn", "DOTween.Modules"]`, `defineConstraints: ["ODIN_INSPECTOR"]`.
  Copy `AnimationSequence.cs` + 16 file `Step/*`.
- `AnimationSequencer/Editor/tcDahn.AnimationSequencer.Editor.asmdef`: `references: ["tcDahn.AnimationSequencer", "DOTweenEditor"]` (kiểm tra tên asmdef DOTween Editor thực tế trong project), `includePlatforms: ["Editor"]`, `defineConstraints: ["ODIN_INSPECTOR"]`. Copy `AnimationSequenceEditor.cs`.
- Yêu cầu project: DOTween đã "Create ASMDEF" (Tools > Demigiant > DOTween Utility Panel). steal-an-egg đã có `DOTween.Modules.asmdef`.
- **Không** giữ GUID script cũ → prefab dùng AnimationSequence của LazyCoder sẽ mất reference (steal-an-egg hiện không có prefab/scene nào dùng, đã kiểm tra).

## Bước 7 — Verification
1. Kiểm tra **cả 2 cách cài** trên 2 project Unity 6 trống:
   - Project A: manifest `"com.tcdahn.framework": "file:C:/tc_Unity/Packages/tcDahn.Framework"`.
   - Project B: copy thư mục FW (kèm `.meta`, bỏ `.git`) vào `Assets/tcDahn.Framework/`.
   Cả 2 phải compile 0 lỗi, menu `tcDahn/...` hiện ra, test chạy được; ở B, build Player không chứa code Editor/test.
   Thêm vào checklist: `grep -rn "Packages/com.tcdahn\|Assets/tcDahn"` trong FW phải ra 0 kết quả.
2. Qua unityMCP `refresh_unity` + `read_console` (errors): 0 lỗi ở
   (a) project trống (chỉ `tcDahn`, `tcDahn.Editor`, `tcDahn.SO` compile; Async/SO.Editor/AnimationSequencer tự tắt),
   (b) có UniTask + Addressables + DOTween + Odin → tất cả asmdef compile,
   (c) bật `TCDAHN_MEMORYPACK`.
3. Thêm `FW/Tests/Runtime/tcDahn.Tests.asmdef` (EditMode) + test:
   - `DataBlock` save → reset `_instance` → load ra đúng giá trị (chạy cả JSON và MemoryPack).
   - `DataFileHandler.RootFolderName` đổi → file nằm đúng thư mục.
   - `MonoSingleton.SafeInstance` gọi 2 lần → đúng 1 GameObject.
   - `DValue<T>` chỉ bắn `EventValueChanged` khi giá trị đổi; không lỗi khi `_value == null`.
   Chạy bằng `run_tests`.
4. Commit theo từng bước trong repo FW: `[Fix] Editor asmdef`, `[Update] Mono`, `[Add] Extensions`, `[Update] Data`, `[Add] SO`, `[Add] AnimationSequencer`, `[Add] Tests`.
