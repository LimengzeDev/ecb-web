using System;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using System.Globalization;
using System.Text;
using MySql.Data.Types;

namespace MySql.Data.MySqlClient
{
	// Token: 0x02000045 RID: 69
	[ToolboxItem(false)]
	[DesignerCategory("Code")]
	public sealed class MySqlCommandBuilder : DbCommandBuilder
	{
		// Token: 0x060003BE RID: 958 RVA: 0x00018958 File Offset: 0x00017958
		public MySqlCommandBuilder()
		{
			this.QuotePrefix = (this.QuoteSuffix = "`");
			this.ReturnGeneratedIdentifiers = true;
		}

		// Token: 0x060003BF RID: 959 RVA: 0x00018986 File Offset: 0x00017986
		public MySqlCommandBuilder(MySqlDataAdapter adapter) : this()
		{
			this.DataAdapter = adapter;
		}

		// Token: 0x17000131 RID: 305
		// (get) Token: 0x060003C0 RID: 960 RVA: 0x00018995 File Offset: 0x00017995
		// (set) Token: 0x060003C1 RID: 961 RVA: 0x000189A2 File Offset: 0x000179A2
		public new MySqlDataAdapter DataAdapter
		{
			get
			{
				return (MySqlDataAdapter)base.DataAdapter;
			}
			set
			{
				base.DataAdapter = value;
			}
		}

		// Token: 0x17000132 RID: 306
		// (get) Token: 0x060003C2 RID: 962 RVA: 0x000189AB File Offset: 0x000179AB
		private char ParameterMarker
		{
			get
			{
				return this.DataAdapter.SelectCommand.Connection.ParameterMarker;
			}
		}

		// Token: 0x17000133 RID: 307
		// (get) Token: 0x060003C3 RID: 963 RVA: 0x000189C2 File Offset: 0x000179C2
		// (set) Token: 0x060003C4 RID: 964 RVA: 0x000189CA File Offset: 0x000179CA
		public bool ReturnGeneratedIdentifiers
		{
			get
			{
				return this.returnGeneratedIds;
			}
			set
			{
				this.returnGeneratedIds = value;
			}
		}

		// Token: 0x060003C5 RID: 965 RVA: 0x000189D4 File Offset: 0x000179D4
		public static void DeriveParameters(MySqlCommand command)
		{
			if (!command.Connection.driver.Version.isAtLeast(5, 0, 0))
			{
				throw new MySqlException("DeriveParameters is not supported on MySQL versions prior to 5.0");
			}
			string text = command.CommandText;
			if (text.IndexOf(".") == -1)
			{
				text = command.Connection.Database + "." + text;
			}
			DataSet procedure = command.Connection.ProcedureCache.GetProcedure(command.Connection, text);
			DataTable dataTable = procedure.Tables["Procedure Parameters"];
			DataTable dataTable2 = procedure.Tables["Procedures"];
			command.Parameters.Clear();
			foreach (object obj in dataTable.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				MySqlParameter mySqlParameter = new MySqlParameter();
				mySqlParameter.ParameterName = dataRow["PARAMETER_NAME"].ToString();
				mySqlParameter.Direction = MySqlCommandBuilder.GetDirection(dataRow["PARAMETER_MODE"].ToString(), dataRow["IS_RESULT"].ToString());
				bool unsigned = dataRow["FLAGS"].ToString().IndexOf("UNSIGNED") != -1;
				bool realAsFloat = dataTable2.Rows[0]["SQL_MODE"].ToString().IndexOf("REAL_AS_FLOAT") != -1;
				mySqlParameter.MySqlDbType = MetaData.NameToType(dataRow["DATA_TYPE"].ToString(), unsigned, realAsFloat, command.Connection);
				if (!dataRow["CHARACTER_MAXIMUM_LENGTH"].Equals(DBNull.Value))
				{
					mySqlParameter.Size = (int)dataRow["CHARACTER_MAXIMUM_LENGTH"];
				}
				if (!dataRow["NUMERIC_PRECISION"].Equals(DBNull.Value))
				{
					mySqlParameter.Precision = (byte)dataRow["NUMERIC_PRECISION"];
				}
				if (!dataRow["NUMERIC_SCALE"].Equals(DBNull.Value))
				{
					mySqlParameter.Scale = (byte)((int)dataRow["NUMERIC_SCALE"]);
				}
				command.Parameters.Add(mySqlParameter);
			}
		}

		// Token: 0x060003C6 RID: 966 RVA: 0x00018C40 File Offset: 0x00017C40
		private static ParameterDirection GetDirection(string direction, string is_result)
		{
			if (is_result == "YES")
			{
				return ParameterDirection.ReturnValue;
			}
			if (direction == "IN")
			{
				return ParameterDirection.Input;
			}
			if (direction == "OUT")
			{
				return ParameterDirection.Output;
			}
			return ParameterDirection.InputOutput;
		}

