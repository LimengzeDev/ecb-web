using System;
using System.Data.Common;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace System.Data.OleDb
{
	// Token: 0x02000240 RID: 576
	internal sealed class DBPropSet : SafeHandle
	{
		// Token: 0x060023D7 RID: 9175 RVA: 0x000F76C0 File Offset: 0x000F6AC0
		private DBPropSet() : base(IntPtr.Zero, true)
		{
			this.propertySetCount = 0;
		}

		// Token: 0x060023D8 RID: 9176 RVA: 0x000F76E0 File Offset: 0x000F6AE0
		internal DBPropSet(int propertysetCount) : this()
		{
			this.propertySetCount = propertysetCount;
			IntPtr intPtr = (IntPtr)(propertysetCount * ODB.SizeOf_tagDBPROPSET);
			RuntimeHelpers.PrepareConstrainedRegions();
			try
			{
			}
			finally
			{
				this.handle = SafeNativeMethods.CoTaskMemAlloc(intPtr);
				if (ADP.PtrZero != this.handle)
				{
					SafeNativeMethods.ZeroMemory(this.handle, intPtr);
				}
			}
			if (ADP.PtrZero == this.handle)
			{
				throw new OutOfMemoryException();
			}
		}

		// Token: 0x060023D9 RID: 9177 RVA: 0x000F7770 File Offset: 0x000F6B70
		internal DBPropSet(UnsafeNativeMethods.IDBProperties properties, PropertyIDSet propidset, out OleDbHResult hr) : this()
		{
			int cPropertyIDSets = 0;
			if (propidset != null)
			{
				cPropertyIDSets = propidset.Count;
			}
			Bid.Trace("<oledb.IDBProperties.GetProperties|API|OLEDB>\n");
			hr = properties.GetProperties(cPropertyIDSets, propidset, out this.propertySetCount, out this.handle);
			Bid.Trace("<oledb.IDBProperties.GetProperties|API|OLEDB|RET> %08X{HRESULT}\n", hr);
			if (hr < OleDbHResult.S_OK)
			{
				this.SetLastErrorInfo(hr);
			}
		}

		// Token: 0x060023DA RID: 9178 RVA: 0x000F77C8 File Offset: 0x000F6BC8
		internal DBPropSet(UnsafeNativeMethods.IRowsetInfo properties, PropertyIDSet propidset, out OleDbHResult hr) : this()
		{
			int cPropertyIDSets = 0;
			if (propidset != null)
			{
				cPropertyIDSets = propidset.Count;
			}
			Bid.Trace("<oledb.IRowsetInfo.GetProperties|API|OLEDB>\n");
			hr = properties.GetProperties(cPropertyIDSets, propidset, out this.propertySetCount, out this.handle);
			Bid.Trace("<oledb.IRowsetInfo.GetProperties|API|OLEDB|RET> %08X{HRESULT}\n", hr);
			if (hr < OleDbHResult.S_OK)
			{
				this.SetLastErrorInfo(hr);
			}
		}

		// Token: 0x060023DB RID: 9179 RVA: 0x000F7820 File Offset: 0x000F6C20
		internal DBPropSet(UnsafeNativeMethods.ICommandProperties properties, PropertyIDSet propidset, out OleDbHResult hr) : this()
		{
			int cPropertyIDSets = 0;
			if (propidset != null)
			{
				cPropertyIDSets = propidset.Count;
			}
			Bid.Trace("<oledb.ICommandProperties.GetProperties|API|OLEDB>\n");
			hr = properties.GetProperties(cPropertyIDSets, propidset, out this.propertySetCount, out this.handle);
			Bid.Trace("<oledb.ICommandProperties.GetProperties|API|OLEDB|RET> %08X{HRESULT}\n", hr);
			if (hr < OleDbHResult.S_OK)
			{
				this.SetLastErrorInfo(hr);
			}
		}

		// Token: 0x060023DC RID: 9180 RVA: 0x000F7878 File Offset: 0x000F6C78
		private void SetLastErrorInfo(OleDbHResult lastErrorHr)
		{
			UnsafeNativeMethods.IErrorInfo errorInfo = null;
			string empty = string.Empty;
			if (UnsafeNativeMethods.GetErrorInfo(0, out errorInfo) == OleDbHResult.S_OK && errorInfo != null)
			{
				ODB.GetErrorDescription(errorInfo, lastErrorHr, out empty);
			}
			this.lastErrorFromProvider = new COMException(empty, (int)lastErrorHr);
		}

		// Token: 0x170005C6 RID: 1478
		// (get) Token: 0x060023DD RID: 9181 RVA: 0x000F78B4 File Offset: 0x000F6CB4
		public override bool IsInvalid
		{
			get
			{
				return IntPtr.Zero == this.handle;
			}
		}

		// Token: 0x060023DE RID: 9182 RVA: 0x000F78D4 File Offset: 0x000F6CD4
		protected override bool ReleaseHandle()
		{
			IntPtr handle = this.handle;
			this.handle = IntPtr.Zero;
			if (ADP.PtrZero != handle)
			{
				int num = this.propertySetCount;
				int i = 0;
				int num2 = 0;
				while (i < num)
				{
					IntPtr intPtr = Marshal.ReadIntPtr(handle, num2);
					if (ADP.PtrZero != intPtr)
					{
						int num3 = Marshal.ReadInt32(handle, num2 + ADP.PtrSize);
						IntPtr intPtr2 = ADP.IntPtrOffset(intPtr, ODB.OffsetOf_tagDBPROP_Value);
						int j = 0;
						while (j < num3)
						{
							SafeNativeMethods.VariantClear(intPtr2);
							j++;
							intPtr2 = ADP.IntPtrOffset(intPtr2, ODB.SizeOf_tagDBPROP);
						}
						SafeNativeMethods.CoTaskMemFree(intPtr);
					}
					i++;
					num2 += ODB.SizeOf_tagDBPROPSET;
				}
				SafeNativeMethods.CoTaskMemFree(handle);
			}
			return true;
		}

		// Token: 0x170005C7 RID: 1479
		// (get) Token: 0x060023DF RID: 9183 RVA: 0x000F7988 File Offset: 0x000F6D88
		internal int PropertySetCount
		{
			get
			{
				return this.propertySetCount;
			}
		}

		// Token: 0x060023E0 RID: 9184 RVA: 0x000F799C File Offset: 0x000F6D9C
		internal tagDBPROP[] GetPropertySet(int index, out Guid propertyset)
		{
			if (index >= 0 && this.PropertySetCount > index)
			{
				tagDBPROPSET tagDBPROPSET = new tagDBPROPSET();
				tagDBPROP[] array = null;
				bool flag = false;
				RuntimeHelpers.PrepareConstrainedRegions();
				try
				{
					base.DangerousAddRef(ref flag);
					IntPtr ptr = ADP.IntPtrOffset(base.DangerousGetHandle(), index * ODB.SizeOf_tagDBPROPSET);
					Marshal.PtrToStructure(ptr, tagDBPROPSET);
					propertyset = tagDBPROPSET.guidPropertySet;
					array = new tagDBPROP[tagDBPROPSET.cProperties];
					for (int i = 0; i < array.Length; i++)
					{
						array[i] = new tagDBPROP();
						IntPtr ptr2 = ADP.IntPtrOffset(tagDBPROPSET.rgProperties, i * ODB.SizeOf_tagDBPROP);
						Marshal.PtrToStructure(ptr2, array[i]);
					}
				}
				finally
				{
					if (flag)
					{
						base.DangerousRelease();
					}
				}
				return array;
			}
			if (this.lastErrorFromProvider != null)
			{
				throw ADP.InternalError(ADP.InternalErrorCode.InvalidBuffer, this.lastErrorFromProvider);
			}
			throw ADP.InternalError(ADP.InternalErrorCode.InvalidBuffer);
		}

		// Token: 0x060023E1 RID: 9185 RVA: 0x000F7A7C File Offset: 0x000F6E7C
		internal void SetPropertySet(int index, Guid propertySet, tagDBPROP[] properties)
		{
			if (index >= 0 && this.PropertySetCount > index)
			{
				IntPtr intPtr = (IntPtr)(properties.Length * ODB.SizeOf_tagDBPROP);
				tagDBPROPSET tagDBPROPSET = new tagDBPROPSET(properties.Length, propertySet);
				bool flag = false;
				RuntimeHelpers.PrepareConstrainedRegions();
				try
				{
					base.DangerousAddRef(ref flag);
					IntPtr ptr = ADP.IntPtrOffset(base.DangerousGetHandle(), index * ODB.SizeOf_tagDBPROPSET);
					RuntimeHelpers.PrepareConstrainedRegions();
					try
					{
					}
					finally
					{
						tagDBPROPSET.rgProperties = SafeNativeMethods.CoTaskMemAlloc(intPtr);
						if (ADP.PtrZero != tagDBPROPSET.rgProperties)
						{
							SafeNativeMethods.ZeroMemory(tagDBPROPSET.rgProperties, intPtr);
							Marshal.StructureToPtr(tagDBPROPSET, ptr, false);
						}
					}
					if (ADP.PtrZero == tagDBPROPSET.rgProperties)
					{
						throw new OutOfMemoryException();
					}
					for (int i = 0; i < properties.Length; i++)
					{
						IntPtr ptr2 = ADP.IntPtrOffset(tagDBPROPSET.rgProperties, i * ODB.SizeOf_tagDBPROP);
						Marshal.StructureToPtr(properties[i], ptr2, false);
					}
				}
				finally
				{
					if (flag)
					{
						base.DangerousRelease();
					}
				}
				return;
			}
			if (this.lastErrorFromProvider != null)
			{
				throw ADP.InternalError(ADP.InternalErrorCode.InvalidBuffer, this.lastErrorFromProvider);
			}
			throw ADP.InternalError(ADP.InternalErrorCode.InvalidBuffer);
		}

		// Token: 0x060023E2 RID: 9186 RVA: 0x000F7BB0 File Offset: 0x000F6FB0
		internal static DBPropSet CreateProperty(Guid propertySet, int propertyId, bool required, object value)
		{
			tagDBPROP tagDBPROP = new tagDBPROP(propertyId, required, value);
			DBPropSet dbpropSet = new DBPropSet(1);
			dbpropSet.SetPropertySet(0, propertySet, new tagDBPROP[]
			{
				tagDBPROP
			});
			return dbpropSet;
		}

		// Token: 0x0400157A RID: 5498
		private readonly int propertySetCount;

		// Token: 0x0400157B RID: 5499
		private Exception lastErrorFromProvider;
	}
}
