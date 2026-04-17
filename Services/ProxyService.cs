using Proxy_ONOFF.Models;
using Proxy_ONOFF.Utilities;

namespace Proxy_ONOFF.Services
{
    /// <summary>
    /// プロキシ設定の管理を行うサービスクラス
    /// </summary>
    public class ProxyService
    {
        /// <summary>
        /// 現在のプロキシ設定
        /// </summary>
        private ProxySettings _currentSettings;

        public ProxyService()
        {
            _currentSettings = new ProxySettings();
            LoadCurrentSettings();
        }

        /// <summary>
        /// Windowsから現在のプロキシ設定を読み込む
        /// </summary>
        public void LoadCurrentSettings()
        {
            try
            {
                var (enabled, server) = RegistryHelper.GetProxySetting();
                _currentSettings.IsEnabled = enabled;

                // サーバー文字列からアドレスとポートを解析
                if (!string.IsNullOrEmpty(server))
                {
                    var parts = server.Split(':');
                    _currentSettings.Address = parts[0];

                    if (parts.Length > 1 && int.TryParse(parts[1], out int port))
                    {
                        _currentSettings.Port = port;
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"プロキシ設定の読み込みに失敗しました: {ex.Message}");
            }
        }

        /// <summary>
        /// 現在のプロキシ設定を取得
        /// </summary>
        public ProxySettings GetCurrentSettings() => _currentSettings;

        /// <summary>
        /// プロキシ設定を更新（アドレス、ポート番号）
        /// </summary>
        public void UpdateProxySettings(string address, int port)
        {
            _currentSettings.Address = address;
            _currentSettings.Port = port;
        }

        /// <summary>
        /// プロキシ設定を適用（即座にWindowsレジストリに反映）
        /// </summary>
        public void ApplySettings()
        {
            if (!_currentSettings.IsValid())
                throw new InvalidOperationException("プロキシ設定が無効です");

            try
            {
                if (_currentSettings.IsEnabled)
                {
                    string proxyUrl = _currentSettings.GetProxyUrl();
                    RegistryHelper.EnableProxy(proxyUrl);
                }
                else
                {
                    RegistryHelper.DisableProxy();
                }
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"設定の適用に失敗しました: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// プロキシを有効にする（即座に適用）
        /// </summary>
        public void EnableProxy()
        {
            try
            {
                if (!_currentSettings.IsValid())
                    throw new InvalidOperationException("プロキシアドレスとポート番号を設定してください");

                _currentSettings.IsEnabled = true;
                string proxyUrl = _currentSettings.GetProxyUrl();
                RegistryHelper.EnableProxy(proxyUrl);
            }
            catch (Exception ex)
            {
                _currentSettings.IsEnabled = false;
                throw new InvalidOperationException($"プロキシの有効化に失敗しました: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// プロキシを無効にする（即座に適用）
        /// </summary>
        public void DisableProxy()
        {
            try
            {
                _currentSettings.IsEnabled = false;
                RegistryHelper.DisableProxy();
            }
            catch (Exception ex)
            {
                _currentSettings.IsEnabled = true;
                throw new InvalidOperationException($"プロキシの無効化に失敗しました: {ex.Message}", ex);
            }
        }
    }
}
