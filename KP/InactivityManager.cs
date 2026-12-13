using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KP
{
    public class InactivityManager : IMessageFilter
    {
        private static InactivityManager _instance;
        private readonly Timer _inactivityTimer;
        private int _timeoutSeconds = 30;
        private bool _isRunning = false;

        private const int WM_MOUSEMOVE = 0x0200;
        private const int WM_LBUTTONDOWN = 0x0201;
        private const int WM_RBUTTONDOWN = 0x0204;
        private const int WM_MBUTTONDOWN = 0x0207;
        private const int WM_MOUSEWHEEL = 0x020A;
        private const int WM_KEYDOWN = 0x0100;
        private const int WM_SYSKEYDOWN = 0x0104;

        public static event Action OnUserInactive;

        private InactivityManager()
        {
            _inactivityTimer = new Timer();
            LoadTimeoutFromConfig();
            _inactivityTimer.Tick += InactivityTimer_Tick;
        }

        public static InactivityManager Instance
        {
            get
            {
                if (_instance == null)
                    _instance = new InactivityManager();
                return _instance;
            }
        }

        public int TimeoutSeconds
        {
            get => _timeoutSeconds;
            set
            {
                _timeoutSeconds = value < 5 ? 5 : value;
                _inactivityTimer.Interval = _timeoutSeconds * 1000;
                if (_isRunning)
                {
                    ResetTimer();
                }
            }
        }

        public void LoadTimeoutFromConfig()
        {
            string raw = ConfigurationManager.AppSettings["InactivityTimeoutSeconds"];
            if (int.TryParse(raw, out int sec) && sec >= 5)
            {
                TimeoutSeconds = sec;
            }
            else
            {
                TimeoutSeconds = 30;
            }
        }

        public void Start()
        {
            if (_isRunning) return;
            LoadTimeoutFromConfig();
            _isRunning = true;
            Application.AddMessageFilter(this);
            _inactivityTimer.Interval = _timeoutSeconds * 1000;
            _inactivityTimer.Start();
        }

        public void Stop()
        {
            if (!_isRunning) return;
            _isRunning = false;
            _inactivityTimer.Stop();
            Application.RemoveMessageFilter(this);
        }

        public void ResetTimer()
        {
            if (!_isRunning) return;
            _inactivityTimer.Stop();
            _inactivityTimer.Start();
        }

        private void InactivityTimer_Tick(object sender, EventArgs e)
        {
            Stop();
            OnUserInactive?.Invoke();
        }

        public bool PreFilterMessage(ref Message m)
        {
            if (m.Msg == WM_MOUSEMOVE || m.Msg == WM_LBUTTONDOWN ||
                m.Msg == WM_RBUTTONDOWN || m.Msg == WM_MBUTTONDOWN ||
                m.Msg == WM_MOUSEWHEEL || m.Msg == WM_KEYDOWN || m.Msg == WM_SYSKEYDOWN)
            {
                ResetTimer();
            }
            return false;
        }
    }
}
