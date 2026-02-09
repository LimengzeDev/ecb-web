using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.Common;
using System.Globalization;

namespace System.Data.Odbc
{
	// Token: 0x020002A7 RID: 679
	[Editor("Microsoft.VSDesigner.Data.Design.DBParametersEditor, Microsoft.VSDesigner, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", "System.Drawing.Design.UITypeEditor, System.Drawing, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[ListBindable(false)]
	public sealed class OdbcParameterCollection : DbParameterCollection
	{
		// Token: 0x0600296C RID: 10604 RVA: 0x001152EC File Offset: 0x001146EC
		internal OdbcParameterCollection()
		{
		}

		// Token: 0x170006C2 RID: 1730
		// (get) Token: 0x0600296D RID: 10605 RVA: 0x00115300 File Offset: 0x00114700
		// (set) Token: 0x0600296E RID: 10606 RVA: 0x00115314 File Offset: 0x00114714
		internal bool RebindCollection
		{
			get
			{
				return this._rebindCollection;
			}
			set
			{
				this._rebindCollection = value;
			}
		}

		// Token: 0x170006C3 RID: 1731
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public OdbcParameter this[int index]
		{
			get
			{
				return (OdbcParameter)this.GetParameter(index);
			}
			set
			{
				this.SetParameter(index, value);
			}
		}

		// Token: 0x170006C4 RID: 1732
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public OdbcParameter this[string parameterName]
		{
			get
			{
				return (OdbcParameter)this.GetParameter(parameterName);
			}
			set
			{
				this.SetParameter(parameterName, value);
			}
		}

		// Token: 0x06002973 RID: 10611 RVA: 0x00115390 File Offset: 0x00114790
		public OdbcParameter Add(OdbcParameter value)
		{
			this.Add(value);
			return value;
		}

		// Token: 0x06002974 RID: 10612 RVA: 0x001153A8 File Offset: 0x001147A8
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Obsolete("Add(String parameterName, Object value) has been deprecated.  Use AddWithValue(String parameterName, Object value).  http://go.microsoft.com/fwlink/?linkid=14202", false)]
		public OdbcParameter Add(string parameterName, object value)
		{
			return this.Add(new OdbcParameter(parameterName, value));
		}

		// Token: 0x06002975 RID: 10613 RVA: 0x001153C4 File Offset: 0x001147C4
		public OdbcParameter AddWithValue(string parameterName, object value)
		{
			return this.Add(new OdbcParameter(parameterName, value));
		}

		// Token: 0x06002976 RID: 10614 RVA: 0x001153E0 File Offset: 0x001147E0
		public OdbcParameter Add(string parameterName, OdbcType odbcType)
		{
			return this.Add(new OdbcParameter(parameterName, odbcType));
		}

		// Token: 0x06002977 RID: 10615 RVA: 0x001153FC File Offset: 0x001147FC
		public OdbcParameter Add(string parameterName, OdbcType odbcType, int size)
		{
			return this.Add(new OdbcParameter(parameterName, odbcType, size));
		}

		// Token: 0x06002978 RID: 10616 RVA: 0x00115418 File Offset: 0x00114818
		public OdbcParameter Add(string parameterName, OdbcType odbcType, int size, string sourceColumn)
		{
			return this.Add(new OdbcParameter(parameterName, odbcType, size, sourceColumn));
		}

		// Token: 0x06002979 RID: 10617 RVA: 0x00115438 File Offset: 0x00114838
		public void AddRange(OdbcParameter[] values)
		{
			this.AddRange(values);
		}

		// Token: 0x0600297A RID: 10618 RVA: 0x0011544C File Offset: 0x0011484C
		internal void Bind(OdbcCommand command, CMDWrapper cmdWrapper, CNativeBuffer parameterBuffer)
		{
			for (int i = 0; i < this.Count; i++)
			{
				this[i].Bind(cmdWrapper.StatementHandle, command, checked((short)(i + 1)), parameterBuffer, true);
			}
			this._rebindCollection = false;
		}

		// Token: 0x0600297B RID: 10619 RVA: 0x0011548C File Offset: 0x0011488C
		internal int CalcParameterBufferSize(OdbcCommand command)
		{
			int num = 0;
			for (int i = 0; i < this.Count; i++)
			{
				if (this._rebindCollection)
				{
					this[i].HasChanged = true;
				}
				this[i].PrepareForBind(command, (short)(i + 1), ref num);
				num = (num + (IntPtr.Size - 1) & ~(IntPtr.Size - 1));
			}
			return num;
		}

		// Token: 0x0600297C RID: 10620 RVA: 0x001154E8 File Offset: 0x001148E8
		internal void ClearBindings()
		{
			for (int i = 0; i < this.Count; i++)
			{
				this[i].ClearBinding();
			}
		}

		// Token: 0x0600297D RID: 10621 RVA: 0x00115514 File Offset: 0x00114914
		public override bool Contains(string value)
		{
			return -1 != this.IndexOf(value);
		}

		// Token: 0x0600297E RID: 10622 RVA: 0x00115530 File Offset: 0x00114930
		public bool Contains(OdbcParameter value)
		{
			return -1 != this.IndexOf(value);
		}

		// Token: 0x0600297F RID: 10623 RVA: 0x0011554C File Offset: 0x0011494C
		public void CopyTo(OdbcParameter[] array, int index)
		{
			this.CopyTo(array, index);
		}

		// Token: 0x06002980 RID: 10624 RVA: 0x00115564 File Offset: 0x00114964
		private void OnChange()
		{
			this._rebindCollection = true;
		}

		// Token: 0x06002981 RID: 10625 RVA: 0x00115578 File Offset: 0x00114978
		internal void GetOutputValues(CMDWrapper cmdWrapper)
		{
			if (!this._rebindCollection)
			{
				CNativeBuffer nativeParameterBuffer = cmdWrapper._nativeParameterBuffer;
				for (int i = 0; i < this.Count; i++)
				{
					this[i].GetOutputValue(nativeParameterBuffer);
				}
			}
		}

		// Token: 0x06002982 RID: 10626 RVA: 0x001155B4 File Offset: 0x001149B4
		public int IndexOf(OdbcParameter value)
		{
			return this.IndexOf(value);
		}

		// Token: 0x06002983 RID: 10627 RVA: 0x001155C8 File Offset: 0x001149C8
		public void Insert(int index, OdbcParameter value)
		{
			this.Insert(index, value);
		}

		// Token: 0x06002984 RID: 10628 RVA: 0x001155E0 File Offset: 0x001149E0
		public void Remove(OdbcParameter value)
		{
			this.Remove(value);
		}

		// Token: 0x170006C5 RID: 1733
		// (get) Token: 0x06002985 RID: 10629 RVA: 0x001155F4 File Offset: 0x001149F4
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

		// Token: 0x170006C6 RID: 1734
		// (get) Token: 0x06002986 RID: 10630 RVA: 0x00115618 File Offset: 0x00114A18
		private List<OdbcParameter> InnerList
		{
			get
			{
				List<OdbcParameter> list = this._items;
				if (list == null)
				{
					list = new List<OdbcParameter>();
					this._items = list;
				}
				return list;
			}
		}

		// Token: 0x170006C7 RID: 1735
		// (get) Token: 0x06002987 RID: 10631 RVA: 0x00115640 File Offset: 0x00114A40
		public override bool IsFixedSize
		{
			get
			{
				return ((IList)this.InnerList).IsFixedSize;
			}
		}

		// Token: 0x170006C8 RID: 1736
		// (get) Token: 0x06002988 RID: 10632 RVA: 0x00115658 File Offset: 0x00114A58
		public override bool IsReadOnly
		{
			get
			{
				return ((IList)this.InnerList).IsReadOnly;
			}
		}

		// Token: 0x170006C9 RID: 1737
		// (get) Token: 0x06002989 RID: 10633 RVA: 0x00115670 File Offset: 0x00114A70
		public override bool IsSynchronized
		{
			get
			{
				return ((ICollection)this.InnerList).IsSynchronized;
			}
		}

		// Token: 0x170006CA RID: 1738
		// (get) Token: 0x0600298A RID: 10634 RVA: 0x00115688 File Offset: 0x00114A88
		public override object SyncRoot
		{
			get
			{
				return ((ICollection)this.InnerList).SyncRoot;
			}
		}

		// Token: 0x0600298B RID: 10635 RVA: 0x001156A0 File Offset: 0x00114AA0
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override int Add(object value)
		{
			this.OnChange();
			this.ValidateType(value);
			this.Validate(-1, value);
			this.InnerList.Add((OdbcParameter)value);
			return this.Count - 1;
		}

		// Token: 0x0600298C RID: 10636 RVA: 0x001156DC File Offset: 0x00114ADC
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
				OdbcParameter odbcParameter = (OdbcParameter)obj;
				this.Validate(-1, odbcParameter);
				this.InnerList.Add(odbcParameter);
			}
		}

