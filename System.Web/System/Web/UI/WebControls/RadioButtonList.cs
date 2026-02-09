using System;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Web.Util;

namespace System.Web.UI.WebControls
{
	// Token: 0x020004A8 RID: 1192
	[ValidationProperty("SelectedItem")]
	[SupportsEventValidation]
	public class RadioButtonList : ListControl, IRepeatInfoUser, INamingContainer, IPostBackDataHandler
	{
		// Token: 0x06003BAA RID: 15274 RVA: 0x000C1D9C File Offset: 0x000BFF9C
		public RadioButtonList()
		{
			this._offset = 0;
		}

		// Token: 0x17001168 RID: 4456
		// (get) Token: 0x06003BAB RID: 15275 RVA: 0x000854AC File Offset: 0x000836AC
		// (set) Token: 0x06003BAC RID: 15276 RVA: 0x000854C8 File Offset: 0x000836C8
		[WebCategory("Layout")]
		[DefaultValue(-1)]
		[WebSysDescription("RadioButtonList_CellPadding")]
		public virtual int CellPadding
		{
			get
			{
				if (!base.ControlStyleCreated)
				{
					return -1;
				}
				return ((TableStyle)base.ControlStyle).CellPadding;
			}
			set
			{
				((TableStyle)base.ControlStyle).CellPadding = value;
			}
		}

		// Token: 0x17001169 RID: 4457
		// (get) Token: 0x06003BAD RID: 15277 RVA: 0x0008E4EC File Offset: 0x0008C6EC
		// (set) Token: 0x06003BAE RID: 15278 RVA: 0x000854F7 File Offset: 0x000836F7
		[WebCategory("Layout")]
		[DefaultValue(-1)]
		[WebSysDescription("RadioButtonList_CellSpacing")]
		public virtual int CellSpacing
		{
			get
			{
				if (!base.ControlStyleCreated)
				{
					return -1;
				}
				return ((TableStyle)base.ControlStyle).CellSpacing;
			}
			set
			{
				((TableStyle)base.ControlStyle).CellSpacing = value;
			}
		}

		// Token: 0x1700116A RID: 4458
		// (get) Token: 0x06003BAF RID: 15279 RVA: 0x000C1DAC File Offset: 0x000BFFAC
		private RadioButton ControlToRepeat
		{
			get
			{
				if (this._controlToRepeat != null)
				{
					return this._controlToRepeat;
				}
				this._controlToRepeat = new RadioButton();
				this._controlToRepeat.EnableViewState = false;
				this.Controls.Add(this._controlToRepeat);
				this._controlToRepeat.AutoPostBack = this.AutoPostBack;
				this._controlToRepeat.CausesValidation = this.CausesValidation;
				this._controlToRepeat.ValidationGroup = this.ValidationGroup;
				return this._controlToRepeat;
			}
		}

		// Token: 0x1700116B RID: 4459
		// (get) Token: 0x06003BB0 RID: 15280 RVA: 0x000C1E2C File Offset: 0x000C002C
		// (set) Token: 0x06003BB1 RID: 15281 RVA: 0x00087591 File Offset: 0x00085791
		[DefaultValue(false)]
		[Themeable(true)]
		[WebCategory("Behavior")]
		[WebSysDescription("ListControl_RenderWhenDataEmpty")]
		public virtual bool RenderWhenDataEmpty
		{
			get
			{
				object obj = this.ViewState["RenderWhenDataEmpty"];
				return obj != null && (bool)obj;
			}
			set
			{
				this.ViewState["RenderWhenDataEmpty"] = value;
			}
		}

		// Token: 0x1700116C RID: 4460
		// (get) Token: 0x06003BB2 RID: 15282 RVA: 0x000C1E58 File Offset: 0x000C0058
		// (set) Token: 0x06003BB3 RID: 15283 RVA: 0x0008E55D File Offset: 0x0008C75D
		[WebCategory("Layout")]
		[DefaultValue(0)]
		[WebSysDescription("RadioButtonList_RepeatColumns")]
		public virtual int RepeatColumns
		{
			get
			{
				object obj = this.ViewState["RepeatColumns"];
				if (obj != null)
				{
					return (int)obj;
				}
				return 0;
			}
			set
			{
				if (value < 0)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.ViewState["RepeatColumns"] = value;
			}
		}

