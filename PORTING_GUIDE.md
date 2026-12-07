# tcDahn.Framework — bổ sung phần còn thiếu so với LazyCoder (hướng dẫn chi tiết)

## Context
Repo LazyCoder (Core, Data, SO, AnimationSequencer) đã private → không cài lại được qua git URL.
Source (bản mới nhất steal-an-egg đang dùng) đã backup ở `C:\tc_Unity\Backup\LazyCoder` + `LazyCoder.zip` — giấy phép **MIT**
→ được phép copy/sửa, **bắt buộc giữ ghi công**.

Quyết định đã chốt:
- **Chỉ port phần steal-an-egg dùng** (chốt 2026-12-02) — giữ code tcDahn hiện có. Phần LazyCoder mà steal-an-egg không dùng
  được đánh dấu ⏭️ **Chưa port** (giữ hướng dẫn để làm khi có project cần).
- Module: **Core (DValue + Inspector), Data, SO**. AnimationSequencer: ⏭️ chưa port.
- **Không phụ thuộc Odin**: LazyCoder bản mới đã thay Odin bằng hệ Inspector riêng (`LazyCoder.Inspector`) → tcDahn port theo.
- **1 package, nhiều asmdef**; asmdef phụ thuộc bên thứ 3 chỉ compile khi project có thư viện đó.
- Data: **JSON mặc định + MemoryPack tùy chọn** (define `TCDAHN_MEMORYPACK`), root folder đổi được.
- **Dùng được 2 cách**: cài như UPM package, hoặc copy nguyên thư mục vào `Assets/` của project khác (xem mục bên dưới).
- Ngoài phạm vi: migrate steal-an-egg sang framework (làm sau — checklist ở cuối file).

## Trạng thái (cập nhật 2026-12-02)
| Bước | Trạng thái |
|---|---|
| 0. Backup + ghi công | ✅ Xong (backup bản mới, có zip; `THIRD_PARTY_NOTICES.md`, `LICENSE`, `"license"` đã có) |
| 1. `package.json`, asmdef | ✅ `"unity": "6000.3"`; `tcDahn.Editor.asmdef` chỉ Editor, reference theo tên |
| 2. Core: vá file đã có | ✅ Code hiện có đủ cho steal-an-egg. MonoTick, overload DDebug, 9 method Transform: ⏭️ chưa port |
| 3. Core: file mới | ✅ `DValue`, `EditorUtilities` (menu `tcDahn/...`) (phần còn lại ⏭️ chưa port) |
| 3b. Inspector | ✅ Đã port 11 file (compile offline OK; chưa thử hiển thị trong Unity) |
| 4. Data | ✅ Compile offline OK (JSON + MemoryPack); test save/load thật trong Unity: Bước 7 |
| 5. SO | ✅ Compile offline OK; chưa thử tạo asset/menu trong Unity |
| 6. AnimationSequencer | ⏭️ Chưa port (steal-an-egg không dùng) |
| 7. Verification | ⚠️ Cách A (`file:`) trên tcDahnFramework: compile 0 lỗi, 8/8 test EditMode pass, Inspector gắn đúng. Chưa: cách B (copy vào `Assets/`), `TCDAHN_MEMORYPACK` trong Unity (mới kiểm offline) |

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

Quy ước port: `namespace LazyCoder.Core/Data` → `tcDahn`; `LazyCoder.Core.Editor` → `tcDahn.Editor`;
`LazyCoder.Inspector` → `tcDahn.Inspector`; `LazyCoder.Inspector.Editor` → `tcDahn.Inspector.Editor`;
`LazyCoder.SO` → `tcDahn.SO`; `LazyCoder.AnimationSequencer` → `tcDahn.AnimationSequencer`;
`LzDebug` → `DDebug`; `LzValue` → `DValue`; define `LAZYCODER_*` → `TCDAHN_*`; menu `"LazyCoder/..."` → `"tcDahn/..."`.
Đầu mỗi file port thêm 1 dòng: `// Ported from LazyCoder (MIT) — see THIRD_PARTY_NOTICES.md`.

Đường dẫn viết tắt: `FW` = `C:\tc_Unity\Packages\tcDahn.Framework`, `LC` = `C:\tc_Unity\Backup\LazyCoder`.
**Chỉ port từ các thư mục bản mới** (bản cũ vẫn nằm cạnh trong `LC`, không dùng):

