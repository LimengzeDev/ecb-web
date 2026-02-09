using System;
using System.Collections.Specialized;
using System.Web.Util;

namespace System.Web.Management
{
	// Token: 0x0200016D RID: 365
	public abstract class BufferedWebEventProvider : WebEventProvider
	{
		// Token: 0x06001463 RID: 5219 RVA: 0x0003C6EC File Offset: 0x0003A8EC
		public override void Initialize(string name, NameValueCollection config)
		{
			ProviderUtil.GetAndRemoveBooleanAttribute(config, "buffer", name, ref this._buffer);
			if (this._buffer)
			{
				ProviderUtil.GetAndRemoveRequiredNonEmptyStringAttribute(config, "bufferMode", name, ref this._bufferMode);
				this._webEventBuffer = new WebEventBuffer(this, this._bufferMode, new WebEventBufferFlushCallback(this.ProcessEventFlush));
			}
			else
			{
				ProviderUtil.GetAndRemoveStringAttribute(config, "bufferMode", name, ref this._bufferMode);
			}
			base.Initialize(name, config);
			ProviderUtil.CheckUnrecognizedAttributes(config, name);
		}

		// Token: 0x1700061A RID: 1562
		// (get) Token: 0x06001464 RID: 5220 RVA: 0x0003C767 File Offset: 0x0003A967
		public bool UseBuffering
		{
			get
			{
				return this._buffer;
			}
		}

		// Token: 0x1700061B RID: 1563
		// (get) Token: 0x06001465 RID: 5221 RVA: 0x0003C76F File Offset: 0x0003A96F
		public string BufferMode
		{
			get
			{
				return this._bufferMode;
			}
		}

		// Token: 0x06001466 RID: 5222 RVA: 0x0003C778 File Offset: 0x0003A978
		public override void ProcessEvent(WebBaseEvent eventRaised)
		{
			if (this._buffer)
			{
				this._webEventBuffer.AddEvent(eventRaised);
				return;
			}
			WebEventBufferFlushInfo flushInfo = new WebEventBufferFlushInfo(new WebBaseEventCollection(eventRaised), EventNotificationType.Unbuffered, 0, DateTime.MinValue, 0, 0);
			this.ProcessEventFlush(flushInfo);
		}

		// Token: 0x06001467 RID: 5223
		public abstract void ProcessEventFlush(WebEventBufferFlushInfo flushInfo);

		// Token: 0x06001468 RID: 5224 RVA: 0x0003C7B6 File Offset: 0x0003A9B6
		public override void Flush()
		{
			if (this._buffer)
			{
				this._webEventBuffer.Flush(int.MaxValue, FlushCallReason.StaticFlush);
			}
		}

		// Token: 0x06001469 RID: 5225 RVA: 0x0003C7D1 File Offset: 0x0003A9D1
		public override void Shutdown()
		{
			if (this._webEventBuffer != null)
			{
				this._webEventBuffer.Shutdown();
			}
		}

		// Token: 0x04001534 RID: 5428
		private bool _buffer = true;

		// Token: 0x04001535 RID: 5429
		private string _bufferMode;

		// Token: 0x04001536 RID: 5430
		private WebEventBuffer _webEventBuffer;
	}
}
