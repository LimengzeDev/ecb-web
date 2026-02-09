using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.Common;
using System.Globalization;

namespace System.Data.OleDb
{
	// Token: 0x0200025A RID: 602
	[Editor("Microsoft.VSDesigner.Data.Design.DBParametersEditor, Microsoft.VSDesigner, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", "System.Drawing.Design.UITypeEditor, System.Drawing, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[ListBindable(false)]
	public sealed class OleDbParameterCollection : DbParameterCollection
	{
		// Token: 0x06002619 RID: 9753 RVA: 0x001041B0 File Offset: 0x001035B0
		internal OleDbParameterCollection()
		{
		}

		// Token: 0x1700062E RID: 1582
		// (get) Token: 0x0600261A RID: 9754 RVA: 0x001041C4 File Offset: 0x001035C4
		internal int ChangeID
		{
			get
			{
				return this._changeID;
			}
		}

		// Token: 0x1700062F RID: 1583
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public OleDbParameter this[int index]
		{
			get
			{
				return (OleDbParameter)this.GetParameter(index);
			}
			set
			{
				this.SetParameter(index, value);
			}
		}

		// Token: 0x17000630 RID: 1584
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public OleDbParameter this[string parameterName]
		{
			get
			{
				return (OleDbParameter)this.GetParameter(parameterName);
			}
			set
			{
				this.SetParameter(parameterName, value);
			}
		}

		// Token: 0x0600261F RID: 9759 RVA: 0x00104240 File Offset: 0x00103640
		public OleDbParameter Add(OleDbParameter value)
		{
			this.Add(value);
			return value;
		}

		// Token: 0x06002620 RID: 9760 RVA: 0x00104258 File Offset: 0x00103658
		[Obsolete("Add(String parameterName, Object value) has been deprecated.  Use AddWithValue(String parameterName, Object value).  http://go.microsoft.com/fwlink/?linkid=14202", false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public OleDbParameter Add(string parameterName, object value)
		{
			return this.Add(new OleDbParameter(parameterName, value));
		}

		// Token: 0x06002621 RID: 9761 RVA: 0x00104274 File Offset: 0x00103674
		public OleDbParameter AddWithValue(string parameterName, object value)
		{
			return this.Add(new OleDbParameter(parameterName, value));
		}

		// Token: 0x06002622 RID: 9762 RVA: 0x00104290 File Offset: 0x00103690
		public OleDbParameter Add(string parameterName, OleDbType oleDbType)
		{
			return this.Add(new OleDbParameter(parameterName, oleDbType));
		}

		// Token: 0x06002623 RID: 9763 RVA: 0x001042AC File Offset: 0x001036AC
		public OleDbParameter Add(string parameterName, OleDbType oleDbType, int size)
		{
			return this.Add(new OleDbParameter(parameterName, oleDbType, size));
		}

		// Token: 0x06002624 RID: 9764 RVA: 0x001042C8 File Offset: 0x001036C8
		public OleDbParameter Add(string parameterName, OleDbType oleDbType, int size, string sourceColumn)
		{
			return this.Add(new OleDbParameter(parameterName, oleDbType, size, sourceColumn));
		}

		// Token: 0x06002625 RID: 9765 RVA: 0x001042E8 File Offset: 0x001036E8
		public void AddRange(OleDbParameter[] values)
		{
			this.AddRange(values);
		}

		// Token: 0x06002626 RID: 9766 RVA: 0x001042FC File Offset: 0x001036FC
		public override bool Contains(string value)
		{
			return -1 != this.IndexOf(value);
		}

		// Token: 0x06002627 RID: 9767 RVA: 0x00104318 File Offset: 0x00103718
		public bool Contains(OleDbParameter value)
		{
			return -1 != this.IndexOf(value);
		}

		// Token: 0x06002628 RID: 9768 RVA: 0x00104334 File Offset: 0x00103734
		public void CopyTo(OleDbParameter[] array, int index)
		{
			this.CopyTo(array, index);
		}

		// Token: 0x06002629 RID: 9769 RVA: 0x0010434C File Offset: 0x0010374C
		public int IndexOf(OleDbParameter value)
		{
			return this.IndexOf(value);
		}

		// Token: 0x0600262A RID: 9770 RVA: 0x00104360 File Offset: 0x00103760
		public void Insert(int index, OleDbParameter value)
		{
			this.Insert(index, value);
		}

		// Token: 0x0600262B RID: 9771 RVA: 0x00104378 File Offset: 0x00103778
		private void OnChange()
		{
			this._changeID++;
		}

		// Token: 0x0600262C RID: 9772 RVA: 0x00104394 File Offset: 0x00103794
		public void Remove(OleDbParameter value)
		{
			this.Remove(value);
		}

		// Token: 0x17000631 RID: 1585
		// (get) Token: 0x0600262D RID: 9773 RVA: 0x001043A8 File Offset: 0x001037A8
		public override int Count
		{
			get
			{
				if (this._items == null)
				{
					return 0;
				}
				return this._items.Count;
			}
		}

		// Token: 0x17000632 RID: 1586
		// (get) Token: 0x0600262E RID: 9774 RVA: 0x001043CC File Offset: 0x001037CC
		private List<OleDbParameter> InnerList
		{
			get
			{
				List<OleDbParameter> list = this._items;
				if (list == null)
				{
					list = new List<OleDbParameter>();
					this._items = list;
				}
				return list;
			}
		}

		// Token: 0x17000633 RID: 1587
		// (get) Token: 0x0600262F RID: 9775 RVA: 0x001043F4 File Offset: 0x001037F4
		public override bool IsFixedSize
		{
			get
			{
				return ((IList)this.InnerList).IsFixedSize;
			}
		}

		// Token: 0x17000634 RID: 1588
		// (get) Token: 0x06002630 RID: 9776 RVA: 0x0010440C File Offset: 0x0010380C
		public override bool IsReadOnly
		{
			get
			{
				return ((IList)this.InnerList).IsReadOnly;
			}
		}

		// Token: 0x17000635 RID: 1589
		// (get) Token: 0x06002631 RID: 9777 RVA: 0x00104424 File Offset: 0x00103824
		public override bool IsSynchronized
		{
			get
			{
				return ((ICollection)this.InnerList).IsSynchronized;
			}
		}

		// Token: 0x17000636 RID: 1590
		// (get) Token: 0x06002632 RID: 9778 RVA: 0x0010443C File Offset: 0x0010383C
		public override object SyncRoot
		{
			get
			{
				return ((ICollection)this.InnerList).SyncRoot;
			}
		}

		// Token: 0x06002633 RID: 9779 RVA: 0x00104454 File Offset: 0x00103854
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override int Add(object value)
		{
			this.OnChange();
			this.ValidateType(value);
			this.Validate(-1, value);
			this.InnerList.Add((OleDbParameter)value);
			return this.Count - 1;
		}

		// Token: 0x06002634 RID: 9780 RVA: 0x00104490 File Offset: 0x00103890
		public override void AddRange(Array values)
		{
			this.OnChange();
			if (values == null)
			{
				throw ADP.ArgumentNull("values");
			}
			foreach (object value in values)
			{
				this.ValidateType(value);
			}
			foreach (object obj in values)
			{
				OleDbParameter oleDbParameter = (OleDbParameter)obj;
				this.Validate(-1, oleDbParameter);
				this.InnerList.Add(oleDbParameter);
			}
		}

		// Token: 0x06002635 RID: 9781 RVA: 0x00104560 File Offset: 0x00103960
		private int CheckName(string parameterName)
		{
			int num = this.IndexOf(parameterName);
			if (num < 0)
			{
				throw ADP.ParametersSourceIndex(parameterName, this, OleDbParameterCollection.ItemType);
			}
			return num;
		}

		// Token: 0x06002636 RID: 9782 RVA: 0x00104588 File Offset: 0x00103988
		public override void Clear()
		{
			this.OnChange();
			List<OleDbParameter> innerList = this.InnerList;
			if (innerList != null)
			{
				foreach (OleDbParameter oleDbParameter in innerList)
				{
					oleDbParameter.ResetParent();
				}
				innerList.Clear();
			}
		}

		// Token: 0x06002637 RID: 9783 RVA: 0x001045F8 File Offset: 0x001039F8
		public override bool Contains(object value)
		{
			return -1 != this.IndexOf(value);
		}

		// Token: 0x06002638 RID: 9784 RVA: 0x00104614 File Offset: 0x00103A14
		public override void CopyTo(Array array, int index)
		{
			((ICollection)this.InnerList).CopyTo(array, index);
		}

		// Token: 0x06002639 RID: 9785 RVA: 0x00104630 File Offset: 0x00103A30
		public override IEnumerator GetEnumerator()
		{
			return ((IEnumerable)this.InnerList).GetEnumerator();
		}

		// Token: 0x0600263A RID: 9786 RVA: 0x00104648 File Offset: 0x00103A48
		protected override DbParameter GetParameter(int index)
		{
			this.RangeCheck(index);
			return this.InnerList[index];
		}

		// Token: 0x0600263B RID: 9787 RVA: 0x00104668 File Offset: 0x00103A68
		protected override DbParameter GetParameter(string parameterName)
		{
			int num = this.IndexOf(parameterName);
			if (num < 0)
			{
				throw ADP.ParametersSourceIndex(parameterName, this, OleDbParameterCollection.ItemType);
			}
			return this.InnerList[num];
		}

		// Token: 0x0600263C RID: 9788 RVA: 0x0010469C File Offset: 0x00103A9C
		private static int IndexOf(IEnumerable items, string parameterName)
		{
			if (items != null)
			{
				int num = 0;
				foreach (object obj in items)
				{
					OleDbParameter oleDbParameter = (OleDbParameter)obj;
					if (ADP.SrcCompare(parameterName, oleDbParameter.ParameterName) == 0)
					{
						return num;
					}
					num++;
				}
				num = 0;
				foreach (object obj2 in items)
				{
					OleDbParameter oleDbParameter2 = (OleDbParameter)obj2;
					if (ADP.DstCompare(parameterName, oleDbParameter2.ParameterName) == 0)
					{
						return num;
					}
					num++;
				}
				return -1;
			}
			return -1;
		}

		// Token: 0x0600263D RID: 9789 RVA: 0x00104780 File Offset: 0x00103B80
		public override int IndexOf(string parameterName)
		{
			return OleDbParameterCollection.IndexOf(this.InnerList, parameterName);
		}

		// Token: 0x0600263E RID: 9790 RVA: 0x0010479C File Offset: 0x00103B9C
		public override int IndexOf(object value)
		{
			if (value != null)
			{
				this.ValidateType(value);
				List<OleDbParameter> innerList = this.InnerList;
				if (innerList != null)
				{
					int count = innerList.Count;
					for (int i = 0; i < count; i++)
					{
						if (value == innerList[i])
						{
							return i;
						}
					}
				}
			}
			return -1;
		}

		// Token: 0x0600263F RID: 9791 RVA: 0x001047E0 File Offset: 0x00103BE0
		public override void Insert(int index, object value)
		{
			this.OnChange();
			this.ValidateType(value);
			this.Validate(-1, (OleDbParameter)value);
			this.InnerList.Insert(index, (OleDbParameter)value);
		}

		// Token: 0x06002640 RID: 9792 RVA: 0x0010481C File Offset: 0x00103C1C
		private void RangeCheck(int index)
		{
			if (index < 0 || this.Count <= index)
			{
				throw ADP.ParametersMappingIndex(index, this);
			}
		}

		// Token: 0x06002641 RID: 9793 RVA: 0x00104840 File Offset: 0x00103C40
		public override void Remove(object value)
		{
			this.OnChange();
			this.ValidateType(value);
			int num = this.IndexOf(value);
			if (-1 != num)
			{
				this.RemoveIndex(num);
				return;
			}
			if (this != ((OleDbParameter)value).CompareExchangeParent(null, this))
			{
				throw ADP.CollectionRemoveInvalidObject(OleDbParameterCollection.ItemType, this);
			}
		}

		// Token: 0x06002642 RID: 9794 RVA: 0x0010488C File Offset: 0x00103C8C
		public override void RemoveAt(int index)
		{
			this.OnChange();
			this.RangeCheck(index);
			this.RemoveIndex(index);
		}

		// Token: 0x06002643 RID: 9795 RVA: 0x001048B0 File Offset: 0x00103CB0
		public override void RemoveAt(string parameterName)
		{
			this.OnChange();
			int index = this.CheckName(parameterName);
			this.RemoveIndex(index);
		}

		// Token: 0x06002644 RID: 9796 RVA: 0x001048D4 File Offset: 0x00103CD4
		private void RemoveIndex(int index)
		{
			List<OleDbParameter> innerList = this.InnerList;
			OleDbParameter oleDbParameter = innerList[index];
			innerList.RemoveAt(index);
			oleDbParameter.ResetParent();
		}

		// Token: 0x06002645 RID: 9797 RVA: 0x00104900 File Offset: 0x00103D00
		private void Replace(int index, object newValue)
		{
			List<OleDbParameter> innerList = this.InnerList;
			this.ValidateType(newValue);
			this.Validate(index, newValue);
			OleDbParameter oleDbParameter = innerList[index];
			innerList[index] = (OleDbParameter)newValue;
			oleDbParameter.ResetParent();
		}

		// Token: 0x06002646 RID: 9798 RVA: 0x00104940 File Offset: 0x00103D40
		protected override void SetParameter(int index, DbParameter value)
		{
			this.OnChange();
			this.RangeCheck(index);
			this.Replace(index, value);
		}

		// Token: 0x06002647 RID: 9799 RVA: 0x00104964 File Offset: 0x00103D64
		protected override void SetParameter(string parameterName, DbParameter value)
		{
			this.OnChange();
			int num = this.IndexOf(parameterName);
			if (num < 0)
			{
				throw ADP.ParametersSourceIndex(parameterName, this, OleDbParameterCollection.ItemType);
			}
			this.Replace(num, value);
		}

		// Token: 0x06002648 RID: 9800 RVA: 0x00104998 File Offset: 0x00103D98
		private void Validate(int index, object value)
		{
			if (value == null)
			{
				throw ADP.ParameterNull("value", this, OleDbParameterCollection.ItemType);
			}
			object obj = ((OleDbParameter)value).CompareExchangeParent(this, null);
			if (obj != null)
			{
				if (this != obj)
				{
					throw ADP.ParametersIsNotParent(OleDbParameterCollection.ItemType, this);
				}
				if (index != this.IndexOf(value))
				{
					throw ADP.ParametersIsParent(OleDbParameterCollection.ItemType, this);
				}
			}
			string text = ((OleDbParameter)value).ParameterName;
			if (text.Length == 0)
			{
				index = 1;
				do
				{
					text = "Parameter" + index.ToString(CultureInfo.CurrentCulture);
					index++;
				}
				while (-1 != this.IndexOf(text));
				((OleDbParameter)value).ParameterName = text;
			}
		}

		// Token: 0x06002649 RID: 9801 RVA: 0x00104A3C File Offset: 0x00103E3C
		private void ValidateType(object value)
		{
			if (value == null)
			{
				throw ADP.ParameterNull("value", this, OleDbParameterCollection.ItemType);
			}
			if (!OleDbParameterCollection.ItemType.IsInstanceOfType(value))
			{
				throw ADP.InvalidParameterType(this, OleDbParameterCollection.ItemType, value);
			}
		}

		// Token: 0x0400175F RID: 5983
		private int _changeID;

		// Token: 0x04001760 RID: 5984
		private static Type ItemType = typeof(OleDbParameter);

		// Token: 0x04001761 RID: 5985
		private List<OleDbParameter> _items;
	}
}
