using System;
using System.Runtime.Remoting;
using System.Security;
using log4net.Appender;
using log4net.Core;
using log4net.Repository;
using log4net.Util;

namespace log4net.Plugin
{
	// Token: 0x020000C5 RID: 197
	public class RemoteLoggingServerPlugin : PluginSkeleton
	{
		// Token: 0x060005B7 RID: 1463 RVA: 0x0001665A File Offset: 0x0001565A
		public RemoteLoggingServerPlugin() : base("RemoteLoggingServerPlugin:Unset URI")
		{
		}

		// Token: 0x060005B8 RID: 1464 RVA: 0x0001666A File Offset: 0x0001566A
		public RemoteLoggingServerPlugin(string sinkUri) : base("RemoteLoggingServerPlugin:" + sinkUri)
		{
			this.m_sinkUri = sinkUri;
		}

		// Token: 0x17000136 RID: 310
		// (get) Token: 0x060005B9 RID: 1465 RVA: 0x00016688 File Offset: 0x00015688
		// (set) Token: 0x060005BA RID: 1466 RVA: 0x000166A0 File Offset: 0x000156A0
		public virtual string SinkUri
		{
			get
			{
				return this.m_sinkUri;
			}
			set
			{
				this.m_sinkUri = value;
			}
		}

		// Token: 0x060005BB RID: 1467 RVA: 0x000166AC File Offset: 0x000156AC
		[SecuritySafeCritical]
		public override void Attach(ILoggerRepository repository)
		{
			base.Attach(repository);
			this.m_sink = new RemoteLoggingServerPlugin.RemoteLoggingSinkImpl(repository);
			try
			{
				RemotingServices.Marshal(this.m_sink, this.m_sinkUri, typeof(RemotingAppender.IRemoteLoggingSink));
			}
			catch (Exception exception)
			{
				LogLog.Error(RemoteLoggingServerPlugin.declaringType, "Failed to Marshal remoting sink", exception);
			}
		}

		// Token: 0x060005BC RID: 1468 RVA: 0x00016718 File Offset: 0x00015718
		[SecuritySafeCritical]
		public override void Shutdown()
		{
			RemotingServices.Disconnect(this.m_sink);
			this.m_sink = null;
			base.Shutdown();
		}

		// Token: 0x04000248 RID: 584
		private RemoteLoggingServerPlugin.RemoteLoggingSinkImpl m_sink;

		// Token: 0x04000249 RID: 585
		private string m_sinkUri;

		// Token: 0x0400024A RID: 586
		private static readonly Type declaringType = typeof(RemoteLoggingServerPlugin);

		// Token: 0x020000C6 RID: 198
		private class RemoteLoggingSinkImpl : MarshalByRefObject, RemotingAppender.IRemoteLoggingSink
		{
			// Token: 0x060005BE RID: 1470 RVA: 0x00016746 File Offset: 0x00015746
			public RemoteLoggingSinkImpl(ILoggerRepository repository)
			{
				this.m_repository = repository;
			}

			// Token: 0x060005BF RID: 1471 RVA: 0x00016758 File Offset: 0x00015758
			public void LogEvents(LoggingEvent[] events)
			{
				if (events != null)
				{
					foreach (LoggingEvent loggingEvent in events)
					{
						if (loggingEvent != null)
						{
							this.m_repository.Log(loggingEvent);
						}
					}
				}
			}

			// Token: 0x060005C0 RID: 1472 RVA: 0x000167A4 File Offset: 0x000157A4
			[SecurityCritical]
			public override object InitializeLifetimeService()
			{
				return null;
			}

			// Token: 0x0400024B RID: 587
			private readonly ILoggerRepository m_repository;
		}
	}
}
