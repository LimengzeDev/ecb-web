using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Data.SqlTypes;
using System.Globalization;
using System.Linq;
using System.Transactions;
using Microsoft.SqlServer.Server;

namespace System.Data.SqlClient
{
	// Token: 0x02000202 RID: 514
	internal static class SQL
	{
		// Token: 0x06001FB8 RID: 8120 RVA: 0x000DC014 File Offset: 0x000DB414
		internal static Exception CannotGetDTCAddress()
		{
			return ADP.InvalidOperation(Res.GetString("SQL_CannotGetDTCAddress"));
		}

		// Token: 0x06001FB9 RID: 8121 RVA: 0x000DC030 File Offset: 0x000DB430
		internal static Exception InvalidOptionLength(string key)
		{
			return ADP.Argument(Res.GetString("SQL_InvalidOptionLength", new object[]
			{
				key
			}));
		}

		// Token: 0x06001FBA RID: 8122 RVA: 0x000DC058 File Offset: 0x000DB458
		internal static Exception InvalidInternalPacketSize(string str)
		{
			return ADP.ArgumentOutOfRange(str);
		}

		// Token: 0x06001FBB RID: 8123 RVA: 0x000DC06C File Offset: 0x000DB46C
		internal static Exception InvalidPacketSize()
		{
			return ADP.ArgumentOutOfRange(Res.GetString("SQL_InvalidTDSPacketSize"));
		}

		// Token: 0x06001FBC RID: 8124 RVA: 0x000DC088 File Offset: 0x000DB488
		internal static Exception InvalidPacketSizeValue()
		{
			return ADP.Argument(Res.GetString("SQL_InvalidPacketSizeValue"));
		}

		// Token: 0x06001FBD RID: 8125 RVA: 0x000DC0A4 File Offset: 0x000DB4A4
		internal static Exception InvalidSSPIPacketSize()
		{
			return ADP.Argument(Res.GetString("SQL_InvalidSSPIPacketSize"));
		}

		// Token: 0x06001FBE RID: 8126 RVA: 0x000DC0C0 File Offset: 0x000DB4C0
		internal static Exception NullEmptyTransactionName()
		{
			return ADP.Argument(Res.GetString("SQL_NullEmptyTransactionName"));
		}

		// Token: 0x06001FBF RID: 8127 RVA: 0x000DC0DC File Offset: 0x000DB4DC
		internal static Exception SnapshotNotSupported(IsolationLevel level)
		{
			return ADP.Argument(Res.GetString("SQL_SnapshotNotSupported", new object[]
			{
				typeof(IsolationLevel),
				level.ToString()
			}));
		}

		// Token: 0x06001FC0 RID: 8128 RVA: 0x000DC11C File Offset: 0x000DB51C
		internal static Exception UserInstanceFailoverNotCompatible()
		{
			return ADP.Argument(Res.GetString("SQL_UserInstanceFailoverNotCompatible"));
		}

		// Token: 0x06001FC1 RID: 8129 RVA: 0x000DC138 File Offset: 0x000DB538
		internal static Exception CredentialsNotProvided(SqlAuthenticationMethod auth)
		{
			return ADP.InvalidOperation(Res.GetString("SQL_CredentialsNotProvided", new object[]
			{
				DbConnectionStringBuilderUtil.AuthenticationTypeToString(auth)
			}));
		}

		// Token: 0x06001FC2 RID: 8130 RVA: 0x000DC164 File Offset: 0x000DB564
		internal static Exception AuthenticationAndIntegratedSecurity()
		{
			return ADP.Argument(Res.GetString("SQL_AuthenticationAndIntegratedSecurity"));
		}

		// Token: 0x06001FC3 RID: 8131 RVA: 0x000DC180 File Offset: 0x000DB580
		internal static Exception IntegratedWithUserIDAndPassword()
		{
			return ADP.Argument(Res.GetString("SQL_IntegratedWithUserIDAndPassword"));
		}

		// Token: 0x06001FC4 RID: 8132 RVA: 0x000DC19C File Offset: 0x000DB59C
		internal static Exception InteractiveWithoutUserID()
		{
			return ADP.Argument(Res.GetString("SQL_InteractiveWithoutUserID"));
		}

		// Token: 0x06001FC5 RID: 8133 RVA: 0x000DC1B8 File Offset: 0x000DB5B8
		internal static Exception InteractiveWithPassword()
		{
			return ADP.Argument(Res.GetString("SQL_InteractiveWithPassword"));
		}

		// Token: 0x06001FC6 RID: 8134 RVA: 0x000DC1D4 File Offset: 0x000DB5D4
		internal static Exception SettingIntegratedWithCredential()
		{
			return ADP.InvalidOperation(Res.GetString("SQL_SettingIntegratedWithCredential"));
		}

		// Token: 0x06001FC7 RID: 8135 RVA: 0x000DC1F0 File Offset: 0x000DB5F0
		internal static Exception SettingCredentialWithIntegratedArgument()
		{
			return ADP.Argument(Res.GetString("SQL_SettingCredentialWithIntegrated"));
		}

		// Token: 0x06001FC8 RID: 8136 RVA: 0x000DC20C File Offset: 0x000DB60C
		internal static Exception SettingCredentialWithIntegratedInvalid()
		{
			return ADP.InvalidOperation(Res.GetString("SQL_SettingCredentialWithIntegrated"));
		}

		// Token: 0x06001FC9 RID: 8137 RVA: 0x000DC228 File Offset: 0x000DB628
		internal static Exception InvalidSQLServerVersionUnknown()
		{
			return ADP.DataAdapter(Res.GetString("SQL_InvalidSQLServerVersionUnknown"));
		}

		// Token: 0x06001FCA RID: 8138 RVA: 0x000DC244 File Offset: 0x000DB644
		internal static Exception SynchronousCallMayNotPend()
		{
			return new Exception(Res.GetString("Sql_InternalError"));
		}

		// Token: 0x06001FCB RID: 8139 RVA: 0x000DC260 File Offset: 0x000DB660
		internal static Exception ConnectionLockedForBcpEvent()
		{
			return ADP.InvalidOperation(Res.GetString("SQL_ConnectionLockedForBcpEvent"));
		}

		// Token: 0x06001FCC RID: 8140 RVA: 0x000DC27C File Offset: 0x000DB67C
		internal static Exception AsyncConnectionRequired()
		{
			return ADP.InvalidOperation(Res.GetString("SQL_AsyncConnectionRequired"));
		}

		// Token: 0x06001FCD RID: 8141 RVA: 0x000DC298 File Offset: 0x000DB698
		internal static Exception FatalTimeout()
		{
			return ADP.InvalidOperation(Res.GetString("SQL_FatalTimeout"));
		}

		// Token: 0x06001FCE RID: 8142 RVA: 0x000DC2B4 File Offset: 0x000DB6B4
		internal static Exception InstanceFailure()
		{
			return ADP.InvalidOperation(Res.GetString("SQL_InstanceFailure"));
		}

		// Token: 0x06001FCF RID: 8143 RVA: 0x000DC2D0 File Offset: 0x000DB6D0
		internal static Exception ChangePasswordArgumentMissing(string argumentName)
		{
			return ADP.ArgumentNull(Res.GetString("SQL_ChangePasswordArgumentMissing", new object[]
			{
				argumentName
			}));
		}

		// Token: 0x06001FD0 RID: 8144 RVA: 0x000DC2F8 File Offset: 0x000DB6F8
		internal static Exception ChangePasswordConflictsWithSSPI()
		{
			return ADP.Argument(Res.GetString("SQL_ChangePasswordConflictsWithSSPI"));
		}

		// Token: 0x06001FD1 RID: 8145 RVA: 0x000DC314 File Offset: 0x000DB714
		internal static Exception ChangePasswordRequiresYukon()
		{
			return ADP.InvalidOperation(Res.GetString("SQL_ChangePasswordRequiresYukon"));
		}

		// Token: 0x06001FD2 RID: 8146 RVA: 0x000DC330 File Offset: 0x000DB730
		internal static Exception UnknownSysTxIsolationLevel(IsolationLevel isolationLevel)
		{
			return ADP.InvalidOperation(Res.GetString("SQL_UnknownSysTxIsolationLevel", new object[]
			{
				isolationLevel.ToString()
			}));
		}

		// Token: 0x06001FD3 RID: 8147 RVA: 0x000DC364 File Offset: 0x000DB764
		internal static Exception ChangePasswordUseOfUnallowedKey(string key)
		{
			return ADP.InvalidOperation(Res.GetString("SQL_ChangePasswordUseOfUnallowedKey", new object[]
			{
				key
			}));
		}

		// Token: 0x06001FD4 RID: 8148 RVA: 0x000DC38C File Offset: 0x000DB78C
		internal static Exception InvalidPartnerConfiguration(string server, string database)
		{
			return ADP.InvalidOperation(Res.GetString("SQL_InvalidPartnerConfiguration", new object[]
			{
				server,
				database
			}));
		}

		// Token: 0x06001FD5 RID: 8149 RVA: 0x000DC3B8 File Offset: 0x000DB7B8
		internal static Exception BatchedUpdateColumnEncryptionSettingMismatch()
		{
			return ADP.InvalidOperation(Res.GetString("TCE_BatchedUpdateColumnEncryptionSettingMismatch", new object[]
			{
				"SqlCommandColumnEncryptionSetting",
				"SelectCommand",
				"InsertCommand",
				"UpdateCommand",
				"DeleteCommand"
			}));
		}

		// Token: 0x06001FD6 RID: 8150 RVA: 0x000DC404 File Offset: 0x000DB804
		internal static Exception MARSUnspportedOnConnection()
		{
			return ADP.InvalidOperation(Res.GetString("SQL_MarsUnsupportedOnConnection"));
		}

		// Token: 0x06001FD7 RID: 8151 RVA: 0x000DC420 File Offset: 0x000DB820
		internal static Exception CannotModifyPropertyAsyncOperationInProgress(string property)
		{
			return ADP.InvalidOperation(Res.GetString("SQL_CannotModifyPropertyAsyncOperationInProgress", new object[]
			{
				property
			}));
		}

		// Token: 0x06001FD8 RID: 8152 RVA: 0x000DC448 File Offset: 0x000DB848
		internal static Exception NonLocalSSEInstance()
		{
			return ADP.NotSupported(Res.GetString("SQL_NonLocalSSEInstance"));
		}

		// Token: 0x06001FD9 RID: 8153 RVA: 0x000DC464 File Offset: 0x000DB864
		internal static Exception UnsupportedAuthentication(string authentication)
		{
			return ADP.NotSupported(Res.GetString("SQL_UnsupportedAuthentication", new object[]
			{
				authentication
			}));
		}

		// Token: 0x06001FDA RID: 8154 RVA: 0x000DC48C File Offset: 0x000DB88C
		internal static Exception UnsupportedSqlAuthenticationMethod(SqlAuthenticationMethod authentication)
		{
			return ADP.NotSupported(Res.GetString("SQL_UnsupportedSqlAuthenticationMethod", new object[]
			{
				authentication
			}));
		}

		// Token: 0x06001FDB RID: 8155 RVA: 0x000DC4B8 File Offset: 0x000DB8B8
		internal static Exception CannotCreateAuthProvider(string authentication, string type, Exception e)
		{
			return ADP.Argument(Res.GetString("SQL_CannotCreateAuthProvider", new object[]
			{
				authentication,
				type
			}), e);
		}

		// Token: 0x06001FDC RID: 8156 RVA: 0x000DC4E4 File Offset: 0x000DB8E4
		internal static Exception CannotCreateSqlAuthInitializer(string type, Exception e)
		{
			return ADP.Argument(Res.GetString("SQL_CannotCreateAuthInitializer", new object[]
			{
				type
			}), e);
		}

		// Token: 0x06001FDD RID: 8157 RVA: 0x000DC50C File Offset: 0x000DB90C
		internal static Exception CannotInitializeAuthProvider(string type, Exception e)
		{
			return ADP.InvalidOperation(Res.GetString("SQL_CannotInitializeAuthProvider", new object[]
			{
				type
			}), e);
		}

		// Token: 0x06001FDE RID: 8158 RVA: 0x000DC534 File Offset: 0x000DB934
		internal static Exception UnsupportedAuthenticationByProvider(string authentication, string type)
		{
			return ADP.NotSupported(Res.GetString("SQL_UnsupportedAuthenticationByProvider", new object[]
			{
				type,
				authentication
			}));
		}

		// Token: 0x06001FDF RID: 8159 RVA: 0x000DC560 File Offset: 0x000DB960
		internal static Exception CannotFindAuthProvider(string authentication)
		{
			return ADP.Argument(Res.GetString("SQL_CannotFindAuthProvider", new object[]
			{
				authentication
			}));
		}

		// Token: 0x06001FE0 RID: 8160 RVA: 0x000DC588 File Offset: 0x000DB988
		internal static Exception CannotGetAuthProviderConfig(Exception e)
		{
			return ADP.InvalidOperation(Res.GetString("SQL_CannotGetAuthProviderConfig"), e);
		}

		// Token: 0x06001FE1 RID: 8161 RVA: 0x000DC5A8 File Offset: 0x000DB9A8
		internal static Exception ParameterCannotBeEmpty(string paramName)
		{
			return ADP.ArgumentNull(Res.GetString("SQL_ParameterCannotBeEmpty", new object[]
			{
				paramName
			}));
		}

		// Token: 0x06001FE2 RID: 8162 RVA: 0x000DC5D0 File Offset: 0x000DB9D0
		internal static Exception NotificationsRequireYukon()
		{
			return ADP.NotSupported(Res.GetString("SQL_NotificationsRequireYukon"));
		}

		// Token: 0x06001FE3 RID: 8163 RVA: 0x000DC5EC File Offset: 0x000DB9EC
		internal static ArgumentOutOfRangeException NotSupportedEnumerationValue(Type type, int value)
		{
			return ADP.ArgumentOutOfRange(Res.GetString("SQL_NotSupportedEnumerationValue", new object[]
			{
				type.Name,
				value.ToString(CultureInfo.InvariantCulture)
			}), type.Name);
		}

