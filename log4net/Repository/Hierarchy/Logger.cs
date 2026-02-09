using System;
using System.Security;
using log4net.Appender;
using log4net.Core;
using log4net.Util;

namespace log4net.Repository.Hierarchy
{
	// Token: 0x020000CA RID: 202
	public abstract class Logger : IAppenderAttachable, ILogger
	{
		// Token: 0x060005C6 RID: 1478 RVA: 0x0001682C File Offset: 0x0001582C
		protected Logger(string name)
		{
			this.m_name = string.Intern(name);
		}

		// Token: 0x17000138 RID: 312
		// (get) Token: 0x060005C7 RID: 1479 RVA: 0x00016858 File Offset: 0x00015858
		// (set) Token: 0x060005C8 RID: 1480 RVA: 0x00016870 File Offset: 0x00015870
		public virtual Logger Parent
		{
			get
			{
				return this.m_parent;
			}
			set
			{
				this.m_parent = value;
			}
		}

		// Token: 0x17000139 RID: 313
		// (get) Token: 0x060005C9 RID: 1481 RVA: 0x0001687C File Offset: 0x0001587C
		// (set) Token: 0x060005CA RID: 1482 RVA: 0x00016894 File Offset: 0x00015894
		public virtual bool Additivity
		{
			get
			{
				return this.m_additive;
			}
			set
			{
				this.m_additive = value;
			}
		}

		// Token: 0x1700013A RID: 314
		// (get) Token: 0x060005CB RID: 1483 RVA: 0x000168A0 File Offset: 0x000158A0
		public virtual Level EffectiveLevel
		{
			get
			{
				for (Logger logger = this; logger != null; logger = logger.m_parent)
				{
					Level level = logger.m_level;
					if (level != null)
					{
						return level;
					}
				}
				return null;
			}
		}

		// Token: 0x1700013B RID: 315
		// (get) Token: 0x060005CC RID: 1484 RVA: 0x000168E0 File Offset: 0x000158E0
		// (set) Token: 0x060005CD RID: 1485 RVA: 0x000168F8 File Offset: 0x000158F8
		public virtual Hierarchy Hierarchy
		{
			get
			{
				return this.m_hierarchy;
			}
			set
			{
				this.m_hierarchy = value;
			}
		}

		// Token: 0x1700013C RID: 316
		// (get) Token: 0x060005CE RID: 1486 RVA: 0x00016904 File Offset: 0x00015904
		// (set) Token: 0x060005CF RID: 1487 RVA: 0x0001691C File Offset: 0x0001591C
		public virtual Level Level
		{
			get
			{
				return this.m_level;
			}
			set
			{
				this.m_level = value;
			}
		}

		// Token: 0x060005D0 RID: 1488 RVA: 0x00016928 File Offset: 0x00015928
		public virtual void AddAppender(IAppender newAppender)
		{
			if (newAppender == null)
			{
				throw new ArgumentNullException("newAppender");
			}
			this.m_appenderLock.AcquireWriterLock();
			try
			{
				if (this.m_appenderAttachedImpl == null)
				{
					this.m_appenderAttachedImpl = new AppenderAttachedImpl();
				}
				this.m_appenderAttachedImpl.AddAppender(newAppender);
			}
			finally
			{
				this.m_appenderLock.ReleaseWriterLock();
			}
		}

		// Token: 0x1700013D RID: 317
		// (get) Token: 0x060005D1 RID: 1489 RVA: 0x000169A8 File Offset: 0x000159A8
		public virtual AppenderCollection Appenders
		{
			get
			{
				this.m_appenderLock.AcquireReaderLock();
				AppenderCollection result;
				try
				{
					if (this.m_appenderAttachedImpl == null)
					{
						result = AppenderCollection.EmptyCollection;
					}
					else
					{
						result = this.m_appenderAttachedImpl.Appenders;
					}
				}
				finally
				{
					this.m_appenderLock.ReleaseReaderLock();
				}
				return result;
			}
		}

