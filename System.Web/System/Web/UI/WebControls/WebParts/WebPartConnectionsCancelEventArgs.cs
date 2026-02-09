using System;
using System.ComponentModel;

namespace System.Web.UI.WebControls.WebParts
{
	// Token: 0x02000585 RID: 1413
	public class WebPartConnectionsCancelEventArgs : CancelEventArgs
	{
		// Token: 0x060047B2 RID: 18354 RVA: 0x000EC49F File Offset: 0x000EA69F
		public WebPartConnectionsCancelEventArgs(WebPart provider, ProviderConnectionPoint providerConnectionPoint, WebPart consumer, ConsumerConnectionPoint consumerConnectionPoint)
		{
			this._provider = provider;
			this._providerConnectionPoint = providerConnectionPoint;
			this._consumer = consumer;
			this._consumerConnectionPoint = consumerConnectionPoint;
		}

		// Token: 0x060047B3 RID: 18355 RVA: 0x000EC4C4 File Offset: 0x000EA6C4
		public WebPartConnectionsCancelEventArgs(WebPart provider, ProviderConnectionPoint providerConnectionPoint, WebPart consumer, ConsumerConnectionPoint consumerConnectionPoint, WebPartConnection connection) : this(provider, providerConnectionPoint, consumer, consumerConnectionPoint)
		{
			this._connection = connection;
		}

		// Token: 0x17001524 RID: 5412
		// (get) Token: 0x060047B4 RID: 18356 RVA: 0x000EC4D9 File Offset: 0x000EA6D9
		public WebPartConnection Connection
		{
			get
			{
				return this._connection;
			}
		}

		// Token: 0x17001525 RID: 5413
		// (get) Token: 0x060047B5 RID: 18357 RVA: 0x000EC4E1 File Offset: 0x000EA6E1
		public WebPart Consumer
		{
			get
			{
				return this._consumer;
			}
		}

		// Token: 0x17001526 RID: 5414
		// (get) Token: 0x060047B6 RID: 18358 RVA: 0x000EC4E9 File Offset: 0x000EA6E9
		public ConsumerConnectionPoint ConsumerConnectionPoint
		{
			get
			{
				return this._consumerConnectionPoint;
			}
		}

		// Token: 0x17001527 RID: 5415
		// (get) Token: 0x060047B7 RID: 18359 RVA: 0x000EC4F1 File Offset: 0x000EA6F1
		public WebPart Provider
		{
			get
			{
				return this._provider;
			}
		}

		// Token: 0x17001528 RID: 5416
		// (get) Token: 0x060047B8 RID: 18360 RVA: 0x000EC4F9 File Offset: 0x000EA6F9
		public ProviderConnectionPoint ProviderConnectionPoint
		{
			get
			{
				return this._providerConnectionPoint;
			}
		}

		// Token: 0x04002706 RID: 9990
		private WebPart _provider;

		// Token: 0x04002707 RID: 9991
		private ProviderConnectionPoint _providerConnectionPoint;

		// Token: 0x04002708 RID: 9992
		private WebPart _consumer;

		// Token: 0x04002709 RID: 9993
		private ConsumerConnectionPoint _consumerConnectionPoint;

		// Token: 0x0400270A RID: 9994
		private WebPartConnection _connection;
	}
}
