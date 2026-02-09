using System;
using System.Collections;
using System.Globalization;
using System.IO;
using log4net.Core;
using log4net.Filter;
using log4net.Layout;
using log4net.Util;

namespace log4net.Appender
{
	// Token: 0x02000005 RID: 5
	public abstract class AppenderSkeleton : IBulkAppender, IAppender, IOptionHandler
	{
		// Token: 0x06000007 RID: 7 RVA: 0x00002050 File Offset: 0x00001050
		protected AppenderSkeleton()
		{
			this.m_errorHandler = new OnlyOnceErrorHandler(base.GetType().Name);
		}

		// Token: 0x06000008 RID: 8 RVA: 0x00002088 File Offset: 0x00001088
		~AppenderSkeleton()
		{
			if (!this.m_closed)
			{
				LogLog.Debug(AppenderSkeleton.declaringType, "Finalizing appender named [" + this.m_name + "].");
				this.Close();
			}
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000009 RID: 9 RVA: 0x000020E8 File Offset: 0x000010E8
		// (set) Token: 0x0600000A RID: 10 RVA: 0x00002100 File Offset: 0x00001100
		public Level Threshold
		{
			get
			{
				return this.m_threshold;
			}
			set
			{
				this.m_threshold = value;
			}
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x0600000B RID: 11 RVA: 0x0000210C File Offset: 0x0000110C
		// (set) Token: 0x0600000C RID: 12 RVA: 0x00002124 File Offset: 0x00001124
		public virtual IErrorHandler ErrorHandler
		{
			get
			{
				return this.m_errorHandler;
			}
			set
			{
				lock (this)
				{
					if (value == null)
					{
						LogLog.Warn(AppenderSkeleton.declaringType, "You have tried to set a null error-handler.");
					}
					else
					{
						this.m_errorHandler = value;
					}
				}
			}
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x0600000D RID: 13 RVA: 0x0000218C File Offset: 0x0000118C
		public virtual IFilter FilterHead
		{
			get
			{
				return this.m_headFilter;
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x0600000E RID: 14 RVA: 0x000021A4 File Offset: 0x000011A4
		// (set) Token: 0x0600000F RID: 15 RVA: 0x000021BC File Offset: 0x000011BC
		public virtual ILayout Layout
		{
			get
			{
				return this.m_layout;
			}
			set
			{
				this.m_layout = value;
			}
		}

		// Token: 0x06000010 RID: 16 RVA: 0x000021C6 File Offset: 0x000011C6
		public virtual void ActivateOptions()
		{
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000011 RID: 17 RVA: 0x000021CC File Offset: 0x000011CC
		// (set) Token: 0x06000012 RID: 18 RVA: 0x000021E4 File Offset: 0x000011E4
		public string Name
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

		// Token: 0x06000013 RID: 19 RVA: 0x000021F0 File Offset: 0x000011F0
		public void Close()
		{
			lock (this)
			{
				if (!this.m_closed)
				{
					this.OnClose();
					this.m_closed = true;
				}
			}
		}

		// Token: 0x06000014 RID: 20 RVA: 0x0000224C File Offset: 0x0000124C
		public void DoAppend(LoggingEvent loggingEvent)
		{
			lock (this)
			{
				if (this.m_closed)
				{
					this.ErrorHandler.Error("Attempted to append to closed appender named [" + this.m_name + "].");
				}
				else if (!this.m_recursiveGuard)
				{
					try
					{
						this.m_recursiveGuard = true;
						if (this.FilterEvent(loggingEvent) && this.PreAppendCheck())
						{
							this.Append(loggingEvent);
						}
					}
					catch (Exception e)
					{
						this.ErrorHandler.Error("Failed in DoAppend", e);
					}
					finally
					{
						this.m_recursiveGuard = false;
					}
				}
			}
		}

		// Token: 0x06000015 RID: 21 RVA: 0x0000233C File Offset: 0x0000133C
		public void DoAppend(LoggingEvent[] loggingEvents)
		{
			lock (this)
			{
				if (this.m_closed)
				{
					this.ErrorHandler.Error("Attempted to append to closed appender named [" + this.m_name + "].");
				}
				else if (!this.m_recursiveGuard)
				{
					try
					{
						this.m_recursiveGuard = true;
						ArrayList arrayList = new ArrayList(loggingEvents.Length);
						foreach (LoggingEvent loggingEvent in loggingEvents)
						{
							if (this.FilterEvent(loggingEvent))
							{
								arrayList.Add(loggingEvent);
							}
						}
						if (arrayList.Count > 0 && this.PreAppendCheck())
						{
							this.Append((LoggingEvent[])arrayList.ToArray(typeof(LoggingEvent)));
						}
					}
					catch (Exception e)
					{
						this.ErrorHandler.Error("Failed in Bulk DoAppend", e);
					}
					finally
					{
						this.m_recursiveGuard = false;
					}
				}
			}
		}

		// Token: 0x06000016 RID: 22 RVA: 0x000024BC File Offset: 0x000014BC
		protected virtual bool FilterEvent(LoggingEvent loggingEvent)
		{
			bool result;
			if (!this.IsAsSevereAsThreshold(loggingEvent.Level))
			{
				result = false;
			}
			else
			{
				IFilter filter = this.FilterHead;
				while (filter != null)
				{
					switch (filter.Decide(loggingEvent))
					{
					case FilterDecision.Deny:
						return false;
					case FilterDecision.Neutral:
						filter = filter.Next;
						break;
					case FilterDecision.Accept:
						filter = null;
						break;
					}
				}
				result = true;
			}
			return result;
		}

		// Token: 0x06000017 RID: 23 RVA: 0x0000252C File Offset: 0x0000152C
		public virtual void AddFilter(IFilter filter)
		{
			if (filter == null)
			{
				throw new ArgumentNullException("filter param must not be null");
			}
			if (this.m_headFilter == null)
			{
				this.m_tailFilter = filter;
				this.m_headFilter = filter;
			}
			else
			{
				this.m_tailFilter.Next = filter;
				this.m_tailFilter = filter;
			}
		}

		// Token: 0x06000018 RID: 24 RVA: 0x0000258C File Offset: 0x0000158C
		public virtual void ClearFilters()
		{
			this.m_headFilter = (this.m_tailFilter = null);
		}

		// Token: 0x06000019 RID: 25 RVA: 0x000025AC File Offset: 0x000015AC
		protected virtual bool IsAsSevereAsThreshold(Level level)
		{
			return this.m_threshold == null || level >= this.m_threshold;
		}

		// Token: 0x0600001A RID: 26 RVA: 0x000025DC File Offset: 0x000015DC
		protected virtual void OnClose()
		{
		}

		// Token: 0x0600001B RID: 27
		protected abstract void Append(LoggingEvent loggingEvent);

		// Token: 0x0600001C RID: 28 RVA: 0x000025E0 File Offset: 0x000015E0
		protected virtual void Append(LoggingEvent[] loggingEvents)
		{
			foreach (LoggingEvent loggingEvent in loggingEvents)
			{
				this.Append(loggingEvent);
			}
		}

		// Token: 0x0600001D RID: 29 RVA: 0x00002614 File Offset: 0x00001614
		protected virtual bool PreAppendCheck()
		{
			bool result;
			if (this.m_layout == null && this.RequiresLayout)
			{
				this.ErrorHandler.Error("AppenderSkeleton: No layout set for the appender named [" + this.m_name + "].");
				result = false;
			}
			else
			{
				result = true;
			}
			return result;
		}

		// Token: 0x0600001E RID: 30 RVA: 0x00002668 File Offset: 0x00001668
		protected string RenderLoggingEvent(LoggingEvent loggingEvent)
		{
			if (this.m_renderWriter == null)
			{
				this.m_renderWriter = new ReusableStringWriter(CultureInfo.InvariantCulture);
			}
			string result;
			lock (this.m_renderWriter)
			{
				this.m_renderWriter.Reset(1024, 256);
				this.RenderLoggingEvent(this.m_renderWriter, loggingEvent);
				result = this.m_renderWriter.ToString();
			}
			return result;
		}

		// Token: 0x0600001F RID: 31 RVA: 0x00002700 File Offset: 0x00001700
		protected void RenderLoggingEvent(TextWriter writer, LoggingEvent loggingEvent)
		{
			if (this.m_layout == null)
			{
				throw new InvalidOperationException("A layout must be set");
			}
			if (this.m_layout.IgnoresException)
			{
				string exceptionString = loggingEvent.GetExceptionString();
				if (exceptionString != null && exceptionString.Length > 0)
				{
					this.m_layout.Format(writer, loggingEvent);
					writer.WriteLine(exceptionString);
				}
				else
				{
					this.m_layout.Format(writer, loggingEvent);
				}
			}
			else
			{
				this.m_layout.Format(writer, loggingEvent);
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000020 RID: 32 RVA: 0x00002798 File Offset: 0x00001798
		protected virtual bool RequiresLayout
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000001 RID: 1
		private const int c_renderBufferSize = 256;

		// Token: 0x04000002 RID: 2
		private const int c_renderBufferMaxCapacity = 1024;

		// Token: 0x04000003 RID: 3
		private ILayout m_layout;

		// Token: 0x04000004 RID: 4
		private string m_name;

		// Token: 0x04000005 RID: 5
		private Level m_threshold;

		// Token: 0x04000006 RID: 6
		private IErrorHandler m_errorHandler;

		// Token: 0x04000007 RID: 7
		private IFilter m_headFilter;

		// Token: 0x04000008 RID: 8
		private IFilter m_tailFilter;

		// Token: 0x04000009 RID: 9
		private bool m_closed = false;

		// Token: 0x0400000A RID: 10
		private bool m_recursiveGuard = false;

		// Token: 0x0400000B RID: 11
		private ReusableStringWriter m_renderWriter = null;

		// Token: 0x0400000C RID: 12
		private static readonly Type declaringType = typeof(AppenderSkeleton);
	}
}
