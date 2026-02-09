using System;
using System.Collections.Specialized;
using System.Web.Util;

namespace System.Web
{
	// Token: 0x0200007C RID: 124
	public sealed class HttpApplicationState : NameObjectCollectionBase
	{
		// Token: 0x060007CF RID: 1999 RVA: 0x0001081A File Offset: 0x0000EA1A
		internal HttpApplicationState() : this(null, null)
		{
		}

		// Token: 0x060007D0 RID: 2000 RVA: 0x00010824 File Offset: 0x0000EA24
		internal HttpApplicationState(HttpStaticObjectsCollection applicationStaticObjects, HttpStaticObjectsCollection sessionStaticObjects) : base(Misc.CaseInsensitiveInvariantKeyComparer)
		{
			this._applicationStaticObjects = applicationStaticObjects;
			if (this._applicationStaticObjects == null)
			{
				this._applicationStaticObjects = new HttpStaticObjectsCollection();
			}
			this._sessionStaticObjects = sessionStaticObjects;
			if (this._sessionStaticObjects == null)
			{
				this._sessionStaticObjects = new HttpStaticObjectsCollection();
			}
		}

		// Token: 0x17000319 RID: 793
		// (get) Token: 0x060007D1 RID: 2001 RVA: 0x0001087B File Offset: 0x0000EA7B
		internal HttpStaticObjectsCollection SessionStaticObjects
		{
			get
			{
				return this._sessionStaticObjects;
			}
		}

		// Token: 0x1700031A RID: 794
		// (get) Token: 0x060007D2 RID: 2002 RVA: 0x00010884 File Offset: 0x0000EA84
		public override int Count
		{
			get
			{
				int result = 0;
				this._lock.AcquireRead();
				try
				{
					result = base.Count;
				}
				finally
				{
					this._lock.ReleaseRead();
				}
				return result;
			}
		}

		// Token: 0x060007D3 RID: 2003 RVA: 0x000108C4 File Offset: 0x0000EAC4
		public void Add(string name, object value)
		{
			this._lock.AcquireWrite();
			try
			{
				base.BaseAdd(name, value);
			}
			finally
			{
				this._lock.ReleaseWrite();
			}
		}

		// Token: 0x060007D4 RID: 2004 RVA: 0x00010904 File Offset: 0x0000EB04
		public void Set(string name, object value)
		{
			this._lock.AcquireWrite();
			try
			{
				base.BaseSet(name, value);
			}
			finally
			{
				this._lock.ReleaseWrite();
			}
		}

		// Token: 0x060007D5 RID: 2005 RVA: 0x00010944 File Offset: 0x0000EB44
		public void Remove(string name)
		{
			this._lock.AcquireWrite();
			try
			{
				base.BaseRemove(name);
			}
			finally
			{
				this._lock.ReleaseWrite();
			}
		}

		// Token: 0x060007D6 RID: 2006 RVA: 0x00010984 File Offset: 0x0000EB84
		public void RemoveAt(int index)
		{
			this._lock.AcquireWrite();
			try
			{
				base.BaseRemoveAt(index);
			}
			finally
			{
				this._lock.ReleaseWrite();
			}
		}

		// Token: 0x060007D7 RID: 2007 RVA: 0x000109C4 File Offset: 0x0000EBC4
		public void Clear()
		{
			this._lock.AcquireWrite();
			try
			{
				base.BaseClear();
			}
			finally
			{
				this._lock.ReleaseWrite();
			}
		}

		// Token: 0x060007D8 RID: 2008 RVA: 0x00010A00 File Offset: 0x0000EC00
		public void RemoveAll()
		{
			this.Clear();
		}

		// Token: 0x060007D9 RID: 2009 RVA: 0x00010A08 File Offset: 0x0000EC08
		public object Get(string name)
		{
			object result = null;
			this._lock.AcquireRead();
			try
			{
				result = base.BaseGet(name);
			}
			finally
			{
				this._lock.ReleaseRead();
			}
			return result;
		}

		// Token: 0x1700031B RID: 795
		public object this[string name]
		{
			get
			{
				return this.Get(name);
			}
			set
			{
				this.Set(name, value);
			}
		}

		// Token: 0x060007DC RID: 2012 RVA: 0x00010A60 File Offset: 0x0000EC60
		public object Get(int index)
		{
			object result = null;
			this._lock.AcquireRead();
			try
			{
				result = base.BaseGet(index);
			}
			finally
			{
				this._lock.ReleaseRead();
			}
			return result;
		}

		// Token: 0x060007DD RID: 2013 RVA: 0x00010AA4 File Offset: 0x0000ECA4
		public string GetKey(int index)
		{
			string result = null;
			this._lock.AcquireRead();
			try
			{
				result = base.BaseGetKey(index);
			}
			finally
			{
				this._lock.ReleaseRead();
			}
			return result;
		}

		// Token: 0x1700031C RID: 796
		public object this[int index]
		{
			get
			{
				return this.Get(index);
			}
		}

		// Token: 0x1700031D RID: 797
		// (get) Token: 0x060007DF RID: 2015 RVA: 0x00010AF4 File Offset: 0x0000ECF4
		public string[] AllKeys
		{
			get
			{
				string[] result = null;
				this._lock.AcquireRead();
				try
				{
					result = base.BaseGetAllKeys();
				}
				finally
				{
					this._lock.ReleaseRead();
				}
				return result;
			}
		}

		// Token: 0x1700031E RID: 798
		// (get) Token: 0x060007E0 RID: 2016 RVA: 0x00004441 File Offset: 0x00002641
		public HttpApplicationState Contents
		{
			get
			{
				return this;
			}
		}

		// Token: 0x1700031F RID: 799
		// (get) Token: 0x060007E1 RID: 2017 RVA: 0x00010B34 File Offset: 0x0000ED34
		public HttpStaticObjectsCollection StaticObjects
		{
			get
			{
				return this._applicationStaticObjects;
			}
		}

		// Token: 0x060007E2 RID: 2018 RVA: 0x00010B3C File Offset: 0x0000ED3C
		public void Lock()
		{
			this._lock.AcquireWrite();
		}

		// Token: 0x060007E3 RID: 2019 RVA: 0x00010B49 File Offset: 0x0000ED49
		public void UnLock()
		{
			this._lock.ReleaseWrite();
		}

		// Token: 0x060007E4 RID: 2020 RVA: 0x00010B56 File Offset: 0x0000ED56
		internal void EnsureUnLock()
		{
			this._lock.EnsureReleaseWrite();
		}

		// Token: 0x0400028B RID: 651
		private HttpApplicationStateLock _lock = new HttpApplicationStateLock();

		// Token: 0x0400028C RID: 652
		private HttpStaticObjectsCollection _applicationStaticObjects;

		// Token: 0x0400028D RID: 653
		private HttpStaticObjectsCollection _sessionStaticObjects;
	}
}
