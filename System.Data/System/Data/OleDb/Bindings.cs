using System;
using System.Data.Common;
using System.Text;

namespace System.Data.OleDb
{
	// Token: 0x0200023F RID: 575
	internal sealed class Bindings
	{
		// Token: 0x060023B5 RID: 9141 RVA: 0x000F6F14 File Offset: 0x000F6314
		private Bindings(int count)
		{
			this._count = count;
			this._dbbindings = new tagDBBINDING[count];
			for (int i = 0; i < this._dbbindings.Length; i++)
			{
				this._dbbindings[i] = new tagDBBINDING();
			}
			this._dbcolumns = new tagDBCOLUMNACCESS[count];
		}

		// Token: 0x060023B6 RID: 9142 RVA: 0x000F6F68 File Offset: 0x000F6368
		internal Bindings(OleDbParameter[] parameters, int collectionChangeID) : this(parameters.Length)
		{
			this._bindInfo = new tagDBPARAMBINDINFO[parameters.Length];
			this._parameters = parameters;
			this._collectionChangeID = collectionChangeID;
			this._ifIRowsetElseIRow = true;
		}

		// Token: 0x060023B7 RID: 9143 RVA: 0x000F6FA4 File Offset: 0x000F63A4
		internal Bindings(OleDbDataReader dataReader, bool ifIRowsetElseIRow, int count) : this(count)
		{
			this._dataReader = dataReader;
			this._ifIRowsetElseIRow = ifIRowsetElseIRow;
		}

		// Token: 0x170005B7 RID: 1463
		// (get) Token: 0x060023B8 RID: 9144 RVA: 0x000F6FC8 File Offset: 0x000F63C8
		internal tagDBPARAMBINDINFO[] BindInfo
		{
			get
			{
				return this._bindInfo;
			}
		}

		// Token: 0x170005B8 RID: 1464
		// (get) Token: 0x060023B9 RID: 9145 RVA: 0x000F6FDC File Offset: 0x000F63DC
		internal tagDBCOLUMNACCESS[] DBColumnAccess
		{
			get
			{
				return this._dbcolumns;
			}
		}

		// Token: 0x170005B9 RID: 1465
		// (set) Token: 0x060023BA RID: 9146 RVA: 0x000F6FF0 File Offset: 0x000F63F0
		internal int CurrentIndex
		{
			set
			{
				this._index = value;
			}
		}

		// Token: 0x060023BB RID: 9147 RVA: 0x000F7004 File Offset: 0x000F6404
		internal ColumnBinding[] ColumnBindings()
		{
			return this._columnBindings;
		}

		// Token: 0x060023BC RID: 9148 RVA: 0x000F7018 File Offset: 0x000F6418
		internal OleDbParameter[] Parameters()
		{
			return this._parameters;
		}

		// Token: 0x060023BD RID: 9149 RVA: 0x000F702C File Offset: 0x000F642C
		internal RowBinding RowBinding()
		{
			return this._rowBinding;
		}

		// Token: 0x170005BA RID: 1466
		// (get) Token: 0x060023BE RID: 9150 RVA: 0x000F7040 File Offset: 0x000F6440
		// (set) Token: 0x060023BF RID: 9151 RVA: 0x000F7054 File Offset: 0x000F6454
		internal bool ForceRebind
		{
			get
			{
				return this._forceRebind;
			}
			set
			{
				this._forceRebind = value;
			}
		}

		// Token: 0x170005BB RID: 1467
		// (set) Token: 0x060023C0 RID: 9152 RVA: 0x000F7068 File Offset: 0x000F6468
		internal IntPtr DataSourceType
		{
			set
			{
				this._bindInfo[this._index].pwszDataSourceType = value;
			}
		}

		// Token: 0x170005BC RID: 1468
		// (set) Token: 0x060023C1 RID: 9153 RVA: 0x000F708C File Offset: 0x000F648C
		internal IntPtr Name
		{
			set
			{
				this._bindInfo[this._index].pwszName = value;
			}
		}

		// Token: 0x170005BD RID: 1469
		// (get) Token: 0x060023C2 RID: 9154 RVA: 0x000F70B0 File Offset: 0x000F64B0
		// (set) Token: 0x060023C3 RID: 9155 RVA: 0x000F70E4 File Offset: 0x000F64E4
		internal IntPtr ParamSize
		{
			get
			{
				if (this._bindInfo != null)
				{
					return this._bindInfo[this._index].ulParamSize;
				}
				return IntPtr.Zero;
			}
			set
			{
				this._bindInfo[this._index].ulParamSize = value;
			}
		}

		// Token: 0x170005BE RID: 1470
		// (set) Token: 0x060023C4 RID: 9156 RVA: 0x000F7108 File Offset: 0x000F6508
		internal int Flags
		{
			set
			{
				this._bindInfo[this._index].dwFlags = value;
			}
		}

