using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Edge;
using OpenQA.Selenium.Support.UI;

namespace TestProject3
{
    public class Variant1Tests
    {
        private EdgeDriver driver = null!;
        private WebDriverWait wait = null!;
        private const string BaseUrl = "https://the-internet.herokuapp.com";

        [SetUp]
        public void Setup()
        {
            driver = new EdgeDriver();
            driver.Manage().Window.Maximize();

            wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
        }

        private IAlert WaitForAlert(int timeoutSeconds = 5)
        {
            var alertWait = new WebDriverWait(driver, TimeSpan.FromSeconds(timeoutSeconds));
            return alertWait.Until(d =>
            {
                try
                {
                    return d.SwitchTo().Alert();
                }
                catch (NoAlertPresentException)
                {
                    return null;
                }
            })!;
        }

        // 1. Add/Remove Elements
        [Test]
        public void Test01_AddRemoveElements()
        {
            driver.Navigate().GoToUrl($"{BaseUrl}/add_remove_elements/");

            var addButton = driver.FindElement(By.XPath("//button[text()='Add Element']"));

            addButton.Click();
            addButton.Click();

            var deleteButtons = driver.FindElements(By.CssSelector("#elements button.added-manually"));
            Assert.That(deleteButtons.Count, Is.EqualTo(2), "Має з'явитися 2 кнопки Delete.");

            deleteButtons[0].Click();

            var remainingButtons = driver.FindElements(By.CssSelector("#elements button.added-manually"));
            Assert.That(remainingButtons.Count, Is.EqualTo(1), "Після видалення має залишитися 1 кнопка Delete.");
        }

        // 2. Checkboxes
        [Test]
        public void Test02_Checkboxes()
        {
            driver.Navigate().GoToUrl($"{BaseUrl}/checkboxes");

            var checkboxes = driver.FindElements(By.CssSelector("#checkboxes input[type='checkbox']"));
            Assert.That(checkboxes.Count, Is.EqualTo(2));

            Assert.That(checkboxes[0].Selected, Is.False);
            Assert.That(checkboxes[1].Selected, Is.True);

            checkboxes[0].Click();
            checkboxes[1].Click();

            Assert.That(checkboxes[0].Selected, Is.True, "Перший чекбокс має стати вибраним.");
            Assert.That(checkboxes[1].Selected, Is.False, "Другий чекбокс має стати знятим.");
        }

        // 3. Dropdown
        [Test]
        public void Test03_Dropdown()
        {
            driver.Navigate().GoToUrl($"{BaseUrl}/dropdown");

            var dropdownElement = driver.FindElement(By.Id("dropdown"));
            var select = new SelectElement(dropdownElement);

            Assert.That(select.SelectedOption.Text, Is.EqualTo("Please select an option"));

            select.SelectByText("Option 1");
            Assert.That(select.SelectedOption.Text, Is.EqualTo("Option 1"));

            select.SelectByValue("2");
            Assert.That(select.SelectedOption.Text, Is.EqualTo("Option 2"));
        }

        // 4. Inputs
        [Test]
        public void Test04_Inputs()
        {
            driver.Navigate().GoToUrl($"{BaseUrl}/inputs");

            var numberInput = driver.FindElement(By.CssSelector("input[type='number']"));

            numberInput.Clear();
            numberInput.SendKeys("100");
            Assert.That(numberInput.GetAttribute("value"), Is.EqualTo("100"));

            numberInput.SendKeys(Keys.ArrowUp);
            Assert.That(numberInput.GetAttribute("value"), Is.EqualTo("101"));

            numberInput.SendKeys(Keys.ArrowDown);
            Assert.That(numberInput.GetAttribute("value"), Is.EqualTo("100"));
        }

        // 5. Status Codes
        [Test]
        public void Test05_StatusCodes()
        {
            driver.Navigate().GoToUrl($"{BaseUrl}/status_codes");

            driver.FindElement(By.LinkText("200")).Click();
            Assert.That(driver.Url, Does.EndWith("/status_codes/200"));
            var content200 = driver.FindElement(By.CssSelector(".example p")).Text;
            Assert.That(content200, Does.Contain("This page returned a 200 status code."));

            driver.FindElement(By.LinkText("here")).Click();
            driver.FindElement(By.LinkText("404")).Click();
            Assert.That(driver.Url, Does.EndWith("/status_codes/404"));
            var content404 = driver.FindElement(By.CssSelector(".example p")).Text;
            Assert.That(content404, Does.Contain("This page returned a 404 status code."));
        }

