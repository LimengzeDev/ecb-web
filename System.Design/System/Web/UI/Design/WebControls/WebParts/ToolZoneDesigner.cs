using System;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Design;
using System.Security.Permissions;
using System.Web.UI.WebControls.WebParts;

namespace System.Web.UI.Design.WebControls.WebParts
{
	// Token: 0x02000150 RID: 336
	[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
	public class ToolZoneDesigner : WebZoneDesigner
	{
		// Token: 0x1700029D RID: 669
		// (get) Token: 0x06000BD6 RID: 3030 RVA: 0x0004B438 File Offset: 0x00049638
		public override DesignerActionListCollection ActionLists
		{
			get
			{
				DesignerActionListCollection designerActionListCollection = new DesignerActionListCollection();
				designerActionListCollection.AddRange(base.ActionLists);
				designerActionListCollection.Add(new ToolZoneDesigner.ToolZoneDesignerActionList(this));
				return designerActionListCollection;
			}
		}

		// Token: 0x1700029E RID: 670
		// (get) Token: 0x06000BD7 RID: 3031 RVA: 0x0004B468 File Offset: 0x00049668
		// (set) Token: 0x06000BD8 RID: 3032 RVA: 0x0004B491 File Offset: 0x00049691
		private protected bool ViewInBrowseMode
		{
			protected get
			{
				object obj = base.DesignerState["ViewInBrowseMode"];
				return obj != null && (bool)obj;
			}
			private set
			{
				if (value != this.ViewInBrowseMode)
				{
					base.DesignerState["ViewInBrowseMode"] = value;
					this.UpdateDesignTimeHtml();
				}
			}
		}

		// Token: 0x06000BD9 RID: 3033 RVA: 0x0004B4B8 File Offset: 0x000496B8
		public override void Initialize(IComponent component)
		{
			ControlDesigner.VerifyInitializeArgument(component, typeof(ToolZone));
			base.Initialize(component);
		}

		// Token: 0x02000460 RID: 1120
		private class ToolZoneDesignerActionList : DesignerActionList
		{
			// Token: 0x0600298C RID: 10636 RVA: 0x000FAAB7 File Offset: 0x000F8CB7
			public ToolZoneDesignerActionList(ToolZoneDesigner parent) : base(parent.Component)
			{
				this._parent = parent;
			}

			// Token: 0x170008C7 RID: 2247
			// (get) Token: 0x0600298D RID: 10637 RVA: 0x00003B0F File Offset: 0x00001D0F
			// (set) Token: 0x0600298E RID: 10638 RVA: 0x00003937 File Offset: 0x00001B37
			public override bool AutoShow
			{
				get
				{
					return true;
				}
				set
				{
				}
			}

			// Token: 0x170008C8 RID: 2248
			// (get) Token: 0x0600298F RID: 10639 RVA: 0x000FAACC File Offset: 0x000F8CCC
			// (set) Token: 0x06002990 RID: 10640 RVA: 0x000FAAD9 File Offset: 0x000F8CD9
			public bool ViewInBrowseMode
			{
				get
				{
					return this._parent.ViewInBrowseMode;
				}
				set
				{
					this._parent.ViewInBrowseMode = value;
				}
			}

			// Token: 0x06002991 RID: 10641 RVA: 0x000FAAE8 File Offset: 0x000F8CE8
			public override DesignerActionItemCollection GetSortedActionItems()
			{
				return new DesignerActionItemCollection
				{
					new DesignerActionPropertyItem("ViewInBrowseMode", SR.GetString("ToolZoneDesigner_ViewInBrowseMode"), string.Empty, SR.GetString("ToolZoneDesigner_ViewInBrowseModeDesc"))
					{
						ShowInSourceView = false
					}
				};
			}

			// Token: 0x04001D4F RID: 7503
			private ToolZoneDesigner _parent;
		}
	}
}
