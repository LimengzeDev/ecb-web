using System;
using System.Collections;
using System.Configuration;
using System.IO;
using System.Net;
using System.Reflection;
using System.Security;
using System.Threading;
using System.Xml;
using log4net.Repository;
using log4net.Util;

namespace log4net.Config
{
	// Token: 0x02000054 RID: 84
	public sealed class XmlConfigurator
	{
		// Token: 0x060002AC RID: 684 RVA: 0x0000B94B File Offset: 0x0000A94B
		private XmlConfigurator()
		{
		}

		// Token: 0x060002AD RID: 685 RVA: 0x0000B958 File Offset: 0x0000A958
		public static ICollection Configure()
		{
			return XmlConfigurator.Configure(LogManager.GetRepository(Assembly.GetCallingAssembly()));
		}

		// Token: 0x060002AE RID: 686 RVA: 0x0000B97C File Offset: 0x0000A97C
		public static ICollection Configure(ILoggerRepository repository)
		{
			ArrayList arrayList = new ArrayList();
			using (new LogLog.LogReceivedAdapter(arrayList))
			{
				XmlConfigurator.InternalConfigure(repository);
			}
			repository.ConfigurationMessages = arrayList;
			return arrayList;
		}

		// Token: 0x060002AF RID: 687 RVA: 0x0000B9D0 File Offset: 0x0000A9D0
		private static void InternalConfigure(ILoggerRepository repository)
		{
			LogLog.Debug(XmlConfigurator.declaringType, "configuring repository [" + repository.Name + "] using .config file section");
			try
			{
				LogLog.Debug(XmlConfigurator.declaringType, "Application config file is [" + SystemInfo.ConfigurationFileLocation + "]");
			}
			catch
			{
				LogLog.Debug(XmlConfigurator.declaringType, "Application config file location unknown");
			}
			try
			{
				XmlElement xmlElement = ConfigurationManager.GetSection("log4net") as XmlElement;
				if (xmlElement == null)
				{
					LogLog.Error(XmlConfigurator.declaringType, "Failed to find configuration section 'log4net' in the application's .config file. Check your .config file for the <log4net> and <configSections> elements. The configuration section should look like: <section name=\"log4net\" type=\"log4net.Config.Log4NetConfigurationSectionHandler,log4net\" />");
				}
				else
				{
					XmlConfigurator.InternalConfigureFromXml(repository, xmlElement);
				}
			}
			catch (ConfigurationException ex)
			{
				if (ex.BareMessage.IndexOf("Unrecognized element") >= 0)
				{
					LogLog.Error(XmlConfigurator.declaringType, "Failed to parse config file. Check your .config file is well formed XML.", ex);
				}
				else
				{
					string str = "<section name=\"log4net\" type=\"log4net.Config.Log4NetConfigurationSectionHandler," + Assembly.GetExecutingAssembly().FullName + "\" />";
					LogLog.Error(XmlConfigurator.declaringType, "Failed to parse config file. Is the <configSections> specified as: " + str, ex);
				}
			}
		}

		// Token: 0x060002B0 RID: 688 RVA: 0x0000BAF8 File Offset: 0x0000AAF8
		public static ICollection Configure(XmlElement element)
		{
			ArrayList arrayList = new ArrayList();
			ILoggerRepository repository = LogManager.GetRepository(Assembly.GetCallingAssembly());
			using (new LogLog.LogReceivedAdapter(arrayList))
			{
				XmlConfigurator.InternalConfigureFromXml(repository, element);
			}
			repository.ConfigurationMessages = arrayList;
			return arrayList;
		}

		// Token: 0x060002B1 RID: 689 RVA: 0x0000BB5C File Offset: 0x0000AB5C
		public static ICollection Configure(ILoggerRepository repository, XmlElement element)
		{
			ArrayList arrayList = new ArrayList();
			using (new LogLog.LogReceivedAdapter(arrayList))
			{
				LogLog.Debug(XmlConfigurator.declaringType, "configuring repository [" + repository.Name + "] using XML element");
				XmlConfigurator.InternalConfigureFromXml(repository, element);
			}
			repository.ConfigurationMessages = arrayList;
			return arrayList;
		}

