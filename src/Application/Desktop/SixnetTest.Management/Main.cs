// "Company © 2025. All rights reserved."

using System.ComponentModel;
using System.Security.Cryptography;
using Sixnet.Development.Data;
using Sixnet.Development.Data.Database;
using Sixnet.Development.Entity;
using Sixnet.Development.Queryable;
using SixnetTest.Management.Configuration;
using SixnetTest.Management.Utils;

namespace SixnetTest.Management
{
    public partial class Main : Form
    {
        SixnetDataSourceSetting dataSourceSetting;
        Version targetVersion;
        SixnetDatabaseServer databaseServer;
        BackgroundWorker bgWorker;
        bool isWorking = false;
        string licenseKey = "snt_app_lcs_ice$";
        string licensePublicKey = "MIIBIjANBgkqhkiG9w0BAQEFAAOCAQ8AMIIBCgKCAQEAqLLb7h+gTyZ0YTlZ9zI17GGRoFdzVcRIa7y51dSvS6X2V7oIMZmzSiUquJD6sT0PhqGeoQpzNNHkBJundKbM02q6FIULXTo69vWiQ8qXYHl7IuKzi7mvkUr4CW3hWEklDx+gd6HFwWBqyEJYX8n80uF5r+Pfo93zndzjLGYFArXkKqLvB2t7lJoj6g/C/JCMGWlarjQz6xxLjEoF6r5dz7vU++m9AiaF3a28X5Z9imLpLxpXX18SjSlRVeO99ISFgKcPB/PXrwwXGM3IEwAFipo8kLCrx1bvnxkbwoC74GWSjdEV3Iet4tIaUZHdcCi3+P3BFM/I2tz7qF1jlYD+TwIDAQAB";

        public Main()
        {
            InitializeComponent();
            dgv_records.AutoGenerateColumns = false;
            dgv_history_records.AutoGenerateColumns = false;
            MessageReporter.SendMessageAction = ReportMessage;
            isWorking = true;
            bgWorker = new BackgroundWorker
            {
                WorkerReportsProgress = true
            };
            bgWorker.ProgressChanged += BgWorkerProgressChanged;
            bgWorker.DoWork += BgWorkerDoWork;
            bgWorker.RunWorkerAsync();
            LoadDataSources();
            LoadVersions();
            LoadLicense();
        }

        #region Loading

        void ShowLoading(string message = "")
        {
            MessageReporter.ReportAction(obj =>
            {
                spc_main.Panel1.Enabled = false;
            });
        }

        void HideLoading()
        {
            MessageReporter.ReportAction(obj =>
            {
                spc_main.Panel1.Enabled = true;
            });
        }

        #endregion

        #region 消息通知

        private void BgWorkerDoWork(object sender, DoWorkEventArgs e)
        {
            while (isWorking)
            {
            }
        }

        void BgWorkerProgressChanged(object sender, ProgressChangedEventArgs e)
        {
            var info = e.UserState as ReportingMessage;
            if (!string.IsNullOrWhiteSpace(info?.Message))
            {
                var originalForeColor = rtxtbox_message.ForeColor;
                var newForceColor = originalForeColor;
                switch (info.Type)
                {
                    case ReportingMessageType.Success:
                        newForceColor = Color.Green;
                        break;
                    case ReportingMessageType.Warning:
                        newForceColor = Color.Orange;
                        break;
                    case ReportingMessageType.Error:
                        newForceColor = Color.Red;
                        break;
                    default:
                        newForceColor = originalForeColor;
                        break;
                }
                rtxtbox_message.SelectionStart = rtxtbox_message.TextLength;
                rtxtbox_message.SelectionLength = 0;
                rtxtbox_message.SelectionColor = newForceColor;
                rtxtbox_message.AppendText($"[{DateTimeOffset.Now:yyyy-MM-dd HH:mm:ss}] - {info.Message}{Environment.NewLine}");
                rtxtbox_message.SelectionColor = originalForeColor;
            }
            if (info?.Action != null)
            {
                info.Action(info.Parameter);
            }
        }

