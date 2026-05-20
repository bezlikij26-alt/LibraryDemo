using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using StringTools;

namespace StringTools.Tests
{
    [TestClass]
    public class StringHelperTests
    {
        [TestMethod]
        public void Reverse_NormalWord_ReturnsReversed()
        {
            Assert.AreEqual("olleh", StringHelper.Reverse("hello"));
        }

        [TestMethod]
        public void Reverse_EmptyString_ReturnsEmpty()
        {
            Assert.AreEqual(string.Empty, StringHelper.Reverse(string.Empty));
        }

        [TestMethod]
        public void Reverse_Null_ThrowsArgumentNullException()
        {
            Assert.ThrowsException<ArgumentNullException>(() =>
                StringHelper.Reverse(null));
        }

        [TestMethod]
        public void WordCount_TypicalSentence_ReturnsCorrectCount()
        {
            Assert.AreEqual(3, StringHelper.WordCount("один два три"));
        }

        [TestMethod]
        public void WordCount_EmptyOrWhitespace_ReturnsZero()
        {
            Assert.AreEqual(0, StringHelper.WordCount(" "));
            Assert.AreEqual(0, StringHelper.WordCount(string.Empty));
        }

        [TestMethod]
        public void IsPalindrome_ClassicPhrase_ReturnsTrue()
        {
            Assert.IsTrue(
                StringHelper.IsPalindrome("А роза упала на лапу Азора"));
        }

        [TestMethod]
        public void IsPalindrome_NormalWord_ReturnsFalse()
        {
            Assert.IsFalse(StringHelper.IsPalindrome("программирование"));
        }

        [TestMethod]
        public void ToTitleCase_LowerInput_ReturnsTitleCased()
        {
            string result = StringHelper.ToTitleCase("инструментальные средства");
            Assert.IsTrue(result.StartsWith("И"));
        }
    }
}