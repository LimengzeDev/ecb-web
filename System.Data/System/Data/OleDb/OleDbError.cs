using System;
using System.Data.Common;
using System.Globalization;
using System.Runtime.InteropServices;

namespace System.Data.OleDb
{
	// Token: 0x0200024E RID: 590
	[Serializable]
	public sealed class OleDbError
	{
		// Token: 0x0600259C RID: 9628 RVA: 0x00101948 File Offset: 0x00100D48
		internal OleDbError(UnsafeNativeMethods.IErrorRecords errorRecords, int index)
		{
			int num = CultureInfo.CurrentCulture.LCID;
			Bid.Trace("<oledb.IErrorRecords.GetErrorInfo|API|OS>\n");
			UnsafeNativeMethods.IErrorInfo errorInfo = errorRecords.GetErrorInfo(index, num);
			OleDbHResult oleDbHResult;
			if (errorInfo != null)
			{
				Bid.Trace("<oledb.IErrorInfo.GetDescription|API|OS>\n");
				oleDbHResult = errorInfo.GetDescription(out this.message);
				Bid.Trace("<oledb.IErrorInfo.GetDescription|API|OS|RET> Message='%ls'\n", this.message);
				if (OleDbHResult.DB_E_NOLOCALE == oleDbHResult)
				{
					Bid.Trace("<oledb.ReleaseComObject|API|OS> ErrorInfo\n");
					Marshal.ReleaseComObject(errorInfo);
					Bid.Trace("<oledb.Kernel32.GetUserDefaultLCID|API|OS>\n");
					num = SafeNativeMethods.GetUserDefaultLCID();
					Bid.Trace("<oledb.IErrorRecords.GetErrorInfo|API|OS> LCID=%d\n", num);
					errorInfo = errorRecords.GetErrorInfo(index, num);
					if (errorInfo != null)
					{
						Bid.Trace("<oledb.IErrorInfo.GetDescription|API|OS>\n");
						oleDbHResult = errorInfo.GetDescription(out this.message);
						Bid.Trace("<oledb.IErrorInfo.GetDescription|API|OS|RET> Message='%ls'\n", this.message);
					}
				}
				if (oleDbHResult < OleDbHResult.S_OK && ADP.IsEmpty(this.message))
				{
					this.message = ODB.FailedGetDescription(oleDbHResult);
				}
				if (errorInfo != null)
				{
					Bid.Trace("<oledb.IErrorInfo.GetSource|API|OS>\n");
					oleDbHResult = errorInfo.GetSource(out this.source);
					Bid.Trace("<oledb.IErrorInfo.GetSource|API|OS|RET> Source='%ls'\n", this.source);
					if (OleDbHResult.DB_E_NOLOCALE == oleDbHResult)
					{
						Marshal.ReleaseComObject(errorInfo);
						Bid.Trace("<oledb.Kernel32.GetUserDefaultLCID|API|OS>\n");
						num = SafeNativeMethods.GetUserDefaultLCID();
						Bid.Trace("<oledb.IErrorRecords.GetErrorInfo|API|OS> LCID=%d\n", num);
						errorInfo = errorRecords.GetErrorInfo(index, num);
						if (errorInfo != null)
						{
							Bid.Trace("<oledb.IErrorInfo.GetSource|API|OS>\n");
							oleDbHResult = errorInfo.GetSource(out this.source);
							Bid.Trace("<oledb.IErrorInfo.GetSource|API|OS|RET> Source='%ls'\n", this.source);
						}
					}
					if (oleDbHResult < OleDbHResult.S_OK && ADP.IsEmpty(this.source))
					{
						this.source = ODB.FailedGetSource(oleDbHResult);
					}
					Bid.Trace("<oledb.Marshal.ReleaseComObject|API|OS> ErrorInfo\n");
					Marshal.ReleaseComObject(errorInfo);
				}
			}
			Bid.Trace("<oledb.IErrorRecords.GetCustomErrorObject|API|OS> IID_ISQLErrorInfo\n");
			UnsafeNativeMethods.ISQLErrorInfo isqlerrorInfo;
			oleDbHResult = errorRecords.GetCustomErrorObject(index, ref ODB.IID_ISQLErrorInfo, out isqlerrorInfo);
			if (isqlerrorInfo != null)
			{
				Bid.Trace("<oledb.ISQLErrorInfo.GetSQLInfo|API|OS>\n");
				this.nativeError = isqlerrorInfo.GetSQLInfo(out this.sqlState);
				Bid.Trace("<oledb.ReleaseComObject|API|OS> SQLErrorInfo\n");
				Marshal.ReleaseComObject(isqlerrorInfo);
			}
		}

		// Token: 0x1700060F RID: 1551
		// (get) Token: 0x0600259D RID: 9629 RVA: 0x00101B2C File Offset: 0x00100F2C
		public string Message
		{
			get
			{
				string text = this.message;
				if (text == null)
				{
					return ADP.StrEmpty;
				}
				return text;
			}
		}

		// Token: 0x17000610 RID: 1552
		// (get) Token: 0x0600259E RID: 9630 RVA: 0x00101B4C File Offset: 0x00100F4C
		public int NativeError
		{
			get
			{
				return this.nativeError;
			}
		}

		// Token: 0x17000611 RID: 1553
		// (get) Token: 0x0600259F RID: 9631 RVA: 0x00101B60 File Offset: 0x00100F60
		public string Source
		{
			get
			{
				string text = this.source;
				if (text == null)
				{
					return ADP.StrEmpty;
				}
				return text;
			}
		}

		// Token: 0x17000612 RID: 1554
		// (get) Token: 0x060025A0 RID: 9632 RVA: 0x00101B80 File Offset: 0x00100F80
		public string SQLState
		{
			get
			{
				string text = this.sqlState;
				if (text == null)
				{
					return ADP.StrEmpty;
				}
				return text;
			}
		}

		// Token: 0x060025A1 RID: 9633 RVA: 0x00101BA0 File Offset: 0x00100FA0
		public override string ToString()
		{
			return this.Message;
		}

		// Token: 0x040015FD RID: 5629
		private readonly string message;

		// Token: 0x040015FE RID: 5630
		private readonly string source;

		// Token: 0x040015FF RID: 5631
		private readonly string sqlState;

		// Token: 0x04001600 RID: 5632
		private readonly int nativeError;
	}
}