		// Token: 0x060005D2 RID: 1490 RVA: 0x00016A0C File Offset: 0x00015A0C
		public virtual IAppender GetAppender(string name)
		{
			this.m_appenderLock.AcquireReaderLock();
			IAppender result;
			try
			{
				if (this.m_appenderAttachedImpl == null || name == null)
				{
					result = null;
				}
				else
				{
					result = this.m_appenderAttachedImpl.GetAppender(name);
				}
			}
			finally
			{
				this.m_appenderLock.ReleaseReaderLock();
			}
			return result;
		}

		// Token: 0x060005D3 RID: 1491 RVA: 0x00016A74 File Offset: 0x00015A74
		public virtual void RemoveAllAppenders()
		{
			this.m_appenderLock.AcquireWriterLock();
			try
			{
				if (this.m_appenderAttachedImpl != null)
				{
					this.m_appenderAttachedImpl.RemoveAllAppenders();
					this.m_appenderAttachedImpl = null;
				}
			}
			finally
			{
				this.m_appenderLock.ReleaseWriterLock();
			}
		}

		// Token: 0x060005D4 RID: 1492 RVA: 0x00016AD4 File Offset: 0x00015AD4
		public virtual IAppender RemoveAppender(IAppender appender)
		{
			this.m_appenderLock.AcquireWriterLock();
			try
			{
				if (appender != null && this.m_appenderAttachedImpl != null)
				{
					return this.m_appenderAttachedImpl.RemoveAppender(appender);
				}
			}
			finally
			{
				this.m_appenderLock.ReleaseWriterLock();
			}
			return null;
		}

		// Token: 0x060005D5 RID: 1493 RVA: 0x00016B3C File Offset: 0x00015B3C
		public virtual IAppender RemoveAppender(string name)
		{
			this.m_appenderLock.AcquireWriterLock();
			try
			{
				if (name != null && this.m_appenderAttachedImpl != null)
				{
					return this.m_appenderAttachedImpl.RemoveAppender(name);
				}
			}
			finally
			{
				this.m_appenderLock.ReleaseWriterLock();
			}
			return null;
		}

		// Token: 0x1700013E RID: 318
		// (get) Token: 0x060005D6 RID: 1494 RVA: 0x00016BA4 File Offset: 0x00015BA4
		public virtual string Name
		{
			get
			{
				return this.m_name;
			}
		}

		// Token: 0x060005D7 RID: 1495 RVA: 0x00016BBC File Offset: 0x00015BBC
		public virtual void Log(Type callerStackBoundaryDeclaringType, Level level, object message, Exception exception)
		{
			try
			{
				if (this.IsEnabledFor(level))
				{
					this.ForcedLog((callerStackBoundaryDeclaringType != null) ? callerStackBoundaryDeclaringType : Logger.declaringType, level, message, exception);
				}
			}
			catch (Exception exception2)
			{
				LogLog.Error(Logger.declaringType, "Exception while logging", exception2);
			}
		}

		// Token: 0x060005D8 RID: 1496 RVA: 0x00016C24 File Offset: 0x00015C24
		public virtual void Log(LoggingEvent logEvent)
		{
			try
			{
				if (logEvent != null)
				{
					if (this.IsEnabledFor(logEvent.Level))
					{
						this.ForcedLog(logEvent);
					}
				}
			}
			catch (Exception exception)
			{
				LogLog.Error(Logger.declaringType, "Exception while logging", exception);
			}
		}

		// Token: 0x060005D9 RID: 1497 RVA: 0x00016C84 File Offset: 0x00015C84
		public virtual bool IsEnabledFor(Level level)
		{
			try
			{
				if (level != null)
				{
					if (this.m_hierarchy.IsDisabled(level))
					{
						return false;
					}
					return level >= this.EffectiveLevel;
				}
			}
			catch (Exception exception)
			{
				LogLog.Error(Logger.declaringType, "Exception while logging", exception);
			}
			return false;
		}

		// Token: 0x1700013F RID: 319
		// (get) Token: 0x060005DA RID: 1498 RVA: 0x00016CFC File Offset: 0x00015CFC
		public ILoggerRepository Repository
		{
			get
			{
				return this.m_hierarchy;
			}
		}