| Package | Thư mục trong `LC` | .cs / tổng file |
|---|---|---|
| Core | `lazycoder.unity.core@afb90016fb01` | 47 / 127 |
| Data | `lazycoder.unity.data@96187f096ac5` | 3 / 15 |
| SO | `lazycoder.unity.so@89188390ee2e` | 3 / 18 |
| AnimationSequencer | `lazycoder.unity.animationsequencer@4096eb582cef` | 17 / 47 |

Bản cũ (`core@41fc5a03a3db`, `so@14ea660e895e`, `animationsequencer@d1ff1fb1dc98`) còn dùng Odin, chưa có Inspector/MonoTick.

---

## Bước 0 — Backup + ghi công ✅
1. Backup: `LC` (4 thư mục bản mới ở bảng trên + bản cũ) và `C:\tc_Unity\Backup\LazyCoder.zip` — đã khớp 100% với `steal-an-egg/Library/PackageCache`.
   Từ giờ có thể xóa `lazycoder.*` khỏi manifest steal-an-egg / xóa `Library` mà không mất source.
2. `FW/THIRD_PARTY_NOTICES.md`: bảng package gốc → phần dùng → copyright
   (Core **(c) 2023**, Data/SO/AnimationSequencer **(c) 2025** LazyCoder), link repo cũ, toàn văn MIT.
3. `FW/LICENSE` + `package.json` `"license": "MIT"`.

## Bước 1 — Sửa nền tảng package (`package.json`, asmdef) ✅
- `FW/package.json`: `"unity": "6000.3"` (steal-an-egg và tcDahnFramework đều chạy 6000.3.13f1; `DDebug` port dùng `Color.softRed/...` là API 6.3).
- `FW/Editor/tcDahn.Editor.asmdef` **đang sai**: `excludePlatforms: ["Editor"]` → compile mọi nơi *trừ* Editor (vào cả build!). Sửa:
  ```json
  { "name": "tcDahn.Editor", "rootNamespace": "tcDahn.Editor",
    "references": ["tcDahn"], "includePlatforms": ["Editor"], "excludePlatforms": [],
    "autoReferenced": true }
  ```
- `FW/Runtime/tcDahn.asmdef`: **giữ nguyên**, không thêm reference bên thứ 3. `LazyCoder.Core.asmdef` reference TMP, Addressables, ResourceManager, UniTask, ALINE,
  nhưng chỉ `GameObjectAutoDestruct`, `LifetimeBindingAddressable` (UniTask/Addressables) và `MonoBaseGizmos` (ALINE) dùng tới — steal-an-egg không dùng file nào trong số đó
  (TMP thì không file Core nào dùng). Hai file Async để riêng trong `tcDahn.Async` (Bước 3). Bỏ ALINE (asset trả phí, chỉ `MonoBaseGizmos` dùng; steal-an-egg không có ALINE và không dùng `MonoBaseGizmos`).
  Cần lại sau này: thêm `versionDefines` `com.arongranberg.aline` → `TCDAHN_ALINE` + `"references": ["ALINE"]`, rồi port `MonoBaseGizmos.cs` (bản mới cũng dùng MonoTick).

## Bước 2 — Core: vá file đã có ✅
steal-an-egg chỉ dùng `MonoSingleton<T>` (`IAPController`, override `Start`/`OnDestroy`/`PersistAcrossScenes`) và
`MonoCallback` (`SafeInstance`, `IsDestroyed`, `EventApplicationPause/Focus/Quit`) — bản tcDahn hiện tại đã khớp.
Không gọi extension nào của LazyCoder, không dùng `LzDebug`, không override `Tick`. Các port Data/SO chỉ cần
`LzDebug.Log(Type, msg)` → thay bằng `DDebug.Log($"[{nameof(X)}] ...")`, không cần overload mới.

