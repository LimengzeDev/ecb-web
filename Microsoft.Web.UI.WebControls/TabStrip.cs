using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Web.UI;
using System.Web.UI.Design;
using Microsoft.Web.UI.WebControls.Design;

namespace Microsoft.Web.UI.WebControls
{
	// Token: 0x02000028 RID: 40
	[ToolboxData("<{0}:TabStrip runat=\"server\" \r\n                      TabDefaultStyle=\"background-color:#000000;font-family:verdana;font-weight:bold;font-size:8pt;color:#ffffff;width:79;height:21;text-align:center\"\r\n                      TabHoverStyle=\"background-color:#777777\"\r\n                      TabSelectedStyle=\"background-color:#ffffff;color:#000000\">\r\n                    <{0}:Tab Text=\"Tab 1\" />\r\n                    <{0}:Tab Text=\"Tab 2\" />\r\n                    <{0}:Tab Text=\"Tab 3\" />\r\n                  </{0}:TabStrip>")]
	[ParseChildren(true, "Items")]
	[DefaultEvent("SelectedIndexChange")]
	[Designer(typeof(TabStripDesigner))]
	[ToolboxBitmap(typeof(TabStrip))]
	public class TabStrip : BasePostBackControl
	{
		// Token: 0x1400000D RID: 13
		// (add) Token: 0x0600024D RID: 589 RVA: 0x0000B4C0 File Offset: 0x0000A4C0
		// (remove) Token: 0x0600024E RID: 590 RVA: 0x0000B4E4 File Offset: 0x0000A4E4
		[ResDescription("TabStripSelectedIndexChange")]
		public event EventHandler SelectedIndexChange;

		// Token: 0x0600024F RID: 591 RVA: 0x0000B508 File Offset: 0x0000A508
		public TabStrip()
		{
			this._Items = new TabItemCollection(this);
			this._CachedSelectedIndex = -2;
			this._OldMultiPageIndex = -1;
			this._TabDefaultStyle = new CssCollection();
			this._TabHoverStyle = new CssCollection();
			this._TabSelectedStyle = new CssCollection();
			this._SepDefaultStyle = new CssCollection();
			this._SepHoverStyle = new CssCollection();
			this._SepSelectedStyle = new CssCollection();
		}

		// Token: 0x17000085 RID: 133
		// (get) Token: 0x06000250 RID: 592 RVA: 0x0000B578 File Offset: 0x0000A578
		[PersistenceMode(PersistenceMode.InnerDefaultProperty)]
		[DefaultValue(null)]
		[MergableProperty(false)]
		[Category("Data")]
		[ResDescription("TabStripItems")]
		public virtual TabItemCollection Items
		{
			get
			{
				return this._Items;
			}
		}

