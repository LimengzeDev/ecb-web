using System;
using System.Collections;
using System.Design;
using System.Globalization;

namespace System.Web.UI.Design
{
	// Token: 0x02000035 RID: 53
	public class DesignerRegionCollection : IList, ICollection, IEnumerable
	{
		// Token: 0x060001C3 RID: 451 RVA: 0x0000362F File Offset: 0x0000182F
		public DesignerRegionCollection()
		{
		}

		// Token: 0x060001C4 RID: 452 RVA: 0x0000CD8D File Offset: 0x0000AF8D
		public DesignerRegionCollection(ControlDesigner owner)
		{
			this._owner = owner;
		}

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x060001C5 RID: 453 RVA: 0x0000CD9C File Offset: 0x0000AF9C
		public int Count
		{
			get
			{
				return this.InternalList.Count;
			}
		}

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x060001C6 RID: 454 RVA: 0x0000CDA9 File Offset: 0x0000AFA9
		private ArrayList InternalList
		{
			get
			{
				if (this._list == null)
				{
					this._list = new ArrayList();
				}
				return this._list;
			}
		}

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x060001C7 RID: 455 RVA: 0x0000CDC4 File Offset: 0x0000AFC4
		public bool IsFixedSize
		{
			get
			{
				return this.InternalList.IsFixedSize;
			}
		}

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x060001C8 RID: 456 RVA: 0x0000CDD1 File Offset: 0x0000AFD1
		public bool IsReadOnly
		{
			get
			{
				return this.InternalList.IsReadOnly;
			}
		}

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x060001C9 RID: 457 RVA: 0x0000CDDE File Offset: 0x0000AFDE
		public bool IsSynchronized
		{
			get
			{
				return this.InternalList.IsSynchronized;
			}
		}

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x060001CA RID: 458 RVA: 0x0000CDEB File Offset: 0x0000AFEB
		public ControlDesigner Owner
		{
			get
			{
				return this._owner;
			}
		}

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x060001CB RID: 459 RVA: 0x0000CDF3 File Offset: 0x0000AFF3
		public object SyncRoot
		{
			get
			{
				return this.InternalList.SyncRoot;
			}
		}

		// Token: 0x17000068 RID: 104
		public DesignerRegion this[int index]
		{
			get
			{
				return (DesignerRegion)this.InternalList[index];
			}
			set
			{
				this.InternalList[index] = value;
			}
		}

		// Token: 0x060001CE RID: 462 RVA: 0x0000CE22 File Offset: 0x0000B022
		public int Add(DesignerRegion region)
		{
			return this.InternalList.Add(region);
		}

		// Token: 0x060001CF RID: 463 RVA: 0x0000CE30 File Offset: 0x0000B030
		public void Clear()
		{
			this.InternalList.Clear();
		}

		// Token: 0x060001D0 RID: 464 RVA: 0x0000CE3D File Offset: 0x0000B03D
		public void CopyTo(Array array, int index)
		{
			this.InternalList.CopyTo(array, index);
		}

		// Token: 0x060001D1 RID: 465 RVA: 0x0000CE4C File Offset: 0x0000B04C
		public IEnumerator GetEnumerator()
		{
			return this.InternalList.GetEnumerator();
		}

		// Token: 0x060001D2 RID: 466 RVA: 0x0000CE59 File Offset: 0x0000B059
		public bool Contains(DesignerRegion region)
		{
			return this.InternalList.Contains(region);
		}

		// Token: 0x060001D3 RID: 467 RVA: 0x0000CE67 File Offset: 0x0000B067
		public int IndexOf(DesignerRegion region)
		{
			return this.InternalList.IndexOf(region);
		}

		// Token: 0x060001D4 RID: 468 RVA: 0x0000CE75 File Offset: 0x0000B075
		public void Insert(int index, DesignerRegion region)
		{
			this.InternalList.Insert(index, region);
		}

		// Token: 0x060001D5 RID: 469 RVA: 0x0000CE84 File Offset: 0x0000B084
		public void Remove(DesignerRegion region)
		{
			this.InternalList.Remove(region);
		}

