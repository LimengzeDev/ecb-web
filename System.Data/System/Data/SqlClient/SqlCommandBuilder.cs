using System;
using System.ComponentModel;
using System.Data.Common;
using System.Data.Sql;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Threading;

namespace System.Data.SqlClient
{
	// Token: 0x020001B3 RID: 435
	public sealed class SqlCommandBuilder : DbCommandBuilder
	{
		// Token: 0x06001A0B RID: 6667 RVA: 0x000BAECC File Offset: 0x000BA2CC
		public SqlCommandBuilder()
		{
			GC.SuppressFinalize(this);
			base.QuotePrefix = "[";
			base.QuoteSuffix = "]";
		}

		// Token: 0x06001A0C RID: 6668 RVA: 0x000BAEFC File Offset: 0x000BA2FC
		public SqlCommandBuilder(SqlDataAdapter adapter) : this()
		{
			this.DataAdapter = adapter;
		}

		// Token: 0x170003AD RID: 941
		// (get) Token: 0x06001A0D RID: 6669 RVA: 0x000BAF18 File Offset: 0x000BA318
		// (set) Token: 0x06001A0E RID: 6670 RVA: 0x000BAF28 File Offset: 0x000BA328
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public override CatalogLocation CatalogLocation
		{
			get
			{
				return CatalogLocation.Start;
			}
			set
			{
				if (CatalogLocation.Start != value)
				{
					throw ADP.SingleValuedProperty("CatalogLocation", "Start");
				}
			}
		}

		// Token: 0x170003AE RID: 942
		// (get) Token: 0x06001A0F RID: 6671 RVA: 0x000BAF4C File Offset: 0x000BA34C
		// (set) Token: 0x06001A10 RID: 6672 RVA: 0x000BAF60 File Offset: 0x000BA360
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override string CatalogSeparator
		{
			get
			{
				return ".";
			}
			set
			{
				if ("." != value)
				{
					throw ADP.SingleValuedProperty("CatalogSeparator", ".");
				}
			}
		}

		// Token: 0x170003AF RID: 943
		// (get) Token: 0x06001A11 RID: 6673 RVA: 0x000BAF8C File Offset: 0x000BA38C
		// (set) Token: 0x06001A12 RID: 6674 RVA: 0x000BAFA4 File Offset: 0x000BA3A4
		[ResCategory("DataCategory_Update")]
		[ResDescription("SqlCommandBuilder_DataAdapter")]
		[DefaultValue(null)]
		public new SqlDataAdapter DataAdapter
		{
			get
			{
				return (SqlDataAdapter)base.DataAdapter;
			}
			set
			{
				base.DataAdapter = value;
			}
		}

		// Token: 0x170003B0 RID: 944
		// (get) Token: 0x06001A13 RID: 6675 RVA: 0x000BAFB8 File Offset: 0x000BA3B8
		// (set) Token: 0x06001A14 RID: 6676 RVA: 0x000BAFCC File Offset: 0x000BA3CC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override string QuotePrefix
		{
			get
			{
				return base.QuotePrefix;
			}
			set
			{
				if ("[" != value && "\"" != value)
				{
					throw ADP.DoubleValuedProperty("QuotePrefix", "[", "\"");
				}
				base.QuotePrefix = value;
			}
		}

		// Token: 0x170003B1 RID: 945
		// (get) Token: 0x06001A15 RID: 6677 RVA: 0x000BB010 File Offset: 0x000BA410
		// (set) Token: 0x06001A16 RID: 6678 RVA: 0x000BB024 File Offset: 0x000BA424
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Browsable(false)]
		public override string QuoteSuffix
		{
			get
			{
				return base.QuoteSuffix;
			}
			set
			{
				if ("]" != value && "\"" != value)
				{
					throw ADP.DoubleValuedProperty("QuoteSuffix", "]", "\"");
				}
				base.QuoteSuffix = value;
			}
		}

		// Token: 0x170003B2 RID: 946
		// (get) Token: 0x06001A17 RID: 6679 RVA: 0x000BB068 File Offset: 0x000BA468
		// (set) Token: 0x06001A18 RID: 6680 RVA: 0x000BB07C File Offset: 0x000BA47C
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public override string SchemaSeparator
		{
			get
			{
				return ".";
			}
			set
			{
				if ("." != value)
				{
					throw ADP.SingleValuedProperty("SchemaSeparator", ".");
				}
			}
		}