		// Token: 0x17000086 RID: 134
		// (get) Token: 0x06000251 RID: 593 RVA: 0x0000B58C File Offset: 0x0000A58C
		// (set) Token: 0x06000252 RID: 594 RVA: 0x0000B5BC File Offset: 0x0000A5BC
		[Category("Behavior")]
		[DefaultValue("")]
		[PersistenceMode(PersistenceMode.Attribute)]
		[ResDescription("TabStripTargetID")]
		public string TargetID
		{
			get
			{
				object obj = this.ViewState["TargetID"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["TargetID"] = value;
			}
		}

		// Token: 0x17000087 RID: 135
		// (get) Token: 0x06000253 RID: 595 RVA: 0x0000B5DC File Offset: 0x0000A5DC
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public MultiPage Target
		{
			get
			{
				string targetID = this.TargetID;
				if (targetID == string.Empty)
				{
					return null;
				}
				Control control = null;
				Control namingContainer = this.NamingContainer;
				Control page = this.Page;
				if (namingContainer != null)
				{
					control = namingContainer.FindControl(targetID);
				}
				if (control == null && page != null)
				{
					control = page.FindControl(targetID);
				}
				if (control != null && control is MultiPage)
				{
					return (MultiPage)control;
				}
				return null;
			}
		}

		// Token: 0x17000088 RID: 136
		// (get) Token: 0x06000254 RID: 596 RVA: 0x0000B63C File Offset: 0x0000A63C
		// (set) Token: 0x06000255 RID: 597 RVA: 0x0000B66C File Offset: 0x0000A66C
		[Category("Separator Defaults")]
		[DefaultValue("")]
		[Editor(typeof(ImageUrlEditor), typeof(UITypeEditor))]
		[PersistenceMode(PersistenceMode.Attribute)]
		[ResDescription("SepDefaultImageUrl")]
		public string SepDefaultImageUrl
		{
			get
			{
				object obj = this.ViewState["SepDefaultImageUrl"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["SepDefaultImageUrl"] = value;
			}
		}

		// Token: 0x17000089 RID: 137
		// (get) Token: 0x06000256 RID: 598 RVA: 0x0000B68C File Offset: 0x0000A68C
		// (set) Token: 0x06000257 RID: 599 RVA: 0x0000B6BC File Offset: 0x0000A6BC
		[Editor(typeof(ImageUrlEditor), typeof(UITypeEditor))]
		[DefaultValue("")]
		[Category("Separator Defaults")]
		[PersistenceMode(PersistenceMode.Attribute)]
		[ResDescription("SepHoverImageUrl")]
		public string SepHoverImageUrl
		{
			get
			{
				object obj = this.ViewState["SepHoverImageUrl"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["SepHoverImageUrl"] = value;
			}
		}

		// Token: 0x1700008A RID: 138
		// (get) Token: 0x06000258 RID: 600 RVA: 0x0000B6DC File Offset: 0x0000A6DC
		// (set) Token: 0x06000259 RID: 601 RVA: 0x0000B70C File Offset: 0x0000A70C
		[Category("Separator Defaults")]
		[DefaultValue("")]
		[Editor(typeof(ImageUrlEditor), typeof(UITypeEditor))]
		[PersistenceMode(PersistenceMode.Attribute)]
		[ResDescription("SepSelectedImageUrl")]
		public string SepSelectedImageUrl
		{
			get
			{
				object obj = this.ViewState["SepSelectedImageUrl"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["SepSelectedImageUrl"] = value;
			}
		}

		// Token: 0x1700008B RID: 139
		// (get) Token: 0x0600025A RID: 602 RVA: 0x0000B72C File Offset: 0x0000A72C
		// (set) Token: 0x0600025B RID: 603 RVA: 0x0000B740 File Offset: 0x0000A740
		[Category("Tab Defaults")]
		[ResDescription("TabDefaultStyle")]
		[DefaultValue(typeof(CssCollection), "")]
		[PersistenceMode(PersistenceMode.Attribute)]
		public CssCollection TabDefaultStyle
		{
			get
			{
				return this._TabDefaultStyle;
			}
			set
			{
				this._TabDefaultStyle = value;
				if (base.IsTrackingViewState)
				{
					((IStateManager)this._TabDefaultStyle).TrackViewState();
					this._TabDefaultStyle.Dirty = true;
				}
			}
		}

		// Token: 0x1700008C RID: 140
		// (get) Token: 0x0600025C RID: 604 RVA: 0x0000B774 File Offset: 0x0000A774
		// (set) Token: 0x0600025D RID: 605 RVA: 0x0000B788 File Offset: 0x0000A788
		[ResDescription("TabHoverStyle")]
		[Category("Tab Defaults")]
		[DefaultValue(typeof(CssCollection), "")]
		[PersistenceMode(PersistenceMode.Attribute)]
		public CssCollection TabHoverStyle
		{
			get
			{
				return this._TabHoverStyle;
			}
			set
			{
				this._TabHoverStyle = value;
				if (base.IsTrackingViewState)
				{
					((IStateManager)this._TabHoverStyle).TrackViewState();
					this._TabHoverStyle.Dirty = true;
				}
			}
		}

		// Token: 0x1700008D RID: 141
		// (get) Token: 0x0600025E RID: 606 RVA: 0x0000B7BC File Offset: 0x0000A7BC
		// (set) Token: 0x0600025F RID: 607 RVA: 0x0000B7D0 File Offset: 0x0000A7D0
		[ResDescription("TabSelectedStyle")]
		[Category("Tab Defaults")]
		[DefaultValue(typeof(CssCollection), "")]
		[PersistenceMode(PersistenceMode.Attribute)]
		public CssCollection TabSelectedStyle
		{
			get
			{
				return this._TabSelectedStyle;
			}
			set
			{
				this._TabSelectedStyle = value;
				if (base.IsTrackingViewState)
				{
					((IStateManager)this._TabSelectedStyle).TrackViewState();
					this._TabSelectedStyle.Dirty = true;
				}
			}
		}

		// Token: 0x1700008E RID: 142
		// (get) Token: 0x06000260 RID: 608 RVA: 0x0000B804 File Offset: 0x0000A804
		// (set) Token: 0x06000261 RID: 609 RVA: 0x0000B818 File Offset: 0x0000A818
		[ResDescription("SepDefaultStyle")]
		[Category("Separator Defaults")]
		[DefaultValue(typeof(CssCollection), "")]
		[PersistenceMode(PersistenceMode.Attribute)]
		public CssCollection SepDefaultStyle
		{
			get
			{
				return this._SepDefaultStyle;
			}
			set
			{
				this._SepDefaultStyle = value;
				if (base.IsTrackingViewState)
				{
					((IStateManager)this._SepDefaultStyle).TrackViewState();
					this._SepDefaultStyle.Dirty = true;
				}
			}
		}

		// Token: 0x1700008F RID: 143
		// (get) Token: 0x06000262 RID: 610 RVA: 0x0000B84C File Offset: 0x0000A84C
		// (set) Token: 0x06000263 RID: 611 RVA: 0x0000B860 File Offset: 0x0000A860
		[DefaultValue(typeof(CssCollection), "")]
		[Category("Separator Defaults")]
		[ResDescription("SepHoverStyle")]
		[PersistenceMode(PersistenceMode.Attribute)]
		public CssCollection SepHoverStyle
		{
			get
			{
				return this._SepHoverStyle;
			}
			set
			{
				this._SepHoverStyle = value;
				if (base.IsTrackingViewState)
				{
					((IStateManager)this._SepHoverStyle).TrackViewState();
					this._SepHoverStyle.Dirty = true;
				}
			}
		}

		// Token: 0x17000090 RID: 144
		// (get) Token: 0x06000264 RID: 612 RVA: 0x0000B894 File Offset: 0x0000A894
		// (set) Token: 0x06000265 RID: 613 RVA: 0x0000B8A8 File Offset: 0x0000A8A8
		[Category("Separator Defaults")]
		[ResDescription("SepSelectedStyle")]
		[DefaultValue(typeof(CssCollection), "")]
		[PersistenceMode(PersistenceMode.Attribute)]
		public CssCollection SepSelectedStyle
		{
			get
			{
				return this._SepSelectedStyle;
			}
			set
			{
				this._SepSelectedStyle = value;
				if (base.IsTrackingViewState)
				{
					((IStateManager)this._SepSelectedStyle).TrackViewState();
					this._SepSelectedStyle.Dirty = true;
				}
			}
		}

		// Token: 0x17000091 RID: 145
		// (get) Token: 0x06000266 RID: 614 RVA: 0x0000B8DC File Offset: 0x0000A8DC
		// (set) Token: 0x06000267 RID: 615 RVA: 0x0000B908 File Offset: 0x0000A908
		[Category("Behavior")]
		[DefaultValue(false)]
		[ResDescription("AutoPostBack")]
		[PersistenceMode(PersistenceMode.Attribute)]
		public bool AutoPostBack
		{
			get
			{
				object obj = this.ViewState["AutoPostBack"];
				return obj != null && (bool)obj;
			}
			set
			{
				this.ViewState["AutoPostBack"] = value;
			}
		}

		// Token: 0x17000092 RID: 146
		// (get) Token: 0x06000268 RID: 616 RVA: 0x0000B92C File Offset: 0x0000A92C
		// (set) Token: 0x06000269 RID: 617 RVA: 0x0000B958 File Offset: 0x0000A958
		[PersistenceMode(PersistenceMode.Attribute)]
		[Category("Appearance")]
		[ResDescription("TabStripOrientation")]
		[DefaultValue(Orientation.Horizontal)]
		public Orientation Orientation
		{
			get
			{
				object obj = this.ViewState["Orientation"];
				if (obj != null)
				{
					return (Orientation)obj;
				}
				return Orientation.Horizontal;
			}
			set
			{
				this.ViewState["Orientation"] = value;
			}
		}

		// Token: 0x17000093 RID: 147
		// (get) Token: 0x0600026A RID: 618 RVA: 0x0000B97C File Offset: 0x0000A97C
		// (set) Token: 0x0600026B RID: 619 RVA: 0x0000B9D0 File Offset: 0x0000A9D0
		[ResDescription("TabStripSelectedIndex")]
		[PersistenceMode(PersistenceMode.Attribute)]
		[Category("Behavior")]
		[DefaultValue(0)]
		public int SelectedIndex
		{
			get
			{
				int numTabs = this.Items.NumTabs;
				if (numTabs == 0)
				{
					return -1;
				}
				int num = 0;
				object obj = this.ViewState["SelectedIndex"];
				if (obj != null)
				{
					num = (int)obj;
				}
				else if (this._CachedSelectedIndex == -1)
				{
					return -1;
				}
				if (num < 0 || num >= numTabs)
				{
					return -1;
				}
				return num;
			}
			set
			{
				if (this.Items.NumTabs == 0 && value > -2)
				{
					this._CachedSelectedIndex = value;
					return;
				}
				if (value <= -2 || value >= this.Items.NumTabs)
				{
					throw new ArgumentOutOfRangeException();
				}
				this.ViewState["SelectedIndex"] = value;
				if (value >= 0)
				{
					this._OldMultiPageIndex = -1;
					this.SetTargetSelectedIndex();
					return;
				}
			}
		}

		// Token: 0x0600026C RID: 620 RVA: 0x0000BA38 File Offset: 0x0000AA38
		internal void ResetSelectedIndex()
		{
			if (this.ViewState["SelectedIndex"] != null)
			{
				this.ViewState.Remove("SelectedIndex");
			}
		}

		// Token: 0x0600026D RID: 621 RVA: 0x0000BA68 File Offset: 0x0000AA68
		private void SetTargetSelectedIndex()
		{
			int num = this.Items.ToArrayIndex(this.SelectedIndex);
			if (num >= 0)
			{
				Tab tab = (Tab)this.Items[num];
				MultiPage target = this.Target;
				if (target != null)
				{
					PageView pageView = (tab == null) ? null : tab.Target;
					if (pageView != null && !pageView.Selected)
					{
						if (this._OldMultiPageIndex < 0)
						{
							this._OldMultiPageIndex = target.SelectedIndex;
						}
						pageView.Activate();
					}
				}
			}
		}

		// Token: 0x0600026E RID: 622 RVA: 0x0000BADC File Offset: 0x0000AADC
		protected virtual void OnSelectedIndexChange(EventArgs e)
		{
			if (this.SelectedIndexChange != null)
			{
				this.SelectedIndexChange(this, e);
			}
		}

		// Token: 0x17000094 RID: 148
		// (get) Token: 0x0600026F RID: 623 RVA: 0x0000BB00 File Offset: 0x0000AB00
		protected override bool NeedHelper
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06000270 RID: 624 RVA: 0x0000BB10 File Offset: 0x0000AB10
		protected override bool ProcessData(string szData)
		{
			try
			{
				int num = Convert.ToInt32(szData);
				if (this.SelectedIndex != num)
				{
					this.SelectedIndex = num;
					return true;
				}
			}
			catch
			{
			}
			return false;
		}

		// Token: 0x06000271 RID: 625 RVA: 0x0000BB5C File Offset: 0x0000AB5C
		protected override void RaisePostDataChangedEvent()
		{
			this.OnSelectedIndexChange(new EventArgs());
			MultiPage target = this.Target;
			if (target != null)
			{
				if (this._OldMultiPageIndex < 0)
				{
					this.SetTargetSelectedIndex();
				}
				if (this._OldMultiPageIndex >= 0 && target.SelectedIndex != this._OldMultiPageIndex)
				{
					target.FireSelectedIndexChangeEvent();
				}
			}
		}

		// Token: 0x06000272 RID: 626 RVA: 0x0000BBAC File Offset: 0x0000ABAC
		protected override ControlCollection CreateControlCollection()
		{
			return new EmptyControlCollection(this);
		}

		// Token: 0x06000273 RID: 627 RVA: 0x0000BBC0 File Offset: 0x0000ABC0
		protected override void OnInit(EventArgs e)
		{
			if (this._CachedSelectedIndex != -2)
			{
				this.SelectedIndex = this._CachedSelectedIndex;
				this._CachedSelectedIndex = -2;
			}
			base.OnInit(e);
		}

		// Token: 0x06000274 RID: 628 RVA: 0x0000BBF4 File Offset: 0x0000ABF4
		protected override void OnLoad(EventArgs e)
		{
			if (this.Page != null && !this.Page.IsPostBack)
			{
				if (this.TargetID != string.Empty && this.Target == null)
				{
					throw new Exception(BaseRichControl.GetStringResource("TabStripInvalidTargetID"));
				}
				foreach (object obj in this.Items)
				{
					TabItem tabItem = (TabItem)obj;
					if (tabItem is Tab)
					{
						Tab tab = (Tab)tabItem;
						PageView target = tab.Target;
						if (tab.TargetID != string.Empty && target == null)
						{
							throw new Exception(BaseRichControl.GetStringResource("TabInvalidTargetID"));
						}
					}
				}
				this.SetTargetSelectedIndex();
			}
			base.OnLoad(e);
		}

		// Token: 0x06000275 RID: 629 RVA: 0x0000BCE4 File Offset: 0x0000ACE4
		protected override void OnPreRender(EventArgs e)
		{
			this.HelperData = this.SelectedIndex.ToString();
			base.OnPreRender(e);
		}

		// Token: 0x06000276 RID: 630 RVA: 0x0000BD0C File Offset: 0x0000AD0C
		protected override void RenderContents(HtmlTextWriter writer)
		{
			foreach (object obj in this.Items)
			{
				TabItem tabItem = (TabItem)obj;
				tabItem.Render(writer, this.RenderPath);
			}
		}

		// Token: 0x06000277 RID: 631 RVA: 0x0000BD78 File Offset: 0x0000AD78
		protected override void RenderUpLevelPath(HtmlTextWriter writer)
		{
			writer.Write("<?XML:NAMESPACE PREFIX=\"TSNS\" /><?IMPORT NAMESPACE=\"TSNS\" IMPLEMENTATION=\"" + base.AddPathToFilename("tabstrip.htc") + "\" />");
			writer.WriteLine();
			this.AddAttributesToRender(writer);
			writer.AddAttribute("selectedIndex", this.SelectedIndex.ToString());
			if (this.Orientation == Orientation.Vertical)
			{
				writer.AddAttribute("orientation", "vertical");
			}
			if (this.TargetID != string.Empty)
			{
				writer.AddAttribute("targetID", this.Target.ClientID);
			}
			if (this.SepDefaultImageUrl != string.Empty)
			{
				writer.AddAttribute("sepDefaultImageUrl", this.SepDefaultImageUrl);
			}
			if (this.SepHoverImageUrl != string.Empty)
			{
				writer.AddAttribute("sepHoverImageUrl", this.SepHoverImageUrl);
			}
			if (this.SepSelectedImageUrl != string.Empty)
			{
				writer.AddAttribute("sepSelectedImageUrl", this.SepSelectedImageUrl);
			}
			string cssText = this.TabDefaultStyle.CssText;
			if (cssText != string.Empty)
			{
				writer.AddAttribute("tabDefaultStyle", cssText);
			}
			cssText = this.TabHoverStyle.CssText;
			if (cssText != string.Empty)
			{
				writer.AddAttribute("tabHoverStyle", cssText);
			}
			cssText = this.TabSelectedStyle.CssText;
			if (cssText != string.Empty)
			{
				writer.AddAttribute("tabSelectedStyle", cssText);
			}
			cssText = this.SepDefaultStyle.CssText;
			if (cssText != string.Empty)
			{
				writer.AddAttribute("sepDefaultStyle", cssText);
			}
			cssText = this.SepHoverStyle.CssText;
			if (cssText != string.Empty)
			{
				writer.AddAttribute("sepHoverStyle", cssText);
			}
			cssText = this.SepSelectedStyle.CssText;
			if (cssText != string.Empty)
			{
				writer.AddAttribute("sepSelectedStyle", cssText);
			}
			if (this.Page != null)
			{
				string text = this.ClientHelperID + ".value=event.index";
				if (this.AutoPostBack)
				{
					text = text + ";if (getAttribute('_submitting') != 'true'){setAttribute('_submitting','true');try{" + this.Page.GetPostBackEventReference(this, string.Empty) + ";}catch(e){setAttribute('_submitting','false');}}";
				}
				writer.AddAttribute("onSelectedIndexChange", "JScript:" + text);
				writer.AddAttribute("onwcready", "JScript:try{" + this.ClientHelperID + ".value=selectedIndex}catch(e){}");
			}
			writer.RenderBeginTag("TSNS:TabStrip");
			writer.WriteLine();
			base.RenderUpLevelPath(writer);
			writer.RenderEndTag();
		}

		// Token: 0x06000278 RID: 632 RVA: 0x0000BFEC File Offset: 0x0000AFEC
		protected override void RenderDownLevelPath(HtmlTextWriter writer)
		{
			writer.WriteLine(string.Concat(new string[]
			{
				"<script language=\"javascript\">",
				this.ClientHelperID,
				".value=",
				this.SelectedIndex.ToString(),
				";</script>"
			}));
			writer.AddAttribute(HtmlTextWriterAttribute.Cellspacing, "0");
			writer.AddAttribute(HtmlTextWriterAttribute.Cellpadding, "0");
			writer.AddAttribute(HtmlTextWriterAttribute.Border, "0");
			this.AddAttributesToRender(writer);
			writer.RenderBeginTag(HtmlTextWriterTag.Table);
			if (this.Orientation == Orientation.Horizontal)
			{
				writer.RenderBeginTag(HtmlTextWriterTag.Tr);
			}
			base.RenderDownLevelPath(writer);
			if (this.Orientation == Orientation.Horizontal)
			{
				writer.RenderEndTag();
			}
			writer.RenderEndTag();
		}

		// Token: 0x06000279 RID: 633 RVA: 0x0000C09C File Offset: 0x0000B09C
		protected override void RenderDesignerPath(HtmlTextWriter writer)
		{
			writer.AddAttribute(HtmlTextWriterAttribute.Cellspacing, "0");
			writer.AddAttribute(HtmlTextWriterAttribute.Cellpadding, "0");
			writer.AddAttribute(HtmlTextWriterAttribute.Border, "0");
			this.AddAttributesToRender(writer);
			writer.RenderBeginTag(HtmlTextWriterTag.Table);
			if (this.Orientation == Orientation.Horizontal)
			{
				writer.RenderBeginTag(HtmlTextWriterTag.Tr);
			}
			base.RenderDesignerPath(writer);
			if (this.Orientation == Orientation.Horizontal)
			{
				writer.RenderEndTag();
			}
			writer.RenderEndTag();
		}

		// Token: 0x0600027A RID: 634 RVA: 0x0000C108 File Offset: 0x0000B108
		protected override void LoadViewState(object savedState)
		{
			if (savedState != null)
			{
				object[] array = (object[])savedState;
				base.LoadViewState(array[0]);
				((IStateManager)this.Items).LoadViewState(array[1]);
				((IStateManager)this.TabDefaultStyle).LoadViewState(array[2]);
				((IStateManager)this.TabHoverStyle).LoadViewState(array[3]);
				((IStateManager)this.TabSelectedStyle).LoadViewState(array[4]);
				((IStateManager)this.SepDefaultStyle).LoadViewState(array[5]);
				((IStateManager)this.SepHoverStyle).LoadViewState(array[6]);
				((IStateManager)this.SepSelectedStyle).LoadViewState(array[7]);
			}
		}

		// Token: 0x0600027B RID: 635 RVA: 0x0000C18C File Offset: 0x0000B18C
		protected override object SaveViewState()
		{
			object[] array = new object[]
			{
				base.SaveViewState(),
				((IStateManager)this.Items).SaveViewState(),
				((IStateManager)this.TabDefaultStyle).SaveViewState(),
				((IStateManager)this.TabHoverStyle).SaveViewState(),
				((IStateManager)this.TabSelectedStyle).SaveViewState(),
				((IStateManager)this.SepDefaultStyle).SaveViewState(),
				((IStateManager)this.SepHoverStyle).SaveViewState(),
				((IStateManager)this.SepSelectedStyle).SaveViewState()
			};
			foreach (object obj in array)
			{
				if (obj != null)
				{
					return array;
				}
			}
			return null;
		}

		// Token: 0x0600027C RID: 636 RVA: 0x0000C230 File Offset: 0x0000B230
		protected override void TrackViewState()
		{
			base.TrackViewState();
			((IStateManager)this.TabDefaultStyle).TrackViewState();
			((IStateManager)this.TabHoverStyle).TrackViewState();
			((IStateManager)this.TabSelectedStyle).TrackViewState();
			((IStateManager)this.SepDefaultStyle).TrackViewState();
			((IStateManager)this.SepHoverStyle).TrackViewState();
			((IStateManager)this.SepSelectedStyle).TrackViewState();
			((IStateManager)this.Items).TrackViewState();
		}

		// Token: 0x04000061 RID: 97
		public const string TagNamespace = "TSNS";

		// Token: 0x04000062 RID: 98
		public const string TabStripTagName = "TabStrip";

		// Token: 0x04000063 RID: 99
		public const string TabTagName = "Tab";

		// Token: 0x04000064 RID: 100
		public const string TabSeparatorTagName = "TabSeparator";

		// Token: 0x04000065 RID: 101
		private const int NoSelection = -1;

		// Token: 0x04000066 RID: 102
		private const int NotSet = -2;

		// Token: 0x04000068 RID: 104
		private TabItemCollection _Items;

		// Token: 0x04000069 RID: 105
		private int _CachedSelectedIndex;

		// Token: 0x0400006A RID: 106
		private int _OldMultiPageIndex;

		// Token: 0x0400006B RID: 107
		private CssCollection _TabDefaultStyle;

		// Token: 0x0400006C RID: 108
		private CssCollection _TabHoverStyle;

		// Token: 0x0400006D RID: 109
		private CssCollection _TabSelectedStyle;

		// Token: 0x0400006E RID: 110
		private CssCollection _SepDefaultStyle;

		// Token: 0x0400006F RID: 111
		private CssCollection _SepHoverStyle;

		// Token: 0x04000070 RID: 112
		private CssCollection _SepSelectedStyle;
	}
}
