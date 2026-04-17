namespace Proxy_ONOFF.Models
{
    /// <summary>
    /// プロキシ設定を表すモデルクラス
    /// </summary>
    public class ProxySettings
    {
        /// <summary>
        /// プロキシアドレス
        /// </summary>
        public string Address { get; set; } = string.Empty;

        /// <summary>
        /// プロキシポート番号
        /// </summary>
        public int Port { get; set; } = 8080;

        /// <summary>
        /// プロキシが有効かどうか
        /// </summary>
        public bool IsEnabled { get; set; } = false;

        /// <summary>
        /// プロキシの完全なURL形式を取得
        /// </summary>
        public string GetProxyUrl()
        {
            if (string.IsNullOrWhiteSpace(Address))
                return string.Empty;

            return $"{Address}:{Port}";
        }

        /// <summary>
        /// 設定が有効かどうかを検証
        /// </summary>
        public bool IsValid()
        {
            if (!IsEnabled)
                return true;

            return !string.IsNullOrWhiteSpace(Address) && Port > 0 && Port <= 65535;
        }
    }
}