		// Token: 0x06001A19 RID: 6681 RVA: 0x000BB0A8 File Offset: 0x000BA4A8
		private void SqlRowUpdatingHandler(object sender, SqlRowUpdatingEventArgs ruevent)
		{
			base.RowUpdatingHandler(ruevent);
		}

		// Token: 0x06001A1A RID: 6682 RVA: 0x000BB0BC File Offset: 0x000BA4BC
		public new SqlCommand GetInsertCommand()
		{
			return (SqlCommand)base.GetInsertCommand();
		}

		// Token: 0x06001A1B RID: 6683 RVA: 0x000BB0D4 File Offset: 0x000BA4D4
		public new SqlCommand GetInsertCommand(bool useColumnsForParameterNames)
		{
			return (SqlCommand)base.GetInsertCommand(useColumnsForParameterNames);
		}

		// Token: 0x06001A1C RID: 6684 RVA: 0x000BB0F0 File Offset: 0x000BA4F0
		public new SqlCommand GetUpdateCommand()
		{
			return (SqlCommand)base.GetUpdateCommand();
		}

		// Token: 0x06001A1D RID: 6685 RVA: 0x000BB108 File Offset: 0x000BA508
		public new SqlCommand GetUpdateCommand(bool useColumnsForParameterNames)
		{
			return (SqlCommand)base.GetUpdateCommand(useColumnsForParameterNames);
		}

		// Token: 0x06001A1E RID: 6686 RVA: 0x000BB124 File Offset: 0x000BA524
		public new SqlCommand GetDeleteCommand()
		{
			return (SqlCommand)base.GetDeleteCommand();
		}

		// Token: 0x06001A1F RID: 6687 RVA: 0x000BB13C File Offset: 0x000BA53C
		public new SqlCommand GetDeleteCommand(bool useColumnsForParameterNames)
		{
			return (SqlCommand)base.GetDeleteCommand(useColumnsForParameterNames);
		}

		// Token: 0x06001A20 RID: 6688 RVA: 0x000BB158 File Offset: 0x000BA558
		protected override void ApplyParameterInfo(DbParameter parameter, DataRow datarow, StatementType statementType, bool whereClause)
		{
			SqlParameter sqlParameter = (SqlParameter)parameter;
			object obj = datarow[SchemaTableColumn.ProviderType];
			sqlParameter.SqlDbType = (SqlDbType)obj;
			sqlParameter.Offset = 0;
			if (sqlParameter.SqlDbType == SqlDbType.Udt && !sqlParameter.SourceColumnNullMapping)
			{
				sqlParameter.UdtTypeName = (datarow["DataTypeName"] as string);
			}
			else
			{
				sqlParameter.UdtTypeName = string.Empty;
			}
			object obj2 = datarow[SchemaTableColumn.NumericPrecision];
			if (DBNull.Value != obj2)
			{
				byte b = (byte)((short)obj2);
				sqlParameter.PrecisionInternal = ((byte.MaxValue != b) ? b : 0);
			}
			obj2 = datarow[SchemaTableColumn.NumericScale];
			if (DBNull.Value != obj2)
			{
				byte b2 = (byte)((short)obj2);
				sqlParameter.ScaleInternal = ((byte.MaxValue != b2) ? b2 : 0);
			}
		}

		// Token: 0x06001A21 RID: 6689 RVA: 0x000BB220 File Offset: 0x000BA620
		protected override string GetParameterName(int parameterOrdinal)
		{
			return "@p" + parameterOrdinal.ToString(CultureInfo.InvariantCulture);
		}

		// Token: 0x06001A22 RID: 6690 RVA: 0x000BB244 File Offset: 0x000BA644
		protected override string GetParameterName(string parameterName)
		{
			return "@" + parameterName;
		}

		// Token: 0x06001A23 RID: 6691 RVA: 0x000BB25C File Offset: 0x000BA65C
		protected override string GetParameterPlaceholder(int parameterOrdinal)
		{
			return "@p" + parameterOrdinal.ToString(CultureInfo.InvariantCulture);
		}

		// Token: 0x06001A24 RID: 6692 RVA: 0x000BB280 File Offset: 0x000BA680
		private void ConsistentQuoteDelimiters(string quotePrefix, string quoteSuffix)
		{
			if (("\"" == quotePrefix && "\"" != quoteSuffix) || ("[" == quotePrefix && "]" != quoteSuffix))
			{
				throw ADP.InvalidPrefixSuffix();
			}
		}

