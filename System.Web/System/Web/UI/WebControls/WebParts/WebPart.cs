using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing.Design;

namespace System.Web.UI.WebControls.WebParts
{
	// Token: 0x02000576 RID: 1398
	[Designer("System.Web.UI.Design.WebControls.WebParts.WebPartDesigner, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	public abstract class WebPart : Part, IWebPart, IWebActionable, IWebEditable
	{
		// Token: 0x060046D9 RID: 18137 RVA: 0x000E9FA0 File Offset: 0x000E81A0
		protected WebPart()
		{
			this._allowClose = true;
			this._allowConnect = true;
			this._allowEdit = true;
			this._allowHide = true;
			this._allowMinimize = true;
			this._allowZoneChange = true;
			this._chromeState = PartChromeState.Normal;
			this._exportMode = WebPartExportMode.None;
			this._helpMode = WebPartHelpMode.Navigate;
			this._isStatic = true;
			this._isStandalone = true;
		}

		// Token: 0x170014D2 RID: 5330
		// (get) Token: 0x060046DA RID: 18138 RVA: 0x000EA000 File Offset: 0x000E8200
		// (set) Token: 0x060046DB RID: 18139 RVA: 0x000EA008 File Offset: 0x000E8208
		[DefaultValue(true)]
		[Personalizable(PersonalizationScope.Shared)]
		[Themeable(false)]
		[WebCategory("WebPartBehavior")]
		[WebSysDescription("WebPart_AllowClose")]
		public virtual bool AllowClose
		{
			get
			{
				return this._allowClose;
			}
			set
			{
				this._allowClose = value;
			}
		}

		// Token: 0x170014D3 RID: 5331
		// (get) Token: 0x060046DC RID: 18140 RVA: 0x000EA011 File Offset: 0x000E8211
		// (set) Token: 0x060046DD RID: 18141 RVA: 0x000EA019 File Offset: 0x000E8219
		[DefaultValue(true)]
		[Personalizable(PersonalizationScope.Shared)]
		[Themeable(false)]
		[WebCategory("WebPartBehavior")]
		[WebSysDescription("WebPart_AllowConnect")]
		public virtual bool AllowConnect
		{
			get
			{
				return this._allowConnect;
			}
			set
			{
				this._allowConnect = value;
			}
		}

		// Token: 0x170014D4 RID: 5332
		// (get) Token: 0x060046DE RID: 18142 RVA: 0x000EA022 File Offset: 0x000E8222
		// (set) Token: 0x060046DF RID: 18143 RVA: 0x000EA02A File Offset: 0x000E822A
		[DefaultValue(true)]
		[Personalizable(PersonalizationScope.Shared)]
		[Themeable(false)]
		[WebCategory("WebPartBehavior")]
		[WebSysDescription("WebPart_AllowEdit")]
		public virtual bool AllowEdit
		{
			get
			{
				return this._allowEdit;
			}
			set
			{
				this._allowEdit = value;
			}
		}

		// Token: 0x170014D5 RID: 5333
		// (get) Token: 0x060046E0 RID: 18144 RVA: 0x000EA033 File Offset: 0x000E8233
		// (set) Token: 0x060046E1 RID: 18145 RVA: 0x000EA03B File Offset: 0x000E823B
		[DefaultValue(true)]
		[Personalizable(PersonalizationScope.Shared)]
		[Themeable(false)]
		[WebCategory("WebPartBehavior")]
		[WebSysDescription("WebPart_AllowHide")]
		public virtual bool AllowHide
		{
			get
			{
				return this._allowHide;
			}
			set
			{
				this._allowHide = value;
			}
		}

		// Token: 0x170014D6 RID: 5334
		// (get) Token: 0x060046E2 RID: 18146 RVA: 0x000EA044 File Offset: 0x000E8244
		// (set) Token: 0x060046E3 RID: 18147 RVA: 0x000EA04C File Offset: 0x000E824C
		[DefaultValue(true)]
		[Personalizable(PersonalizationScope.Shared)]
		[Themeable(false)]
		[WebCategory("WebPartBehavior")]
		[WebSysDescription("WebPart_AllowMinimize")]
		public virtual bool AllowMinimize
		{
			get
			{
				return this._allowMinimize;
			}
			set
			{
				this._allowMinimize = value;
			}
		}

		// Token: 0x170014D7 RID: 5335
		// (get) Token: 0x060046E4 RID: 18148 RVA: 0x000EA055 File Offset: 0x000E8255
		// (set) Token: 0x060046E5 RID: 18149 RVA: 0x000EA05D File Offset: 0x000E825D
		[DefaultValue(true)]
		[Personalizable(PersonalizationScope.Shared)]
		[Themeable(false)]
		[WebCategory("WebPartBehavior")]
		[WebSysDescription("WebPart_AllowZoneChange")]
		public virtual bool AllowZoneChange
		{
			get
			{
				return this._allowZoneChange;
			}
			set
			{
				this._allowZoneChange = value;
			}
		}

		// Token: 0x170014D8 RID: 5336
		// (get) Token: 0x060046E6 RID: 18150 RVA: 0x000EA066 File Offset: 0x000E8266
		// (set) Token: 0x060046E7 RID: 18151 RVA: 0x000EA07C File Offset: 0x000E827C
		[DefaultValue("")]
		[Personalizable(PersonalizationScope.Shared)]
		[Themeable(false)]
		[WebCategory("WebPartBehavior")]
		[WebSysDescription("WebPart_AuthorizationFilter")]
		public virtual string AuthorizationFilter
		{
			get
			{
				if (this._authorizationFilter == null)
				{
					return string.Empty;
				}
				return this._authorizationFilter;
			}
			set
			{
				this._authorizationFilter = value;
			}
		}

		// Token: 0x170014D9 RID: 5337
		// (get) Token: 0x060046E8 RID: 18152 RVA: 0x000EA085 File Offset: 0x000E8285
		// (set) Token: 0x060046E9 RID: 18153 RVA: 0x000EA09B File Offset: 0x000E829B
		[DefaultValue("")]
		[Editor("System.Web.UI.Design.ImageUrlEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[UrlProperty]
		[WebCategory("WebPartAppearance")]
		[Personalizable(PersonalizationScope.Shared)]
		[WebSysDescription("WebPart_CatalogIconImageUrl")]
		public virtual string CatalogIconImageUrl
		{
			get
			{
				if (this._catalogIconImageUrl == null)
				{
					return string.Empty;
				}
				return this._catalogIconImageUrl;
			}
			set
			{
				if (CrossSiteScriptingValidation.IsDangerousUrl(value))
				{
					throw new ArgumentException(SR.GetString("WebPart_BadUrl", new object[]
					{
						value
					}), "value");
				}
				this._catalogIconImageUrl = value;
			}
		}

		// Token: 0x170014DA RID: 5338
		// (get) Token: 0x060046EA RID: 18154 RVA: 0x000EA0CB File Offset: 0x000E82CB
		// (set) Token: 0x060046EB RID: 18155 RVA: 0x000EA0D3 File Offset: 0x000E82D3
		[Personalizable]
		public override PartChromeState ChromeState
		{
			get
			{
				return this._chromeState;
			}
			set
			{
				if (value < PartChromeState.Normal || value > PartChromeState.Minimized)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this._chromeState = value;
			}
		}

		// Token: 0x170014DB RID: 5339
		// (get) Token: 0x060046EC RID: 18156 RVA: 0x000EA0EF File Offset: 0x000E82EF
		// (set) Token: 0x060046ED RID: 18157 RVA: 0x000EA0F7 File Offset: 0x000E82F7
		[Personalizable]
		public override PartChromeType ChromeType
		{
			get
			{
				return base.ChromeType;
			}
			set
			{
				base.ChromeType = value;
			}
		}

		// Token: 0x170014DC RID: 5340
		// (get) Token: 0x060046EE RID: 18158 RVA: 0x000EA100 File Offset: 0x000E8300
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public string ConnectErrorMessage
		{
			get
			{
				if (this._connectErrorMessage == null)
				{
					return string.Empty;
				}
				return this._connectErrorMessage;
			}
		}

		// Token: 0x170014DD RID: 5341
		// (get) Token: 0x060046EF RID: 18159 RVA: 0x000EA116 File Offset: 0x000E8316
		// (set) Token: 0x060046F0 RID: 18160 RVA: 0x000EA11E File Offset: 0x000E831E
		[Personalizable(PersonalizationScope.Shared)]
		public override string Description
		{
			get
			{
				return base.Description;
			}
			set
			{
				base.Description = value;
			}
		}

		// Token: 0x170014DE RID: 5342
		// (get) Token: 0x060046F1 RID: 18161 RVA: 0x000E1C78 File Offset: 0x000DFE78
		// (set) Token: 0x060046F2 RID: 18162 RVA: 0x000E1C80 File Offset: 0x000DFE80
		[Personalizable]
		public override ContentDirection Direction
		{
			get
			{
				return base.Direction;
			}
			set
			{
				base.Direction = value;
			}
		}

		// Token: 0x170014DF RID: 5343
		// (get) Token: 0x060046F3 RID: 18163 RVA: 0x000EA128 File Offset: 0x000E8328
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public string DisplayTitle
		{
			get
			{
				if (this._webPartManager != null)
				{
					return this._webPartManager.GetDisplayTitle(this);
				}
				string text = this.Title;
				if (string.IsNullOrEmpty(text))
				{
					text = SR.GetString("Part_Untitled");
				}
				return text;
			}
		}

		// Token: 0x170014E0 RID: 5344
		// (get) Token: 0x060046F4 RID: 18164 RVA: 0x000EA165 File Offset: 0x000E8365
		// (set) Token: 0x060046F5 RID: 18165 RVA: 0x000EA170 File Offset: 0x000E8370
		[DefaultValue(WebPartExportMode.None)]
		[Personalizable(PersonalizationScope.Shared)]
		[Themeable(false)]
		[WebCategory("WebPartBehavior")]
		[WebSysDescription("WebPart_ExportMode")]
		public virtual WebPartExportMode ExportMode
		{
			get
			{
				return this._exportMode;
			}
			set
			{
				if (base.ControlState >= ControlState.Loaded && (this.WebPartManager == null || (this.WebPartManager.Personalization.Scope == PersonalizationScope.User && this.IsShared)))
				{
					throw new InvalidOperationException(SR.GetString("WebPart_CantSetExportMode"));
				}
				if (value < WebPartExportMode.None || value > WebPartExportMode.NonSensitiveData)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this._exportMode = value;
			}
		}

		// Token: 0x170014E1 RID: 5345
		// (get) Token: 0x060046F6 RID: 18166 RVA: 0x000EA1D2 File Offset: 0x000E83D2
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public bool HasUserData
		{
			get
			{
				return this._hasUserData;
			}
		}

		// Token: 0x170014E2 RID: 5346
		// (get) Token: 0x060046F7 RID: 18167 RVA: 0x000EA1DA File Offset: 0x000E83DA
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public bool HasSharedData
		{
			get
			{
				return this._hasSharedData;
			}
		}

		// Token: 0x170014E3 RID: 5347
		// (get) Token: 0x060046F8 RID: 18168 RVA: 0x000E1CA3 File Offset: 0x000DFEA3
		// (set) Token: 0x060046F9 RID: 18169 RVA: 0x000E1CAB File Offset: 0x000DFEAB
		[Personalizable]
		public override Unit Height
		{
			get
			{
				return base.Height;
			}
			set
			{
				base.Height = value;
			}
		}

		// Token: 0x170014E4 RID: 5348
		// (get) Token: 0x060046FA RID: 18170 RVA: 0x000EA1E2 File Offset: 0x000E83E2
		// (set) Token: 0x060046FB RID: 18171 RVA: 0x000EA1EA File Offset: 0x000E83EA
		[DefaultValue(WebPartHelpMode.Navigate)]
		[Personalizable(PersonalizationScope.Shared)]
		[Themeable(false)]
		[WebCategory("WebPartBehavior")]
		[WebSysDescription("WebPart_HelpMode")]
		public virtual WebPartHelpMode HelpMode
		{
			get
			{
				return this._helpMode;
			}
			set
			{
				if (value < WebPartHelpMode.Modal || value > WebPartHelpMode.Navigate)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this._helpMode = value;
			}
		}

		// Token: 0x170014E5 RID: 5349
		// (get) Token: 0x060046FC RID: 18172 RVA: 0x000EA206 File Offset: 0x000E8406
		// (set) Token: 0x060046FD RID: 18173 RVA: 0x000EA21C File Offset: 0x000E841C
		[DefaultValue("")]
		[Editor("System.Web.UI.Design.UrlEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[UrlProperty]
		[Personalizable(PersonalizationScope.Shared)]
		[Themeable(false)]
		[WebCategory("WebPartBehavior")]
		[WebSysDescription("WebPart_HelpUrl")]
		public virtual string HelpUrl
		{
			get
			{
				if (this._helpUrl == null)
				{
					return string.Empty;
				}
				return this._helpUrl;
			}
			set
			{
				if (CrossSiteScriptingValidation.IsDangerousUrl(value))
				{
					throw new ArgumentException(SR.GetString("WebPart_BadUrl", new object[]
					{
						value
					}), "value");
				}
				this._helpUrl = value;
			}
		}

		// Token: 0x170014E6 RID: 5350
		// (get) Token: 0x060046FE RID: 18174 RVA: 0x000EA24C File Offset: 0x000E844C
		// (set) Token: 0x060046FF RID: 18175 RVA: 0x000EA254 File Offset: 0x000E8454
		[DefaultValue(false)]
		[Personalizable]
		[Themeable(false)]
		[WebCategory("WebPartAppearance")]
		[WebSysDescription("WebPart_Hidden")]
		public virtual bool Hidden
		{
			get
			{
				return this._hidden;
			}
			set
			{
				this._hidden = value;
			}
		}

		// Token: 0x170014E7 RID: 5351
		// (get) Token: 0x06004700 RID: 18176 RVA: 0x000EA25D File Offset: 0x000E845D
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public bool IsClosed
		{
			get
			{
				return this._isClosed;
			}
		}

		// Token: 0x170014E8 RID: 5352
		// (get) Token: 0x06004701 RID: 18177 RVA: 0x000EA265 File Offset: 0x000E8465
		internal bool IsOrphaned
		{
			get
			{
				return this.Zone == null && !this.IsClosed;
			}
		}

		// Token: 0x170014E9 RID: 5353
		// (get) Token: 0x06004702 RID: 18178 RVA: 0x000EA27A File Offset: 0x000E847A
		// (set) Token: 0x06004703 RID: 18179 RVA: 0x000EA295 File Offset: 0x000E8495
		[Localizable(true)]
		[WebCategory("WebPartAppearance")]
		[WebSysDefaultValue("WebPart_DefaultImportErrorMessage")]
		[Personalizable(PersonalizationScope.Shared)]
		[WebSysDescription("WebPart_ImportErrorMessage")]
		public virtual string ImportErrorMessage
		{
			get
			{
				if (this._importErrorMessage == null)
				{
					return SR.GetString("WebPart_DefaultImportErrorMessage");
				}
				return this._importErrorMessage;
			}
			set
			{
				this._importErrorMessage = value;
			}
		}

		// Token: 0x170014EA RID: 5354
		// (get) Token: 0x06004704 RID: 18180 RVA: 0x000EA29E File Offset: 0x000E849E
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public bool IsShared
		{
			get
			{
				return this._isShared;
			}
		}

		// Token: 0x170014EB RID: 5355
		// (get) Token: 0x06004705 RID: 18181 RVA: 0x000EA2A6 File Offset: 0x000E84A6
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public bool IsStandalone
		{
			get
			{
				return this._isStandalone;
			}
		}

		// Token: 0x170014EC RID: 5356
		// (get) Token: 0x06004706 RID: 18182 RVA: 0x000EA2AE File Offset: 0x000E84AE
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public bool IsStatic
		{
			get
			{
				return this._isStatic;
			}
		}

		// Token: 0x170014ED RID: 5357
		// (get) Token: 0x06004707 RID: 18183 RVA: 0x00028862 File Offset: 0x00026A62
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Localizable(true)]
		public virtual string Subtitle
		{
			get
			{
				return string.Empty;
			}
		}

		// Token: 0x170014EE RID: 5358
		// (get) Token: 0x06004708 RID: 18184 RVA: 0x000EA2B6 File Offset: 0x000E84B6
		// (set) Token: 0x06004709 RID: 18185 RVA: 0x000EA2BE File Offset: 0x000E84BE
		[Personalizable]
		public override string Title
		{
			get
			{
				return base.Title;
			}
			set
			{
				base.Title = value;
			}
		}

		// Token: 0x170014EF RID: 5359
		// (get) Token: 0x0600470A RID: 18186 RVA: 0x000EA2C7 File Offset: 0x000E84C7
		internal string TitleBarID
		{
			get
			{
				return "WebPartTitle_" + this.ID;
			}
		}

		// Token: 0x170014F0 RID: 5360
		// (get) Token: 0x0600470B RID: 18187 RVA: 0x000EA2D9 File Offset: 0x000E84D9
		// (set) Token: 0x0600470C RID: 18188 RVA: 0x000EA2EF File Offset: 0x000E84EF
		[DefaultValue("")]
		[Editor("System.Web.UI.Design.ImageUrlEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[UrlProperty]
		[WebCategory("WebPartAppearance")]
		[Personalizable(PersonalizationScope.Shared)]
		[WebSysDescription("WebPart_TitleIconImageUrl")]
		public virtual string TitleIconImageUrl
		{
			get
			{
				if (this._titleIconImageUrl == null)
				{
					return string.Empty;
				}
				return this._titleIconImageUrl;
			}
			set
			{
				if (CrossSiteScriptingValidation.IsDangerousUrl(value))
				{
					throw new ArgumentException(SR.GetString("WebPart_BadUrl", new object[]
					{
						value
					}), "value");
				}
				this._titleIconImageUrl = value;
			}
		}

		// Token: 0x170014F1 RID: 5361
		// (get) Token: 0x0600470D RID: 18189 RVA: 0x000EA31F File Offset: 0x000E851F
		// (set) Token: 0x0600470E RID: 18190 RVA: 0x000EA335 File Offset: 0x000E8535
		[DefaultValue("")]
		[Editor("System.Web.UI.Design.UrlEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[UrlProperty]
		[Personalizable(PersonalizationScope.Shared)]
		[Themeable(false)]
		[WebCategory("WebPartBehavior")]
		[WebSysDescription("WebPart_TitleUrl")]
		public virtual string TitleUrl
		{
			get
			{
				if (this._titleUrl == null)
				{
					return string.Empty;
				}
				return this._titleUrl;
			}
			set
			{
				if (CrossSiteScriptingValidation.IsDangerousUrl(value))
				{
					throw new ArgumentException(SR.GetString("WebPart_BadUrl", new object[]
					{
						value
					}), "value");
				}
				this._titleUrl = value;
			}
		}

		// Token: 0x170014F2 RID: 5362
		// (get) Token: 0x0600470F RID: 18191 RVA: 0x000EA365 File Offset: 0x000E8565
		internal Dictionary<ProviderConnectionPoint, int> TrackerCounter
		{
			get
			{
				if (this._trackerCounter == null)
				{
					this._trackerCounter = new Dictionary<ProviderConnectionPoint, int>();
				}
				return this._trackerCounter;
			}
		}

		// Token: 0x170014F3 RID: 5363
		// (get) Token: 0x06004710 RID: 18192 RVA: 0x000EA380 File Offset: 0x000E8580
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public virtual WebPartVerbCollection Verbs
		{
			get
			{
				return WebPartVerbCollection.Empty;
			}
		}

		// Token: 0x170014F4 RID: 5364
		// (get) Token: 0x06004711 RID: 18193 RVA: 0x00004441 File Offset: 0x00002641
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public virtual object WebBrowsableObject
		{
			get
			{
				return this;
			}
		}

		// Token: 0x170014F5 RID: 5365
		// (get) Token: 0x06004712 RID: 18194 RVA: 0x000EA387 File Offset: 0x000E8587
		protected WebPartManager WebPartManager
		{
			get
			{
				return this._webPartManager;
			}
		}

		// Token: 0x170014F6 RID: 5366
		// (get) Token: 0x06004713 RID: 18195 RVA: 0x000EA38F File Offset: 0x000E858F
		internal string WholePartID
		{
			get
			{
				return "WebPart_" + this.ID;
			}
		}

		// Token: 0x170014F7 RID: 5367
		// (get) Token: 0x06004714 RID: 18196 RVA: 0x000E1CF8 File Offset: 0x000DFEF8
		// (set) Token: 0x06004715 RID: 18197 RVA: 0x000E1D00 File Offset: 0x000DFF00
		[Personalizable]
		public override Unit Width
		{
			get
			{
				return base.Width;
			}
			set
			{
				base.Width = value;
			}
		}

		// Token: 0x170014F8 RID: 5368
		// (get) Token: 0x06004716 RID: 18198 RVA: 0x000EA3A4 File Offset: 0x000E85A4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public WebPartZoneBase Zone
		{
			get
			{
				if (this._zone == null)
				{
					string zoneID = this.ZoneID;
					if (!string.IsNullOrEmpty(zoneID) && this.WebPartManager != null)
					{
						WebPartZoneCollection zones = this.WebPartManager.Zones;
						if (zones != null)
						{
							this._zone = zones[zoneID];
						}
					}
				}
				return this._zone;
			}
		}

		// Token: 0x170014F9 RID: 5369
		// (get) Token: 0x06004717 RID: 18199 RVA: 0x000EA3F2 File Offset: 0x000E85F2
		// (set) Token: 0x06004718 RID: 18200 RVA: 0x000EA3FA File Offset: 0x000E85FA
		internal string ZoneID
		{
			get
			{
				return this._zoneID;
			}
			set
			{
				if (this.ZoneID != value)
				{
					this._zoneID = value;
					this._zone = null;
				}
			}
		}

		// Token: 0x170014FA RID: 5370
		// (get) Token: 0x06004719 RID: 18201 RVA: 0x000EA418 File Offset: 0x000E8618
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public int ZoneIndex
		{
			get
			{
				return this._zoneIndex;
			}
		}

		// Token: 0x0600471A RID: 18202 RVA: 0x000EA420 File Offset: 0x000E8620
		public virtual EditorPartCollection CreateEditorParts()
		{
			return EditorPartCollection.Empty;
		}

		// Token: 0x0600471B RID: 18203 RVA: 0x00003A85 File Offset: 0x00001C85
		protected internal virtual void OnClosing(EventArgs e)
		{
		}

		// Token: 0x0600471C RID: 18204 RVA: 0x00003A85 File Offset: 0x00001C85
		protected internal virtual void OnConnectModeChanged(EventArgs e)
		{
		}

		// Token: 0x0600471D RID: 18205 RVA: 0x00003A85 File Offset: 0x00001C85
		protected internal virtual void OnDeleting(EventArgs e)
		{
		}

		// Token: 0x0600471E RID: 18206 RVA: 0x00003A85 File Offset: 0x00001C85
		protected internal virtual void OnEditModeChanged(EventArgs e)
		{
		}

		// Token: 0x0600471F RID: 18207 RVA: 0x000EA428 File Offset: 0x000E8628
		internal override void PreRenderRecursiveInternal()
		{
			if (this.IsStandalone)
			{
				if (this.Hidden)
				{
					throw new InvalidOperationException(SR.GetString("WebPart_NotStandalone", new object[]
					{
						"Hidden",
						this.ID
					}));
				}
			}
			else if (!this.Visible)
			{
				throw new InvalidOperationException(SR.GetString("WebPart_OnlyStandalone", new object[]
				{
					"Visible",
					this.ID
				}));
			}
			base.PreRenderRecursiveInternal();
		}

		// Token: 0x06004720 RID: 18208 RVA: 0x000EA4A1 File Offset: 0x000E86A1
		internal void SetConnectErrorMessage(string connectErrorMessage)
		{
			if (string.IsNullOrEmpty(this._connectErrorMessage))
			{
				this._connectErrorMessage = connectErrorMessage;
			}
		}

		// Token: 0x06004721 RID: 18209 RVA: 0x000EA4B7 File Offset: 0x000E86B7
		internal void SetHasUserData(bool hasUserData)
		{
			this._hasUserData = hasUserData;
		}

		// Token: 0x06004722 RID: 18210 RVA: 0x000EA4C0 File Offset: 0x000E86C0
		internal void SetHasSharedData(bool hasSharedData)
		{
			this._hasSharedData = hasSharedData;
		}

		// Token: 0x06004723 RID: 18211 RVA: 0x000EA4C9 File Offset: 0x000E86C9
		internal void SetIsClosed(bool isClosed)
		{
			this._isClosed = isClosed;
		}

		// Token: 0x06004724 RID: 18212 RVA: 0x000EA4D2 File Offset: 0x000E86D2
		internal void SetIsShared(bool isShared)
		{
			this._isShared = isShared;
		}

		// Token: 0x06004725 RID: 18213 RVA: 0x000EA4DB File Offset: 0x000E86DB
		internal void SetIsStandalone(bool isStandalone)
		{
			this._isStandalone = isStandalone;
		}

		// Token: 0x06004726 RID: 18214 RVA: 0x000EA4E4 File Offset: 0x000E86E4
		internal void SetIsStatic(bool isStatic)
		{
			this._isStatic = isStatic;
		}

		// Token: 0x06004727 RID: 18215 RVA: 0x000EA4ED File Offset: 0x000E86ED
		protected void SetPersonalizationDirty()
		{
			if (this.WebPartManager == null)
			{
				throw new InvalidOperationException(SR.GetString("WebPartManagerRequired"));
			}
			this.WebPartManager.Personalization.SetDirty(this);
		}

		// Token: 0x06004728 RID: 18216 RVA: 0x000EA518 File Offset: 0x000E8718
		public static void SetPersonalizationDirty(Control control)
		{
			if (control == null)
			{
				throw new ArgumentNullException("control");
			}
			if (control.Page == null)
			{
				throw new ArgumentException(SR.GetString("PropertyCannotBeNull", new object[]
				{
					"Page"
				}), "control");
			}
			WebPartManager currentWebPartManager = WebPartManager.GetCurrentWebPartManager(control.Page);
			if (currentWebPartManager == null)
			{
				throw new InvalidOperationException(SR.GetString("WebPartManagerRequired"));
			}
			WebPart genericWebPart = currentWebPartManager.GetGenericWebPart(control);
			if (genericWebPart == null)
			{
				throw new ArgumentException(SR.GetString("WebPart_NonWebPart"), "control");
			}
			genericWebPart.SetPersonalizationDirty();
		}

		// Token: 0x06004729 RID: 18217 RVA: 0x000EA5A3 File Offset: 0x000E87A3
		internal void SetWebPartManager(WebPartManager webPartManager)
		{
			this._webPartManager = webPartManager;
		}

		// Token: 0x0600472A RID: 18218 RVA: 0x000EA5AC File Offset: 0x000E87AC
		internal void SetZoneIndex(int zoneIndex)
		{
			if (zoneIndex < 0)
			{
				throw new ArgumentOutOfRangeException("zoneIndex");
			}
			this._zoneIndex = zoneIndex;
		}

		// Token: 0x0600472B RID: 18219 RVA: 0x000EA5C4 File Offset: 0x000E87C4
		internal Control ToControl()
		{
			GenericWebPart genericWebPart = this as GenericWebPart;
			if (genericWebPart == null)
			{
				return this;
			}
			Control childControl = genericWebPart.ChildControl;
			if (childControl != null)
			{
				return childControl;
			}
			throw new InvalidOperationException(SR.GetString("GenericWebPart_ChildControlIsNull"));
		}

		// Token: 0x0600472C RID: 18220 RVA: 0x000EA5F8 File Offset: 0x000E87F8
		protected override void TrackViewState()
		{
			if (this.WebPartManager != null)
			{
				this.WebPartManager.Personalization.ApplyPersonalizationState(this);
			}
			base.TrackViewState();
		}

		// Token: 0x040026C2 RID: 9922
		private WebPartManager _webPartManager;

		// Token: 0x040026C3 RID: 9923
		private string _zoneID;

		// Token: 0x040026C4 RID: 9924
		private int _zoneIndex;

		// Token: 0x040026C5 RID: 9925
		private WebPartZoneBase _zone;

		// Token: 0x040026C6 RID: 9926
		private bool _allowClose;

		// Token: 0x040026C7 RID: 9927
		private bool _allowConnect;

		// Token: 0x040026C8 RID: 9928
		private bool _allowEdit;

		// Token: 0x040026C9 RID: 9929
		private bool _allowHide;

		// Token: 0x040026CA RID: 9930
		private bool _allowMinimize;

		// Token: 0x040026CB RID: 9931
		private bool _allowZoneChange;

		// Token: 0x040026CC RID: 9932
		private string _authorizationFilter;

		// Token: 0x040026CD RID: 9933
		private string _catalogIconImageUrl;

		// Token: 0x040026CE RID: 9934
		private PartChromeState _chromeState;

		// Token: 0x040026CF RID: 9935
		private string _connectErrorMessage;

		// Token: 0x040026D0 RID: 9936
		private WebPartExportMode _exportMode;

		// Token: 0x040026D1 RID: 9937
		private WebPartHelpMode _helpMode;

		// Token: 0x040026D2 RID: 9938
		private string _helpUrl;

		// Token: 0x040026D3 RID: 9939
		private bool _hidden;

		// Token: 0x040026D4 RID: 9940
		private string _importErrorMessage;

		// Token: 0x040026D5 RID: 9941
		private string _titleIconImageUrl;

		// Token: 0x040026D6 RID: 9942
		private string _titleUrl;

		// Token: 0x040026D7 RID: 9943
		private bool _hasUserData;

		// Token: 0x040026D8 RID: 9944
		private bool _hasSharedData;

		// Token: 0x040026D9 RID: 9945
		private bool _isClosed;

		// Token: 0x040026DA RID: 9946
		private bool _isShared;

		// Token: 0x040026DB RID: 9947
		private bool _isStandalone;

		// Token: 0x040026DC RID: 9948
		private bool _isStatic;

		// Token: 0x040026DD RID: 9949
		private Dictionary<ProviderConnectionPoint, int> _trackerCounter;

		// Token: 0x040026DE RID: 9950
		internal const string WholePartIDPrefix = "WebPart_";

		// Token: 0x040026DF RID: 9951
		private const string titleBarIDPrefix = "WebPartTitle_";

		// Token: 0x020009F5 RID: 2549
		internal sealed class ZoneIndexComparer : IComparer
		{
			// Token: 0x06006D31 RID: 27953 RVA: 0x00186BAC File Offset: 0x00184DAC
			public int Compare(object x, object y)
			{
				WebPart webPart = (WebPart)x;
				WebPart webPart2 = (WebPart)y;
				int num = webPart.ZoneIndex - webPart2.ZoneIndex;
				if (num == 0)
				{
					num = string.Compare(webPart.ID, webPart2.ID, StringComparison.CurrentCulture);
				}
				return num;
			}
		}
	}
}
