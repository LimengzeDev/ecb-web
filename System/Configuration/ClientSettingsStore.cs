using System;
using System.Collections;
using System.Configuration.Internal;
using System.IO;
using System.Security.Permissions;

namespace System.Configuration
{
	// Token: 0x0200007F RID: 127
	internal sealed class ClientSettingsStore
	{
		// Token: 0x06000504 RID: 1284 RVA: 0x00020CC8 File Offset: 0x0001EEC8
		private Configuration GetUserConfig(bool isRoaming)
		{
			ConfigurationUserLevel userLevel = isRoaming ? ConfigurationUserLevel.PerUserRoaming : ConfigurationUserLevel.PerUserRoamingAndLocal;
			return ClientSettingsStore.ClientSettingsConfigurationHost.OpenExeConfiguration(userLevel);
		}

		// Token: 0x06000505 RID: 1285 RVA: 0x00020CE8 File Offset: 0x0001EEE8
		private ClientSettingsSection GetConfigSection(Configuration config, string sectionName, bool declare)
		{
			string sectionName2 = "userSettings/" + sectionName;
			ClientSettingsSection clientSettingsSection = null;
			if (config != null)
			{
				clientSettingsSection = (config.GetSection(sectionName2) as ClientSettingsSection);
				if (clientSettingsSection == null && declare)
				{
					this.DeclareSection(config, sectionName);
					clientSettingsSection = (config.GetSection(sectionName2) as ClientSettingsSection);
				}
			}
			return clientSettingsSection;
		}

		// Token: 0x06000506 RID: 1286 RVA: 0x00020D34 File Offset: 0x0001EF34
		private void DeclareSection(Configuration config, string sectionName)
		{
			if (config.GetSectionGroup("userSettings") == null)
			{
				ConfigurationSectionGroup sectionGroup = new UserSettingsGroup();
				config.SectionGroups.Add("userSettings", sectionGroup);
			}
			ConfigurationSectionGroup sectionGroup2 = config.GetSectionGroup("userSettings");
			if (sectionGroup2 != null && sectionGroup2.Sections[sectionName] == null)
			{
				ConfigurationSection configurationSection = new ClientSettingsSection();
				configurationSection.SectionInformation.AllowExeDefinition = ConfigurationAllowExeDefinition.MachineToLocalUser;
				configurationSection.SectionInformation.RequirePermission = false;
				sectionGroup2.Sections.Add(sectionName, configurationSection);
			}
		}

		// Token: 0x06000507 RID: 1287 RVA: 0x00020DB8 File Offset: 0x0001EFB8
		internal IDictionary ReadSettings(string sectionName, bool isUserScoped)
		{
			IDictionary dictionary = new Hashtable();
			if (isUserScoped && !ConfigurationManagerInternalFactory.Instance.SupportsUserConfig)
			{
				return dictionary;
			}
			string str = isUserScoped ? "userSettings/" : "applicationSettings/";
			ConfigurationManager.RefreshSection(str + sectionName);
			ClientSettingsSection clientSettingsSection = ConfigurationManager.GetSection(str + sectionName) as ClientSettingsSection;
			if (clientSettingsSection != null)
			{
				foreach (object obj in clientSettingsSection.Settings)
				{
					SettingElement settingElement = (SettingElement)obj;
					dictionary[settingElement.Name] = new StoredSetting(settingElement.SerializeAs, settingElement.Value.ValueXml);
				}
			}
			return dictionary;
		}

		// Token: 0x06000508 RID: 1288 RVA: 0x00020E84 File Offset: 0x0001F084
		internal static IDictionary ReadSettingsFromFile(string configFileName, string sectionName, bool isUserScoped)
		{
			IDictionary dictionary = new Hashtable();
			if (isUserScoped && !ConfigurationManagerInternalFactory.Instance.SupportsUserConfig)
			{
				return dictionary;
			}
			string str = isUserScoped ? "userSettings/" : "applicationSettings/";
			ExeConfigurationFileMap exeConfigurationFileMap = new ExeConfigurationFileMap();
			ConfigurationUserLevel userLevel = isUserScoped ? ConfigurationUserLevel.PerUserRoaming : ConfigurationUserLevel.None;
			if (isUserScoped)
			{
				exeConfigurationFileMap.ExeConfigFilename = ConfigurationManagerInternalFactory.Instance.ApplicationConfigUri;
				exeConfigurationFileMap.RoamingUserConfigFilename = configFileName;
			}
			else
			{
				exeConfigurationFileMap.ExeConfigFilename = configFileName;
			}
			Configuration configuration = ConfigurationManager.OpenMappedExeConfiguration(exeConfigurationFileMap, userLevel);
			ClientSettingsSection clientSettingsSection = configuration.GetSection(str + sectionName) as ClientSettingsSection;
			if (clientSettingsSection != null)
			{
				foreach (object obj in clientSettingsSection.Settings)
				{
					SettingElement settingElement = (SettingElement)obj;
					dictionary[settingElement.Name] = new StoredSetting(settingElement.SerializeAs, settingElement.Value.ValueXml);
				}
			}
			return dictionary;
		}