		// Token: 0x06001FE4 RID: 8164 RVA: 0x000DC62C File Offset: 0x000DBA2C
		internal static ArgumentOutOfRangeException NotSupportedCommandType(CommandType value)
		{
			return SQL.NotSupportedEnumerationValue(typeof(CommandType), (int)value);
		}

		// Token: 0x06001FE5 RID: 8165 RVA: 0x000DC64C File Offset: 0x000DBA4C
		internal static ArgumentOutOfRangeException NotSupportedIsolationLevel(IsolationLevel value)
		{
			return SQL.NotSupportedEnumerationValue(typeof(IsolationLevel), (int)value);
		}

		// Token: 0x06001FE6 RID: 8166 RVA: 0x000DC66C File Offset: 0x000DBA6C
		internal static Exception OperationCancelled()
		{
			return ADP.InvalidOperation(Res.GetString("SQL_OperationCancelled"));
		}

		// Token: 0x06001FE7 RID: 8167 RVA: 0x000DC68C File Offset: 0x000DBA8C
		internal static Exception PendingBeginXXXExists()
		{
			return ADP.InvalidOperation(Res.GetString("SQL_PendingBeginXXXExists"));
		}

		// Token: 0x06001FE8 RID: 8168 RVA: 0x000DC6A8 File Offset: 0x000DBAA8
		internal static ArgumentOutOfRangeException InvalidSqlDependencyTimeout(string param)
		{
			return ADP.ArgumentOutOfRange(Res.GetString("SqlDependency_InvalidTimeout"), param);
		}

		// Token: 0x06001FE9 RID: 8169 RVA: 0x000DC6C8 File Offset: 0x000DBAC8
		internal static Exception NonXmlResult()
		{
			return ADP.InvalidOperation(Res.GetString("SQL_NonXmlResult"));
		}

		// Token: 0x06001FEA RID: 8170 RVA: 0x000DC6E4 File Offset: 0x000DBAE4
		internal static Exception InvalidUdt3PartNameFormat()
		{
			return ADP.Argument(Res.GetString("SQL_InvalidUdt3PartNameFormat"));
		}

		// Token: 0x06001FEB RID: 8171 RVA: 0x000DC700 File Offset: 0x000DBB00
		internal static Exception InvalidParameterTypeNameFormat()
		{
			return ADP.Argument(Res.GetString("SQL_InvalidParameterTypeNameFormat"));
		}

		// Token: 0x06001FEC RID: 8172 RVA: 0x000DC71C File Offset: 0x000DBB1C
		internal static Exception InvalidParameterNameLength(string value)
		{
			return ADP.Argument(Res.GetString("SQL_InvalidParameterNameLength", new object[]
			{
				value
			}));
		}

		// Token: 0x06001FED RID: 8173 RVA: 0x000DC744 File Offset: 0x000DBB44
		internal static Exception PrecisionValueOutOfRange(byte precision)
		{
			return ADP.Argument(Res.GetString("SQL_PrecisionValueOutOfRange", new object[]
			{
				precision.ToString(CultureInfo.InvariantCulture)
			}));
		}

		// Token: 0x06001FEE RID: 8174 RVA: 0x000DC778 File Offset: 0x000DBB78
		internal static Exception ScaleValueOutOfRange(byte scale)
		{
			return ADP.Argument(Res.GetString("SQL_ScaleValueOutOfRange", new object[]
			{
				scale.ToString(CultureInfo.InvariantCulture)
			}));
		}

		// Token: 0x06001FEF RID: 8175 RVA: 0x000DC7AC File Offset: 0x000DBBAC
		internal static Exception TimeScaleValueOutOfRange(byte scale)
		{
			return ADP.Argument(Res.GetString("SQL_TimeScaleValueOutOfRange", new object[]
			{
				scale.ToString(CultureInfo.InvariantCulture)
			}));
		}

		// Token: 0x06001FF0 RID: 8176 RVA: 0x000DC7E0 File Offset: 0x000DBBE0
		internal static Exception InvalidSqlDbType(SqlDbType value)
		{
			return ADP.InvalidEnumerationValue(typeof(SqlDbType), (int)value);
		}

		// Token: 0x06001FF1 RID: 8177 RVA: 0x000DC800 File Offset: 0x000DBC00
		internal static Exception UnsupportedTVPOutputParameter(ParameterDirection direction, string paramName)
		{
			return ADP.NotSupported(Res.GetString("SqlParameter_UnsupportedTVPOutputParameter", new object[]
			{
				direction.ToString(),
				paramName
			}));
		}

		// Token: 0x06001FF2 RID: 8178 RVA: 0x000DC838 File Offset: 0x000DBC38
		internal static Exception DBNullNotSupportedForTVPValues(string paramName)
		{
			return ADP.NotSupported(Res.GetString("SqlParameter_DBNullNotSupportedForTVP", new object[]
			{
				paramName
			}));
		}

		// Token: 0x06001FF3 RID: 8179 RVA: 0x000DC860 File Offset: 0x000DBC60
		internal static Exception InvalidTableDerivedPrecisionForTvp(string columnName, byte precision)
		{
			return ADP.InvalidOperation(Res.GetString("SqlParameter_InvalidTableDerivedPrecisionForTvp", new object[]
			{
				precision,
				columnName,
				SqlDecimal.MaxPrecision
			}));
		}

		// Token: 0x06001FF4 RID: 8180 RVA: 0x000DC89C File Offset: 0x000DBC9C
		internal static Exception UnexpectedTypeNameForNonStructParams(string paramName)
		{
			return ADP.NotSupported(Res.GetString("SqlParameter_UnexpectedTypeNameForNonStruct", new object[]
			{
				paramName
			}));
		}

		// Token: 0x06001FF5 RID: 8181 RVA: 0x000DC8C4 File Offset: 0x000DBCC4
		internal static Exception SingleValuedStructNotSupported()
		{
			return ADP.NotSupported(Res.GetString("MetaType_SingleValuedStructNotSupported"));
		}

		// Token: 0x06001FF6 RID: 8182 RVA: 0x000DC8E0 File Offset: 0x000DBCE0
		internal static Exception ParameterInvalidVariant(string paramName)
		{
			return ADP.InvalidOperation(Res.GetString("SQL_ParameterInvalidVariant", new object[]
			{
				paramName
			}));
		}

		// Token: 0x06001FF7 RID: 8183 RVA: 0x000DC908 File Offset: 0x000DBD08
		internal static Exception MustSetTypeNameForParam(string paramType, string paramName)
		{
			return ADP.Argument(Res.GetString("SQL_ParameterTypeNameRequired", new object[]
			{
				paramType,
				paramName
			}));
		}

		// Token: 0x06001FF8 RID: 8184 RVA: 0x000DC934 File Offset: 0x000DBD34
		internal static Exception NullSchemaTableDataTypeNotSupported(string columnName)
		{
			return ADP.Argument(Res.GetString("NullSchemaTableDataTypeNotSupported", new object[]
			{
				columnName
			}));
		}

		// Token: 0x06001FF9 RID: 8185 RVA: 0x000DC95C File Offset: 0x000DBD5C
		internal static Exception InvalidSchemaTableOrdinals()
		{
			return ADP.Argument(Res.GetString("InvalidSchemaTableOrdinals"));
		}

		// Token: 0x06001FFA RID: 8186 RVA: 0x000DC978 File Offset: 0x000DBD78
		internal static Exception EnumeratedRecordMetaDataChanged(string fieldName, int recordNumber)
		{
			return ADP.Argument(Res.GetString("SQL_EnumeratedRecordMetaDataChanged", new object[]
			{
				fieldName,
				recordNumber
			}));
		}

		// Token: 0x06001FFB RID: 8187 RVA: 0x000DC9A8 File Offset: 0x000DBDA8
		internal static Exception EnumeratedRecordFieldCountChanged(int recordNumber)
		{
			return ADP.Argument(Res.GetString("SQL_EnumeratedRecordFieldCountChanged", new object[]
			{
				recordNumber
			}));
		}

		// Token: 0x06001FFC RID: 8188 RVA: 0x000DC9D4 File Offset: 0x000DBDD4
		internal static Exception InvalidTDSVersion()
		{
			return ADP.InvalidOperation(Res.GetString("SQL_InvalidTDSVersion"));
		}

		// Token: 0x06001FFD RID: 8189 RVA: 0x000DC9F0 File Offset: 0x000DBDF0
		internal static Exception ParsingError(ParsingErrorState state)
		{
			string name = "SQL_ParsingErrorWithState";
			object[] array = new object[1];
			int num = 0;
			int num2 = (int)state;
			array[num] = num2.ToString(CultureInfo.InvariantCulture);
			return ADP.InvalidOperation(Res.GetString(name, array));
		}

		// Token: 0x06001FFE RID: 8190 RVA: 0x000DCA24 File Offset: 0x000DBE24
		internal static Exception ParsingError(ParsingErrorState state, Exception innerException)
		{
			string name = "SQL_ParsingErrorWithState";
			object[] array = new object[1];
			int num = 0;
			int num2 = (int)state;
			array[num] = num2.ToString(CultureInfo.InvariantCulture);
			return ADP.InvalidOperation(Res.GetString(name, array), innerException);
		}

		// Token: 0x06001FFF RID: 8191 RVA: 0x000DCA58 File Offset: 0x000DBE58
		internal static Exception ParsingErrorValue(ParsingErrorState state, int value)
		{
			string name = "SQL_ParsingErrorValue";
			object[] array = new object[2];
			int num = 0;
			int num2 = (int)state;
			array[num] = num2.ToString(CultureInfo.InvariantCulture);
			array[1] = value;
			return ADP.InvalidOperation(Res.GetString(name, array));
		}

		// Token: 0x06002000 RID: 8192 RVA: 0x000DCA94 File Offset: 0x000DBE94
		internal static Exception ParsingErrorOffset(ParsingErrorState state, int offset)
		{
			string name = "SQL_ParsingErrorOffset";
			object[] array = new object[2];
			int num = 0;
			int num2 = (int)state;
			array[num] = num2.ToString(CultureInfo.InvariantCulture);
			array[1] = offset;
			return ADP.InvalidOperation(Res.GetString(name, array));
		}

		// Token: 0x06002001 RID: 8193 RVA: 0x000DCAD0 File Offset: 0x000DBED0
		internal static Exception ParsingErrorFeatureId(ParsingErrorState state, int featureId)
		{
			string name = "SQL_ParsingErrorFeatureId";
			object[] array = new object[2];
			int num = 0;
			int num2 = (int)state;
			array[num] = num2.ToString(CultureInfo.InvariantCulture);
			array[1] = featureId;
			return ADP.InvalidOperation(Res.GetString(name, array));
		}

		// Token: 0x06002002 RID: 8194 RVA: 0x000DCB0C File Offset: 0x000DBF0C
		internal static Exception ParsingErrorToken(ParsingErrorState state, int token)
		{
			string name = "SQL_ParsingErrorToken";
			object[] array = new object[2];
			int num = 0;
			int num2 = (int)state;
			array[num] = num2.ToString(CultureInfo.InvariantCulture);
			array[1] = token;
			return ADP.InvalidOperation(Res.GetString(name, array));
		}

		// Token: 0x06002003 RID: 8195 RVA: 0x000DCB48 File Offset: 0x000DBF48
		internal static Exception ParsingErrorLength(ParsingErrorState state, int length)
		{
			string name = "SQL_ParsingErrorLength";
			object[] array = new object[2];
			int num = 0;
			int num2 = (int)state;
			array[num] = num2.ToString(CultureInfo.InvariantCulture);
			array[1] = length;
			return ADP.InvalidOperation(Res.GetString(name, array));
		}

		// Token: 0x06002004 RID: 8196 RVA: 0x000DCB84 File Offset: 0x000DBF84
		internal static Exception ParsingErrorStatus(ParsingErrorState state, int status)
		{
			string name = "SQL_ParsingErrorStatus";
			object[] array = new object[2];
			int num = 0;
			int num2 = (int)state;
			array[num] = num2.ToString(CultureInfo.InvariantCulture);
			array[1] = status;
			return ADP.InvalidOperation(Res.GetString(name, array));
		}

		// Token: 0x06002005 RID: 8197 RVA: 0x000DCBC0 File Offset: 0x000DBFC0
		internal static Exception ParsingErrorLibraryType(ParsingErrorState state, int libraryType)
		{
			string name = "SQL_ParsingErrorAuthLibraryType";
			object[] array = new object[2];
			int num = 0;
			int num2 = (int)state;
			array[num] = num2.ToString(CultureInfo.InvariantCulture);
			array[1] = libraryType;
			return ADP.InvalidOperation(Res.GetString(name, array));
		}

		// Token: 0x06002006 RID: 8198 RVA: 0x000DCBFC File Offset: 0x000DBFFC
		internal static Exception MoneyOverflow(string moneyValue)
		{
			return ADP.Overflow(Res.GetString("SQL_MoneyOverflow", new object[]
			{
				moneyValue
			}));
		}

		// Token: 0x06002007 RID: 8199 RVA: 0x000DCC24 File Offset: 0x000DC024
		internal static Exception SmallDateTimeOverflow(string datetime)
		{
			return ADP.Overflow(Res.GetString("SQL_SmallDateTimeOverflow", new object[]
			{
				datetime
			}));
		}

		// Token: 0x06002008 RID: 8200 RVA: 0x000DCC4C File Offset: 0x000DC04C
		internal static Exception SNIPacketAllocationFailure()
		{
			return ADP.InvalidOperation(Res.GetString("SQL_SNIPacketAllocationFailure"));
		}

		// Token: 0x06002009 RID: 8201 RVA: 0x000DCC68 File Offset: 0x000DC068
		internal static Exception TimeOverflow(string time)
		{
			return ADP.Overflow(Res.GetString("SQL_TimeOverflow", new object[]
			{
				time
			}));
		}

		// Token: 0x0600200A RID: 8202 RVA: 0x000DCC90 File Offset: 0x000DC090
		internal static Exception InvalidRead()
		{
			return ADP.InvalidOperation(Res.GetString("SQL_InvalidRead"));
		}