		// Token: 0x06001A25 RID: 6693 RVA: 0x000BB2C8 File Offset: 0x000BA6C8
		public static void DeriveParameters(SqlCommand command)
		{
			SqlConnection.ExecutePermission.Demand();
			if (command == null)
			{
				throw ADP.ArgumentNull("command");
			}
			TdsParser target = null;
			RuntimeHelpers.PrepareConstrainedRegions();
			try
			{
				target = SqlInternalConnection.GetBestEffortCleanupTarget(command.Connection);
				command.DeriveParameters();
			}
			catch (OutOfMemoryException e)
			{
				if (command != null && command.Connection != null)
				{
					command.Connection.Abort(e);
				}
				throw;
			}
			catch (StackOverflowException e2)
			{
				if (command != null && command.Connection != null)
				{
					command.Connection.Abort(e2);
				}
				throw;
			}
			catch (ThreadAbortException e3)
			{
				if (command != null && command.Connection != null)
				{
					command.Connection.Abort(e3);
				}
				SqlInternalConnection.BestEffortCleanup(target);
				throw;
			}
		}

		// Token: 0x06001A26 RID: 6694 RVA: 0x000BB3B0 File Offset: 0x000BA7B0
		protected override DataTable GetSchemaTable(DbCommand srcCommand)
		{
			SqlCommand sqlCommand = srcCommand as SqlCommand;
			SqlNotificationRequest notification = sqlCommand.Notification;
			bool notificationAutoEnlist = sqlCommand.NotificationAutoEnlist;
			sqlCommand.Notification = null;
			sqlCommand.NotificationAutoEnlist = false;
			DataTable schemaTable;
			try
			{
				using (SqlDataReader sqlDataReader = sqlCommand.ExecuteReader(CommandBehavior.SchemaOnly | CommandBehavior.KeyInfo))
				{
					schemaTable = sqlDataReader.GetSchemaTable();
				}
			}
			finally
			{
				sqlCommand.Notification = notification;
				sqlCommand.NotificationAutoEnlist = notificationAutoEnlist;
			}
			return schemaTable;
		}

		// Token: 0x06001A27 RID: 6695 RVA: 0x000BB444 File Offset: 0x000BA844
		protected override DbCommand InitializeCommand(DbCommand command)
		{
			SqlCommand sqlCommand = (SqlCommand)base.InitializeCommand(command);
			sqlCommand.NotificationAutoEnlist = false;
			return sqlCommand;
		}

		// Token: 0x06001A28 RID: 6696 RVA: 0x000BB468 File Offset: 0x000BA868
		public override string QuoteIdentifier(string unquotedIdentifier)
		{
			ADP.CheckArgumentNull(unquotedIdentifier, "unquotedIdentifier");
			string quoteSuffix = this.QuoteSuffix;
			string quotePrefix = this.QuotePrefix;
			this.ConsistentQuoteDelimiters(quotePrefix, quoteSuffix);
			return ADP.BuildQuotedString(quotePrefix, quoteSuffix, unquotedIdentifier);
		}

		// Token: 0x06001A29 RID: 6697 RVA: 0x000BB4A0 File Offset: 0x000BA8A0
		protected override void SetRowUpdatingHandler(DbDataAdapter adapter)
		{
			if (adapter == base.DataAdapter)
			{
				((SqlDataAdapter)adapter).RowUpdating -= this.SqlRowUpdatingHandler;
				return;
			}
			((SqlDataAdapter)adapter).RowUpdating += this.SqlRowUpdatingHandler;
		}

		// Token: 0x06001A2A RID: 6698 RVA: 0x000BB4E8 File Offset: 0x000BA8E8
		public override string UnquoteIdentifier(string quotedIdentifier)
		{
			ADP.CheckArgumentNull(quotedIdentifier, "quotedIdentifier");
			string quoteSuffix = this.QuoteSuffix;
			string quotePrefix = this.QuotePrefix;
			this.ConsistentQuoteDelimiters(quotePrefix, quoteSuffix);
			string result;
			ADP.RemoveStringQuotes(quotePrefix, quoteSuffix, quotedIdentifier, out result);
			return result;
		}
	}
}
