using System;
using System.ComponentModel;
using System.Web.UI;

namespace Microsoft.Web.UI.WebControls
{
	// Token: 0x0200001C RID: 28
	public class ToolbarCheckButton : ToolbarButton
	{
		// Token: 0x14000007 RID: 7
		// (add) Token: 0x0600016A RID: 362 RVA: 0x000075FC File Offset: 0x000065FC
		// (remove) Token: 0x0600016B RID: 363 RVA: 0x00007620 File Offset: 0x00006620
		[ResDescription("ToolbarCheckChangeChild")]
		public event ToolbarItemEventHandler CheckChange;

		// Token: 0x0600016C RID: 364 RVA: 0x00007644 File Offset: 0x00006644
		public override object Clone()
		{
			ToolbarCheckButton toolbarCheckButton = (ToolbarCheckButton)base.Clone();
			toolbarCheckButton.CheckChange = this.CheckChange;
			return toolbarCheckButton;
		}

		// Token: 0x0600016D RID: 365 RVA: 0x0000766C File Offset: 0x0000666C
		protected internal virtual bool OnCheckChange(EventArgs e)
		{
			return this.CheckChange == null || this.CheckChange(this, e);
		}

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x0600016E RID: 366 RVA: 0x00007690 File Offset: 0x00006690
		// (set) Token: 0x0600016F RID: 367 RVA: 0x000076C0 File Offset: 0x000066C0
		public override bool Enabled
		{
			get
			{
				bool enabled = base.Enabled;
				if (this.Group != null)
				{
					return this.Group.Enabled && enabled;
				}
				return enabled;
			}
			set
			{
				base.Enabled = value;
			}
		}

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x06000170 RID: 368 RVA: 0x000076D4 File Offset: 0x000066D4
		public override int Index
		{
			get
			{
				if (this.Group != null)
				{
					return this.Group.Items.IndexOf(this);
				}
				return base.Index;
			}
		}

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x06000171 RID: 369 RVA: 0x00007704 File Offset: 0x00006704
		public override Toolbar ParentToolbar
		{
			get
			{
				if (this.Group != null)
				{
					return this.Group.ParentToolbar;
				}
				return base.ParentToolbar;
			}
		}

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x06000172 RID: 370 RVA: 0x0000772C File Offset: 0x0000672C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public ToolbarCheckGroup Group
		{
			get
			{
				return this._Group;
			}
		}

		// Token: 0x06000173 RID: 371 RVA: 0x00007740 File Offset: 0x00006740
		internal void SetParentCheckGroup(ToolbarCheckGroup group)
		{
			this._Group = group;
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x06000174 RID: 372 RVA: 0x00007754 File Offset: 0x00006754
		// (set) Token: 0x06000175 RID: 373 RVA: 0x000077A8 File Offset: 0x000067A8
		[DefaultValue(false)]
		[PersistenceMode(PersistenceMode.Attribute)]
		[ResDescription("AutoPostBack")]
		[Category("Behavior")]
		public bool AutoPostBack
		{
			get
			{
				object obj = base.ViewState["AutoPostBack"];
				bool result;
				if (obj == null)
				{
					ToolbarCheckGroup group = this.Group;
					if (group == null)
					{
						Toolbar parentToolbar = this.ParentToolbar;
						result = (parentToolbar != null && parentToolbar.AutoPostBack);
					}
					else
					{
						result = group.AutoPostBack;
					}
				}
				else
				{
					result = (bool)obj;
				}
				return result;
			}
			set
			{
				base.ViewState["AutoPostBack"] = value;
			}
		}

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x06000176 RID: 374 RVA: 0x000077CC File Offset: 0x000067CC
		// (set) Token: 0x06000177 RID: 375 RVA: 0x000077F8 File Offset: 0x000067F8
		[DefaultValue(false)]
		[Category("Appearance")]
		[PersistenceMode(PersistenceMode.Attribute)]
		[ResDescription("CheckButtonSelected")]
		public bool Selected
		{
			get
			{
				object obj = base.ViewState["Selected"];
				return obj != null && (bool)obj;
			}
			set
			{
				ToolbarCheckGroup group = this.Group;
				if (value)
				{
					if (group != null)
					{
						ToolbarCheckButton selectedCheckButton = group.SelectedCheckButton;
						if (selectedCheckButton != null)
						{
							selectedCheckButton.SetSelected(false);
						}
					}
					this.SetSelected(true);
					return;
				}
				if (group == null || !group.ForceSelection)
				{
					this.SetSelected(false);
				}
			}
		}

		// Token: 0x06000178 RID: 376 RVA: 0x00007840 File Offset: 0x00006840
		public void Toggle()
		{
			this.Selected = !this.Selected;
		}

		// Token: 0x06000179 RID: 377 RVA: 0x0000785C File Offset: 0x0000685C
		internal void SetSelected(bool selected)
		{
			base.ViewState["Selected"] = selected;
		}

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x0600017A RID: 378 RVA: 0x00007880 File Offset: 0x00006880
		protected override CssCollection CurrentStyle
		{
			get
			{
				CssCollection currentStyle = base.CurrentStyle;
				ToolbarCheckGroup group = this.Group;
				if (group != null)
				{
					currentStyle.Merge(group.DefaultStyle, true);
					currentStyle.Merge(base.DefaultStyle, true);
				}
				if (this.Selected)
				{
					currentStyle.Remove("border-color");
					currentStyle["border-top-color"] = (currentStyle["border-left-color"] = "#999999");
					currentStyle["border-bottom-color"] = (currentStyle["border-right-color"] = "#FFFFFF");
					Toolbar parentToolbar = this.ParentToolbar;
					if (parentToolbar != null)
					{
						currentStyle.Merge(parentToolbar.SelectedStyle, true);
					}
					if (group != null)
					{
						currentStyle.Merge(group.SelectedStyle, true);
					}
					currentStyle.Merge(base.SelectedStyle, true);
				}
				return currentStyle;
			}
		}

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x0600017B RID: 379 RVA: 0x0000793C File Offset: 0x0000693C
		protected override string UpLevelTag
		{
			get
			{
				return "ToolbarCheckButton";
			}
		}

		// Token: 0x0600017C RID: 380 RVA: 0x00007950 File Offset: 0x00006950
		protected override void WriteItemAttributes(HtmlTextWriter writer)
		{
			base.WriteItemAttributes(writer);
			if (this.AutoPostBack)
			{
				writer.WriteAttribute("_autopostback", "true");
			}
			writer.WriteAttribute("selected", this.Selected.ToString());
		}

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x0600017D RID: 381 RVA: 0x00007998 File Offset: 0x00006998
		protected override string AnchorHref
		{
			get
			{
				string anchorHref = base.AnchorHref;
				Toolbar parentToolbar = this.ParentToolbar;
				if (parentToolbar == null)
				{
					return anchorHref;
				}
				string str = parentToolbar.ClientHelperID + ".value+='";
				str += (this.Selected ? "-" : "+");
				str = str + this.ClientIndex.ToString() + ";';";
				return str + anchorHref;
			}
		}

		// Token: 0x0600017E RID: 382 RVA: 0x00007A08 File Offset: 0x00006A08
		protected override void RenderText(HtmlTextWriter writer, string text)
		{
			if (this.Selected)
			{
				writer.AddStyleAttribute(HtmlTextWriterStyle.FontWeight, "bold");
			}
			base.RenderText(writer, text);
		}

		// Token: 0x04000047 RID: 71
		private ToolbarCheckGroup _Group;
	}
}