		// Token: 0x060005DB RID: 1499 RVA: 0x00016D14 File Offset: 0x00015D14
		protected virtual void CallAppenders(LoggingEvent loggingEvent)
		{
			if (loggingEvent == null)
			{
				throw new ArgumentNullException("loggingEvent");
			}
			int num = 0;
			for (Logger logger = this; logger != null; logger = logger.m_parent)
			{
				if (logger.m_appenderAttachedImpl != null)
				{
					logger.m_appenderLock.AcquireReaderLock();
					try
					{
						if (logger.m_appenderAttachedImpl != null)
						{
							num += logger.m_appenderAttachedImpl.AppendLoopOnAppenders(loggingEvent);
						}
					}
					finally
					{
						logger.m_appenderLock.ReleaseReaderLock();
					}
				}
				if (!logger.m_additive)
				{
					break;
				}
			}
			if (!this.m_hierarchy.EmittedNoAppenderWarning && num == 0)
			{
				LogLog.Debug(Logger.declaringType, string.Concat(new string[]
				{
					"No appenders could be found for logger [",
					this.Name,
					"] repository [",
					this.Repository.Name,
					"]"
				}));
				LogLog.Debug(Logger.declaringType, "Please initialize the log4net system properly.");
				try
				{
					LogLog.Debug(Logger.declaringType, "    Current AppDomain context information: ");
					LogLog.Debug(Logger.declaringType, "       BaseDirectory   : " + SystemInfo.ApplicationBaseDirectory);
					LogLog.Debug(Logger.declaringType, "       FriendlyName    : " + AppDomain.CurrentDomain.FriendlyName);
					LogLog.Debug(Logger.declaringType, "       DynamicDirectory: " + AppDomain.CurrentDomain.DynamicDirectory);
				}
				catch (SecurityException)
				{
				}
				this.m_hierarchy.EmittedNoAppenderWarning = true;
			}
		}

		// Token: 0x060005DC RID: 1500 RVA: 0x00016EC0 File Offset: 0x00015EC0
		public virtual void CloseNestedAppenders()
		{
			this.m_appenderLock.AcquireWriterLock();
			try
			{
				if (this.m_appenderAttachedImpl != null)
				{
					AppenderCollection appenders = this.m_appenderAttachedImpl.Appenders;
					foreach (IAppender appender in appenders)
					{
						if (appender is IAppenderAttachable)
						{
							appender.Close();
						}
					}
				}
			}
			finally
			{
				this.m_appenderLock.ReleaseWriterLock();
			}
		}

		// Token: 0x060005DD RID: 1501 RVA: 0x00016F78 File Offset: 0x00015F78
		public virtual void Log(Level level, object message, Exception exception)
		{
			if (this.IsEnabledFor(level))
			{
				this.ForcedLog(Logger.declaringType, level, message, exception);
			}
		}

		// Token: 0x060005DE RID: 1502 RVA: 0x00016FA5 File Offset: 0x00015FA5
		protected virtual void ForcedLog(Type callerStackBoundaryDeclaringType, Level level, object message, Exception exception)
		{
			this.CallAppenders(new LoggingEvent(callerStackBoundaryDeclaringType, this.Hierarchy, this.Name, level, message, exception));
		}

		// Token: 0x060005DF RID: 1503 RVA: 0x00016FC5 File Offset: 0x00015FC5
		protected virtual void ForcedLog(LoggingEvent logEvent)
		{
			logEvent.EnsureRepository(this.Hierarchy);
			this.CallAppenders(logEvent);
		}

		// Token: 0x0400024D RID: 589
		private static readonly Type declaringType = typeof(Logger);

		// Token: 0x0400024E RID: 590
		private readonly string m_name;

		// Token: 0x0400024F RID: 591
		private Level m_level;

		// Token: 0x04000250 RID: 592
		private Logger m_parent;

		// Token: 0x04000251 RID: 593
		private Hierarchy m_hierarchy;

		// Token: 0x04000252 RID: 594
		private AppenderAttachedImpl m_appenderAttachedImpl;

		// Token: 0x04000253 RID: 595
		private bool m_additive = true;

		// Token: 0x04000254 RID: 596
		private readonly ReaderWriterLock m_appenderLock = new ReaderWriterLock();
	}
}