		// Token: 0x060002B2 RID: 690 RVA: 0x0000BBD4 File Offset: 0x0000ABD4
		public static ICollection Configure(FileInfo configFile)
		{
			ArrayList arrayList = new ArrayList();
			using (new LogLog.LogReceivedAdapter(arrayList))
			{
				XmlConfigurator.InternalConfigure(LogManager.GetRepository(Assembly.GetCallingAssembly()), configFile);
			}
			return arrayList;
		}

		// Token: 0x060002B3 RID: 691 RVA: 0x0000BC2C File Offset: 0x0000AC2C
		public static ICollection Configure(Uri configUri)
		{
			ArrayList arrayList = new ArrayList();
			ILoggerRepository repository = LogManager.GetRepository(Assembly.GetCallingAssembly());
			using (new LogLog.LogReceivedAdapter(arrayList))
			{
				XmlConfigurator.InternalConfigure(repository, configUri);
			}
			repository.ConfigurationMessages = arrayList;
			return arrayList;
		}

		// Token: 0x060002B4 RID: 692 RVA: 0x0000BC90 File Offset: 0x0000AC90
		public static ICollection Configure(Stream configStream)
		{
			ArrayList arrayList = new ArrayList();
			ILoggerRepository repository = LogManager.GetRepository(Assembly.GetCallingAssembly());
			using (new LogLog.LogReceivedAdapter(arrayList))
			{
				XmlConfigurator.InternalConfigure(repository, configStream);
			}
			repository.ConfigurationMessages = arrayList;
			return arrayList;
		}

		// Token: 0x060002B5 RID: 693 RVA: 0x0000BCF4 File Offset: 0x0000ACF4
		public static ICollection Configure(ILoggerRepository repository, FileInfo configFile)
		{
			ArrayList arrayList = new ArrayList();
			using (new LogLog.LogReceivedAdapter(arrayList))
			{
				XmlConfigurator.InternalConfigure(repository, configFile);
			}
			repository.ConfigurationMessages = arrayList;
			return arrayList;
		}

		// Token: 0x060002B6 RID: 694 RVA: 0x0000BD4C File Offset: 0x0000AD4C
		private static void InternalConfigure(ILoggerRepository repository, FileInfo configFile)
		{
			LogLog.Debug(XmlConfigurator.declaringType, string.Concat(new object[]
			{
				"configuring repository [",
				repository.Name,
				"] using file [",
				configFile,
				"]"
			}));
			if (configFile == null)
			{
				LogLog.Error(XmlConfigurator.declaringType, "Configure called with null 'configFile' parameter");
			}
			else if (File.Exists(configFile.FullName))
			{
				FileStream fileStream = null;
				int num = 5;
				while (--num >= 0)
				{
					try
					{
						fileStream = configFile.Open(FileMode.Open, FileAccess.Read, FileShare.Read);
						break;
					}
					catch (IOException exception)
					{
						if (num == 0)
						{
							LogLog.Error(XmlConfigurator.declaringType, "Failed to open XML config file [" + configFile.Name + "]", exception);
							fileStream = null;
						}
						Thread.Sleep(250);
					}
				}
				if (fileStream != null)
				{
					try
					{
						XmlConfigurator.InternalConfigure(repository, fileStream);
					}
					finally
					{
						fileStream.Close();
					}
				}
			}
			else
			{
				LogLog.Debug(XmlConfigurator.declaringType, "config file [" + configFile.FullName + "] not found. Configuration unchanged.");
			}
		}

