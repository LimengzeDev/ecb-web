using System;
using System.Collections;
using System.IO;
using System.Web.Util;

namespace System.Web
{
	// Token: 0x020000BC RID: 188
	public sealed class HttpStaticObjectsCollection : ICollection, IEnumerable
	{
		// Token: 0x06000D24 RID: 3364 RVA: 0x00024E11 File Offset: 0x00023011
		internal void Add(string name, Type t, bool lateBound)
		{
			this._objects.Add(name, new HttpStaticObjectsEntry(name, t, lateBound));
		}

		// Token: 0x170004BC RID: 1212
		// (get) Token: 0x06000D25 RID: 3365 RVA: 0x00024E27 File Offset: 0x00023027
		internal IDictionary Objects
		{
			get
			{
				return this._objects;
			}
		}

		// Token: 0x06000D26 RID: 3366 RVA: 0x00024E30 File Offset: 0x00023030
		internal HttpStaticObjectsCollection Clone()
		{
			HttpStaticObjectsCollection httpStaticObjectsCollection = new HttpStaticObjectsCollection();
			IDictionaryEnumerator enumerator = this._objects.GetEnumerator();
			while (enumerator.MoveNext())
			{
				HttpStaticObjectsEntry httpStaticObjectsEntry = (HttpStaticObjectsEntry)enumerator.Value;
				httpStaticObjectsCollection.Add(httpStaticObjectsEntry.Name, httpStaticObjectsEntry.ObjectType, httpStaticObjectsEntry.LateBound);
			}
			return httpStaticObjectsCollection;
		}

		// Token: 0x06000D27 RID: 3367 RVA: 0x00024E80 File Offset: 0x00023080
		internal int GetInstanceCount()
		{
			int num = 0;
			IDictionaryEnumerator enumerator = this._objects.GetEnumerator();
			while (enumerator.MoveNext())
			{
				HttpStaticObjectsEntry httpStaticObjectsEntry = (HttpStaticObjectsEntry)enumerator.Value;
				if (httpStaticObjectsEntry.HasInstance)
				{
					num++;
				}
			}
			return num;
		}

		// Token: 0x170004BD RID: 1213
		// (get) Token: 0x06000D28 RID: 3368 RVA: 0x00024EBE File Offset: 0x000230BE
		public bool NeverAccessed
		{
			get
			{
				return this.GetInstanceCount() == 0;
			}
		}

		// Token: 0x170004BE RID: 1214
		public object this[string name]
		{
			get
			{
				HttpStaticObjectsEntry httpStaticObjectsEntry = (HttpStaticObjectsEntry)this._objects[name];
				if (httpStaticObjectsEntry == null)
				{
					return null;
				}
				return httpStaticObjectsEntry.Instance;
			}
		}

		// Token: 0x06000D2A RID: 3370 RVA: 0x00024EF6 File Offset: 0x000230F6
		public object GetObject(string name)
		{
			return this[name];
		}

		// Token: 0x170004BF RID: 1215
		// (get) Token: 0x06000D2B RID: 3371 RVA: 0x00024EFF File Offset: 0x000230FF
		public int Count
		{
			get
			{
				return this._objects.Count;
			}
		}

		// Token: 0x06000D2C RID: 3372 RVA: 0x00024F0C File Offset: 0x0002310C
		public IEnumerator GetEnumerator()
		{
			return new HttpStaticObjectsEnumerator(this._objects.GetEnumerator());
		}

		// Token: 0x06000D2D RID: 3373 RVA: 0x00024F20 File Offset: 0x00023120
		public void CopyTo(Array array, int index)
		{
			foreach (object value in this)
			{
				array.SetValue(value, index++);
			}
		}

		// Token: 0x170004C0 RID: 1216
		// (get) Token: 0x06000D2E RID: 3374 RVA: 0x00004441 File Offset: 0x00002641
		public object SyncRoot
		{
			get
			{
				return this;
			}
		}

		// Token: 0x170004C1 RID: 1217
		// (get) Token: 0x06000D2F RID: 3375 RVA: 0x000098C3 File Offset: 0x00007AC3
		public bool IsReadOnly
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170004C2 RID: 1218
		// (get) Token: 0x06000D30 RID: 3376 RVA: 0x0000782E File Offset: 0x00005A2E
		public bool IsSynchronized
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06000D31 RID: 3377 RVA: 0x00024F50 File Offset: 0x00023150
		public void Serialize(BinaryWriter writer)
		{
			writer.Write(this.Count);
			IDictionaryEnumerator enumerator = this._objects.GetEnumerator();
			while (enumerator.MoveNext())
			{
				HttpStaticObjectsEntry httpStaticObjectsEntry = (HttpStaticObjectsEntry)enumerator.Value;
				writer.Write(httpStaticObjectsEntry.Name);
				bool hasInstance = httpStaticObjectsEntry.HasInstance;
				writer.Write(hasInstance);
				if (hasInstance)
				{
					AltSerialization.WriteValueToStream(httpStaticObjectsEntry.Instance, writer);
				}
				else
				{
					writer.Write(httpStaticObjectsEntry.ObjectType.FullName);
					writer.Write(httpStaticObjectsEntry.LateBound);
				}
			}
		}

		// Token: 0x06000D32 RID: 3378 RVA: 0x00024FD4 File Offset: 0x000231D4
		public static HttpStaticObjectsCollection Deserialize(BinaryReader reader)
		{
			HttpStaticObjectsCollection httpStaticObjectsCollection = new HttpStaticObjectsCollection();
			int num = reader.ReadInt32();
			while (num-- > 0)
			{
				string text = reader.ReadString();
				bool flag = reader.ReadBoolean();
				HttpStaticObjectsEntry value;
				if (flag)
				{
					object instance = AltSerialization.ReadValueFromStream(reader);
					value = new HttpStaticObjectsEntry(text, instance, 0);
				}
				else
				{
					string typeName = reader.ReadString();
					bool lateBound = reader.ReadBoolean();
					value = new HttpStaticObjectsEntry(text, Type.GetType(typeName), lateBound);
				}
				httpStaticObjectsCollection._objects.Add(text, value);
			}
			return httpStaticObjectsCollection;
		}

		// Token: 0x040004E3 RID: 1251
		private IDictionary _objects = new Hashtable(StringComparer.OrdinalIgnoreCase);
	}
}
