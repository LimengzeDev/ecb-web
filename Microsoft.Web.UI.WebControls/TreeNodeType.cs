using System;
using System.ComponentModel;
using System.Web.UI;

namespace Microsoft.Web.UI.WebControls
{
	// Token: 0x02000034 RID: 52
	[ParseChildren(true)]
	[ToolboxItem(false)]
	public class TreeNodeType : TreeBase
	{
		// Token: 0x06000364 RID: 868 RVA: 0x0000FCC0 File Offset: 0x0000ECC0
		public override string ToString()
		{
			if (this.Type != string.Empty)
			{
				return this.Type;
			}
			return base.ToString();
		}

		// Token: 0x170000DF RID: 223
		// (get) Token: 0x06000365 RID: 869 RVA: 0x0000FCEC File Offset: 0x0000ECEC
		// (set) Token: 0x06000366 RID: 870 RVA: 0x0000FD18 File Offset: 0x0000ED18
		[Category("Behavior")]
		[PersistenceMode(PersistenceMode.Attribute)]
		[ResDescription("TreeExpandable")]
		[DefaultValue(ExpandableValue.Auto)]
		public ExpandableValue Expandable
		{
			get
			{
				object obj = base.ViewState["Expandable"];
				if (obj != null)
				{
					return (ExpandableValue)obj;
				}
				return ExpandableValue.Auto;
			}
			set
			{
				base.ViewState["Expandable"] = value;
			}
		}

		// Token: 0x170000E0 RID: 224
		// (get) Token: 0x06000367 RID: 871 RVA: 0x0000FD3C File Offset: 0x0000ED3C
		// (set) Token: 0x06000368 RID: 872 RVA: 0x0000FD6C File Offset: 0x0000ED6C
		[PersistenceMode(PersistenceMode.Attribute)]
		[ResDescription("TreeNodeTypeName")]
		[DefaultValue("")]
		[Category("Data")]
		public string Type
		{
			get
			{
				object obj = base.ViewState["Type"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				base.ViewState["Type"] = value;
			}
		}

		// Token: 0x170000E1 RID: 225
		// (get) Token: 0x06000369 RID: 873 RVA: 0x0000FD8C File Offset: 0x0000ED8C
		// (set) Token: 0x0600036A RID: 874 RVA: 0x0000FDBC File Offset: 0x0000EDBC
		[DefaultValue("")]
		[PersistenceMode(PersistenceMode.Attribute)]
		[ResDescription("TreeNavigateUrl")]
		[Category("Behavior")]
		public string NavigateUrl
		{
			get
			{
				object obj = base.ViewState["NavigateUrl"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				base.ViewState["NavigateUrl"] = value;
			}
		}

		// Token: 0x0600036B RID: 875 RVA: 0x0000FDDC File Offset: 0x0000EDDC
		protected override void RenderUpLevelPath(HtmlTextWriter output)
		{
			if (this.Type != string.Empty)
			{
				output.AddAttribute("Type", this.Type);
			}
			if (this.NavigateUrl != string.Empty)
			{
				output.AddAttribute("NavigateUrl", this.NavigateUrl);
			}
			if (this.Expandable == ExpandableValue.Always)
			{
				output.AddAttribute("Expandable", "always");
			}
			else if (this.Expandable == ExpandableValue.CheckOnce)
			{
				output.AddAttribute("Expandable", "checkOnce");
			}
			this.AddAttributesToRender(output);
			output.RenderBeginTag("tvns:treenodetype");
			base.RenderUpLevelPath(output);
			output.RenderEndTag();
		}

		// Token: 0x0600036C RID: 876 RVA: 0x0000FE84 File Offset: 0x0000EE84
		protected override void RenderDownLevelPath(HtmlTextWriter output)
		{
		}

		// Token: 0x0600036D RID: 877 RVA: 0x0000FE94 File Offset: 0x0000EE94
		protected override void RenderDesignerPath(HtmlTextWriter output)
		{
		}
	}
}
