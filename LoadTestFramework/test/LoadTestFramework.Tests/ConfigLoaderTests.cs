using LoadTestFramework.Configuration;

namespace LoadTestFramework.Tests
{
    [TestFixture]
    public class ConfigLoaderTests
    {
        private string _tempFilePath;

        [SetUp]
        public void SetUp()
        {
            _tempFilePath = Path.GetTempFileName();
        }

        [TearDown]
        public void TearDown()
        {
            if (File.Exists(_tempFilePath))
                File.Delete(_tempFilePath);
        }

        [Test]
        public async Task LoadAsync_ValidConfigFile_ReturnsExpectedConfig()
        {
            // Arrange: Write a sample config to the temp file
            var json = @"
            {
                ""Concurrency"": 2,
                ""DurationSeconds"": 10,
                ""Scenarios"": [
                    {
                        ""Name"": ""TestScenario"",
                        ""Steps"": [
                            {
                                ""Request"": {
                                    ""Method"": ""GET"",
                                    ""Url"": ""https://example.com""
                                },
                                ""Validators"": [
                                    {
                                        ""Type"": ""StatusCode"",
                                        ""Parameters"": { ""Expected"": ""200"" }
                                    }
                                ]
                            }
                        ]
                    }
                ]
            }";
            await File.WriteAllTextAsync(_tempFilePath, json);

            // Act
            var config = await ConfigLoader.LoadAsync(_tempFilePath);

            // Assert
            Assert.That(config, Is.Not.Null);
            Assert.That(config.Concurrency, Is.EqualTo(2));
            Assert.That(config.DurationSeconds, Is.EqualTo(10));
            Assert.That(config.Scenarios, Is.Not.Null.And.Count.EqualTo(1));
            Assert.That(config.Scenarios[0].Name, Is.EqualTo("TestScenario"));
            Assert.That(config.Scenarios[0].Steps, Is.Not.Null.And.Count.EqualTo(1));
            Assert.That(config.Scenarios[0].Steps[0].Request.Method, Is.EqualTo("GET"));
            Assert.That(config.Scenarios[0].Steps[0].Request.Url, Is.EqualTo("https://example.com"));
            Assert.That(config.Scenarios[0].Steps[0].Validators, Is.Not.Null.And.Count.EqualTo(1));
            Assert.That(config.Scenarios[0].Steps[0].Validators[0].Type, Is.EqualTo("StatusCode"));
            Assert.That(config.Scenarios[0].Steps[0].Validators[0].Parameters["Expected"], Is.EqualTo("200"));
        }
    }
}