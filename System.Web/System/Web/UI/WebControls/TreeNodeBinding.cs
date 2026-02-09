using System;
using System.ComponentModel;
using System.Drawing.Design;

namespace System.Web.UI.WebControls
{
	// Token: 0x020004FA RID: 1274
	[DefaultProperty("TextField")]
	public sealed class TreeNodeBinding : IStateManager, ICloneable, IDataSourceViewSchemaAccessor
	{
		// Token: 0x1700129B RID: 4763
		// (get) Token: 0x06003FB5 RID: 16309 RVA: 0x000CDF64 File Offset: 0x000CC164
		// (set) Token: 0x06003FB6 RID: 16310 RVA: 0x000CDF91 File Offset: 0x000CC191
		[DefaultValue("")]
		[WebCategory("Data")]
		[WebSysDescription("Binding_DataMember")]
		public string DataMember
		{
			get
			{
				string text = (string)this.ViewState["DataMember"];
				if (text == null)
				{
					return string.Empty;
				}
				return text;
			}
			set
			{
				this.ViewState["DataMember"] = value;
			}
		}

		// Token: 0x1700129C RID: 4764
		// (get) Token: 0x06003FB7 RID: 16311 RVA: 0x000CDFA4 File Offset: 0x000CC1A4
		// (set) Token: 0x06003FB8 RID: 16312 RVA: 0x000CDFCD File Offset: 0x000CC1CD
		[DefaultValue(-1)]
		[TypeConverter("System.Web.UI.Design.WebControls.TreeNodeBindingDepthConverter, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
		[WebCategory("Data")]
		[WebSysDescription("TreeNodeBinding_Depth")]
		public int Depth
		{
			get
			{
				object obj = this.ViewState["Depth"];
				if (obj == null)
				{
					return -1;
				}
				return (int)obj;
			}
			set
			{
				this.ViewState["Depth"] = value;
			}
		}

		// Token: 0x1700129D RID: 4765
		// (get) Token: 0x06003FB9 RID: 16313 RVA: 0x000CDFE8 File Offset: 0x000CC1E8
		// (set) Token: 0x06003FBA RID: 16314 RVA: 0x000CE015 File Offset: 0x000CC215
		[DefaultValue("")]
		[Localizable(true)]
		[WebCategory("Databindings")]
		[WebSysDescription("TreeNodeBinding_FormatString")]
		public string FormatString
		{
			get
			{
				string text = (string)this.ViewState["FormatString"];
				if (text == null)
				{
					return string.Empty;
				}
				return text;
			}
			set
			{
				this.ViewState["FormatString"] = value;
			}
		}

		// Token: 0x1700129E RID: 4766
		// (get) Token: 0x06003FBB RID: 16315 RVA: 0x000CE028 File Offset: 0x000CC228
		// (set) Token: 0x06003FBC RID: 16316 RVA: 0x000CE055 File Offset: 0x000CC255
		[DefaultValue("")]
		[Localizable(true)]
		[WebCategory("DefaultProperties")]
		[WebSysDescription("TreeNodeBinding_ImageToolTip")]
		public string ImageToolTip
		{
			get
			{
				string text = (string)this.ViewState["ImageToolTip"];
				if (text == null)
				{
					return string.Empty;
				}
				return text;
			}
			set
			{
				this.ViewState["ImageToolTip"] = value;
			}
		}

		// Token: 0x1700129F RID: 4767
		// (get) Token: 0x06003FBD RID: 16317 RVA: 0x000CE068 File Offset: 0x000CC268
		// (set) Token: 0x06003FBE RID: 16318 RVA: 0x000CE095 File Offset: 0x000CC295
		[DefaultValue("")]
		[TypeConverter("System.Web.UI.Design.DataSourceViewSchemaConverter, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
		[WebSysDescription("TreeNodeBinding_ImageToolTipField")]
		[WebCategory("Databindings")]
		public string ImageToolTipField
		{
			get
			{
				string text = (string)this.ViewState["ImageToolTipField"];
				if (text == null)
				{
					return string.Empty;
				}
				return text;
			}
			set
			{
				this.ViewState["ImageToolTipField"] = value;
			}
		}

		// Token: 0x170012A0 RID: 4768
		// (get) Token: 0x06003FBF RID: 16319 RVA: 0x000CE0A8 File Offset: 0x000CC2A8
		// (set) Token: 0x06003FC0 RID: 16320 RVA: 0x000CE0D5 File Offset: 0x000CC2D5
		[DefaultValue("")]
		[Editor("System.Web.UI.Design.ImageUrlEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[UrlProperty]
		[WebCategory("DefaultProperties")]
		[WebSysDescription("TreeNodeBinding_ImageUrl")]
		public string ImageUrl
		{
			get
			{
				string text = (string)this.ViewState["ImageUrl"];
				if (text == null)
				{
					return string.Empty;
				}
				return text;
			}
			set
			{
				this.ViewState["ImageUrl"] = value;
			}
		}

		// Token: 0x170012A1 RID: 4769
		// (get) Token: 0x06003FC1 RID: 16321 RVA: 0x000CE0E8 File Offset: 0x000CC2E8
		// (set) Token: 0x06003FC2 RID: 16322 RVA: 0x000CE115 File Offset: 0x000CC315
		[DefaultValue("")]
		[TypeConverter("System.Web.UI.Design.DataSourceViewSchemaConverter, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
		[WebCategory("Databindings")]
		[WebSysDescription("TreeNodeBinding_ImageUrlField")]
		public string ImageUrlField
		{
			get
			{
				string text = (string)this.ViewState["ImageUrlField"];
				if (text == null)
				{
					return string.Empty;
				}
				return text;
			}
			set
			{
				this.ViewState["ImageUrlField"] = value;
			}
		}

		// Token: 0x170012A2 RID: 4770
		// (get) Token: 0x06003FC3 RID: 16323 RVA: 0x000CE128 File Offset: 0x000CC328
		// (set) Token: 0x06003FC4 RID: 16324 RVA: 0x000CE155 File Offset: 0x000CC355
		[DefaultValue("")]
		[Editor("System.Web.UI.Design.UrlEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[UrlProperty]
		[WebCategory("DefaultProperties")]
		[WebSysDescription("TreeNodeBinding_NavigateUrl")]
		public string NavigateUrl
		{
			get
			{
				string text = (string)this.ViewState["NavigateUrl"];
				if (text == null)
				{
					return string.Empty;
				}
				return text;
			}
			set
			{
				this.ViewState["NavigateUrl"] = value;
			}
		}

		// Token: 0x170012A3 RID: 4771
		// (get) Token: 0x06003FC5 RID: 16325 RVA: 0x000CE168 File Offset: 0x000CC368
		// (set) Token: 0x06003FC6 RID: 16326 RVA: 0x000CE195 File Offset: 0x000CC395
		[DefaultValue("")]
		[TypeConverter("System.Web.UI.Design.DataSourceViewSchemaConverter, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
		[WebCategory("Databindings")]
		[WebSysDescription("TreeNodeBinding_NavigateUrlField")]
		public string NavigateUrlField
		{
			get
			{
				string text = (string)this.ViewState["NavigateUrlField"];
				if (text == null)
				{
					return string.Empty;
				}
				return text;
			}
			set
			{
				this.ViewState["NavigateUrlField"] = value;
			}
		}

		// Token: 0x170012A4 RID: 4772
		// (get) Token: 0x06003FC7 RID: 16327 RVA: 0x000CE1A8 File Offset: 0x000CC3A8
		// (set) Token: 0x06003FC8 RID: 16328 RVA: 0x000CE1D1 File Offset: 0x000CC3D1
		[DefaultValue(false)]
		[WebCategory("DefaultProperties")]
		[WebSysDescription("TreeNodeBinding_PopulateOnDemand")]
		public bool PopulateOnDemand
		{
			get
			{
				object obj = this.ViewState["PopulateOnDemand"];
				return obj != null && (bool)obj;
			}
			set
			{
				this.ViewState["PopulateOnDemand"] = value;
			}
		}

		// Token: 0x170012A5 RID: 4773
		// (get) Token: 0x06003FC9 RID: 16329 RVA: 0x000CE1EC File Offset: 0x000CC3EC
		// (set) Token: 0x06003FCA RID: 16330 RVA: 0x000CE215 File Offset: 0x000CC415
		[DefaultValue(TreeNodeSelectAction.Select)]
		[WebCategory("DefaultProperties")]
		[WebSysDescription("TreeNodeBinding_SelectAction")]
		public TreeNodeSelectAction SelectAction
		{
			get
			{
				object obj = this.ViewState["SelectAction"];
				if (obj == null)
				{
					return TreeNodeSelectAction.Select;
				}
				return (TreeNodeSelectAction)obj;
			}
			set
			{
				this.ViewState["SelectAction"] = value;
			}
		}

		// Token: 0x170012A6 RID: 4774
		// (get) Token: 0x06003FCB RID: 16331 RVA: 0x000CE230 File Offset: 0x000CC430
		// (set) Token: 0x06003FCC RID: 16332 RVA: 0x000CE261 File Offset: 0x000CC461
		[DefaultValue(typeof(bool?), "")]
		[WebCategory("DefaultProperties")]
		[WebSysDescription("TreeNodeBinding_ShowCheckBox")]
		public bool? ShowCheckBox
		{
			get
			{
				object obj = this.ViewState["ShowCheckBox"];
				if (obj == null)
				{
					return null;
				}
				return (bool?)obj;
			}
			set
			{
				this.ViewState["ShowCheckBox"] = value;
			}
		}

		// Token: 0x170012A7 RID: 4775
		// (get) Token: 0x06003FCD RID: 16333 RVA: 0x000CE27C File Offset: 0x000CC47C
		// (set) Token: 0x06003FCE RID: 16334 RVA: 0x000CE2A9 File Offset: 0x000CC4A9
		[DefaultValue("")]
		[WebCategory("DefaultProperties")]
		[WebSysDescription("TreeNodeBinding_Target")]
		public string Target
		{
			get
			{
				string text = (string)this.ViewState["Target"];
				if (text == null)
				{
					return string.Empty;
				}
				return text;
			}
			set
			{
				this.ViewState["Target"] = value;
			}
		}

		// Token: 0x170012A8 RID: 4776
		// (get) Token: 0x06003FCF RID: 16335 RVA: 0x000CE2BC File Offset: 0x000CC4BC
		// (set) Token: 0x06003FD0 RID: 16336 RVA: 0x000CE2E9 File Offset: 0x000CC4E9
		[DefaultValue("")]
		[TypeConverter("System.Web.UI.Design.DataSourceViewSchemaConverter, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
		[WebCategory("Databindings")]
		[WebSysDescription("TreeNodeBinding_TargetField")]
		public string TargetField
		{
			get
			{
				string text = (string)this.ViewState["TargetField"];
				if (text == null)
				{
					return string.Empty;
				}
				return text;
			}
			set
			{
				this.ViewState["TargetField"] = value;
			}
		}

		// Token: 0x170012A9 RID: 4777
		// (get) Token: 0x06003FD1 RID: 16337 RVA: 0x000CE2FC File Offset: 0x000CC4FC
		// (set) Token: 0x06003FD2 RID: 16338 RVA: 0x000CE342 File Offset: 0x000CC542
		[DefaultValue("")]
		[Localizable(true)]
		[WebCategory("DefaultProperties")]
		[WebSysDescription("TreeNodeBinding_Text")]
		public string Text
		{
			get
			{
				string text = (string)this.ViewState["Text"];
				if (text == null)
				{
					text = (string)this.ViewState["Value"];
					if (text == null)
					{
						return string.Empty;
					}
				}
				return text;
			}
			set
			{
				this.ViewState["Text"] = value;
			}
		}

		// Token: 0x170012AA RID: 4778
		// (get) Token: 0x06003FD3 RID: 16339 RVA: 0x000CE358 File Offset: 0x000CC558
		// (set) Token: 0x06003FD4 RID: 16340 RVA: 0x000CE385 File Offset: 0x000CC585
		[DefaultValue("")]
		[TypeConverter("System.Web.UI.Design.DataSourceViewSchemaConverter, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
		[WebCategory("Databindings")]
		[WebSysDescription("TreeNodeBinding_TextField")]
		public string TextField
		{
			get
			{
				string text = (string)this.ViewState["TextField"];
				if (text == null)
				{
					return string.Empty;
				}
				return text;
			}
			set
			{
				this.ViewState["TextField"] = value;
			}
		}

		// Token: 0x170012AB RID: 4779
		// (get) Token: 0x06003FD5 RID: 16341 RVA: 0x000CE398 File Offset: 0x000CC598
		// (set) Token: 0x06003FD6 RID: 16342 RVA: 0x000CE3C5 File Offset: 0x000CC5C5
		[DefaultValue("")]
		[Localizable(true)]
		[WebCategory("DefaultProperties")]
		[WebSysDescription("TreeNodeBinding_ToolTip")]
		public string ToolTip
		{
			get
			{
				string text = (string)this.ViewState["ToolTip"];
				if (text == null)
				{
					return string.Empty;
				}
				return text;
			}
			set
			{
				this.ViewState["ToolTip"] = value;
			}
		}

		// Token: 0x170012AC RID: 4780
		// (get) Token: 0x06003FD7 RID: 16343 RVA: 0x000CE3D8 File Offset: 0x000CC5D8
		// (set) Token: 0x06003FD8 RID: 16344 RVA: 0x000CE405 File Offset: 0x000CC605
		[DefaultValue("")]
		[TypeConverter("System.Web.UI.Design.DataSourceViewSchemaConverter, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
		[WebCategory("Databindings")]
		[WebSysDescription("TreeNodeBinding_ToolTipField")]
		public string ToolTipField
		{
			get
			{
				string text = (string)this.ViewState["ToolTipField"];
				if (text == null)
				{
					return string.Empty;
				}
				return text;
			}
			set
			{
				this.ViewState["ToolTipField"] = value;
			}
		}

		// Token: 0x170012AD RID: 4781
		// (get) Token: 0x06003FD9 RID: 16345 RVA: 0x000CE418 File Offset: 0x000CC618
		// (set) Token: 0x06003FDA RID: 16346 RVA: 0x000CE45E File Offset: 0x000CC65E
		[DefaultValue("")]
		[Localizable(true)]
		[WebCategory("DefaultProperties")]
		[WebSysDescription("TreeNodeBinding_Value")]
		public string Value
		{
			get
			{
				string text = (string)this.ViewState["Value"];
				if (text == null)
				{
					text = (string)this.ViewState["Text"];
					if (text == null)
					{
						return string.Empty;
					}
				}
				return text;
			}
			set
			{
				this.ViewState["Value"] = value;
			}
		}

		// Token: 0x170012AE RID: 4782
		// (get) Token: 0x06003FDB RID: 16347 RVA: 0x000CE474 File Offset: 0x000CC674
		// (set) Token: 0x06003FDC RID: 16348 RVA: 0x000CE4A1 File Offset: 0x000CC6A1
		[DefaultValue("")]
		[TypeConverter("System.Web.UI.Design.DataSourceViewSchemaConverter, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
		[WebCategory("Databindings")]
		[WebSysDescription("TreeNodeBinding_ValueField")]
		public string ValueField
		{
			get
			{
				string text = (string)this.ViewState["ValueField"];
				if (text == null)
				{
					return string.Empty;
				}
				return text;
			}
			set
			{
				this.ViewState["ValueField"] = value;
			}
		}

		// Token: 0x170012AF RID: 4783
		// (get) Token: 0x06003FDD RID: 16349 RVA: 0x000CE4B4 File Offset: 0x000CC6B4
		private StateBag ViewState
		{
			get
			{
				if (this._viewState == null)
				{
					this._viewState = new StateBag();
					if (this._isTrackingViewState)
					{
						((IStateManager)this._viewState).TrackViewState();
					}
				}
				return this._viewState;
			}
		}

		// Token: 0x06003FDE RID: 16350 RVA: 0x000CE4E2 File Offset: 0x000CC6E2
		internal void SetDirty()
		{
			this.ViewState.SetDirty(true);
		}

		// Token: 0x06003FDF RID: 16351 RVA: 0x000CE4F0 File Offset: 0x000CC6F0
		public override string ToString()
		{
			if (!string.IsNullOrEmpty(this.DataMember))
			{
				return this.DataMember;
			}
			return SR.GetString("TreeNodeBinding_EmptyBindingText");
		}

		// Token: 0x06003FE0 RID: 16352 RVA: 0x000CE510 File Offset: 0x000CC710
		object ICloneable.Clone()
		{
			return new TreeNodeBinding
			{
				DataMember = this.DataMember,
				Depth = this.Depth,
				FormatString = this.FormatString,
				ImageToolTip = this.ImageToolTip,
				ImageToolTipField = this.ImageToolTipField,
				ImageUrl = this.ImageUrl,
				ImageUrlField = this.ImageUrlField,
				NavigateUrl = this.NavigateUrl,
				NavigateUrlField = this.NavigateUrlField,
				PopulateOnDemand = this.PopulateOnDemand,
				SelectAction = this.SelectAction,
				ShowCheckBox = this.ShowCheckBox,
				Target = this.Target,
				TargetField = this.TargetField,
				Text = this.Text,
				TextField = this.TextField,
				ToolTip = this.ToolTip,
				ToolTipField = this.ToolTipField,
				Value = this.Value,
				ValueField = this.ValueField
			};
		}

		// Token: 0x170012B0 RID: 4784
		// (get) Token: 0x06003FE1 RID: 16353 RVA: 0x000CE614 File Offset: 0x000CC814
		bool IStateManager.IsTrackingViewState
		{
			get
			{
				return this._isTrackingViewState;
			}
		}

		// Token: 0x06003FE2 RID: 16354 RVA: 0x000CE61C File Offset: 0x000CC81C
		void IStateManager.LoadViewState(object state)
		{
			if (state != null)
			{
				((IStateManager)this.ViewState).LoadViewState(state);
			}
		}

		// Token: 0x06003FE3 RID: 16355 RVA: 0x000CE62D File Offset: 0x000CC82D
		object IStateManager.SaveViewState()
		{
			if (this._viewState != null)
			{
				return ((IStateManager)this._viewState).SaveViewState();
			}
			return null;
		}

		// Token: 0x06003FE4 RID: 16356 RVA: 0x000CE644 File Offset: 0x000CC844
		void IStateManager.TrackViewState()
		{
			this._isTrackingViewState = true;
			if (this._viewState != null)
			{
				((IStateManager)this._viewState).TrackViewState();
			}
		}

		// Token: 0x170012B1 RID: 4785
		// (get) Token: 0x06003FE5 RID: 16357 RVA: 0x000CE660 File Offset: 0x000CC860
		// (set) Token: 0x06003FE6 RID: 16358 RVA: 0x000CE672 File Offset: 0x000CC872
		object IDataSourceViewSchemaAccessor.DataSourceViewSchema
		{
			get
			{
				return this.ViewState["IDataSourceViewSchemaAccessor.DataSourceViewSchema"];
			}
			set
			{
				this.ViewState["IDataSourceViewSchemaAccessor.DataSourceViewSchema"] = value;
			}
		}

		// Token: 0x0400245E RID: 9310
		private bool _isTrackingViewState;

		// Token: 0x0400245F RID: 9311
		private StateBag _viewState;
	}
}
