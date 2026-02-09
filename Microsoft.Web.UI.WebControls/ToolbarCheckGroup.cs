using System;
using System.ComponentModel;
using System.Web.UI;

namespace Microsoft.Web.UI.WebControls
{
	// Token: 0x0200001D RID: 29
	[PersistChildren(true)]
	[ParseChildren(true, "Items")]
	public class ToolbarCheckGroup : ToolbarItem
	{
		// Token: 0x14000008 RID: 8
		// (add) Token: 0x06000180 RID: 384 RVA: 0x00007A48 File Offset: 0x00006A48
		// (remove) Token: 0x06000181 RID: 385 RVA: 0x00007A6C File Offset: 0x00006A6C
		[ResDescription("ToolbarButtonClickGroup")]
		public event ToolbarItemEventHandler ButtonClick;

		// Token: 0x14000009 RID: 9
		// (add) Token: 0x06000182 RID: 386 RVA: 0x00007A90 File Offset: 0x00006A90
		// (remove) Token: 0x06000183 RID: 387 RVA: 0x00007AB4 File Offset: 0x00006AB4
		[ResDescription("ToolbarCheckChangeGroup")]
		public event ToolbarItemEventHandler CheckChange;

		// Token: 0x06000184 RID: 388 RVA: 0x00007AD8 File Offset: 0x00006AD8
		public ToolbarCheckGroup()
		{
			this._Items = new ToolbarCheckButtonCollection(this);
			this._HoverStyle = new CssCollection();
			this._SelectedStyle = new CssCollection();
		}

		// Token: 0x06000185 RID: 389 RVA: 0x00007B10 File Offset: 0x00006B10
		public override object Clone()
		{
			ToolbarCheckGroup toolbarCheckGroup = (ToolbarCheckGroup)base.Clone();
			toolbarCheckGroup.ButtonClick = this.ButtonClick;
			toolbarCheckGroup.CheckChange = this.CheckChange;
			toolbarCheckGroup._Items = (ToolbarCheckButtonCollection)this._Items.Clone();
			toolbarCheckGroup._Items.SetParent(toolbarCheckGroup);
			toolbarCheckGroup._HoverStyle = (CssCollection)this._HoverStyle.Clone();
			toolbarCheckGroup._SelectedStyle = (CssCollection)this._SelectedStyle.Clone();
			return toolbarCheckGroup;
		}

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x06000186 RID: 390 RVA: 0x00007B90 File Offset: 0x00006B90
		[PersistenceMode(PersistenceMode.InnerDefaultProperty)]
		[ResDescription("CheckGroupItems")]
		[Category("Data")]
		[DefaultValue(null)]
		[MergableProperty(false)]
		public virtual ToolbarCheckButtonCollection Items
		{
			get
			{
				return this._Items;
			}
		}

		// Token: 0x06000187 RID: 391 RVA: 0x00007BA4 File Offset: 0x00006BA4
		protected internal override void SetViewStateDirty()
		{
			base.SetViewStateDirty();
			this.HoverStyle.Dirty = true;
			this.SelectedStyle.Dirty = true;
			this.Items.SetViewStateDirty();
		}

		// Token: 0x06000188 RID: 392 RVA: 0x00007BDC File Offset: 0x00006BDC
		protected internal override void SetViewStateClean()
		{
			base.SetViewStateClean();
			this.HoverStyle.Dirty = false;
			this.SelectedStyle.Dirty = false;
		}

		// Token: 0x06000189 RID: 393 RVA: 0x00007C08 File Offset: 0x00006C08
		protected internal virtual bool OnButtonClick(object sender, EventArgs e)
		{
			return this.ButtonClick == null || this.ButtonClick(sender, e);
		}

