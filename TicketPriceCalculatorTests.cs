using CinemaTicketSystem;

namespace OKBatuhtin_pr3
{
    public class TicketPticeCalculatorTests
    {
        private readonly ITicketPriceCalculator _calculator;

        public TicketPticeCalculatorTests()
        {
            _calculator = new TicketPriceCalculator();
        }

        [Fact]
        public void CalculatePrice_Return300ForBasicTicket() //Билет без скидок
        {
            var request = new TicketRequest
            {
                Age = 30,
                IsStudent = false,
                IsVip = false,
                Day = DayOfWeek.Monday,
                SessionTime = new TimeSpan(15, 0, 0)
            };
            Assert.Equal(300, _calculator.CalculatePrice(request));
        }

        [Fact]
        public void CalculatePrice_ReturnZeroForChild() //Детский билет
        {
            var request = new TicketRequest
            {
                Age = 5,
                Day = DayOfWeek.Monday,
                SessionTime = new TimeSpan(15, 0, 0)
            };
            Assert.Equal(0, _calculator.CalculatePrice(request));
        }

        [Fact]
        public void CalculatePrice_ReturnForChild() //билет 6-17
        {
            var request = new TicketRequest
            {
                Age = 15, //40%
                Day = DayOfWeek.Monday,
                SessionTime = new TimeSpan(15, 0, 0)
            };
            Assert.Equal(180, _calculator.CalculatePrice(request));
        }

        [Fact]
        public void CalculatePrice_ReturnForOld() //билет 65+
        {
            var request = new TicketRequest
            {
                Age = 67, //50%
                Day = DayOfWeek.Monday,
                SessionTime = new TimeSpan(15, 0, 0)
            };
            Assert.Equal(150, _calculator.CalculatePrice(request));
        }

        [Fact]
        public void CalculatePrice_ReturnStudentDiscount() //Студенческая скидка
        {
            var request = new TicketRequest
            {
                Age = 20,
                IsStudent = true,
                Day = DayOfWeek.Monday,
                SessionTime = new TimeSpan(15, 0, 0)
            };
            Assert.Equal(240, _calculator.CalculatePrice(request));
        }

        [Fact]
        public void CalculatePrice_ReturnWednesdayDiscount() //Билет со скидкой по средам
        {
            var request = new TicketRequest
            {
                Age=30,
                Day = DayOfWeek.Wednesday,
                SessionTime = new TimeSpan(15, 0, 0)
            };
            Assert.Equal(210, _calculator.CalculatePrice(request));
        }

        [Fact]
        public void CalculatePrice_ReturnMondayDiscount() //Билет со скидкой по утрам
        {
            var request = new TicketRequest
            {
                Age = 30,
                Day = DayOfWeek.Monday,
                SessionTime = new TimeSpan(8, 0, 0)
            };
            Assert.Equal(255, _calculator.CalculatePrice(request));
        }

        [Fact]
        public void CalculatePrice_ReturnVipDiscount() //Билет со скидкой Vip
        {
            var request = new TicketRequest
            {
                Age = 30,
                IsVip=true,
                Day = DayOfWeek.Monday,
                SessionTime = new TimeSpan(15, 0, 0)
            };
            Assert.Equal(600, _calculator.CalculatePrice(request));
        }


        [Fact]
        public void CalculatePrice_ReturnMaxDiscount() //Билет с несколькими и max скидкой
        {
            var request = new TicketRequest
            {
                Age = 30,
                IsStudent=false,
                IsVip=false,
                Day = DayOfWeek.Wednesday, //30%
                SessionTime = new TimeSpan(10, 0, 0) //15%
            };
            Assert.Equal(210, _calculator.CalculatePrice(request));
        }



        [Theory]
        [InlineData(0)]
        [InlineData(120)]
        public void CalculatePrice_ReturnDiscountMinMaxAge(int age) //Граничные значения возраста
        {
            var request = new TicketRequest
            {
                Age = age,
                Day = DayOfWeek.Monday,
                SessionTime = new TimeSpan(15, 0, 0)
            };
            _calculator.CalculatePrice(request);
        }



        [Theory]
        [InlineData(5, 0)]
        [InlineData(6, 180)]
        [InlineData(17, 180)]
        [InlineData(18, 300)]
        [InlineData(25, 300)]
        [InlineData(26, 300)]
        [InlineData(64, 300)]
        [InlineData(65, 150)]
        public void CalculatePrice_ReturnDiscountAgeBoundaries(int age, int exception) //Скидка на граничный значениях возраста
        {
            var request = new TicketRequest
            {
                Age=age,
                Day=DayOfWeek.Monday,
                SessionTime=new TimeSpan(15, 0, 0)
            };
            Assert.Equal(exception, _calculator.CalculatePrice(request));
        }


        [Fact]
        public void CalculatePrice_ThrowArgumentNullException() //Отправка = null
        {
            Assert.Throws<ArgumentNullException>(() => _calculator.CalculatePrice(null));
        }


        [Theory]
        [InlineData(-1)]
        [InlineData(121)]
        public void CalculatePrice_ThrowArgumentOutOfRange(int age) //Некорректный возраст
        {
            var request = new TicketRequest
            {
                Age = age,
                Day = DayOfWeek.Monday,
                SessionTime = new TimeSpan(15, 0, 0)
            };
            Assert.Throws<ArgumentOutOfRangeException>(() => _calculator.CalculatePrice(request));
        }
    }
}