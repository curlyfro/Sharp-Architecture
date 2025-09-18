using NUnit.Framework;
using SharpArch.Core.DomainModel;
using SharpArch.Core;
using NUnit.Framework.Legacy;


namespace Tests.SharpArch.Core.DomainModel
{
    [TestFixture]
    public class ValueObjectTests
    {
        [Test]
        public void CannotHaveValueObjectWithDomainSignatureProperties() {
            ValueObjectWithDomainSignature invalidValueObject =
                new ValueObjectWithDomainSignature();

            Assert.Throws<PreconditionException>(
                () => invalidValueObject.GetSignatureProperties()
            );
        }

        [Test]
        public void Equality_DifferentReferences_SameValues_True() {
            DummyValueType valueObject1 = new DummyValueType { Id = 1, Name = "Luis" };
            DummyValueType valueObject2 = new DummyValueType { Id = 1, Name = "Luis" };
            Assert.That(valueObject1, Is.Not.SameAs(valueObject2));
            Assert.That(valueObject1, Is.EqualTo(valueObject2));
            Assert.That(valueObject1.Equals(valueObject2));
            Assert.That(valueObject1 == valueObject2);

            valueObject2.Name = "Billy";
            Assert.That(valueObject1 != valueObject2);
        }

        [Test]
        public void ShouldNotBeEqualWhenComparingDifferentTypes() {
            var valType = new DummyValueType { Id = 1, Name = "Luis" };
            var anotherType = new AnotherDummyValueType {
                Id = 1,
                Name = "Luis"
            };
            ClassicAssert.IsFalse(anotherType.Equals(valType));
        }

        [Test]
        public void ShouldBeEqualWithSameReference() {
            var valType = new DummyValueType();
            ClassicAssert.AreEqual(valType, valType);
        }

        [Test]
        public void ShouldBeEqualSameReferenceWithNonNullValues() {
            var valType = new DummyValueType { Id = 1, Name = "Luis" };
            ClassicAssert.AreEqual(valType, valType);
        }

        [Test]
        public void ShouldBeEqualWithDifferentReferences() {
            var valType = new DummyValueType { Id = 1, Name = "Luis" };
            var anotherValType = new DummyValueType { Id = 1, Name = "Luis" };
            ClassicAssert.AreEqual(anotherValType, valType);
        }

        [Test]
        public void ShouldnotBeEqualWithDifferentReferencesAndDifferentIds() {
            var valType = new DummyValueType { Id = 1, Name = "Luis" };
            var anotherValType = new DummyValueType {
                Id = 10,
                Name = "Luis"
            };
            ClassicAssert.AreNotEqual(anotherValType, valType);
        }

        [Test]
        public void ShouldNotBeEqualToNull() {
            var valType = new DummyValueType { Id = 1, Name = "Luis" };
            ClassicAssert.AreNotEqual(null, valType);
            ClassicAssert.AreNotEqual(valType, null);
        }

        [Test]
        public void ShouldGenerateSameHashcodeWhenEquals() {
            var valType = new DummyValueType { Id = 10, Name = "Miguel" };
            var anotherValType = new DummyValueType {
                Id = 10,
                Name = "Miguel"
            };
            ClassicAssert.AreEqual(valType.GetHashCode(), anotherValType.GetHashCode());
        }

        [Test]
        public void ShouldCompareAndReturnNotEqualWithOperators() {
            var valType = new DummyValueType { Id = 10, Name = "jose" };
            var anotherValType = new DummyValueType {
                Id = 20,
                Name = "Rui"
            };

            ClassicAssert.IsFalse(valType == anotherValType);
            ClassicAssert.IsTrue(valType != anotherValType);
        }

        [Test]
        public void ShouldNotBeEqualToNullWithOperators() {
            var valType = new DummyValueType { Id = 1, Name = "Luis" };

            ClassicAssert.IsFalse(null == valType);
            ClassicAssert.IsFalse(valType == null);
            ClassicAssert.IsTrue(null != valType);
            ClassicAssert.IsTrue(valType != null);
        }

        public class DummyValueType : ValueObject
        {
            public int Id { get; set; }
            public string Name { get; set; }
        }

        public class AnotherDummyValueType : ValueObject
        {
            public int Id { get; set; }
            public string Name { get; set; }
        }

        /// <summary>
        /// This is a nonsense object; i.e., it doesn't make sense to have
        /// a value object with a domain signature.
        /// </summary>
        public class ValueObjectWithDomainSignature : ValueObject
        {
            [DomainSignature]
            public string Name { get; set; }
        }
    }
}
