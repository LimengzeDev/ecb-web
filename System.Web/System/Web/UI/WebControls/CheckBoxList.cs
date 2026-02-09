using System;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Globalization;
using System.Web.Util;

namespace System.Web.UI.WebControls
{
	// Token: 0x02000392 RID: 914
	public class CheckBoxList : ListControl, IRepeatInfoUser, INamingContainer, IPostBackDataHandler
	{
		// Token: 0x06002B8A RID: 11146 RVA: 0x0008E4AC File Offset: 0x0008C6AC
		public CheckBoxList()
		{
			this._controlToRepeat = new CheckBox();
			this._controlToRepeat.EnableViewState = false;
			this._controlToRepeat.ID = "0";
			this.Controls.Add(this._controlToRepeat);
		}

		// Token: 0x17000C43 RID: 3139
		// (get) Token: 0x06002B8B RID: 11147 RVA: 0x000854AC File Offset: 0x000836AC
		// (set) Token: 0x06002B8C RID: 11148 RVA: 0x000854C8 File Offset: 0x000836C8
		[WebCategory("Layout")]
		[DefaultValue(-1)]
		[WebSysDescription("CheckBoxList_CellPadding")]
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

		// Token: 0x17000C44 RID: 3140
		// (get) Token: 0x06002B8D RID: 11149 RVA: 0x0008E4EC File Offset: 0x0008C6EC
		// (set) Token: 0x06002B8E RID: 11150 RVA: 0x000854F7 File Offset: 0x000836F7
		[WebCategory("Layout")]
		[DefaultValue(-1)]
		[WebSysDescription("CheckBoxList_CellSpacing")]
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

		// Token: 0x17000C45 RID: 3141
		// (get) Token: 0x06002B8F RID: 11151 RVA: 0x000098C3 File Offset: 0x00007AC3
		internal override bool IsMultiSelectInternal
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000C46 RID: 3142
		// (get) Token: 0x06002B90 RID: 11152 RVA: 0x0008E508 File Offset: 0x0008C708
		// (set) Token: 0x06002B91 RID: 11153 RVA: 0x00087591 File Offset: 0x00085791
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

		// Token: 0x17000C47 RID: 3143
		// (get) Token: 0x06002B92 RID: 11154 RVA: 0x0008E534 File Offset: 0x0008C734
		// (set) Token: 0x06002B93 RID: 11155 RVA: 0x0008E55D File Offset: 0x0008C75D
		[WebCategory("Layout")]
		[DefaultValue(0)]
		[WebSysDescription("CheckBoxList_RepeatColumns")]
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

		// Token: 0x17000C48 RID: 3144
		// (get) Token: 0x06002B94 RID: 11156 RVA: 0x0008E584 File Offset: 0x0008C784
		// (set) Token: 0x06002B95 RID: 11157 RVA: 0x0008E5AD File Offset: 0x0008C7AD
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

		// Token: 0x17000C49 RID: 3145
		// (get) Token: 0x06002B96 RID: 11158 RVA: 0x0008E5D8 File Offset: 0x0008C7D8
		// (set) Token: 0x06002B97 RID: 11159 RVA: 0x0008E601 File Offset: 0x0008C801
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

		// Token: 0x17000C4A RID: 3146
		// (get) Token: 0x06002B98 RID: 11160 RVA: 0x0008E620 File Offset: 0x0008C820
		// (set) Token: 0x06002B99 RID: 11161 RVA: 0x0008D8AD File Offset: 0x0008BAAD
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

		// Token: 0x06002B9A RID: 11162 RVA: 0x0008E649 File Offset: 0x0008C849
		protected override Style CreateControlStyle()
		{
			return new TableStyle(this.ViewState);
		}

		// Token: 0x06002B9B RID: 11163 RVA: 0x00004441 File Offset: 0x00002641
		protected override Control FindControl(string id, int pathOffset)
		{
			return this;
		}

		// Token: 0x06002B9C RID: 11164 RVA: 0x0008E656 File Offset: 0x0008C856
		protected internal override void OnInit(EventArgs e)
		{
			base.OnInit(e);
			if (!base.DesignMode && !string.IsNullOrEmpty(this.ItemType))
			{
				DataBoundControlHelper.EnableDynamicData(this, this.ItemType);
			}
		}

