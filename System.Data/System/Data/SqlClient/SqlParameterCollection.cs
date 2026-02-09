using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.Common;
using System.Globalization;

namespace System.Data.SqlClient
{
	// Token: 0x020001EF RID: 495
	[Editor("Microsoft.VSDesigner.Data.Design.DBParametersEditor, Microsoft.VSDesigner, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", "System.Drawing.Design.UITypeEditor, System.Drawing, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[ListBindable(false)]
	public sealed class SqlParameterCollection : DbParameterCollection
	{
		// Token: 0x06001EDE RID: 7902 RVA: 0x000D8970 File Offset: 0x000D7D70
		internal SqlParameterCollection()
		{
		}

		// Token: 0x17000510 RID: 1296
		// (get) Token: 0x06001EDF RID: 7903 RVA: 0x000D8984 File Offset: 0x000D7D84
		// (set) Token: 0x06001EE0 RID: 7904 RVA: 0x000D8998 File Offset: 0x000D7D98
		internal bool IsDirty
		{
			get
			{
				return this._isDirty;
			}
			set
			{
				this._isDirty = value;
			}
		}

		// Token: 0x17000511 RID: 1297
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public SqlParameter this[int index]
		{
			get
			{
				return (SqlParameter)this.GetParameter(index);
			}
			set
			{
				this.SetParameter(index, value);
			}
		}

		// Token: 0x17000512 RID: 1298
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public SqlParameter this[string parameterName]
		{
			get
			{
				return (SqlParameter)this.GetParameter(parameterName);
			}
			set
			{
				this.SetParameter(parameterName, value);
			}
		}

		// Token: 0x06001EE5 RID: 7909 RVA: 0x000D8A14 File Offset: 0x000D7E14
		public SqlParameter Add(SqlParameter value)
		{
			this.Add(value);
			return value;
		}

		// Token: 0x06001EE6 RID: 7910 RVA: 0x000D8A2C File Offset: 0x000D7E2C
		[Obsolete("Add(String parameterName, Object value) has been deprecated.  Use AddWithValue(String parameterName, Object value).  http://go.microsoft.com/fwlink/?linkid=14202", false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public SqlParameter Add(string parameterName, object value)
		{
			return this.Add(new SqlParameter(parameterName, value));
		}

		// Token: 0x06001EE7 RID: 7911 RVA: 0x000D8A48 File Offset: 0x000D7E48
		public SqlParameter AddWithValue(string parameterName, object value)
		{
			return this.Add(new SqlParameter(parameterName, value));
		}

		// Token: 0x06001EE8 RID: 7912 RVA: 0x000D8A64 File Offset: 0x000D7E64
		public SqlParameter Add(string parameterName, SqlDbType sqlDbType)
		{
			return this.Add(new SqlParameter(parameterName, sqlDbType));
		}

		// Token: 0x06001EE9 RID: 7913 RVA: 0x000D8A80 File Offset: 0x000D7E80
		public SqlParameter Add(string parameterName, SqlDbType sqlDbType, int size)
		{
			return this.Add(new SqlParameter(parameterName, sqlDbType, size));
		}

		// Token: 0x06001EEA RID: 7914 RVA: 0x000D8A9C File Offset: 0x000D7E9C
		public SqlParameter Add(string parameterName, SqlDbType sqlDbType, int size, string sourceColumn)
		{
			return this.Add(new SqlParameter(parameterName, sqlDbType, size, sourceColumn));
		}

		// Token: 0x06001EEB RID: 7915 RVA: 0x000D8ABC File Offset: 0x000D7EBC
		public void AddRange(SqlParameter[] values)
		{
			this.AddRange(values);
		}

		// Token: 0x06001EEC RID: 7916 RVA: 0x000D8AD0 File Offset: 0x000D7ED0
		public override bool Contains(string value)
		{
			return -1 != this.IndexOf(value);
		}

		// Token: 0x06001EED RID: 7917 RVA: 0x000D8AEC File Offset: 0x000D7EEC
		public bool Contains(SqlParameter value)
		{
			return -1 != this.IndexOf(value);
		}

		// Token: 0x06001EEE RID: 7918 RVA: 0x000D8B08 File Offset: 0x000D7F08
		public void CopyTo(SqlParameter[] array, int index)
		{
			this.CopyTo(array, index);
		}

		// Token: 0x06001EEF RID: 7919 RVA: 0x000D8B20 File Offset: 0x000D7F20
		public int IndexOf(SqlParameter value)
		{
			return this.IndexOf(value);
		}

		// Token: 0x06001EF0 RID: 7920 RVA: 0x000D8B34 File Offset: 0x000D7F34
		public void Insert(int index, SqlParameter value)
		{
			this.Insert(index, value);
		}

		// Token: 0x06001EF1 RID: 7921 RVA: 0x000D8B4C File Offset: 0x000D7F4C
		private void OnChange()
		{
			this.IsDirty = true;
		}

		// Token: 0x06001EF2 RID: 7922 RVA: 0x000D8B60 File Offset: 0x000D7F60
		public void Remove(SqlParameter value)
		{
			this.Remove(value);
		}

		// Token: 0x17000513 RID: 1299
		// (get) Token: 0x06001EF3 RID: 7923 RVA: 0x000D8B74 File Offset: 0x000D7F74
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

		// Token: 0x17000514 RID: 1300
		// (get) Token: 0x06001EF4 RID: 7924 RVA: 0x000D8B98 File Offset: 0x000D7F98
		private List<SqlParameter> InnerList
		{
			get
			{
				List<SqlParameter> list = this._items;
				if (list == null)
				{
					list = new List<SqlParameter>();
					this._items = list;
				}
				return list;
			}
		}

		// Token: 0x17000515 RID: 1301
		// (get) Token: 0x06001EF5 RID: 7925 RVA: 0x000D8BC0 File Offset: 0x000D7FC0
		public override bool IsFixedSize
		{
			get
			{
				return ((IList)this.InnerList).IsFixedSize;
			}
		}

		// Token: 0x17000516 RID: 1302
		// (get) Token: 0x06001EF6 RID: 7926 RVA: 0x000D8BD8 File Offset: 0x000D7FD8
		public override bool IsReadOnly
		{
			get
			{
				return ((IList)this.InnerList).IsReadOnly;
			}
		}

		// Token: 0x17000517 RID: 1303
		// (get) Token: 0x06001EF7 RID: 7927 RVA: 0x000D8BF0 File Offset: 0x000D7FF0
		public override bool IsSynchronized
		{
			get
			{
				return ((ICollection)this.InnerList).IsSynchronized;
			}
		}

		// Token: 0x17000518 RID: 1304
		// (get) Token: 0x06001EF8 RID: 7928 RVA: 0x000D8C08 File Offset: 0x000D8008
		public override object SyncRoot
		{
			get
			{
				return ((ICollection)this.InnerList).SyncRoot;
			}
		}

		// Token: 0x06001EF9 RID: 7929 RVA: 0x000D8C20 File Offset: 0x000D8020
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override int Add(object value)
		{
			this.OnChange();
			this.ValidateType(value);
			this.Validate(-1, value);
			this.InnerList.Add((SqlParameter)value);
			return this.Count - 1;
		}

		// Token: 0x06001EFA RID: 7930 RVA: 0x000D8C5C File Offset: 0x000D805C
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
				SqlParameter sqlParameter = (SqlParameter)obj;
				this.Validate(-1, sqlParameter);
				this.InnerList.Add(sqlParameter);
			}
		}

		// Token: 0x06001EFB RID: 7931 RVA: 0x000D8D2C File Offset: 0x000D812C
		private int CheckName(string parameterName)
		{
			int num = this.IndexOf(parameterName);
			if (num < 0)
			{
				throw ADP.ParametersSourceIndex(parameterName, this, SqlParameterCollection.ItemType);
			}
			return num;
		}

		// Token: 0x06001EFC RID: 7932 RVA: 0x000D8D54 File Offset: 0x000D8154
		public override void Clear()
		{
			this.OnChange();
			List<SqlParameter> innerList = this.InnerList;
			if (innerList != null)
			{
				foreach (SqlParameter sqlParameter in innerList)
				{
					sqlParameter.ResetParent();
				}
				innerList.Clear();
			}
		}

		// Token: 0x06001EFD RID: 7933 RVA: 0x000D8DC4 File Offset: 0x000D81C4
		public override bool Contains(object value)
		{
			return -1 != this.IndexOf(value);
		}

		// Token: 0x06001EFE RID: 7934 RVA: 0x000D8DE0 File Offset: 0x000D81E0
		public override void CopyTo(Array array, int index)
		{
			((ICollection)this.InnerList).CopyTo(array, index);
		}

		// Token: 0x06001EFF RID: 7935 RVA: 0x000D8DFC File Offset: 0x000D81FC
		public override IEnumerator GetEnumerator()
		{
			return ((IEnumerable)this.InnerList).GetEnumerator();
		}

		// Token: 0x06001F00 RID: 7936 RVA: 0x000D8E14 File Offset: 0x000D8214
		protected override DbParameter GetParameter(int index)
		{
			this.RangeCheck(index);
			return this.InnerList[index];
		}

		// Token: 0x06001F01 RID: 7937 RVA: 0x000D8E34 File Offset: 0x000D8234
		protected override DbParameter GetParameter(string parameterName)
		{
			int num = this.IndexOf(parameterName);
			if (num < 0)
			{
				throw ADP.ParametersSourceIndex(parameterName, this, SqlParameterCollection.ItemType);
			}
			return this.InnerList[num];
		}

		// Token: 0x06001F02 RID: 7938 RVA: 0x000D8E68 File Offset: 0x000D8268
		private static int IndexOf(IEnumerable items, string parameterName)
		{
			if (items != null)
			{
				int num = 0;
				foreach (object obj in items)
				{
					SqlParameter sqlParameter = (SqlParameter)obj;
					if (ADP.SrcCompare(parameterName, sqlParameter.ParameterName) == 0)
					{
						return num;
					}
					num++;
				}
				num = 0;
				foreach (object obj2 in items)
				{
					SqlParameter sqlParameter2 = (SqlParameter)obj2;
					if (ADP.DstCompare(parameterName, sqlParameter2.ParameterName) == 0)
					{
						return num;
					}
					num++;
				}
				return -1;
			}
			return -1;
		}

		// Token: 0x06001F03 RID: 7939 RVA: 0x000D8F4C File Offset: 0x000D834C
		public override int IndexOf(string parameterName)
		{
			return SqlParameterCollection.IndexOf(this.InnerList, parameterName);
		}

		// Token: 0x06001F04 RID: 7940 RVA: 0x000D8F68 File Offset: 0x000D8368
		public override int IndexOf(object value)
		{
			if (value != null)
			{
				this.ValidateType(value);
				List<SqlParameter> innerList = this.InnerList;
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

		// Token: 0x06001F05 RID: 7941 RVA: 0x000D8FAC File Offset: 0x000D83AC
		public override void Insert(int index, object value)
		{
			this.OnChange();
			this.ValidateType(value);
			this.Validate(-1, (SqlParameter)value);
			this.InnerList.Insert(index, (SqlParameter)value);
		}

		// Token: 0x06001F06 RID: 7942 RVA: 0x000D8FE8 File Offset: 0x000D83E8
		private void RangeCheck(int index)
		{
			if (index < 0 || this.Count <= index)
			{
				throw ADP.ParametersMappingIndex(index, this);
			}
		}

		// Token: 0x06001F07 RID: 7943 RVA: 0x000D900C File Offset: 0x000D840C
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
			if (this != ((SqlParameter)value).CompareExchangeParent(null, this))
			{
				throw ADP.CollectionRemoveInvalidObject(SqlParameterCollection.ItemType, this);
			}
		}

		// Token: 0x06001F08 RID: 7944 RVA: 0x000D9058 File Offset: 0x000D8458
		public override void RemoveAt(int index)
		{
			this.OnChange();
			this.RangeCheck(index);
			this.RemoveIndex(index);
		}

		// Token: 0x06001F09 RID: 7945 RVA: 0x000D907C File Offset: 0x000D847C
		public override void RemoveAt(string parameterName)
		{
			this.OnChange();
			int index = this.CheckName(parameterName);
			this.RemoveIndex(index);
		}

		// Token: 0x06001F0A RID: 7946 RVA: 0x000D90A0 File Offset: 0x000D84A0
		private void RemoveIndex(int index)
		{
			List<SqlParameter> innerList = this.InnerList;
			SqlParameter sqlParameter = innerList[index];
			innerList.RemoveAt(index);
			sqlParameter.ResetParent();
		}

		// Token: 0x06001F0B RID: 7947 RVA: 0x000D90CC File Offset: 0x000D84CC
		private void Replace(int index, object newValue)
		{
			List<SqlParameter> innerList = this.InnerList;
			this.ValidateType(newValue);
			this.Validate(index, newValue);
			SqlParameter sqlParameter = innerList[index];
			innerList[index] = (SqlParameter)newValue;
			sqlParameter.ResetParent();
		}

		// Token: 0x06001F0C RID: 7948 RVA: 0x000D910C File Offset: 0x000D850C
		protected override void SetParameter(int index, DbParameter value)
		{
			this.OnChange();
			this.RangeCheck(index);
			this.Replace(index, value);
		}

		// Token: 0x06001F0D RID: 7949 RVA: 0x000D9130 File Offset: 0x000D8530
		protected override void SetParameter(string parameterName, DbParameter value)
		{
			this.OnChange();
			int num = this.IndexOf(parameterName);
			if (num < 0)
			{
				throw ADP.ParametersSourceIndex(parameterName, this, SqlParameterCollection.ItemType);
			}
			this.Replace(num, value);
		}

		// Token: 0x06001F0E RID: 7950 RVA: 0x000D9164 File Offset: 0x000D8564
		private void Validate(int index, object value)
		{
			if (value == null)
			{
				throw ADP.ParameterNull("value", this, SqlParameterCollection.ItemType);
			}
			object obj = ((SqlParameter)value).CompareExchangeParent(this, null);
			if (obj != null)
			{
				if (this != obj)
				{
					throw ADP.ParametersIsNotParent(SqlParameterCollection.ItemType, this);
				}
				if (index != this.IndexOf(value))
				{
					throw ADP.ParametersIsParent(SqlParameterCollection.ItemType, this);
				}
			}
			string text = ((SqlParameter)value).ParameterName;
			if (text.Length == 0)
			{
				index = 1;
				do
				{
					text = "Parameter" + index.ToString(CultureInfo.CurrentCulture);
					index++;
				}
				while (-1 != this.IndexOf(text));
				((SqlParameter)value).ParameterName = text;
			}
		}

		// Token: 0x06001F0F RID: 7951 RVA: 0x000D9208 File Offset: 0x000D8608
		private void ValidateType(object value)
		{
			if (value == null)
			{
				throw ADP.ParameterNull("value", this, SqlParameterCollection.ItemType);
			}
			if (!SqlParameterCollection.ItemType.IsInstanceOfType(value))
			{
				throw ADP.InvalidParameterType(this, SqlParameterCollection.ItemType, value);
			}
		}

		// Token: 0x04001197 RID: 4503
		private bool _isDirty;

		// Token: 0x04001198 RID: 4504
		private static Type ItemType = typeof(SqlParameter);

		// Token: 0x04001199 RID: 4505
		private List<SqlParameter> _items;
	}
}
