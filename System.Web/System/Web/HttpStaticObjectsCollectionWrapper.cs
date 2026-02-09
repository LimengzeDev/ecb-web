using System;
using System.Collections;
using System.IO;
using System.Runtime.CompilerServices;

namespace System.Web
{
	// Token: 0x02000037 RID: 55
	[TypeForwardedFrom("System.Web.Abstractions, Version=3.5.0.0, Culture=Neutral, PublicKeyToken=31bf3856ad364e35")]
	public class HttpStaticObjectsCollectionWrapper : HttpStaticObjectsCollectionBase
	{
		// Token: 0x060004C2 RID: 1218 RVA: 0x00005F51 File Offset: 0x00004151
		public HttpStaticObjectsCollectionWrapper(HttpStaticObjectsCollection httpStaticObjectsCollection)
		{
			if (httpStaticObjectsCollection == null)
			{
				throw new ArgumentNullException("httpStaticObjectsCollection");
			}
			this._collection = httpStaticObjectsCollection;
		}

		// Token: 0x17000230 RID: 560
		// (get) Token: 0x060004C3 RID: 1219 RVA: 0x00005F6E File Offset: 0x0000416E
		public override int Count
		{
			get
			{
				return this._collection.Count;
			}
		}

		// Token: 0x17000231 RID: 561
		// (get) Token: 0x060004C4 RID: 1220 RVA: 0x00005F7B File Offset: 0x0000417B
		public override bool IsReadOnly
		{
			get
			{
				return this._collection.IsReadOnly;
			}
		}

		// Token: 0x17000232 RID: 562
		// (get) Token: 0x060004C5 RID: 1221 RVA: 0x00005F88 File Offset: 0x00004188
		public override bool IsSynchronized
		{
			get
			{
				return this._collection.IsSynchronized;
			}
		}

		// Token: 0x17000233 RID: 563
		public override object this[string name]
		{
			get
			{
				return this._collection[name];
			}
		}

		// Token: 0x17000234 RID: 564
		// (get) Token: 0x060004C7 RID: 1223 RVA: 0x00005FA3 File Offset: 0x000041A3
		public override bool NeverAccessed
		{
			get
			{
				return this._collection.NeverAccessed;
			}
		}

		// Token: 0x17000235 RID: 565
		// (get) Token: 0x060004C8 RID: 1224 RVA: 0x00005FB0 File Offset: 0x000041B0
		public override object SyncRoot
		{
			get
			{
				return this._collection.SyncRoot;
			}
		}

		// Token: 0x060004C9 RID: 1225 RVA: 0x00005FBD File Offset: 0x000041BD
		public override void CopyTo(Array array, int index)
		{
			this._collection.CopyTo(array, index);
		}

		// Token: 0x060004CA RID: 1226 RVA: 0x00005FCC File Offset: 0x000041CC
		public override IEnumerator GetEnumerator()
		{
			return this._collection.GetEnumerator();
		}

		// Token: 0x060004CB RID: 1227 RVA: 0x00005FD9 File Offset: 0x000041D9
		public override object GetObject(string name)
		{
			return this._collection.GetObject(name);
		}

		// Token: 0x060004CC RID: 1228 RVA: 0x00005FE7 File Offset: 0x000041E7
		public override void Serialize(BinaryWriter writer)
		{
			this._collection.Serialize(writer);
		}

		// Token: 0x04000111 RID: 273
		private HttpStaticObjectsCollection _collection;
	}
}
