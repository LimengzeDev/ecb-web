using System;
using System.Collections;
using System.Collections.Specialized;

namespace System.Web.SessionState
{
	// Token: 0x0200012C RID: 300
	public sealed class HttpSessionState : ICollection, IEnumerable
	{
		// Token: 0x060011F0 RID: 4592 RVA: 0x000322A4 File Offset: 0x000304A4
		internal HttpSessionState(IHttpSessionState container)
		{
			this._container = container;
		}

		// Token: 0x17000595 RID: 1429
		// (get) Token: 0x060011F1 RID: 4593 RVA: 0x000322B3 File Offset: 0x000304B3
		internal IHttpSessionState Container
		{
			get
			{
				return this._container;
			}
		}

		// Token: 0x17000596 RID: 1430
		// (get) Token: 0x060011F2 RID: 4594 RVA: 0x000322BB File Offset: 0x000304BB
		public string SessionID
		{
			get
			{
				return this._container.SessionID;
			}
		}

		// Token: 0x17000597 RID: 1431
		// (get) Token: 0x060011F3 RID: 4595 RVA: 0x000322C8 File Offset: 0x000304C8
		// (set) Token: 0x060011F4 RID: 4596 RVA: 0x000322D5 File Offset: 0x000304D5
		public int Timeout
		{
			get
			{
				return this._container.Timeout;
			}
			set
			{
				this._container.Timeout = value;
			}
		}

		// Token: 0x17000598 RID: 1432
		// (get) Token: 0x060011F5 RID: 4597 RVA: 0x000322E3 File Offset: 0x000304E3
		public bool IsNewSession
		{
			get
			{
				return this._container.IsNewSession;
			}
		}

		// Token: 0x17000599 RID: 1433
		// (get) Token: 0x060011F6 RID: 4598 RVA: 0x000322F0 File Offset: 0x000304F0
		public SessionStateMode Mode
		{
			get
			{
				return this._container.Mode;
			}
		}

		// Token: 0x1700059A RID: 1434
		// (get) Token: 0x060011F7 RID: 4599 RVA: 0x000322FD File Offset: 0x000304FD
		public bool IsCookieless
		{
			get
			{
				return this._container.IsCookieless;
			}
		}

		// Token: 0x1700059B RID: 1435
		// (get) Token: 0x060011F8 RID: 4600 RVA: 0x0003230A File Offset: 0x0003050A
		public HttpCookieMode CookieMode
		{
			get
			{
				return this._container.CookieMode;
			}
		}

		// Token: 0x060011F9 RID: 4601 RVA: 0x00032317 File Offset: 0x00030517
		public void Abandon()
		{
			this._container.Abandon();
		}

		// Token: 0x1700059C RID: 1436
		// (get) Token: 0x060011FA RID: 4602 RVA: 0x00032324 File Offset: 0x00030524
		// (set) Token: 0x060011FB RID: 4603 RVA: 0x00032331 File Offset: 0x00030531
		public int LCID
		{
			get
			{
				return this._container.LCID;
			}
			set
			{
				this._container.LCID = value;
			}
		}

		// Token: 0x1700059D RID: 1437
		// (get) Token: 0x060011FC RID: 4604 RVA: 0x0003233F File Offset: 0x0003053F
		// (set) Token: 0x060011FD RID: 4605 RVA: 0x0003234C File Offset: 0x0003054C
		public int CodePage
		{
			get
			{
				return this._container.CodePage;
			}
			set
			{
				this._container.CodePage = value;
			}
		}

		// Token: 0x1700059E RID: 1438
		// (get) Token: 0x060011FE RID: 4606 RVA: 0x00004441 File Offset: 0x00002641
		public HttpSessionState Contents
		{
			get
			{
				return this;
			}
		}

		// Token: 0x1700059F RID: 1439
		// (get) Token: 0x060011FF RID: 4607 RVA: 0x0003235A File Offset: 0x0003055A
		public HttpStaticObjectsCollection StaticObjects
		{
			get
			{
				return this._container.StaticObjects;
			}
		}

		// Token: 0x170005A0 RID: 1440
		public object this[string name]
		{
			get
			{
				return this._container[name];
			}
			set
			{
				this._container[name] = value;
			}
		}

		// Token: 0x170005A1 RID: 1441
		public object this[int index]
		{
			get
			{
				return this._container[index];
			}
			set
			{
				this._container[index] = value;
			}
		}

		// Token: 0x06001204 RID: 4612 RVA: 0x00032375 File Offset: 0x00030575
		public void Add(string name, object value)
		{
			this._container[name] = value;
		}

		// Token: 0x06001205 RID: 4613 RVA: 0x000323A1 File Offset: 0x000305A1
		public void Remove(string name)
		{
			this._container.Remove(name);
		}

		// Token: 0x06001206 RID: 4614 RVA: 0x000323AF File Offset: 0x000305AF
		public void RemoveAt(int index)
		{
			this._container.RemoveAt(index);
		}

		// Token: 0x06001207 RID: 4615 RVA: 0x000323BD File Offset: 0x000305BD
		public void Clear()
		{
			this._container.Clear();
		}

		// Token: 0x06001208 RID: 4616 RVA: 0x000323CA File Offset: 0x000305CA
		public void RemoveAll()
		{
			this.Clear();
		}

		// Token: 0x170005A2 RID: 1442
		// (get) Token: 0x06001209 RID: 4617 RVA: 0x000323D2 File Offset: 0x000305D2
		public int Count
		{
			get
			{
				return this._container.Count;
			}
		}

		// Token: 0x170005A3 RID: 1443
		// (get) Token: 0x0600120A RID: 4618 RVA: 0x000323DF File Offset: 0x000305DF
		public NameObjectCollectionBase.KeysCollection Keys
		{
			get
			{
				return this._container.Keys;
			}
		}

		// Token: 0x0600120B RID: 4619 RVA: 0x000323EC File Offset: 0x000305EC
		public IEnumerator GetEnumerator()
		{
			return this._container.GetEnumerator();
		}

		// Token: 0x0600120C RID: 4620 RVA: 0x000323F9 File Offset: 0x000305F9
		public void CopyTo(Array array, int index)
		{
			this._container.CopyTo(array, index);
		}

		// Token: 0x170005A4 RID: 1444
		// (get) Token: 0x0600120D RID: 4621 RVA: 0x00032408 File Offset: 0x00030608
		public object SyncRoot
		{
			get
			{
				return this._container.SyncRoot;
			}
		}

		// Token: 0x170005A5 RID: 1445
		// (get) Token: 0x0600120E RID: 4622 RVA: 0x00032415 File Offset: 0x00030615
		public bool IsReadOnly
		{
			get
			{
				return this._container.IsReadOnly;
			}
		}

		// Token: 0x170005A6 RID: 1446
		// (get) Token: 0x0600120F RID: 4623 RVA: 0x00032422 File Offset: 0x00030622
		public bool IsSynchronized
		{
			get
			{
				return this._container.IsSynchronized;
			}
		}

		// Token: 0x0400141C RID: 5148
		private IHttpSessionState _container;
	}
}
