using System;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using System.Drawing;

namespace MySql.Data.MySqlClient
{
	// Token: 0x0200005A RID: 90
	[ToolboxBitmap(typeof(MySqlDataAdapter), "MySqlClient.resources.dataadapter.bmp")]
	[Designer("MySql.Data.MySqlClient.Design.MySqlDataAdapterDesigner,MySqlClient.Design")]
	[DesignerCategory("Code")]
	public sealed class MySqlDataAdapter : DbDataAdapter, IDbDataAdapter, IDataAdapter, ICloneable
	{
		// Token: 0x14000002 RID: 2
		// (add) Token: 0x060004F1 RID: 1265 RVA: 0x0001EEFC File Offset: 0x0001DEFC
		// (remove) Token: 0x060004F2 RID: 1266 RVA: 0x0001EF15 File Offset: 0x0001DF15
		public event MySqlRowUpdatingEventHandler RowUpdating;

		// Token: 0x14000003 RID: 3
		// (add) Token: 0x060004F3 RID: 1267 RVA: 0x0001EF2E File Offset: 0x0001DF2E
		// (remove) Token: 0x060004F4 RID: 1268 RVA: 0x0001EF47 File Offset: 0x0001DF47
		public event MySqlRowUpdatedEventHandler RowUpdated;

		// Token: 0x060004F5 RID: 1269 RVA: 0x0001EF60 File Offset: 0x0001DF60
		public MySqlDataAdapter()
		{
			this.loadingDefaults = true;
		}

		// Token: 0x060004F6 RID: 1270 RVA: 0x0001EF6F File Offset: 0x0001DF6F
		public MySqlDataAdapter(MySqlCommand selectCommand) : this()
		{
			this.SelectCommand = selectCommand;
		}

		// Token: 0x060004F7 RID: 1271 RVA: 0x0001EF7E File Offset: 0x0001DF7E
		public MySqlDataAdapter(string selectCommandText, MySqlConnection connection) : this()
		{
			this.SelectCommand = new MySqlCommand(selectCommandText, connection);
		}

		// Token: 0x060004F8 RID: 1272 RVA: 0x0001EF93 File Offset: 0x0001DF93
		public MySqlDataAdapter(string selectCommandText, string selectConnString) : this()
		{
			this.SelectCommand = new MySqlCommand(selectCommandText, new MySqlConnection(selectConnString));
		}

		// Token: 0x17000178 RID: 376
		// (get) Token: 0x060004F9 RID: 1273 RVA: 0x0001EFAD File Offset: 0x0001DFAD
		// (set) Token: 0x060004FA RID: 1274 RVA: 0x0001EFBA File Offset: 0x0001DFBA
		[Description("Used during Update for deleted rows in Dataset.")]
		public new MySqlCommand DeleteCommand
		{
			get
			{
				return (MySqlCommand)base.DeleteCommand;
			}
			set
			{
				base.DeleteCommand = value;
			}
		}

		// Token: 0x17000179 RID: 377
		// (get) Token: 0x060004FB RID: 1275 RVA: 0x0001EFC3 File Offset: 0x0001DFC3
		// (set) Token: 0x060004FC RID: 1276 RVA: 0x0001EFD0 File Offset: 0x0001DFD0
		[Description("Used during Update for new rows in Dataset.")]
		public new MySqlCommand InsertCommand
		{
			get
			{
				return (MySqlCommand)base.InsertCommand;
			}
			set
			{
				base.InsertCommand = value;
			}
		}

		// Token: 0x1700017A RID: 378
		// (get) Token: 0x060004FD RID: 1277 RVA: 0x0001EFD9 File Offset: 0x0001DFD9
		// (set) Token: 0x060004FE RID: 1278 RVA: 0x0001EFE6 File Offset: 0x0001DFE6
		[Description("Used during Fill/FillSchema")]
		[Category("Fill")]
		public new MySqlCommand SelectCommand
		{
			get
			{
				return (MySqlCommand)base.SelectCommand;
			}
			set
			{
				base.SelectCommand = value;
			}
		}

		// Token: 0x1700017B RID: 379
		// (get) Token: 0x060004FF RID: 1279 RVA: 0x0001EFEF File Offset: 0x0001DFEF
		// (set) Token: 0x06000500 RID: 1280 RVA: 0x0001EFFC File Offset: 0x0001DFFC
		[Description("Used during Update for modified rows in Dataset.")]
		public new MySqlCommand UpdateCommand
		{
			get
			{
				return (MySqlCommand)base.UpdateCommand;
			}
			set
			{
				base.UpdateCommand = value;
			}
		}

		// Token: 0x1700017C RID: 380
		// (get) Token: 0x06000501 RID: 1281 RVA: 0x0001F005 File Offset: 0x0001E005
		// (set) Token: 0x06000502 RID: 1282 RVA: 0x0001F00D File Offset: 0x0001E00D
		internal bool LoadDefaults
		{
			get
			{
				return this.loadingDefaults;
			}
			set
			{
				this.loadingDefaults = value;
			}
		}

		// Token: 0x06000503 RID: 1283 RVA: 0x0001F016 File Offset: 0x0001E016
		protected override RowUpdatedEventArgs CreateRowUpdatedEvent(DataRow dataRow, IDbCommand command, StatementType statementType, DataTableMapping tableMapping)
		{
			return new MySqlRowUpdatedEventArgs(dataRow, command, statementType, tableMapping);
		}

		// Token: 0x06000504 RID: 1284 RVA: 0x0001F022 File Offset: 0x0001E022
		protected override RowUpdatingEventArgs CreateRowUpdatingEvent(DataRow dataRow, IDbCommand command, StatementType statementType, DataTableMapping tableMapping)
		{
			return new MySqlRowUpdatingEventArgs(dataRow, command, statementType, tableMapping);
		}

		// Token: 0x06000505 RID: 1285 RVA: 0x0001F02E File Offset: 0x0001E02E
		protected override void OnRowUpdating(RowUpdatingEventArgs value)
		{
			if (this.RowUpdating != null)
			{
				this.RowUpdating(this, value as MySqlRowUpdatingEventArgs);
			}
		}

		// Token: 0x06000506 RID: 1286 RVA: 0x0001F04A File Offset: 0x0001E04A
		protected override void OnRowUpdated(RowUpdatedEventArgs value)
		{
			if (this.RowUpdated != null)
			{
				this.RowUpdated(this, value as MySqlRowUpdatedEventArgs);
			}
		}

		// Token: 0x0400034C RID: 844
		private bool loadingDefaults;
	}
}