		// Token: 0x06000509 RID: 1289 RVA: 0x00020F88 File Offset: 0x0001F188
		internal ConnectionStringSettingsCollection ReadConnectionStrings()
		{
			return PrivilegedConfigurationManager.ConnectionStrings;
		}

		// Token: 0x0600050A RID: 1290 RVA: 0x00020F90 File Offset: 0x0001F190
		internal void RevertToParent(string sectionName, bool isRoaming)
		{
			if (!ConfigurationManagerInternalFactory.Instance.SupportsUserConfig)
			{
				throw new ConfigurationErrorsException(SR.GetString("UserSettingsNotSupported"));
			}
			Configuration userConfig = this.GetUserConfig(isRoaming);
			ClientSettingsSection configSection = this.GetConfigSection(userConfig, sectionName, false);
			if (configSection != null)
			{
				configSection.SectionInformation.RevertToParent();
				userConfig.Save();
			}
		}

		// Token: 0x0600050B RID: 1291 RVA: 0x00020FE0 File Offset: 0x0001F1E0
		internal void WriteSettings(string sectionName, bool isRoaming, IDictionary newSettings)
		{
			if (!ConfigurationManagerInternalFactory.Instance.SupportsUserConfig)
			{
				throw new ConfigurationErrorsException(SR.GetString("UserSettingsNotSupported"));
			}
			Configuration userConfig = this.GetUserConfig(isRoaming);
			ClientSettingsSection configSection = this.GetConfigSection(userConfig, sectionName, true);
			if (configSection != null)
			{
				SettingElementCollection settings = configSection.Settings;
				foreach (object obj in newSettings)
				{
					DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
					SettingElement settingElement = settings.Get((string)dictionaryEntry.Key);
					if (settingElement == null)
					{
						settingElement = new SettingElement();
						settingElement.Name = (string)dictionaryEntry.Key;
						settings.Add(settingElement);
					}
					StoredSetting storedSetting = (StoredSetting)dictionaryEntry.Value;
					settingElement.SerializeAs = storedSetting.SerializeAs;
					settingElement.Value.ValueXml = storedSetting.Value;
				}
				try
				{
					userConfig.Save();
					return;
				}
				catch (ConfigurationErrorsException ex)
				{
					throw new ConfigurationErrorsException(SR.GetString("SettingsSaveFailed", new object[]
					{
						ex.Message
					}), ex);
				}
			}
			throw new ConfigurationErrorsException(SR.GetString("SettingsSaveFailedNoSection"));
		}

		// Token: 0x04000C0E RID: 3086
		private const string ApplicationSettingsGroupName = "applicationSettings";

		// Token: 0x04000C0F RID: 3087
		private const string UserSettingsGroupName = "userSettings";

		// Token: 0x04000C10 RID: 3088
		private const string ApplicationSettingsGroupPrefix = "applicationSettings/";

		// Token: 0x04000C11 RID: 3089
		private const string UserSettingsGroupPrefix = "userSettings/";

		// Token: 0x020006E6 RID: 1766
		private sealed class ClientSettingsConfigurationHost : DelegatingConfigHost
		{
			// Token: 0x17000ED6 RID: 3798
			// (get) Token: 0x06004029 RID: 16425 RVA: 0x0010D136 File Offset: 0x0010B336
			private IInternalConfigClientHost ClientHost
			{
				get
				{
					return (IInternalConfigClientHost)base.Host;
				}
			}

			// Token: 0x17000ED7 RID: 3799
			// (get) Token: 0x0600402A RID: 16426 RVA: 0x0010D143 File Offset: 0x0010B343
			internal static IInternalConfigConfigurationFactory ConfigFactory
			{
				get
				{
					if (ClientSettingsStore.ClientSettingsConfigurationHost.s_configFactory == null)
					{
						ClientSettingsStore.ClientSettingsConfigurationHost.s_configFactory = (IInternalConfigConfigurationFactory)TypeUtil.CreateInstanceWithReflectionPermission("System.Configuration.Internal.InternalConfigConfigurationFactory,System.Configuration, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a");
					}
					return ClientSettingsStore.ClientSettingsConfigurationHost.s_configFactory;
				}
			}