		// Token: 0x1700116D RID: 4461
		// (get) Token: 0x06003BB4 RID: 15284 RVA: 0x000C1E84 File Offset: 0x000C0084
		// (set) Token: 0x06003BB5 RID: 15285 RVA: 0x0008E5AD File Offset: 0x0008C7AD
		[WebCategory("Layout")]
		[DefaultValue(RepeatDirection.Vertical)]
		[WebSysDescription("Item_RepeatDirection")]
		public virtual RepeatDirection RepeatDirection
		{
			get
			{
				object obj = this.ViewState["RepeatDirection"];
				if (obj != null)
				{
					return (RepeatDirection)obj;
				}
				return RepeatDirection.Vertical;
			}
			set
			{
				if (value < RepeatDirection.Horizontal || value > RepeatDirection.Vertical)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.ViewState["RepeatDirection"] = value;
			}
		}

		// Token: 0x1700116E RID: 4462
		// (get) Token: 0x06003BB6 RID: 15286 RVA: 0x000C1EB0 File Offset: 0x000C00B0
		// (set) Token: 0x06003BB7 RID: 15287 RVA: 0x0008E601 File Offset: 0x0008C801
		[WebCategory("Layout")]
		[DefaultValue(RepeatLayout.Table)]
		[WebSysDescription("WebControl_RepeatLayout")]
		public virtual RepeatLayout RepeatLayout
		{
			get
			{
				object obj = this.ViewState["RepeatLayout"];
				if (obj != null)
				{
					return (RepeatLayout)obj;
				}
				return RepeatLayout.Table;
			}
			set
			{
				EnumerationRangeValidationUtil.ValidateRepeatLayout(value);
				this.ViewState["RepeatLayout"] = value;
			}
		}

		// Token: 0x1700116F RID: 4463
		// (get) Token: 0x06003BB8 RID: 15288 RVA: 0x000C1EDC File Offset: 0x000C00DC
		// (set) Token: 0x06003BB9 RID: 15289 RVA: 0x000C1F05 File Offset: 0x000C0105
		[WebCategory("Appearance")]
		[DefaultValue(TextAlign.Right)]
		[WebSysDescription("WebControl_TextAlign")]
		public virtual TextAlign TextAlign
		{
			get
			{
				object obj = this.ViewState["TextAlign"];
				if (obj != null)
				{
					return (TextAlign)obj;
				}
				return TextAlign.Right;
			}
			set
			{
				if (value < TextAlign.Left || value > TextAlign.Right)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.ViewState["TextAlign"] = value;
			}
		}

		// Token: 0x06003BBA RID: 15290 RVA: 0x0008E649 File Offset: 0x0008C849
		protected override Style CreateControlStyle()
		{
			return new TableStyle(this.ViewState);
		}

		// Token: 0x06003BBB RID: 15291 RVA: 0x00004441 File Offset: 0x00002641
		protected override Control FindControl(string id, int pathOffset)
		{
			return this;
		}

		// Token: 0x06003BBC RID: 15292 RVA: 0x000C1F30 File Offset: 0x000C0130
		bool IPostBackDataHandler.LoadPostData(string postDataKey, NameValueCollection postCollection)
		{
			return this.LoadPostData(postDataKey, postCollection);
		}

		// Token: 0x06003BBD RID: 15293 RVA: 0x000C1F3C File Offset: 0x000C013C
		protected virtual bool LoadPostData(string postDataKey, NameValueCollection postCollection)
		{
			string text = postCollection[postDataKey];
			int selectedIndex = this.SelectedIndex;
			base.EnsureDataBoundInLoadPostData();
			int count = this.Items.Count;
			int i = 0;
			while (i < count)
			{
				if (text == this.Items[i].Value && this.Items[i].Enabled)
				{
					base.ValidateEvent(postDataKey, text);
					if (i != selectedIndex)
					{
						base.SetPostDataSelection(i);
						return true;
					}
					return false;
				}
				else
				{
					i++;
				}
			}
			return false;
		}