| File | Việc làm |
|---|---|
| `Runtime/Mono/MonoBase.cs` | ✅ `OnEnable/OnDisable` đã `protected virtual`. ⏭️ Chưa port: **thay cơ chế tick bằng MonoTick** (copy `LC/core/Runtime/Mono/MonoBase.cs`): implement `IMonoTick`, chỉ đăng ký phase mà class con override (`MonoTick.GetPhases(GetType(), typeof(MonoBase))`), đăng ký qua `MonoCallback.SafeInstance.Register(this, phases)`. Lý do: hiện **mọi** MonoBase (kể cả mọi MonoSingleton và chính MonoCallback) đều `+=` 3 event mỗi lần Start/OnEnable → gọi Tick rỗng mỗi frame, và mỗi `+=`/`-=` copy cả invocation list (tốn khi pooling). `TransformCached/GameObjectCached` dùng `if (!_x)` thay `??=` (`??=` bỏ qua null-check của UnityEngine.Object). |
| `Runtime/Mono/MonoTick.cs` (mới) | ⏭️ Chưa port. Copy nguyên: `MonoTickPhase`, `IMonoTick`, `MonoTick`, `MonoTickList` (đều `internal`). |
| `Runtime/Mono/MonoCallback.cs` | ✅ Đã bỏ `SafeInstance` riêng. ⏭️ Chưa port (đi cùng MonoTick): thêm 3 `MonoTickList` + `internal Register/Unregister(IMonoTick, MonoTickPhase)`; `Update/LateUpdate/FixedUpdate` chạy `list.Run()` trước rồi mới invoke event (giữ nguyên các `Event*` public). |
| `Runtime/Mono/MonoSingleton.cs` | ✅ `SafeInstance` + base `MonoBase`. ✅ (Bước 7) `SafeInstance` gán `_instance` ngay sau `AddComponent` như LazyCoder — ở edit mode `AddComponent` không chạy `Awake`, trước đây trả `null` → `DataBlock.Init` NullReferenceException (test bắt được). (Tùy chọn) LazyCoder log lỗi khi truy cập `Instance` sau khi đã destroy; tcDahn trả `null` im lặng — giữ nguyên cũng được. |
| `Runtime/Diagnostics/DDebug.cs` | ✅ Đã `static class`. ⏭️ Chưa port, thêm từ `LzDebug`: tham số `Color? color`, overload `Log(header, msg)`, `Log<T>(msg)` (header = `typeof(T).Name`), tương tự cho Warning/Error, `LogException`, bảng màu header cache theo tên. Giữ `[Conditional("UNITY_EDITOR"), Conditional("DEVELOPMENT_BUILD")]`. Lưu ý: LazyCoder dùng `Color.softRed/yellowNice/...` (API Unity 6.3) — nếu cần chạy Unity cũ hơn thì thay bằng `new Color(...)`. |
| `Runtime/Extensions/ExtensionTransform.cs` | ⏭️ Chưa port: thêm 9 method thiếu (copy từ `LC/.../ExtensionsTransform.cs`): `DestroyChildren`, `DestroyChildrenImmediate`, `GetUIPosition`, `RecursiveAction`, `RecursiveAction<T>`, `SetActiveChildren`, `SetLayersRecursively`, `Sort`, `SortAlphabetically`. |
| `Runtime/Patterns/StateMachine/*` | Đã khớp 100% với LazyCoder (chỉ khác whitespace) → **không đổi**. |
| `Runtime/Patterns/EventBus/*` | Khớp → **không đổi**. |

Bug phát hiện, **chưa sửa** (hỏi lại khi làm): `ExtensionTransform.ScaleByXYZ(x,y,z)` gán thẳng scale thay vì nhân.

## Bước 3 — Core: thêm file mới (port nguyên logic) ✅
Chỉ **`DValue`** được làm (steal-an-egg dùng `LzValue<int>` trong `DataIAP`); các mục còn lại ⏭️ chưa port.
Tất cả trong asmdef `tcDahn`:
- ⏭️ `Runtime/Extensions/`: `ExtensionsAnimator`, `ExtensionsArray`, `ExtensionsBounds`, `ExtensionsCamera`, `ExtensionsColor`, `ExtensionsGameObject`, `ExtensionsList`, `ExtensionsRectTransform`, `ExtensionsRigidbody2D`, `ExtensionsScrollRect`, `ExtensionsSprite`, `ExtensionsSpriteRenderer`, `ExtensionsString`, `ExtensionsVector2`, `ExtensionsVector2Int`, `ExtensionsVector3` (đặt tên theo style hiện có: `Extension<Tên>.cs`, vd `ExtensionGameObject.cs`).
- ⏭️ `Runtime/Utilities/CancelToken.cs`, `Runtime/Utilities/LifetimeBinding/LifetimeBinding.cs`: copy, đổi namespace.
- **Làm:** `Runtime/Utilities/DValue.cs` (= `LzValue<T>`): attribute MemoryPack bọc điều kiện:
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
  Tương thích save: MemoryPack không ghi tên type, mà ghi các member theo thứ tự khai báo — với `LzValue` là **2 member**: `_value` (`[MemoryPackInclude]`)
  rồi property public `Value`. → `DValue<T>` giữ đúng 2 member đó, đúng thứ tự, không thêm field/property public nào, và giữ constructor `DValue(T _value)`
  (MemoryPack khớp tham số constructor theo tên member). ✅ Đã kiểm: code MemoryPack sinh cho `DValue<T>` giống hệt `LzValue<T>` sau khi đổi tên.
