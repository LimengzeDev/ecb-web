using System;
using System.Collections;
using log4net.Appender;
using log4net.Core;
using log4net.ObjectRenderer;
using log4net.Plugin;
using log4net.Util;

namespace log4net.Repository
{
	// Token: 0x020000CF RID: 207
	public abstract class LoggerRepositorySkeleton : ILoggerRepository
	{
		// Token: 0x14000009 RID: 9
		// (add) Token: 0x06000601 RID: 1537 RVA: 0x00017024 File Offset: 0x00016024
		// (remove) Token: 0x06000602 RID: 1538 RVA: 0x00017060 File Offset: 0x00016060
		private event LoggerRepositoryShutdownEventHandler m_shutdownEvent;

		// Token: 0x1400000A RID: 10
		// (add) Token: 0x06000603 RID: 1539 RVA: 0x0001709C File Offset: 0x0001609C
		// (remove) Token: 0x06000604 RID: 1540 RVA: 0x000170D8 File Offset: 0x000160D8
		private event LoggerRepositoryConfigurationResetEventHandler m_configurationResetEvent;

		// Token: 0x1400000B RID: 11
		// (add) Token: 0x06000605 RID: 1541 RVA: 0x00017114 File Offset: 0x00016114
		// (remove) Token: 0x06000606 RID: 1542 RVA: 0x00017150 File Offset: 0x00016150
		private event LoggerRepositoryConfigurationChangedEventHandler m_configurationChangedEvent;

		// Token: 0x06000607 RID: 1543 RVA: 0x0001718C File Offset: 0x0001618C
		protected LoggerRepositorySkeleton() : this(new PropertiesDictionary())
		{
		}

		// Token: 0x06000608 RID: 1544 RVA: 0x0001719C File Offset: 0x0001619C
		protected LoggerRepositorySkeleton(PropertiesDictionary properties)
		{
			this.m_properties = properties;
			this.m_rendererMap = new RendererMap();
			this.m_pluginMap = new PluginMap(this);
			this.m_levelMap = new LevelMap();
			this.m_configurationMessages = EmptyCollection.Instance;
			this.m_configured = false;
			this.AddBuiltinLevels();
			this.m_threshold = Level.All;
		}

		// Token: 0x17000149 RID: 329
		// (get) Token: 0x06000609 RID: 1545 RVA: 0x00017200 File Offset: 0x00016200
		// (set) Token: 0x0600060A RID: 1546 RVA: 0x00017218 File Offset: 0x00016218
		public virtual string Name
		{
			get
			{
				return this.m_name;
			}
			set
			{
				this.m_name = value;
			}
		}

		// Token: 0x1700014A RID: 330
		// (get) Token: 0x0600060B RID: 1547 RVA: 0x00017224 File Offset: 0x00016224
		// (set) Token: 0x0600060C RID: 1548 RVA: 0x0001723C File Offset: 0x0001623C
		public virtual Level Threshold
		{
			get
			{
				return this.m_threshold;
			}
			set
			{
				if (value != null)
				{
					this.m_threshold = value;
				}
				else
				{
					LogLog.Warn(LoggerRepositorySkeleton.declaringType, "LoggerRepositorySkeleton: Threshold cannot be set to null. Setting to ALL");
					this.m_threshold = Level.All;
				}
			}
		}

		// Token: 0x1700014B RID: 331
		// (get) Token: 0x0600060D RID: 1549 RVA: 0x00017280 File Offset: 0x00016280
		public virtual RendererMap RendererMap
		{
			get
			{
				return this.m_rendererMap;
			}
		}

		// Token: 0x1700014C RID: 332
		// (get) Token: 0x0600060E RID: 1550 RVA: 0x00017298 File Offset: 0x00016298
		public virtual PluginMap PluginMap
		{
			get
			{
				return this.m_pluginMap;
			}
		}

