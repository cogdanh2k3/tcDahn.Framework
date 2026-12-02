// Ported from LazyCoder (MIT) — see THIRD_PARTY_NOTICES.md
#if !TCDAHN_MEMORYPACK
using System.Text;
using UnityEngine;
#endif

namespace tcDahn
{
    /// <summary>
    /// JSON (JsonUtility) by default; MemoryPack when TCDAHN_MEMORYPACK is defined.
    /// No BinaryFormatter fallback as in LazyCoder: it is obsolete and unsafe to deserialize.
    /// </summary>
    public static class DataSerializer
    {
#if TCDAHN_MEMORYPACK
        public static byte[] Serialize<T>(T data) where T : class
        {
            return MemoryPack.MemoryPackSerializer.Serialize(data);
        }

        public static T Deserialize<T>(byte[] bytes) where T : class
        {
            return MemoryPack.MemoryPackSerializer.Deserialize<T>(bytes);
        }
#else
        public static byte[] Serialize<T>(T data) where T : class
        {
            return Encoding.UTF8.GetBytes(JsonUtility.ToJson(data));
        }

        public static T Deserialize<T>(byte[] bytes) where T : class
        {
            return JsonUtility.FromJson<T>(Encoding.UTF8.GetString(bytes));
        }
#endif
    }
}