- ⏭️ `Runtime/Inspector/MinMaxSliderAttribute.cs` (bản gốc namespace `LazyCoder.Core` → `tcDahn`) + drawer `Editor/MinMaxSliderDrawer.cs` (asmdef `tcDahn.Editor`).
- ⏭️ `Presets/` (5 preset import audio BGM/SFX): copy nguyên cả `.meta`.

⏭️ Asmdef mới **`Runtime/Async/tcDahn.Async.asmdef`** (cần UniTask + Addressables):
```json
{ "name": "tcDahn.Async", "rootNamespace": "tcDahn",
  "references": ["tcDahn", "UniTask", "Unity.Addressables", "Unity.ResourceManager"],
  "defineConstraints": ["TCDAHN_UNITASK", "TCDAHN_ADDRESSABLES"],
  "versionDefines": [
    { "name": "com.cysharp.unitask", "expression": "", "define": "TCDAHN_UNITASK" },
    { "name": "com.unity.addressables", "expression": "", "define": "TCDAHN_ADDRESSABLES" } ] }
```
Chứa: `GameObjectAutoDestruct.cs` (bản mới đã bỏ Odin, dùng `LazyCoder.Inspector` → đổi `using tcDahn.Inspector;`), `LifetimeBindingAddressable.cs`.

✅ Editor (`FW/Editor/`, asmdef `tcDahn.Editor`): `EditorUtilities.cs` (menu → `tcDahn/...`; "Clear Game Data" chỉ xóa `persistentDataPath/<DataFileHandler.RootFolderName>`). Không port `EditorFileBrowser.cs`: "Open GameData Directory" dùng `EditorUtility.OpenWithDefaultApp`.

→ verify: Unity compile 0 lỗi.

## Bước 3b — Inspector (thay Odin; steal-an-egg dùng ở ~25 file) ✅
steal-an-egg dùng: `[ShowIf]` ×40, `[Button]` ×11, `[LabelText]`, `[Preview]`; AnimationSequencer dùng thêm `[HorizontalGroup]`, `[Group]`, `[Title]`.
Thiếu bước này → steal-an-egg **không compile** khi gỡ LazyCoder.

- **Runtime** (asmdef `tcDahn`, namespace `tcDahn.Inspector`):
  `Runtime/Inspector/InspectorAttributes.cs` (`Title`, `Button`, `ReadOnly`, `Required`, `AssetsOnly`, `ShowIf`, `HideIf`, `LabelText`, `LabelWidth`, `OnValueChanged`, `ValidateInput`, `Preview`, `InlineEditor`, `ShowInInspector`)
  và `Runtime/Inspector/InspectorGroupAttributes.cs` (`Group`, `BoxGroup`, `FoldoutGroup`, `HorizontalGroup`, `TabGroup`).
  Các attribute này cố ý **không** kế thừa `PropertyAttribute` (để xếp chồng được) → giữ nguyên.
- **Editor** (asmdef `tcDahn.Editor`, namespace `tcDahn.Inspector.Editor`), copy 9 file từ `LC/core/Runtime/Editor/Inspector/` (~1.760 dòng) vào `FW/Editor/Inspector/`:
  `InspectorBuilder`, `InspectorEditor`, `InspectorElements`, `InspectorGroupTree`, `InspectorListElement`,
  `InspectorManagedReferenceElement`, `InspectorReflection`, `InspectorTypeDropdown`, `InspectorValueField`.
  Chỉ dùng UnityEditor/UIElements, không cần package ngoài.
- `InspectorEditor` là `[CustomEditor(typeof(MonoBehaviour/ScriptableObject), true, isFallback = true)]` → áp cho mọi script không có editor riêng.
  Phải giữ `public` (AnimationSequencer Editor kế thừa).