		// Token: 0x06003BBE RID: 15294 RVA: 0x000C1FBA File Offset: 0x000C01BA
		void IPostBackDataHandler.RaisePostDataChangedEvent()
		{
			this.RaisePostDataChangedEvent();
		}

		// Token: 0x06003BBF RID: 15295 RVA: 0x000C1FC4 File Offset: 0x000C01C4
		protected virtual void RaisePostDataChangedEvent()
		{
			if (this.AutoPostBack && this.Page != null && !this.Page.IsPostBackEventControlRegistered)
			{
				this.Page.AutoPostBackControl = this;
				if (this.CausesValidation)
				{
					this.Page.Validate(this.ValidationGroup);
				}
			}
			this.OnSelectedIndexChanged(EventArgs.Empty);
		}

		// Token: 0x06003BC0 RID: 15296 RVA: 0x0008E656 File Offset: 0x0008C856
		protected internal override void OnInit(EventArgs e)
		{
			base.OnInit(e);
			if (!base.DesignMode && !string.IsNullOrEmpty(this.ItemType))
			{
				DataBoundControlHelper.EnableDynamicData(this, this.ItemType);
			}
		}

		// Token: 0x06003BC1 RID: 15297 RVA: 0x000C2020 File Offset: 0x000C0220
		protected internal override void Render(HtmlTextWriter writer)
		{
			if (this.RepeatLayout == RepeatLayout.Table && this.RenderWhenDataEmpty)
			{
				throw new InvalidOperationException(SR.GetString("ListControl_RenderWhenDataEmptyNotSupportedWithTableLayout", new object[]
				{
					this.ID
				}));
			}
			if (this.Items.Count == 0 && !base.EnableLegacyRendering && !this.RenderWhenDataEmpty)
			{
				return;
			}
			RepeatInfo repeatInfo = new RepeatInfo();
			Style controlStyle = base.ControlStyleCreated ? base.ControlStyle : null;
			short tabIndex = this.TabIndex;
			bool flag = false;
			this.ControlToRepeat.TabIndex = tabIndex;
			if (tabIndex != 0)
			{
				if (!this.ViewState.IsItemDirty("TabIndex"))
				{
					flag = true;
				}
				this.TabIndex = 0;
			}
			repeatInfo.RepeatColumns = this.RepeatColumns;
			repeatInfo.RepeatDirection = this.RepeatDirection;
			if (!base.DesignMode && !this.Context.Request.Browser.Tables)
			{
				repeatInfo.RepeatLayout = RepeatLayout.Flow;
			}
			else
			{
				repeatInfo.RepeatLayout = this.RepeatLayout;
			}
			if (repeatInfo.RepeatLayout == RepeatLayout.Flow)
			{
				repeatInfo.EnableLegacyRendering = base.EnableLegacyRendering;
			}
			repeatInfo.RenderRepeater(writer, this, controlStyle, this);
			if (this.Page != null)
			{
				this.Page.ClientScript.RegisterForEventValidation(this.UniqueID);
			}
			if (tabIndex != 0)
			{
				this.TabIndex = tabIndex;
			}
			if (flag)
			{
				this.ViewState.SetItemDirty("TabIndex", false);
			}
		}

		// Token: 0x17001170 RID: 4464
		// (get) Token: 0x06003BC2 RID: 15298 RVA: 0x000C216C File Offset: 0x000C036C
		bool IRepeatInfoUser.HasFooter
		{
			get
			{
				return this.HasFooter;
			}
		}

		// Token: 0x17001171 RID: 4465
		// (get) Token: 0x06003BC3 RID: 15299 RVA: 0x0000782E File Offset: 0x00005A2E
		protected virtual bool HasFooter
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17001172 RID: 4466
		// (get) Token: 0x06003BC4 RID: 15300 RVA: 0x000C2174 File Offset: 0x000C0374
		bool IRepeatInfoUser.HasHeader
		{
			get
			{
				return this.HasHeader;
			}
		}

