using LibraryControl.Core;
using Moq;
using NUnit.Framework;

namespace LibraryControl.Tests;

[TestFixture]
public class LibraryServiceTests
{
    // Примерен тест. НЕ го изтривайте.
    [Test]
    public void CanBorrow_ZeroBooks_ReturnsTrue()
    {
        var rateMock = new Mock<IDailyRateService>();
        var library = new LibraryService(rateMock.Object);

        bool result = library.CanBorrow(0);

        Assert.That(result, Is.True);
    }



    // Добавете тестовете от заданията:
    // 1. [TestCase] при 4, 5 и 6 заети книги.

    [TestCase(4, true)]
    [TestCase(5,false)]
    [TestCase(6,false)]
    public void CanBorrow(int currentLoans, bool expected)
    {
        var rateMock = new Mock<IDailyRateService>();
        var library = new LibraryService(rateMock.Object);
        bool actual = library.CanBorrow(currentLoans);
        Assert.That(actual, Is.EqualTo(expected));
    }
    // 2. Assert.Throws при -1 заети книги.
    [Test]
    public void CanBorrow_NegativeValue_ThrowsArgumentOutOfRangeException()
    {
        var rateService = new Mock<IDailyRateService>();
        var libraryService = new LibraryService(rateService.Object);

        Assert.Throws<ArgumentOutOfRangeException>(() =>
            libraryService.CanBorrow(-1));
    }

    // 3. Setup / Returns: дневна ставка 0.50m за "STUDENT".


    [Test]
    public void CalculateFine()
    {
        var rateMock = new Mock<IDailyRateService>();
        rateMock.Setup(x => x.GetDailyRate("STUDENT"))
                .Returns(0.50m);

        var library = new LibraryService(rateMock.Object);

        var result = library.CalculateFine(4, "STUDENT");

        Assert.That(result, Is.EqualTo(2m));
    }

    // 4. Verify / Times.Once за валидно закъснение.
   
    [Test]
    public void CheckCalculateFineVerifyOnce()
    {
        var rateMock = new Mock<IDailyRateService>();
        rateMock.Setup(x => x.GetDailyRate("STUDENT")).Returns(0.50m);
        var library = new LibraryService(rateMock.Object);
        var result = library.CalculateFine(4, "STUDENT");
        Assert.That(result, Is.EqualTo(2m));
        rateMock.Verify(x => x.GetDailyRate("STUDENT"), Times.Once());
    }
    // 5. Verify / Times.Never и It.IsAny<string>() при 0 дни.
    [Test]
    public void CheckCalculateFineVerifyNever()
    {
        var rateMock = new Mock<IDailyRateService>();
        var library = new LibraryService(rateMock.Object);
        var result = library.CalculateFine(0, "STUDENT");
        Assert.That(result, Is.EqualTo(0m));
        rateMock.Verify(x => x.GetDailyRate(It.IsAny<string>()), Times.Never());
    }

   
}
