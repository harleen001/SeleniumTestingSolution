using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using System;
[assembly: Parallelizable(scope: ParallelScope.Fixtures)]

namespace CloudQATests
{

    [TestFixture]
    public class AutomationPracticeTests
    {
        private IWebDriver driver;
        private const string BaseUrl = "https://app.cloudqa.io/home/AutomationPracticeForm";

        [SetUp]
        public void Setup()
        {
            driver = new ChromeDriver();
            driver.Manage().Window.Maximize();
          
            driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(10);
            
            driver.Navigate().GoToUrl(BaseUrl);
        }

        // Test 1:
        [Test]
        public void TestFirstNameField_CanEnterAndRetrieveText()
        {
            By firstNameLocator = By.XPath("//label[contains(text(), ' First Name')]/following-sibling::input");
            
            string testName = "TestUser";

            try
            {
                IWebElement firstNameField = driver.FindElement(firstNameLocator);
                firstNameField.SendKeys(testName);
                
                Assert.AreEqual(testName, firstNameField.GetAttribute("value"), 
                    "The text entered in the First Name field does not match the retrieved value.");
            }
            catch (NoSuchElementException e)
            {
                Assert.Fail($"Test failed because the element could not be found using XPath: {firstNameLocator.Criteria}. Error: {e.Message}"); 
            }
        }

        // Test 2:
        [Test]
        public void TestGenderSelection_SelectsMale()
        {
            By maleRadioLocator = By.XPath("//label[contains(text(), 'Male')]/input[@type='radio']");

            try
            {
                IWebElement maleRadioButton = driver.FindElement(maleRadioLocator);
                
                maleRadioButton.Click();

                Assert.IsTrue(maleRadioButton.Selected, "The 'Male' radio button was clicked but is not reported as selected."); 
            }
            catch (NoSuchElementException e)
            {
                Assert.Fail($"Test failed because the element could not be found using XPath: {maleRadioLocator.Criteria}. Error: {e.Message}"); 
            }
        }

        // Test 3:
        [Test]
        public void TestCountryDropdown_CanSelectIndia()
        {
            By countryDropdownLocator = By.XPath("//select[@name='country' or @id='country']"); 
            string expectedCountry = "India";

            try
            {
                IWebElement countryDropdownElement = driver.FindElement(countryDropdownLocator);
                
           
                SelectElement select = new SelectElement(countryDropdownElement);
              
                select.SelectByText(expectedCountry);

                Assert.AreEqual(expectedCountry, select.SelectedOption.Text,
                    $"The selected country in the dropdown is not '{expectedCountry}'.");
            }
            catch (NoSuchElementException e)
            {
                Assert.Fail($"Test failed because the dropdown element could not be found using XPath: {countryDropdownLocator.Criteria}. Error: {e.Message}"); 
            }
            catch (Exception e) when (e.Message.Contains("Cannot locate option with text"))
            {
                 Assert.Fail($"Test failed: The option '{expectedCountry}' could not be found in the dropdown."); 
            }
        }
        [TearDown]
        public void Teardown()
        {
            if (driver != null)
            {
                driver.Quit();
                driver.Dispose();
            }
        }
    }
}