		// Token: 0x0600298D RID: 10637 RVA: 0x001157AC File Offset: 0x00114BAC
		private int CheckName(string parameterName)
		{
			int num = this.IndexOf(parameterName);
			if (num < 0)
			{
				throw ADP.ParametersSourceIndex(parameterName, this, OdbcParameterCollection.ItemType);
			}
			return num;
		}

		// Token: 0x0600298E RID: 10638 RVA: 0x001157D4 File Offset: 0x00114BD4
		public override void Clear()
		{
			this.OnChange();
			List<OdbcParameter> innerList = this.InnerList;
			if (innerList != null)
			{
				foreach (OdbcParameter odbcParameter in innerList)
				{
					odbcParameter.ResetParent();
				}
				innerList.Clear();
			}
		}

		// Token: 0x0600298F RID: 10639 RVA: 0x00115844 File Offset: 0x00114C44
		public override bool Contains(object value)
		{
			return -1 != this.IndexOf(value);
		}

		// Token: 0x06002990 RID: 10640 RVA: 0x00115860 File Offset: 0x00114C60
		public override void CopyTo(Array array, int index)
		{
			((ICollection)this.InnerList).CopyTo(array, index);
		}

		// Token: 0x06002991 RID: 10641 RVA: 0x0011587C File Offset: 0x00114C7C
		public override IEnumerator GetEnumerator()
		{
			return ((IEnumerable)this.InnerList).GetEnumerator();
		}

