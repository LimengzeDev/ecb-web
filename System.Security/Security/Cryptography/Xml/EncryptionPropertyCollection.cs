using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Security.Permissions;

namespace System.Security.Cryptography.Xml
{
	// Token: 0x0200003F RID: 63
	[HostProtection(SecurityAction.LinkDemand, MayLeakOnAbort = true)]
	public sealed class EncryptionPropertyCollection : IList, ICollection, IEnumerable
	{
		// Token: 0x060001D1 RID: 465 RVA: 0x00008281 File Offset: 0x00006481
		public EncryptionPropertyCollection()
		{
			this.m_props = new ArrayList();
		}

		// Token: 0x060001D2 RID: 466 RVA: 0x00008294 File Offset: 0x00006494
		public IEnumerator GetEnumerator()
		{
			return this.m_props.GetEnumerator();
		}

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x060001D3 RID: 467 RVA: 0x000082A1 File Offset: 0x000064A1
		public int Count
		{
			get
			{
				return this.m_props.Count;
			}
		}

		// Token: 0x060001D4 RID: 468 RVA: 0x000082AE File Offset: 0x000064AE
		int IList.Add(object value)
		{
			if (!(value is EncryptionProperty))
			{
				throw new ArgumentException(SecurityResources.GetResourceString("Cryptography_Xml_IncorrectObjectType"), "value");
			}
			return this.m_props.Add(value);
		}

		// Token: 0x060001D5 RID: 469 RVA: 0x000082D9 File Offset: 0x000064D9
		public int Add(EncryptionProperty value)
		{
			return this.m_props.Add(value);
		}

		// Token: 0x060001D6 RID: 470 RVA: 0x000082E7 File Offset: 0x000064E7
		public void Clear()
		{
			this.m_props.Clear();
		}

		// Token: 0x060001D7 RID: 471 RVA: 0x000082F4 File Offset: 0x000064F4
		bool IList.Contains(object value)
		{
			if (!(value is EncryptionProperty))
			{
				throw new ArgumentException(SecurityResources.GetResourceString("Cryptography_Xml_IncorrectObjectType"), "value");
			}
			return this.m_props.Contains(value);
		}

		// Token: 0x060001D8 RID: 472 RVA: 0x0000831F File Offset: 0x0000651F
		public bool Contains(EncryptionProperty value)
		{
			return this.m_props.Contains(value);
		}

		// Token: 0x060001D9 RID: 473 RVA: 0x0000832D File Offset: 0x0000652D
		int IList.IndexOf(object value)
		{
			if (!(value is EncryptionProperty))
			{
				throw new ArgumentException(SecurityResources.GetResourceString("Cryptography_Xml_IncorrectObjectType"), "value");
			}
			return this.m_props.IndexOf(value);
		}

		// Token: 0x060001DA RID: 474 RVA: 0x00008358 File Offset: 0x00006558
		public int IndexOf(EncryptionProperty value)
		{
			return this.m_props.IndexOf(value);
		}

		// Token: 0x060001DB RID: 475 RVA: 0x00008366 File Offset: 0x00006566
		void IList.Insert(int index, object value)
		{
			if (!(value is EncryptionProperty))
			{
				throw new ArgumentException(SecurityResources.GetResourceString("Cryptography_Xml_IncorrectObjectType"), "value");
			}
			this.m_props.Insert(index, value);
		}

		// Token: 0x060001DC RID: 476 RVA: 0x00008392 File Offset: 0x00006592
		public void Insert(int index, EncryptionProperty value)
		{
			this.m_props.Insert(index, value);
		}

		// Token: 0x060001DD RID: 477 RVA: 0x000083A1 File Offset: 0x000065A1
		void IList.Remove(object value)
		{
			if (!(value is EncryptionProperty))
			{
				throw new ArgumentException(SecurityResources.GetResourceString("Cryptography_Xml_IncorrectObjectType"), "value");
			}
			this.m_props.Remove(value);
		}

		// Token: 0x060001DE RID: 478 RVA: 0x000083CC File Offset: 0x000065CC
		public void Remove(EncryptionProperty value)
		{
			this.m_props.Remove(value);
		}

		// Token: 0x060001DF RID: 479 RVA: 0x000083DA File Offset: 0x000065DA
		public void RemoveAt(int index)
		{
			this.m_props.RemoveAt(index);
		}

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x060001E0 RID: 480 RVA: 0x000083E8 File Offset: 0x000065E8
		public bool IsFixedSize
		{
			get
			{
				return this.m_props.IsFixedSize;
			}
		}

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x060001E1 RID: 481 RVA: 0x000083F5 File Offset: 0x000065F5
		public bool IsReadOnly
		{
			get
			{
				return this.m_props.IsReadOnly;
			}
		}

		// Token: 0x060001E2 RID: 482 RVA: 0x00008402 File Offset: 0x00006602
		public EncryptionProperty Item(int index)
		{
			return (EncryptionProperty)this.m_props[index];
		}

		// Token: 0x1700005D RID: 93
		[IndexerName("ItemOf")]
		public EncryptionProperty this[int index]
		{
			get
			{
				return (EncryptionProperty)((IList)this)[index];
			}
			set
			{
				((IList)this)[index] = value;
			}
		}

		// Token: 0x1700005E RID: 94
		object IList.this[int index]
		{
			get
			{
				return this.m_props[index];
			}
			set
			{
				if (!(value is EncryptionProperty))
				{
					throw new ArgumentException(SecurityResources.GetResourceString("Cryptography_Xml_IncorrectObjectType"), "value");
				}
				this.m_props[index] = value;
			}
		}

		// Token: 0x060001E7 RID: 487 RVA: 0x0000845D File Offset: 0x0000665D
		public void CopyTo(Array array, int index)
		{
			this.m_props.CopyTo(array, index);
		}

		// Token: 0x060001E8 RID: 488 RVA: 0x0000845D File Offset: 0x0000665D
		public void CopyTo(EncryptionProperty[] array, int index)
		{
			this.m_props.CopyTo(array, index);
		}

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x060001E9 RID: 489 RVA: 0x0000846C File Offset: 0x0000666C
		public object SyncRoot
		{
			get
			{
				return this.m_props.SyncRoot;
			}
		}

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x060001EA RID: 490 RVA: 0x00008479 File Offset: 0x00006679
		public bool IsSynchronized
		{
			get
			{
				return this.m_props.IsSynchronized;
			}
		}

		// Token: 0x040003C6 RID: 966
		private ArrayList m_props;
	}
}
