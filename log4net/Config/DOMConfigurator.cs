using System;
using System.IO;
using System.Reflection;
using System.Xml;
using log4net.Repository;

namespace log4net.Config
{
	// Token: 0x0200004D RID: 77
	[Obsolete("Use XmlConfigurator instead of DOMConfigurator")]
	public sealed class DOMConfigurator
	{
		// Token: 0x06000284 RID: 644 RVA: 0x0000B0D9 File Offset: 0x0000A0D9
		private DOMConfigurator()
		{
		}

		// Token: 0x06000285 RID: 645 RVA: 0x0000B0E4 File Offset: 0x0000A0E4
		[Obsolete("Use XmlConfigurator.Configure instead of DOMConfigurator.Configure")]
		public static void Configure()
		{
			XmlConfigurator.Configure(LogManager.GetRepository(Assembly.GetCallingAssembly()));
		}

		// Token: 0x06000286 RID: 646 RVA: 0x0000B0F7 File Offset: 0x0000A0F7
		[Obsolete("Use XmlConfigurator.Configure instead of DOMConfigurator.Configure")]
		public static void Configure(ILoggerRepository repository)
		{
			XmlConfigurator.Configure(repository);
		}

		// Token: 0x06000287 RID: 647 RVA: 0x0000B101 File Offset: 0x0000A101
		[Obsolete("Use XmlConfigurator.Configure instead of DOMConfigurator.Configure")]
		public static void Configure(XmlElement element)
		{
			XmlConfigurator.Configure(LogManager.GetRepository(Assembly.GetCallingAssembly()), element);
		}

		// Token: 0x06000288 RID: 648 RVA: 0x0000B115 File Offset: 0x0000A115
		[Obsolete("Use XmlConfigurator.Configure instead of DOMConfigurator.Configure")]
		public static void Configure(ILoggerRepository repository, XmlElement element)
		{
			XmlConfigurator.Configure(repository, element);
		}

		// Token: 0x06000289 RID: 649 RVA: 0x0000B120 File Offset: 0x0000A120
		[Obsolete("Use XmlConfigurator.Configure instead of DOMConfigurator.Configure")]
		public static void Configure(FileInfo configFile)
		{
			XmlConfigurator.Configure(LogManager.GetRepository(Assembly.GetCallingAssembly()), configFile);
		}

		// Token: 0x0600028A RID: 650 RVA: 0x0000B134 File Offset: 0x0000A134
		[Obsolete("Use XmlConfigurator.Configure instead of DOMConfigurator.Configure")]
		public static void Configure(Stream configStream)
		{
			XmlConfigurator.Configure(LogManager.GetRepository(Assembly.GetCallingAssembly()), configStream);
		}

		// Token: 0x0600028B RID: 651 RVA: 0x0000B148 File Offset: 0x0000A148
		[Obsolete("Use XmlConfigurator.Configure instead of DOMConfigurator.Configure")]
		public static void Configure(ILoggerRepository repository, FileInfo configFile)
		{
			XmlConfigurator.Configure(repository, configFile);
		}

		// Token: 0x0600028C RID: 652 RVA: 0x0000B153 File Offset: 0x0000A153
		[Obsolete("Use XmlConfigurator.Configure instead of DOMConfigurator.Configure")]
		public static void Configure(ILoggerRepository repository, Stream configStream)
		{
			XmlConfigurator.Configure(repository, configStream);
		}

		// Token: 0x0600028D RID: 653 RVA: 0x0000B15E File Offset: 0x0000A15E
		[Obsolete("Use XmlConfigurator.ConfigureAndWatch instead of DOMConfigurator.ConfigureAndWatch")]
		public static void ConfigureAndWatch(FileInfo configFile)
		{
			XmlConfigurator.ConfigureAndWatch(LogManager.GetRepository(Assembly.GetCallingAssembly()), configFile);
		}

		// Token: 0x0600028E RID: 654 RVA: 0x0000B172 File Offset: 0x0000A172
		[Obsolete("Use XmlConfigurator.ConfigureAndWatch instead of DOMConfigurator.ConfigureAndWatch")]
		public static void ConfigureAndWatch(ILoggerRepository repository, FileInfo configFile)
		{
			XmlConfigurator.ConfigureAndWatch(repository, configFile);
		}
	}
}
