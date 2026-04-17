using Microsoft.Win32;

namespace Proxy_ONOFF.Utilities
{
    /// <summary>
    /// Windowsレジストリのプロキシ設定を操作するユーティリティクラス
    /// </summary>
    public static class RegistryHelper
    {
        /// <summary>
        /// インターネット設定のレジストリキーパス
        /// </summary>
        private const string InternetSettingsPath = @"Software\Microsoft\Windows\CurrentVersion\Internet Settings";

        /// <summary>
        /// プロキシ設定の値キー
        /// </summary>
        private const string ProxyServerKey = "ProxyServer";

        /// <summary>
        /// プロキシ有効フラグキー
        /// </summary>
        private const string ProxyEnableKey = "ProxyEnable";

        /// <summary>
        /// プロキシのバイパスリストキー
        /// </summary>
        private const string ProxyOverrideKey = "ProxyOverride";

        /// <summary>
        /// プロキシを有効にする
        /// </summary>
        public static void EnableProxy(string proxyServer)
        {
            try
            {
                using (RegistryKey key = Registry.CurrentUser.OpenSubKey(InternetSettingsPath, true))
                {
                    if (key == null)
                        throw new InvalidOperationException("レジストリキーを開けません");

                    key.SetValue(ProxyServerKey, proxyServer, RegistryValueKind.String);
                    key.SetValue(ProxyEnableKey, 1, RegistryValueKind.DWord);
                }

                // WinINet設定の更新を通知
                InternetSetOption(IntPtr.Zero, 39, IntPtr.Zero, 0); // INTERNET_OPTION_SETTINGS_CHANGED
                InternetSetOption(IntPtr.Zero, 37, IntPtr.Zero, 0); // INTERNET_OPTION_REFRESH
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"プロキシの有効化に失敗しました: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// プロキシを無効にする
        /// </summary>
        public static void DisableProxy()
        {
            try
            {
                using (RegistryKey key = Registry.CurrentUser.OpenSubKey(InternetSettingsPath, true))
                {
                    if (key == null)
                        throw new InvalidOperationException("レジストリキーを開けません");

                    key.SetValue(ProxyEnableKey, 0, RegistryValueKind.DWord);
                }

                // WinINet設定の更新を通知
                InternetSetOption(IntPtr.Zero, 39, IntPtr.Zero, 0);
                InternetSetOption(IntPtr.Zero, 37, IntPtr.Zero, 0);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"プロキシの無効化に失敗しました: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// 現在のプロキシ設定を取得
        /// </summary>
        public static (bool enabled, string server) GetProxySetting()
        {
            try
            {
                using (RegistryKey key = Registry.CurrentUser.OpenSubKey(InternetSettingsPath))
                {
                    if (key == null)
                        return (false, string.Empty);

                    int proxyEnable = Convert.ToInt32(key.GetValue(ProxyEnableKey, 0));
                    string proxyServer = key.GetValue(ProxyServerKey, string.Empty)?.ToString() ?? string.Empty;

                    return (proxyEnable == 1, proxyServer);
                }
            }
            catch
            {
                return (false, string.Empty);
            }
        }

        /// <summary>
        /// WinINet設定を変更するためのAPI呼び出し
        /// </summary>
        [System.Runtime.InteropServices.DllImport("wininet.dll", SetLastError = true)]
        private static extern bool InternetSetOption(IntPtr hInternet, int dwOption, IntPtr lpBuffer, int dwBufferLength);
    }
}
