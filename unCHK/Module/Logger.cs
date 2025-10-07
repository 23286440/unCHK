using Microsoft.VisualBasic.Logging;
using System;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using static unCHK.Module.Logger;

namespace unCHK.Module
{
    internal class Logger
    {
        private readonly RichTextBox _logBox;
        private readonly ConcurrentQueue<string> _logQueue_Info = new();
        private readonly ConcurrentQueue<string> _logQueue_Waring = new();
        private readonly ConcurrentQueue<string> _logQueue_Error = new();
        private bool _isFlushing;

        public Logger(RichTextBox richTextBox)
        {
            _logBox = richTextBox;
            Trace.Listeners.Add(new TextWriterTraceListener("app.log"));
            Trace.AutoFlush = true;
            Trace.WriteLine("================ app start ==================");
            Trace.WriteLine(DateTime.Now.ToString());
        }

        private static string GetPrefix(Level level) => level switch
        {
            Level.Info => "[INFO]",
            Level.Warning => "[WARNING]",
            Level.Error => "[ERROR]",
            _ => "[INFO]"
        };

        private static Color GetColor(Level level) => level switch
        {
            Level.Info => Color.Black,
            Level.Warning => Color.Orange,
            Level.Error => Color.Red,
            _ => Color.Black
        };

        public void WriteLine(string message, Level level = Level.Info)
        {
            string log = $"[{DateTime.Now:HH:mm:ss}] {GetPrefix(level)} {message}";

            switch (level)
            {
                case Level.Info:
                    _logQueue_Info.Enqueue(log);
                    break;
                case Level.Warning:
                    _logQueue_Waring.Enqueue(log);
                    break;
                case Level.Error:
                    _logQueue_Error.Enqueue(log);
                    break;
                default:
                    _logQueue_Info.Enqueue(log);
                    break;
            }
        }

        public void FlushLogBuffer()
        {
            if (_isFlushing)
                return;

            _isFlushing = true;
            try
            {
                ProcessAndAppendLogs(_logQueue_Info, Level.Info);
                ProcessAndAppendLogs(_logQueue_Waring, Level.Warning);
                ProcessAndAppendLogs(_logQueue_Error, Level.Error);
            }
            finally
            {
                _isFlushing = false;
            }
        }

        private void ProcessAndAppendLogs(ConcurrentQueue<string> queue, Level level)
        {
            var sb = new StringBuilder();
            while (queue.TryDequeue(out var logEntry))
            {
                sb.AppendLine(logEntry);
            }
            if (sb.Length > 0)
            {
                Trace.WriteLine(sb);

                _logBox.SelectionColor = GetColor(level);
                _logBox.AppendText(sb.ToString());
                _logBox.SelectionColor = Color.Black;
                _logBox.SelectionStart = _logBox.Text.Length;
                _logBox.ScrollToCaret();
            }
        }

        public enum Level
        {
            Info,
            Warning,
            Error
        }
    }
}