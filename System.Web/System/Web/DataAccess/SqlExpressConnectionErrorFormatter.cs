using System;

namespace System.Web.DataAccess
{
	// Token: 0x020001AD RID: 429
	internal sealed class SqlExpressConnectionErrorFormatter : DataConnectionErrorFormatter
	{
		// Token: 0x06001659 RID: 5721 RVA: 0x00046B29 File Offset: 0x00044D29
		internal SqlExpressConnectionErrorFormatter(DataConnectionErrorEnum error)
		{
			this._UserName = (HttpRuntime.HasUnmanagedPermission() ? DataConnectionHelper.GetCurrentName() : string.Empty);
			this._Error = error;
		}

		// Token: 0x0600165A RID: 5722 RVA: 0x00046B51 File Offset: 0x00044D51
		internal SqlExpressConnectionErrorFormatter(string userName, DataConnectionErrorEnum error)
		{
			this._UserName = userName;
			this._Error = error;
		}

		// Token: 0x17000697 RID: 1687
		// (get) Token: 0x0600165B RID: 5723 RVA: 0x00046B68 File Offset: 0x00044D68
		protected override string ErrorTitle
		{
			get
			{
				string name = null;
				switch (this._Error)
				{
				case DataConnectionErrorEnum.CanNotCreateDataDir:
					name = "DataAccessError_CanNotCreateDataDir_Title";
					break;
				case DataConnectionErrorEnum.CanNotWriteToDataDir:
					name = "SqlExpressError_CanNotWriteToDataDir_Title";
					break;
				case DataConnectionErrorEnum.CanNotWriteToDBFile:
					name = "SqlExpressError_CanNotWriteToDbfFile_Title";
					break;
				}
				return SR.GetString(name);
			}
		}

		// Token: 0x17000698 RID: 1688
		// (get) Token: 0x0600165C RID: 5724 RVA: 0x00046BB0 File Offset: 0x00044DB0
		protected override string Description
		{
			get
			{
				string name = null;
				string name2 = null;
				switch (this._Error)
				{
				case DataConnectionErrorEnum.CanNotCreateDataDir:
					name = "DataAccessError_CanNotCreateDataDir_Description";
					name2 = "DataAccessError_CanNotCreateDataDir_Description_2";
					break;
				case DataConnectionErrorEnum.CanNotWriteToDataDir:
					name = "SqlExpressError_CanNotWriteToDataDir_Description";
					name2 = "SqlExpressError_CanNotWriteToDataDir_Description_2";
					break;
				case DataConnectionErrorEnum.CanNotWriteToDBFile:
					name = "SqlExpressError_CanNotWriteToDbfFile_Description";
					name2 = "SqlExpressError_CanNotWriteToDbfFile_Description_2";
					break;
				}
				string @string;
				if (!string.IsNullOrEmpty(this._UserName))
				{
					@string = SR.GetString(name, new object[]
					{
						this._UserName
					});
				}
				else
				{
					@string = SR.GetString(name2);
				}
				return @string + " " + SR.GetString("SqlExpressError_Description_1");
			}
		}
	}
}
