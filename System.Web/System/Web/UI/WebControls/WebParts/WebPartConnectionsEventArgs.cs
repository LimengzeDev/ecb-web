using System;

namespace System.Web.UI.WebControls.WebParts
{
	// Token: 0x0200058C RID: 1420
	public class WebPartConnectionsEventArgs : EventArgs
	{
		// Token: 0x060047D6 RID: 18390 RVA: 0x000EC70A File Offset: 0x000EA90A
		public WebPartConnectionsEventArgs(WebPart provider, ProviderConnectionPoint providerConnectionPoint, WebPart consumer, ConsumerConnectionPoint consumerConnectionPoint)
		{
			this._provider = provider;
			this._providerConnectionPoint = providerConnectionPoint;
			this._consumer = consumer;
			this._consumerConnectionPoint = consumerConnectionPoint;
		}

		// Token: 0x060047D7 RID: 18391 RVA: 0x000EC72F File Offset: 0x000EA92F
		public WebPartConnectionsEventArgs(WebPart provider, ProviderConnectionPoint providerConnectionPoint, WebPart consumer, ConsumerConnectionPoint consumerConnectionPoint, WebPartConnection connection) : this(provider, providerConnectionPoint, consumer, consumerConnectionPoint)
		{
			this._connection = connection;
		}

		// Token: 0x17001533 RID: 5427
		// (get) Token: 0x060047D8 RID: 18392 RVA: 0x000EC744 File Offset: 0x000EA944
		public WebPartConnection Connection
		{
			get
			{
				return this._connection;
			}
		}

		// Token: 0x17001534 RID: 5428
		// (get) Token: 0x060047D9 RID: 18393 RVA: 0x000EC74C File Offset: 0x000EA94C
		public WebPart Consumer
		{
			get
			{
				return this._consumer;
			}
		}

		// Token: 0x17001535 RID: 5429
		// (get) Token: 0x060047DA RID: 18394 RVA: 0x000EC754 File Offset: 0x000EA954
		public ConsumerConnectionPoint ConsumerConnectionPoint
		{
			get
			{
				return this._consumerConnectionPoint;
			}
		}

		// Token: 0x17001536 RID: 5430
		// (get) Token: 0x060047DB RID: 18395 RVA: 0x000EC75C File Offset: 0x000EA95C
		public WebPart Provider
		{
			get
			{
				return this._provider;
			}
		}

		// Token: 0x17001537 RID: 5431
		// (get) Token: 0x060047DC RID: 18396 RVA: 0x000EC764 File Offset: 0x000EA964
		public ProviderConnectionPoint ProviderConnectionPoint
		{
			get
			{
				return this._providerConnectionPoint;
			}
		}

		// Token: 0x0400270B RID: 9995
		private WebPart _provider;

		// Token: 0x0400270C RID: 9996
		private ProviderConnectionPoint _providerConnectionPoint;

		// Token: 0x0400270D RID: 9997
		private WebPart _consumer;

		// Token: 0x0400270E RID: 9998
		private ConsumerConnectionPoint _consumerConnectionPoint;

		// Token: 0x0400270F RID: 9999
		private WebPartConnection _connection;
	}
}