		// Token: 0x0600200B RID: 8203 RVA: 0x000DCCAC File Offset: 0x000DC0AC
		internal static Exception NonBlobColumn(string columnName)
		{
			return ADP.InvalidCast(Res.GetString("SQL_NonBlobColumn", new object[]
			{
				columnName
			}));
		}

		// Token: 0x0600200C RID: 8204 RVA: 0x000DCCD4 File Offset: 0x000DC0D4
		internal static Exception NonCharColumn(string columnName)
		{
			return ADP.InvalidCast(Res.GetString("SQL_NonCharColumn", new object[]
			{
				columnName
			}));
		}

		// Token: 0x0600200D RID: 8205 RVA: 0x000DCCFC File Offset: 0x000DC0FC
		internal static Exception StreamNotSupportOnColumnType(string columnName)
		{
			return ADP.InvalidCast(Res.GetString("SQL_StreamNotSupportOnColumnType", new object[]
			{
				columnName
			}));
		}

		// Token: 0x0600200E RID: 8206 RVA: 0x000DCD24 File Offset: 0x000DC124
		internal static Exception StreamNotSupportOnEncryptedColumn(string columnName)
		{
			return ADP.InvalidOperation(Res.GetString("TCE_StreamNotSupportOnEncryptedColumn", new object[]
			{
				columnName,
				"Stream"
			}));
		}

		// Token: 0x0600200F RID: 8207 RVA: 0x000DCD54 File Offset: 0x000DC154
		internal static Exception SequentialAccessNotSupportedOnEncryptedColumn(string columnName)
		{
			return ADP.InvalidOperation(Res.GetString("TCE_SequentialAccessNotSupportedOnEncryptedColumn", new object[]
			{
				columnName,
				"CommandBehavior=SequentialAccess"
			}));
		}

		// Token: 0x06002010 RID: 8208 RVA: 0x000DCD84 File Offset: 0x000DC184
		internal static Exception TextReaderNotSupportOnColumnType(string columnName)
		{
			return ADP.InvalidCast(Res.GetString("SQL_TextReaderNotSupportOnColumnType", new object[]
			{
				columnName
			}));
		}

		// Token: 0x06002011 RID: 8209 RVA: 0x000DCDAC File Offset: 0x000DC1AC
		internal static Exception XmlReaderNotSupportOnColumnType(string columnName)
		{
			return ADP.InvalidCast(Res.GetString("SQL_XmlReaderNotSupportOnColumnType", new object[]
			{
				columnName
			}));
		}

		// Token: 0x06002012 RID: 8210 RVA: 0x000DCDD4 File Offset: 0x000DC1D4
		internal static Exception UDTUnexpectedResult(string exceptionText)
		{
			return ADP.TypeLoad(Res.GetString("SQLUDT_Unexpected", new object[]
			{
				exceptionText
			}));
		}

		// Token: 0x06002013 RID: 8211 RVA: 0x000DCDFC File Offset: 0x000DC1FC
		internal static Exception CannotCompleteDelegatedTransactionWithOpenResults(SqlInternalConnectionTds internalConnection)
		{
			return SqlException.CreateException(new SqlErrorCollection
			{
				new SqlError(-2, 0, 11, null, Res.GetString("ADP_OpenReaderExists"), "", 0, 258U)
			}, null, internalConnection, null);
		}

		// Token: 0x06002014 RID: 8212 RVA: 0x000DCE40 File Offset: 0x000DC240
		internal static TransactionPromotionException PromotionFailed(Exception inner)
		{
			TransactionPromotionException ex = new TransactionPromotionException(Res.GetString("SqlDelegatedTransaction_PromotionFailed"), inner);
			ADP.TraceExceptionAsReturnValue(ex);
			return ex;
		}

		// Token: 0x06002015 RID: 8213 RVA: 0x000DCE68 File Offset: 0x000DC268
		internal static Exception SqlCommandHasExistingSqlNotificationRequest()
		{
			return ADP.InvalidOperation(Res.GetString("SQLNotify_AlreadyHasCommand"));
		}

		// Token: 0x06002016 RID: 8214 RVA: 0x000DCE84 File Offset: 0x000DC284
		internal static Exception SqlDepCannotBeCreatedInProc()
		{
			return ADP.InvalidOperation(Res.GetString("SqlNotify_SqlDepCannotBeCreatedInProc"));
		}

		// Token: 0x06002017 RID: 8215 RVA: 0x000DCEA0 File Offset: 0x000DC2A0
		internal static Exception SqlDepDefaultOptionsButNoStart()
		{
			return ADP.InvalidOperation(Res.GetString("SqlDependency_DefaultOptionsButNoStart"));
		}

		// Token: 0x06002018 RID: 8216 RVA: 0x000DCEBC File Offset: 0x000DC2BC
		internal static Exception SqlDependencyDatabaseBrokerDisabled()
		{
			return ADP.InvalidOperation(Res.GetString("SqlDependency_DatabaseBrokerDisabled"));
		}

		// Token: 0x06002019 RID: 8217 RVA: 0x000DCED8 File Offset: 0x000DC2D8
		internal static Exception SqlDependencyEventNoDuplicate()
		{
			return ADP.InvalidOperation(Res.GetString("SqlDependency_EventNoDuplicate"));
		}

		// Token: 0x0600201A RID: 8218 RVA: 0x000DCEF4 File Offset: 0x000DC2F4
		internal static Exception SqlDependencyDuplicateStart()
		{
			return ADP.InvalidOperation(Res.GetString("SqlDependency_DuplicateStart"));
		}

		// Token: 0x0600201B RID: 8219 RVA: 0x000DCF10 File Offset: 0x000DC310
		internal static Exception SqlDependencyIdMismatch()
		{
			return ADP.InvalidOperation(Res.GetString("SqlDependency_IdMismatch"));
		}

		// Token: 0x0600201C RID: 8220 RVA: 0x000DCF2C File Offset: 0x000DC32C
		internal static Exception SqlDependencyNoMatchingServerStart()
		{
			return ADP.InvalidOperation(Res.GetString("SqlDependency_NoMatchingServerStart"));
		}

		// Token: 0x0600201D RID: 8221 RVA: 0x000DCF48 File Offset: 0x000DC348
		internal static Exception SqlDependencyNoMatchingServerDatabaseStart()
		{
			return ADP.InvalidOperation(Res.GetString("SqlDependency_NoMatchingServerDatabaseStart"));
		}

		// Token: 0x0600201E RID: 8222 RVA: 0x000DCF64 File Offset: 0x000DC364
		internal static Exception SqlNotificationException(SqlNotificationEventArgs notify)
		{
			return ADP.InvalidOperation(Res.GetString("SQLNotify_ErrorFormat", new object[]
			{
				notify.Type,
				notify.Info,
				notify.Source
			}));
		}

		// Token: 0x0600201F RID: 8223 RVA: 0x000DCFB0 File Offset: 0x000DC3B0
		internal static Exception SqlMetaDataNoMetaData()
		{
			return ADP.InvalidOperation(Res.GetString("SqlMetaData_NoMetadata"));
		}

		// Token: 0x06002020 RID: 8224 RVA: 0x000DCFCC File Offset: 0x000DC3CC
		internal static Exception MustSetUdtTypeNameForUdtParams()
		{
			return ADP.Argument(Res.GetString("SQLUDT_InvalidUdtTypeName"));
		}

		// Token: 0x06002021 RID: 8225 RVA: 0x000DCFE8 File Offset: 0x000DC3E8
		internal static Exception UnexpectedUdtTypeNameForNonUdtParams()
		{
			return ADP.Argument(Res.GetString("SQLUDT_UnexpectedUdtTypeName"));
		}

		// Token: 0x06002022 RID: 8226 RVA: 0x000DD004 File Offset: 0x000DC404
		internal static Exception UDTInvalidSqlType(string typeName)
		{
			return ADP.Argument(Res.GetString("SQLUDT_InvalidSqlType", new object[]
			{
				typeName
			}));
		}

		// Token: 0x06002023 RID: 8227 RVA: 0x000DD02C File Offset: 0x000DC42C
		internal static Exception InvalidSqlDbTypeForConstructor(SqlDbType type)
		{
			return ADP.Argument(Res.GetString("SqlMetaData_InvalidSqlDbTypeForConstructorFormat", new object[]
			{
				type.ToString()
			}));
		}

		// Token: 0x06002024 RID: 8228 RVA: 0x000DD060 File Offset: 0x000DC460
		internal static Exception NameTooLong(string parameterName)
		{
			return ADP.Argument(Res.GetString("SqlMetaData_NameTooLong"), parameterName);
		}

		// Token: 0x06002025 RID: 8229 RVA: 0x000DD080 File Offset: 0x000DC480
		internal static Exception InvalidSortOrder(SortOrder order)
		{
			return ADP.InvalidEnumerationValue(typeof(SortOrder), (int)order);
		}

		// Token: 0x06002026 RID: 8230 RVA: 0x000DD0A0 File Offset: 0x000DC4A0
		internal static Exception MustSpecifyBothSortOrderAndOrdinal(SortOrder order, int ordinal)
		{
			return ADP.InvalidOperation(Res.GetString("SqlMetaData_SpecifyBothSortOrderAndOrdinal", new object[]
			{
				order.ToString(),
				ordinal
			}));
		}

		// Token: 0x06002027 RID: 8231 RVA: 0x000DD0DC File Offset: 0x000DC4DC
		internal static Exception TableTypeCanOnlyBeParameter()
		{
			return ADP.Argument(Res.GetString("SQLTVP_TableTypeCanOnlyBeParameter"));
		}

		// Token: 0x06002028 RID: 8232 RVA: 0x000DD0F8 File Offset: 0x000DC4F8
		internal static Exception UnsupportedColumnTypeForSqlProvider(string columnName, string typeName)
		{
			return ADP.Argument(Res.GetString("SqlProvider_InvalidDataColumnType", new object[]
			{
				columnName,
				typeName
			}));
		}

		// Token: 0x06002029 RID: 8233 RVA: 0x000DD124 File Offset: 0x000DC524
		internal static Exception InvalidColumnMaxLength(string columnName, long maxLength)
		{
			return ADP.Argument(Res.GetString("SqlProvider_InvalidDataColumnMaxLength", new object[]
			{
				columnName,
				maxLength
			}));
		}

		// Token: 0x0600202A RID: 8234 RVA: 0x000DD154 File Offset: 0x000DC554
		internal static Exception InvalidColumnPrecScale()
		{
			return ADP.Argument(Res.GetString("SqlMisc_InvalidPrecScaleMessage"));
		}

		// Token: 0x0600202B RID: 8235 RVA: 0x000DD170 File Offset: 0x000DC570
		internal static Exception NotEnoughColumnsInStructuredType()
		{
			return ADP.Argument(Res.GetString("SqlProvider_NotEnoughColumnsInStructuredType"));
		}

		// Token: 0x0600202C RID: 8236 RVA: 0x000DD18C File Offset: 0x000DC58C
		internal static Exception DuplicateSortOrdinal(int sortOrdinal)
		{
			return ADP.InvalidOperation(Res.GetString("SqlProvider_DuplicateSortOrdinal", new object[]
			{
				sortOrdinal
			}));
		}

		// Token: 0x0600202D RID: 8237 RVA: 0x000DD1B8 File Offset: 0x000DC5B8
		internal static Exception MissingSortOrdinal(int sortOrdinal)
		{
			return ADP.InvalidOperation(Res.GetString("SqlProvider_MissingSortOrdinal", new object[]
			{
				sortOrdinal
			}));
		}

		// Token: 0x0600202E RID: 8238 RVA: 0x000DD1E4 File Offset: 0x000DC5E4
		internal static Exception SortOrdinalGreaterThanFieldCount(int columnOrdinal, int sortOrdinal)
		{
			return ADP.InvalidOperation(Res.GetString("SqlProvider_SortOrdinalGreaterThanFieldCount", new object[]
			{
				sortOrdinal,
				columnOrdinal
			}));
		}

		// Token: 0x0600202F RID: 8239 RVA: 0x000DD218 File Offset: 0x000DC618
		internal static Exception IEnumerableOfSqlDataRecordHasNoRows()
		{
			return ADP.Argument(Res.GetString("IEnumerableOfSqlDataRecordHasNoRows"));
		}

		// Token: 0x06002030 RID: 8240 RVA: 0x000DD234 File Offset: 0x000DC634
		internal static Exception SqlPipeCommandHookedUpToNonContextConnection()
		{
			return ADP.InvalidOperation(Res.GetString("SqlPipe_CommandHookedUpToNonContextConnection"));
		}

		// Token: 0x06002031 RID: 8241 RVA: 0x000DD250 File Offset: 0x000DC650
		internal static Exception SqlPipeMessageTooLong(int messageLength)
		{
			return ADP.Argument(Res.GetString("SqlPipe_MessageTooLong", new object[]
			{
				messageLength
			}));
		}

		// Token: 0x06002032 RID: 8242 RVA: 0x000DD27C File Offset: 0x000DC67C
		internal static Exception SqlPipeIsBusy()
		{
			return ADP.InvalidOperation(Res.GetString("SqlPipe_IsBusy"));
		}

		// Token: 0x06002033 RID: 8243 RVA: 0x000DD298 File Offset: 0x000DC698
		internal static Exception SqlPipeAlreadyHasAnOpenResultSet(string methodName)
		{
			return ADP.InvalidOperation(Res.GetString("SqlPipe_AlreadyHasAnOpenResultSet", new object[]
			{
				methodName
			}));
		}

		// Token: 0x06002034 RID: 8244 RVA: 0x000DD2C0 File Offset: 0x000DC6C0
		internal static Exception SqlPipeDoesNotHaveAnOpenResultSet(string methodName)
		{
			return ADP.InvalidOperation(Res.GetString("SqlPipe_DoesNotHaveAnOpenResultSet", new object[]
			{
				methodName
			}));
		}

		// Token: 0x06002035 RID: 8245 RVA: 0x000DD2E8 File Offset: 0x000DC6E8
		internal static Exception SqlResultSetClosed(string methodname)
		{
			if (methodname == null)
			{
				return ADP.InvalidOperation(Res.GetString("SQL_SqlResultSetClosed2"));
			}
			return ADP.InvalidOperation(Res.GetString("SQL_SqlResultSetClosed", new object[]
			{
				methodname
			}));
		}

