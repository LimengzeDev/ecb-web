using System;
using System.Collections;
using System.Collections.Specialized;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;
using System.Security.Permissions;

namespace System.Web
{
	// Token: 0x02000023 RID: 35
	[TypeForwardedFrom("System.Web.Abstractions, Version=3.5.0.0, Culture=Neutral, PublicKeyToken=31bf3856ad364e35")]
	public class HttpApplicationStateWrapper : HttpApplicationStateBase
	{
		// Token: 0x06000107 RID: 263 RVA: 0x00004417 File Offset: 0x00002617
		public HttpApplicationStateWrapper(HttpApplicationState httpApplicationState)
		{
			if (httpApplicationState == null)
			{
				throw new ArgumentNullException("httpApplicationState");
			}
			this._application = httpApplicationState;
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x06000108 RID: 264 RVA: 0x00004434 File Offset: 0x00002634
		public override string[] AllKeys
		{
			get
			{
				return this._application.AllKeys;
			}
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x06000109 RID: 265 RVA: 0x00004441 File Offset: 0x00002641
		public override HttpApplicationStateBase Contents
		{
			get
			{
				return this;
			}
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x0600010A RID: 266 RVA: 0x00004444 File Offset: 0x00002644
		public override int Count
		{
			get
			{
				return this._application.Count;
			}
		}

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x0600010B RID: 267 RVA: 0x00004451 File Offset: 0x00002651
		public override bool IsSynchronized
		{
			get
			{
				return ((ICollection)this._application).IsSynchronized;
			}
		}

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x0600010C RID: 268 RVA: 0x0000445E File Offset: 0x0000265E
		public override NameObjectCollectionBase.KeysCollection Keys
		{
			get
			{
				return this._application.Keys;
			}
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x0600010D RID: 269 RVA: 0x0000446B File Offset: 0x0000266B
		public override object SyncRoot
		{
			get
			{
				return ((ICollection)this._application).SyncRoot;
			}
		}

		// Token: 0x17000032 RID: 50
		public override object this[int index]
		{
			get
			{
				return this._application[index];
			}
		}

		// Token: 0x17000033 RID: 51
		public override object this[string name]
		{
			get
			{
				return this._application[name];
			}
			set
			{
				this._application[name] = value;
			}
		}

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x06000111 RID: 273 RVA: 0x000044A3 File Offset: 0x000026A3
		public override HttpStaticObjectsCollectionBase StaticObjects
		{
			get
			{
				return new HttpStaticObjectsCollectionWrapper(this._application.StaticObjects);
			}
		}

		// Token: 0x06000112 RID: 274 RVA: 0x000044B5 File Offset: 0x000026B5
		public override void Add(string name, object value)
		{
			this._application.Add(name, value);
		}

		// Token: 0x06000113 RID: 275 RVA: 0x000044C4 File Offset: 0x000026C4
		public override void Clear()
		{
			this._application.Clear();
		}

		// Token: 0x06000114 RID: 276 RVA: 0x000044D1 File Offset: 0x000026D1
		public override void CopyTo(Array array, int index)
		{
			((ICollection)this._application).CopyTo(array, index);
		}

		// Token: 0x06000115 RID: 277 RVA: 0x000044E0 File Offset: 0x000026E0
		public override object Get(int index)
		{
			return this._application.Get(index);
		}

		// Token: 0x06000116 RID: 278 RVA: 0x000044EE File Offset: 0x000026EE
		public override object Get(string name)
		{
			return this._application.Get(name);
		}

		// Token: 0x06000117 RID: 279 RVA: 0x000044FC File Offset: 0x000026FC
		public override IEnumerator GetEnumerator()
		{
			return ((IEnumerable)this._application).GetEnumerator();
		}

		// Token: 0x06000118 RID: 280 RVA: 0x00004509 File Offset: 0x00002709
		public override string GetKey(int index)
		{
			return this._application.GetKey(index);
		}

		// Token: 0x06000119 RID: 281 RVA: 0x00004517 File Offset: 0x00002717
		[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
		public override void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			this._application.GetObjectData(info, context);
		}

		// Token: 0x0600011A RID: 282 RVA: 0x00004526 File Offset: 0x00002726
		public override void Lock()
		{
			this._application.Lock();
		}

		// Token: 0x0600011B RID: 283 RVA: 0x00004533 File Offset: 0x00002733
		public override void OnDeserialization(object sender)
		{
			this._application.OnDeserialization(sender);
		}

		// Token: 0x0600011C RID: 284 RVA: 0x00004541 File Offset: 0x00002741
		public override void Remove(string name)
		{
			this._application.Remove(name);
		}

		// Token: 0x0600011D RID: 285 RVA: 0x0000454F File Offset: 0x0000274F
		public override void RemoveAll()
		{
			this._application.RemoveAll();
		}

		// Token: 0x0600011E RID: 286 RVA: 0x0000455C File Offset: 0x0000275C
		public override void RemoveAt(int index)
		{
			this._application.RemoveAt(index);
		}

		// Token: 0x0600011F RID: 287 RVA: 0x0000456A File Offset: 0x0000276A
		public override void Set(string name, object value)
		{
			this._application.Set(name, value);
		}

		// Token: 0x06000120 RID: 288 RVA: 0x00004579 File Offset: 0x00002779
		public override void UnLock()
		{
			this._application.UnLock();
		}

		// Token: 0x04000107 RID: 263
		private HttpApplicationState _application;
	}
}
