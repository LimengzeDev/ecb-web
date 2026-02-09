using System;
using System.ComponentModel;
using System.Web.UI;

namespace Microsoft.Web.UI.WebControls
{
	// Token: 0x0200002B RID: 43
	public class Tab : TabItem
	{
		// Token: 0x170000AA RID: 170
		// (get) Token: 0x060002C4 RID: 708 RVA: 0x0000D4C4 File Offset: 0x0000C4C4
		// (set) Token: 0x060002C5 RID: 709 RVA: 0x0000D4F4 File Offset: 0x0000C4F4
		[ResDescription("TabTargetID")]
		[PersistenceMode(PersistenceMode.Attribute)]
		[DefaultValue("")]
		[Category("Behavior")]
		public string TargetID
		{
			get
			{
				object obj = base.ViewState["TargetID"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				base.ViewState["TargetID"] = value;
			}
		}

		// Token: 0x170000AB RID: 171
		// (get) Token: 0x060002C6 RID: 710 RVA: 0x0000D514 File Offset: 0x0000C514
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public PageView Target
		{
			get
			{
				TabStrip parentTabStrip = base.ParentTabStrip;
				if (parentTabStrip == null)
				{
					return null;
				}
				MultiPage target = parentTabStrip.Target;
				if (target == null)
				{
					return null;
				}
				string targetID = this.TargetID;
				if (!(targetID != string.Empty))
				{
					int index = this.Index;
					if (index >= 0 && index < target.Controls.Count)
					{
						Control control = target.Controls[index];
						if (control is PageView)
						{
							return (PageView)control;
						}
					}
					return null;
				}
				Control control2 = target.FindControl(targetID);
				if (control2 != null && control2 is PageView)
				{
					return (PageView)control2;
				}
				return null;
			}
		}

		// Token: 0x170000AC RID: 172
		// (get) Token: 0x060002C7 RID: 711 RVA: 0x0000D5A8 File Offset: 0x0000C5A8
		private int Index
		{
			get
			{
				if (base.ParentTabStrip != null)
				{
					return base.ParentTabStrip.Items.TabIndexOf(this);
				}
				return -1;
			}
		}

		// Token: 0x170000AD RID: 173
		// (get) Token: 0x060002C8 RID: 712 RVA: 0x0000D5D0 File Offset: 0x0000C5D0
		private bool Selected
		{
			get
			{
				return base.ParentTabStrip != null && base.ParentTabStrip.SelectedIndex == this.Index;
			}
		}

		// Token: 0x170000AE RID: 174
		// (get) Token: 0x060002C9 RID: 713 RVA: 0x0000D5FC File Offset: 0x0000C5FC
		private string AnchorHref
		{
			get
			{
				TabStrip parentTabStrip = base.ParentTabStrip;
				if (parentTabStrip == null)
				{
					return string.Empty;
				}
				int index = this.Index;
				return string.Concat(new string[]
				{
					parentTabStrip.ClientHelperID,
					".value='",
					index.ToString(),
					"';",
					parentTabStrip.Page.GetPostBackEventReference(base.ParentTabStrip, index.ToString())
				});
			}
		}

		// Token: 0x170000AF RID: 175
		// (get) Token: 0x060002CA RID: 714 RVA: 0x0000D66C File Offset: 0x0000C66C
		internal override bool Active
		{
			get
			{
				return this.Selected;
			}
		}

		// Token: 0x170000B0 RID: 176
		// (get) Token: 0x060002CB RID: 715 RVA: 0x0000D680 File Offset: 0x0000C680
		protected override string UpLevelTag
		{
			get
			{
				return "Tab";
			}
		}

		// Token: 0x060002CC RID: 716 RVA: 0x0000D694 File Offset: 0x0000C694
		protected override void WriteItemAttributes(HtmlTextWriter writer)
		{
			base.WriteItemAttributes(writer);
			if (this.TargetID != string.Empty)
			{
				writer.WriteAttribute("targetID", this.Target.ClientID);
			}
		}

		// Token: 0x170000B1 RID: 177
		// (get) Token: 0x060002CD RID: 717 RVA: 0x0000D6D0 File Offset: 0x0000C6D0
		private bool RenderAnchor
		{
			get
			{
				bool flag = true;
				TabStrip parentTabStrip = base.ParentTabStrip;
				if (parentTabStrip != null)
				{
					flag = parentTabStrip.Enabled;
				}
				return this.Enabled && flag && !this.Selected;
			}
		}

		// Token: 0x060002CE RID: 718 RVA: 0x0000D708 File Offset: 0x0000C708
		private void RenderBeginAnchor(HtmlTextWriter writer)
		{
			if (this.RenderAnchor)
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Href, "javascript:" + this.AnchorHref);
				if (this.AccessKey != string.Empty)
				{
					writer.AddAttribute(HtmlTextWriterAttribute.Accesskey, this.AccessKey);
				}
				if (this.TabIndex != 0)
				{
					writer.AddAttribute(HtmlTextWriterAttribute.Tabindex, this.TabIndex.ToString());
				}
				string str = string.Empty;
				if (base.CurrentStyle["text-decoration"] != null)
				{
					str = str + "text-decoration:" + base.CurrentStyle["text-decoration"] + ";";
				}
				if (base.CurrentStyle["cursor"] != null)
				{
					str = str + "cursor:" + base.CurrentStyle["cursor"] + ";";
				}
				string text = base.CurrentStyle["color"];
				if (text != null && text != string.Empty)
				{
					writer.AddStyleAttribute(HtmlTextWriterStyle.Color, text);
				}
				writer.RenderBeginTag(HtmlTextWriterTag.A);
			}
		}

		// Token: 0x060002CF RID: 719 RVA: 0x0000D814 File Offset: 0x0000C814
		private void RenderEndAnchor(HtmlTextWriter writer)
		{
			if (this.RenderAnchor)
			{
				writer.RenderEndTag();
			}
		}

		// Token: 0x060002D0 RID: 720 RVA: 0x0000D830 File Offset: 0x0000C830
		protected override void RenderImage(HtmlTextWriter writer, string imageUrl)
		{
			this.RenderBeginAnchor(writer);
			base.RenderImage(writer, imageUrl);
			this.RenderEndAnchor(writer);
		}

		// Token: 0x060002D1 RID: 721 RVA: 0x0000D854 File Offset: 0x0000C854
		protected override void RenderText(HtmlTextWriter writer, string text)
		{
			this.RenderBeginAnchor(writer);
			base.RenderText(writer, text);
			this.RenderEndAnchor(writer);
		}
	}
}