		// Token: 0x060002B7 RID: 695 RVA: 0x0000BEA4 File Offset: 0x0000AEA4
		public static ICollection Configure(ILoggerRepository repository, Uri configUri)
		{
			ArrayList arrayList = new ArrayList();
			using (new LogLog.LogReceivedAdapter(arrayList))
			{
				XmlConfigurator.InternalConfigure(repository, configUri);
			}
			repository.ConfigurationMessages = arrayList;
			return arrayList;
		}

		// Token: 0x060002B8 RID: 696 RVA: 0x0000BEFC File Offset: 0x0000AEFC
		private static void InternalConfigure(ILoggerRepository repository, Uri configUri)
		{
			LogLog.Debug(XmlConfigurator.declaringType, string.Concat(new object[]
			{
				"configuring repository [",
				repository.Name,
				"] using URI [",
				configUri,
				"]"
			}));
			if (configUri == null)
			{
				LogLog.Error(XmlConfigurator.declaringType, "Configure called with null 'configUri' parameter");
			}
			else if (configUri.IsFile)
			{
				XmlConfigurator.InternalConfigure(repository, new FileInfo(configUri.LocalPath));
			}
			else
			{
				WebRequest webRequest = null;
				try
				{
					webRequest = WebRequest.Create(configUri);
				}
				catch (Exception exception)
				{
					LogLog.Error(XmlConfigurator.declaringType, "Failed to create WebRequest for URI [" + configUri + "]", exception);
				}
				if (webRequest != null)
				{
					try
					{
						webRequest.Credentials = CredentialCache.DefaultCredentials;
					}
					catch
					{
					}
					try
					{
						WebResponse response = webRequest.GetResponse();
						if (response != null)
						{
							try
							{
								using (Stream responseStream = response.GetResponseStream())
								{
									XmlConfigurator.InternalConfigure(repository, responseStream);
								}
							}
							finally
							{
								response.Close();
							}
						}
					}
					catch (Exception exception)
					{
						LogLog.Error(XmlConfigurator.declaringType, "Failed to request config from URI [" + configUri + "]", exception);
					}
				}
			}
		}

		// Token: 0x060002B9 RID: 697 RVA: 0x0000C0A4 File Offset: 0x0000B0A4
		public static ICollection Configure(ILoggerRepository repository, Stream configStream)
		{
			ArrayList arrayList = new ArrayList();
			using (new LogLog.LogReceivedAdapter(arrayList))
			{
				XmlConfigurator.InternalConfigure(repository, configStream);
			}
			repository.ConfigurationMessages = arrayList;
			return arrayList;
		}

		// Token: 0x060002BA RID: 698 RVA: 0x0000C0FC File Offset: 0x0000B0FC
		private static void InternalConfigure(ILoggerRepository repository, Stream configStream)
		{
			LogLog.Debug(XmlConfigurator.declaringType, "configuring repository [" + repository.Name + "] using stream");
			if (configStream == null)
			{
				LogLog.Error(XmlConfigurator.declaringType, "Configure called with null 'configStream' parameter");
			}
			else
			{
				XmlDocument xmlDocument = new XmlDocument();
				try
				{
					XmlReader reader = XmlReader.Create(configStream, new XmlReaderSettings
					{
						DtdProcessing = DtdProcessing.Parse
					});
					xmlDocument.Load(reader);
				}
				catch (Exception exception)
				{
					LogLog.Error(XmlConfigurator.declaringType, "Error while loading XML configuration", exception);
					xmlDocument = null;
				}
				if (xmlDocument != null)
				{
					LogLog.Debug(XmlConfigurator.declaringType, "loading XML configuration");
					XmlNodeList elementsByTagName = xmlDocument.GetElementsByTagName("log4net");
					if (elementsByTagName.Count == 0)
					{
						LogLog.Debug(XmlConfigurator.declaringType, "XML configuration does not contain a <log4net> element. Configuration Aborted.");
					}
					else if (elementsByTagName.Count > 1)
					{
						LogLog.Error(XmlConfigurator.declaringType, "XML configuration contains [" + elementsByTagName.Count + "] <log4net> elements. Only one is allowed. Configuration Aborted.");
					}
					else
					{
						XmlConfigurator.InternalConfigureFromXml(repository, elementsByTagName[0] as XmlElement);
					}
				}
			}
		}

