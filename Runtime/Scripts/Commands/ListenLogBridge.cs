using System;
using System.Collections.Generic;
using UnityEngine;

namespace VoyageForge.Terminal.Commands
{
    /// <summary>
    /// listen 的日志桥接（静态、无命令依赖）：
    /// 负责 Unity 日志 → Console 的订阅/取消、启动窗口缓存、PlayerPrefs 持久化。
    /// </summary>
    public static class ListenLogBridge
    {
        /// <summary>PlayerPrefs 键：日志监听是否开启（用于跨会话恢复）。</summary>
        private const string ListenLogsPrefKey = "VoyageForge.Terminal.ListenLogs";

        /// <summary>PlayerPrefs 键：是否在控制台初始化时自动开启监听。</summary>
        private const string AutoStartListeningPrefKey = "VoyageForge.Terminal.AutoStartListening";

        /// <summary>启动窗口最多缓存的日志条数，与控制台默认缓冲上限一致。</summary>
        private const int MaxPendingLogs = 300;

        /// <summary>控制台尚未初始化时暂存的日志，初始化后一次性回放。</summary>
        private static readonly List<ConsoleLogEntry> PendingLogs = new List<ConsoleLogEntry>();

        /// <summary>当前是否已订阅 Unity 日志并向控制台转发。</summary>
        private static bool _listening;

        /// <summary>读取/写入自启动开关；true 表示下次控制台初始化时自动开始监听。</summary>
        private static bool AutoStartListening
        {
            get => PlayerPrefs.GetInt(AutoStartListeningPrefKey, 0) == 1;
            set => PlayerPrefs.SetInt(AutoStartListeningPrefKey, value ? 1 : 0);
        }

        /// <summary>处理 listen on|off（空 = 查看状态）。</summary>
        public static bool HandleMode(string mode)
        {
            if (string.IsNullOrEmpty(mode))
            {
                Console.WriteDirect(
                    $"[Console] 日志监听：{(_listening ? "开启" : "关闭")}，自启动：{(AutoStartListening ? "开启" : "关闭")}");
                return true;
            }

            switch (mode.ToLowerInvariant())
            {
                case "on":
                    SetListening(true, true);
                    Console.WriteDirect("[Console] 日志监听已开启。");
                    break;
                case "off":
                    SetListening(false, true);
                    PendingLogs.Clear();
                    Console.WriteDirect("[Console] 日志监听已关闭。");
                    break;
                default:
                    Console.WriteDirect($"[Console] 未知参数：{mode}。用法：listen on/off", LogType.Warning);
                    break;
            }

            return true;
        }

        /// <summary>处理 listen autostart on|off（空 = 查看状态）。</summary>
        public static bool HandleAutoStart(string value)
        {
            if (string.IsNullOrEmpty(value))
            {
                Console.WriteDirect($"[Console] 自启动：{(AutoStartListening ? "开启" : "关闭")}");
                return true;
            }

            switch (value.ToLowerInvariant())
            {
                case "on":
                    AutoStartListening = true;
                    Console.WriteDirect("[Console] 自启动监听已开启（下次初始化时自动开始监听）。");
                    break;
                case "off":
                    AutoStartListening = false;
                    Console.WriteDirect("[Console] 自启动监听已关闭（下次初始化时不再自动监听）。");
                    break;
                default:
                    Console.WriteDirect($"[Console] 未知参数：{value}。用法：listen autostart on/off", LogType.Warning);
                    break;
            }

            return true;
        }

        /// <summary>控制台初始化时：把启动窗口缓存填入控制台并切到实时转发。</summary>
        public static void FlushPending()
        {
            if (Console.HasInstance)
            {
                for (int i = 0; i < PendingLogs.Count; i++)
                {
                    Console.Instance.WriteLogEntry(PendingLogs[i]);
                }
            }

            PendingLogs.Clear();
            Application.logMessageReceived -= CacheLog;

            if (AutoStartListening && !_listening)
            {
                SetListening(true, false);
            }
        }

        /// <summary>取消订阅、清空缓存（控制台销毁时调用）。</summary>
        public static void Shutdown()
        {
            Application.logMessageReceived -= CacheLog;
            Application.logMessageReceived -= HandleUnityLog;
            _listening = false;
            PendingLogs.Clear();
        }

        /// <summary>
        /// 场景加载前尽早订阅：如果开启了自启动，就从启动窗口开始缓存日志，
        /// 等控制台真正创建后再回放，避免丢失启动阶段的错误。
        /// </summary>
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void EarlyInit()
        {
            PendingLogs.Clear();
            if (AutoStartListening)
            {
                Application.logMessageReceived += CacheLog;
            }
        }

        /// <summary>
        /// 切换实时转发：按需订阅/取消 Unity 日志，并可选地持久化开关状态。
        /// 往返调用是幂等的，重复设置同一状态不会重复订阅。
        /// </summary>
        /// <param name="listen">是否开始转发。</param>
        /// <param name="persist">是否写入 PlayerPrefs。</param>
        private static void SetListening(bool listen, bool persist)
        {
            if (persist)
            {
                PlayerPrefs.SetInt(ListenLogsPrefKey, listen ? 1 : 0);
            }

            if (_listening == listen)
            {
                return;
            }

            _listening = listen;

            if (listen)
            {
                Application.logMessageReceived += HandleUnityLog;
            }
            else
            {
                Application.logMessageReceived -= HandleUnityLog;
            }
        }

        /// <summary>控制台未初始化时缓存日志，超过上限丢弃最早的一条。</summary>
        private static void CacheLog(string condition, string stackTrace, LogType type)
        {
            PendingLogs.Add(new ConsoleLogEntry(condition, stackTrace, type, DateTime.Now.ToString("HH:mm:ss.fff")));
            if (PendingLogs.Count > MaxPendingLogs)
            {
                PendingLogs.RemoveAt(0);
            }
        }

        /// <summary>控制台已初始化时把 Unity 日志直接写入控制台面板。</summary>
        private static void HandleUnityLog(string condition, string stackTrace, LogType type)
        {
            if (Console.HasInstance)
            {
                Console.Instance.WriteLogEntry(condition, stackTrace, type);
            }
        }
    }
}