			// Token: 0x0600402B RID: 16427 RVA: 0x0010D16B File Offset: 0x0010B36B
			private ClientSettingsConfigurationHost()
			{
			}

			// Token: 0x0600402C RID: 16428 RVA: 0x0010D173 File Offset: 0x0010B373
			public override void Init(IInternalConfigRoot configRoot, params object[] hostInitParams)
			{
			}

			// Token: 0x0600402D RID: 16429 RVA: 0x0010D178 File Offset: 0x0010B378
			public override void InitForConfiguration(ref string locationSubPath, out string configPath, out string locationConfigPath, IInternalConfigRoot configRoot, params object[] hostInitConfigurationParams)
			{
				ConfigurationUserLevel configurationUserLevel = (ConfigurationUserLevel)hostInitConfigurationParams[0];
				base.Host = (IInternalConfigHost)TypeUtil.CreateInstanceWithReflectionPermission("System.Configuration.ClientConfigurationHost,System.Configuration, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a");
				string text;
				if (configurationUserLevel != ConfigurationUserLevel.None)
				{
					if (configurationUserLevel != ConfigurationUserLevel.PerUserRoaming)
					{
						if (configurationUserLevel != ConfigurationUserLevel.PerUserRoamingAndLocal)
						{
							throw new ArgumentException(SR.GetString("UnknownUserLevel"));
						}
						text = this.ClientHost.GetLocalUserConfigPath();
					}
					else
					{
						text = this.ClientHost.GetRoamingUserConfigPath();
					}
				}
				else
				{
					text = this.ClientHost.GetExeConfigPath();
				}
				base.Host.InitForConfiguration(ref locationSubPath, out configPath, out locationConfigPath, configRoot, new object[]
				{
					null,
					null,
					text
				});
			}

			// Token: 0x0600402E RID: 16430 RVA: 0x0010D20C File Offset: 0x0010B40C
			private bool IsKnownConfigFile(string filename)
			{
				return string.Equals(filename, ConfigurationManagerInternalFactory.Instance.MachineConfigPath, StringComparison.OrdinalIgnoreCase) || string.Equals(filename, ConfigurationManagerInternalFactory.Instance.ApplicationConfigUri, StringComparison.OrdinalIgnoreCase) || string.Equals(filename, ConfigurationManagerInternalFactory.Instance.ExeLocalConfigPath, StringComparison.OrdinalIgnoreCase) || string.Equals(filename, ConfigurationManagerInternalFactory.Instance.ExeRoamingConfigPath, StringComparison.OrdinalIgnoreCase);
			}

			// Token: 0x0600402F RID: 16431 RVA: 0x0010D265 File Offset: 0x0010B465
			internal static Configuration OpenExeConfiguration(ConfigurationUserLevel userLevel)
			{
				return ClientSettingsStore.ClientSettingsConfigurationHost.ConfigFactory.Create(typeof(ClientSettingsStore.ClientSettingsConfigurationHost), new object[]
				{
					userLevel
				});
			}

			// Token: 0x06004030 RID: 16432 RVA: 0x0010D28A File Offset: 0x0010B48A
			public override Stream OpenStreamForRead(string streamName)
			{
				if (this.IsKnownConfigFile(streamName))
				{
					return base.Host.OpenStreamForRead(streamName, true);
				}
				return base.Host.OpenStreamForRead(streamName);
			}

			// Token: 0x06004031 RID: 16433 RVA: 0x0010D2B0 File Offset: 0x0010B4B0
			public override Stream OpenStreamForWrite(string streamName, string templateStreamName, ref object writeContext)
			{
				Stream result;
				if (string.Equals(streamName, ConfigurationManagerInternalFactory.Instance.ExeLocalConfigPath, StringComparison.OrdinalIgnoreCase))
				{
					result = new ClientSettingsStore.QuotaEnforcedStream(base.Host.OpenStreamForWrite(streamName, templateStreamName, ref writeContext, true), false);
				}
				else if (string.Equals(streamName, ConfigurationManagerInternalFactory.Instance.ExeRoamingConfigPath, StringComparison.OrdinalIgnoreCase))
				{
					result = new ClientSettingsStore.QuotaEnforcedStream(base.Host.OpenStreamForWrite(streamName, templateStreamName, ref writeContext, true), true);
				}
				else
				{
					result = base.Host.OpenStreamForWrite(streamName, templateStreamName, ref writeContext);
				}
				return result;
			}