		// Token: 0x1700014D RID: 333
		// (get) Token: 0x0600060F RID: 1551 RVA: 0x000172B0 File Offset: 0x000162B0
		public virtual LevelMap LevelMap
		{
			get
			{
				return this.m_levelMap;
			}
		}

		// Token: 0x06000610 RID: 1552
		public abstract ILogger Exists(string name);

		// Token: 0x06000611 RID: 1553
		public abstract ILogger[] GetCurrentLoggers();

		// Token: 0x06000612 RID: 1554
		public abstract ILogger GetLogger(string name);

		// Token: 0x06000613 RID: 1555 RVA: 0x000172C8 File Offset: 0x000162C8
		public virtual void Shutdown()
		{
			foreach (IPlugin plugin in this.PluginMap.AllPlugins)
			{
				plugin.Shutdown();
			}
			this.OnShutdown(null);
		}

		// Token: 0x06000614 RID: 1556 RVA: 0x00017338 File Offset: 0x00016338
		public virtual void ResetConfiguration()
		{
			this.m_rendererMap.Clear();
			this.m_levelMap.Clear();
			this.m_configurationMessages = EmptyCollection.Instance;
			this.AddBuiltinLevels();
			this.Configured = false;
			this.OnConfigurationReset(null);
		}

		// Token: 0x06000615 RID: 1557
		public abstract void Log(LoggingEvent logEvent);

		// Token: 0x1700014E RID: 334
		// (get) Token: 0x06000616 RID: 1558 RVA: 0x00017378 File Offset: 0x00016378
		// (set) Token: 0x06000617 RID: 1559 RVA: 0x00017390 File Offset: 0x00016390
		public virtual bool Configured
		{
			get
			{
				return this.m_configured;
			}
			set
			{
				this.m_configured = value;
			}
		}

		// Token: 0x1700014F RID: 335
		// (get) Token: 0x06000618 RID: 1560 RVA: 0x0001739C File Offset: 0x0001639C
		// (set) Token: 0x06000619 RID: 1561 RVA: 0x000173B4 File Offset: 0x000163B4
		public virtual ICollection ConfigurationMessages
		{
			get
			{
				return this.m_configurationMessages;
			}
			set
			{
				this.m_configurationMessages = value;
			}
		}

		// Token: 0x1400000C RID: 12
		// (add) Token: 0x0600061A RID: 1562 RVA: 0x000173BE File Offset: 0x000163BE
		// (remove) Token: 0x0600061B RID: 1563 RVA: 0x000173C9 File Offset: 0x000163C9
		public event LoggerRepositoryShutdownEventHandler ShutdownEvent
		{
			add
			{
				this.m_shutdownEvent += value;
			}
			remove
			{
				this.m_shutdownEvent -= value;
			}
		}

		// Token: 0x1400000D RID: 13
		// (add) Token: 0x0600061C RID: 1564 RVA: 0x000173D4 File Offset: 0x000163D4
		// (remove) Token: 0x0600061D RID: 1565 RVA: 0x000173DF File Offset: 0x000163DF
		public event LoggerRepositoryConfigurationResetEventHandler ConfigurationReset
		{
			add
			{
				this.m_configurationResetEvent += value;
			}
			remove
			{
				this.m_configurationResetEvent -= value;
			}
		}

		// Token: 0x1400000E RID: 14
		// (add) Token: 0x0600061E RID: 1566 RVA: 0x000173EA File Offset: 0x000163EA
		// (remove) Token: 0x0600061F RID: 1567 RVA: 0x000173F5 File Offset: 0x000163F5
		public event LoggerRepositoryConfigurationChangedEventHandler ConfigurationChanged
		{
			add
			{
				this.m_configurationChangedEvent += value;
			}
			remove
			{
				this.m_configurationChangedEvent -= value;
			}
		}

		// Token: 0x17000150 RID: 336
		// (get) Token: 0x06000620 RID: 1568 RVA: 0x00017400 File Offset: 0x00016400
		public PropertiesDictionary Properties
		{
			get
			{
				return this.m_properties;
			}
		}