		// Token: 0x17001173 RID: 4467
		// (get) Token: 0x06003BC5 RID: 15301 RVA: 0x0000782E File Offset: 0x00005A2E
		protected virtual bool HasHeader
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17001174 RID: 4468
		// (get) Token: 0x06003BC6 RID: 15302 RVA: 0x000C217C File Offset: 0x000C037C
		bool IRepeatInfoUser.HasSeparators
		{
			get
			{
				return this.HasSeparators;
			}
		}

		// Token: 0x17001175 RID: 4469
		// (get) Token: 0x06003BC7 RID: 15303 RVA: 0x0000782E File Offset: 0x00005A2E
		protected virtual bool HasSeparators
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17001176 RID: 4470
		// (get) Token: 0x06003BC8 RID: 15304 RVA: 0x000C2184 File Offset: 0x000C0384
		int IRepeatInfoUser.RepeatedItemCount
		{
			get
			{
				return this.RepeatedItemCount;
			}
		}

		// Token: 0x17001177 RID: 4471
		// (get) Token: 0x06003BC9 RID: 15305 RVA: 0x0008E99A File Offset: 0x0008CB9A
		protected virtual int RepeatedItemCount
		{
			get
			{
				if (this.Items == null)
				{
					return 0;
				}
				return this.Items.Count;
			}
		}

		// Token: 0x06003BCA RID: 15306 RVA: 0x000C218C File Offset: 0x000C038C
		Style IRepeatInfoUser.GetItemStyle(ListItemType itemType, int repeatIndex)
		{
			return this.GetItemStyle(itemType, repeatIndex);
		}

		// Token: 0x06003BCB RID: 15307 RVA: 0x00002AA3 File Offset: 0x00000CA3
		protected virtual Style GetItemStyle(ListItemType itemType, int repeatIndex)
		{
			return null;
		}

		// Token: 0x06003BCC RID: 15308 RVA: 0x000C2196 File Offset: 0x000C0396
		void IRepeatInfoUser.RenderItem(ListItemType itemType, int repeatIndex, RepeatInfo repeatInfo, HtmlTextWriter writer)
		{
			this.RenderItem(itemType, repeatIndex, repeatInfo, writer);
		}

		// Token: 0x06003BCD RID: 15309 RVA: 0x000C21A4 File Offset: 0x000C03A4
		protected virtual void RenderItem(ListItemType itemType, int repeatIndex, RepeatInfo repeatInfo, HtmlTextWriter writer)
		{
			if (repeatIndex == 0)
			{
				this._cachedIsEnabled = base.IsEnabled;
				this._cachedRegisterEnabled = (this.Page != null && !base.SaveSelectedIndicesViewState);
			}
			RadioButton controlToRepeat = this.ControlToRepeat;
			int index = repeatIndex + this._offset;
			ListItem listItem = this.Items[index];
			controlToRepeat.Attributes.Clear();
			if (listItem.HasAttributes)
			{
				foreach (object obj in listItem.Attributes.Keys)
				{
					string key = (string)obj;
					controlToRepeat.Attributes[key] = listItem.Attributes[key];
				}
			}
			if (!string.IsNullOrEmpty(controlToRepeat.CssClass))
			{
				controlToRepeat.CssClass = "";
			}
			ListControl.SetControlToRepeatID(this, controlToRepeat, index);
			controlToRepeat.Text = listItem.Text;
			controlToRepeat.Attributes["value"] = listItem.Value;
			controlToRepeat.Checked = listItem.Selected;
			controlToRepeat.Enabled = (this._cachedIsEnabled && listItem.Enabled);
			controlToRepeat.TextAlign = this.TextAlign;
			controlToRepeat.RenderControl(writer);
			if (controlToRepeat.Enabled && this._cachedRegisterEnabled && this.Page != null)
			{
				this.Page.RegisterEnabledControl(controlToRepeat);
			}
		}

		// Token: 0x04002347 RID: 9031
		private RadioButton _controlToRepeat;

		// Token: 0x04002348 RID: 9032
		private bool _cachedIsEnabled;

		// Token: 0x04002349 RID: 9033
		private bool _cachedRegisterEnabled;

		// Token: 0x0400234A RID: 9034
		private int _offset;
	}
}
