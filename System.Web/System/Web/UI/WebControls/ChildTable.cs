using System;
using System.ComponentModel;

namespace System.Web.UI.WebControls
{
	// Token: 0x02000393 RID: 915
	[ToolboxItem(false)]
	[SupportsEventValidation]
	internal class ChildTable : Table
	{
		// Token: 0x06002BAF RID: 11183 RVA: 0x0008EB78 File Offset: 0x0008CD78
		internal ChildTable() : this(1)
		{
		}

		// Token: 0x06002BB0 RID: 11184 RVA: 0x0008EB81 File Offset: 0x0008CD81
		internal ChildTable(int parentLevel)
		{
			this._parentLevel = parentLevel;
			this._parentIDSet = false;
		}

		// Token: 0x06002BB1 RID: 11185 RVA: 0x0008EB97 File Offset: 0x0008CD97
		internal ChildTable(string parentID)
		{
			this._parentID = parentID;
			this._parentIDSet = true;
		}

		// Token: 0x06002BB2 RID: 11186 RVA: 0x0008EBB0 File Offset: 0x0008CDB0
		protected override void AddAttributesToRender(HtmlTextWriter writer)
		{
			base.AddAttributesToRender(writer);
			string parentID = this._parentID;
			if (!this._parentIDSet)
			{
				parentID = this.GetParentID();
			}
			if (parentID != null)
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Id, parentID);
			}
		}

		// Token: 0x06002BB3 RID: 11187 RVA: 0x0008EBE8 File Offset: 0x0008CDE8
		private string GetParentID()
		{
			if (this.ID != null)
			{
				return null;
			}
			Control control = this;
			for (int i = 0; i < this._parentLevel; i++)
			{
				control = control.Parent;
				if (control == null)
				{
					break;
				}
			}
			if (control != null)
			{
				string id = control.ID;
				if (!string.IsNullOrEmpty(id))
				{
					return control.ClientID;
				}
			}
			return null;
		}

		// Token: 0x04001F1A RID: 7962
		private int _parentLevel;

		// Token: 0x04001F1B RID: 7963
		private string _parentID;

		// Token: 0x04001F1C RID: 7964
		private bool _parentIDSet;
	}
}