		// Token: 0x06002B9D RID: 11165 RVA: 0x0008E680 File Offset: 0x0008C880
		protected internal override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			this._controlToRepeat.AutoPostBack = this.AutoPostBack;
			this._controlToRepeat.CausesValidation = this.CausesValidation;
			this._controlToRepeat.ValidationGroup = this.ValidationGroup;
			if (this.Page != null)
			{
				for (int i = 0; i < this.Items.Count; i++)
				{
					ListControl.SetControlToRepeatID(this, this._controlToRepeat, i);
					this.Page.RegisterRequiresPostBack(this._controlToRepeat);
				}
			}
		}

		// Token: 0x06002B9E RID: 11166 RVA: 0x0008E704 File Offset: 0x0008C904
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
			this._controlToRepeat.TextAlign = this.TextAlign;
			this._controlToRepeat.TabIndex = tabIndex;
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
			this._oldAccessKey = this.AccessKey;
			this.AccessKey = string.Empty;
			repeatInfo.RenderRepeater(writer, this, controlStyle, this);
			this.AccessKey = this._oldAccessKey;
			if (tabIndex != 0)
			{
				this.TabIndex = tabIndex;
			}
			if (flag)
			{
				this.ViewState.SetItemDirty("TabIndex", false);
			}
		}

		// Token: 0x06002B9F RID: 11167 RVA: 0x0008E866 File Offset: 0x0008CA66
		bool IPostBackDataHandler.LoadPostData(string postDataKey, NameValueCollection postCollection)
		{
			return this.LoadPostData(postDataKey, postCollection);
		}

		// Token: 0x06002BA0 RID: 11168 RVA: 0x0008E870 File Offset: 0x0008CA70
		protected virtual bool LoadPostData(string postDataKey, NameValueCollection postCollection)
		{
			if (!base.IsEnabled)
			{
				return false;
			}
			string text = postDataKey.Substring(this.UniqueID.Length + 1);
			int num = text.LastIndexOf('_');
			if (num != -1)
			{
				text = text.Substring(num + 1);
			}
			int num2 = int.Parse(text, CultureInfo.InvariantCulture);
			base.EnsureDataBoundInLoadPostData();
			if (num2 >= 0 && num2 < this.Items.Count)
			{
				ListItem listItem = this.Items[num2];
				if (!listItem.Enabled)
				{
					return false;
				}
				bool flag = postCollection[postDataKey] != null;
				if (listItem.Selected != flag)
				{
					listItem.Selected = flag;
					if (!this._hasNotifiedOfChange)
					{
						this._hasNotifiedOfChange = true;
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x06002BA1 RID: 11169 RVA: 0x0008E91D File Offset: 0x0008CB1D
		void IPostBackDataHandler.RaisePostDataChangedEvent()
		{
			this.RaisePostDataChangedEvent();
		}

		// Token: 0x06002BA2 RID: 11170 RVA: 0x0008E928 File Offset: 0x0008CB28
		protected virtual void RaisePostDataChangedEvent()
		{
			if (this.AutoPostBack && !this.Page.IsPostBackEventControlRegistered)
			{
				this.Page.AutoPostBackControl = this;
				if (this.CausesValidation)
				{
					this.Page.Validate(this.ValidationGroup);
				}
			}
			this.OnSelectedIndexChanged(EventArgs.Empty);
		}

		// Token: 0x17000C4B RID: 3147
		// (get) Token: 0x06002BA3 RID: 11171 RVA: 0x0008E97A File Offset: 0x0008CB7A
		bool IRepeatInfoUser.HasFooter
		{
			get
			{
				return this.HasFooter;
			}
		}

		// Token: 0x17000C4C RID: 3148
		// (get) Token: 0x06002BA4 RID: 11172 RVA: 0x0000782E File Offset: 0x00005A2E
		protected virtual bool HasFooter
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000C4D RID: 3149
		// (get) Token: 0x06002BA5 RID: 11173 RVA: 0x0008E982 File Offset: 0x0008CB82
		bool IRepeatInfoUser.HasHeader
		{
			get
			{
				return this.HasHeader;
			}
		}

		// Token: 0x17000C4E RID: 3150
		// (get) Token: 0x06002BA6 RID: 11174 RVA: 0x0000782E File Offset: 0x00005A2E
		protected virtual bool HasHeader
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000C4F RID: 3151
		// (get) Token: 0x06002BA7 RID: 11175 RVA: 0x0008E98A File Offset: 0x0008CB8A
		bool IRepeatInfoUser.HasSeparators
		{
			get
			{
				return this.HasSeparators;
			}
		}

		// Token: 0x17000C50 RID: 3152
		// (get) Token: 0x06002BA8 RID: 11176 RVA: 0x0000782E File Offset: 0x00005A2E
		protected virtual bool HasSeparators
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000C51 RID: 3153
		// (get) Token: 0x06002BA9 RID: 11177 RVA: 0x0008E992 File Offset: 0x0008CB92
		int IRepeatInfoUser.RepeatedItemCount
		{
			get
			{
				return this.RepeatedItemCount;
			}
		}

		// Token: 0x17000C52 RID: 3154
		// (get) Token: 0x06002BAA RID: 11178 RVA: 0x0008E99A File Offset: 0x0008CB9A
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

		// Token: 0x06002BAB RID: 11179 RVA: 0x0008E9B1 File Offset: 0x0008CBB1
		Style IRepeatInfoUser.GetItemStyle(ListItemType itemType, int repeatIndex)
		{
			return this.GetItemStyle(itemType, repeatIndex);
		}

		// Token: 0x06002BAC RID: 11180 RVA: 0x00002AA3 File Offset: 0x00000CA3
		protected virtual Style GetItemStyle(ListItemType itemType, int repeatIndex)
		{
			return null;
		}

		// Token: 0x06002BAD RID: 11181 RVA: 0x0008E9BB File Offset: 0x0008CBBB
		void IRepeatInfoUser.RenderItem(ListItemType itemType, int repeatIndex, RepeatInfo repeatInfo, HtmlTextWriter writer)
		{
			this.RenderItem(itemType, repeatIndex, repeatInfo, writer);
		}

		// Token: 0x06002BAE RID: 11182 RVA: 0x0008E9C8 File Offset: 0x0008CBC8
		protected virtual void RenderItem(ListItemType itemType, int repeatIndex, RepeatInfo repeatInfo, HtmlTextWriter writer)
		{
			if (repeatIndex == 0)
			{
				this._cachedIsEnabled = base.IsEnabled;
				this._cachedRegisterEnabled = (this.Page != null && base.IsEnabled && !base.SaveSelectedIndicesViewState);
			}
			ListItem listItem = this.Items[repeatIndex];
			this._controlToRepeat.Attributes.Clear();
			if (listItem.HasAttributes)
			{
				foreach (object obj in listItem.Attributes.Keys)
				{
					string key = (string)obj;
					this._controlToRepeat.Attributes[key] = listItem.Attributes[key];
				}
			}
			if (!string.IsNullOrEmpty(this._controlToRepeat.CssClass))
			{
				this._controlToRepeat.CssClass = "";
			}
			if (this.RenderingCompatibility >= VersionUtil.Framework40)
			{
				this._controlToRepeat.InputAttributes.Add("value", listItem.Value);
			}
			ListControl.SetControlToRepeatID(this, this._controlToRepeat, repeatIndex);
			this._controlToRepeat.Text = listItem.Text;
			this._controlToRepeat.Checked = listItem.Selected;
			this._controlToRepeat.Enabled = (this._cachedIsEnabled && listItem.Enabled);
			this._controlToRepeat.AccessKey = this._oldAccessKey;
			if (this._cachedRegisterEnabled && this._controlToRepeat.Enabled)
			{
				this.Page.RegisterEnabledControl(this._controlToRepeat);
			}
			this._controlToRepeat.RenderControl(writer);
		}

		// Token: 0x04001F15 RID: 7957
		private CheckBox _controlToRepeat;

		// Token: 0x04001F16 RID: 7958
		private string _oldAccessKey;

		// Token: 0x04001F17 RID: 7959
		private bool _hasNotifiedOfChange;

		// Token: 0x04001F18 RID: 7960
		private bool _cachedRegisterEnabled;

		// Token: 0x04001F19 RID: 7961
		private bool _cachedIsEnabled;
	}
}