		// Token: 0x060002BB RID: 699 RVA: 0x0000C248 File Offset: 0x0000B248
		public static ICollection ConfigureAndWatch(FileInfo configFile)
		{
			ArrayList arrayList = new ArrayList();
			ILoggerRepository repository = LogManager.GetRepository(Assembly.GetCallingAssembly());
			using (new LogLog.LogReceivedAdapter(arrayList))
			{
				XmlConfigurator.InternalConfigureAndWatch(repository, configFile);
			}
			repository.ConfigurationMessages = arrayList;
			return arrayList;
		}

		// Token: 0x060002BC RID: 700 RVA: 0x0000C2AC File Offset: 0x0000B2AC
		public static ICollection ConfigureAndWatch(ILoggerRepository repository, FileInfo configFile)
		{
			ArrayList arrayList = new ArrayList();
			using (new LogLog.LogReceivedAdapter(arrayList))
			{
				XmlConfigurator.InternalConfigureAndWatch(repository, configFile);
			}
			repository.ConfigurationMessages = arrayList;
			return arrayList;
		}

		// Token: 0x060002BD RID: 701 RVA: 0x0000C304 File Offset: 0x0000B304
		private static void InternalConfigureAndWatch(ILoggerRepository repository, FileInfo configFile)
		{
			LogLog.Debug(XmlConfigurator.declaringType, string.Concat(new object[]
			{
				"configuring repository [",
				repository.Name,
				"] using file [",
				configFile,
				"] watching for file updates"
			}));
			if (configFile == null)
			{
				LogLog.Error(XmlConfigurator.declaringType, "ConfigureAndWatch called with null 'configFile' parameter");
			}
			else
			{
				XmlConfigurator.InternalConfigure(repository, configFile);
				try
				{
					lock (XmlConfigurator.m_repositoryName2ConfigAndWatchHandler)
					{
						XmlConfigurator.ConfigureAndWatchHandler configureAndWatchHandler = (XmlConfigurator.ConfigureAndWatchHandler)XmlConfigurator.m_repositoryName2ConfigAndWatchHandler[configFile.FullName];
						if (configureAndWatchHandler != null)
						{
							XmlConfigurator.m_repositoryName2ConfigAndWatchHandler.Remove(configFile.FullName);
							configureAndWatchHandler.Dispose();
						}
						configureAndWatchHandler = new XmlConfigurator.ConfigureAndWatchHandler(repository, configFile);
						XmlConfigurator.m_repositoryName2ConfigAndWatchHandler[configFile.FullName] = configureAndWatchHandler;
					}
				}
				catch (Exception exception)
				{
					LogLog.Error(XmlConfigurator.declaringType, "Failed to initialize configuration file watcher for file [" + configFile.FullName + "]", exception);
				}
			}
		}

		// Token: 0x060002BE RID: 702 RVA: 0x0000C444 File Offset: 0x0000B444
		private static void InternalConfigureFromXml(ILoggerRepository repository, XmlElement element)
		{
			if (element == null)
			{
				LogLog.Error(XmlConfigurator.declaringType, "ConfigureFromXml called with null 'element' parameter");
			}
			else if (repository == null)
			{
				LogLog.Error(XmlConfigurator.declaringType, "ConfigureFromXml called with null 'repository' parameter");
			}
			else
			{
				LogLog.Debug(XmlConfigurator.declaringType, "Configuring Repository [" + repository.Name + "]");
				IXmlRepositoryConfigurator xmlRepositoryConfigurator = repository as IXmlRepositoryConfigurator;
				if (xmlRepositoryConfigurator == null)
				{
					LogLog.Warn(XmlConfigurator.declaringType, "Repository [" + repository + "] does not support the XmlConfigurator");
				}
				else
				{
					XmlDocument xmlDocument = new XmlDocument();
					XmlElement element2 = (XmlElement)xmlDocument.AppendChild(xmlDocument.ImportNode(element, true));
					xmlRepositoryConfigurator.Configure(element2);
				}
			}
		}

