using System;

namespace System.Web.UI.WebControls.WebParts
{
	// Token: 0x020005AC RID: 1452
	public sealed class WebPartTracker : IDisposable
	{
		// Token: 0x06004990 RID: 18832 RVA: 0x000F4958 File Offset: 0x000F2B58
		public WebPartTracker(WebPart webPart, ProviderConnectionPoint providerConnectionPoint)
		{
			if (webPart == null)
			{
				throw new ArgumentNullException("webPart");
			}
			if (providerConnectionPoint == null)
			{
				throw new ArgumentNullException("providerConnectionPoint");
			}
			if (providerConnectionPoint.ControlType != webPart.GetType())
			{
				throw new ArgumentException(SR.GetString("WebPartManager_InvalidConnectionPoint"), "providerConnectionPoint");
			}
			this._webPart = webPart;
			this._providerConnectionPoint = providerConnectionPoint;
			int num = this.Count + 1;
			this.Count = num;
			if (num > 1)
			{
				webPart.SetConnectErrorMessage(SR.GetString("WebPartTracker_CircularConnection", new object[]
				{
					this._providerConnectionPoint.DisplayName
				}));
			}
		}

		// Token: 0x1700159A RID: 5530
		// (get) Token: 0x06004991 RID: 18833 RVA: 0x000F49F5 File Offset: 0x000F2BF5
		public bool IsCircularConnection
		{
			get
			{
				return this.Count > 1;
			}
		}

		// Token: 0x1700159B RID: 5531
		// (get) Token: 0x06004992 RID: 18834 RVA: 0x000F4A00 File Offset: 0x000F2C00
		// (set) Token: 0x06004993 RID: 18835 RVA: 0x000F4A27 File Offset: 0x000F2C27
		private int Count
		{
			get
			{
				int result;
				this._webPart.TrackerCounter.TryGetValue(this._providerConnectionPoint, out result);
				return result;
			}
			set
			{
				this._webPart.TrackerCounter[this._providerConnectionPoint] = value;
			}
		}

		// Token: 0x06004994 RID: 18836 RVA: 0x000F4A40 File Offset: 0x000F2C40
		void IDisposable.Dispose()
		{
			if (!this._disposed)
			{
				int count = this.Count;
				this.Count = count - 1;
				this._disposed = true;
			}
		}

		// Token: 0x040027AB RID: 10155
		private bool _disposed;

		// Token: 0x040027AC RID: 10156
		private WebPart _webPart;

		// Token: 0x040027AD RID: 10157
		private ProviderConnectionPoint _providerConnectionPoint;
	}
}