			// Token: 0x06004032 RID: 16434 RVA: 0x0010D328 File Offset: 0x0010B528
			public override void WriteCompleted(string streamName, bool success, object writeContext)
			{
				if (string.Equals(streamName, ConfigurationManagerInternalFactory.Instance.ExeLocalConfigPath, StringComparison.OrdinalIgnoreCase) || string.Equals(streamName, ConfigurationManagerInternalFactory.Instance.ExeRoamingConfigPath, StringComparison.OrdinalIgnoreCase))
				{
					base.Host.WriteCompleted(streamName, success, writeContext, true);
					return;
				}
				base.Host.WriteCompleted(streamName, success, writeContext);
			}

			// Token: 0x04003048 RID: 12360
			private const string ClientConfigurationHostTypeName = "System.Configuration.ClientConfigurationHost,System.Configuration, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a";

			// Token: 0x04003049 RID: 12361
			private const string InternalConfigConfigurationFactoryTypeName = "System.Configuration.Internal.InternalConfigConfigurationFactory,System.Configuration, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a";

			// Token: 0x0400304A RID: 12362
			private static volatile IInternalConfigConfigurationFactory s_configFactory;
		}

		// Token: 0x020006E7 RID: 1767
		private sealed class QuotaEnforcedStream : Stream
		{
			// Token: 0x06004033 RID: 16435 RVA: 0x0010D379 File Offset: 0x0010B579
			internal QuotaEnforcedStream(Stream originalStream, bool isRoaming)
			{
				this._originalStream = originalStream;
				this._isRoaming = isRoaming;
			}

			// Token: 0x17000ED8 RID: 3800
			// (get) Token: 0x06004034 RID: 16436 RVA: 0x0010D38F File Offset: 0x0010B58F
			public override bool CanRead
			{
				get
				{
					return this._originalStream.CanRead;
				}
			}

			// Token: 0x17000ED9 RID: 3801
			// (get) Token: 0x06004035 RID: 16437 RVA: 0x0010D39C File Offset: 0x0010B59C
			public override bool CanWrite
			{
				get
				{
					return this._originalStream.CanWrite;
				}
			}

			// Token: 0x17000EDA RID: 3802
			// (get) Token: 0x06004036 RID: 16438 RVA: 0x0010D3A9 File Offset: 0x0010B5A9
			public override bool CanSeek
			{
				get
				{
					return this._originalStream.CanSeek;
				}
			}

			// Token: 0x17000EDB RID: 3803
			// (get) Token: 0x06004037 RID: 16439 RVA: 0x0010D3B6 File Offset: 0x0010B5B6
			public override long Length
			{
				get
				{
					return this._originalStream.Length;
				}
			}

			// Token: 0x17000EDC RID: 3804
			// (get) Token: 0x06004038 RID: 16440 RVA: 0x0010D3C3 File Offset: 0x0010B5C3
			// (set) Token: 0x06004039 RID: 16441 RVA: 0x0010D3D0 File Offset: 0x0010B5D0
			public override long Position
			{
				get
				{
					return this._originalStream.Position;
				}
				set
				{
					if (value < 0L)
					{
						throw new ArgumentOutOfRangeException("value", SR.GetString("PositionOutOfRange"));
					}
					this.Seek(value, SeekOrigin.Begin);
				}
			}

			// Token: 0x0600403A RID: 16442 RVA: 0x0010D3F5 File Offset: 0x0010B5F5
			public override void Close()
			{
				this._originalStream.Close();
			}

			// Token: 0x0600403B RID: 16443 RVA: 0x0010D402 File Offset: 0x0010B602
			protected override void Dispose(bool disposing)
			{
				if (disposing && this._originalStream != null)
				{
					((IDisposable)this._originalStream).Dispose();
					this._originalStream = null;
				}
				base.Dispose(disposing);
			}

			// Token: 0x0600403C RID: 16444 RVA: 0x0010D428 File Offset: 0x0010B628
			public override void Flush()
			{
				this._originalStream.Flush();
			}

			// Token: 0x0600403D RID: 16445 RVA: 0x0010D438 File Offset: 0x0010B638
			public override void SetLength(long value)
			{
				long length = this._originalStream.Length;
				this.EnsureQuota(Math.Max(length, value));
				this._originalStream.SetLength(value);
			}

