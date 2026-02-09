using System;
using System.Collections;
using System.IO;
using System.Reflection;
using log4net.Config;
using log4net.Plugin;
using log4net.Repository;
using log4net.Util;

namespace log4net.Core
{
	// Token: 0x02000058 RID: 88
	public class DefaultRepositorySelector : IRepositorySelector
	{
		// Token: 0x14000004 RID: 4
		// (add) Token: 0x060002DA RID: 730 RVA: 0x0000CB9E File Offset: 0x0000BB9E
		// (remove) Token: 0x060002DB RID: 731 RVA: 0x0000CBA9 File Offset: 0x0000BBA9
		public event LoggerRepositoryCreationEventHandler LoggerRepositoryCreatedEvent
		{
			add
			{
				this.m_loggerRepositoryCreatedEvent += value;
			}
			remove
			{
				this.m_loggerRepositoryCreatedEvent -= value;
			}
		}

		// Token: 0x060002DC RID: 732 RVA: 0x0000CBB4 File Offset: 0x0000BBB4
		public DefaultRepositorySelector(Type defaultRepositoryType)
		{
			if (defaultRepositoryType == null)
			{
				throw new ArgumentNullException("defaultRepositoryType");
			}
			if (!typeof(ILoggerRepository).IsAssignableFrom(defaultRepositoryType))
			{
				throw SystemInfo.CreateArgumentOutOfRangeException("defaultRepositoryType", defaultRepositoryType, "Parameter: defaultRepositoryType, Value: [" + defaultRepositoryType + "] out of range. Argument must implement the ILoggerRepository interface");
			}
			this.m_defaultRepositoryType = defaultRepositoryType;
			LogLog.Debug(DefaultRepositorySelector.declaringType, "defaultRepositoryType [" + this.m_defaultRepositoryType + "]");
		}

		// Token: 0x060002DD RID: 733 RVA: 0x0000CC60 File Offset: 0x0000BC60
		public ILoggerRepository GetRepository(Assembly repositoryAssembly)
		{
			if (repositoryAssembly == null)
			{
				throw new ArgumentNullException("repositoryAssembly");
			}
			return this.CreateRepository(repositoryAssembly, this.m_defaultRepositoryType);
		}

		// Token: 0x060002DE RID: 734 RVA: 0x0000CC9C File Offset: 0x0000BC9C
		public ILoggerRepository GetRepository(string repositoryName)
		{
			if (repositoryName == null)
			{
				throw new ArgumentNullException("repositoryName");
			}
			ILoggerRepository result;
			lock (this)
			{
				ILoggerRepository loggerRepository = this.m_name2repositoryMap[repositoryName] as ILoggerRepository;
				if (loggerRepository == null)
				{
					throw new LogException("Repository [" + repositoryName + "] is NOT defined.");
				}
				result = loggerRepository;
			}
			return result;
		}

		// Token: 0x060002DF RID: 735 RVA: 0x0000CD2C File Offset: 0x0000BD2C
		public ILoggerRepository CreateRepository(Assembly repositoryAssembly, Type repositoryType)
		{
			return this.CreateRepository(repositoryAssembly, repositoryType, "log4net-default-repository", true);
		}

