using System.Net;
using System.Text;
using LoadTestFramework.Validators;
using Microsoft.Extensions.Logging;
using NSubstitute;

namespace LoadTestFramework.Tests
{
    [TestFixture]
    public class JsonFieldValidatorTests
    {
        [Test]
        public async Task ValidateAsync_FieldMatches_ReturnsTrue()
        {
            var logger = Substitute.For<ILogger<JsonFieldValidator>>();
            var fieldName = "id";
            var expectedValue = "123";
            var json = "{\"id\":123,\"name\":\"Test\"}";
            var response = new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(json, Encoding.UTF8, "application/json")
            };

            var validator = new JsonFieldValidator(fieldName, expectedValue, logger);

            var result = await validator.ValidateAsync(response);

            Assert.That(result, Is.True);
            logger.DidNotReceive().Log(
                LogLevel.Warning,
                Arg.Any<EventId>(),
                Arg.Any<object>(),
                null,
                Arg.Any<Func<object, Exception?, string>>()
                );

            logger.DidNotReceive().Log(
                LogLevel.Error,
                Arg.Any<EventId>(),
                Arg.Any<object>(),
                null,
                Arg.Any<Func<object, Exception?, string>>()
                );
        }

        [Test]
        public async Task ValidateAsync_FieldDoesNotMatch_ReturnsFalseAndLogsWarning()
        {
            var logger = Substitute.For<ILogger<JsonFieldValidator>>();
            var fieldName = "id";
            var expectedValue = "999";
            var json = "{\"id\":123,\"name\":\"Test\"}";
            var response = new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(json, Encoding.UTF8, "application/json")
            };

            var validator = new JsonFieldValidator(fieldName, expectedValue, logger);

            var result = await validator.ValidateAsync(response);

            Assert.That(result, Is.False);
            logger.Received().Log(
                LogLevel.Warning,
                Arg.Any<EventId>(),
                Arg.Any<object>(),
                null,
                Arg.Any<Func<object, Exception?, string>>()
                );
        }

        [Test]
        public async Task ValidateAsync_FieldNotFound_ReturnsFalseAndLogsWarning()
        {
            var logger = Substitute.For<ILogger<JsonFieldValidator>>();
            var fieldName = "missing";
            var expectedValue = "value";
            var json = "{\"id\":123,\"name\":\"Test\"}";
            var response = new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(json, Encoding.UTF8, "application/json")
            };

            var validator = new JsonFieldValidator(fieldName, expectedValue, logger);

            var result = await validator.ValidateAsync(response);

            Assert.That(result, Is.False);
            logger.Received().Log(
                LogLevel.Warning,
                Arg.Any<EventId>(),
                Arg.Any<object>(),
                null,
                Arg.Any<Func<object, Exception?, string>>()
                );
        }

        [Test]
        public async Task ValidateAsync_InvalidJson_ReturnsFalseAndLogsError()
        {
            var logger = Substitute.For<ILogger<JsonFieldValidator>>();
            var fieldName = "id";
            var expectedValue = "123";
            var invalidJson = "{id:123"; // malformed JSON
            var response = new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(invalidJson, Encoding.UTF8, "application/json")
            };

            var validator = new JsonFieldValidator(fieldName, expectedValue, logger);

            var result = await validator.ValidateAsync(response);

            Assert.That(result, Is.False);

            logger.Received().Log(
                LogLevel.Error,
                Arg.Any<EventId>(),
                Arg.Any<object>(),
                null,
                Arg.Any<Func<object, Exception?, string>>()
                );
        }
    }
}