        // 6. Dynamic Controls
        [Test]
        public void Test06_DynamicControls()
        {
            driver.Navigate().GoToUrl($"{BaseUrl}/dynamic_controls");

            var toggleCheckboxBtn = driver.FindElement(By.CssSelector("#checkbox-example button"));
            toggleCheckboxBtn.Click();

            var message = wait.Until(d =>
            {
                var msg = d.FindElements(By.Id("message")).FirstOrDefault();
                return (msg != null && msg.Displayed) ? msg : null;
            })!;

            Assert.That(message.Text, Is.EqualTo("It's gone!"));
            Assert.That(driver.FindElements(By.Id("checkbox")).Count, Is.EqualTo(0));

            toggleCheckboxBtn.Click();
            wait.Until(d => d.FindElements(By.Id("checkbox")).Count > 0);
            Assert.That(driver.FindElement(By.Id("message")).Text, Is.EqualTo("It's back!"));

            var textInput = driver.FindElement(By.CssSelector("#input-example input[type='text']"));
            Assert.That(textInput.Enabled, Is.False);

            driver.FindElement(By.CssSelector("#input-example button")).Click();
            wait.Until(d => textInput.Enabled);

            Assert.That(driver.FindElement(By.Id("message")).Text, Is.EqualTo("It's enabled!"));
            textInput.SendKeys("Selenium Dynamic Test");
            Assert.That(textInput.GetAttribute("value"), Is.EqualTo("Selenium Dynamic Test"));
        }

        // 7. File Upload
        [Test]
        public void Test07_FileUpload()
        {
            driver.Navigate().GoToUrl($"{BaseUrl}/upload");

            string fileName = "selenium_test_upload.txt";
            string tempFilePath = Path.Combine(Path.GetTempPath(), fileName);
            File.WriteAllText(tempFilePath, "Тестовий вміст файлу для Selenium WebDriver.");

            try
            {
                var fileInput = driver.FindElement(By.Id("file-upload"));
                fileInput.SendKeys(tempFilePath);

                driver.FindElement(By.Id("file-submit")).Click();

                var header = wait.Until(d => d.FindElement(By.TagName("h3")));
                var uploadedFileName = driver.FindElement(By.Id("uploaded-files")).Text.Trim();

                Assert.That(header.Text, Is.EqualTo("File Uploaded!"));
                Assert.That(uploadedFileName, Is.EqualTo(fileName));
            }
            finally
            {
                if (File.Exists(tempFilePath))
                {
                    File.Delete(tempFilePath);
                }
            }
        }

        // 8. JavaScript Alerts
        [Test]
        public void Test08_JavaScriptAlerts()
        {
            driver.Navigate().GoToUrl($"{BaseUrl}/javascript_alerts");

            driver.FindElement(By.CssSelector("button[onclick='jsAlert()']")).Click();
            IAlert alert = WaitForAlert();
            Assert.That(alert.Text, Is.EqualTo("I am a JS Alert"));
            alert.Accept();
            Assert.That(driver.FindElement(By.Id("result")).Text, Is.EqualTo("You successfully clicked an alert"));

            driver.FindElement(By.CssSelector("button[onclick='jsConfirm()']")).Click();
            IAlert confirm = WaitForAlert();
            Assert.That(confirm.Text, Is.EqualTo("I am a JS Confirm"));
            confirm.Dismiss();
            Assert.That(driver.FindElement(By.Id("result")).Text, Is.EqualTo("You clicked: Cancel"));

            driver.FindElement(By.CssSelector("button[onclick='jsPrompt()']")).Click();
            IAlert prompt = WaitForAlert();
            Assert.That(prompt.Text, Is.EqualTo("I am a JS prompt"));
            prompt.SendKeys("Hello Selenium");
            prompt.Accept();
            Assert.That(driver.FindElement(By.Id("result")).Text, Is.EqualTo("You entered: Hello Selenium"));
        }

        // 9. Multiple Windows
        [Test]
        public void Test09_MultipleWindows()
        {
            driver.Navigate().GoToUrl($"{BaseUrl}/windows");

            string originalWindow = driver.CurrentWindowHandle;
            driver.FindElement(By.LinkText("Click Here")).Click();

            wait.Until(d => d.WindowHandles.Count == 2);

            string newWindow = driver.WindowHandles.First(handle => handle != originalWindow);
            driver.SwitchTo().Window(newWindow);

            Assert.That(driver.Url, Does.EndWith("/windows/new"));
            Assert.That(driver.FindElement(By.TagName("h3")).Text, Is.EqualTo("New Window"));

            driver.Close();
            driver.SwitchTo().Window(originalWindow);
            Assert.That(driver.FindElement(By.TagName("h3")).Text, Is.EqualTo("Opening a new window"));
        }

        // 10. Notification Message
        [Test]
        public void Test10_NotificationMessages()
        {
            driver.Navigate().GoToUrl($"{BaseUrl}/notification_message");

            var link = wait.Until(d => d.FindElement(By.CssSelector(".example a")));
            link.Click();

            var flashBanner = wait.Until(d =>
            {
                var el = d.FindElements(By.Id("flash")).FirstOrDefault();
                return (el != null && el.Displayed) ? el : null;
            })!;

            string messageText = flashBanner.Text;
            bool isExpectedMessage =
                messageText.Contains("Action successful") ||
                messageText.Contains("Action unsuccesful, please try again") ||
                messageText.Contains("Action unsuccessful, please try again");

            Assert.That(isExpectedMessage, Is.True, $"Неочікуваний текст сповіщення: {messageText}");
        }

        [TearDown]
        public void TearDown()
        {
            driver.Quit();
            driver.Dispose();
        }
    }
}