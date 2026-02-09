using System;
using System.Data.Common;
using System.Data.ProviderBase;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace System.Data.OleDb
{
	// Token: 0x02000277 RID: 631
	internal sealed class SessionWrapper : WrappedIUnknown
	{
		// Token: 0x06002693 RID: 9875 RVA: 0x00106594 File Offset: 0x00105994
		internal SessionWrapper()
		{
		}

		// Token: 0x06002694 RID: 9876 RVA: 0x001065A8 File Offset: 0x001059A8
		internal void QueryInterfaceIDBCreateCommand(OleDbConnectionString constr)
		{
			if (!constr.HaveQueriedForCreateCommand || constr.DangerousIDBCreateCommandCreateCommand != null)
			{
				IntPtr zero = IntPtr.Zero;
				RuntimeHelpers.PrepareConstrainedRegions();
				try
				{
					IntPtr ptr = Marshal.ReadIntPtr(this.handle, 0);
					IntPtr ptr2 = Marshal.ReadIntPtr(ptr, 0);
					UnsafeNativeMethods.IUnknownQueryInterface unknownQueryInterface = (UnsafeNativeMethods.IUnknownQueryInterface)Marshal.GetDelegateForFunctionPointer(ptr2, typeof(UnsafeNativeMethods.IUnknownQueryInterface));
					int num = unknownQueryInterface(this.handle, ref ODB.IID_IDBCreateCommand, ref zero);
					if (0 <= num && IntPtr.Zero != zero)
					{
						ptr = Marshal.ReadIntPtr(zero, 0);
						ptr2 = Marshal.ReadIntPtr(ptr, 3 * IntPtr.Size);
						this.DangerousIDBCreateCommandCreateCommand = (UnsafeNativeMethods.IDBCreateCommandCreateCommand)Marshal.GetDelegateForFunctionPointer(ptr2, typeof(UnsafeNativeMethods.IDBCreateCommandCreateCommand));
						constr.DangerousIDBCreateCommandCreateCommand = this.DangerousIDBCreateCommandCreateCommand;
					}
					constr.HaveQueriedForCreateCommand = true;
				}
				finally
				{
					if (IntPtr.Zero != zero)
					{
						IntPtr handle = this.handle;
						this.handle = zero;
						Marshal.Release(handle);
					}
				}
			}
		}

		// Token: 0x06002695 RID: 9877 RVA: 0x001066AC File Offset: 0x00105AAC
		internal void VerifyIDBCreateCommand(OleDbConnectionString constr)
		{
			IntPtr ptr = Marshal.ReadIntPtr(this.handle, 0);
			IntPtr intPtr = Marshal.ReadIntPtr(ptr, 3 * IntPtr.Size);
			UnsafeNativeMethods.IDBCreateCommandCreateCommand idbcreateCommandCreateCommand = constr.DangerousIDBCreateCommandCreateCommand;
			if (idbcreateCommandCreateCommand == null || intPtr != Marshal.GetFunctionPointerForDelegate(idbcreateCommandCreateCommand))
			{
				idbcreateCommandCreateCommand = (UnsafeNativeMethods.IDBCreateCommandCreateCommand)Marshal.GetDelegateForFunctionPointer(intPtr, typeof(UnsafeNativeMethods.IDBCreateCommandCreateCommand));
				constr.DangerousIDBCreateCommandCreateCommand = idbcreateCommandCreateCommand;
			}
			this.DangerousIDBCreateCommandCreateCommand = idbcreateCommandCreateCommand;
		}

		// Token: 0x06002696 RID: 9878 RVA: 0x00106710 File Offset: 0x00105B10
		internal OleDbHResult CreateCommand(ref object icommandText)
		{
			OleDbHResult result = OleDbHResult.E_NOINTERFACE;
			UnsafeNativeMethods.IDBCreateCommandCreateCommand dangerousIDBCreateCommandCreateCommand = this.DangerousIDBCreateCommandCreateCommand;
			if (dangerousIDBCreateCommandCreateCommand != null)
			{
				bool flag = false;
				RuntimeHelpers.PrepareConstrainedRegions();
				try
				{
					base.DangerousAddRef(ref flag);
					result = dangerousIDBCreateCommandCreateCommand(this.handle, IntPtr.Zero, ref ODB.IID_ICommandText, ref icommandText);
				}
				finally
				{
					if (flag)
					{
						base.DangerousRelease();
					}
				}
			}
			return result;
		}

		// Token: 0x06002697 RID: 9879 RVA: 0x00106780 File Offset: 0x00105B80
		internal IDBSchemaRowsetWrapper IDBSchemaRowset(OleDbConnectionInternal connection)
		{
			Bid.Trace("<oledb.IUnknown.QueryInterface|API|OLEDB|session> %d#, IDBSchemaRowset\n", connection.ObjectID);
			return new IDBSchemaRowsetWrapper(base.ComWrapper());
		}

		// Token: 0x06002698 RID: 9880 RVA: 0x001067A8 File Offset: 0x00105BA8
		internal IOpenRowsetWrapper IOpenRowset(OleDbConnectionInternal connection)
		{
			Bid.Trace("<oledb.IUnknown.QueryInterface|API|OLEDB|session> %d#, IOpenRowset\n", connection.ObjectID);
			return new IOpenRowsetWrapper(base.ComWrapper());
		}

		// Token: 0x06002699 RID: 9881 RVA: 0x001067D0 File Offset: 0x00105BD0
		internal ITransactionJoinWrapper ITransactionJoin(OleDbConnectionInternal connection)
		{
			Bid.Trace("<oledb.IUnknown.QueryInterface|API|OLEDB|session> %d#, ITransactionJoin\n", connection.ObjectID);
			return new ITransactionJoinWrapper(base.ComWrapper());
		}

		// Token: 0x04001830 RID: 6192
		private UnsafeNativeMethods.IDBCreateCommandCreateCommand DangerousIDBCreateCommandCreateCommand;
	}
}
