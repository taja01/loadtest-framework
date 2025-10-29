using System;
using System.Collections.Generic;
using LoadTestFramework.Configuration;
using LoadTestFramework.Validators;
using Microsoft.Extensions.Logging;
using NSubstitute;
using NUnit.Framework;

namespace LoadTestFramework.Tests
{
    [TestFixture]
    public class ValidatorFactoryTests
    {
        private ILoggerFactory _loggerFactory;

        [SetUp]
        public void SetUp()
        {
            _loggerFactory = Substitute.For<ILoggerFactory>();
            _loggerFactory.CreateLogger<StatusCodeValidator>().Returns(Substitute.For<ILogger<StatusCodeValidator>>());
            _loggerFactory.CreateLogger<BodyContentValidator>().Returns(Substitute.For<ILogger<BodyContentValidator>>());
            _loggerFactory.CreateLogger<HeaderValidator>().Returns(Substitute.For<ILogger<HeaderValidator>>());
            _loggerFactory.CreateLogger<JsonFieldValidator>().Returns(Substitute.For<ILogger<JsonFieldValidator>>());
        }

        [TearDown]
        public void TearDown()
        {
            _loggerFactory.Dispose();
        }

        [Test]
        public void Create_StatusCodeValidator_ReturnsStatusCodeValidator()
        {
            var config = new ValidatorConfig
            {
                Type = "StatusCode",
                Parameters = new Dictionary<string, string> { { "Expected", "200" } }
            };

            var validator = ValidatorFactory.Create(config, _loggerFactory);

            Assert.That(validator, Is.InstanceOf<StatusCodeValidator>());
        }

        [Test]
        public void Create_BodyContentValidator_ReturnsBodyContentValidator()
        {
            var config = new ValidatorConfig
            {
                Type = "BodyContains",
                Parameters = new Dictionary<string, string> { { "Expected", "foo" } }
            };

            var validator = ValidatorFactory.Create(config, _loggerFactory);

            Assert.That(validator, Is.InstanceOf<BodyContentValidator>());
        }

        [Test]
        public void Create_HeaderValidator_ReturnsHeaderValidator()
        {
            var config = new ValidatorConfig
            {
                Type = "Header",
                Parameters = new Dictionary<string, string>
                {
                    { "HeaderName", "X-Test" },
                    { "ExpectedValue", "bar" }
                }
            };

            var validator = ValidatorFactory.Create(config, _loggerFactory);

            Assert.That(validator, Is.InstanceOf<HeaderValidator>());
        }

        [Test]
        public void Create_JsonFieldValidator_ReturnsJsonFieldValidator()
        {
            var config = new ValidatorConfig
            {
                Type = "JsonField",
                Parameters = new Dictionary<string, string>
                {
                    { "FieldName", "id" },
                    { "ExpectedValue", "123" }
                }
            };

            var validator = ValidatorFactory.Create(config, _loggerFactory);

            Assert.That(validator, Is.InstanceOf<JsonFieldValidator>());
        }

        [Test]
        public void Create_UnsupportedType_ThrowsNotSupportedException()
        {
            var config = new ValidatorConfig
            {
                Type = "UnknownType",
                Parameters = []
            };

            Assert.That(
                () => ValidatorFactory.Create(config, _loggerFactory),
                Throws.TypeOf<NotSupportedException>()
                    .With.Message.Contain("Validator type 'UnknownType' is not supported")
            );
        }
    }
}