			// Token: 0x0600403E RID: 16446 RVA: 0x0010D46C File Offset: 0x0010B66C
			public override int Read(byte[] buffer, int offset, int count)
			{
				return this._originalStream.Read(buffer, offset, count);
			}

			// Token: 0x0600403F RID: 16447 RVA: 0x0010D47C File Offset: 0x0010B67C
			public override int ReadByte()
			{
				return this._originalStream.ReadByte();
			}

			// Token: 0x06004040 RID: 16448 RVA: 0x0010D48C File Offset: 0x0010B68C
			public override long Seek(long offset, SeekOrigin origin)
			{
				if (!this.CanSeek)
				{
					throw new NotSupportedException();
				}
				long length = this._originalStream.Length;
				long val;
				switch (origin)
				{
				case SeekOrigin.Begin:
					val = offset;
					break;
				case SeekOrigin.Current:
					val = this._originalStream.Position + offset;
					break;
				case SeekOrigin.End:
					val = length + offset;
					break;
				default:
					throw new ArgumentException(SR.GetString("UnknownSeekOrigin"), "origin");
				}
				this.EnsureQuota(Math.Max(length, val));
				return this._originalStream.Seek(offset, origin);
			}

			// Token: 0x06004041 RID: 16449 RVA: 0x0010D510 File Offset: 0x0010B710
			public override void Write(byte[] buffer, int offset, int count)
			{
				if (!this.CanWrite)
				{
					throw new NotSupportedException();
				}
				long length = this._originalStream.Length;
				long val = this._originalStream.CanSeek ? (this._originalStream.Position + (long)count) : (this._originalStream.Length + (long)count);
				this.EnsureQuota(Math.Max(length, val));
				this._originalStream.Write(buffer, offset, count);
			}

			// Token: 0x06004042 RID: 16450 RVA: 0x0010D580 File Offset: 0x0010B780
			public override void WriteByte(byte value)
			{
				if (!this.CanWrite)
				{
					throw new NotSupportedException();
				}
				long length = this._originalStream.Length;
				long val = this._originalStream.CanSeek ? (this._originalStream.Position + 1L) : (this._originalStream.Length + 1L);
				this.EnsureQuota(Math.Max(length, val));
				this._originalStream.WriteByte(value);
			}

			// Token: 0x06004043 RID: 16451 RVA: 0x0010D5EC File Offset: 0x0010B7EC
			public override IAsyncResult BeginRead(byte[] buffer, int offset, int numBytes, AsyncCallback userCallback, object stateObject)
			{
				return this._originalStream.BeginRead(buffer, offset, numBytes, userCallback, stateObject);
			}

			// Token: 0x06004044 RID: 16452 RVA: 0x0010D600 File Offset: 0x0010B800
			public override int EndRead(IAsyncResult asyncResult)
			{
				return this._originalStream.EndRead(asyncResult);
			}

			// Token: 0x06004045 RID: 16453 RVA: 0x0010D610 File Offset: 0x0010B810
			public override IAsyncResult BeginWrite(byte[] buffer, int offset, int numBytes, AsyncCallback userCallback, object stateObject)
			{
				if (!this.CanWrite)
				{
					throw new NotSupportedException();
				}
				long length = this._originalStream.Length;
				long val = this._originalStream.CanSeek ? (this._originalStream.Position + (long)numBytes) : (this._originalStream.Length + (long)numBytes);
				this.EnsureQuota(Math.Max(length, val));
				return this._originalStream.BeginWrite(buffer, offset, numBytes, userCallback, stateObject);
			}

			// Token: 0x06004046 RID: 16454 RVA: 0x0010D682 File Offset: 0x0010B882
			public override void EndWrite(IAsyncResult asyncResult)
			{
				this._originalStream.EndWrite(asyncResult);
			}

			// Token: 0x06004047 RID: 16455 RVA: 0x0010D690 File Offset: 0x0010B890
			private void EnsureQuota(long size)
			{
				new IsolatedStorageFilePermission(PermissionState.None)
				{
					UserQuota = size,
					UsageAllowed = (this._isRoaming ? IsolatedStorageContainment.DomainIsolationByRoamingUser : IsolatedStorageContainment.DomainIsolationByUser)
				}.Demand();
			}

			// Token: 0x0400304B RID: 12363
			private Stream _originalStream;

			// Token: 0x0400304C RID: 12364
			private bool _isRoaming;
		}
	}
}