		// Token: 0x060002E0 RID: 736 RVA: 0x0000CD4C File Offset: 0x0000BD4C
		public ILoggerRepository CreateRepository(Assembly repositoryAssembly, Type repositoryType, string repositoryName, bool readAssemblyAttributes)
		{
			if (repositoryAssembly == null)
			{
				throw new ArgumentNullException("repositoryAssembly");
			}
			if (repositoryType == null)
			{
				repositoryType = this.m_defaultRepositoryType;
			}
			ILoggerRepository result;
			lock (this)
			{
				ILoggerRepository loggerRepository = this.m_assembly2repositoryMap[repositoryAssembly] as ILoggerRepository;
				if (loggerRepository == null)
				{
					LogLog.Debug(DefaultRepositorySelector.declaringType, "Creating repository for assembly [" + repositoryAssembly + "]");
					string text = repositoryName;
					Type type = repositoryType;
					if (readAssemblyAttributes)
					{
						this.GetInfoForAssembly(repositoryAssembly, ref text, ref type);
					}
					LogLog.Debug(DefaultRepositorySelector.declaringType, string.Concat(new object[]
					{
						"Assembly [",
						repositoryAssembly,
						"] using repository [",
						text,
						"] and repository type [",
						type,
						"]"
					}));
					loggerRepository = (this.m_name2repositoryMap[text] as ILoggerRepository);
					if (loggerRepository == null)
					{
						loggerRepository = this.CreateRepository(text, type);
						if (readAssemblyAttributes)
						{
							try
							{
								this.LoadAliases(repositoryAssembly, loggerRepository);
								this.LoadPlugins(repositoryAssembly, loggerRepository);
								this.ConfigureRepository(repositoryAssembly, loggerRepository);
							}
							catch (Exception exception)
							{
								LogLog.Error(DefaultRepositorySelector.declaringType, "Failed to configure repository [" + text + "] from assembly attributes.", exception);
							}
						}
					}
					else
					{
						LogLog.Debug(DefaultRepositorySelector.declaringType, string.Concat(new string[]
						{
							"repository [",
							text,
							"] already exists, using repository type [",
							loggerRepository.GetType().FullName,
							"]"
						}));
						if (readAssemblyAttributes)
						{
							try
							{
								this.LoadPlugins(repositoryAssembly, loggerRepository);
							}
							catch (Exception exception)
							{
								LogLog.Error(DefaultRepositorySelector.declaringType, "Failed to configure repository [" + text + "] from assembly attributes.", exception);
							}
						}
					}
					this.m_assembly2repositoryMap[repositoryAssembly] = loggerRepository;
				}
				result = loggerRepository;
			}
			return result;
		}

		// Token: 0x060002E1 RID: 737 RVA: 0x0000CFC4 File Offset: 0x0000BFC4
		public ILoggerRepository CreateRepository(string repositoryName, Type repositoryType)
		{
			if (repositoryName == null)
			{
				throw new ArgumentNullException("repositoryName");
			}
			if (repositoryType == null)
			{
				repositoryType = this.m_defaultRepositoryType;
			}
			ILoggerRepository result;
			lock (this)
			{
				ILoggerRepository loggerRepository = this.m_name2repositoryMap[repositoryName] as ILoggerRepository;
				if (loggerRepository != null)
				{
					throw new LogException("Repository [" + repositoryName + "] is already defined. Repositories cannot be redefined.");
				}
				ILoggerRepository loggerRepository2 = this.m_alias2repositoryMap[repositoryName] as ILoggerRepository;
				if (loggerRepository2 != null)
				{
					if (loggerRepository2.GetType() == repositoryType)
					{
						LogLog.Debug(DefaultRepositorySelector.declaringType, string.Concat(new string[]
						{
							"Aliasing repository [",
							repositoryName,
							"] to existing repository [",
							loggerRepository2.Name,
							"]"
						}));
						loggerRepository = loggerRepository2;
						this.m_name2repositoryMap[repositoryName] = loggerRepository;
					}
					else
					{
						LogLog.Error(DefaultRepositorySelector.declaringType, string.Concat(new string[]
						{
							"Failed to alias repository [",
							repositoryName,
							"] to existing repository [",
							loggerRepository2.Name,
							"]. Requested repository type [",
							repositoryType.FullName,
							"] is not compatible with existing type [",
							loggerRepository2.GetType().FullName,
							"]"
						}));
					}
				}
				if (loggerRepository == null)
				{
					LogLog.Debug(DefaultRepositorySelector.declaringType, string.Concat(new object[]
					{
						"Creating repository [",
						repositoryName,
						"] using type [",
						repositoryType,
						"]"
					}));
					loggerRepository = (ILoggerRepository)Activator.CreateInstance(repositoryType);
					loggerRepository.Name = repositoryName;
					this.m_name2repositoryMap[repositoryName] = loggerRepository;
					this.OnLoggerRepositoryCreatedEvent(loggerRepository);
				}
				result = loggerRepository;
			}
			return result;
		}

