using FlaUI.Core;
using FlaUI.Core.AutomationElements;
using FlaUI.Core.Tools;
using FlaUI.UIA3;
using NUnit.Framework;

namespace OhmsLaw.UiTests
{
    // Drives the real window from the outside, the way a user would.
    // Every test does the same four things: launch, find, act, check.
    [TestFixture]
    public class OhmsLawWindowTests
    {
        private static readonly TimeSpan Timeout = TimeSpan.FromSeconds(5);

        private Application? app;
        private UIA3Automation? automation;
        private Window window = null!;


        // runs before every test, so each one starts with a fresh window
        [SetUp]
        public void LaunchApp()
        {
            string exe = Path.Combine(AppContext.BaseDirectory, "OhmsLaw.Wpf.exe");

            app = Application.Launch(exe);
            automation = new UIA3Automation();
            window = app.GetMainWindow(automation, Timeout)
                ?? throw new InvalidOperationException("The main window did not open.");
        }


        // runs after every test, even a failed one, so no windows are left behind
        [TearDown]
        public void CloseApp()
        {
            app?.Close();
            app?.Dispose();
            automation?.Dispose();
        }


        [Test]
        public void SolvingForVoltage_ShowsResultAndAddsToSheet()
        {
            Solve("2", "3");

            WaitForText("StatusText", "OK");
            Assert.That(ReadText("ResultText"), Is.EqualTo("> RESULT: V = 6 V"));
            Assert.That(SheetCount(), Is.EqualTo(1));
        }


        [Test]
        public void NegativeResistance_ClearsOldResultAndSkipsSheet()
        {
            // Set UP: a good calculation (the app starts on VOLTAGE)
            Solve("2", "4");
            WaitForText("StatusText", "OK");
            Assert.That(ReadText("ResultText"), Is.EqualTo("> RESULT: V = 8 V");

            // DO: now bad entry
            Solve("2", "-4");
            WaitForText("StatusText", "ERR: R CANNOT BE NEGATIVE");

            // CHECK : old result shoudl be gone, and sheet should have 1 row
            Assert.That(ReadText)("ResultText"), Is.Empty);
            Assert.That(SheetCount(), Is.EqualTo(1)); 
        }

        [Test]
        public void SwitchingToCurrent_ClearsBoxesAndKeepsSheet()
        {
            Solve("2", "3");
            WaitForText("StatusText", "OK");

            Find("CurrentRadio").AsRadioButton().IsChecked = true;

            WaitForText("StatusText", "READY");
            Assert.That(ReadText("FirstLabel"), Is.EqualTo("> VOLTAGE V (VOLTS):"));
            Assert.That(Find("FirstInput").AsTextBox().Text, Is.Empty);
            Assert.That(Find("SecondInput").AsTextBox().Text, Is.Empty);
            Assert.That(SheetCount(), Is.EqualTo(1));
        }

        [Test]
        public void ZeroResistance_ShowsErrorAndSkipsSheet()
        {
            Find("CurrentRadio").AsRadioButton().IsChecked = true;
            WaitForText("FirstLabel", "> VOLTAGE V (VOLTS):");
            
            Solve("12", "4");
            WaitForText("StatusText", "ERR: R CANNOT BE 0 WHEN SOLVING FOR I");
            Assert.That(ReadText("ResultText"), Is.Empty);
            Assert.That(SheetCount(), Is.EqualTo(0));
        }
        // fills in both boxes and presses SOLVE
        private void Solve(string first, string second)
        {
            Find("FirstInput").AsTextBox().Text = first;
            Find("SecondInput").AsTextBox().Text = second;
            Find("SolveButton").AsButton().Invoke();
        }


        // finds a control by AutomationId, and names the missing ID if it isn't there
        private AutomationElement Find(string automationId)
        {
            return window.FindFirstDescendant(automationId)
                ?? throw new InvalidOperationException($"No control with AutomationId '{automationId}'.");
        }


        private string ReadText(string automationId) => Find(automationId).AsLabel().Text;

        private int SheetCount() => Find("SheetList").AsListBox().Items.Length;


        // The app needs a moment to react to a click. This checks again and again until
        // the text is right or time runs out, which is faster and safer than a fixed Sleep.
        private void WaitForText(string automationId, string expected)
        {
            Retry.WhileFalse(() => ReadText(automationId) == expected, Timeout);
            Assert.That(ReadText(automationId), Is.EqualTo(expected));
        }
    }
}
