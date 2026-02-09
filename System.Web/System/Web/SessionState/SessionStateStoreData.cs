using System;

namespace System.Web.SessionState
{
	// Token: 0x02000124 RID: 292
	public class SessionStateStoreData
	{
		// Token: 0x06001197 RID: 4503 RVA: 0x00031130 File Offset: 0x0002F330
		public SessionStateStoreData(ISessionStateItemCollection sessionItems, HttpStaticObjectsCollection staticObjects, int timeout)
		{
			this._sessionItems = sessionItems;
			this._staticObjects = staticObjects;
			this._timeout = timeout;
		}

		// Token: 0x17000580 RID: 1408
		// (get) Token: 0x06001198 RID: 4504 RVA: 0x0003114D File Offset: 0x0002F34D
		public virtual ISessionStateItemCollection Items
		{
			get
			{
				return this._sessionItems;
			}
		}

		// Token: 0x17000581 RID: 1409
		// (get) Token: 0x06001199 RID: 4505 RVA: 0x00031155 File Offset: 0x0002F355
		public virtual HttpStaticObjectsCollection StaticObjects
		{
			get
			{
				return this._staticObjects;
			}
		}

		// Token: 0x17000582 RID: 1410
		// (get) Token: 0x0600119A RID: 4506 RVA: 0x0003115D File Offset: 0x0002F35D
		// (set) Token: 0x0600119B RID: 4507 RVA: 0x00031165 File Offset: 0x0002F365
		public virtual int Timeout
		{
			get
			{
				return this._timeout;
			}
			set
			{
				this._timeout = value;
			}
		}

		// Token: 0x040013EC RID: 5100
		private ISessionStateItemCollection _sessionItems;

		// Token: 0x040013ED RID: 5101
		private HttpStaticObjectsCollection _staticObjects;

		// Token: 0x040013EE RID: 5102
		private int _timeout;
	}
}