        /// <summary>
        /// 报告消息
        /// </summary>
        /// <param name="message"></param>
        public void ReportMessage(ReportingMessage message)
        {
            bgWorker?.ReportProgress(1, message);
        }

        void ReportUpdateProcess(SixnetUpdateDatabaseProcess process)
        {
            if (process == null)
            {
                return;
            }
            var recordTitle = $"【{process.Record?.Version} - {process.Record?.Id}】";
            var parameter = process.Parameter;
            switch (process.State)
            {
                case UpdateDatabaseProcessState.Begin:
                    MessageReporter.ReportInfo($"版本【{parameter.TargetVersion}】开始更新...");
                    break;
                case UpdateDatabaseProcessState.End:
                    MessageReporter.ReportSuccess($"版本【{parameter.TargetVersion}】更新完成");
                    break;
                case UpdateDatabaseProcessState.BeginGettingCurrentInfo:
                    MessageReporter.ReportInfo($"开始获取当前环境信息...");
                    break;
                case UpdateDatabaseProcessState.EndGettingCurrentInfo:
                    MessageReporter.ReportSuccess($"当前环境信息获取成功,当前版本：【{process.CurrentVersion}】, 最新更新记录：【{process.CurrentRecordId}】");
                    break;
                case UpdateDatabaseProcessState.Update:
                    MessageReporter.ReportInfo($"记录{recordTitle}开始更新...");
                    break;
                case UpdateDatabaseProcessState.UpdateFinished:
                    MessageReporter.ReportSuccess($"记录{recordTitle}更新完成");
                    break;
                case UpdateDatabaseProcessState.Rollback:
                    MessageReporter.ReportInfo($"记录{recordTitle}开始回滚...");
                    break;
                case UpdateDatabaseProcessState.RollbackFinished:
                    MessageReporter.ReportSuccess($"记录{recordTitle}回滚完成");
                    break;
                case UpdateDatabaseProcessState.ErrorRecord:
                    MessageReporter.ReportError($"记录{recordTitle}验证不通过，不执行");
                    break;
                case UpdateDatabaseProcessState.Error:
                    MessageReporter.ReportError($"更新执行错误：{process?.Exception?.Message}");
                    break;
                case UpdateDatabaseProcessState.NoneRecords:
                    MessageReporter.ReportWarning($"没有任何需要执行的更新记录");
                    break;
                case UpdateDatabaseProcessState.Message:
                    MessageReporter.ReportInfo(process.Message);
                    break;
            }
        }

        #endregion

        #region 数据源管理

        private void btn_add_datasource_Click(object sender, EventArgs e)
        {
            var newDataSourceForm = new AddDataSource();
            if (newDataSourceForm.ShowDialog() == DialogResult.OK)
            {
                LoadDataSources();
            }
        }

        /// <summary>
        /// 加载数据源
        /// </summary>
        void LoadDataSources()
        {
            try
            {
                ShowLoading();
                label_server_info.Text = "";
                combox_datasource.Items.Clear();
                var dataSources = DataSourceManager.GetDataSourceSettings()?.Select(c => new ComboxItem()
                {
                    Name = $"{c.DatabaseType}-{c.Name}",
                    Value = c.Id.ToString()
                });
                if (dataSources.IsNullOrEmpty())
                {
                    return;
                }
                combox_datasource.Items.AddRange(dataSources.ToArray());
                combox_datasource.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message);
            }
            finally
            {
                HideLoading();
            }
        }

        private void combox_datasource_SelectedIndexChanged(object sender, EventArgs e)
        {
            var serverItem = combox_datasource.SelectedItem as ComboxItem;
            label_server_info.Text = "";
            dataSourceSetting = null;
            if (serverItem != null)
            {
                long.TryParse(serverItem.Value, out var serverId);
                var server = DataSourceManager.GetDataSourceSetting(serverId);
                if (server != null)
                {
                    label_server_info.Text = $"{server.Host}:{server.Port}, {server.DatabaseName}, {server.UserName}";
                    dataSourceSetting = server;
                    databaseServer = new SixnetDatabaseServer()
                    {
                        ConnectionString = dataSourceSetting.ConnectionString,
                        DatabaseType = dataSourceSetting.DatabaseType,
                        Name = dataSourceSetting.Name,
                        Role = SixnetDatabaseServerRole.Default
                    };
                }
            }
            MessageReporter.ReportAction(_ =>
            {
                RefreshUpdateRecords();
            });
        }

