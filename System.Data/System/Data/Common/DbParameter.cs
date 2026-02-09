using System;
using System.ComponentModel;

namespace System.Data.Common
{
	// Token: 0x020002F4 RID: 756
	public abstract class DbParameter : MarshalByRefObject, IDbDataParameter, IDataParameter
	{
		// Token: 0x170007CE RID: 1998
		// (get) Token: 0x06003039 RID: 12345
		// (set) Token: 0x0600303A RID: 12346
		[ResDescription("DbParameter_DbType")]
		[ResCategory("DataCategory_Data")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[RefreshProperties(RefreshProperties.All)]
		[Browsable(false)]
		public abstract DbType DbType { get; set; }

		// Token: 0x0600303B RID: 12347
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public abstract void ResetDbType();

		// Token: 0x170007CF RID: 1999
		// (get) Token: 0x0600303C RID: 12348
		// (set) Token: 0x0600303D RID: 12349
		[ResDescription("DbParameter_Direction")]
		[DefaultValue(ParameterDirection.Input)]
		[RefreshProperties(RefreshProperties.All)]
		[ResCategory("DataCategory_Data")]
		public abstract ParameterDirection Direction { get; set; }

		// Token: 0x170007D0 RID: 2000
		// (get) Token: 0x0600303E RID: 12350
		// (set) Token: 0x0600303F RID: 12351
		[Browsable(false)]
		[DesignOnly(true)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public abstract bool IsNullable { get; set; }

		// Token: 0x170007D1 RID: 2001
		// (get) Token: 0x06003040 RID: 12352
		// (set) Token: 0x06003041 RID: 12353
		[ResDescription("DbParameter_ParameterName")]
		[DefaultValue("")]
		[ResCategory("DataCategory_Data")]
		public abstract string ParameterName { get; set; }

		// Token: 0x170007D2 RID: 2002
		// (get) Token: 0x06003042 RID: 12354 RVA: 0x0012F634 File Offset: 0x0012EA34
		// (set) Token: 0x06003043 RID: 12355 RVA: 0x0012F644 File Offset: 0x0012EA44
		byte IDbDataParameter.Precision
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		// Token: 0x170007D3 RID: 2003
		// (get) Token: 0x06003044 RID: 12356 RVA: 0x0012F654 File Offset: 0x0012EA54
		// (set) Token: 0x06003045 RID: 12357 RVA: 0x0012F664 File Offset: 0x0012EA64
		byte IDbDataParameter.Scale
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		// Token: 0x170007D4 RID: 2004
		// (get) Token: 0x06003046 RID: 12358 RVA: 0x0012F674 File Offset: 0x0012EA74
		// (set) Token: 0x06003047 RID: 12359 RVA: 0x0012F688 File Offset: 0x0012EA88
		public virtual byte Precision
		{
			get
			{
				return ((IDbDataParameter)this).Precision;
			}
			set
			{
				((IDbDataParameter)this).Precision = value;
			}
		}

		// Token: 0x170007D5 RID: 2005
		// (get) Token: 0x06003048 RID: 12360 RVA: 0x0012F69C File Offset: 0x0012EA9C
		// (set) Token: 0x06003049 RID: 12361 RVA: 0x0012F6B0 File Offset: 0x0012EAB0
		public virtual byte Scale
		{
			get
			{
				return ((IDbDataParameter)this).Scale;
			}
			set
			{
				((IDbDataParameter)this).Scale = value;
			}
		}

		// Token: 0x170007D6 RID: 2006
		// (get) Token: 0x0600304A RID: 12362
		// (set) Token: 0x0600304B RID: 12363
		[ResCategory("DataCategory_Data")]
		[ResDescription("DbParameter_Size")]
		public abstract int Size { get; set; }

		// Token: 0x170007D7 RID: 2007
		// (get) Token: 0x0600304C RID: 12364
		// (set) Token: 0x0600304D RID: 12365
		[ResDescription("DbParameter_SourceColumn")]
		[DefaultValue("")]
		[ResCategory("DataCategory_Update")]
		public abstract string SourceColumn { get; set; }

		// Token: 0x170007D8 RID: 2008
		// (get) Token: 0x0600304E RID: 12366
		// (set) Token: 0x0600304F RID: 12367
		[DefaultValue(false)]
		[ResCategory("DataCategory_Update")]
		[ResDescription("DbParameter_SourceColumnNullMapping")]
		[RefreshProperties(RefreshProperties.All)]
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public abstract bool SourceColumnNullMapping { get; set; }

		// Token: 0x170007D9 RID: 2009
		// (get) Token: 0x06003050 RID: 12368 RVA: 0x0012F6C4 File Offset: 0x0012EAC4
		// (set) Token: 0x06003051 RID: 12369 RVA: 0x0012F6D8 File Offset: 0x0012EAD8
		[ResDescription("DbParameter_SourceVersion")]
		[DefaultValue(DataRowVersion.Current)]
		[ResCategory("DataCategory_Update")]
		public virtual DataRowVersion SourceVersion
		{
			get
			{
				return DataRowVersion.Default;
			}
			set
			{
			}
		}

		// Token: 0x170007DA RID: 2010
		// (get) Token: 0x06003052 RID: 12370
		// (set) Token: 0x06003053 RID: 12371
		[ResCategory("DataCategory_Data")]
		[RefreshProperties(RefreshProperties.All)]
		[ResDescription("DbParameter_Value")]
		[DefaultValue(null)]
		public abstract object Value { get; set; }
	}
}