		// Token: 0x06002036 RID: 8246 RVA: 0x000DD324 File Offset: 0x000DC724
		internal static Exception SqlResultSetNoData(string methodname)
		{
			return ADP.InvalidOperation(Res.GetString("ADP_DataReaderNoData", new object[]
			{
				methodname
			}));
		}

		// Token: 0x06002037 RID: 8247 RVA: 0x000DD34C File Offset: 0x000DC74C
		internal static Exception SqlRecordReadOnly(string methodname)
		{
			if (methodname == null)
			{
				return ADP.InvalidOperation(Res.GetString("SQL_SqlRecordReadOnly2"));
			}
			return ADP.InvalidOperation(Res.GetString("SQL_SqlRecordReadOnly", new object[]
			{
				methodname
			}));
		}

		// Token: 0x06002038 RID: 8248 RVA: 0x000DD388 File Offset: 0x000DC788
		internal static Exception SqlResultSetRowDeleted(string methodname)
		{
			if (methodname == null)
			{
				return ADP.InvalidOperation(Res.GetString("SQL_SqlResultSetRowDeleted2"));
			}
			return ADP.InvalidOperation(Res.GetString("SQL_SqlResultSetRowDeleted", new object[]
			{
				methodname
			}));
		}

		// Token: 0x06002039 RID: 8249 RVA: 0x000DD3C4 File Offset: 0x000DC7C4
		internal static Exception SqlResultSetCommandNotInSameConnection()
		{
			return ADP.InvalidOperation(Res.GetString("SQL_SqlResultSetCommandNotInSameConnection"));
		}

		// Token: 0x0600203A RID: 8250 RVA: 0x000DD3E0 File Offset: 0x000DC7E0
		internal static Exception SqlResultSetNoAcceptableCursor()
		{
			return ADP.InvalidOperation(Res.GetString("SQL_SqlResultSetNoAcceptableCursor"));
		}

		// Token: 0x0600203B RID: 8251 RVA: 0x000DD3FC File Offset: 0x000DC7FC
		internal static Exception BulkLoadMappingInaccessible()
		{
			return ADP.InvalidOperation(Res.GetString("SQL_BulkLoadMappingInaccessible"));
		}

		// Token: 0x0600203C RID: 8252 RVA: 0x000DD418 File Offset: 0x000DC818
		internal static Exception BulkLoadMappingsNamesOrOrdinalsOnly()
		{
			return ADP.InvalidOperation(Res.GetString("SQL_BulkLoadMappingsNamesOrOrdinalsOnly"));
		}

		// Token: 0x0600203D RID: 8253 RVA: 0x000DD434 File Offset: 0x000DC834
		internal static Exception BulkLoadCannotConvertValue(Type sourcetype, MetaType metatype, Exception e)
		{
			return ADP.InvalidOperation(Res.GetString("SQL_BulkLoadCannotConvertValue", new object[]
			{
				sourcetype.Name,
				metatype.TypeName
			}), e);
		}

		// Token: 0x0600203E RID: 8254 RVA: 0x000DD46C File Offset: 0x000DC86C
		internal static Exception BulkLoadNonMatchingColumnMapping()
		{
			return ADP.InvalidOperation(Res.GetString("SQL_BulkLoadNonMatchingColumnMapping"));
		}

		// Token: 0x0600203F RID: 8255 RVA: 0x000DD488 File Offset: 0x000DC888
		internal static Exception BulkLoadNonMatchingColumnName(string columnName)
		{
			return SQL.BulkLoadNonMatchingColumnName(columnName, null);
		}

		// Token: 0x06002040 RID: 8256 RVA: 0x000DD49C File Offset: 0x000DC89C
		internal static Exception BulkLoadNonMatchingColumnName(string columnName, Exception e)
		{
			return ADP.InvalidOperation(Res.GetString("SQL_BulkLoadNonMatchingColumnName", new object[]
			{
				columnName
			}), e);
		}

		// Token: 0x06002041 RID: 8257 RVA: 0x000DD4C4 File Offset: 0x000DC8C4
		internal static Exception BulkLoadStringTooLong()
		{
			return ADP.InvalidOperation(Res.GetString("SQL_BulkLoadStringTooLong"));
		}

		// Token: 0x06002042 RID: 8258 RVA: 0x000DD4E0 File Offset: 0x000DC8E0
		internal static Exception BulkLoadInvalidVariantValue()
		{
			return ADP.InvalidOperation(Res.GetString("SQL_BulkLoadInvalidVariantValue"));
		}

		// Token: 0x06002043 RID: 8259 RVA: 0x000DD4FC File Offset: 0x000DC8FC
		internal static Exception BulkLoadInvalidTimeout(int timeout)
		{
			return ADP.Argument(Res.GetString("SQL_BulkLoadInvalidTimeout", new object[]
			{
				timeout.ToString(CultureInfo.InvariantCulture)
			}));
		}

		// Token: 0x06002044 RID: 8260 RVA: 0x000DD530 File Offset: 0x000DC930
		internal static Exception BulkLoadExistingTransaction()
		{
			return ADP.InvalidOperation(Res.GetString("SQL_BulkLoadExistingTransaction"));
		}

		// Token: 0x06002045 RID: 8261 RVA: 0x000DD54C File Offset: 0x000DC94C
		internal static Exception BulkLoadNoCollation()
		{
			return ADP.InvalidOperation(Res.GetString("SQL_BulkLoadNoCollation"));
		}

		// Token: 0x06002046 RID: 8262 RVA: 0x000DD568 File Offset: 0x000DC968
		internal static Exception BulkLoadConflictingTransactionOption()
		{
			return ADP.Argument(Res.GetString("SQL_BulkLoadConflictingTransactionOption"));
		}

		// Token: 0x06002047 RID: 8263 RVA: 0x000DD584 File Offset: 0x000DC984
		internal static Exception BulkLoadLcidMismatch(int sourceLcid, string sourceColumnName, int destinationLcid, string destinationColumnName)
		{
			return ADP.InvalidOperation(Res.GetString("Sql_BulkLoadLcidMismatch", new object[]
			{
				sourceLcid,
				sourceColumnName,
				destinationLcid,
				destinationColumnName
			}));
		}

		// Token: 0x06002048 RID: 8264 RVA: 0x000DD5C0 File Offset: 0x000DC9C0
		internal static Exception InvalidOperationInsideEvent()
		{
			return ADP.InvalidOperation(Res.GetString("SQL_BulkLoadInvalidOperationInsideEvent"));
		}

		// Token: 0x06002049 RID: 8265 RVA: 0x000DD5DC File Offset: 0x000DC9DC
		internal static Exception BulkLoadMissingDestinationTable()
		{
			return ADP.InvalidOperation(Res.GetString("SQL_BulkLoadMissingDestinationTable"));
		}

		// Token: 0x0600204A RID: 8266 RVA: 0x000DD5F8 File Offset: 0x000DC9F8
		internal static Exception BulkLoadInvalidDestinationTable(string tableName, Exception inner)
		{
			return ADP.InvalidOperation(Res.GetString("SQL_BulkLoadInvalidDestinationTable", new object[]
			{
				tableName
			}), inner);
		}

		// Token: 0x0600204B RID: 8267 RVA: 0x000DD620 File Offset: 0x000DCA20
		internal static Exception BulkLoadBulkLoadNotAllowDBNull(string columnName)
		{
			return ADP.InvalidOperation(Res.GetString("SQL_BulkLoadNotAllowDBNull", new object[]
			{
				columnName
			}));
		}

		// Token: 0x0600204C RID: 8268 RVA: 0x000DD648 File Offset: 0x000DCA48
		internal static Exception BulkLoadPendingOperation()
		{
			return ADP.InvalidOperation(Res.GetString("SQL_BulkLoadPendingOperation"));
		}

		// Token: 0x0600204D RID: 8269 RVA: 0x000DD664 File Offset: 0x000DCA64
		internal static Exception InvalidKeyEncryptionAlgorithm(string encryptionAlgorithm, string validEncryptionAlgorithm, bool isSystemOp)
		{
			if (isSystemOp)
			{
				return ADP.Argument(Res.GetString("TCE_InvalidKeyEncryptionAlgorithmSysErr", new object[]
				{
					encryptionAlgorithm,
					validEncryptionAlgorithm
				}), "encryptionAlgorithm");
			}
			return ADP.Argument(Res.GetString("TCE_InvalidKeyEncryptionAlgorithm", new object[]
			{
				encryptionAlgorithm,
				validEncryptionAlgorithm
			}), "encryptionAlgorithm");
		}

		// Token: 0x0600204E RID: 8270 RVA: 0x000DD6BC File Offset: 0x000DCABC
		internal static Exception NullKeyEncryptionAlgorithm(bool isSystemOp)
		{
			if (isSystemOp)
			{
				return ADP.ArgumentNull("encryptionAlgorithm", Res.GetString("TCE_NullKeyEncryptionAlgorithmSysErr"));
			}
			return ADP.ArgumentNull("encryptionAlgorithm", Res.GetString("TCE_NullKeyEncryptionAlgorithm"));
		}

		// Token: 0x0600204F RID: 8271 RVA: 0x000DD6F8 File Offset: 0x000DCAF8
		internal static Exception EmptyColumnEncryptionKey()
		{
			return ADP.Argument(Res.GetString("TCE_EmptyColumnEncryptionKey"), "columnEncryptionKey");
		}

		// Token: 0x06002050 RID: 8272 RVA: 0x000DD71C File Offset: 0x000DCB1C
		internal static Exception NullColumnEncryptionKey()
		{
			return ADP.ArgumentNull("columnEncryptionKey", Res.GetString("TCE_NullColumnEncryptionKey"));
		}

		// Token: 0x06002051 RID: 8273 RVA: 0x000DD740 File Offset: 0x000DCB40
		internal static Exception EmptyEncryptedColumnEncryptionKey()
		{
			return ADP.Argument(Res.GetString("TCE_EmptyEncryptedColumnEncryptionKey"), "encryptedColumnEncryptionKey");
		}

		// Token: 0x06002052 RID: 8274 RVA: 0x000DD764 File Offset: 0x000DCB64
		internal static Exception NullEncryptedColumnEncryptionKey()
		{
			return ADP.ArgumentNull("encryptedColumnEncryptionKey", Res.GetString("TCE_NullEncryptedColumnEncryptionKey"));
		}

		// Token: 0x06002053 RID: 8275 RVA: 0x000DD788 File Offset: 0x000DCB88
		internal static Exception LargeCertificatePathLength(int actualLength, int maxLength, bool isSystemOp)
		{
			if (isSystemOp)
			{
				return ADP.Argument(Res.GetString("TCE_LargeCertificatePathLengthSysErr", new object[]
				{
					actualLength,
					maxLength
				}), "masterKeyPath");
			}
			return ADP.Argument(Res.GetString("TCE_LargeCertificatePathLength", new object[]
			{
				actualLength,
				maxLength
			}), "masterKeyPath");
		}

		// Token: 0x06002054 RID: 8276 RVA: 0x000DD7F4 File Offset: 0x000DCBF4
		internal static Exception NullCertificatePath(string[] validLocations, bool isSystemOp)
		{
			if (isSystemOp)
			{
				return ADP.ArgumentNull("masterKeyPath", Res.GetString("TCE_NullCertificatePathSysErr", new object[]
				{
					validLocations[0],
					validLocations[1],
					"/"
				}));
			}
			return ADP.ArgumentNull("masterKeyPath", Res.GetString("TCE_NullCertificatePath", new object[]
			{
				validLocations[0],
				validLocations[1],
				"/"
			}));
		}

		// Token: 0x06002055 RID: 8277 RVA: 0x000DD864 File Offset: 0x000DCC64
		internal static Exception NullCspKeyPath(bool isSystemOp)
		{
			if (isSystemOp)
			{
				return ADP.ArgumentNull("masterKeyPath", Res.GetString("TCE_NullCspPathSysErr", new object[]
				{
					"/"
				}));
			}
			return ADP.ArgumentNull("masterKeyPath", Res.GetString("TCE_NullCspPath", new object[]
			{
				"/"
			}));
		}

		// Token: 0x06002056 RID: 8278 RVA: 0x000DD8BC File Offset: 0x000DCCBC
		internal static Exception NullCngKeyPath(bool isSystemOp)
		{
			if (isSystemOp)
			{
				return ADP.ArgumentNull("masterKeyPath", Res.GetString("TCE_NullCngPathSysErr", new object[]
				{
					"/"
				}));
			}
			return ADP.ArgumentNull("masterKeyPath", Res.GetString("TCE_NullCngPath", new object[]
			{
				"/"
			}));
		}

		// Token: 0x06002057 RID: 8279 RVA: 0x000DD914 File Offset: 0x000DCD14
		internal static Exception InvalidCertificatePath(string actualCertificatePath, string[] validLocations, bool isSystemOp)
		{
			if (isSystemOp)
			{
				return ADP.Argument(Res.GetString("TCE_InvalidCertificatePathSysErr", new object[]
				{
					actualCertificatePath,
					validLocations[0],
					validLocations[1],
					"/"
				}), "masterKeyPath");
			}
			return ADP.Argument(Res.GetString("TCE_InvalidCertificatePath", new object[]
			{
				actualCertificatePath,
				validLocations[0],
				validLocations[1],
				"/"
			}), "masterKeyPath");
		}

		// Token: 0x06002058 RID: 8280 RVA: 0x000DD98C File Offset: 0x000DCD8C
		internal static Exception InvalidCspPath(string masterKeyPath, bool isSystemOp)
		{
			if (isSystemOp)
			{
				return ADP.Argument(Res.GetString("TCE_InvalidCspPathSysErr", new object[]
				{
					masterKeyPath,
					"/"
				}), "masterKeyPath");
			}
			return ADP.Argument(Res.GetString("TCE_InvalidCspPath", new object[]
			{
				masterKeyPath,
				"/"
			}), "masterKeyPath");
		}

