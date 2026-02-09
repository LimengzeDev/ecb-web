using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Security.Permissions;

namespace System.Security.Cryptography.Xml
{
	// Token: 0x02000037 RID: 55
	[HostProtection(SecurityAction.LinkDemand, MayLeakOnAbort = true)]
	public sealed class ReferenceList : IList, ICollection, IEnumerable
	{
		// Token: 0x06000179 RID: 377 RVA: 0x00007835 File Offset: 0x00005A35
		public ReferenceList()
		{
			this.m_references = new ArrayList();
		}

		// Token: 0x0600017A RID: 378 RVA: 0x00007848 File Offset: 0x00005A48
		public IEnumerator GetEnumerator()
		{
			return this.m_references.GetEnumerator();
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x0600017B RID: 379 RVA: 0x00007855 File Offset: 0x00005A55
		public int Count
		{
			get
			{
				return this.m_references.Count;
			}
		}

		// Token: 0x0600017C RID: 380 RVA: 0x00007864 File Offset: 0x00005A64
		public int Add(object value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			if (!(value is DataReference) && !(value is KeyReference))
			{
				throw new ArgumentException(SecurityResources.GetResourceString("Cryptography_Xml_IncorrectObjectType"), "value");
			}
			return this.m_references.Add(value);
		}

		// Token: 0x0600017D RID: 381 RVA: 0x000078B0 File Offset: 0x00005AB0
		public void Clear()
		{
			this.m_references.Clear();
		}

		// Token: 0x0600017E RID: 382 RVA: 0x000078BD File Offset: 0x00005ABD
		public bool Contains(object value)
		{
			return this.m_references.Contains(value);
		}

		// Token: 0x0600017F RID: 383 RVA: 0x000078CB File Offset: 0x00005ACB
		public int IndexOf(object value)
		{
			return this.m_references.IndexOf(value);
		}

		// Token: 0x06000180 RID: 384 RVA: 0x000078DC File Offset: 0x00005ADC
		public void Insert(int index, object value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			if (!(value is DataReference) && !(value is KeyReference))
			{
				throw new ArgumentException(SecurityResources.GetResourceString("Cryptography_Xml_IncorrectObjectType"), "value");
			}
			this.m_references.Insert(index, value);
		}

		// Token: 0x06000181 RID: 385 RVA: 0x00007929 File Offset: 0x00005B29
		public void Remove(object value)
		{
			this.m_references.Remove(value);
		}

		// Token: 0x06000182 RID: 386 RVA: 0x00007937 File Offset: 0x00005B37
		public void RemoveAt(int index)
		{
			this.m_references.RemoveAt(index);
		}

		// Token: 0x06000183 RID: 387 RVA: 0x00007945 File Offset: 0x00005B45
		public EncryptedReference Item(int index)
		{
			return (EncryptedReference)this.m_references[index];
		}

		// Token: 0x1700003F RID: 63
		[IndexerName("ItemOf")]
		public EncryptedReference this[int index]
		{
			get
			{
				return this.Item(index);
			}
			set
			{
				((IList)this)[index] = value;
			}
		}

		// Token: 0x17000040 RID: 64
		object IList.this[int index]
		{
			get
			{
				return this.m_references[index];
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				if (!(value is DataReference) && !(value is KeyReference))
				{
					throw new ArgumentException(SecurityResources.GetResourceString("Cryptography_Xml_IncorrectObjectType"), "value");
				}
				this.m_references[index] = value;
			}
		}

		// Token: 0x06000188 RID: 392 RVA: 0x000079C9 File Offset: 0x00005BC9
		public void CopyTo(Array array, int index)
		{
			this.m_references.CopyTo(array, index);
		}

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x06000189 RID: 393 RVA: 0x000079D8 File Offset: 0x00005BD8
		bool IList.IsFixedSize
		{
			get
			{
				return this.m_references.IsFixedSize;
			}
		}

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x0600018A RID: 394 RVA: 0x000079E5 File Offset: 0x00005BE5
		bool IList.IsReadOnly
		{
			get
			{
				return this.m_references.IsReadOnly;
			}
		}

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x0600018B RID: 395 RVA: 0x000079F2 File Offset: 0x00005BF2
		public object SyncRoot
		{
			get
			{
				return this.m_references.SyncRoot;
			}
		}

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x0600018C RID: 396 RVA: 0x000079FF File Offset: 0x00005BFF
		public bool IsSynchronized
		{
			get
			{
				return this.m_references.IsSynchronized;
			}
		}

		// Token: 0x040003B0 RID: 944
		private ArrayList m_references;
	}
}
