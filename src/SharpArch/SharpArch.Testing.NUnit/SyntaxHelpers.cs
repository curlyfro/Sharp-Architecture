using NUnit.Framework;
using System.Collections;
using System;
using NUnit.Framework.Legacy;


namespace SharpArch.Testing.NUnit
{
    public delegate void MethodThatThrows();

    /// <summary>
    /// Traken from http://code.google.com/p/codecampserver/source/browse/trunk/src/UnitTests/SpecExtensions.cs,
    /// these extensions provide a number of fluent methods to test objects.  These are optional methods which
    /// may be used in addition to, or in lieu of, NUnit.Framework.SyntaxHelpers.
    /// </summary>
    public static class SyntaxHelpers
    {
        public static void ShouldBeFalse(this bool condition) {
            ClassicAssert.IsFalse(condition);
        }

        public static void ShouldBeTrue(this bool condition) {
            ClassicAssert.IsTrue(condition);
        }

        public static object ShouldEqual(this object actual, object expected) {
            ClassicAssert.AreEqual(expected, actual);
            return expected;
        }

        public static object ShouldNotEqual(this object actual, object expected) {
            ClassicAssert.AreNotEqual(expected, actual);
            return expected;
        }

        public static void ShouldBeNull(this object anObject) {
            ClassicAssert.IsNull(anObject);
        }

        public static void ShouldBeNull(this object anObject, string message) {
            ClassicAssert.IsNull(anObject, message);
        }

        public static void ShouldNotBeNull(this object anObject) {
            ClassicAssert.IsNotNull(anObject);
        }

        public static void ShouldNotBeNull(this object anObject, string message) {
            ClassicAssert.IsNotNull(anObject, message);
        }

        public static object ShouldBeTheSameAs(this object actual, object expected) {
            ClassicAssert.AreSame(expected, actual);
            return expected;
        }

        public static object ShouldNotBeTheSameAs(this object actual, object expected) {
            ClassicAssert.AreNotSame(expected, actual);
            return expected;
        }

        public static void ShouldBeOfType(this object actual, Type expected) {
            ClassicAssert.IsInstanceOf(expected, actual);
        }

        public static void ShouldNotBeOfType(this object actual, Type expected) {
            ClassicAssert.IsNotInstanceOf(expected, actual);
        }

        public static void ShouldContain(this IList actual, object expected) {
            ClassicAssert.Contains(expected, actual);
        }

        public static IComparable ShouldBeGreaterThan(this IComparable arg1, IComparable arg2) {
            ClassicAssert.Greater(arg1, arg2);
            return arg2;
        }

        public static IComparable ShouldBeLessThan(this IComparable arg1, IComparable arg2) {
            ClassicAssert.Less(arg1, arg2);
            return arg2;
        }

        public static void ShouldBeEmpty(this ICollection collection) {
            ClassicAssert.IsEmpty(collection);
        }

        public static void ShouldBeEmpty(this string aString) {
            ClassicAssert.IsEmpty(aString);
        }

        public static void ShouldNotBeEmpty(this ICollection collection) {
            ClassicAssert.IsNotEmpty(collection);
        }

        public static void ShouldNotBeEmpty(this string aString) {
            ClassicAssert.IsNotEmpty(aString);
        }

        public static void ShouldContain(this string actual, string expected) {
            StringAssert.Contains(expected, actual);
        }

        public static string ShouldBeEqualIgnoringCase(this string actual, string expected) {
            StringAssert.AreEqualIgnoringCase(expected, actual);
            return expected;
        }

        public static void ShouldEndWith(this string actual, string expected) {
            StringAssert.EndsWith(expected, actual);
        }

        public static void ShouldStartWith(this string actual, string expected) {
            StringAssert.StartsWith(expected, actual);
        }

        public static void ShouldContainErrorMessage(this Exception exception, string expected) {
            StringAssert.Contains(expected, exception.Message);
        }

        public static Exception ShouldBeThrownBy(this Type exceptionType, MethodThatThrows method) {
            Exception exception = null;

            try {
                method();
            }
            catch (Exception e) {
                ClassicAssert.AreEqual(exceptionType, e.GetType());
                exception = e;
            }

            if (exception == null) {
                ClassicAssert.Fail(String.Format("Expected {0} to be thrown.", exceptionType.FullName));
            }

            return exception;
        }

        public static void ShouldEqualSqlDate(this DateTime actual, DateTime expected) {
            TimeSpan timeSpan = actual - expected;
            ClassicAssert.Less(Math.Abs(timeSpan.TotalMilliseconds), 3);
        }
    }
}
