using LoadTestFramework.Validators;
using Microsoft.Extensions.Logging;
using NSubstitute;
using System.ComponentModel.DataAnnotations;
using System.Net;

namespace LoadTestFramework.Tests
{
    [TestFixture]
    public class StepTests
    {
        private class FakeHttpMessageHandler : HttpMessageHandler
        {
            private readonly HttpResponseMessage _response;
            private readonly Exception? _exception;

            public FakeHttpMessageHandler(HttpResponseMessage response)
            {
                _response = response;
            }

            public FakeHttpMessageHandler(Exception exception)
            {
                _exception = exception;
            }

            protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
            {
                if (_exception != null)
                    throw _exception;
                return Task.FromResult(_response);
            }
        }

        [Test]
        public async Task ExecuteAsync_ValidResponse_AllValidatorsPass_NoWarningsOrErrors()
        {
            // Arrange
            var response = new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("{\"result\":\"ok\"}")
            };
            var handler = new FakeHttpMessageHandler(response);
            var client = new HttpClient(handler);

            var request = new HttpRequestMessage(HttpMethod.Get, "http://test");
            var validator = Substitute.For<IValidator>();
            validator.ValidateAsync(Arg.Any<HttpResponseMessage>()).Returns(Task.FromResult(true));
            var logger = Substitute.For<ILogger<Step>>();

            var step = new Step(request, new List<IValidator> { validator }, logger, client);

            // Act
            await step.ExecuteAsync(CancellationToken.None);

            // Assert
            await validator.Received().ValidateAsync(Arg.Any<HttpResponseMessage>());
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
                Arg.Any<Exception>(),
                Arg.Any<Func<object, Exception?, string>>()
            );
        }

        [Test]
        public async Task ExecuteAsync_ValidatorFails_LogsWarning()
        {
            // Arrange
            var response = new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("{\"result\":\"fail\"}")
            };
            var handler = new FakeHttpMessageHandler(response);
            var client = new HttpClient(handler);

            var request = new HttpRequestMessage(HttpMethod.Get, "http://test");
            var validator = Substitute.For<IValidator>();
            validator.ValidateAsync(Arg.Any<HttpResponseMessage>()).Returns(Task.FromResult(false));
            var logger = Substitute.For<ILogger<Step>>();

            var step = new Step(request, new List<IValidator> { validator }, logger, client);

            // Act
            await step.ExecuteAsync(CancellationToken.None);

            // Assert
            await validator.Received().ValidateAsync(Arg.Any<HttpResponseMessage>());
            logger.Received().Log(
                LogLevel.Warning,
                Arg.Any<EventId>(),
                Arg.Any<object>(),
                null,
                Arg.Any<Func<object, Exception?, string>>()
            );
        }

        [Test]
        public async Task ExecuteAsync_HttpRequestThrows_LogsError()
        {
            // Arrange
            var exception = new HttpRequestException("Network error");
            var handler = new FakeHttpMessageHandler(exception);
            var client = new HttpClient(handler);

            var request = new HttpRequestMessage(HttpMethod.Get, "http://test");
            var logger = Substitute.For<ILogger<Step>>();

            var step = new Step(request, new List<IValidator>(), logger, client);

            // Act
            await step.ExecuteAsync(CancellationToken.None);

            // Assert
            logger.Received().Log(
                LogLevel.Error,
                Arg.Any<EventId>(),
                Arg.Any<object>(),
                exception,
                Arg.Any<Func<object, Exception?, string>>()
            );
        }
    }
}