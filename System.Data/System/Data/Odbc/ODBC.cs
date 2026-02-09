using System;
using System.Data.Common;
using System.Globalization;

namespace System.Data.Odbc
{
	// Token: 0x0200028A RID: 650
	internal static class ODBC
	{
		// Token: 0x0600271F RID: 10015 RVA: 0x00109D1C File Offset: 0x0010911C
		internal static Exception ConnectionClosed()
		{
			return ADP.InvalidOperation(Res.GetString("Odbc_ConnectionClosed"));
		}

		// Token: 0x06002720 RID: 10016 RVA: 0x00109D38 File Offset: 0x00109138
		internal static Exception OpenConnectionNoOwner()
		{
			return ADP.InvalidOperation(Res.GetString("Odbc_OpenConnectionNoOwner"));
		}

		// Token: 0x06002721 RID: 10017 RVA: 0x00109D54 File Offset: 0x00109154
		internal static Exception UnknownSQLType(ODBC32.SQL_TYPE sqltype)
		{
			return ADP.Argument(Res.GetString("Odbc_UnknownSQLType", new object[]
			{
				sqltype.ToString()
			}));
		}

		// Token: 0x06002722 RID: 10018 RVA: 0x00109D88 File Offset: 0x00109188
		internal static Exception ConnectionStringTooLong()
		{
			return ADP.Argument(Res.GetString("OdbcConnection_ConnectionStringTooLong", new object[]
			{
				1024
			}));
		}

		// Token: 0x06002723 RID: 10019 RVA: 0x00109DB8 File Offset: 0x001091B8
		internal static ArgumentException GetSchemaRestrictionRequired()
		{
			return ADP.Argument(Res.GetString("ODBC_GetSchemaRestrictionRequired"));
		}

		// Token: 0x06002724 RID: 10020 RVA: 0x00109DD4 File Offset: 0x001091D4
		internal static ArgumentOutOfRangeException NotSupportedEnumerationValue(Type type, int value)
		{
			return ADP.ArgumentOutOfRange(Res.GetString("ODBC_NotSupportedEnumerationValue", new object[]
			{
				type.Name,
				value.ToString(CultureInfo.InvariantCulture)
			}), type.Name);
		}

		// Token: 0x06002725 RID: 10021 RVA: 0x00109E14 File Offset: 0x00109214
		internal static ArgumentOutOfRangeException NotSupportedCommandType(CommandType value)
		{
			return ODBC.NotSupportedEnumerationValue(typeof(CommandType), (int)value);
		}

		// Token: 0x06002726 RID: 10022 RVA: 0x00109E34 File Offset: 0x00109234
		internal static ArgumentOutOfRangeException NotSupportedIsolationLevel(IsolationLevel value)
		{
			return ODBC.NotSupportedEnumerationValue(typeof(IsolationLevel), (int)value);
		}

		// Token: 0x06002727 RID: 10023 RVA: 0x00109E54 File Offset: 0x00109254
		internal static InvalidOperationException NoMappingForSqlTransactionLevel(int value)
		{
			return ADP.DataAdapter(Res.GetString("Odbc_NoMappingForSqlTransactionLevel", new object[]
			{
				value.ToString(CultureInfo.InvariantCulture)
			}));
		}

		// Token: 0x06002728 RID: 10024 RVA: 0x00109E88 File Offset: 0x00109288
		internal static Exception NegativeArgument()
		{
			return ADP.Argument(Res.GetString("Odbc_NegativeArgument"));
		}

		// Token: 0x06002729 RID: 10025 RVA: 0x00109EA4 File Offset: 0x001092A4
		internal static Exception CantSetPropertyOnOpenConnection()
		{
			return ADP.InvalidOperation(Res.GetString("Odbc_CantSetPropertyOnOpenConnection"));
		}

		// Token: 0x0600272A RID: 10026 RVA: 0x00109EC0 File Offset: 0x001092C0
		internal static Exception CantEnableConnectionpooling(ODBC32.RetCode retcode)
		{
			return ADP.DataAdapter(Res.GetString("Odbc_CantEnableConnectionpooling", new object[]
			{
				ODBC32.RetcodeToString(retcode)
			}));
		}

		// Token: 0x0600272B RID: 10027 RVA: 0x00109EEC File Offset: 0x001092EC
		internal static Exception CantAllocateEnvironmentHandle(ODBC32.RetCode retcode)
		{
			return ADP.DataAdapter(Res.GetString("Odbc_CantAllocateEnvironmentHandle", new object[]
			{
				ODBC32.RetcodeToString(retcode)
			}));
		}

		// Token: 0x0600272C RID: 10028 RVA: 0x00109F18 File Offset: 0x00109318
		internal static Exception FailedToGetDescriptorHandle(ODBC32.RetCode retcode)
		{
			return ADP.DataAdapter(Res.GetString("Odbc_FailedToGetDescriptorHandle", new object[]
			{
				ODBC32.RetcodeToString(retcode)
			}));
		}

		// Token: 0x0600272D RID: 10029 RVA: 0x00109F44 File Offset: 0x00109344
		internal static Exception NotInTransaction()
		{
			return ADP.InvalidOperation(Res.GetString("Odbc_NotInTransaction"));
		}

		// Token: 0x0600272E RID: 10030 RVA: 0x00109F60 File Offset: 0x00109360
		internal static Exception UnknownOdbcType(OdbcType odbctype)
		{
			return ADP.InvalidEnumerationValue(typeof(OdbcType), (int)odbctype);
		}

		// Token: 0x0600272F RID: 10031 RVA: 0x00109F80 File Offset: 0x00109380
		internal static void TraceODBC(int level, string method, ODBC32.RetCode retcode)
		{
			Bid.TraceSqlReturn("<odbc|API|ODBC|RET> %08X{SQLRETURN}, method=%ls\n", retcode, method);
		}

		// Token: 0x06002730 RID: 10032 RVA: 0x00109F9C File Offset: 0x0010939C
		internal static short ShortStringLength(string inputString)
		{
			return checked((short)ADP.StringLength(inputString));
		}

		// Token: 0x040019F9 RID: 6649
		internal const string Pwd = "pwd";
	}
}
