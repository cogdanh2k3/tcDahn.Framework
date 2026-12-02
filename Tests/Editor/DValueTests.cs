using NUnit.Framework;

namespace tcDahn.Tests
{
    public class DValueTests
    {
        [Test]
        public void Value_SetSame_DoesNotRaiseEvent()
        {
            var value = new DValue<int>(1);
            int calls = 0;
            value.EventValueChanged += (_, _) => calls++;

            value.Value = 1;

            Assert.AreEqual(0, calls);
        }

        [Test]
        public void Value_SetDifferent_RaisesEventWithOldAndNew()
        {
            var value = new DValue<int>(1);
            int calls = 0, oldValue = 0, newValue = 0;
            value.EventValueChanged += (o, n) =>
            {
                calls++;
                oldValue = o;
                newValue = n;
            };

            value.Value = 2;

            Assert.AreEqual(1, calls);
            Assert.AreEqual(1, oldValue);
            Assert.AreEqual(2, newValue);
            Assert.AreEqual(2, value.Value);
        }

        [Test]
        public void Value_NullReference_DoesNotThrow()
        {
            var value = new DValue<string>(null);
            int calls = 0;
            value.EventValueChanged += (_, _) => calls++;

            Assert.DoesNotThrow(() => value.Value = null);
            Assert.AreEqual(0, calls);

            value.Value = "a";

            Assert.AreEqual(1, calls);
        }
    }
}