		// Token: 0x06002992 RID: 10642 RVA: 0x00115894 File Offset: 0x00114C94
		protected override DbParameter GetParameter(int index)
		{
			this.RangeCheck(index);
			return this.InnerList[index];
		}

		// Token: 0x06002993 RID: 10643 RVA: 0x001158B4 File Offset: 0x00114CB4
		protected override DbParameter GetParameter(string parameterName)
		{
			int num = this.IndexOf(parameterName);
			if (num < 0)
			{
				throw ADP.ParametersSourceIndex(parameterName, this, OdbcParameterCollection.ItemType);
			}
			return this.InnerList[num];
		}

		// Token: 0x06002994 RID: 10644 RVA: 0x001158E8 File Offset: 0x00114CE8
		private static int IndexOf(IEnumerable items, string parameterName)
		{
			if (items != null)
			{
				int num = 0;
				foreach (object obj in items)
				{
					OdbcParameter odbcParameter = (OdbcParameter)obj;
					if (ADP.SrcCompare(parameterName, odbcParameter.ParameterName) == 0)
					{
						return num;
					}
					num++;
				}
				num = 0;
				foreach (object obj2 in items)
				{
					OdbcParameter odbcParameter2 = (OdbcParameter)obj2;
					if (ADP.DstCompare(parameterName, odbcParameter2.ParameterName) == 0)
					{
						return num;
					}
					num++;
				}
				return -1;
			}
			return -1;
		}

		// Token: 0x06002995 RID: 10645 RVA: 0x001159CC File Offset: 0x00114DCC
		public override int IndexOf(string parameterName)
		{
			return OdbcParameterCollection.IndexOf(this.InnerList, parameterName);
		}