- Lưu ý: project có cả Odin thì 2 fallback editor tranh nhau — nếu gặp, bọc `InspectorEditor` bằng `#if !ODIN_INSPECTOR`.
- Ngoài namespace, có 2 chuỗi phải đổi theo (đã đổi): `InspectorReflection.AttributeNamespace = "tcDahn.Inspector"`
  (editor nhận attribute **theo tên namespace** — sai chuỗi này thì mọi attribute bị bỏ qua) và key SessionState của foldout trong `InspectorGroupTree` (`"tcDahn.Inspector.{type}.{path}"`).
- Không port `MinMaxSlider` (steal-an-egg không dùng; `InspectorReflection` chỉ nhắc tới trong comment).

→ verify: compile 0 lỗi; mở 1 SO/MonoBehaviour có `[ShowIf]`, `[Button]` → hiện/ẩn và bấm nút đúng.

## Bước 4 — Data (`Runtime/Data/`, vẫn trong asmdef `tcDahn`) ✅
steal-an-egg dùng: `DataBlock<T>.Instance/Save()`, override `Init()` (16 class), `DataFileHandler.LoadFromDevice/SaveToDevice` (`SaveProfile`).
→ `DataFileHandler` chỉ có `SaveToDevice/LoadFromDevice/DeleteInDevice` (`DeleteInDevice` cho `DataBlock.Delete()` sẵn có).
⏭️ Chưa port: `SaveToProject/LoadFromProject/DeleteInProject`, `DeleteAllInDevice`, `Load<T>(TextAsset)`.
✅ Đã kiểm (compile offline với MemoryPack generator): class mẫu kiểu `DataIAP`/`DataCage` kế thừa `DataBlock` chỉ serialize member của chính nó — base không thêm member.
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
   `SaveToDevice/LoadFromDevice/DeleteInDevice` (các hàm còn lại ⏭️); mọi thao tác file bọc try/catch + `DDebug.LogError`; tạo thư mục trước khi ghi
   (key có thể chứa thư mục con, vd `SaveProfile` dùng `"<profile>/Game.DataCage"`). File chưa tồn tại → trả `null`, không log (lần chạy đầu là bình thường).
   **Không thêm đuôi file** (LazyCoder lưu `<RootFolderName>/<key>` không có đuôi; hiện tcDahn thêm `.json` → không đọc được save cũ).
   (Hiện `RootFolderName`/`GetDevicePath` khai báo nhưng không dùng, file ghi thẳng vào gốc persistentDataPath — đây là bug.)
3. **Sửa** `DataBlock.cs`:
   - key file: `typeof(T).Name` → `typeof(T).ToString()` (khớp LazyCoder, vd `Game.DataCage`).
   - Thêm `protected virtual void Init()` — **giữ đúng tên + `protected`**: `SaveProfile` của steal-an-egg gọi `Init` qua reflection với `BindingFlags.Instance | BindingFlags.NonPublic`.
     Trong `Init` đăng ký `MonoCallback.SafeInstance` Pause(true)/Focus(false)/Quit → `Save()`; bỏ qua nếu `MonoCallback.IsDestroyed` (tránh tạo lại GameObject khi thoát Play Mode).
     (Bản LazyCoder không có guard này: khi `IsDestroyed`, `SafeInstance` trả `null` → NullReferenceException.)
   - `Instance` getter gọi `_instance.Init()` sau khi load/tạo mới.
   - `Save()` lưu `Instance` (không phải `_instance`) như LazyCoder — tránh ghi `null` khi chưa truy cập lần nào.
   - Lưu ý cho người dùng: lớp con phải `[Serializable]` (JSON) hoặc `[MemoryPackable] partial` (MemoryPack).
4. **Xóa** `DataAutoSave.cs` (+ `.meta`) — thay bằng MonoCallback.
5. Bật MemoryPack trong project: Player Settings > Scripting Define Symbols thêm `TCDAHN_MEMORYPACK` (MemoryPack cài bằng NuGet DLL nên versionDefines không tự phát hiện được).
6. **Tương thích save LazyCoder cũ** (quan trọng với game đã phát hành):
   - LazyCoder.Data tự bật `LAZYCODER_MEMORYPACK` qua `versionDefines` khi project có **UniTask** (không phải MemoryPack) → mọi project có UniTask đang lưu bằng MemoryPack.
   - File nằm ở `persistentDataPath/LazyCoder.Data/<typeof(T).ToString()>`.
   - Project đó phải: thêm define `TCDAHN_MEMORYPACK` **và** gọi `DataFileHandler.RootFolderName = "LazyCoder.Data";` ở `[RuntimeInitializeOnLoadMethod(BeforeSceneLoad)]`. Thiếu 1 trong 2 → người chơi mất dữ liệu.

