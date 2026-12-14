using System;

namespace RevitMCP.Contracts
{
    public interface IRevitMcpRuntime
    {
        void Initialize(object uiApplication);
        void StartService();
        void StopService();
        void Shutdown();

        /// <summary>
        /// 由 Loader 注入的 reload callback，讓 CoreRuntime 在收到 reload_core 命令時可回呼 Loader 執行重載。
        /// </summary>
        void SetReloadCallback(Action reloadCallback);

        bool IsRunning { get; }
        bool IsConnected { get; }

        /// <summary>目前持有連線鎖的客戶端名稱；未鎖定時回傳 null。</summary>
        string LockedClientName { get; }

        /// <summary>釋放目前的連線鎖（切換/釋放連線按鈕、內建 AI 助手）。回傳是否真的釋放，以及原客戶端名稱。</summary>
        bool SwitchConnection(out string previousClientName);
    }
}