		// Token: 0x06002059 RID: 8281 RVA: 0x000DD9EC File Offset: 0x000DCDEC
		internal static Exception InvalidCngPath(string masterKeyPath, bool isSystemOp)
		{
			if (isSystemOp)
			{
				return ADP.Argument(Res.GetString("TCE_InvalidCngPathSysErr", new object[]
				{
					masterKeyPath,
					"/"
				}), "masterKeyPath");
			}
			return ADP.Argument(Res.GetString("TCE_InvalidCngPath", new object[]
			{
				masterKeyPath,
				"/"
			}), "masterKeyPath");
		}

		// Token: 0x0600205A RID: 8282 RVA: 0x000DDA4C File Offset: 0x000DCE4C
		internal static Exception EmptyCspName(string masterKeyPath, bool isSystemOp)
		{
			if (isSystemOp)
			{
				return ADP.Argument(Res.GetString("TCE_EmptyCspNameSysErr", new object[]
				{
					masterKeyPath,
					"/"
				}), "masterKeyPath");
			}
			return ADP.Argument(Res.GetString("TCE_EmptyCspName", new object[]
			{
				masterKeyPath,
				"/"
			}), "masterKeyPath");
		}

		// Token: 0x0600205B RID: 8283 RVA: 0x000DDAAC File Offset: 0x000DCEAC
		internal static Exception EmptyCngName(string masterKeyPath, bool isSystemOp)
		{
			if (isSystemOp)
			{
				return ADP.Argument(Res.GetString("TCE_EmptyCngNameSysErr", new object[]
				{
					masterKeyPath,
					"/"
				}), "masterKeyPath");
			}
			return ADP.Argument(Res.GetString("TCE_EmptyCngName", new object[]
			{
				masterKeyPath,
				"/"
			}), "masterKeyPath");
		}

		// Token: 0x0600205C RID: 8284 RVA: 0x000DDB0C File Offset: 0x000DCF0C
		internal static Exception EmptyCspKeyId(string masterKeyPath, bool isSystemOp)
		{
			if (isSystemOp)
			{
				return ADP.Argument(Res.GetString("TCE_EmptyCspKeyIdSysErr", new object[]
				{
					masterKeyPath,
					"/"
				}), "masterKeyPath");
			}
			return ADP.Argument(Res.GetString("TCE_EmptyCspKeyId", new object[]
			{
				masterKeyPath,
				"/"
			}), "masterKeyPath");
		}

		// Token: 0x0600205D RID: 8285 RVA: 0x000DDB6C File Offset: 0x000DCF6C
		internal static Exception EmptyCngKeyId(string masterKeyPath, bool isSystemOp)
		{
			if (isSystemOp)
			{
				return ADP.Argument(Res.GetString("TCE_EmptyCngKeyIdSysErr", new object[]
				{
					masterKeyPath,
					"/"
				}), "masterKeyPath");
			}
			return ADP.Argument(Res.GetString("TCE_EmptyCngKeyId", new object[]
			{
				masterKeyPath,
				"/"
			}), "masterKeyPath");
		}

		// Token: 0x0600205E RID: 8286 RVA: 0x000DDBCC File Offset: 0x000DCFCC
		internal static Exception InvalidCspName(string cspName, string masterKeyPath, bool isSystemOp)
		{
			if (isSystemOp)
			{
				return ADP.Argument(Res.GetString("TCE_InvalidCspNameSysErr", new object[]
				{
					cspName,
					masterKeyPath
				}), "masterKeyPath");
			}
			return ADP.Argument(Res.GetString("TCE_InvalidCspName", new object[]
			{
				cspName,
				masterKeyPath
			}), "masterKeyPath");
		}

		// Token: 0x0600205F RID: 8287 RVA: 0x000DDC24 File Offset: 0x000DD024
		internal static Exception InvalidCspKeyIdentifier(string keyIdentifier, string masterKeyPath, bool isSystemOp)
		{
			if (isSystemOp)
			{
				return ADP.Argument(Res.GetString("TCE_InvalidCspKeyIdSysErr", new object[]
				{
					keyIdentifier,
					masterKeyPath
				}), "masterKeyPath");
			}
			return ADP.Argument(Res.GetString("TCE_InvalidCspKeyId", new object[]
			{
				keyIdentifier,
				masterKeyPath
			}), "masterKeyPath");
		}

		// Token: 0x06002060 RID: 8288 RVA: 0x000DDC7C File Offset: 0x000DD07C
		internal static Exception InvalidCngKey(string masterKeyPath, string cngProviderName, string keyIdentifier, bool isSystemOp)
		{
			if (isSystemOp)
			{
				return ADP.Argument(Res.GetString("TCE_InvalidCngKeySysErr", new object[]
				{
					masterKeyPath,
					cngProviderName,
					keyIdentifier
				}), "masterKeyPath");
			}
			return ADP.Argument(Res.GetString("TCE_InvalidCngKey", new object[]
			{
				masterKeyPath,
				cngProviderName,
				keyIdentifier
			}), "masterKeyPath");
		}

		// Token: 0x06002061 RID: 8289 RVA: 0x000DDCDC File Offset: 0x000DD0DC
		internal static Exception InvalidCertificateLocation(string certificateLocation, string certificatePath, string[] validLocations, bool isSystemOp)
		{
			if (isSystemOp)
			{
				return ADP.Argument(Res.GetString("TCE_InvalidCertificateLocationSysErr", new object[]
				{
					certificateLocation,
					certificatePath,
					validLocations[0],
					validLocations[1],
					"/"
				}), "masterKeyPath");
			}
			return ADP.Argument(Res.GetString("TCE_InvalidCertificateLocation", new object[]
			{
				certificateLocation,
				certificatePath,
				validLocations[0],
				validLocations[1],
				"/"
			}), "masterKeyPath");
		}

		// Token: 0x06002062 RID: 8290 RVA: 0x000DDD5C File Offset: 0x000DD15C
		internal static Exception InvalidCertificateStore(string certificateStore, string certificatePath, string validCertificateStore, bool isSystemOp)
		{
			if (isSystemOp)
			{
				return ADP.Argument(Res.GetString("TCE_InvalidCertificateStoreSysErr", new object[]
				{
					certificateStore,
					certificatePath,
					validCertificateStore
				}), "masterKeyPath");
			}
			return ADP.Argument(Res.GetString("TCE_InvalidCertificateStore", new object[]
			{
				certificateStore,
				certificatePath,
				validCertificateStore
			}), "masterKeyPath");
		}

		// Token: 0x06002063 RID: 8291 RVA: 0x000DDDBC File Offset: 0x000DD1BC
		internal static Exception EmptyCertificateThumbprint(string certificatePath, bool isSystemOp)
		{
			if (isSystemOp)
			{
				return ADP.Argument(Res.GetString("TCE_EmptyCertificateThumbprintSysErr", new object[]
				{
					certificatePath
				}), "masterKeyPath");
			}
			return ADP.Argument(Res.GetString("TCE_EmptyCertificateThumbprint", new object[]
			{
				certificatePath
			}), "masterKeyPath");
		}

		// Token: 0x06002064 RID: 8292 RVA: 0x000DDE0C File Offset: 0x000DD20C
		internal static Exception CertificateNotFound(string thumbprint, string certificateLocation, string certificateStore, bool isSystemOp)
		{
			if (isSystemOp)
			{
				return ADP.Argument(Res.GetString("TCE_CertificateNotFoundSysErr", new object[]
				{
					thumbprint,
					certificateLocation,
					certificateStore
				}), "masterKeyPath");
			}
			return ADP.Argument(Res.GetString("TCE_CertificateNotFound", new object[]
			{
				thumbprint,
				certificateLocation,
				certificateStore
			}), "masterKeyPath");
		}

		// Token: 0x06002065 RID: 8293 RVA: 0x000DDE6C File Offset: 0x000DD26C
		internal static Exception InvalidAlgorithmVersionInEncryptedCEK(byte actual, byte expected)
		{
			return ADP.Argument(Res.GetString("TCE_InvalidAlgorithmVersionInEncryptedCEK", new object[]
			{
				actual.ToString("X2"),
				expected.ToString("X2")
			}), "encryptedColumnEncryptionKey");
		}

		// Token: 0x06002066 RID: 8294 RVA: 0x000DDEB4 File Offset: 0x000DD2B4
		internal static Exception InvalidCiphertextLengthInEncryptedCEK(int actual, int expected, string certificateName)
		{
			return ADP.Argument(Res.GetString("TCE_InvalidCiphertextLengthInEncryptedCEK", new object[]
			{
				actual,
				expected,
				certificateName
			}), "encryptedColumnEncryptionKey");
		}

		// Token: 0x06002067 RID: 8295 RVA: 0x000DDEF4 File Offset: 0x000DD2F4
		internal static Exception InvalidCiphertextLengthInEncryptedCEKCsp(int actual, int expected, string masterKeyPath)
		{
			return ADP.Argument(Res.GetString("TCE_InvalidCiphertextLengthInEncryptedCEKCsp", new object[]
			{
				actual,
				expected,
				masterKeyPath
			}), "encryptedColumnEncryptionKey");
		}

		// Token: 0x06002068 RID: 8296 RVA: 0x000DDF34 File Offset: 0x000DD334
		internal static Exception InvalidCiphertextLengthInEncryptedCEKCng(int actual, int expected, string masterKeyPath)
		{
			return ADP.Argument(Res.GetString("TCE_InvalidCiphertextLengthInEncryptedCEKCng", new object[]
			{
				actual,
				expected,
				masterKeyPath
			}), "encryptedColumnEncryptionKey");
		}

		// Token: 0x06002069 RID: 8297 RVA: 0x000DDF74 File Offset: 0x000DD374
		internal static Exception InvalidSignatureInEncryptedCEK(int actual, int expected, string masterKeyPath)
		{
			return ADP.Argument(Res.GetString("TCE_InvalidSignatureInEncryptedCEK", new object[]
			{
				actual,
				expected,
				masterKeyPath
			}), "encryptedColumnEncryptionKey");
		}

		// Token: 0x0600206A RID: 8298 RVA: 0x000DDFB4 File Offset: 0x000DD3B4
		internal static Exception InvalidSignatureInEncryptedCEKCsp(int actual, int expected, string masterKeyPath)
		{
			return ADP.Argument(Res.GetString("TCE_InvalidSignatureInEncryptedCEKCsp", new object[]
			{
				actual,
				expected,
				masterKeyPath
			}), "encryptedColumnEncryptionKey");
		}

		// Token: 0x0600206B RID: 8299 RVA: 0x000DDFF4 File Offset: 0x000DD3F4
		internal static Exception InvalidSignatureInEncryptedCEKCng(int actual, int expected, string masterKeyPath)
		{
			return ADP.Argument(Res.GetString("TCE_InvalidSignatureInEncryptedCEKCng", new object[]
			{
				actual,
				expected,
				masterKeyPath
			}), "encryptedColumnEncryptionKey");
		}

		// Token: 0x0600206C RID: 8300 RVA: 0x000DE034 File Offset: 0x000DD434
		internal static Exception InvalidCertificateSignature(string certificatePath)
		{
			return ADP.Argument(Res.GetString("TCE_InvalidCertificateSignature", new object[]
			{
				certificatePath
			}), "encryptedColumnEncryptionKey");
		}

		// Token: 0x0600206D RID: 8301 RVA: 0x000DE060 File Offset: 0x000DD460
		internal static Exception InvalidSignature(string masterKeyPath)
		{
			return ADP.Argument(Res.GetString("TCE_InvalidSignature", new object[]
			{
				masterKeyPath
			}), "encryptedColumnEncryptionKey");
		}

		// Token: 0x0600206E RID: 8302 RVA: 0x000DE08C File Offset: 0x000DD48C
		internal static Exception CertificateWithNoPrivateKey(string keyPath, bool isSystemOp)
		{
			if (isSystemOp)
			{
				return ADP.Argument(Res.GetString("TCE_CertificateWithNoPrivateKeySysErr", new object[]
				{
					keyPath
				}), "masterKeyPath");
			}
			return ADP.Argument(Res.GetString("TCE_CertificateWithNoPrivateKey", new object[]
			{
				keyPath
			}), "masterKeyPath");
		}

		// Token: 0x0600206F RID: 8303 RVA: 0x000DE0DC File Offset: 0x000DD4DC
		internal static Exception NullColumnEncryptionKeySysErr()
		{
			return ADP.ArgumentNull("encryptionKey", Res.GetString("TCE_NullColumnEncryptionKeySysErr"));
		}

		// Token: 0x06002070 RID: 8304 RVA: 0x000DE100 File Offset: 0x000DD500
		internal static Exception InvalidKeySize(string algorithmName, int actualKeylength, int expectedLength)
		{
			return ADP.Argument(Res.GetString("TCE_InvalidKeySize", new object[]
			{
				algorithmName,
				actualKeylength,
				expectedLength
			}), "encryptionKey");
		}

		// Token: 0x06002071 RID: 8305 RVA: 0x000DE140 File Offset: 0x000DD540
		internal static Exception InvalidEncryptionType(string algorithmName, SqlClientEncryptionType encryptionType, params SqlClientEncryptionType[] validEncryptionTypes)
		{
			string name = "TCE_InvalidEncryptionType";
			object[] array = new object[3];
			array[0] = algorithmName;
			array[1] = encryptionType.ToString();
			array[2] = string.Join(", ", from validEncryptionType in validEncryptionTypes
			select "'" + validEncryptionType + "'");
			return ADP.Argument(Res.GetString(name, array), "encryptionType");
		}

		// Token: 0x06002072 RID: 8306 RVA: 0x000DE1B0 File Offset: 0x000DD5B0
		internal static Exception NullPlainText()
		{
			return ADP.ArgumentNull(Res.GetString("TCE_NullPlainText"));
		}

		// Token: 0x06002073 RID: 8307 RVA: 0x000DE1CC File Offset: 0x000DD5CC
		internal static Exception VeryLargeCiphertext(long cipherTextLength, long maxCipherTextSize, long plainTextLength)
		{
			return ADP.Argument(Res.GetString("TCE_VeryLargeCiphertext", new object[]
			{
				cipherTextLength,
				maxCipherTextSize,
				plainTextLength
			}));
		}