		// Token: 0x170005BF RID: 1471
		// (set) Token: 0x060023C5 RID: 9157 RVA: 0x000F712C File Offset: 0x000F652C
		internal IntPtr Ordinal
		{
			set
			{
				this._dbbindings[this._index].iOrdinal = value;
			}
		}

		// Token: 0x170005C0 RID: 1472
		// (set) Token: 0x060023C6 RID: 9158 RVA: 0x000F714C File Offset: 0x000F654C
		internal int Part
		{
			set
			{
				this._dbbindings[this._index].dwPart = value;
			}
		}

		// Token: 0x170005C1 RID: 1473
		// (set) Token: 0x060023C7 RID: 9159 RVA: 0x000F716C File Offset: 0x000F656C
		internal int ParamIO
		{
			set
			{
				this._dbbindings[this._index].eParamIO = value;
			}
		}

		// Token: 0x170005C2 RID: 1474
		// (set) Token: 0x060023C8 RID: 9160 RVA: 0x000F718C File Offset: 0x000F658C
		internal int MaxLen
		{
			set
			{
				this._dbbindings[this._index].obStatus = (IntPtr)this._dataBufferSize;
				this._dbbindings[this._index].obLength = (IntPtr)(this._dataBufferSize + ADP.PtrSize);
				this._dbbindings[this._index].obValue = (IntPtr)(this._dataBufferSize + ADP.PtrSize + ADP.PtrSize);
				this._dataBufferSize += ADP.PtrSize + ADP.PtrSize;
				int dbType = this.DbType;
				if (dbType <= 136)
				{
					if (dbType != 8 && dbType != 12 && dbType != 136)
					{
						goto IL_D9;
					}
				}
				else if (dbType != 138 && dbType != 16512 && dbType != 16514)
				{
					goto IL_D9;
				}
				this._dataBufferSize += System.Data.OleDb.RowBinding.AlignDataSize(value * 2);
				this._needToReset = true;
				goto IL_EC;
				IL_D9:
				this._dataBufferSize += System.Data.OleDb.RowBinding.AlignDataSize(value);
				IL_EC:
				this._dbbindings[this._index].cbMaxLen = (IntPtr)value;
				this._dbcolumns[this._index].cbMaxLen = (IntPtr)value;
			}
		}

		// Token: 0x170005C3 RID: 1475
		// (get) Token: 0x060023C9 RID: 9161 RVA: 0x000F72BC File Offset: 0x000F66BC
		// (set) Token: 0x060023CA RID: 9162 RVA: 0x000F72DC File Offset: 0x000F66DC
		internal int DbType
		{
			get
			{
				return (int)this._dbbindings[this._index].wType;
			}
			set
			{
				this._dbbindings[this._index].wType = (short)value;
				this._dbcolumns[this._index].wType = (short)value;
			}
		}

		// Token: 0x170005C4 RID: 1476
		// (set) Token: 0x060023CB RID: 9163 RVA: 0x000F7318 File Offset: 0x000F6718
		internal byte Precision
		{
			set
			{
				if (this._bindInfo != null)
				{
					this._bindInfo[this._index].bPrecision = value;
				}
				this._dbbindings[this._index].bPrecision = value;
				this._dbcolumns[this._index].bPrecision = value;
			}
		}

		// Token: 0x170005C5 RID: 1477
		// (set) Token: 0x060023CC RID: 9164 RVA: 0x000F7370 File Offset: 0x000F6770
		internal byte Scale
		{
			set
			{
				if (this._bindInfo != null)
				{
					this._bindInfo[this._index].bScale = value;
				}
				this._dbbindings[this._index].bScale = value;
				this._dbcolumns[this._index].bScale = value;
			}
		}

		// Token: 0x060023CD RID: 9165 RVA: 0x000F73C8 File Offset: 0x000F67C8
		internal int AllocateForAccessor(OleDbDataReader dataReader, int indexStart, int indexForAccessor)
		{
			RowBinding rowBinding = System.Data.OleDb.RowBinding.CreateBuffer(this._count, this._dataBufferSize, this._needToReset);
			this._rowBinding = rowBinding;
			ColumnBinding[] array = rowBinding.SetBindings(dataReader, this, indexStart, indexForAccessor, this._parameters, this._dbbindings, this._ifIRowsetElseIRow);
			this._columnBindings = array;
			if (!this._ifIRowsetElseIRow)
			{
				for (int i = 0; i < array.Length; i++)
				{
					this._dbcolumns[i].pData = rowBinding.DangerousGetDataPtr(array[i].ValueOffset);
				}
			}
			return indexStart + array.Length;
		}

		// Token: 0x060023CE RID: 9166 RVA: 0x000F7454 File Offset: 0x000F6854
		internal void ApplyInputParameters()
		{
			ColumnBinding[] array = this.ColumnBindings();
			OleDbParameter[] array2 = this.Parameters();
			this.RowBinding().StartDataBlock();
			for (int i = 0; i < array2.Length; i++)
			{
				if (ADP.IsDirection(array2[i], ParameterDirection.Input))
				{
					array[i].SetOffset(array2[i].Offset);
					array[i].Value(array2[i].GetCoercedValue());
				}
				else
				{
					array2[i].Value = null;
				}
			}
		}

