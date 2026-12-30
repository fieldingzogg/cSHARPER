using FlaUI.Core;
using FlaUI.Core.AutomationElements;
using FlaUI.Core.Tools;
using FlaUI.UIA3;
using NUnit.Framework;

namespace SharpDicer.UiTests
{
    // Drives the real dicer window from the outside, the way a user would.
    // TEST-MAP.md lists what to test and what is done.
    [TestFixture]
    public class DicerWindowTests
    {
        private static readonly TimeSpan Timeout = TimeSpan.FromSeconds(5);

        private Application? app;
        private UIA3Automation? automation;
        private Window window = null!;


        // ---------- runs around every test ----------

        // before each test: open a fresh window
        [SetUp]
        public void LaunchApp()
        {
            string exe = Path.Combine(AppContext.BaseDirectory, "SharpDicer.Wpf.exe");

            app = Application.Launch(exe);
            automation = new UIA3Automation();
            window = app.GetMainWindow(automation, Timeout)
                ?? throw new InvalidOperationException("The main window did not open.");
        }


        // after each test, even a failed one: close the window
        [TearDown]
        public void CloseApp()
        {
            app?.Close();
            app?.Dispose();
            automation?.Dispose();
        }


        // ---------- tests: Fielding's go here ----------
        // 1 start
        [Test]
        public void Startup_StatusText_SaysREADY()
        {
           Assert.That(ReadText("StatusText"), Is.EqualTo("READY"));

        }

        [Test]
        public void Startup_ResultText_IsEmpty()
        {
            Assert.That(ReadText("ResultText"), Is.Empty);

        }

        [Test]
        public void Startup_SheetList_IsEmpty()
        {
            Assert.That(SheetCount(), Is.EqualTo(0));
        }
        // 1 done 

        // 2-6

        [Test] 
        public void Dice_ResultText_Should_Be_NORMAL()
        {
            Dice("1", "2");
            WaitForText("ResultText", "> RESULT: 0.5 (NORMAL)");
        }

        [Test]
        public void Dice_ResultText_Should_Be_ZERO()
        {
            Dice("0", "5");
            WaitForText("ResultText", "> RESULT: 0 (ZERO)");
        }   

        [Test]
        public void Dice_ResultText_Should_Be_INFINITY()
        {
            Dice("1", "0");
            WaitForText("ResultText", "> RESULT: ∞ (INFINITY)");
        }

        [Test]
        public void Dice_ResultText_Should_Be_NAN()
        {
            Dice("0", "0");
            WaitForText("ResultText", "> RESULT: NaN (NAN)");
        }
        
        [Test]
        public void Dice_ResultText_Should_Be_SUBNORMAL()
        {
            Dice("5e-324", "1");
            WaitForText("ResultText", "> RESULT: 5E-324 (SUBNORMAL)");
        }








        // ---------- helpers: DO something ----------

        // fills in both boxes and presses DICE
        private void Dice(string numerator, string denominator)
        {
            Find("NumeratorInput").AsTextBox().Text = numerator;
            Find("DenominatorInput").AsTextBox().Text = denominator;
            Find("DiceButton").AsButton().Invoke();
        }


        // waits until the text is right, and fails the test if it never is
        private void WaitForText(string automationId, string expected)
        {
            Retry.WhileFalse(() => ReadText(automationId) == expected, Timeout);
            Assert.That(ReadText(automationId), Is.EqualTo(expected));
        }


        // ---------- helpers: READ something ----------

        // finds a control by AutomationId, and names the missing ID if it isn't there
        private AutomationElement Find(string automationId)
        {
            return window.FindFirstDescendant(automationId)
                ?? throw new InvalidOperationException($"No control with AutomationId '{automationId}'.");
        }


        private string ReadText(string automationId) => Find(automationId).AsLabel().Text;

        private int SheetCount() => Find("SheetList").AsListBox().Items.Length;

        // the whole report in one sheet row; the first row is 0
        private string ReadRow(int index) => Find("SheetList").AsListBox().Items[index].Text;
    }
}
