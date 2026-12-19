using System;
using System.Collections.Generic;
using System.Text;

namespace AstrumApp.Shell
{
    public partial class MainWindow
    {
        //TODO : убрать после рефакторинга
        public void UnlockInteraction() {}

        public void ShowBlackoutMask() { }
        public void HideBlackoutMask() { }

        public void OpenPuzzle() { }
        public void OpenStarfall() { }
        public void OpenSettings() { }
        public void ClosePuzzle() { }
        public void CloseStarfall() { }
        public void CloseSettings() { }
        public void CloseAuth() { }
        public void NavigateToWelcome() { }
        public void NavigateToMain(bool b = true) { }
        public void NavigateToAuth(Apps.Authentication.NavigationPage p, string s = "") { }

        public void LockSession() { }

        public void LockInteraction() { }
        public void CloseWelcomeView() { }
        public void CloseStartupView() { }
    }
}