		// Token: 0x060002E2 RID: 738 RVA: 0x0000D1F8 File Offset: 0x0000C1F8
		public bool ExistsRepository(string repositoryName)
		{
			bool result;
			lock (this)
			{
				result = this.m_name2repositoryMap.ContainsKey(repositoryName);
			}
			return result;
		}

		// Token: 0x060002E3 RID: 739 RVA: 0x0000D248 File Offset: 0x0000C248
		public ILoggerRepository[] GetAllRepositories()
		{
			ILoggerRepository[] result;
			lock (this)
			{
				ICollection values = this.m_name2repositoryMap.Values;
				ILoggerRepository[] array = new ILoggerRepository[values.Count];
				values.CopyTo(array, 0);
				result = array;
			}
			return result;
		}

		// Token: 0x060002E4 RID: 740 RVA: 0x0000D2B0 File Offset: 0x0000C2B0
		public void AliasRepository(string repositoryAlias, ILoggerRepository repositoryTarget)
		{
			if (repositoryAlias == null)
			{
				throw new ArgumentNullException("repositoryAlias");
			}
			if (repositoryTarget == null)
			{
				throw new ArgumentNullException("repositoryTarget");
			}
			lock (this)
			{
				if (this.m_alias2repositoryMap.Contains(repositoryAlias))
				{
					if (repositoryTarget != (ILoggerRepository)this.m_alias2repositoryMap[repositoryAlias])
					{
						throw new InvalidOperationException(string.Concat(new string[]
						{
							"Repository [",
							repositoryAlias,
							"] is already aliased to repository [",
							((ILoggerRepository)this.m_alias2repositoryMap[repositoryAlias]).Name,
							"]. Aliases cannot be redefined."
						}));
					}
				}
				else if (this.m_name2repositoryMap.Contains(repositoryAlias))
				{
					if (repositoryTarget != (ILoggerRepository)this.m_name2repositoryMap[repositoryAlias])
					{
						throw new InvalidOperationException(string.Concat(new string[]
						{
							"Repository [",
							repositoryAlias,
							"] already exists and cannot be aliased to repository [",
							repositoryTarget.Name,
							"]."
						}));
					}
				}
				else
				{
					this.m_alias2repositoryMap[repositoryAlias] = repositoryTarget;
				}
			}
		}

		// Token: 0x060002E5 RID: 741 RVA: 0x0000D410 File Offset: 0x0000C410
		protected virtual void OnLoggerRepositoryCreatedEvent(ILoggerRepository repository)
		{
			LoggerRepositoryCreationEventHandler loggerRepositoryCreatedEvent = this.m_loggerRepositoryCreatedEvent;
			if (loggerRepositoryCreatedEvent != null)
			{
				loggerRepositoryCreatedEvent(this, new LoggerRepositoryCreationEventArgs(repository));
			}
		}