		// Token: 0x060023CF RID: 9167 RVA: 0x000F74C0 File Offset: 0x000F68C0
		internal void ApplyOutputParameters()
		{
			ColumnBinding[] array = this.ColumnBindings();
			OleDbParameter[] array2 = this.Parameters();
			for (int i = 0; i < array2.Length; i++)
			{
				if (ADP.IsDirection(array2[i], ParameterDirection.Output))
				{
					array2[i].Value = array[i].Value();
				}
			}
			this.CleanupBindings();
		}

		// Token: 0x060023D0 RID: 9168 RVA: 0x000F750C File Offset: 0x000F690C
		internal bool AreParameterBindingsInvalid(OleDbParameterCollection collection)
		{
			ColumnBinding[] array = this.ColumnBindings();
			if (!this.ForceRebind && collection.ChangeID == this._collectionChangeID && this._parameters.Length == collection.Count)
			{
				for (int i = 0; i < array.Length; i++)
				{
					ColumnBinding columnBinding = array[i];
					if (columnBinding.IsParameterBindingInvalid(collection[i]))
					{
						return true;
					}
				}
				return false;
			}
			return true;
		}

		// Token: 0x060023D1 RID: 9169 RVA: 0x000F756C File Offset: 0x000F696C
		internal void CleanupBindings()
		{
			RowBinding rowBinding = this.RowBinding();
			if (rowBinding != null)
			{
				rowBinding.ResetValues();
				foreach (ColumnBinding columnBinding in this.ColumnBindings())
				{
					if (columnBinding != null)
					{
						columnBinding.ResetValue();
					}
				}
			}
		}

		// Token: 0x060023D2 RID: 9170 RVA: 0x000F75AC File Offset: 0x000F69AC
		internal void CloseFromConnection()
		{
			if (this._rowBinding != null)
			{
				this._rowBinding.CloseFromConnection();
			}
			this.Dispose();
		}

		// Token: 0x060023D3 RID: 9171 RVA: 0x000F75D4 File Offset: 0x000F69D4
		internal OleDbHResult CreateAccessor(UnsafeNativeMethods.IAccessor iaccessor, int flags)
		{
			return this._rowBinding.CreateAccessor(iaccessor, flags, this._columnBindings);
		}

		// Token: 0x060023D4 RID: 9172 RVA: 0x000F75F4 File Offset: 0x000F69F4
		public void Dispose()
		{
			this._parameters = null;
			this._dataReader = null;
			this._columnBindings = null;
			RowBinding rowBinding = this._rowBinding;
			this._rowBinding = null;
			if (rowBinding != null)
			{
				rowBinding.Dispose();
			}
		}

		// Token: 0x060023D5 RID: 9173 RVA: 0x000F7630 File Offset: 0x000F6A30
		internal void GuidKindName(Guid guid, int eKind, IntPtr propid)
		{
			tagDBCOLUMNACCESS[] dbcolumnAccess = this.DBColumnAccess;
			dbcolumnAccess[this._index].columnid.uGuid = guid;
			dbcolumnAccess[this._index].columnid.eKind = eKind;
			dbcolumnAccess[this._index].columnid.ulPropid = propid;
		}

		// Token: 0x060023D6 RID: 9174 RVA: 0x000F768C File Offset: 0x000F6A8C
		internal void ParameterStatus(StringBuilder builder)
		{
			ColumnBinding[] array = this.ColumnBindings();
			for (int i = 0; i < array.Length; i++)
			{
				ODB.CommandParameterStatus(builder, i, array[i].StatusValue());
			}
		}

		// Token: 0x0400156C RID: 5484
		private readonly tagDBPARAMBINDINFO[] _bindInfo;

		// Token: 0x0400156D RID: 5485
		private readonly tagDBBINDING[] _dbbindings;

		// Token: 0x0400156E RID: 5486
		private readonly tagDBCOLUMNACCESS[] _dbcolumns;

		// Token: 0x0400156F RID: 5487
		private OleDbParameter[] _parameters;

		// Token: 0x04001570 RID: 5488
		private int _collectionChangeID;

		// Token: 0x04001571 RID: 5489
		private OleDbDataReader _dataReader;

		// Token: 0x04001572 RID: 5490
		private ColumnBinding[] _columnBindings;

		// Token: 0x04001573 RID: 5491
		private RowBinding _rowBinding;

		// Token: 0x04001574 RID: 5492
		private int _index;

		// Token: 0x04001575 RID: 5493
		private int _count;

		// Token: 0x04001576 RID: 5494
		private int _dataBufferSize;

		// Token: 0x04001577 RID: 5495
		private bool _ifIRowsetElseIRow;

		// Token: 0x04001578 RID: 5496
		private bool _forceRebind;

		// Token: 0x04001579 RID: 5497
		private bool _needToReset;
	}
}