		// Token: 0x0600018A RID: 394 RVA: 0x00007C2C File Offset: 0x00006C2C
		protected internal virtual bool OnCheckChange(object sender, EventArgs e)
		{
			return this.CheckChange == null || this.CheckChange(sender, e);
		}

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x0600018B RID: 395 RVA: 0x00007C50 File Offset: 0x00006C50
		// (set) Token: 0x0600018C RID: 396 RVA: 0x00007C64 File Offset: 0x00006C64
		[DefaultValue(typeof(CssCollection), "")]
		[ResDescription("ChildHoverStyle")]
		[Category("Styles")]
		[PersistenceMode(PersistenceMode.Attribute)]
		public CssCollection HoverStyle
		{
			get
			{
				return this._HoverStyle;
			}
			set
			{
				this._HoverStyle = value;
			}
		}

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x0600018D RID: 397 RVA: 0x00007C78 File Offset: 0x00006C78
		// (set) Token: 0x0600018E RID: 398 RVA: 0x00007C8C File Offset: 0x00006C8C
		[DefaultValue(typeof(CssCollection), "")]
		[Category("Styles")]
		[ResDescription("ChildSelectedStyle")]
		[PersistenceMode(PersistenceMode.Attribute)]
		public CssCollection SelectedStyle
		{
			get
			{
				return this._SelectedStyle;
			}
			set
			{
				this._SelectedStyle = value;
			}
		}

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x0600018F RID: 399 RVA: 0x00007CA0 File Offset: 0x00006CA0
		// (set) Token: 0x06000190 RID: 400 RVA: 0x00007CDC File Offset: 0x00006CDC
		[Category("Behavior")]
		[ResDescription("AutoPostBack")]
		[DefaultValue(false)]
		[PersistenceMode(PersistenceMode.Attribute)]
		public bool AutoPostBack
		{
			get
			{
				object obj = base.ViewState["AutoPostBack"];
				if (obj != null)
				{
					return (bool)obj;
				}
				Toolbar parentToolbar = this.ParentToolbar;
				return parentToolbar != null && parentToolbar.AutoPostBack;
			}
			set
			{
				base.ViewState["AutoPostBack"] = value;
			}
		}

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x06000191 RID: 401 RVA: 0x00007D00 File Offset: 0x00006D00
		// (set) Token: 0x06000192 RID: 402 RVA: 0x00007D2C File Offset: 0x00006D2C
		[ResDescription("CheckGroupForceSelection")]
		[DefaultValue(false)]
		[PersistenceMode(PersistenceMode.Attribute)]
		[Category("Behavior")]
		public bool ForceSelection
		{
			get
			{
				object obj = base.ViewState["ForceSelection"];
				return obj != null && (bool)obj;
			}
			set
			{
				base.ViewState["ForceSelection"] = value;
				if (value && this.SelectedIndex < 0 && this.Items.Count > 0)
				{
					this.Items[0].Selected = true;
				}
			}
		}

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x06000193 RID: 403 RVA: 0x00007D7C File Offset: 0x00006D7C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public ToolbarCheckButton SelectedCheckButton
		{
			get
			{
				int selectedIndex = this.SelectedIndex;
				if (selectedIndex >= 0)
				{
					return this.Items[selectedIndex];
				}
				return null;
			}
		}

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x06000194 RID: 404 RVA: 0x00007DA4 File Offset: 0x00006DA4
		internal int SelectedIndex
		{
			get
			{
				int num = 0;
				foreach (object obj in this.Items)
				{
					ToolbarCheckButton toolbarCheckButton = (ToolbarCheckButton)obj;
					if (toolbarCheckButton.Selected)
					{
						return num;
					}
					num++;
				}
				return -1;
			}
		}

		// Token: 0x06000195 RID: 405 RVA: 0x00007E1C File Offset: 0x00006E1C
		internal void ResolveSelectedItems()
		{
			bool flag = false;
			foreach (object obj in this.Items)
			{
				ToolbarCheckButton toolbarCheckButton = (ToolbarCheckButton)obj;
				if (toolbarCheckButton.Selected)
				{
					if (flag)
					{
						toolbarCheckButton.SetSelected(false);
					}
					else
					{
						flag = true;
					}
				}
			}
			if (!flag && this.ForceSelection && this.Items.Count > 0)
			{
				this.Items[0].SetSelected(true);
			}
		}

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x06000196 RID: 406 RVA: 0x00007EC0 File Offset: 0x00006EC0
		protected override string UpLevelTag
		{
			get
			{
				return "ToolbarCheckGroup";
			}
		}

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x06000197 RID: 407 RVA: 0x00007ED4 File Offset: 0x00006ED4
		protected override bool HasUpLevelContent
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06000198 RID: 408 RVA: 0x00007EE4 File Offset: 0x00006EE4
		protected override void WriteItemAttributes(HtmlTextWriter writer)
		{
			base.WriteItemAttributes(writer);
			string cssText = this.HoverStyle.CssText;
			if (cssText != string.Empty)
			{
				writer.WriteAttribute("hoverStyle", cssText);
			}
			cssText = this.SelectedStyle.CssText;
			if (cssText != string.Empty)
			{
				writer.WriteAttribute("selectedStyle", cssText);
			}
			writer.WriteAttribute("forceSelection", this.ForceSelection.ToString());
		}

