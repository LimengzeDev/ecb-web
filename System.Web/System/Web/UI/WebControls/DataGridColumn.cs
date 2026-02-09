using System;
using System.ComponentModel;

namespace System.Web.UI.WebControls
{
	// Token: 0x02000395 RID: 917
	[TypeConverter(typeof(ExpandableObjectConverter))]
	public abstract class DataGridColumn : IStateManager
	{
		// Token: 0x06002BBD RID: 11197 RVA: 0x0008ED72 File Offset: 0x0008CF72
		protected DataGridColumn()
		{
			this.statebag = new StateBag();
		}

		// Token: 0x17000C57 RID: 3159
		// (get) Token: 0x06002BBE RID: 11198 RVA: 0x0008ED85 File Offset: 0x0008CF85
		protected bool DesignMode
		{
			get
			{
				return this.owner != null && this.owner.DesignMode;
			}
		}

		// Token: 0x17000C58 RID: 3160
		// (get) Token: 0x06002BBF RID: 11199 RVA: 0x0008ED9C File Offset: 0x0008CF9C
		[WebCategory("Styles")]
		[DefaultValue(null)]
		[WebSysDescription("DataGridColumn_FooterStyle")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		public virtual TableItemStyle FooterStyle
		{
			get
			{
				if (this.footerStyle == null)
				{
					this.footerStyle = new TableItemStyle();
					if (this.IsTrackingViewState)
					{
						((IStateManager)this.footerStyle).TrackViewState();
					}
				}
				return this.footerStyle;
			}
		}

		// Token: 0x17000C59 RID: 3161
		// (get) Token: 0x06002BC0 RID: 11200 RVA: 0x0008EDCA File Offset: 0x0008CFCA
		internal TableItemStyle FooterStyleInternal
		{
			get
			{
				return this.footerStyle;
			}
		}

		// Token: 0x17000C5A RID: 3162
		// (get) Token: 0x06002BC1 RID: 11201 RVA: 0x0008EDD4 File Offset: 0x0008CFD4
		// (set) Token: 0x06002BC2 RID: 11202 RVA: 0x0008EE01 File Offset: 0x0008D001
		[WebCategory("Appearance")]
		[DefaultValue("")]
		[WebSysDescription("DataGridColumn_FooterText")]
		public virtual string FooterText
		{
			get
			{
				object obj = this.ViewState["FooterText"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["FooterText"] = value;
				this.OnColumnChanged();
			}
		}

		// Token: 0x17000C5B RID: 3163
		// (get) Token: 0x06002BC3 RID: 11203 RVA: 0x0008EE1C File Offset: 0x0008D01C
		// (set) Token: 0x06002BC4 RID: 11204 RVA: 0x0008EE49 File Offset: 0x0008D049
		[WebCategory("Appearance")]
		[DefaultValue("")]
		[UrlProperty]
		[WebSysDescription("DataGridColumn_HeaderImageUrl")]
		public virtual string HeaderImageUrl
		{
			get
			{
				object obj = this.ViewState["HeaderImageUrl"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["HeaderImageUrl"] = value;
				this.OnColumnChanged();
			}
		}

		// Token: 0x17000C5C RID: 3164
		// (get) Token: 0x06002BC5 RID: 11205 RVA: 0x0008EE62 File Offset: 0x0008D062
		[WebCategory("Styles")]
		[DefaultValue(null)]
		[WebSysDescription("DataGridColumn_HeaderStyle")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		public virtual TableItemStyle HeaderStyle
		{
			get
			{
				if (this.headerStyle == null)
				{
					this.headerStyle = new TableItemStyle();
					if (this.IsTrackingViewState)
					{
						((IStateManager)this.headerStyle).TrackViewState();
					}
				}
				return this.headerStyle;
			}
		}

		// Token: 0x17000C5D RID: 3165
		// (get) Token: 0x06002BC6 RID: 11206 RVA: 0x0008EE90 File Offset: 0x0008D090
		internal TableItemStyle HeaderStyleInternal
		{
			get
			{
				return this.headerStyle;
			}
		}

		// Token: 0x17000C5E RID: 3166
		// (get) Token: 0x06002BC7 RID: 11207 RVA: 0x0008EE98 File Offset: 0x0008D098
		// (set) Token: 0x06002BC8 RID: 11208 RVA: 0x0008EEC5 File Offset: 0x0008D0C5
		[WebCategory("Appearance")]
		[DefaultValue("")]
		[WebSysDescription("DataGridColumn_HeaderText")]
		public virtual string HeaderText
		{
			get
			{
				object obj = this.ViewState["HeaderText"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["HeaderText"] = value;
				this.OnColumnChanged();
			}
		}

		// Token: 0x17000C5F RID: 3167
		// (get) Token: 0x06002BC9 RID: 11209 RVA: 0x0008EEDE File Offset: 0x0008D0DE
		[WebCategory("Styles")]
		[DefaultValue(null)]
		[WebSysDescription("DataGridColumn_ItemStyle")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		public virtual TableItemStyle ItemStyle
		{
			get
			{
				if (this.itemStyle == null)
				{
					this.itemStyle = new TableItemStyle();
					if (this.IsTrackingViewState)
					{
						((IStateManager)this.itemStyle).TrackViewState();
					}
				}
				return this.itemStyle;
			}
		}

		// Token: 0x17000C60 RID: 3168
		// (get) Token: 0x06002BCA RID: 11210 RVA: 0x0008EF0C File Offset: 0x0008D10C
		internal TableItemStyle ItemStyleInternal
		{
			get
			{
				return this.itemStyle;
			}
		}

		// Token: 0x17000C61 RID: 3169
		// (get) Token: 0x06002BCB RID: 11211 RVA: 0x0008EF14 File Offset: 0x0008D114
		protected DataGrid Owner
		{
			get
			{
				return this.owner;
			}
		}

		// Token: 0x17000C62 RID: 3170
		// (get) Token: 0x06002BCC RID: 11212 RVA: 0x0008EF1C File Offset: 0x0008D11C
		// (set) Token: 0x06002BCD RID: 11213 RVA: 0x0008EF49 File Offset: 0x0008D149
		[WebCategory("Behavior")]
		[DefaultValue("")]
		[WebSysDescription("DataGridColumn_SortExpression")]
		public virtual string SortExpression
		{
			get
			{
				object obj = this.ViewState["SortExpression"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["SortExpression"] = value;
				this.OnColumnChanged();
			}
		}

		// Token: 0x17000C63 RID: 3171
		// (get) Token: 0x06002BCE RID: 11214 RVA: 0x0008EF62 File Offset: 0x0008D162
		protected StateBag ViewState
		{
			get
			{
				return this.statebag;
			}
		}

		// Token: 0x17000C64 RID: 3172
		// (get) Token: 0x06002BCF RID: 11215 RVA: 0x0008EF6C File Offset: 0x0008D16C
		// (set) Token: 0x06002BD0 RID: 11216 RVA: 0x0008EF95 File Offset: 0x0008D195
		[WebCategory("Behavior")]
		[DefaultValue(true)]
		[WebSysDescription("DataGridColumn_Visible")]
		public bool Visible
		{
			get
			{
				object obj = this.ViewState["Visible"];
				return obj == null || (bool)obj;
			}
			set
			{
				this.ViewState["Visible"] = value;
				this.OnColumnChanged();
			}
		}

		// Token: 0x06002BD1 RID: 11217 RVA: 0x00003A85 File Offset: 0x00001C85
		public virtual void Initialize()
		{
		}

		// Token: 0x06002BD2 RID: 11218 RVA: 0x0008EFB4 File Offset: 0x0008D1B4
		public virtual void InitializeCell(TableCell cell, int columnIndex, ListItemType itemType)
		{
			if (itemType != ListItemType.Header)
			{
				if (itemType != ListItemType.Footer)
				{
					return;
				}
				string text = this.FooterText;
				if (text.Length == 0)
				{
					text = "&nbsp;";
				}
				cell.Text = text;
			}
			else
			{
				WebControl webControl = null;
				bool flag = true;
				string text2 = null;
				if (this.owner != null && !this.owner.AllowSorting)
				{
					flag = false;
				}
				if (flag)
				{
					text2 = this.SortExpression;
					if (text2.Length == 0)
					{
						flag = false;
					}
				}
				string headerImageUrl = this.HeaderImageUrl;
				if (headerImageUrl.Length != 0)
				{
					if (flag)
					{
						webControl = new ImageButton
						{
							ImageUrl = this.HeaderImageUrl,
							CommandName = "Sort",
							CommandArgument = text2,
							CausesValidation = false
						};
					}
					else
					{
						webControl = new Image
						{
							ImageUrl = headerImageUrl
						};
					}
				}
				else
				{
					string text3 = this.HeaderText;
					if (flag)
					{
						webControl = new DataGridLinkButton
						{
							Text = text3,
							CommandName = "Sort",
							CommandArgument = text2,
							CausesValidation = false
						};
					}
					else
					{
						if (text3.Length == 0)
						{
							text3 = "&nbsp;";
						}
						cell.Text = text3;
					}
				}
				if (webControl != null)
				{
					cell.Controls.Add(webControl);
					return;
				}
			}
		}

		// Token: 0x17000C65 RID: 3173
		// (get) Token: 0x06002BD3 RID: 11219 RVA: 0x0008F0DC File Offset: 0x0008D2DC
		protected bool IsTrackingViewState
		{
			get
			{
				return this.marked;
			}
		}

		// Token: 0x06002BD4 RID: 11220 RVA: 0x0008F0E4 File Offset: 0x0008D2E4
		protected virtual void LoadViewState(object savedState)
		{
			if (savedState != null)
			{
				object[] array = (object[])savedState;
				if (array[0] != null)
				{
					((IStateManager)this.ViewState).LoadViewState(array[0]);
				}
				if (array[1] != null)
				{
					((IStateManager)this.ItemStyle).LoadViewState(array[1]);
				}
				if (array[2] != null)
				{
					((IStateManager)this.HeaderStyle).LoadViewState(array[2]);
				}
				if (array[3] != null)
				{
					((IStateManager)this.FooterStyle).LoadViewState(array[3]);
				}
			}
		}

		// Token: 0x06002BD5 RID: 11221 RVA: 0x0008F148 File Offset: 0x0008D348
		protected virtual void TrackViewState()
		{
			this.marked = true;
			((IStateManager)this.ViewState).TrackViewState();
			if (this.itemStyle != null)
			{
				((IStateManager)this.itemStyle).TrackViewState();
			}
			if (this.headerStyle != null)
			{
				((IStateManager)this.headerStyle).TrackViewState();
			}
			if (this.footerStyle != null)
			{
				((IStateManager)this.footerStyle).TrackViewState();
			}
		}

		// Token: 0x06002BD6 RID: 11222 RVA: 0x0008F1A0 File Offset: 0x0008D3A0
		protected virtual void OnColumnChanged()
		{
			if (this.owner != null)
			{
				this.owner.OnColumnsChanged();
			}
		}

		// Token: 0x06002BD7 RID: 11223 RVA: 0x0008F1B8 File Offset: 0x0008D3B8
		protected virtual object SaveViewState()
		{
			object obj = ((IStateManager)this.ViewState).SaveViewState();
			object obj2 = (this.itemStyle != null) ? ((IStateManager)this.itemStyle).SaveViewState() : null;
			object obj3 = (this.headerStyle != null) ? ((IStateManager)this.headerStyle).SaveViewState() : null;
			object obj4 = (this.footerStyle != null) ? ((IStateManager)this.footerStyle).SaveViewState() : null;
			if (obj != null || obj2 != null || obj3 != null || obj4 != null)
			{
				return new object[]
				{
					obj,
					obj2,
					obj3,
					obj4
				};
			}
			return null;
		}

		// Token: 0x06002BD8 RID: 11224 RVA: 0x0008F23A File Offset: 0x0008D43A
		internal void SetOwner(DataGrid owner)
		{
			this.owner = owner;
		}

		// Token: 0x06002BD9 RID: 11225 RVA: 0x00028862 File Offset: 0x00026A62
		public override string ToString()
		{
			return string.Empty;
		}

		// Token: 0x17000C66 RID: 3174
		// (get) Token: 0x06002BDA RID: 11226 RVA: 0x0008F243 File Offset: 0x0008D443
		bool IStateManager.IsTrackingViewState
		{
			get
			{
				return this.IsTrackingViewState;
			}
		}

		// Token: 0x06002BDB RID: 11227 RVA: 0x0008F24B File Offset: 0x0008D44B
		void IStateManager.LoadViewState(object state)
		{
			this.LoadViewState(state);
		}

		// Token: 0x06002BDC RID: 11228 RVA: 0x0008F254 File Offset: 0x0008D454
		void IStateManager.TrackViewState()
		{
			this.TrackViewState();
		}

		// Token: 0x06002BDD RID: 11229 RVA: 0x0008F25C File Offset: 0x0008D45C
		object IStateManager.SaveViewState()
		{
			return this.SaveViewState();
		}

		// Token: 0x04001F1D RID: 7965
		private DataGrid owner;

		// Token: 0x04001F1E RID: 7966
		private TableItemStyle itemStyle;

		// Token: 0x04001F1F RID: 7967
		private TableItemStyle headerStyle;

		// Token: 0x04001F20 RID: 7968
		private TableItemStyle footerStyle;

		// Token: 0x04001F21 RID: 7969
		private StateBag statebag;

		// Token: 0x04001F22 RID: 7970
		private bool marked;
	}
}