		// Token: 0x06002074 RID: 8308 RVA: 0x000DE20C File Offset: 0x000DD60C
		internal static Exception NullCipherText()
		{
			return ADP.ArgumentNull(Res.GetString("TCE_NullCipherText"));
		}

		// Token: 0x06002075 RID: 8309 RVA: 0x000DE228 File Offset: 0x000DD628
		internal static Exception InvalidCipherTextSize(int actualSize, int minimumSize)
		{
			return ADP.Argument(Res.GetString("TCE_InvalidCipherTextSize", new object[]
			{
				actualSize,
				minimumSize
			}), "cipherText");
		}

		// Token: 0x06002076 RID: 8310 RVA: 0x000DE264 File Offset: 0x000DD664
		internal static Exception InvalidAlgorithmVersion(byte actual, byte expected)
		{
			return ADP.Argument(Res.GetString("TCE_InvalidAlgorithmVersion", new object[]
			{
				actual.ToString("X2"),
				expected.ToString("X2")
			}), "cipherText");
		}

		// Token: 0x06002077 RID: 8311 RVA: 0x000DE2AC File Offset: 0x000DD6AC
		internal static Exception InvalidAuthenticationTag()
		{
			return ADP.Argument(Res.GetString("TCE_InvalidAuthenticationTag"), "cipherText");
		}

		// Token: 0x06002078 RID: 8312 RVA: 0x000DE2D0 File Offset: 0x000DD6D0
		internal static Exception NullColumnEncryptionAlgorithm(string supportedAlgorithms)
		{
			return ADP.ArgumentNull("encryptionAlgorithm", Res.GetString("TCE_NullColumnEncryptionAlgorithm", new object[]
			{
				supportedAlgorithms
			}));
		}

		// Token: 0x06002079 RID: 8313 RVA: 0x000DE2FC File Offset: 0x000DD6FC
		internal static Exception UnexpectedDescribeParamFormatParameterMetadata()
		{
			return ADP.Argument(Res.GetString("TCE_UnexpectedDescribeParamFormatParameterMetadata", new object[]
			{
				"sp_describe_parameter_encryption"
			}));
		}

		// Token: 0x0600207A RID: 8314 RVA: 0x000DE328 File Offset: 0x000DD728
		internal static Exception UnexpectedDescribeParamFormatAttestationInfo(string enclaveType)
		{
			return ADP.Argument(Res.GetString("TCE_UnexpectedDescribeParamFormatAttestationInfo", new object[]
			{
				"sp_describe_parameter_encryption",
				enclaveType
			}));
		}

		// Token: 0x0600207B RID: 8315 RVA: 0x000DE358 File Offset: 0x000DD758
		internal static Exception InvalidEncryptionKeyOrdinalEnclaveMetadata(int ordinal, int maxOrdinal)
		{
			return ADP.InvalidOperation(Res.GetString("TCE_InvalidEncryptionKeyOrdinalEnclaveMetadata", new object[]
			{
				ordinal,
				maxOrdinal
			}));
		}

		// Token: 0x0600207C RID: 8316 RVA: 0x000DE38C File Offset: 0x000DD78C
		internal static Exception InvalidEncryptionKeyOrdinalParameterMetadata(int ordinal, int maxOrdinal)
		{
			return ADP.InvalidOperation(Res.GetString("TCE_InvalidEncryptionKeyOrdinalParameterMetadata", new object[]
			{
				ordinal,
				maxOrdinal
			}));
		}

		// Token: 0x0600207D RID: 8317 RVA: 0x000DE3C0 File Offset: 0x000DD7C0
		public static Exception MultipleRowsReturnedForAttestationInfo()
		{
			return ADP.InvalidOperation(Res.GetString("TCE_MultipleRowsReturnedForAttestationInfo", new object[]
			{
				"sp_describe_parameter_encryption"
			}));
		}

		// Token: 0x0600207E RID: 8318 RVA: 0x000DE3EC File Offset: 0x000DD7EC
		internal static Exception ParamEncryptionMetadataMissing(string paramName, string procedureName)
		{
			return ADP.Argument(Res.GetString("TCE_ParamEncryptionMetaDataMissing", new object[]
			{
				"sp_describe_parameter_encryption",
				paramName,
				procedureName
			}));
		}

		// Token: 0x0600207F RID: 8319 RVA: 0x000DE420 File Offset: 0x000DD820
		internal static Exception ParamInvalidForceColumnEncryptionSetting(string paramName, string procedureName)
		{
			return ADP.InvalidOperation(Res.GetString("TCE_ParamInvalidForceColumnEncryptionSetting", new object[]
			{
				"ForceColumnEncryption(true)",
				paramName,
				procedureName,
				"SqlParameter"
			}));
		}

		// Token: 0x06002080 RID: 8320 RVA: 0x000DE45C File Offset: 0x000DD85C
		internal static Exception ParamUnExpectedEncryptionMetadata(string paramName, string procedureName)
		{
			return ADP.InvalidOperation(Res.GetString("TCE_ParamUnExpectedEncryptionMetadata", new object[]
			{
				paramName,
				procedureName,
				"ForceColumnEncryption(true)",
				"SqlParameter"
			}));
		}

		// Token: 0x06002081 RID: 8321 RVA: 0x000DE498 File Offset: 0x000DD898
		internal static Exception ProcEncryptionMetadataMissing(string procedureName)
		{
			return ADP.Argument(Res.GetString("TCE_ProcEncryptionMetaDataMissing", new object[]
			{
				"sp_describe_parameter_encryption",
				procedureName
			}));
		}

		// Token: 0x06002082 RID: 8322 RVA: 0x000DE4C8 File Offset: 0x000DD8C8
		internal static Exception InvalidKeyStoreProviderName(string providerName, List<string> systemProviders, List<string> customProviders)
		{
			string text = string.Join(", ", from provider in systemProviders
			select string.Format("'{0}'", provider));
			string text2 = string.Join(", ", from provider in customProviders
			select string.Format("'{0}'", provider));
			return ADP.Argument(Res.GetString("TCE_InvalidKeyStoreProviderName", new object[]
			{
				providerName,
				text,
				text2
			}));
		}

		// Token: 0x06002083 RID: 8323 RVA: 0x000DE558 File Offset: 0x000DD958
		internal static Exception UnableToVerifyColumnMasterKeySignature(Exception innerExeption)
		{
			return ADP.InvalidOperation(Res.GetString("TCE_UnableToVerifyColumnMasterKeySignature", new object[]
			{
				innerExeption.Message
			}), innerExeption);
		}

		// Token: 0x06002084 RID: 8324 RVA: 0x000DE584 File Offset: 0x000DD984
		internal static Exception ColumnMasterKeySignatureVerificationFailed(string cmkPath)
		{
			return ADP.InvalidOperation(Res.GetString("TCE_ColumnMasterKeySignatureVerificationFailed", new object[]
			{
				cmkPath
			}));
		}

		// Token: 0x06002085 RID: 8325 RVA: 0x000DE5AC File Offset: 0x000DD9AC
		internal static Exception ColumnMasterKeySignatureNotFound(string cmkPath)
		{
			return ADP.Argument(Res.GetString("TCE_ColumnMasterKeySignatureNotFound", new object[]
			{
				cmkPath
			}));
		}

		// Token: 0x06002086 RID: 8326 RVA: 0x000DE5D4 File Offset: 0x000DD9D4
		internal static Exception ExceptionWhenGeneratingEnclavePackage(Exception innerExeption)
		{
			return ADP.InvalidOperation(Res.GetString("TCE_ExceptionWhenGeneratingEnclavePackage", new object[]
			{
				innerExeption.Message
			}), innerExeption);
		}

		// Token: 0x06002087 RID: 8327 RVA: 0x000DE600 File Offset: 0x000DDA00
		internal static Exception FailedToEncryptRegisterRulesBytePackage(Exception innerExeption)
		{
			return ADP.InvalidOperation(Res.GetString("TCE_FailedToEncryptRegisterRulesBytePackage", new object[]
			{
				innerExeption.Message
			}), innerExeption);
		}

		// Token: 0x06002088 RID: 8328 RVA: 0x000DE62C File Offset: 0x000DDA2C
		internal static Exception InvalidKeyIdUnableToCastToUnsignedShort(int keyId, Exception innerException)
		{
			return ADP.Argument(Res.GetString("TCE_InvalidKeyIdUnableToCastToUnsignedShort", new object[]
			{
				keyId,
				innerException.Message
			}), innerException);
		}

		// Token: 0x06002089 RID: 8329 RVA: 0x000DE664 File Offset: 0x000DDA64
		internal static Exception InvalidDatabaseIdUnableToCastToUnsignedInt(int databaseId, Exception innerException)
		{
			return ADP.Argument(Res.GetString("TCE_InvalidDatabaseIdUnableToCastToUnsignedInt", new object[]
			{
				databaseId,
				innerException.Message
			}), innerException);
		}

		// Token: 0x0600208A RID: 8330 RVA: 0x000DE69C File Offset: 0x000DDA9C
		internal static Exception InvalidAttestationParameterUnableToConvertToUnsignedInt(string variableName, int intValue, string enclaveType, Exception innerException)
		{
			return ADP.Argument(Res.GetString("TCE_InvalidAttestationParameterUnableToConvertToUnsignedInt", new object[]
			{
				enclaveType,
				intValue,
				variableName,
				innerException.Message
			}), innerException);
		}

		// Token: 0x0600208B RID: 8331 RVA: 0x000DE6DC File Offset: 0x000DDADC
		internal static Exception OffsetOutOfBounds(string argument, string type, string method)
		{
			return ADP.Argument(Res.GetString("TCE_OffsetOutOfBounds", new object[]
			{
				type,
				method
			}));
		}

		// Token: 0x0600208C RID: 8332 RVA: 0x000DE708 File Offset: 0x000DDB08
		internal static Exception InsufficientBuffer(string argument, string type, string method)
		{
			return ADP.Argument(Res.GetString("TCE_InsufficientBuffer", new object[]
			{
				argument,
				type,
				method
			}));
		}

		// Token: 0x0600208D RID: 8333 RVA: 0x000DE738 File Offset: 0x000DDB38
		internal static Exception ColumnEncryptionKeysNotFound()
		{
			return ADP.Argument(Res.GetString("TCE_ColumnEncryptionKeysNotFound"));
		}

		// Token: 0x0600208E RID: 8334 RVA: 0x000DE754 File Offset: 0x000DDB54
		internal static Exception AttestationInfoNotReturnedFromSqlServer(string enclaveType, string enclaveAttestationUrl)
		{
			return ADP.Argument(Res.GetString("TCE_AttestationInfoNotReturnedFromSQLServer", new object[]
			{
				enclaveType,
				enclaveAttestationUrl
			}));
		}

		// Token: 0x0600208F RID: 8335 RVA: 0x000DE780 File Offset: 0x000DDB80
		internal static Exception NullArgumentInConstructorInternal(string argumentName, string objectUnderConstruction)
		{
			return ADP.ArgumentNull(argumentName, Res.GetString("TCE_NullArgumentInConstructorInternal", new object[]
			{
				argumentName,
				objectUnderConstruction
			}));
		}

		// Token: 0x06002090 RID: 8336 RVA: 0x000DE7AC File Offset: 0x000DDBAC
		internal static Exception EmptyArgumentInConstructorInternal(string argumentName, string objectUnderConstruction)
		{
			return ADP.Argument(Res.GetString("TCE_EmptyArgumentInConstructorInternal", new object[]
			{
				argumentName,
				objectUnderConstruction
			}));
		}

		// Token: 0x06002091 RID: 8337 RVA: 0x000DE7D8 File Offset: 0x000DDBD8
		internal static Exception NullArgumentInternal(string argumentName, string type, string method)
		{
			return ADP.ArgumentNull(argumentName, Res.GetString("TCE_NullArgumentInternal", new object[]
			{
				argumentName,
				type,
				method
			}));
		}

		// Token: 0x06002092 RID: 8338 RVA: 0x000DE808 File Offset: 0x000DDC08
		internal static Exception EmptyArgumentInternal(string argumentName, string type, string method)
		{
			return ADP.Argument(Res.GetString("TCE_EmptyArgumentInternal", new object[]
			{
				argumentName,
				type,
				method
			}));
		}

		// Token: 0x06002093 RID: 8339 RVA: 0x000DE838 File Offset: 0x000DDC38
		internal static Exception CannotGetSqlColumnEncryptionEnclaveProviderConfig(Exception innerException)
		{
			return ADP.InvalidOperation(Res.GetString("TCE_CannotGetSqlColumnEncryptionEnclaveProviderConfig", new object[]
			{
				innerException.Message
			}), innerException);
		}

		// Token: 0x06002094 RID: 8340 RVA: 0x000DE864 File Offset: 0x000DDC64
		internal static Exception CannotCreateSqlColumnEncryptionEnclaveProvider(string providerName, string type, Exception innerException)
		{
			return ADP.InvalidOperation(Res.GetString("TCE_CannotCreateSqlColumnEncryptionEnclaveProvider", new object[]
			{
				providerName,
				type,
				innerException.Message
			}), innerException);
		}

		// Token: 0x06002095 RID: 8341 RVA: 0x000DE898 File Offset: 0x000DDC98
		internal static Exception SqlColumnEncryptionEnclaveProviderNameCannotBeEmpty()
		{
			return ADP.InvalidOperation(Res.GetString("TCE_SqlColumnEncryptionEnclaveProviderNameCannotBeEmpty"));
		}

		// Token: 0x06002096 RID: 8342 RVA: 0x000DE8B4 File Offset: 0x000DDCB4
		internal static Exception NoAttestationUrlSpecifiedForEnclaveBasedQuerySpDescribe(string enclaveType)
		{
			return ADP.InvalidOperation(Res.GetString("TCE_NoAttestationUrlSpecifiedForEnclaveBasedQuerySpDescribe", new object[]
			{
				"sp_describe_parameter_encryption",
				enclaveType
			}));
		}

