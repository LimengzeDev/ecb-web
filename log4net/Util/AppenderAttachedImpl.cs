using System;
using log4net.Appender;
using log4net.Core;

namespace log4net.Util
{
	// Token: 0x020000DD RID: 221
	public class AppenderAttachedImpl : IAppenderAttachable
	{
		// Token: 0x06000684 RID: 1668 RVA: 0x0001A140 File Offset: 0x00019140
		public int AppendLoopOnAppenders(LoggingEvent loggingEvent)
		{
			if (loggingEvent == null)
			{
				throw new ArgumentNullException("loggingEvent");
			}
			int result;
			if (this.m_appenderList == null)
			{
				result = 0;
			}
			else
			{
				if (this.m_appenderArray == null)
				{
					this.m_appenderArray = this.m_appenderList.ToArray();
				}
				foreach (IAppender appender in this.m_appenderArray)
				{
					try
					{
						appender.DoAppend(loggingEvent);
					}
					catch (Exception exception)
					{
						LogLog.Error(AppenderAttachedImpl.declaringType, "Failed to append to appender [" + appender.Name + "]", exception);
					}
				}
				result = this.m_appenderList.Count;
			}
			return result;
		}

		// Token: 0x06000685 RID: 1669 RVA: 0x0001A21C File Offset: 0x0001921C
		public int AppendLoopOnAppenders(LoggingEvent[] loggingEvents)
		{
			if (loggingEvents == null)
			{
				throw new ArgumentNullException("loggingEvents");
			}
			if (loggingEvents.Length == 0)
			{
				throw new ArgumentException("loggingEvents array must not be empty", "loggingEvents");
			}
			int result;
			if (loggingEvents.Length == 1)
			{
				result = this.AppendLoopOnAppenders(loggingEvents[0]);
			}
			else if (this.m_appenderList == null)
			{
				result = 0;
			}
			else
			{
				if (this.m_appenderArray == null)
				{
					this.m_appenderArray = this.m_appenderList.ToArray();
				}
				foreach (IAppender appender in this.m_appenderArray)
				{
					try
					{
						AppenderAttachedImpl.CallAppend(appender, loggingEvents);
					}
					catch (Exception exception)
					{
						LogLog.Error(AppenderAttachedImpl.declaringType, "Failed to append to appender [" + appender.Name + "]", exception);
					}
				}
				result = this.m_appenderList.Count;
			}
			return result;
		}

		// Token: 0x06000686 RID: 1670 RVA: 0x0001A334 File Offset: 0x00019334
		private static void CallAppend(IAppender appender, LoggingEvent[] loggingEvents)
		{
			IBulkAppender bulkAppender = appender as IBulkAppender;
			if (bulkAppender != null)
			{
				bulkAppender.DoAppend(loggingEvents);
			}
			else
			{
				foreach (LoggingEvent loggingEvent in loggingEvents)
				{
					appender.DoAppend(loggingEvent);
				}
			}
		}

		// Token: 0x06000687 RID: 1671 RVA: 0x0001A388 File Offset: 0x00019388
		public void AddAppender(IAppender newAppender)
		{
			if (newAppender == null)
			{
				throw new ArgumentNullException("newAppender");
			}
			this.m_appenderArray = null;
			if (this.m_appenderList == null)
			{
				this.m_appenderList = new AppenderCollection(1);
			}
			if (!this.m_appenderList.Contains(newAppender))
			{
				this.m_appenderList.Add(newAppender);
			}
		}

		// Token: 0x1700015C RID: 348
		// (get) Token: 0x06000688 RID: 1672 RVA: 0x0001A3F4 File Offset: 0x000193F4
		public AppenderCollection Appenders
		{
			get
			{
				AppenderCollection result;
				if (this.m_appenderList == null)
				{
					result = AppenderCollection.EmptyCollection;
				}
				else
				{
					result = AppenderCollection.ReadOnly(this.m_appenderList);
				}
				return result;
			}
		}

		// Token: 0x06000689 RID: 1673 RVA: 0x0001A42C File Offset: 0x0001942C
		public IAppender GetAppender(string name)
		{
			if (this.m_appenderList != null && name != null)
			{
				foreach (IAppender appender in this.m_appenderList)
				{
					if (name == appender.Name)
					{
						return appender;
					}
				}
			}
			return null;
		}

		// Token: 0x0600068A RID: 1674 RVA: 0x0001A4C0 File Offset: 0x000194C0
		public void RemoveAllAppenders()
		{
			if (this.m_appenderList != null)
			{
				foreach (IAppender appender in this.m_appenderList)
				{
					try
					{
						appender.Close();
					}
					catch (Exception exception)
					{
						LogLog.Error(AppenderAttachedImpl.declaringType, "Failed to Close appender [" + appender.Name + "]", exception);
					}
				}
				this.m_appenderList = null;
				this.m_appenderArray = null;
			}
		}

		// Token: 0x0600068B RID: 1675 RVA: 0x0001A57C File Offset: 0x0001957C
		public IAppender RemoveAppender(IAppender appender)
		{
			if (appender != null && this.m_appenderList != null)
			{
				this.m_appenderList.Remove(appender);
				if (this.m_appenderList.Count == 0)
				{
					this.m_appenderList = null;
				}
				this.m_appenderArray = null;
			}
			return appender;
		}

		// Token: 0x0600068C RID: 1676 RVA: 0x0001A5D8 File Offset: 0x000195D8
		public IAppender RemoveAppender(string name)
		{
			return this.RemoveAppender(this.GetAppender(name));
		}

		// Token: 0x0400028D RID: 653
		private AppenderCollection m_appenderList;

		// Token: 0x0400028E RID: 654
		private IAppender[] m_appenderArray;

		// Token: 0x0400028F RID: 655
		private static readonly Type declaringType = typeof(AppenderAttachedImpl);
	}
}
