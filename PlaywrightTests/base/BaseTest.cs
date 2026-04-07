using Microsoft.Playwright;
using NUnit.Framework;
using System.Threading.Tasks;
using System;
using System.IO;
using NUnit.Framework.Interfaces;

namespace PlaywrightTests.Base
{
    public class BaseTest
    {
        protected PlaywrightFactory Factory = null!;
        protected IPage Page = null!;
        private bool _isTracingStarted;

        [SetUp]
        public async Task SetUp()
        {
            Factory = new PlaywrightFactory();
            await Factory.InitializeAsync();
            Page = Factory.Page;

            await StartTracingAsync();
        }

        [TearDown]
        public async Task TearDown()
        {
            await CaptureScreenshotOnFailure();
            await StopTracingAsync();
            await Factory.DisposeAsync();
        }

        private async Task CaptureScreenshotOnFailure()
        {
            if (!BaseConfig.TakeScreenshotOnFailure)
                return;

            if (TestContext.CurrentContext.Result.Outcome.Status != TestStatus.Failed)
                return;

            if (Page == null)
                return;

            Directory.CreateDirectory(BaseConfig.ScreenshotsPath);

            var testName = TestContext.CurrentContext.Test.Name;
            var timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");

            var safeFileName = string.Join("_", testName.Split(Path.GetInvalidFileNameChars()));
            var screenshotPath = Path.Combine(
                BaseConfig.ScreenshotsPath,
                $"{safeFileName}_{timestamp}.png");

            await Page.ScreenshotAsync(new PageScreenshotOptions
            {
                Path = screenshotPath,
                FullPage = true
            });

            TestContext.WriteLine($"Screenshot saved: {screenshotPath}");
            TestContext.AddTestAttachment(screenshotPath, "Failure screenshot");
        }

        private async Task StartTracingAsync()
        {
            if (!BaseConfig.UseTracing)
                return;

            Directory.CreateDirectory(BaseConfig.TracesPath);

            await Factory.Context.Tracing.StartAsync(new TracingStartOptions
            {
                Screenshots = true,
                Snapshots = true,
                Sources = true
            });

            _isTracingStarted = true;
        }

        private async Task StopTracingAsync()
        {
            if (!BaseConfig.UseTracing || !_isTracingStarted)
                return;

            var isFailed = TestContext.CurrentContext.Result.Outcome.Status == TestStatus.Failed;

            if (isFailed)
            {
                Directory.CreateDirectory(BaseConfig.TracesPath);

                var testName = TestContext.CurrentContext.Test.Name;
                var timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
                var safeFileName = string.Join("_", testName.Split(Path.GetInvalidFileNameChars()));
                var tracePath = Path.Combine(BaseConfig.TracesPath, $"{safeFileName}_{timestamp}.zip");

                await Factory.Context.Tracing.StopAsync(new TracingStopOptions
                {
                    Path = tracePath
                });

                TestContext.WriteLine($"Trace saved: {tracePath}");
                TestContext.AddTestAttachment(tracePath, "Failure trace");
            }
            else
            {
                await Factory.Context.Tracing.StopAsync();
            }

            _isTracingStarted = false;
        }
    }
}