		// Token: 0x06002996 RID: 10646 RVA: 0x001159E8 File Offset: 0x00114DE8
		public override int IndexOf(object value)
		{
			if (value != null)
			{
				this.ValidateType(value);
				List<OdbcParameter> innerList = this.InnerList;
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

		// Token: 0x06002997 RID: 10647 RVA: 0x00115A2C File Offset: 0x00114E2C
		public override void Insert(int index, object value)
		{
			this.OnChange();
			this.ValidateType(value);
			this.Validate(-1, (OdbcParameter)value);
			this.InnerList.Insert(index, (OdbcParameter)value);
		}

		// Token: 0x06002998 RID: 10648 RVA: 0x00115A68 File Offset: 0x00114E68
		private void RangeCheck(int index)
		{
			if (index < 0 || this.Count <= index)
			{
				throw ADP.ParametersMappingIndex(index, this);
			}
		}

		// Token: 0x06002999 RID: 10649 RVA: 0x00115A8C File Offset: 0x00114E8C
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
			if (this != ((OdbcParameter)value).CompareExchangeParent(null, this))
			{
				throw ADP.CollectionRemoveInvalidObject(OdbcParameterCollection.ItemType, this);
			}
		}

		// Token: 0x0600299A RID: 10650 RVA: 0x00115AD8 File Offset: 0x00114ED8
		public override void RemoveAt(int index)
		{
			this.OnChange();
			this.RangeCheck(index);
			this.RemoveIndex(index);
		}

		// Token: 0x0600299B RID: 10651 RVA: 0x00115AFC File Offset: 0x00114EFC
		public override void RemoveAt(string parameterName)
		{
			this.OnChange();
			int index = this.CheckName(parameterName);
			this.RemoveIndex(index);
		}

		// Token: 0x0600299C RID: 10652 RVA: 0x00115B20 File Offset: 0x00114F20
		private void RemoveIndex(int index)
		{
			List<OdbcParameter> innerList = this.InnerList;
			OdbcParameter odbcParameter = innerList[index];
			innerList.RemoveAt(index);
			odbcParameter.ResetParent();
		}

		// Token: 0x0600299D RID: 10653 RVA: 0x00115B4C File Offset: 0x00114F4C
		private void Replace(int index, object newValue)
		{
			List<OdbcParameter> innerList = this.InnerList;
			this.ValidateType(newValue);
			this.Validate(index, newValue);
			OdbcParameter odbcParameter = innerList[index];
			innerList[index] = (OdbcParameter)newValue;
			odbcParameter.ResetParent();
		}

		// Token: 0x0600299E RID: 10654 RVA: 0x00115B8C File Offset: 0x00114F8C
		protected override void SetParameter(int index, DbParameter value)
		{
			this.OnChange();
			this.RangeCheck(index);
			this.Replace(index, value);
		}

		// Token: 0x0600299F RID: 10655 RVA: 0x00115BB0 File Offset: 0x00114FB0
		protected override void SetParameter(string parameterName, DbParameter value)
		{
			this.OnChange();
			int num = this.IndexOf(parameterName);
			if (num < 0)
			{
				throw ADP.ParametersSourceIndex(parameterName, this, OdbcParameterCollection.ItemType);
			}
			this.Replace(num, value);
		}

		// Token: 0x060029A0 RID: 10656 RVA: 0x00115BE4 File Offset: 0x00114FE4
		private void Validate(int index, object value)
		{
			if (value == null)
			{
				throw ADP.ParameterNull("value", this, OdbcParameterCollection.ItemType);
			}
			object obj = ((OdbcParameter)value).CompareExchangeParent(this, null);
			if (obj != null)
			{
				if (this != obj)
				{
					throw ADP.ParametersIsNotParent(OdbcParameterCollection.ItemType, this);
				}
				if (index != this.IndexOf(value))
				{
					throw ADP.ParametersIsParent(OdbcParameterCollection.ItemType, this);
				}
			}
			string text = ((OdbcParameter)value).ParameterName;
			if (text.Length == 0)
			{
				index = 1;
				do
				{
					text = "Parameter" + index.ToString(CultureInfo.CurrentCulture);
					index++;
				}
				while (-1 != this.IndexOf(text));
				((OdbcParameter)value).ParameterName = text;
			}
		}

		// Token: 0x060029A1 RID: 10657 RVA: 0x00115C88 File Offset: 0x00115088
		private void ValidateType(object value)
		{
			if (value == null)
			{
				throw ADP.ParameterNull("value", this, OdbcParameterCollection.ItemType);
			}
			if (!OdbcParameterCollection.ItemType.IsInstanceOfType(value))
			{
				throw ADP.InvalidParameterType(this, OdbcParameterCollection.ItemType, value);
			}
		}

		// Token: 0x04001ADB RID: 6875
		private bool _rebindCollection;

		// Token: 0x04001ADC RID: 6876
		private static Type ItemType = typeof(OdbcParameter);

		// Token: 0x04001ADD RID: 6877
		private List<OdbcParameter> _items;
	}
}