→ verify: test bước 7.

## Bước 5 — SO ✅
steal-an-egg dùng `ScriptableObjectSingleton<T>` ở 5 class (`GameDatabaseSO`, `AlienEventSO`, `DragonEventSO`, `BreakConfigSO`, `JumpConfigSO`);
asset nằm ở `Resources/ScriptableObjectSingleton/<Game.XxxSO>` → giữ nguyên đường dẫn. Port đủ cả `ScriptableObjectHelper` và cửa sổ Editor.
Game code của steal-an-egg nằm trong Assembly-CSharp (không có asmdef nào reference `LazyCoder.SO`) → `tcDahn.SO` `autoReferenced` là đủ.
- `Runtime/SO/tcDahn.SO.asmdef`: `references: ["tcDahn"]`, namespace `tcDahn.SO`.
  - `ScriptableObjectSingleton.cs`: giữ đường dẫn `Resources/ScriptableObjectSingleton/{typeof(T)}` (tương thích asset cũ như `Game.GameDatabaseSO`); trong Editor tự tạo asset nếu thiếu.
  - `ScriptableObjectHelper.cs` (`#if UNITY_EDITOR`), log → `DDebug`.
- `Editor/SO/tcDahn.SO.Editor.asmdef`: `references: []` (như bản gốc; thêm `"tcDahn"` nếu đổi log sang `DDebug`), `includePlatforms: ["Editor"]`, **không** `defineConstraints`.
  - `ScriptableObjectEditorCreateWindow.cs`: bản mới là `EditorWindow` thường (không còn Odin), menu `Assets/Create/Scriptable Object`.

## Bước 6 — AnimationSequencer ⏭️ Chưa port
steal-an-egg không có code/prefab/scene nào dùng `AnimationSequence`. Giữ hướng dẫn dưới đây để làm khi có project cần.
- `AnimationSequencer/Runtime/tcDahn.AnimationSequencer.asmdef`: `references: ["tcDahn", "DOTween.Modules"]`, `defineConstraints: ["DOTWEEN"]`
  (DOTween tự thêm define `DOTWEEN` khi Setup; bản mới **không** cần Odin — dùng `tcDahn.Inspector`).
  Copy `AnimationSequence.cs` + 16 file `Step/*`.
- `AnimationSequencer/Editor/tcDahn.AnimationSequencer.Editor.asmdef`: `references: ["tcDahn", "tcDahn.Editor", "tcDahn.AnimationSequencer"]`, `includePlatforms: ["Editor"]`, `defineConstraints: ["DOTWEEN"]`.
  Copy `AnimationSequenceEditor.cs` (`AnimationSequenceInspector : InspectorEditor`, dùng `DG.DOTweenEditor` — DLL precompiled auto-referenced, bản gốc không khai báo trong asmdef).
- Yêu cầu project: DOTween đã "Create ASMDEF" (Tools > Demigiant > DOTween Utility Panel). steal-an-egg đã có `DOTween.Modules.asmdef` và define `DOTWEEN` (Android, iPhone, Standalone, WebGL).
- **Không** giữ GUID script cũ → prefab dùng AnimationSequence của LazyCoder sẽ mất reference (steal-an-egg không có prefab/scene/asset nào tham chiếu `AnimationSequence`, `GameObjectAutoDestruct`, `MonoCallback` — đã kiểm tra).

## Bước 7 — Verification ⚠️
1. Kiểm tra **cả 2 cách cài** trên 2 project Unity 6 trống:
   - Project A: manifest `"com.tcdahn.framework": "file:C:/tc_Unity/Packages/tcDahn.Framework"`.
   - Project B: copy thư mục FW (kèm `.meta`, bỏ `.git`) vào `Assets/tcDahn.Framework/`.
   Cả 2 phải compile 0 lỗi, menu `Assets/Create/Scriptable Object` hiện ra, test chạy được; ở B, build Player không chứa code Editor/test.
   Thêm vào checklist: `grep -rn "Packages/com.tcdahn\|Assets/tcDahn"` trong FW phải ra 0 kết quả.
