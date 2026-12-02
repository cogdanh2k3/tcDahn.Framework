// Ported from LazyCoder (MIT) — see THIRD_PARTY_NOTICES.md
using System;
using System.Collections.Generic;
using UnityEngine;

namespace tcDahn
{
    // Keep members and their order as in LazyCoder's LzValue<T> (_value, then Value):
    // MemoryPack writes them by declaration order, so old LzValue save data stays readable.
#if TCDAHN_MEMORYPACK
    [MemoryPack.MemoryPackable]
#endif
    [Serializable]
    public partial class DValue<T>
    {
        [SerializeField]
#if TCDAHN_MEMORYPACK
        [MemoryPack.MemoryPackInclude]
#endif
        private T _value;

        public T Value
        {
            get => _value;
            set
            {
                if (EqualityComparer<T>.Default.Equals(_value, value))
                    return;

                T oldValue = _value;

                _value = value;

                EventValueChanged?.Invoke(oldValue, value);
            }
        }

        /// <summary>
        /// Value changed event, first argument is the old value, second is the new value
        /// </summary>
        public event Action<T, T> EventValueChanged;

        // Parameter name must match the field: MemoryPack binds constructor parameters to members by name.
        public DValue(T _value)
        {
            this._value = _value;
        }
    }
}