		// Token: 0x06000199 RID: 409 RVA: 0x00007F5C File Offset: 0x00006F5C
		protected override void UpLevelContent(HtmlTextWriter writer)
		{
			writer.WriteLine();
			writer.Indent++;
			this.RenderContents(writer, RenderPathID.UpLevelPath);
			writer.Indent--;
		}

		// Token: 0x0600019A RID: 410 RVA: 0x00007F94 File Offset: 0x00006F94
		protected override void RenderDownLevelPath(HtmlTextWriter writer)
		{
			this.DownLevelContent(writer);
		}

		// Token: 0x0600019B RID: 411 RVA: 0x00007FA8 File Offset: 0x00006FA8
		protected override void RenderDesignerPath(HtmlTextWriter writer)
		{
			this.DesignerContent(writer);
		}

		// Token: 0x0600019C RID: 412 RVA: 0x00007FBC File Offset: 0x00006FBC
		protected override void DownLevelContent(HtmlTextWriter writer)
		{
			this.RenderContents(writer, RenderPathID.DownLevelPath);
		}

		// Token: 0x0600019D RID: 413 RVA: 0x00007FD4 File Offset: 0x00006FD4
		protected override void DesignerContent(HtmlTextWriter writer)
		{
			this.RenderContents(writer, RenderPathID.DesignerPath);
		}

		// Token: 0x0600019E RID: 414 RVA: 0x00007FEC File Offset: 0x00006FEC
		private void RenderContents(HtmlTextWriter writer, RenderPathID renderPath)
		{
			foreach (object obj in this.Items)
			{
				ToolbarCheckButton toolbarCheckButton = (ToolbarCheckButton)obj;
				toolbarCheckButton.Render(writer, renderPath);
			}
		}

		// Token: 0x0600019F RID: 415 RVA: 0x00008054 File Offset: 0x00007054
		protected override void LoadViewState(object savedState)
		{
			if (savedState != null)
			{
				object[] array = (object[])savedState;
				base.LoadViewState(array[0]);
				((IStateManager)this.HoverStyle).LoadViewState(array[1]);
				((IStateManager)this.SelectedStyle).LoadViewState(array[2]);
				((IStateManager)this.Items).LoadViewState(array[3]);
			}
		}

		// Token: 0x060001A0 RID: 416 RVA: 0x000080A0 File Offset: 0x000070A0
		protected override object SaveViewState()
		{
			object obj = base.SaveViewState();
			object obj2 = ((IStateManager)this.HoverStyle).SaveViewState();
			object obj3 = ((IStateManager)this.SelectedStyle).SaveViewState();
			object obj4 = ((IStateManager)this.Items).SaveViewState();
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

		// Token: 0x060001A1 RID: 417 RVA: 0x00008104 File Offset: 0x00007104
		protected override void TrackViewState()
		{
			base.TrackViewState();
			((IStateManager)this.HoverStyle).TrackViewState();
			((IStateManager)this.SelectedStyle).TrackViewState();
			((IStateManager)this.Items).TrackViewState();
		}

		// Token: 0x0400004A RID: 74
		private ToolbarCheckButtonCollection _Items;

		// Token: 0x0400004B RID: 75
		private CssCollection _HoverStyle;

		// Token: 0x0400004C RID: 76
		private CssCollection _SelectedStyle;
	}
}