		// Token: 0x06002097 RID: 8343 RVA: 0x000DE8E4 File Offset: 0x000DDCE4
		internal static Exception NoAttestationUrlSpecifiedForEnclaveBasedQueryGeneratingEnclavePackage(string enclaveType)
		{
			return ADP.InvalidOperation(Res.GetString("TCE_NoAttestationUrlSpecifiedForEnclaveBasedQueryGeneratingEnclavePackage", new object[]
			{
				enclaveType
			}));
		}

		// Token: 0x06002098 RID: 8344 RVA: 0x000DE90C File Offset: 0x000DDD0C
		internal static Exception EnclaveTypeNullForEnclaveBasedQuery()
		{
			return ADP.InvalidOperation(Res.GetString("TCE_EnclaveTypeNullForEnclaveBasedQuery"));
		}

		// Token: 0x06002099 RID: 8345 RVA: 0x000DE928 File Offset: 0x000DDD28
		internal static Exception EnclaveProvidersNotConfiguredForEnclaveBasedQuery()
		{
			return ADP.InvalidOperation(Res.GetString("TCE_EnclaveProvidersNotConfiguredForEnclaveBasedQuery"));
		}

		// Token: 0x0600209A RID: 8346 RVA: 0x000DE944 File Offset: 0x000DDD44
		internal static Exception EnclaveProviderNotFound(string enclaveType)
		{
			return ADP.InvalidOperation(Res.GetString("TCE_EnclaveProviderNotFound", new object[]
			{
				enclaveType
			}));
		}

		// Token: 0x0600209B RID: 8347 RVA: 0x000DE96C File Offset: 0x000DDD6C
		internal static Exception NullEnclaveSessionReturnedFromProvider(string enclaveType, string attestationUrl)
		{
			return ADP.InvalidOperation(Res.GetString("TCE_NullEnclaveSessionReturnedFromProvider", new object[]
			{
				enclaveType,
				attestationUrl
			}));
		}

		// Token: 0x0600209C RID: 8348 RVA: 0x000DE998 File Offset: 0x000DDD98
		internal static Exception GetExceptionArray(string serverName, string errorMessage, Exception e)
		{
			SqlErrorCollection sqlErrorCollection = new SqlErrorCollection();
			Exception innerException = (e.InnerException != null) ? e.InnerException : e;
			sqlErrorCollection.Add(new SqlError(0, 0, 11, serverName, errorMessage, null, 0));
			if (e is SqlException)
			{
				SqlException ex = (SqlException)e;
				SqlErrorCollection errors = ex.Errors;
				for (int i = 0; i < ex.Errors.Count; i++)
				{
					sqlErrorCollection.Add(errors[i]);
				}
			}
			else
			{
				sqlErrorCollection.Add(new SqlError(0, 0, 11, serverName, e.Message, null, 0));
			}
			return SqlException.CreateException(sqlErrorCollection, "", null, innerException);
		}

		// Token: 0x0600209D RID: 8349 RVA: 0x000DEA34 File Offset: 0x000DDE34
		internal static Exception ParamEncryptionFailed(string paramName, string serverName, Exception e)
		{
			return SQL.GetExceptionArray(serverName, Res.GetString("TCE_ParamEncryptionFailed", new object[]
			{
				paramName
			}), e);
		}

		// Token: 0x0600209E RID: 8350 RVA: 0x000DEA5C File Offset: 0x000DDE5C
		internal static Exception ParamDecryptionFailed(string paramName, string serverName, Exception e)
		{
			return SQL.GetExceptionArray(serverName, Res.GetString("TCE_ParamDecryptionFailed", new object[]
			{
				paramName
			}), e);
		}

		// Token: 0x0600209F RID: 8351 RVA: 0x000DEA84 File Offset: 0x000DDE84
		internal static Exception ColumnDecryptionFailed(string columnName, string serverName, Exception e)
		{
			return SQL.GetExceptionArray(serverName, Res.GetString("TCE_ColumnDecryptionFailed", new object[]
			{
				columnName
			}), e);
		}

		// Token: 0x060020A0 RID: 8352 RVA: 0x000DEAAC File Offset: 0x000DDEAC
		internal static Exception UnknownColumnEncryptionAlgorithm(string algorithmName, string supportedAlgorithms)
		{
			return ADP.Argument(Res.GetString("TCE_UnknownColumnEncryptionAlgorithm", new object[]
			{
				algorithmName,
				supportedAlgorithms
			}));
		}

		// Token: 0x060020A1 RID: 8353 RVA: 0x000DEAD8 File Offset: 0x000DDED8
		internal static Exception UnknownColumnEncryptionAlgorithmId(int algoId, string supportAlgorithmIds)
		{
			return ADP.Argument(Res.GetString("TCE_UnknownColumnEncryptionAlgorithmId", new object[]
			{
				algoId,
				supportAlgorithmIds
			}), "cipherAlgorithmId");
		}

		// Token: 0x060020A2 RID: 8354 RVA: 0x000DEB0C File Offset: 0x000DDF0C
		internal static Exception UnsupportedNormalizationVersion(byte version)
		{
			return ADP.Argument(Res.GetString("TCE_UnsupportedNormalizationVersion", new object[]
			{
				version,
				"'1'",
				"SQL Server"
			}));
		}

		// Token: 0x060020A3 RID: 8355 RVA: 0x000DEB48 File Offset: 0x000DDF48
		internal static Exception UnrecognizedKeyStoreProviderName(string providerName, List<string> systemProviders, List<string> customProviders)
		{
			string text = string.Join(", ", from provider in systemProviders
			select "'" + provider + "'");
			string text2 = string.Join(", ", from provider in customProviders
			select "'" + provider + "'");
			return ADP.Argument(Res.GetString("TCE_UnrecognizedKeyStoreProviderName", new object[]
			{
				providerName,
				text,
				text2
			}));
		}

		// Token: 0x060020A4 RID: 8356 RVA: 0x000DEBD8 File Offset: 0x000DDFD8
		internal static Exception InvalidDataTypeForEncryptedParameter(string parameterName, int actualDataType, int expectedDataType)
		{
			return ADP.Argument(Res.GetString("TCE_NullProviderValue", new object[]
			{
				parameterName,
				actualDataType,
				expectedDataType
			}));
		}

		// Token: 0x060020A5 RID: 8357 RVA: 0x000DEC10 File Offset: 0x000DE010
		internal static Exception KeyDecryptionFailed(string providerName, string keyHex, Exception e)
		{
			if (providerName.Equals("MSSQL_CERTIFICATE_STORE"))
			{
				return SQL.GetExceptionArray(null, Res.GetString("TCE_KeyDecryptionFailedCertStore", new object[]
				{
					providerName,
					keyHex
				}), e);
			}
			return SQL.GetExceptionArray(null, Res.GetString("TCE_KeyDecryptionFailed", new object[]
			{
				providerName,
				keyHex
			}), e);
		}

		// Token: 0x060020A6 RID: 8358 RVA: 0x000DEC6C File Offset: 0x000DE06C
		internal static Exception UntrustedKeyPath(string keyPath, string serverName)
		{
			return ADP.Argument(Res.GetString("TCE_UntrustedKeyPath", new object[]
			{
				keyPath,
				serverName
			}));
		}

		// Token: 0x060020A7 RID: 8359 RVA: 0x000DEC98 File Offset: 0x000DE098
		internal static Exception UnsupportedDatatypeEncryption(string dataType)
		{
			return ADP.Argument(Res.GetString("TCE_UnsupportedDatatype", new object[]
			{
				dataType
			}));
		}

		// Token: 0x060020A8 RID: 8360 RVA: 0x000DECC0 File Offset: 0x000DE0C0
		internal static Exception ThrowDecryptionFailed(string keyStr, string valStr, Exception e)
		{
			return SQL.GetExceptionArray(null, Res.GetString("TCE_DecryptionFailed", new object[]
			{
				keyStr,
				valStr
			}), e);
		}

		// Token: 0x060020A9 RID: 8361 RVA: 0x000DECEC File Offset: 0x000DE0EC
		internal static Exception NullEnclaveSessionDuringQueryExecution(string enclaveType, string enclaveAttestationUrl)
		{
			return ADP.Argument(Res.GetString("TCE_NullEnclaveSessionDuringQueryExecution", new object[]
			{
				enclaveType,
				enclaveAttestationUrl
			}));
		}

		// Token: 0x060020AA RID: 8362 RVA: 0x000DED18 File Offset: 0x000DE118
		internal static Exception NullEnclavePackageForEnclaveBasedQuery(string enclaveType, string enclaveAttestationUrl)
		{
			return ADP.Argument(Res.GetString("TCE_NullEnclavePackageForEnclaveBasedQuery", new object[]
			{
				enclaveType,
				enclaveAttestationUrl
			}));
		}

		// Token: 0x060020AB RID: 8363 RVA: 0x000DED44 File Offset: 0x000DE144
		internal static Exception TceNotSupported()
		{
			return ADP.InvalidOperation(Res.GetString("TCE_NotSupportedByServer", new object[]
			{
				"SQL Server"
			}));
		}

		// Token: 0x060020AC RID: 8364 RVA: 0x000DED70 File Offset: 0x000DE170
		internal static Exception EnclaveComputationsNotSupported()
		{
			return ADP.InvalidOperation(Res.GetString("TCE_EnclaveComputationsNotSupported"));
		}

		// Token: 0x060020AD RID: 8365 RVA: 0x000DED8C File Offset: 0x000DE18C
		internal static Exception EnclaveTypeNotReturned()
		{
			return ADP.InvalidOperation(Res.GetString("TCE_EnclaveTypeNotReturned"));
		}

		// Token: 0x060020AE RID: 8366 RVA: 0x000DEDA8 File Offset: 0x000DE1A8
		internal static Exception CanOnlyCallOnce()
		{
			return ADP.InvalidOperation(Res.GetString("TCE_CanOnlyCallOnce"));
		}

		// Token: 0x060020AF RID: 8367 RVA: 0x000DEDC4 File Offset: 0x000DE1C4
		internal static Exception NullCustomKeyStoreProviderDictionary()
		{
			return ADP.ArgumentNull("clientKeyStoreProviders", Res.GetString("TCE_NullCustomKeyStoreProviderDictionary"));
		}

		// Token: 0x060020B0 RID: 8368 RVA: 0x000DEDE8 File Offset: 0x000DE1E8
		internal static Exception InvalidCustomKeyStoreProviderName(string providerName, string prefix)
		{
			return ADP.Argument(Res.GetString("TCE_InvalidCustomKeyStoreProviderName", new object[]
			{
				providerName,
				prefix
			}), "clientKeyStoreProviders");
		}

		// Token: 0x060020B1 RID: 8369 RVA: 0x000DEE18 File Offset: 0x000DE218
		internal static Exception NullProviderValue(string providerName)
		{
			return ADP.ArgumentNull("clientKeyStoreProviders", Res.GetString("TCE_NullProviderValue", new object[]
			{
				providerName
			}));
		}

		// Token: 0x060020B2 RID: 8370 RVA: 0x000DEE44 File Offset: 0x000DE244
		internal static Exception EmptyProviderName()
		{
			return ADP.ArgumentNull("clientKeyStoreProviders", Res.GetString("TCE_EmptyProviderName"));
		}

		// Token: 0x060020B3 RID: 8371 RVA: 0x000DEE68 File Offset: 0x000DE268
		internal static Exception ConnectionDoomed()
		{
			return ADP.InvalidOperation(Res.GetString("SQL_ConnectionDoomed"));
		}

		// Token: 0x060020B4 RID: 8372 RVA: 0x000DEE84 File Offset: 0x000DE284
		internal static Exception OpenResultCountExceeded()
		{
			return ADP.InvalidOperation(Res.GetString("SQL_OpenResultCountExceeded"));
		}

		// Token: 0x060020B5 RID: 8373 RVA: 0x000DEEA0 File Offset: 0x000DE2A0
		internal static Exception GlobalTransactionsNotEnabled()
		{
			return ADP.InvalidOperation(Res.GetString("GT_Disabled"));
		}

		// Token: 0x060020B6 RID: 8374 RVA: 0x000DEEBC File Offset: 0x000DE2BC
		internal static Exception UnsupportedSysTxForGlobalTransactions()
		{
			return ADP.InvalidOperation(Res.GetString("GT_UnsupportedSysTxVersion"));
		}

		// Token: 0x060020B7 RID: 8375 RVA: 0x000DEED8 File Offset: 0x000DE2D8
		internal static Exception MultiSubnetFailoverWithFailoverPartner(bool serverProvidedFailoverPartner, SqlInternalConnectionTds internalConnection)
		{
			string @string = Res.GetString("SQLMSF_FailoverPartnerNotSupported");
			if (serverProvidedFailoverPartner)
			{
				SqlException ex = SqlException.CreateException(new SqlErrorCollection
				{
					new SqlError(0, 0, 20, null, @string, "", 0)
				}, null, internalConnection, null);
				ex._doNotReconnect = true;
				return ex;
			}
			return ADP.Argument(@string);
		}

		// Token: 0x060020B8 RID: 8376 RVA: 0x000DEF2C File Offset: 0x000DE32C
		internal static Exception MultiSubnetFailoverWithMoreThan64IPs()
		{
			string snierrorMessage = SQL.GetSNIErrorMessage(47);
			return ADP.InvalidOperation(snierrorMessage);
		}

		// Token: 0x060020B9 RID: 8377 RVA: 0x000DEF48 File Offset: 0x000DE348
		internal static Exception MultiSubnetFailoverWithInstanceSpecified()
		{
			string snierrorMessage = SQL.GetSNIErrorMessage(48);
			return ADP.Argument(snierrorMessage);
		}

		// Token: 0x060020BA RID: 8378 RVA: 0x000DEF64 File Offset: 0x000DE364
		internal static Exception MultiSubnetFailoverWithNonTcpProtocol()
		{
			string snierrorMessage = SQL.GetSNIErrorMessage(49);
			return ADP.Argument(snierrorMessage);
		}

		// Token: 0x060020BB RID: 8379 RVA: 0x000DEF80 File Offset: 0x000DE380
		internal static Exception ROR_FailoverNotSupportedConnString()
		{
			return ADP.Argument(Res.GetString("SQLROR_FailoverNotSupported"));
		}