		// Token: 0x06000621 RID: 1569
		public abstract IAppender[] GetAppenders();

		// Token: 0x06000622 RID: 1570 RVA: 0x00017418 File Offset: 0x00016418
		private void AddBuiltinLevels()
		{
			this.m_levelMap.Add(Level.Off);
			this.m_levelMap.Add(Level.Emergency);
			this.m_levelMap.Add(Level.Fatal);
			this.m_levelMap.Add(Level.Alert);
			this.m_levelMap.Add(Level.Critical);
			this.m_levelMap.Add(Level.Severe);
			this.m_levelMap.Add(Level.Error);
			this.m_levelMap.Add(Level.Warn);
			this.m_levelMap.Add(Level.Notice);
			this.m_levelMap.Add(Level.Info);
			this.m_levelMap.Add(Level.Debug);
			this.m_levelMap.Add(Level.Fine);
			this.m_levelMap.Add(Level.Trace);
			this.m_levelMap.Add(Level.Finer);
			this.m_levelMap.Add(Level.Verbose);
			this.m_levelMap.Add(Level.Finest);
			this.m_levelMap.Add(Level.All);
		}

		// Token: 0x06000623 RID: 1571 RVA: 0x00017548 File Offset: 0x00016548
		public virtual void AddRenderer(Type typeToRender, IObjectRenderer rendererInstance)
		{
			if (typeToRender == null)
			{
				throw new ArgumentNullException("typeToRender");
			}
			if (rendererInstance == null)
			{
				throw new ArgumentNullException("rendererInstance");
			}
			this.m_rendererMap.Put(typeToRender, rendererInstance);
		}

		// Token: 0x06000624 RID: 1572 RVA: 0x00017598 File Offset: 0x00016598
		protected virtual void OnShutdown(EventArgs e)
		{
			if (e == null)
			{
				e = EventArgs.Empty;
			}
			LoggerRepositoryShutdownEventHandler shutdownEvent = this.m_shutdownEvent;
			if (shutdownEvent != null)
			{
				shutdownEvent(this, e);
			}
		}

		// Token: 0x06000625 RID: 1573 RVA: 0x000175D4 File Offset: 0x000165D4
		protected virtual void OnConfigurationReset(EventArgs e)
		{
			if (e == null)
			{
				e = EventArgs.Empty;
			}
			LoggerRepositoryConfigurationResetEventHandler configurationResetEvent = this.m_configurationResetEvent;
			if (configurationResetEvent != null)
			{
				configurationResetEvent(this, e);
			}
		}

		// Token: 0x06000626 RID: 1574 RVA: 0x00017610 File Offset: 0x00016610
		protected virtual void OnConfigurationChanged(EventArgs e)
		{
			if (e == null)
			{
				e = EventArgs.Empty;
			}
			LoggerRepositoryConfigurationChangedEventHandler configurationChangedEvent = this.m_configurationChangedEvent;
			if (configurationChangedEvent != null)
			{
				configurationChangedEvent(this, e);
			}
		}

		// Token: 0x06000627 RID: 1575 RVA: 0x0001764C File Offset: 0x0001664C
		public void RaiseConfigurationChanged(EventArgs e)
		{
			this.OnConfigurationChanged(e);
		}

		// Token: 0x04000256 RID: 598
		private string m_name;

		// Token: 0x04000257 RID: 599
		private RendererMap m_rendererMap;

		// Token: 0x04000258 RID: 600
		private PluginMap m_pluginMap;

		// Token: 0x04000259 RID: 601
		private LevelMap m_levelMap;

		// Token: 0x0400025A RID: 602
		private Level m_threshold;

		// Token: 0x0400025B RID: 603
		private bool m_configured;

		// Token: 0x0400025C RID: 604
		private ICollection m_configurationMessages;

		// Token: 0x04000260 RID: 608
		private PropertiesDictionary m_properties;

		// Token: 0x04000261 RID: 609
		private static readonly Type declaringType = typeof(LoggerRepositorySkeleton);
	}
}
