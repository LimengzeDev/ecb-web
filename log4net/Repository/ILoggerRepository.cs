using System;
using System.Collections;
using log4net.Appender;
using log4net.Core;
using log4net.ObjectRenderer;
using log4net.Plugin;
using log4net.Util;

namespace log4net.Repository
{
	// Token: 0x020000CE RID: 206
	public interface ILoggerRepository
	{
		// Token: 0x17000141 RID: 321
		// (get) Token: 0x060005E8 RID: 1512
		// (set) Token: 0x060005E9 RID: 1513
		string Name { get; set; }

		// Token: 0x17000142 RID: 322
		// (get) Token: 0x060005EA RID: 1514
		RendererMap RendererMap { get; }

		// Token: 0x17000143 RID: 323
		// (get) Token: 0x060005EB RID: 1515
		PluginMap PluginMap { get; }

		// Token: 0x17000144 RID: 324
		// (get) Token: 0x060005EC RID: 1516
		LevelMap LevelMap { get; }

		// Token: 0x17000145 RID: 325
		// (get) Token: 0x060005ED RID: 1517
		// (set) Token: 0x060005EE RID: 1518
		Level Threshold { get; set; }

		// Token: 0x060005EF RID: 1519
		ILogger Exists(string name);

		// Token: 0x060005F0 RID: 1520
		ILogger[] GetCurrentLoggers();

		// Token: 0x060005F1 RID: 1521
		ILogger GetLogger(string name);

		// Token: 0x060005F2 RID: 1522
		void Shutdown();

		// Token: 0x060005F3 RID: 1523
		void ResetConfiguration();

		// Token: 0x060005F4 RID: 1524
		void Log(LoggingEvent logEvent);

		// Token: 0x17000146 RID: 326
		// (get) Token: 0x060005F5 RID: 1525
		// (set) Token: 0x060005F6 RID: 1526
		bool Configured { get; set; }

		// Token: 0x17000147 RID: 327
		// (get) Token: 0x060005F7 RID: 1527
		// (set) Token: 0x060005F8 RID: 1528
		ICollection ConfigurationMessages { get; set; }

		// Token: 0x14000006 RID: 6
		// (add) Token: 0x060005F9 RID: 1529
		// (remove) Token: 0x060005FA RID: 1530
		event LoggerRepositoryShutdownEventHandler ShutdownEvent;

		// Token: 0x14000007 RID: 7
		// (add) Token: 0x060005FB RID: 1531
		// (remove) Token: 0x060005FC RID: 1532
		event LoggerRepositoryConfigurationResetEventHandler ConfigurationReset;

		// Token: 0x14000008 RID: 8
		// (add) Token: 0x060005FD RID: 1533
		// (remove) Token: 0x060005FE RID: 1534
		event LoggerRepositoryConfigurationChangedEventHandler ConfigurationChanged;

		// Token: 0x17000148 RID: 328
		// (get) Token: 0x060005FF RID: 1535
		PropertiesDictionary Properties { get; }

		// Token: 0x06000600 RID: 1536
		IAppender[] GetAppenders();
	}
}
