using System;
using System.Collections;
using System.IO;
using System.Reflection;
using log4net.Repository;
using log4net.Util;

namespace log4net.Config
{
	// Token: 0x0200004E RID: 78
	[AttributeUsage(AttributeTargets.Assembly)]
	[Serializable]
	public class XmlConfiguratorAttribute : ConfiguratorAttribute
	{
		// Token: 0x0600028F RID: 655 RVA: 0x0000B17D File Offset: 0x0000A17D
		public XmlConfiguratorAttribute() : base(0)
		{
		}

		// Token: 0x170000A6 RID: 166
		// (get) Token: 0x06000290 RID: 656 RVA: 0x0000B1A0 File Offset: 0x0000A1A0
		// (set) Token: 0x06000291 RID: 657 RVA: 0x0000B1B8 File Offset: 0x0000A1B8
		public string ConfigFile
		{
			get
			{
				return this.m_configFile;
			}
			set
			{
				this.m_configFile = value;
			}
		}

		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x06000292 RID: 658 RVA: 0x0000B1C4 File Offset: 0x0000A1C4
		// (set) Token: 0x06000293 RID: 659 RVA: 0x0000B1DC File Offset: 0x0000A1DC
		public string ConfigFileExtension
		{
			get
			{
				return this.m_configFileExtension;
			}
			set
			{
				this.m_configFileExtension = value;
			}
		}

		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x06000294 RID: 660 RVA: 0x0000B1E8 File Offset: 0x0000A1E8
		// (set) Token: 0x06000295 RID: 661 RVA: 0x0000B200 File Offset: 0x0000A200
		public bool Watch
		{
			get
			{
				return this.m_configureAndWatch;
			}
			set
			{
				this.m_configureAndWatch = value;
			}
		}

		// Token: 0x06000296 RID: 662 RVA: 0x0000B20C File Offset: 0x0000A20C
		public override void Configure(Assembly sourceAssembly, ILoggerRepository targetRepository)
		{
			IList list = new ArrayList();
			using (new LogLog.LogReceivedAdapter(list))
			{
				string text = null;
				try
				{
					text = SystemInfo.ApplicationBaseDirectory;
				}
				catch
				{
				}
				if (text == null || new Uri(text).IsFile)
				{
					this.ConfigureFromFile(sourceAssembly, targetRepository);
				}
				else
				{
					this.ConfigureFromUri(sourceAssembly, targetRepository);
				}
			}
			targetRepository.ConfigurationMessages = list;
		}

		// Token: 0x06000297 RID: 663 RVA: 0x0000B2A4 File Offset: 0x0000A2A4
		private void ConfigureFromFile(Assembly sourceAssembly, ILoggerRepository targetRepository)
		{
			string text = null;
			if (this.m_configFile == null || this.m_configFile.Length == 0)
			{
				if (this.m_configFileExtension == null || this.m_configFileExtension.Length == 0)
				{
					try
					{
						text = SystemInfo.ConfigurationFileLocation;
					}
					catch (Exception exception)
					{
						LogLog.Error(XmlConfiguratorAttribute.declaringType, "XmlConfiguratorAttribute: Exception getting ConfigurationFileLocation. Must be able to resolve ConfigurationFileLocation when ConfigFile and ConfigFileExtension properties are not set.", exception);
					}
				}
				else
				{
					if (this.m_configFileExtension[0] != '.')
					{
						this.m_configFileExtension = "." + this.m_configFileExtension;
					}
					string text2 = null;
					try
					{
						text2 = SystemInfo.ApplicationBaseDirectory;
					}
					catch (Exception exception)
					{
						LogLog.Error(XmlConfiguratorAttribute.declaringType, "Exception getting ApplicationBaseDirectory. Must be able to resolve ApplicationBaseDirectory and AssemblyFileName when ConfigFileExtension property is set.", exception);
					}
					if (text2 != null)
					{
						text = Path.Combine(text2, SystemInfo.AssemblyFileName(sourceAssembly) + this.m_configFileExtension);
					}
				}
			}
			else
			{
				string text2 = null;
				try
				{
					text2 = SystemInfo.ApplicationBaseDirectory;
				}
				catch (Exception exception)
				{
					LogLog.Warn(XmlConfiguratorAttribute.declaringType, "Exception getting ApplicationBaseDirectory. ConfigFile property path [" + this.m_configFile + "] will be treated as an absolute path.", exception);
				}
				if (text2 != null)
				{
					text = Path.Combine(text2, this.m_configFile);
				}
				else
				{
					text = this.m_configFile;
				}
			}
			if (text != null)
			{
				this.ConfigureFromFile(targetRepository, new FileInfo(text));
			}
		}