		// Token: 0x060020BC RID: 8380 RVA: 0x000DEF9C File Offset: 0x000DE39C
		internal static Exception ROR_FailoverNotSupportedServer(SqlInternalConnectionTds internalConnection)
		{
			SqlException ex = SqlException.CreateException(new SqlErrorCollection
			{
				new SqlError(0, 0, 20, null, Res.GetString("SQLROR_FailoverNotSupported"), "", 0)
			}, null, internalConnection, null);
			ex._doNotReconnect = true;
			return ex;
		}

		// Token: 0x060020BD RID: 8381 RVA: 0x000DEFE4 File Offset: 0x000DE3E4
		internal static Exception ROR_RecursiveRoutingNotSupported(SqlInternalConnectionTds internalConnection)
		{
			SqlException ex = SqlException.CreateException(new SqlErrorCollection
			{
				new SqlError(0, 0, 20, null, Res.GetString("SQLROR_RecursiveRoutingNotSupported"), "", 0)
			}, null, internalConnection, null);
			ex._doNotReconnect = true;
			return ex;
		}

		// Token: 0x060020BE RID: 8382 RVA: 0x000DF02C File Offset: 0x000DE42C
		internal static Exception ROR_UnexpectedRoutingInfo(SqlInternalConnectionTds internalConnection)
		{
			SqlException ex = SqlException.CreateException(new SqlErrorCollection
			{
				new SqlError(0, 0, 20, null, Res.GetString("SQLROR_UnexpectedRoutingInfo"), "", 0)
			}, null, internalConnection, null);
			ex._doNotReconnect = true;
			return ex;
		}

		// Token: 0x060020BF RID: 8383 RVA: 0x000DF074 File Offset: 0x000DE474
		internal static Exception ROR_InvalidRoutingInfo(SqlInternalConnectionTds internalConnection)
		{
			SqlException ex = SqlException.CreateException(new SqlErrorCollection
			{
				new SqlError(0, 0, 20, null, Res.GetString("SQLROR_InvalidRoutingInfo"), "", 0)
			}, null, internalConnection, null);
			ex._doNotReconnect = true;
			return ex;
		}

		// Token: 0x060020C0 RID: 8384 RVA: 0x000DF0BC File Offset: 0x000DE4BC
		internal static Exception ROR_TimeoutAfterRoutingInfo(SqlInternalConnectionTds internalConnection)
		{
			SqlException ex = SqlException.CreateException(new SqlErrorCollection
			{
				new SqlError(0, 0, 20, null, Res.GetString("SQLROR_TimeoutAfterRoutingInfo"), "", 0)
			}, null, internalConnection, null);
			ex._doNotReconnect = true;
			return ex;
		}

		// Token: 0x060020C1 RID: 8385 RVA: 0x000DF104 File Offset: 0x000DE504
		internal static SqlException CR_ReconnectTimeout()
		{
			return SqlException.CreateException(new SqlErrorCollection
			{
				new SqlError(-2, 0, 11, null, SQLMessage.Timeout(), "", 0, 258U)
			}, "");
		}

		// Token: 0x060020C2 RID: 8386 RVA: 0x000DF148 File Offset: 0x000DE548
		internal static SqlException CR_ReconnectionCancelled()
		{
			return SqlException.CreateException(new SqlErrorCollection
			{
				new SqlError(0, 0, 11, null, SQLMessage.OperationCancelled(), "", 0)
			}, "");
		}

		// Token: 0x060020C3 RID: 8387 RVA: 0x000DF184 File Offset: 0x000DE584
		internal static Exception CR_NextAttemptWillExceedQueryTimeout(SqlException innerException, Guid connectionId)
		{
			return SqlException.CreateException(new SqlErrorCollection
			{
				new SqlError(0, 0, 11, null, Res.GetString("SQLCR_NextAttemptWillExceedQueryTimeout"), "", 0)
			}, "", connectionId, innerException);
		}

		// Token: 0x060020C4 RID: 8388 RVA: 0x000DF1C8 File Offset: 0x000DE5C8
		internal static Exception CR_EncryptionChanged(SqlInternalConnectionTds internalConnection)
		{
			return SqlException.CreateException(new SqlErrorCollection
			{
				new SqlError(0, 0, 20, null, Res.GetString("SQLCR_EncryptionChanged"), "", 0)
			}, "", internalConnection, null);
		}

		// Token: 0x060020C5 RID: 8389 RVA: 0x000DF20C File Offset: 0x000DE60C
		internal static SqlException CR_AllAttemptsFailed(SqlException innerException, Guid connectionId)
		{
			return SqlException.CreateException(new SqlErrorCollection
			{
				new SqlError(0, 0, 11, null, Res.GetString("SQLCR_AllAttemptsFailed"), "", 0)
			}, "", connectionId, innerException);
		}

		// Token: 0x060020C6 RID: 8390 RVA: 0x000DF250 File Offset: 0x000DE650
		internal static SqlException CR_NoCRAckAtReconnection(SqlInternalConnectionTds internalConnection)
		{
			return SqlException.CreateException(new SqlErrorCollection
			{
				new SqlError(0, 0, 20, null, Res.GetString("SQLCR_NoCRAckAtReconnection"), "", 0)
			}, "", internalConnection, null);
		}

		// Token: 0x060020C7 RID: 8391 RVA: 0x000DF294 File Offset: 0x000DE694
		internal static SqlException CR_TDSVersionNotPreserved(SqlInternalConnectionTds internalConnection)
		{
			return SqlException.CreateException(new SqlErrorCollection
			{
				new SqlError(0, 0, 20, null, Res.GetString("SQLCR_TDSVestionNotPreserved"), "", 0)
			}, "", internalConnection, null);
		}

		// Token: 0x060020C8 RID: 8392 RVA: 0x000DF2D8 File Offset: 0x000DE6D8
		internal static SqlException CR_UnrecoverableServer(Guid connectionId)
		{
			return SqlException.CreateException(new SqlErrorCollection
			{
				new SqlError(0, 0, 20, null, Res.GetString("SQLCR_UnrecoverableServer"), "", 0)
			}, "", connectionId, null);
		}

		// Token: 0x060020C9 RID: 8393 RVA: 0x000DF31C File Offset: 0x000DE71C
		internal static SqlException CR_UnrecoverableClient(Guid connectionId)
		{
			return SqlException.CreateException(new SqlErrorCollection
			{
				new SqlError(0, 0, 20, null, Res.GetString("SQLCR_UnrecoverableClient"), "", 0)
			}, "", connectionId, null);
		}

		// Token: 0x060020CA RID: 8394 RVA: 0x000DF360 File Offset: 0x000DE760
		internal static Exception BatchedUpdatesNotAvailableOnContextConnection()
		{
			return ADP.InvalidOperation(Res.GetString("SQL_BatchedUpdatesNotAvailableOnContextConnection"));
		}

		// Token: 0x060020CB RID: 8395 RVA: 0x000DF37C File Offset: 0x000DE77C
		internal static Exception ContextAllowsLimitedKeywords()
		{
			return ADP.InvalidOperation(Res.GetString("SQL_ContextAllowsLimitedKeywords"));
		}

		// Token: 0x060020CC RID: 8396 RVA: 0x000DF398 File Offset: 0x000DE798
		internal static Exception ContextAllowsOnlyTypeSystem2005()
		{
			return ADP.InvalidOperation(Res.GetString("SQL_ContextAllowsOnlyTypeSystem2005"));
		}

		// Token: 0x060020CD RID: 8397 RVA: 0x000DF3B4 File Offset: 0x000DE7B4
		internal static Exception ContextConnectionIsInUse()
		{
			return ADP.InvalidOperation(Res.GetString("SQL_ContextConnectionIsInUse"));
		}

		// Token: 0x060020CE RID: 8398 RVA: 0x000DF3D0 File Offset: 0x000DE7D0
		internal static Exception ContextUnavailableOutOfProc()
		{
			return ADP.InvalidOperation(Res.GetString("SQL_ContextUnavailableOutOfProc"));
		}

		// Token: 0x060020CF RID: 8399 RVA: 0x000DF3EC File Offset: 0x000DE7EC
		internal static Exception ContextUnavailableWhileInProc()
		{
			return ADP.InvalidOperation(Res.GetString("SQL_ContextUnavailableWhileInProc"));
		}

		// Token: 0x060020D0 RID: 8400 RVA: 0x000DF408 File Offset: 0x000DE808
		internal static Exception NestedTransactionScopesNotSupported()
		{
			return ADP.InvalidOperation(Res.GetString("SQL_NestedTransactionScopesNotSupported"));
		}

		// Token: 0x060020D1 RID: 8401 RVA: 0x000DF424 File Offset: 0x000DE824
		internal static Exception NotAvailableOnContextConnection()
		{
			return ADP.InvalidOperation(Res.GetString("SQL_NotAvailableOnContextConnection"));
		}

		// Token: 0x060020D2 RID: 8402 RVA: 0x000DF440 File Offset: 0x000DE840
		internal static Exception NotificationsNotAvailableOnContextConnection()
		{
			return ADP.InvalidOperation(Res.GetString("SQL_NotificationsNotAvailableOnContextConnection"));
		}

		// Token: 0x060020D3 RID: 8403 RVA: 0x000DF45C File Offset: 0x000DE85C
		internal static Exception UnexpectedSmiEvent(SmiEventSink_Default.UnexpectedEventType eventType)
		{
			return ADP.InvalidOperation(Res.GetString("SQL_UnexpectedSmiEvent", new object[]
			{
				(int)eventType
			}));
		}

		// Token: 0x060020D4 RID: 8404 RVA: 0x000DF488 File Offset: 0x000DE888
		internal static Exception UserInstanceNotAvailableInProc()
		{
			return ADP.InvalidOperation(Res.GetString("SQL_UserInstanceNotAvailableInProc"));
		}

		// Token: 0x060020D5 RID: 8405 RVA: 0x000DF4A4 File Offset: 0x000DE8A4
		internal static Exception ArgumentLengthMismatch(string arg1, string arg2)
		{
			return ADP.Argument(Res.GetString("SQL_ArgumentLengthMismatch", new object[]
			{
				arg1,
				arg2
			}));
		}

		// Token: 0x060020D6 RID: 8406 RVA: 0x000DF4D0 File Offset: 0x000DE8D0
		internal static Exception InvalidSqlDbTypeOneAllowedType(SqlDbType invalidType, string method, SqlDbType allowedType)
		{
			return ADP.Argument(Res.GetString("SQL_InvalidSqlDbTypeWithOneAllowedType", new object[]
			{
				invalidType,
				method,
				allowedType
			}));
		}

		// Token: 0x060020D7 RID: 8407 RVA: 0x000DF508 File Offset: 0x000DE908
		internal static Exception SqlPipeErrorRequiresSendEnd()
		{
			return ADP.InvalidOperation(Res.GetString("SQL_PipeErrorRequiresSendEnd"));
		}

		// Token: 0x060020D8 RID: 8408 RVA: 0x000DF524 File Offset: 0x000DE924
		internal static Exception TooManyValues(string arg)
		{
			return ADP.Argument(Res.GetString("SQL_TooManyValues"), arg);
		}

		// Token: 0x060020D9 RID: 8409 RVA: 0x000DF544 File Offset: 0x000DE944
		internal static Exception StreamWriteNotSupported()
		{
			return ADP.NotSupported(Res.GetString("SQL_StreamWriteNotSupported"));
		}

		// Token: 0x060020DA RID: 8410 RVA: 0x000DF560 File Offset: 0x000DE960
		internal static Exception StreamReadNotSupported()
		{
			return ADP.NotSupported(Res.GetString("SQL_StreamReadNotSupported"));
		}

		// Token: 0x060020DB RID: 8411 RVA: 0x000DF57C File Offset: 0x000DE97C
		internal static Exception StreamSeekNotSupported()
		{
			return ADP.NotSupported(Res.GetString("SQL_StreamSeekNotSupported"));
		}

		// Token: 0x060020DC RID: 8412 RVA: 0x000DF598 File Offset: 0x000DE998
		internal static SqlNullValueException SqlNullValue()
		{
			SqlNullValueException ex = new SqlNullValueException();
			ADP.TraceExceptionAsReturnValue(ex);
			return ex;
		}

		// Token: 0x060020DD RID: 8413 RVA: 0x000DF5B4 File Offset: 0x000DE9B4
		internal static Exception ParameterSizeRestrictionFailure(int index)
		{
			return ADP.InvalidOperation(Res.GetString("OleDb_CommandParameterError", new object[]
			{
				index.ToString(CultureInfo.InvariantCulture),
				"SqlParameter.Size"
			}));
		}

		// Token: 0x060020DE RID: 8414 RVA: 0x000DF5F0 File Offset: 0x000DE9F0
		internal static Exception SubclassMustOverride()
		{
			return ADP.InvalidOperation(Res.GetString("SqlMisc_SubclassMustOverride"));
		}

		// Token: 0x060020DF RID: 8415 RVA: 0x000DF60C File Offset: 0x000DEA0C
		internal static string GetSNIErrorMessage(int sniError)
		{
			string name = string.Format(null, "SNI_ERROR_{0}", new object[]
			{
				sniError
			});
			return Res.GetString(name);
		}

		// Token: 0x040011F1 RID: 4593
		internal static readonly byte[] AttentionHeader = new byte[]
		{
			6,
			1,
			0,
			8,
			0,
			0,
			0,
			0
		};

		// Token: 0x040011F2 RID: 4594
		internal const string WriteToServer = "WriteToServer";

		// Token: 0x040011F3 RID: 4595
		internal const int SqlDependencyTimeoutDefault = 0;

		// Token: 0x040011F4 RID: 4596
		internal const int SqlDependencyServerTimeout = 432000;

		// Token: 0x040011F5 RID: 4597
		internal const string SqlNotificationServiceDefault = "SqlQueryNotificationService";

		// Token: 0x040011F6 RID: 4598
		internal const string SqlNotificationStoredProcedureDefault = "SqlQueryNotificationStoredProcedure";

		// Token: 0x040011F7 RID: 4599
		internal const string Transaction = "Transaction";

		// Token: 0x040011F8 RID: 4600
		internal const string Connection = "Connection";
	}
}