2. Qua unityMCP `refresh_unity` + `read_console` (errors): 0 lỗi ở
   (a) project trống (`tcDahn`, `tcDahn.Editor`, `tcDahn.SO`, `tcDahn.SO.Editor` compile),
   (b) bật `TCDAHN_MEMORYPACK` (project có MemoryPack, vd steal-an-egg).
3. ✅ `FW/Tests/Editor/tcDahn.Tests.Editor.asmdef` (EditMode, chỉ Editor, theo quy tắc 3) + 8 test (`DataBlockTests`, `DValueTests`, `MonoSingletonTests`).
   Project chạy test phải khai báo `"testables": ["com.tcdahn.framework"]` trong `Packages/manifest.json` (tcDahnFramework đã có, kèm `com.coplaydev.unity-mcp`).
   Kết quả 2026-12-02 qua unityMCP `run_tests`: **8/8 pass**; hoàn tác bản sửa `SafeInstance` → 4 test fail (đúng như kỳ vọng).
   Đã có (đánh dấu theo danh sách cũ):
   - `DataBlock` save → reset `_instance` → load ra đúng giá trị (chạy cả JSON và MemoryPack).
   - `DataFileHandler.RootFolderName` đổi → file nằm đúng thư mục, không có đuôi.
   - `MonoSingleton.SafeInstance` gọi 2 lần → đúng 1 GameObject.
   - `DValue<T>` chỉ bắn `EventValueChanged` khi giá trị đổi; không lỗi khi `_value == null`.
   - `DValue<T>` serialize bằng MemoryPack ra đúng byte như `LzValue<T>` cũ (nếu còn mẫu save cũ) — ⏭️ chưa có test Unity (tcDahnFramework không có MemoryPack); đã so code generator offline.
   - (thêm) `Init` tìm được bằng reflection `Instance | NonPublic` (cả khi lớp con không override) — hợp đồng với `SaveProfile` của steal-an-egg.
   Chạy bằng `run_tests`.
   Kiểm tra Inspector qua `execute_code`: `InspectorReflection.AttributeNamespace` = namespace của attribute (`tcDahn.Inspector`); `Editor.CreateEditor(MonoCallback)` trả `InspectorEditor`.
4. Commit theo từng bước trong repo FW: `[Fix] Editor asmdef`, `[Add] DValue`, `[Add] Inspector`, `[Update] Data`, `[Add] SO`, `[Add] Tests`.

---

## Phụ lục — Migrate steal-an-egg (làm sau, ngoài phạm vi FW)
API steal-an-egg đang dựa vào — tcDahn phải giữ đúng chữ ký:
- `DataBlock<T>.Instance / Save() / Delete()`, `protected virtual void Init()`.
- `DataFileHandler.LoadFromDevice<T>(string)`, `SaveToDevice(data, string)` (`SaveProfile.cs`).
- `MonoCallback.SafeInstance / IsDestroyed / EventApplicationPause / EventApplicationFocus / EventApplicationQuit` (`SaveProfile.cs`, `EditorFastPlayBootstrap.cs`).
- `MonoSingleton<T>` với `protected abstract bool PersistAcrossScenes` (`IAPController.cs`).
- `LzValue<T>` → `DValue<T>` (`DataIAP.cs`).
- `ScriptableObjectSingleton<T>` (`GameDatabaseSO`, `AlienEventSO`, `DragonEventSO`, `BreakConfigSO`, `JumpConfigSO`; `TreadmillUpgradeSO` chỉ có `using LazyCoder.SO;` thừa).

Checklist:
1. FW xong bước 0–7.
2. Thêm define `TCDAHN_MEMORYPACK` + set `DataFileHandler.RootFolderName = "LazyCoder.Data"` (Bước 4.6).
3. Đổi `using` trong ~57 file: `LazyCoder.Data`/`LazyCoder.Core` → `tcDahn`, `LazyCoder.SO` → `tcDahn.SO`, `LazyCoder.Inspector` → `tcDahn.Inspector`.
   Thêm 2 chỗ viết đầy đủ `[LazyCoder.Inspector.Button]`: `BonusSpeedPopup.cs`, `NativeSideLayout.cs`. Bỏ `using LazyCoder;` ở `AdsHelper.cs`.
4. `LzValue` → `DValue`.
5. Xóa 4 dòng `lazycoder.*` khỏi `Packages/manifest.json`, thêm `com.tcdahn.framework`.
6. Verify: compile 0 lỗi; chạy game với save cũ → dữ liệu còn nguyên.