		// Token: 0x060001D6 RID: 470 RVA: 0x0000CE92 File Offset: 0x0000B092
		public void RemoveAt(int index)
		{
			this.InternalList.RemoveAt(index);
		}

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x060001D7 RID: 471 RVA: 0x0000CEA0 File Offset: 0x0000B0A0
		int ICollection.Count
		{
			get
			{
				return this.Count;
			}
		}

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x060001D8 RID: 472 RVA: 0x0000CEA8 File Offset: 0x0000B0A8
		bool IList.IsFixedSize
		{
			get
			{
				return this.IsFixedSize;
			}
		}

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x060001D9 RID: 473 RVA: 0x0000CEB0 File Offset: 0x0000B0B0
		bool IList.IsReadOnly
		{
			get
			{
				return this.IsReadOnly;
			}
		}

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x060001DA RID: 474 RVA: 0x0000CEB8 File Offset: 0x0000B0B8
		bool ICollection.IsSynchronized
		{
			get
			{
				return this.IsSynchronized;
			}
		}

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x060001DB RID: 475 RVA: 0x0000CEC0 File Offset: 0x0000B0C0
		object ICollection.SyncRoot
		{
			get
			{
				return this.SyncRoot;
			}
		}

		// Token: 0x1700006E RID: 110
		object IList.this[int index]
		{
			get
			{
				return this[index];
			}
			set
			{
				if (!(value is DesignerRegion))
				{
					throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, SR.GetString("WrongType"), new object[]
					{
						"DesignerRegion"
					}), "value");
				}
				this[index] = (DesignerRegion)value;
			}
		}

		// Token: 0x060001DE RID: 478 RVA: 0x0000CF24 File Offset: 0x0000B124
		int IList.Add(object o)
		{
			if (!(o is DesignerRegion))
			{
				throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, SR.GetString("WrongType"), new object[]
				{
					"DesignerRegion"
				}), "o");
			}
			return this.Add((DesignerRegion)o);
		}

		// Token: 0x060001DF RID: 479 RVA: 0x0000CF72 File Offset: 0x0000B172
		void IList.Clear()
		{
			this.Clear();
		}

		// Token: 0x060001E0 RID: 480 RVA: 0x0000CF7C File Offset: 0x0000B17C
		bool IList.Contains(object o)
		{
			if (!(o is DesignerRegion))
			{
				throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, SR.GetString("WrongType"), new object[]
				{
					"DesignerRegion"
				}), "o");
			}
			return this.Contains((DesignerRegion)o);
		}

		// Token: 0x060001E1 RID: 481 RVA: 0x0000CFCA File Offset: 0x0000B1CA
		void ICollection.CopyTo(Array array, int index)
		{
			this.CopyTo(array, index);
		}

		// Token: 0x060001E2 RID: 482 RVA: 0x0000CFD4 File Offset: 0x0000B1D4
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x060001E3 RID: 483 RVA: 0x0000CFDC File Offset: 0x0000B1DC
		int IList.IndexOf(object o)
		{
			if (!(o is DesignerRegion))
			{
				throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, SR.GetString("WrongType"), new object[]
				{
					"DesignerRegion"
				}), "o");
			}
			return this.IndexOf((DesignerRegion)o);
		}

		// Token: 0x060001E4 RID: 484 RVA: 0x0000D02C File Offset: 0x0000B22C
		void IList.Insert(int index, object o)
		{
			if (!(o is DesignerRegion))
			{
				throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, SR.GetString("WrongType"), new object[]
				{
					"DesignerRegion"
				}), "o");
			}
			this.Insert(index, (DesignerRegion)o);
		}

		// Token: 0x060001E5 RID: 485 RVA: 0x0000D07C File Offset: 0x0000B27C
		void IList.Remove(object o)
		{
			if (!(o is DesignerRegion))
			{
				throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, SR.GetString("WrongType"), new object[]
				{
					"DesignerRegion"
				}), "o");
			}
			this.Remove((DesignerRegion)o);
		}

		// Token: 0x060001E6 RID: 486 RVA: 0x0000D0CA File Offset: 0x0000B2CA
		void IList.RemoveAt(int index)
		{
			this.RemoveAt(index);
		}

		// Token: 0x0400012B RID: 299
		private ArrayList _list;

		// Token: 0x0400012C RID: 300
		private ControlDesigner _owner;
	}
}
