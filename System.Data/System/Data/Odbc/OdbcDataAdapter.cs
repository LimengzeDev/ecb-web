using System;
using System.ComponentModel;
using System.Data.Common;

namespace System.Data.Odbc
{
	// Token: 0x02000297 RID: 663
	[Designer("Microsoft.VSDesigner.Data.VS.OdbcDataAdapterDesigner, Microsoft.VSDesigner, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[ToolboxItem("Microsoft.VSDesigner.Data.VS.OdbcDataAdapterToolboxItem, Microsoft.VSDesigner, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[DefaultEvent("RowUpdated")]
	public sealed class OdbcDataAdapter : DbDataAdapter, IDbDataAdapter, IDataAdapter, ICloneable
	{
		// Token: 0x06002859 RID: 10329 RVA: 0x0010E73C File Offset: 0x0010DB3C
		public OdbcDataAdapter()
		{
			GC.SuppressFinalize(this);
		}

		// Token: 0x0600285A RID: 10330 RVA: 0x0010E758 File Offset: 0x0010DB58
		public OdbcDataAdapter(OdbcCommand selectCommand) : this()
		{
			this.SelectCommand = selectCommand;
		}

		// Token: 0x0600285B RID: 10331 RVA: 0x0010E774 File Offset: 0x0010DB74
		public OdbcDataAdapter(string selectCommandText, OdbcConnection selectConnection) : this()
		{
			this.SelectCommand = new OdbcCommand(selectCommandText, selectConnection);
		}

		// Token: 0x0600285C RID: 10332 RVA: 0x0010E794 File Offset: 0x0010DB94
		public OdbcDataAdapter(string selectCommandText, string selectConnectionString) : this()
		{
			OdbcConnection connection = new OdbcConnection(selectConnectionString);
			this.SelectCommand = new OdbcCommand(selectCommandText, connection);
		}

		// Token: 0x0600285D RID: 10333 RVA: 0x0010E7BC File Offset: 0x0010DBBC
		private OdbcDataAdapter(OdbcDataAdapter from) : base(from)
		{
			GC.SuppressFinalize(this);
		}

		// Token: 0x1700068C RID: 1676
		// (get) Token: 0x0600285E RID: 10334 RVA: 0x0010E7D8 File Offset: 0x0010DBD8
		// (set) Token: 0x0600285F RID: 10335 RVA: 0x0010E7EC File Offset: 0x0010DBEC
		[Editor("Microsoft.VSDesigner.Data.Design.DBCommandEditor, Microsoft.VSDesigner, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", "System.Drawing.Design.UITypeEditor, System.Drawing, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
		[DefaultValue(null)]
		[ResCategory("DataCategory_Update")]
		[ResDescription("DbDataAdapter_DeleteCommand")]
		public new OdbcCommand DeleteCommand
		{
			get
			{
				return this._deleteCommand;
			}
			set
			{
				this._deleteCommand = value;
			}
		}

		// Token: 0x1700068D RID: 1677
		// (get) Token: 0x06002860 RID: 10336 RVA: 0x0010E800 File Offset: 0x0010DC00
		// (set) Token: 0x06002861 RID: 10337 RVA: 0x0010E814 File Offset: 0x0010DC14
		IDbCommand IDbDataAdapter.DeleteCommand
		{
			get
			{
				return this._deleteCommand;
			}
			set
			{
				this._deleteCommand = (OdbcCommand)value;
			}
		}

		// Token: 0x1700068E RID: 1678
		// (get) Token: 0x06002862 RID: 10338 RVA: 0x0010E830 File Offset: 0x0010DC30
		// (set) Token: 0x06002863 RID: 10339 RVA: 0x0010E844 File Offset: 0x0010DC44
		[ResCategory("DataCategory_Update")]
		[Editor("Microsoft.VSDesigner.Data.Design.DBCommandEditor, Microsoft.VSDesigner, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", "System.Drawing.Design.UITypeEditor, System.Drawing, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
		[ResDescription("DbDataAdapter_InsertCommand")]
		[DefaultValue(null)]
		public new OdbcCommand InsertCommand
		{
			get
			{
				return this._insertCommand;
			}
			set
			{
				this._insertCommand = value;
			}
		}

		// Token: 0x1700068F RID: 1679
		// (get) Token: 0x06002864 RID: 10340 RVA: 0x0010E858 File Offset: 0x0010DC58
		// (set) Token: 0x06002865 RID: 10341 RVA: 0x0010E86C File Offset: 0x0010DC6C
		IDbCommand IDbDataAdapter.InsertCommand
		{
			get
			{
				return this._insertCommand;
			}
			set
			{
				this._insertCommand = (OdbcCommand)value;
			}
		}

		// Token: 0x17000690 RID: 1680
		// (get) Token: 0x06002866 RID: 10342 RVA: 0x0010E888 File Offset: 0x0010DC88
		// (set) Token: 0x06002867 RID: 10343 RVA: 0x0010E89C File Offset: 0x0010DC9C
		[DefaultValue(null)]
		[ResCategory("DataCategory_Fill")]
		[ResDescription("DbDataAdapter_SelectCommand")]
		[Editor("Microsoft.VSDesigner.Data.Design.DBCommandEditor, Microsoft.VSDesigner, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", "System.Drawing.Design.UITypeEditor, System.Drawing, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
		public new OdbcCommand SelectCommand
		{
			get
			{
				return this._selectCommand;
			}
			set
			{
				this._selectCommand = value;
			}
		}

		// Token: 0x17000691 RID: 1681
		// (get) Token: 0x06002868 RID: 10344 RVA: 0x0010E8B0 File Offset: 0x0010DCB0
		// (set) Token: 0x06002869 RID: 10345 RVA: 0x0010E8C4 File Offset: 0x0010DCC4
		IDbCommand IDbDataAdapter.SelectCommand
		{
			get
			{
				return this._selectCommand;
			}
			set
			{
				this._selectCommand = (OdbcCommand)value;
			}
		}

		// Token: 0x17000692 RID: 1682
		// (get) Token: 0x0600286A RID: 10346 RVA: 0x0010E8E0 File Offset: 0x0010DCE0
		// (set) Token: 0x0600286B RID: 10347 RVA: 0x0010E8F4 File Offset: 0x0010DCF4
		[ResDescription("DbDataAdapter_UpdateCommand")]
		[ResCategory("DataCategory_Update")]
		[Editor("Microsoft.VSDesigner.Data.Design.DBCommandEditor, Microsoft.VSDesigner, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", "System.Drawing.Design.UITypeEditor, System.Drawing, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
		[DefaultValue(null)]
		public new OdbcCommand UpdateCommand
		{
			get
			{
				return this._updateCommand;
			}
			set
			{
				this._updateCommand = value;
			}
		}

		// Token: 0x17000693 RID: 1683
		// (get) Token: 0x0600286C RID: 10348 RVA: 0x0010E908 File Offset: 0x0010DD08
		// (set) Token: 0x0600286D RID: 10349 RVA: 0x0010E91C File Offset: 0x0010DD1C
		IDbCommand IDbDataAdapter.UpdateCommand
		{
			get
			{
				return this._updateCommand;
			}
			set
			{
				this._updateCommand = (OdbcCommand)value;
			}
		}

		// Token: 0x1400002A RID: 42
		// (add) Token: 0x0600286E RID: 10350 RVA: 0x0010E938 File Offset: 0x0010DD38
		// (remove) Token: 0x0600286F RID: 10351 RVA: 0x0010E958 File Offset: 0x0010DD58
		[ResCategory("DataCategory_Update")]
		[ResDescription("DbDataAdapter_RowUpdated")]
		public event OdbcRowUpdatedEventHandler RowUpdated
		{
			add
			{
				base.Events.AddHandler(OdbcDataAdapter.EventRowUpdated, value);
			}
			remove
			{
				base.Events.RemoveHandler(OdbcDataAdapter.EventRowUpdated, value);
			}
		}

		// Token: 0x1400002B RID: 43
		// (add) Token: 0x06002870 RID: 10352 RVA: 0x0010E978 File Offset: 0x0010DD78
		// (remove) Token: 0x06002871 RID: 10353 RVA: 0x0010E9DC File Offset: 0x0010DDDC
		[ResCategory("DataCategory_Update")]
		[ResDescription("DbDataAdapter_RowUpdating")]
		public event OdbcRowUpdatingEventHandler RowUpdating
		{
			add
			{
				OdbcRowUpdatingEventHandler odbcRowUpdatingEventHandler = (OdbcRowUpdatingEventHandler)base.Events[OdbcDataAdapter.EventRowUpdating];
				if (odbcRowUpdatingEventHandler != null && value.Target is OdbcCommandBuilder)
				{
					OdbcRowUpdatingEventHandler odbcRowUpdatingEventHandler2 = (OdbcRowUpdatingEventHandler)ADP.FindBuilder(odbcRowUpdatingEventHandler);
					if (odbcRowUpdatingEventHandler2 != null)
					{
						base.Events.RemoveHandler(OdbcDataAdapter.EventRowUpdating, odbcRowUpdatingEventHandler2);
					}
				}
				base.Events.AddHandler(OdbcDataAdapter.EventRowUpdating, value);
			}
			remove
			{
				base.Events.RemoveHandler(OdbcDataAdapter.EventRowUpdating, value);
			}
		}

		// Token: 0x06002872 RID: 10354 RVA: 0x0010E9FC File Offset: 0x0010DDFC
		object ICloneable.Clone()
		{
			return new OdbcDataAdapter(this);
		}

		// Token: 0x06002873 RID: 10355 RVA: 0x0010EA10 File Offset: 0x0010DE10
		protected override RowUpdatedEventArgs CreateRowUpdatedEvent(DataRow dataRow, IDbCommand command, StatementType statementType, DataTableMapping tableMapping)
		{
			return new OdbcRowUpdatedEventArgs(dataRow, command, statementType, tableMapping);
		}

		// Token: 0x06002874 RID: 10356 RVA: 0x0010EA28 File Offset: 0x0010DE28
		protected override RowUpdatingEventArgs CreateRowUpdatingEvent(DataRow dataRow, IDbCommand command, StatementType statementType, DataTableMapping tableMapping)
		{
			return new OdbcRowUpdatingEventArgs(dataRow, command, statementType, tableMapping);
		}

		// Token: 0x06002875 RID: 10357 RVA: 0x0010EA40 File Offset: 0x0010DE40
		protected override void OnRowUpdated(RowUpdatedEventArgs value)
		{
			OdbcRowUpdatedEventHandler odbcRowUpdatedEventHandler = (OdbcRowUpdatedEventHandler)base.Events[OdbcDataAdapter.EventRowUpdated];
			if (odbcRowUpdatedEventHandler != null && value is OdbcRowUpdatedEventArgs)
			{
				odbcRowUpdatedEventHandler(this, (OdbcRowUpdatedEventArgs)value);
			}
			base.OnRowUpdated(value);
		}

		// Token: 0x06002876 RID: 10358 RVA: 0x0010EA84 File Offset: 0x0010DE84
		protected override void OnRowUpdating(RowUpdatingEventArgs value)
		{
			OdbcRowUpdatingEventHandler odbcRowUpdatingEventHandler = (OdbcRowUpdatingEventHandler)base.Events[OdbcDataAdapter.EventRowUpdating];
			if (odbcRowUpdatingEventHandler != null && value is OdbcRowUpdatingEventArgs)
			{
				odbcRowUpdatingEventHandler(this, (OdbcRowUpdatingEventArgs)value);
			}
			base.OnRowUpdating(value);
		}

		// Token: 0x04001A7C RID: 6780
		private static readonly object EventRowUpdated = new object();

		// Token: 0x04001A7D RID: 6781
		private static readonly object EventRowUpdating = new object();

		// Token: 0x04001A7E RID: 6782
		private OdbcCommand _deleteCommand;

		// Token: 0x04001A7F RID: 6783
		private OdbcCommand _insertCommand;

		// Token: 0x04001A80 RID: 6784
		private OdbcCommand _selectCommand;

		// Token: 0x04001A81 RID: 6785
		private OdbcCommand _updateCommand;
	}
}
