using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Globalization;
using System.Text;
using System.Web.Caching;

namespace System.Web.UI.WebControls
{
	// Token: 0x02000484 RID: 1156
	[DefaultEvent("Selecting")]
	[DefaultProperty("TypeName")]
	[Designer("System.Web.UI.Design.WebControls.ObjectDataSourceDesigner, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[ParseChildren(true)]
	[PersistChildren(false)]
	[ToolboxBitmap(typeof(ObjectDataSource))]
	[WebSysDescription("ObjectDataSource_Description")]
	[WebSysDisplayName("ObjectDataSource_DisplayName")]
	public class ObjectDataSource : DataSourceControl
	{
		// Token: 0x0600393A RID: 14650 RVA: 0x000BA267 File Offset: 0x000B8467
		public ObjectDataSource()
		{
		}

		// Token: 0x0600393B RID: 14651 RVA: 0x000BA26F File Offset: 0x000B846F
		public ObjectDataSource(string typeName, string selectMethod)
		{
			this.TypeName = typeName;
			this.SelectMethod = selectMethod;
		}

		// Token: 0x170010AC RID: 4268
		// (get) Token: 0x0600393C RID: 14652 RVA: 0x000BA285 File Offset: 0x000B8485
		internal SqlDataSourceCache Cache
		{
			get
			{
				if (this._cache == null)
				{
					this._cache = new SqlDataSourceCache();
				}
				return this._cache;
			}
		}

		// Token: 0x170010AD RID: 4269
		// (get) Token: 0x0600393D RID: 14653 RVA: 0x000BA2A0 File Offset: 0x000B84A0
		// (set) Token: 0x0600393E RID: 14654 RVA: 0x000BA2AD File Offset: 0x000B84AD
		[DefaultValue(0)]
		[TypeConverter(typeof(DataSourceCacheDurationConverter))]
		[WebCategory("Cache")]
		[WebSysDescription("DataSourceCache_Duration")]
		public virtual int CacheDuration
		{
			get
			{
				return this.Cache.Duration;
			}
			set
			{
				this.Cache.Duration = value;
			}
		}

		// Token: 0x170010AE RID: 4270
		// (get) Token: 0x0600393F RID: 14655 RVA: 0x000BA2BB File Offset: 0x000B84BB
		// (set) Token: 0x06003940 RID: 14656 RVA: 0x000BA2C8 File Offset: 0x000B84C8
		[DefaultValue(DataSourceCacheExpiry.Absolute)]
		[WebCategory("Cache")]
		[WebSysDescription("DataSourceCache_ExpirationPolicy")]
		public virtual DataSourceCacheExpiry CacheExpirationPolicy
		{
			get
			{
				return this.Cache.ExpirationPolicy;
			}
			set
			{
				this.Cache.ExpirationPolicy = value;
			}
		}

		// Token: 0x170010AF RID: 4271
		// (get) Token: 0x06003941 RID: 14657 RVA: 0x000BA2D6 File Offset: 0x000B84D6
		// (set) Token: 0x06003942 RID: 14658 RVA: 0x000BA2E3 File Offset: 0x000B84E3
		[DefaultValue("")]
		[WebCategory("Cache")]
		[WebSysDescription("DataSourceCache_KeyDependency")]
		public virtual string CacheKeyDependency
		{
			get
			{
				return this.Cache.KeyDependency;
			}
			set
			{
				this.Cache.KeyDependency = value;
			}
		}

		// Token: 0x170010B0 RID: 4272
		// (get) Token: 0x06003943 RID: 14659 RVA: 0x000BA2F1 File Offset: 0x000B84F1
		// (set) Token: 0x06003944 RID: 14660 RVA: 0x000BA2FE File Offset: 0x000B84FE
		[DefaultValue(ConflictOptions.OverwriteChanges)]
		[WebCategory("Data")]
		[WebSysDescription("ObjectDataSource_ConflictDetection")]
		public ConflictOptions ConflictDetection
		{
			get
			{
				return this.GetView().ConflictDetection;
			}
			set
			{
				this.GetView().ConflictDetection = value;
			}
		}

		// Token: 0x170010B1 RID: 4273
		// (get) Token: 0x06003945 RID: 14661 RVA: 0x000BA30C File Offset: 0x000B850C
		// (set) Token: 0x06003946 RID: 14662 RVA: 0x000BA319 File Offset: 0x000B8519
		[DefaultValue(false)]
		[WebCategory("Data")]
		[WebSysDescription("ObjectDataSource_ConvertNullToDBNull")]
		public bool ConvertNullToDBNull
		{
			get
			{
				return this.GetView().ConvertNullToDBNull;
			}
			set
			{
				this.GetView().ConvertNullToDBNull = value;
			}
		}

		// Token: 0x170010B2 RID: 4274
		// (get) Token: 0x06003947 RID: 14663 RVA: 0x000BA327 File Offset: 0x000B8527
		// (set) Token: 0x06003948 RID: 14664 RVA: 0x000BA334 File Offset: 0x000B8534
		[DefaultValue("")]
		[WebCategory("Data")]
		[WebSysDescription("ObjectDataSource_DataObjectTypeName")]
		public string DataObjectTypeName
		{
			get
			{
				return this.GetView().DataObjectTypeName;
			}
			set
			{
				this.GetView().DataObjectTypeName = value;
			}
		}

		// Token: 0x170010B3 RID: 4275
		// (get) Token: 0x06003949 RID: 14665 RVA: 0x000BA342 File Offset: 0x000B8542
		// (set) Token: 0x0600394A RID: 14666 RVA: 0x000BA34F File Offset: 0x000B854F
		[DefaultValue("")]
		[WebCategory("Data")]
		[WebSysDescription("ObjectDataSource_DeleteMethod")]
		public string DeleteMethod
		{
			get
			{
				return this.GetView().DeleteMethod;
			}
			set
			{
				this.GetView().DeleteMethod = value;
			}
		}

		// Token: 0x170010B4 RID: 4276
		// (get) Token: 0x0600394B RID: 14667 RVA: 0x000BA35D File Offset: 0x000B855D
		[DefaultValue(null)]
		[Editor("System.Web.UI.Design.WebControls.ParameterCollectionEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[MergableProperty(false)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[WebCategory("Data")]
		[WebSysDescription("ObjectDataSource_DeleteParameters")]
		public ParameterCollection DeleteParameters
		{
			get
			{
				return this.GetView().DeleteParameters;
			}
		}

		// Token: 0x170010B5 RID: 4277
		// (get) Token: 0x0600394C RID: 14668 RVA: 0x000BA36A File Offset: 0x000B856A
		// (set) Token: 0x0600394D RID: 14669 RVA: 0x000BA377 File Offset: 0x000B8577
		[DefaultValue(false)]
		[WebCategory("Cache")]
		[WebSysDescription("DataSourceCache_Enabled")]
		public virtual bool EnableCaching
		{
			get
			{
				return this.Cache.Enabled;
			}
			set
			{
				this.Cache.Enabled = value;
			}
		}

		// Token: 0x170010B6 RID: 4278
		// (get) Token: 0x0600394E RID: 14670 RVA: 0x000BA385 File Offset: 0x000B8585
		// (set) Token: 0x0600394F RID: 14671 RVA: 0x000BA392 File Offset: 0x000B8592
		[DefaultValue(false)]
		[WebCategory("Paging")]
		[WebSysDescription("ObjectDataSource_EnablePaging")]
		public bool EnablePaging
		{
			get
			{
				return this.GetView().EnablePaging;
			}
			set
			{
				this.GetView().EnablePaging = value;
			}
		}

		// Token: 0x170010B7 RID: 4279
		// (get) Token: 0x06003950 RID: 14672 RVA: 0x000BA3A0 File Offset: 0x000B85A0
		// (set) Token: 0x06003951 RID: 14673 RVA: 0x000BA3AD File Offset: 0x000B85AD
		[DefaultValue("")]
		[WebCategory("Data")]
		[WebSysDescription("ObjectDataSource_FilterExpression")]
		public string FilterExpression
		{
			get
			{
				return this.GetView().FilterExpression;
			}
			set
			{
				this.GetView().FilterExpression = value;
			}
		}

		// Token: 0x170010B8 RID: 4280
		// (get) Token: 0x06003952 RID: 14674 RVA: 0x000BA3BB File Offset: 0x000B85BB
		[DefaultValue(null)]
		[Editor("System.Web.UI.Design.WebControls.ParameterCollectionEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[MergableProperty(false)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[WebCategory("Data")]
		[WebSysDescription("ObjectDataSource_FilterParameters")]
		public ParameterCollection FilterParameters
		{
			get
			{
				return this.GetView().FilterParameters;
			}
		}

		// Token: 0x170010B9 RID: 4281
		// (get) Token: 0x06003953 RID: 14675 RVA: 0x000BA3C8 File Offset: 0x000B85C8
		// (set) Token: 0x06003954 RID: 14676 RVA: 0x000BA3D5 File Offset: 0x000B85D5
		[DefaultValue("")]
		[WebCategory("Data")]
		[WebSysDescription("ObjectDataSource_InsertMethod")]
		public string InsertMethod
		{
			get
			{
				return this.GetView().InsertMethod;
			}
			set
			{
				this.GetView().InsertMethod = value;
			}
		}

		// Token: 0x170010BA RID: 4282
		// (get) Token: 0x06003955 RID: 14677 RVA: 0x000BA3E3 File Offset: 0x000B85E3
		[DefaultValue(null)]
		[Editor("System.Web.UI.Design.WebControls.ParameterCollectionEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[MergableProperty(false)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[WebCategory("Data")]
		[WebSysDescription("ObjectDataSource_InsertParameters")]
		public ParameterCollection InsertParameters
		{
			get
			{
				return this.GetView().InsertParameters;
			}
		}

		// Token: 0x170010BB RID: 4283
		// (get) Token: 0x06003956 RID: 14678 RVA: 0x000BA3F0 File Offset: 0x000B85F0
		// (set) Token: 0x06003957 RID: 14679 RVA: 0x000BA3FD File Offset: 0x000B85FD
		[DefaultValue("maximumRows")]
		[WebCategory("Paging")]
		[WebSysDescription("ObjectDataSource_MaximumRowsParameterName")]
		public string MaximumRowsParameterName
		{
			get
			{
				return this.GetView().MaximumRowsParameterName;
			}
			set
			{
				this.GetView().MaximumRowsParameterName = value;
			}
		}

		// Token: 0x170010BC RID: 4284
		// (get) Token: 0x06003958 RID: 14680 RVA: 0x000BA40B File Offset: 0x000B860B
		// (set) Token: 0x06003959 RID: 14681 RVA: 0x000BA418 File Offset: 0x000B8618
		[DefaultValue("{0}")]
		[WebCategory("Data")]
		[WebSysDescription("DataSource_OldValuesParameterFormatString")]
		public string OldValuesParameterFormatString
		{
			get
			{
				return this.GetView().OldValuesParameterFormatString;
			}
			set
			{
				this.GetView().OldValuesParameterFormatString = value;
			}
		}

		// Token: 0x170010BD RID: 4285
		// (get) Token: 0x0600395A RID: 14682 RVA: 0x000BA426 File Offset: 0x000B8626
		// (set) Token: 0x0600395B RID: 14683 RVA: 0x000BA433 File Offset: 0x000B8633
		[DefaultValue("")]
		[WebCategory("Paging")]
		[WebSysDescription("ObjectDataSource_SelectCountMethod")]
		public string SelectCountMethod
		{
			get
			{
				return this.GetView().SelectCountMethod;
			}
			set
			{
				this.GetView().SelectCountMethod = value;
			}
		}

		// Token: 0x170010BE RID: 4286
		// (get) Token: 0x0600395C RID: 14684 RVA: 0x000BA441 File Offset: 0x000B8641
		// (set) Token: 0x0600395D RID: 14685 RVA: 0x000BA44E File Offset: 0x000B864E
		[DefaultValue("")]
		[WebCategory("Data")]
		[WebSysDescription("ObjectDataSource_SelectMethod")]
		public string SelectMethod
		{
			get
			{
				return this.GetView().SelectMethod;
			}
			set
			{
				this.GetView().SelectMethod = value;
			}
		}

		// Token: 0x170010BF RID: 4287
		// (get) Token: 0x0600395E RID: 14686 RVA: 0x000BA45C File Offset: 0x000B865C
		[DefaultValue(null)]
		[Editor("System.Web.UI.Design.WebControls.ParameterCollectionEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[MergableProperty(false)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[WebCategory("Data")]
		[WebSysDescription("ObjectDataSource_SelectParameters")]
		public ParameterCollection SelectParameters
		{
			get
			{
				return this.GetView().SelectParameters;
			}
		}

		// Token: 0x170010C0 RID: 4288
		// (get) Token: 0x0600395F RID: 14687 RVA: 0x000BA469 File Offset: 0x000B8669
		// (set) Token: 0x06003960 RID: 14688 RVA: 0x000BA476 File Offset: 0x000B8676
		[DefaultValue("")]
		[WebCategory("Data")]
		[WebSysDescription("ObjectDataSource_SortParameterName")]
		public string SortParameterName
		{
			get
			{
				return this.GetView().SortParameterName;
			}
			set
			{
				this.GetView().SortParameterName = value;
			}
		}

		// Token: 0x170010C1 RID: 4289
		// (get) Token: 0x06003961 RID: 14689 RVA: 0x000BA484 File Offset: 0x000B8684
		// (set) Token: 0x06003962 RID: 14690 RVA: 0x000BA491 File Offset: 0x000B8691
		[DefaultValue("")]
		[WebCategory("Cache")]
		[WebSysDescription("SqlDataSourceCache_SqlCacheDependency")]
		public virtual string SqlCacheDependency
		{
			get
			{
				return this.Cache.SqlCacheDependency;
			}
			set
			{
				this.Cache.SqlCacheDependency = value;
			}
		}

		// Token: 0x170010C2 RID: 4290
		// (get) Token: 0x06003963 RID: 14691 RVA: 0x000BA49F File Offset: 0x000B869F
		// (set) Token: 0x06003964 RID: 14692 RVA: 0x000BA4AC File Offset: 0x000B86AC
		[DefaultValue("startRowIndex")]
		[WebCategory("Paging")]
		[WebSysDescription("ObjectDataSource_StartRowIndexParameterName")]
		public string StartRowIndexParameterName
		{
			get
			{
				return this.GetView().StartRowIndexParameterName;
			}
			set
			{
				this.GetView().StartRowIndexParameterName = value;
			}
		}

		// Token: 0x170010C3 RID: 4291
		// (get) Token: 0x06003965 RID: 14693 RVA: 0x000BA4BA File Offset: 0x000B86BA
		// (set) Token: 0x06003966 RID: 14694 RVA: 0x000BA4C7 File Offset: 0x000B86C7
		[DefaultValue("")]
		[WebCategory("Data")]
		[WebSysDescription("ObjectDataSource_TypeName")]
		public string TypeName
		{
			get
			{
				return this.GetView().TypeName;
			}
			set
			{
				this.GetView().TypeName = value;
			}
		}

		// Token: 0x170010C4 RID: 4292
		// (get) Token: 0x06003967 RID: 14695 RVA: 0x000BA4D5 File Offset: 0x000B86D5
		// (set) Token: 0x06003968 RID: 14696 RVA: 0x000BA4E2 File Offset: 0x000B86E2
		[DefaultValue("")]
		[WebCategory("Data")]
		[WebSysDescription("ObjectDataSource_UpdateMethod")]
		public string UpdateMethod
		{
			get
			{
				return this.GetView().UpdateMethod;
			}
			set
			{
				this.GetView().UpdateMethod = value;
			}
		}

		// Token: 0x170010C5 RID: 4293
		// (get) Token: 0x06003969 RID: 14697 RVA: 0x000BA4F0 File Offset: 0x000B86F0
		[DefaultValue(null)]
		[Editor("System.Web.UI.Design.WebControls.ParameterCollectionEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[MergableProperty(false)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[WebCategory("Data")]
		[WebSysDescription("ObjectDataSource_UpdateParameters")]
		public ParameterCollection UpdateParameters
		{
			get
			{
				return this.GetView().UpdateParameters;
			}
		}

		// Token: 0x170010C6 RID: 4294
		// (get) Token: 0x0600396A RID: 14698 RVA: 0x000BA4FD File Offset: 0x000B86FD
		// (set) Token: 0x0600396B RID: 14699 RVA: 0x000BA50A File Offset: 0x000B870A
		[DefaultValue(ParsingCulture.Invariant)]
		[WebCategory("Behavior")]
		[WebSysDescription("ObjectDataSource_ParsingCulture")]
		public ParsingCulture ParsingCulture
		{
			get
			{
				return this.GetView().ParsingCulture;
			}
			set
			{
				this.GetView().ParsingCulture = value;
			}
		}

		// Token: 0x140000C1 RID: 193
		// (add) Token: 0x0600396C RID: 14700 RVA: 0x000BA518 File Offset: 0x000B8718
		// (remove) Token: 0x0600396D RID: 14701 RVA: 0x000BA526 File Offset: 0x000B8726
		[WebCategory("Data")]
		[WebSysDescription("DataSource_Deleted")]
		public event ObjectDataSourceStatusEventHandler Deleted
		{
			add
			{
				this.GetView().Deleted += value;
			}
			remove
			{
				this.GetView().Deleted -= value;
			}
		}

		// Token: 0x140000C2 RID: 194
		// (add) Token: 0x0600396E RID: 14702 RVA: 0x000BA534 File Offset: 0x000B8734
		// (remove) Token: 0x0600396F RID: 14703 RVA: 0x000BA542 File Offset: 0x000B8742
		[WebCategory("Data")]
		[WebSysDescription("DataSource_Deleting")]
		public event ObjectDataSourceMethodEventHandler Deleting
		{
			add
			{
				this.GetView().Deleting += value;
			}
			remove
			{
				this.GetView().Deleting -= value;
			}
		}

		// Token: 0x140000C3 RID: 195
		// (add) Token: 0x06003970 RID: 14704 RVA: 0x000BA550 File Offset: 0x000B8750
		// (remove) Token: 0x06003971 RID: 14705 RVA: 0x000BA55E File Offset: 0x000B875E
		[WebCategory("Data")]
		[WebSysDescription("DataSource_Filtering")]
		public event ObjectDataSourceFilteringEventHandler Filtering
		{
			add
			{
				this.GetView().Filtering += value;
			}
			remove
			{
				this.GetView().Filtering -= value;
			}
		}

		// Token: 0x140000C4 RID: 196
		// (add) Token: 0x06003972 RID: 14706 RVA: 0x000BA56C File Offset: 0x000B876C
		// (remove) Token: 0x06003973 RID: 14707 RVA: 0x000BA57A File Offset: 0x000B877A
		[WebCategory("Data")]
		[WebSysDescription("DataSource_Inserted")]
		public event ObjectDataSourceStatusEventHandler Inserted
		{
			add
			{
				this.GetView().Inserted += value;
			}
			remove
			{
				this.GetView().Inserted -= value;
			}
		}

		// Token: 0x140000C5 RID: 197
		// (add) Token: 0x06003974 RID: 14708 RVA: 0x000BA588 File Offset: 0x000B8788
		// (remove) Token: 0x06003975 RID: 14709 RVA: 0x000BA596 File Offset: 0x000B8796
		[WebCategory("Data")]
		[WebSysDescription("DataSource_Inserting")]
		public event ObjectDataSourceMethodEventHandler Inserting
		{
			add
			{
				this.GetView().Inserting += value;
			}
			remove
			{
				this.GetView().Inserting -= value;
			}
		}

		// Token: 0x140000C6 RID: 198
		// (add) Token: 0x06003976 RID: 14710 RVA: 0x000BA5A4 File Offset: 0x000B87A4
		// (remove) Token: 0x06003977 RID: 14711 RVA: 0x000BA5B2 File Offset: 0x000B87B2
		[WebCategory("Data")]
		[WebSysDescription("ObjectDataSource_ObjectCreated")]
		public event ObjectDataSourceObjectEventHandler ObjectCreated
		{
			add
			{
				this.GetView().ObjectCreated += value;
			}
			remove
			{
				this.GetView().ObjectCreated -= value;
			}
		}

		// Token: 0x140000C7 RID: 199
		// (add) Token: 0x06003978 RID: 14712 RVA: 0x000BA5C0 File Offset: 0x000B87C0
		// (remove) Token: 0x06003979 RID: 14713 RVA: 0x000BA5CE File Offset: 0x000B87CE
		[WebCategory("Data")]
		[WebSysDescription("ObjectDataSource_ObjectCreating")]
		public event ObjectDataSourceObjectEventHandler ObjectCreating
		{
			add
			{
				this.GetView().ObjectCreating += value;
			}
			remove
			{
				this.GetView().ObjectCreating -= value;
			}
		}

		// Token: 0x140000C8 RID: 200
		// (add) Token: 0x0600397A RID: 14714 RVA: 0x000BA5DC File Offset: 0x000B87DC
		// (remove) Token: 0x0600397B RID: 14715 RVA: 0x000BA5EA File Offset: 0x000B87EA
		[WebCategory("Data")]
		[WebSysDescription("ObjectDataSource_ObjectDisposing")]
		public event ObjectDataSourceDisposingEventHandler ObjectDisposing
		{
			add
			{
				this.GetView().ObjectDisposing += value;
			}
			remove
			{
				this.GetView().ObjectDisposing -= value;
			}
		}

		// Token: 0x140000C9 RID: 201
		// (add) Token: 0x0600397C RID: 14716 RVA: 0x000BA5F8 File Offset: 0x000B87F8
		// (remove) Token: 0x0600397D RID: 14717 RVA: 0x000BA606 File Offset: 0x000B8806
		[WebCategory("Data")]
		[WebSysDescription("ObjectDataSource_Selected")]
		public event ObjectDataSourceStatusEventHandler Selected
		{
			add
			{
				this.GetView().Selected += value;
			}
			remove
			{
				this.GetView().Selected -= value;
			}
		}

		// Token: 0x140000CA RID: 202
		// (add) Token: 0x0600397E RID: 14718 RVA: 0x000BA614 File Offset: 0x000B8814
		// (remove) Token: 0x0600397F RID: 14719 RVA: 0x000BA622 File Offset: 0x000B8822
		[WebCategory("Data")]
		[WebSysDescription("ObjectDataSource_Selecting")]
		public event ObjectDataSourceSelectingEventHandler Selecting
		{
			add
			{
				this.GetView().Selecting += value;
			}
			remove
			{
				this.GetView().Selecting -= value;
			}
		}

		// Token: 0x140000CB RID: 203
		// (add) Token: 0x06003980 RID: 14720 RVA: 0x000BA630 File Offset: 0x000B8830
		// (remove) Token: 0x06003981 RID: 14721 RVA: 0x000BA63E File Offset: 0x000B883E
		[WebCategory("Data")]
		[WebSysDescription("DataSource_Updated")]
		public event ObjectDataSourceStatusEventHandler Updated
		{
			add
			{
				this.GetView().Updated += value;
			}
			remove
			{
				this.GetView().Updated -= value;
			}
		}

		// Token: 0x140000CC RID: 204
		// (add) Token: 0x06003982 RID: 14722 RVA: 0x000BA64C File Offset: 0x000B884C
		// (remove) Token: 0x06003983 RID: 14723 RVA: 0x000BA65A File Offset: 0x000B885A
		[WebCategory("Data")]
		[WebSysDescription("DataSource_Updating")]
		public event ObjectDataSourceMethodEventHandler Updating
		{
			add
			{
				this.GetView().Updating += value;
			}
			remove
			{
				this.GetView().Updating -= value;
			}
		}

		// Token: 0x06003984 RID: 14724 RVA: 0x000BA668 File Offset: 0x000B8868
		internal string CreateCacheKey(int startRowIndex, int maximumRows)
		{
			StringBuilder stringBuilder = this.CreateRawCacheKey();
			stringBuilder.Append(':');
			stringBuilder.Append(startRowIndex.ToString(CultureInfo.InvariantCulture));
			stringBuilder.Append(':');
			stringBuilder.Append(maximumRows.ToString(CultureInfo.InvariantCulture));
			return stringBuilder.ToString();
		}

		// Token: 0x06003985 RID: 14725 RVA: 0x000BA6BA File Offset: 0x000B88BA
		internal string CreateMasterCacheKey()
		{
			return this.CreateRawCacheKey().ToString();
		}

		// Token: 0x06003986 RID: 14726 RVA: 0x000BA6C8 File Offset: 0x000B88C8
		private StringBuilder CreateRawCacheKey()
		{
			StringBuilder stringBuilder = new StringBuilder("u", 1024);
			stringBuilder.Append(base.GetType().GetHashCode().ToString(CultureInfo.InvariantCulture));
			stringBuilder.Append(":");
			stringBuilder.Append(this.CacheDuration.ToString(CultureInfo.InvariantCulture));
			stringBuilder.Append(':');
			stringBuilder.Append(((int)this.CacheExpirationPolicy).ToString(CultureInfo.InvariantCulture));
			stringBuilder.Append(":");
			stringBuilder.Append(this.SqlCacheDependency);
			stringBuilder.Append(":");
			stringBuilder.Append(this.TypeName);
			stringBuilder.Append(":");
			stringBuilder.Append(this.SelectMethod);
			if (this.SelectParameters.Count > 0)
			{
				stringBuilder.Append("?");
				IDictionary values = this.SelectParameters.GetValues(this.Context, this);
				foreach (object obj in values)
				{
					DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
					stringBuilder.Append(dictionaryEntry.Key.ToString());
					if (dictionaryEntry.Value != null && dictionaryEntry.Value != DBNull.Value)
					{
						stringBuilder.Append("=");
						stringBuilder.Append(dictionaryEntry.Value.ToString());
					}
					else if (dictionaryEntry.Value == DBNull.Value)
					{
						stringBuilder.Append("(dbnull)");
					}
					else
					{
						stringBuilder.Append("(null)");
					}
					stringBuilder.Append("&");
				}
			}
			return stringBuilder;
		}

		// Token: 0x06003987 RID: 14727 RVA: 0x000BA894 File Offset: 0x000B8A94
		public int Delete()
		{
			return this.GetView().Delete(null, null);
		}

		// Token: 0x06003988 RID: 14728 RVA: 0x000BA8A3 File Offset: 0x000B8AA3
		private ObjectDataSourceView GetView()
		{
			if (this._view == null)
			{
				this._view = new ObjectDataSourceView(this, "DefaultView", this.Context);
				if (base.IsTrackingViewState)
				{
					((IStateManager)this._view).TrackViewState();
				}
			}
			return this._view;
		}

		// Token: 0x06003989 RID: 14729 RVA: 0x000BA8E0 File Offset: 0x000B8AE0
		protected override DataSourceView GetView(string viewName)
		{
			if (viewName == null || (viewName.Length != 0 && !string.Equals(viewName, "DefaultView", StringComparison.OrdinalIgnoreCase)))
			{
				throw new ArgumentException(SR.GetString("DataSource_InvalidViewName", new object[]
				{
					this.ID,
					"DefaultView"
				}), "viewName");
			}
			return this.GetView();
		}

		// Token: 0x0600398A RID: 14730 RVA: 0x000BA938 File Offset: 0x000B8B38
		protected override ICollection GetViewNames()
		{
			if (this._viewNames == null)
			{
				this._viewNames = new string[]
				{
					"DefaultView"
				};
			}
			return this._viewNames;
		}

		// Token: 0x0600398B RID: 14731 RVA: 0x000BA95C File Offset: 0x000B8B5C
		public int Insert()
		{
			return this.GetView().Insert(null);
		}

		// Token: 0x0600398C RID: 14732 RVA: 0x000BA96C File Offset: 0x000B8B6C
		internal void InvalidateCacheEntry()
		{
			string key = this.CreateMasterCacheKey();
			this.Cache.Invalidate(key);
		}

		// Token: 0x0600398D RID: 14733 RVA: 0x000BA98C File Offset: 0x000B8B8C
		private void LoadCompleteEventHandler(object sender, EventArgs e)
		{
			this.SelectParameters.UpdateValues(this.Context, this);
			this.FilterParameters.UpdateValues(this.Context, this);
		}

		// Token: 0x0600398E RID: 14734 RVA: 0x000BA9B4 File Offset: 0x000B8BB4
		internal object LoadDataFromCache(int startRowIndex, int maximumRows)
		{
			string key = this.CreateCacheKey(startRowIndex, maximumRows);
			return this.Cache.LoadDataFromCache(key);
		}

		// Token: 0x0600398F RID: 14735 RVA: 0x000BA9D8 File Offset: 0x000B8BD8
		internal int LoadTotalRowCountFromCache()
		{
			string key = this.CreateMasterCacheKey();
			object obj = this.Cache.LoadDataFromCache(key);
			if (obj is int)
			{
				return (int)obj;
			}
			return -1;
		}

		// Token: 0x06003990 RID: 14736 RVA: 0x000BAA0C File Offset: 0x000B8C0C
		protected override void LoadViewState(object savedState)
		{
			Pair pair = (Pair)savedState;
			if (savedState == null)
			{
				base.LoadViewState(null);
				return;
			}
			base.LoadViewState(pair.First);
			if (pair.Second != null)
			{
				((IStateManager)this.GetView()).LoadViewState(pair.Second);
			}
		}

		// Token: 0x06003991 RID: 14737 RVA: 0x000BAA50 File Offset: 0x000B8C50
		protected internal override void OnInit(EventArgs e)
		{
			base.OnInit(e);
			if (this.Page != null)
			{
				this.Page.LoadComplete += this.LoadCompleteEventHandler;
			}
		}

		// Token: 0x06003992 RID: 14738 RVA: 0x000BAA78 File Offset: 0x000B8C78
		internal void SaveDataToCache(int startRowIndex, int maximumRows, object data)
		{
			string key = this.CreateCacheKey(startRowIndex, maximumRows);
			string text = this.CreateMasterCacheKey();
			if (this.Cache.LoadDataFromCache(text) == null)
			{
				this.Cache.SaveDataToCache(text, -1);
			}
			CacheDependency dependency = new CacheDependency(0, new string[0], new string[]
			{
				text
			});
			this.Cache.SaveDataToCache(key, data, dependency);
		}

		// Token: 0x06003993 RID: 14739 RVA: 0x000BAADC File Offset: 0x000B8CDC
		internal void SaveTotalRowCountToCache(int totalRowCount)
		{
			string key = this.CreateMasterCacheKey();
			this.Cache.SaveDataToCache(key, totalRowCount);
		}

		// Token: 0x06003994 RID: 14740 RVA: 0x000BAB04 File Offset: 0x000B8D04
		protected override object SaveViewState()
		{
			Pair pair = new Pair();
			pair.First = base.SaveViewState();
			if (this._view != null)
			{
				pair.Second = ((IStateManager)this._view).SaveViewState();
			}
			if (pair.First == null && pair.Second == null)
			{
				return null;
			}
			return pair;
		}

		// Token: 0x06003995 RID: 14741 RVA: 0x000BAB4F File Offset: 0x000B8D4F
		public IEnumerable Select()
		{
			return this.GetView().Select(DataSourceSelectArguments.Empty);
		}

		// Token: 0x06003996 RID: 14742 RVA: 0x000BAB61 File Offset: 0x000B8D61
		protected override void TrackViewState()
		{
			base.TrackViewState();
			if (this._view != null)
			{
				((IStateManager)this._view).TrackViewState();
			}
		}

		// Token: 0x06003997 RID: 14743 RVA: 0x000BAB7C File Offset: 0x000B8D7C
		public int Update()
		{
			return this.GetView().Update(null, null, null);
		}

		// Token: 0x040022B2 RID: 8882
		private const string DefaultViewName = "DefaultView";

		// Token: 0x040022B3 RID: 8883
		private SqlDataSourceCache _cache;

		// Token: 0x040022B4 RID: 8884
		private ObjectDataSourceView _view;

		// Token: 0x040022B5 RID: 8885
		private ICollection _viewNames;
	}
}