		// Token: 0x0400014F RID: 335
		private static readonly Hashtable m_repositoryName2ConfigAndWatchHandler = new Hashtable();

		// Token: 0x04000150 RID: 336
		private static readonly Type declaringType = typeof(XmlConfigurator);

		// Token: 0x02000055 RID: 85
		private sealed class ConfigureAndWatchHandler : IDisposable
		{
			// Token: 0x060002C0 RID: 704 RVA: 0x0000C528 File Offset: 0x0000B528
			[SecuritySafeCritical]
			public ConfigureAndWatchHandler(ILoggerRepository repository, FileInfo configFile)
			{
				this.m_repository = repository;
				this.m_configFile = configFile;
				this.m_watcher = new FileSystemWatcher();
				this.m_watcher.Path = this.m_configFile.DirectoryName;
				this.m_watcher.Filter = this.m_configFile.Name;
				this.m_watcher.NotifyFilter = (NotifyFilters.FileName | NotifyFilters.LastWrite | NotifyFilters.CreationTime);
				this.m_watcher.Changed += this.ConfigureAndWatchHandler_OnChanged;
				this.m_watcher.Created += this.ConfigureAndWatchHandler_OnChanged;
				this.m_watcher.Deleted += this.ConfigureAndWatchHandler_OnChanged;
				this.m_watcher.Renamed += this.ConfigureAndWatchHandler_OnRenamed;
				this.m_watcher.EnableRaisingEvents = true;
				this.m_timer = new Timer(new TimerCallback(this.OnWatchedFileChange), null, -1, -1);
			}

			// Token: 0x060002C1 RID: 705 RVA: 0x0000C61C File Offset: 0x0000B61C
			private void ConfigureAndWatchHandler_OnChanged(object source, FileSystemEventArgs e)
			{
				LogLog.Debug(XmlConfigurator.declaringType, string.Concat(new object[]
				{
					"ConfigureAndWatchHandler: ",
					e.ChangeType,
					" [",
					this.m_configFile.FullName,
					"]"
				}));
				this.m_timer.Change(500, -1);
			}

			// Token: 0x060002C2 RID: 706 RVA: 0x0000C688 File Offset: 0x0000B688
			private void ConfigureAndWatchHandler_OnRenamed(object source, RenamedEventArgs e)
			{
				LogLog.Debug(XmlConfigurator.declaringType, string.Concat(new object[]
				{
					"ConfigureAndWatchHandler: ",
					e.ChangeType,
					" [",
					this.m_configFile.FullName,
					"]"
				}));
				this.m_timer.Change(500, -1);
			}

			// Token: 0x060002C3 RID: 707 RVA: 0x0000C6F4 File Offset: 0x0000B6F4
			private void OnWatchedFileChange(object state)
			{
				XmlConfigurator.InternalConfigure(this.m_repository, this.m_configFile);
			}

			// Token: 0x060002C4 RID: 708 RVA: 0x0000C709 File Offset: 0x0000B709
			[SecuritySafeCritical]
			public void Dispose()
			{
				this.m_watcher.EnableRaisingEvents = false;
				this.m_watcher.Dispose();
				this.m_timer.Dispose();
			}

			// Token: 0x04000151 RID: 337
			private const int TimeoutMillis = 500;

			// Token: 0x04000152 RID: 338
			private FileInfo m_configFile;

			// Token: 0x04000153 RID: 339
			private ILoggerRepository m_repository;

			// Token: 0x04000154 RID: 340
			private Timer m_timer;

			// Token: 0x04000155 RID: 341
			private FileSystemWatcher m_watcher;
		}
	}
}