		// Token: 0x060002E6 RID: 742 RVA: 0x0000D440 File Offset: 0x0000C440
		private void GetInfoForAssembly(Assembly assembly, ref string repositoryName, ref Type repositoryType)
		{
			if (assembly == null)
			{
				throw new ArgumentNullException("assembly");
			}
			try
			{
				LogLog.Debug(DefaultRepositorySelector.declaringType, string.Concat(new string[]
				{
					"Assembly [",
					assembly.FullName,
					"] Loaded From [",
					SystemInfo.AssemblyLocationInfo(assembly),
					"]"
				}));
			}
			catch
			{
			}
			try
			{
				object[] customAttributes = Attribute.GetCustomAttributes(assembly, typeof(RepositoryAttribute), false);
				if (customAttributes == null || customAttributes.Length == 0)
				{
					LogLog.Debug(DefaultRepositorySelector.declaringType, "Assembly [" + assembly + "] does not have a RepositoryAttribute specified.");
				}
				else
				{
					if (customAttributes.Length > 1)
					{
						LogLog.Error(DefaultRepositorySelector.declaringType, "Assembly [" + assembly + "] has multiple log4net.Config.RepositoryAttribute assembly attributes. Only using first occurrence.");
					}
					RepositoryAttribute repositoryAttribute = customAttributes[0] as RepositoryAttribute;
					if (repositoryAttribute == null)
					{
						LogLog.Error(DefaultRepositorySelector.declaringType, "Assembly [" + assembly + "] has a RepositoryAttribute but it does not!.");
					}
					else
					{
						if (repositoryAttribute.Name != null)
						{
							repositoryName = repositoryAttribute.Name;
						}
						if (repositoryAttribute.RepositoryType != null)
						{
							if (typeof(ILoggerRepository).IsAssignableFrom(repositoryAttribute.RepositoryType))
							{
								repositoryType = repositoryAttribute.RepositoryType;
							}
							else
							{
								LogLog.Error(DefaultRepositorySelector.declaringType, "DefaultRepositorySelector: Repository Type [" + repositoryAttribute.RepositoryType + "] must implement the ILoggerRepository interface.");
							}
						}
					}
				}
			}
			catch (Exception exception)
			{
				LogLog.Error(DefaultRepositorySelector.declaringType, "Unhandled exception in GetInfoForAssembly", exception);
			}
		}

		// Token: 0x060002E7 RID: 743 RVA: 0x0000D62C File Offset: 0x0000C62C
		private void ConfigureRepository(Assembly assembly, ILoggerRepository repository)
		{
			if (assembly == null)
			{
				throw new ArgumentNullException("assembly");
			}
			if (repository == null)
			{
				throw new ArgumentNullException("repository");
			}
			object[] customAttributes = Attribute.GetCustomAttributes(assembly, typeof(ConfiguratorAttribute), false);
			if (customAttributes != null && customAttributes.Length > 0)
			{
				Array.Sort<object>(customAttributes);
				foreach (ConfiguratorAttribute configuratorAttribute in customAttributes)
				{
					if (configuratorAttribute != null)
					{
						try
						{
							configuratorAttribute.Configure(assembly, repository);
						}
						catch (Exception exception)
						{
							LogLog.Error(DefaultRepositorySelector.declaringType, "Exception calling [" + configuratorAttribute.GetType().FullName + "] .Configure method.", exception);
						}
					}
				}
			}
			if (repository.Name == "log4net-default-repository")
			{
				string appSetting = SystemInfo.GetAppSetting("log4net.Config");
				if (appSetting != null && appSetting.Length > 0)
				{
					string text = null;
					try
					{
						text = SystemInfo.ApplicationBaseDirectory;
					}
					catch (Exception exception)
					{
						LogLog.Warn(DefaultRepositorySelector.declaringType, "Exception getting ApplicationBaseDirectory. appSettings log4net.Config path [" + appSetting + "] will be treated as an absolute URI", exception);
					}
					string text2 = appSetting;
					if (text != null)
					{
						text2 = Path.Combine(text, appSetting);
					}
					bool flag = false;
					bool.TryParse(SystemInfo.GetAppSetting("log4net.Config.Watch"), out flag);
					if (flag)
					{
						FileInfo configFile = null;
						try
						{
							configFile = new FileInfo(text2);
						}
						catch (Exception exception)
						{
							LogLog.Error(DefaultRepositorySelector.declaringType, "DefaultRepositorySelector: Exception while parsing log4net.Config file physical path [" + text2 + "]", exception);
						}
						try
						{
							LogLog.Debug(DefaultRepositorySelector.declaringType, "Loading and watching configuration for default repository from AppSettings specified Config path [" + text2 + "]");
							XmlConfigurator.ConfigureAndWatch(repository, configFile);
						}
						catch (Exception exception)
						{
							LogLog.Error(DefaultRepositorySelector.declaringType, "DefaultRepositorySelector: Exception calling XmlConfigurator.ConfigureAndWatch method with ConfigFilePath [" + text2 + "]", exception);
						}
					}
					else
					{
						Uri uri = null;
						try
						{
							uri = new Uri(text2);
						}
						catch (Exception exception)
						{
							LogLog.Error(DefaultRepositorySelector.declaringType, "Exception while parsing log4net.Config file path [" + appSetting + "]", exception);
						}
						if (uri != null)
						{
							LogLog.Debug(DefaultRepositorySelector.declaringType, "Loading configuration for default repository from AppSettings specified Config URI [" + uri.ToString() + "]");
							try
							{
								XmlConfigurator.Configure(repository, uri);
							}
							catch (Exception exception)
							{
								LogLog.Error(DefaultRepositorySelector.declaringType, "Exception calling XmlConfigurator.Configure method with ConfigUri [" + uri + "]", exception);
							}
						}
					}
				}
			}
		}