        #endregion

        #region 包版本

        void LoadCurrentVersion()
        {
            txtbox_current.Text = "";
            dgv_history_records.DataSource = null;

            if (databaseServer == null)
            {
                return;
            }

            // 已更新记录
            using (var dataClient = SixnetDataManager.GetClient(databaseServer, autoOpen: false, useTransaction: true))
            {
                dataClient.CreateTable<SixnetAppUpdateRecordEntity>();
                var recordQuery = SixnetQuerier.Create<SixnetAppUpdateRecordEntity>()
                    .OrderBy(c => c.Id, true);
                var currentRecords = dataClient.Query<SixnetAppUpdateRecordEntity>(recordQuery);
                dgv_history_records.DataSource = currentRecords;
                var lastestRecord = currentRecords.FirstOrDefault();
                if (lastestRecord != null)
                {
                    tabc_records_page_history_records.Text = $"已更新记录({currentRecords.Count})";
                    txtbox_current.Text = $"V{lastestRecord.AppVersion}, {lastestRecord.Id}, {lastestRecord.CreateDate.ToString("yyyy-MM-dd HH:mm:ss")}";
                }
                else
                {
                    txtbox_current.Text = "未安装";
                    tabc_records_page_history_records.Text = "已更新记录";
                }
            }
        }

        /// <summary>
        /// 加载包版本
        /// </summary>
        void LoadVersions()
        {
            combox_versions.Items.Clear();
            var versions = SixnetDataManager.GetAllDatabaseUpdateRecords().Keys?.Select(c => new ComboxItem()
            {
                Name = $"V{c}",
                Value = c.ToString(),
            });
            combox_versions.Items.AddRange(versions.ToArray());
            combox_versions.SelectedIndex = -1;
        }

        /// <summary>
        /// 刷新更新记录
        /// </summary>
        void RefreshUpdateRecords()
        {
            try
            {
                ShowLoading();
                dgv_records.DataSource = null;
                if (dataSourceSetting != null && targetVersion != null)
                {
                    // 待更新记录
                    var records = SixnetDataManager.GetExecutableDatabaseUpdateRecords(new SixnetUpdateDatabaseParameter()
                    {
                        DatabaseServer = databaseServer,
                        TargetVersion = targetVersion,
                    });
                    dgv_records.DataSource = records;
                    tabc_records_page_new_records.Text = $"待更新记录({records.Count})";
                }
                LoadCurrentVersion();
            }
            catch (Exception ex)
            {
                MessageReporter.ReportError(ex.Message);
            }
            finally
            {
                HideLoading();
            }
        }

        #endregion

        #region 认证证书

        void LoadLicense()
        {
            //// 证书类型
            //combox_license_type.Items.AddRange(SixnetLicenseType.Trial.GetEnumNameValues().Select(c => new ComboxItem()
            //{
            //    Name = SixnetLocalizer.GetString(c.Name),
            //    Value = c.Value.ToString()
            //}).ToArray());
            //// 校验方式
            //combox_license_validate_method.Items.AddRange(SixnetLicenseValidationMethod.Strict.GetEnumNameValues().Select(c => new ComboxItem()
            //{
            //    Name = SixnetLocalizer.GetString(c.Name),
            //    Value = c.Value.ToString()
            //}).ToArray());
        }

