using Proxy_ONOFF.Services;

namespace Proxy_ONOFF
{
    public partial class Form1 : Form
    {
        private readonly ProxyService _proxyService;

        public Form1()
        {
            InitializeComponent();
            _proxyService = new ProxyService();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // フォーム読み込み時に現在の設定を画面に表示
            LoadProxySettingsToUI();

            // 適用ボタンのクリックイベントを登録
            Proxy_Settings_Apply.Click += Proxy_Settings_Apply_Click;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Proxy_ON ボタン クリック
            try
            {
                _proxyService.EnableProxy();
                MessageBox.Show("プロキシを有効にしました", "成功", MessageBoxButtons.OK, MessageBoxIcon.Information);
                UpdateProxyButtonsVisualState();
                LoadProxySettingsToUI();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"エラー: {ex.Message}", "プロキシ有効化失敗", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Proxy_OFF_Click(object sender, EventArgs e)
        {
            // Proxy_OFF ボタン クリック
            try
            {
                _proxyService.DisableProxy();
                MessageBox.Show("プロキシを無効にしました", "成功", MessageBoxButtons.OK, MessageBoxIcon.Information);
                UpdateProxyButtonsVisualState();
                LoadProxySettingsToUI();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"エラー: {ex.Message}", "プロキシ無効化失敗", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Proxy_Settings_Apply_Click(object sender, EventArgs e)
        {
            // プロキシ設定適用 ボタン クリック
            try
            {
                // UIから設定を取得
                if (!int.TryParse(Proxy_Port.Text, out int port))
                {
                    MessageBox.Show("ポート番号は数値で入力してください", "入力エラー", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (port < 1 || port > 65535)
                {
                    MessageBox.Show("ポート番号は1～65535の範囲で入力してください", "入力エラー", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string address = Proxy_Address.Text.Trim();
                if (string.IsNullOrEmpty(address))
                {
                    MessageBox.Show("プロキシアドレスを入力してください", "入力エラー", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // サービスの設定を更新
                _proxyService.UpdateProxySettings(address, port);
                _proxyService.ApplySettings();

                MessageBox.Show("プロキシ設定を適用しました", "成功", MessageBoxButtons.OK, MessageBoxIcon.Information);
                UpdateProxyButtonsVisualState();
                LoadProxySettingsToUI();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"エラー: {ex.Message}", "設定適用失敗", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// ON/OFFボタンの視覚的状態を更新
        /// </summary>
        private void UpdateProxyButtonsVisualState()
        {
            var settings = _proxyService.GetCurrentSettings();

            if (settings.IsEnabled)
            {
                // プロキシON時：ONボタンを明るく（光らせる）、OFFボタンを暗くする
                Proxy_ON.BackColor = Color.FromArgb(0, 200, 0);  // 明るい緑
                Proxy_ON.ForeColor = Color.White;
                Proxy_ON.Font = new Font("Yu Gothic UI", 30F, FontStyle.Bold);

                Proxy_OFF.BackColor = Color.LightGray;
                Proxy_OFF.ForeColor = Color.Black;
                Proxy_OFF.Font = new Font("Yu Gothic UI", 30F);
            }
            else
            {
                // プロキシOFF時：OFFボタンを明るく（光らせる）、ONボタンを暗くする
                Proxy_ON.BackColor = Color.LightGray;
                Proxy_ON.ForeColor = Color.Black;
                Proxy_ON.Font = new Font("Yu Gothic UI", 30F);

                Proxy_OFF.BackColor = Color.FromArgb(0, 100, 200);  // 明るい青
                Proxy_OFF.ForeColor = Color.White;
                Proxy_OFF.Font = new Font("Yu Gothic UI", 30F, FontStyle.Bold);
            }

            // ラベルに状態を表示
            Proxy_Settings.Text = settings.IsEnabled ? "✓ ON" : "✗ OFF";
            Proxy_Settings.BackColor = settings.IsEnabled ? Color.FromArgb(200, 255, 200) : Color.FromArgb(255, 200, 200);
            Proxy_Settings.ForeColor = Color.Black;
        }

        /// <summary>
        /// Windowsの現在のプロキシ設定をUIに表示
        /// </summary>
        private void LoadProxySettingsToUI()
        {
            _proxyService.LoadCurrentSettings();
            var settings = _proxyService.GetCurrentSettings();

            Proxy_Address.Text = settings.Address;
            Proxy_Port.Text = settings.Port.ToString();

            // ボタンの視覚的状態を更新
            UpdateProxyButtonsVisualState();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            // ラベルクリック（使用予定なし）
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            // テキスト変更イベント（リアルタイム入力処理が必要な場合はここに追加）
        }
    }
}