		// Token: 0x060002E8 RID: 744 RVA: 0x0000D930 File Offset: 0x0000C930
		private void LoadPlugins(Assembly assembly, ILoggerRepository repository)
		{
			if (assembly == null)
			{
				throw new ArgumentNullException("assembly");
			}
			if (repository == null)
			{
				throw new ArgumentNullException("repository");
			}
			object[] customAttributes = Attribute.GetCustomAttributes(assembly, typeof(PluginAttribute), false);
			if (customAttributes != null && customAttributes.Length > 0)
			{
				foreach (IPluginFactory pluginFactory in customAttributes)
				{
					try
					{
						repository.PluginMap.Add(pluginFactory.CreatePlugin());
					}
					catch (Exception exception)
					{
						LogLog.Error(DefaultRepositorySelector.declaringType, "Failed to create plugin. Attribute [" + pluginFactory.ToString() + "]", exception);
					}
				}
			}
		}

		// Token: 0x060002E9 RID: 745 RVA: 0x0000DA0C File Offset: 0x0000CA0C
		private void LoadAliases(Assembly assembly, ILoggerRepository repository)
		{
			if (assembly == null)
			{
				throw new ArgumentNullException("assembly");
			}
			if (repository == null)
			{
				throw new ArgumentNullException("repository");
			}
			object[] customAttributes = Attribute.GetCustomAttributes(assembly, typeof(AliasRepositoryAttribute), false);
			if (customAttributes != null && customAttributes.Length > 0)
			{
				foreach (AliasRepositoryAttribute aliasRepositoryAttribute in customAttributes)
				{
					try
					{
						this.AliasRepository(aliasRepositoryAttribute.Name, repository);
					}
					catch (Exception exception)
					{
						LogLog.Error(DefaultRepositorySelector.declaringType, "Failed to alias repository [" + aliasRepositoryAttribute.Name + "]", exception);
					}
				}
			}
		}

		// Token: 0x14000005 RID: 5
		// (add) Token: 0x060002EA RID: 746 RVA: 0x0000DAE4 File Offset: 0x0000CAE4
		// (remove) Token: 0x060002EB RID: 747 RVA: 0x0000DB20 File Offset: 0x0000CB20
		private event LoggerRepositoryCreationEventHandler m_loggerRepositoryCreatedEvent;

		// Token: 0x0400015B RID: 347
		private const string DefaultRepositoryName = "log4net-default-repository";

		// Token: 0x0400015C RID: 348
		private static readonly Type declaringType = typeof(DefaultRepositorySelector);

		// Token: 0x0400015D RID: 349
		private readonly Hashtable m_name2repositoryMap = new Hashtable();

		// Token: 0x0400015E RID: 350
		private readonly Hashtable m_assembly2repositoryMap = new Hashtable();

		// Token: 0x0400015F RID: 351
		private readonly Hashtable m_alias2repositoryMap = new Hashtable();

		// Token: 0x04000160 RID: 352
		private readonly Type m_defaultRepositoryType;
	}
}
