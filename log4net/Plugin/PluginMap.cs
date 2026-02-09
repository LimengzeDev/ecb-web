using System;
using System.Collections;
using log4net.Repository;

namespace log4net.Plugin
{
	// Token: 0x020000C3 RID: 195
	public sealed class PluginMap
	{
		// Token: 0x060005AB RID: 1451 RVA: 0x00016404 File Offset: 0x00015404
		public PluginMap(ILoggerRepository repository)
		{
			this.m_repository = repository;
		}

		// Token: 0x17000132 RID: 306
		public IPlugin this[string name]
		{
			get
			{
				if (name == null)
				{
					throw new ArgumentNullException("name");
				}
				IPlugin result;
				lock (this)
				{
					result = (IPlugin)this.m_mapName2Plugin[name];
				}
				return result;
			}
		}

		// Token: 0x17000133 RID: 307
		// (get) Token: 0x060005AD RID: 1453 RVA: 0x00016490 File Offset: 0x00015490
		public PluginCollection AllPlugins
		{
			get
			{
				PluginCollection result;
				lock (this)
				{
					result = new PluginCollection(this.m_mapName2Plugin.Values);
				}
				return result;
			}
		}

		// Token: 0x060005AE RID: 1454 RVA: 0x000164E4 File Offset: 0x000154E4
		public void Add(IPlugin plugin)
		{
			if (plugin == null)
			{
				throw new ArgumentNullException("plugin");
			}
			IPlugin plugin2 = null;
			lock (this)
			{
				plugin2 = (this.m_mapName2Plugin[plugin.Name] as IPlugin);
				this.m_mapName2Plugin[plugin.Name] = plugin;
			}
			if (plugin2 != null)
			{
				plugin2.Shutdown();
			}
			plugin.Attach(this.m_repository);
		}

		// Token: 0x060005AF RID: 1455 RVA: 0x00016588 File Offset: 0x00015588
		public void Remove(IPlugin plugin)
		{
			if (plugin == null)
			{
				throw new ArgumentNullException("plugin");
			}
			lock (this)
			{
				this.m_mapName2Plugin.Remove(plugin.Name);
			}
		}

		// Token: 0x04000244 RID: 580
		private readonly Hashtable m_mapName2Plugin = new Hashtable();

		// Token: 0x04000245 RID: 581
		private readonly ILoggerRepository m_repository;
	}
}