		// Token: 0x06000298 RID: 664 RVA: 0x0000B42C File Offset: 0x0000A42C
		private void ConfigureFromFile(ILoggerRepository targetRepository, FileInfo configFile)
		{
			if (this.m_configureAndWatch)
			{
				XmlConfigurator.ConfigureAndWatch(targetRepository, configFile);
			}
			else
			{
				XmlConfigurator.Configure(targetRepository, configFile);
			}
		}

		// Token: 0x06000299 RID: 665 RVA: 0x0000B460 File Offset: 0x0000A460
		private void ConfigureFromUri(Assembly sourceAssembly, ILoggerRepository targetRepository)
		{
			Uri uri = null;
			if (this.m_configFile == null || this.m_configFile.Length == 0)
			{
				if (this.m_configFileExtension == null || this.m_configFileExtension.Length == 0)
				{
					string text = null;
					try
					{
						text = SystemInfo.ConfigurationFileLocation;
					}
					catch (Exception exception)
					{
						LogLog.Error(XmlConfiguratorAttribute.declaringType, "XmlConfiguratorAttribute: Exception getting ConfigurationFileLocation. Must be able to resolve ConfigurationFileLocation when ConfigFile and ConfigFileExtension properties are not set.", exception);
					}
					if (text != null)
					{
						Uri uri2 = new Uri(text);
						uri = uri2;
					}
				}
				else
				{
					if (this.m_configFileExtension[0] != '.')
					{
						this.m_configFileExtension = "." + this.m_configFileExtension;
					}
					string text = null;
					try
					{
						text = SystemInfo.ConfigurationFileLocation;
					}
					catch (Exception exception)
					{
						LogLog.Error(XmlConfiguratorAttribute.declaringType, "XmlConfiguratorAttribute: Exception getting ConfigurationFileLocation. Must be able to resolve ConfigurationFileLocation when the ConfigFile property are not set.", exception);
					}
					if (text != null)
					{
						UriBuilder uriBuilder = new UriBuilder(new Uri(text));
						string text2 = uriBuilder.Path;
						int num = text2.LastIndexOf(".");
						if (num >= 0)
						{
							text2 = text2.Substring(0, num);
						}
						text2 += this.m_configFileExtension;
						uriBuilder.Path = text2;
						uri = uriBuilder.Uri;
					}
				}
			}
			else
			{
				string text3 = null;
				try
				{
					text3 = SystemInfo.ApplicationBaseDirectory;
				}
				catch (Exception exception)
				{
					LogLog.Warn(XmlConfiguratorAttribute.declaringType, "Exception getting ApplicationBaseDirectory. ConfigFile property path [" + this.m_configFile + "] will be treated as an absolute URI.", exception);
				}
				if (text3 != null)
				{
					uri = new Uri(new Uri(text3), this.m_configFile);
				}
				else
				{
					uri = new Uri(this.m_configFile);
				}
			}
			if (uri != null)
			{
				if (uri.IsFile)
				{
					this.ConfigureFromFile(targetRepository, new FileInfo(uri.LocalPath));
				}
				else
				{
					if (this.m_configureAndWatch)
					{
						LogLog.Warn(XmlConfiguratorAttribute.declaringType, "XmlConfiguratorAttribute: Unable to watch config file loaded from a URI");
					}
					XmlConfigurator.Configure(targetRepository, uri);
				}
			}
		}

		// Token: 0x04000147 RID: 327
		private string m_configFile = null;

		// Token: 0x04000148 RID: 328
		private string m_configFileExtension = null;

		// Token: 0x04000149 RID: 329
		private bool m_configureAndWatch = false;

		// Token: 0x0400014A RID: 330
		private static readonly Type declaringType = typeof(XmlConfiguratorAttribute);
	}
}