        private void btn_create_license_Click(object sender, EventArgs e)
        {
            string appName = txt_app_name.Text;
            if (string.IsNullOrWhiteSpace(appName))
            {
                MessageBox.Show("请填写应用名称");
                return;
            }
            var licenseTypeItem = combox_license_type.SelectedItem as ComboxItem;
            if (licenseTypeItem == null)
            {
                MessageBox.Show("请选择证书类型");
                return;
            }
            var licenseCheckMethodItem = combox_license_validate_method.SelectedItem as ComboxItem;
            if (licenseTypeItem == null)
            {
                MessageBox.Show("请选择证书校验类型");
                return;
            }

            var startDate = dtp_license_start_date.Value.Date;
            var endDate = dtp_license_exp_date.Value.Date;
            var warningDate = dtp_license_notice_date.Value.Date;
            if (startDate > endDate)
            {
                MessageBox.Show("生效时间不能大于过期时间");
                return;
            }
            if (warningDate > endDate)
            {
                MessageBox.Show("警告时间不能大于过期时间");
                return;
            }

            var machineCodes = rtx_device_code.Lines?.Where(c => !string.IsNullOrWhiteSpace(c)).ToList();
            if (machineCodes.IsNullOrEmpty())
            {
                MessageBox.Show("设备号不能为空");
                return;
            }

            //var license = new SixnetLicenseInfo()
            //{
            //    StartDate = startDate,
            //    EndDate = endDate,
            //    NoticeDate = warningDate,
            //    ApplicationName = appName,
            //    MachineCodes = new HashSet<string>(machineCodes),
            //    Type = Enum.Parse<SixnetLicenseType>(licenseTypeItem?.Value ?? ""),
            //    ValidationMethod = Enum.Parse<SixnetLicenseValidationMethod>(licenseCheckMethodItem?.Value ?? "")
            //};
            //var licenseCode = $"{SixnetRSAHelper.Encrypt(DateTimeOffset.Now.Ticks.ToString(), licensePublicKey)}" +
            //    $"${SixnetRSAHelper.Encrypt(licenseKey, licensePublicKey)}" +
            //    $"${SixnetAesHelper.Encrypt(JsonSerializer.Serialize(license), licenseKey)}";
            //rtxt_license.Text = licenseCode;
        }

