using System;
using System.Collections;
using System.Security;
using System.Threading;
using log4net.Core;

namespace log4net.Appender
{
	// Token: 0x02000038 RID: 56
	public class RemotingAppender : BufferingAppenderSkeleton
	{
		// Token: 0x17000079 RID: 121
		// (get) Token: 0x060001E5 RID: 485 RVA: 0x000082D4 File Offset: 0x000072D4
		// (set) Token: 0x060001E6 RID: 486 RVA: 0x000082EC File Offset: 0x000072EC
		public string Sink
		{
			get
			{
				return this.m_sinkUrl;
			}
			set
			{
				this.m_sinkUrl = value;
			}
		}

		// Token: 0x060001E7 RID: 487 RVA: 0x000082F8 File Offset: 0x000072F8
		[SecuritySafeCritical]
		public override void ActivateOptions()
		{
			base.ActivateOptions();
			IDictionary dictionary = new Hashtable();
			dictionary["typeFilterLevel"] = "Full";
			this.m_sinkObj = (RemotingAppender.IRemoteLoggingSink)Activator.GetObject(typeof(RemotingAppender.IRemoteLoggingSink), this.m_sinkUrl, dictionary);
		}

		// Token: 0x060001E8 RID: 488 RVA: 0x00008348 File Offset: 0x00007348
		protected override void SendBuffer(LoggingEvent[] events)
		{
			this.BeginAsyncSend();
			if (!ThreadPool.QueueUserWorkItem(new WaitCallback(this.SendBufferCallback), events))
			{
				this.EndAsyncSend();
				this.ErrorHandler.Error("RemotingAppender [" + base.Name + "] failed to ThreadPool.QueueUserWorkItem logging events in SendBuffer.");
			}
		}

		// Token: 0x060001E9 RID: 489 RVA: 0x000083A0 File Offset: 0x000073A0
		protected override void OnClose()
		{
			base.OnClose();
			if (!this.m_workQueueEmptyEvent.WaitOne(30000, false))
			{
				this.ErrorHandler.Error("RemotingAppender [" + base.Name + "] failed to send all queued events before close, in OnClose.");
			}
		}

		// Token: 0x060001EA RID: 490 RVA: 0x000083ED File Offset: 0x000073ED
		private void BeginAsyncSend()
		{
			this.m_workQueueEmptyEvent.Reset();
			Interlocked.Increment(ref this.m_queuedCallbackCount);
		}

		// Token: 0x060001EB RID: 491 RVA: 0x00008408 File Offset: 0x00007408
		private void EndAsyncSend()
		{
			if (Interlocked.Decrement(ref this.m_queuedCallbackCount) <= 0)
			{
				this.m_workQueueEmptyEvent.Set();
			}
		}

		// Token: 0x060001EC RID: 492 RVA: 0x00008438 File Offset: 0x00007438
		private void SendBufferCallback(object state)
		{
			try
			{
				LoggingEvent[] events = (LoggingEvent[])state;
				this.m_sinkObj.LogEvents(events);
			}
			catch (Exception e)
			{
				this.ErrorHandler.Error("Failed in SendBufferCallback", e);
			}
			finally
			{
				this.EndAsyncSend();
			}
		}

		// Token: 0x040000FD RID: 253
		private string m_sinkUrl;

		// Token: 0x040000FE RID: 254
		private RemotingAppender.IRemoteLoggingSink m_sinkObj;

		// Token: 0x040000FF RID: 255
		private int m_queuedCallbackCount = 0;

		// Token: 0x04000100 RID: 256
		private ManualResetEvent m_workQueueEmptyEvent = new ManualResetEvent(true);

		// Token: 0x02000039 RID: 57
		public interface IRemoteLoggingSink
		{
			// Token: 0x060001ED RID: 493
			void LogEvents(LoggingEvent[] events);
		}
	}
}