		// Token: 0x060003C7 RID: 967 RVA: 0x00018C70 File Offset: 0x00017C70
		public new MySqlCommand GetDeleteCommand()
		{
			return (MySqlCommand)base.GetDeleteCommand();
		}

		// Token: 0x060003C8 RID: 968 RVA: 0x00018C7D File Offset: 0x00017C7D
		public new MySqlCommand GetUpdateCommand()
		{
			return (MySqlCommand)base.GetUpdateCommand();
		}

		// Token: 0x060003C9 RID: 969 RVA: 0x00018C8A File Offset: 0x00017C8A
		public new MySqlCommand GetInsertCommand()
		{
			return (MySqlCommand)base.GetInsertCommand(false);
		}

		// Token: 0x060003CA RID: 970 RVA: 0x00018C98 File Offset: 0x00017C98
		public override void RefreshSchema()
		{
			base.RefreshSchema();
			this.finalSelect = null;
		}

		// Token: 0x060003CB RID: 971 RVA: 0x00018CA8 File Offset: 0x00017CA8
		protected override string GetParameterName(string parameterName)
		{
			StringBuilder stringBuilder = new StringBuilder(parameterName);
			stringBuilder.Replace(" ", "");
			stringBuilder.Replace("/", "_per_");
			stringBuilder.Replace("-", "_");
			stringBuilder.Replace(")", "_cb_");
			stringBuilder.Replace("(", "_ob_");
			stringBuilder.Replace("%", "_pct_");
			stringBuilder.Replace("<", "_lt_");
			stringBuilder.Replace(">", "_gt_");
			stringBuilder.Replace(".", "_pt_");
			return string.Format("{0}{1}", this.ParameterMarker, stringBuilder.ToString());
		}

		// Token: 0x060003CC RID: 972 RVA: 0x00018D70 File Offset: 0x00017D70
		protected override DbCommand InitializeCommand(DbCommand command)
		{
			return base.InitializeCommand(command);
		}

		// Token: 0x060003CD RID: 973 RVA: 0x00018D79 File Offset: 0x00017D79
		protected override void ApplyParameterInfo(DbParameter parameter, DataRow row, StatementType statementType, bool whereClause)
		{
			((MySqlParameter)parameter).MySqlDbType = (MySqlDbType)row["ProviderType"];
		}

		// Token: 0x060003CE RID: 974 RVA: 0x00018D96 File Offset: 0x00017D96
		protected override string GetParameterName(int parameterOrdinal)
		{
			return string.Format("{0}p{1}", this.ParameterMarker, parameterOrdinal.ToString(CultureInfo.InvariantCulture));
		}

		// Token: 0x060003CF RID: 975 RVA: 0x00018DB9 File Offset: 0x00017DB9
		protected override string GetParameterPlaceholder(int parameterOrdinal)
		{
			return string.Format("{0}p{1}", this.ParameterMarker, parameterOrdinal.ToString(CultureInfo.InvariantCulture));
		}

		// Token: 0x060003D0 RID: 976 RVA: 0x00018DDC File Offset: 0x00017DDC
		protected override void SetRowUpdatingHandler(DbDataAdapter adapter)
		{
			if (adapter != base.DataAdapter)
			{
				((MySqlDataAdapter)adapter).RowUpdating += this.RowUpdating;
				return;
			}
			((MySqlDataAdapter)adapter).RowUpdating -= this.RowUpdating;
		}

		// Token: 0x060003D1 RID: 977 RVA: 0x00018E18 File Offset: 0x00017E18
		private void RowUpdating(object sender, MySqlRowUpdatingEventArgs args)
		{
			base.RowUpdatingHandler(args);
			if (args.StatementType != StatementType.Insert)
			{
				return;
			}
			if (this.ReturnGeneratedIdentifiers)
			{
				if (args.Command.UpdatedRowSource != UpdateRowSource.None)
				{
					throw new InvalidOperationException(Resources.MixingUpdatedRowSource);
				}
				args.Command.UpdatedRowSource = UpdateRowSource.FirstReturnedRecord;
				if (this.finalSelect == null)
				{
					this.CreateFinalSelect();
				}
			}
			if (this.finalSelect != null && this.finalSelect.Length > 0)
			{
				MySqlCommand command = args.Command;
				command.CommandText += this.finalSelect;
			}
		}

		// Token: 0x060003D2 RID: 978 RVA: 0x00018EA4 File Offset: 0x00017EA4
		private void CreateFinalSelect()
		{
			StringBuilder stringBuilder = new StringBuilder();
			DataTable schemaTable = this.GetSchemaTable(this.DataAdapter.SelectCommand);
			foreach (object obj in schemaTable.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				if ((bool)dataRow["IsAutoIncrement"])
				{
					stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "; SELECT last_insert_id() AS `{0}`", new object[]
					{
						dataRow["ColumnName"]
					});
					break;
				}
			}
			this.finalSelect = stringBuilder.ToString();
		}

		// Token: 0x040002DE RID: 734
		private string finalSelect;

		// Token: 0x040002DF RID: 735
		private bool returnGeneratedIds;
	}
}