        private void btn_resolve_license_code_Click(object sender, EventArgs e)
        {
            var licenseCode = rtxt_license.Text;
            if (string.IsNullOrWhiteSpace(licenseCode))
            {
                MessageBox.Show("请输入授权码");
                return;
            }
            try
            {
                //var license = SixnetLicenseInfo.Parse<SixnetLicenseInfo>(licenseCode);
                //if (license != null)
                //{
                //    txt_app_name.Text = license.ApplicationName;
                //    dtp_license_start_date.Value = license.StartDate.Value.DateTime;
                //    dtp_license_exp_date.Value = license.EndDate.Value.DateTime;
                //    dtp_license_notice_date.Value = license.NoticeDate.Value.DateTime;
                //    rtx_device_code.Text = string.Join(Environment.NewLine, license.MachineCodes ?? new HashSet<string>());
                //    foreach (var typeItem in combox_license_type.Items)
                //    {
                //        if (typeItem is ComboxItem comboxItem)
                //        {
                //            if (comboxItem.Value == ((int)license.Type).ToString())
                //            {
                //                combox_license_type.SelectedItem = typeItem;
                //            }
                //        }
                //    }
                //    foreach (var validateMethodItem in combox_license_validate_method.Items)
                //    {
                //        if (validateMethodItem is ComboxItem comboxItem)
                //        {
                //            if (comboxItem.Value == ((int)license.ValidationMethod).ToString())
                //            {
                //                combox_license_validate_method.SelectedItem = validateMethodItem;
                //            }
                //        }
                //    }
                //}
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        #endregion

        private void combox_versions_SelectedIndexChanged(object sender, EventArgs e)
        {
            targetVersion = null;
            var versionItem = combox_versions.SelectedItem as ComboxItem;
            if (System.Version.TryParse(versionItem?.Value, out var version))
            {
                targetVersion = version;
            }
            RefreshUpdateRecords();
        }

        private async void btn_install_Click(object sender, EventArgs e)
        {
            if (databaseServer == null)
            {
                MessageBox.Show(this, "请先选择数据源");
                return;
            }
            if (targetVersion == null)
            {
                MessageBox.Show(this, "请选择目标版本");
                return;
            }
            if (MessageBox.Show(this, $"安装新版本可能会造成数据变动或丢失，请注意做好数据备份, 确认安装到版本{targetVersion}吗?", "警告"
                , MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                ShowLoading();
                try
                {
                    await SixnetDataManager.UpdateDatabaseAsync(new SixnetUpdateDatabaseParameter()
                    {
                        DatabaseServer = databaseServer,
                        TargetVersion = targetVersion,
                        ReportProcess = ReportUpdateProcess
                    }).ConfigureAwait(false);
                    LoadCurrentVersion();
                }
                catch (Exception ex)
                {
                }
                MessageReporter.ReportAction(obj =>
                {
                    RefreshUpdateRecords();
                });
            }
        }

        private async void btn_delete_Click(object sender, EventArgs e)
        {
            if (databaseServer == null)
            {
                MessageBox.Show(this, "请先选择数据源");
                return;
            }
            if (MessageBox.Show(this, $"删除程序会永久删除数据库结构和数据且不能恢复，请注意做好数据备份, 确认要删除程序吗?", "警告", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                ShowLoading();
                try
                {
                    await SixnetDataManager.UpdateDatabaseAsync(new SixnetUpdateDatabaseParameter()
                    {
                        DatabaseServer = databaseServer,
                        TargetVersion = new Version(0, 0, 0),
                        ReportProcess = ReportUpdateProcess
                    }).ConfigureAwait(false);
                }
                catch (Exception ex)
                {
                }
                MessageReporter.ReportAction(obj =>
                {
                    RefreshUpdateRecords();
                });
            }
        }

        private void Main_FormClosed(object sender, FormClosedEventArgs e)
        {
            isWorking = false;
        }

        private void btn_edit_datasource_Click(object sender, EventArgs e)
        {
            if (dataSourceSetting == null)
            {
                MessageBox.Show(this, "请选择数据源");
                return;
            }
            var newDataSourceForm = new AddDataSource(dataSourceSetting);
            if (newDataSourceForm.ShowDialog() == DialogResult.OK)
            {
                LoadDataSources();
            }
        }

        private void btn_create_rsa_key_Click(object sender, EventArgs e)
        {
            using var rsa = RSA.Create(2048);
            var privateKeyBytes = rsa.ExportPkcs8PrivateKey();
            var privateKeyBase64 = Convert.ToBase64String(privateKeyBytes);
            var publicKeyBytes = rsa.ExportSubjectPublicKeyInfo();
            var publicKeyBase64 = Convert.ToBase64String(publicKeyBytes);
            MessageReporter.ReportInfo($"公钥:{Environment.NewLine}{publicKeyBase64}{Environment.NewLine}私钥:{Environment.NewLine}{privateKeyBase64}");
        }

        private async void dgv_history_records_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            // 判断是不是按钮列
            if (dgv_history_records.Columns[e.ColumnIndex].Name == "Operation")
            {
                var rowData = dgv_history_records.Rows[e.RowIndex].DataBoundItem;
                if (rowData is SixnetAppUpdateRecordEntity recordEntity)
                {
                    if (MessageBox.Show($"确认要重新执行更新记录{recordEntity.AppVersion}-{recordEntity.Id}吗?", "提示", MessageBoxButtons.YesNo) == DialogResult.Yes)
                    {
                        var allRecords = SixnetDataManager.GetAllDatabaseUpdateRecords();
                        allRecords.TryGetValue(new Version(recordEntity.AppVersion), out var versionRecords);
                        var currentRecord = versionRecords?.FirstOrDefault(c => c.Id == recordEntity.Id);
                        if (currentRecord == null)
                        {
                            MessageBox.Show("未找到可执行的更新记录");
                        }
                        else
                        {
                            await SixnetDataManager.UpdateDatabaseAsync(new SixnetUpdateDatabaseParameter()
                            {
                                DatabaseServer = databaseServer,
                                Records = [currentRecord],
                                ExecuteRecordDirectly = true,
                                ReportProcess = ReportUpdateProcess,
                                TargetVersion = currentRecord.Version
                            }).ConfigureAwait(false);
                            MessageReporter.ReportAction(obj =>
                            {
                                LoadCurrentVersion();
                            });
                        }
                    }
                }
            }
        }
    }
}
