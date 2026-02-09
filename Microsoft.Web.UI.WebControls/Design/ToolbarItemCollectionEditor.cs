using System;

namespace Microsoft.Web.UI.WebControls.Design
{
	// Token: 0x0200003B RID: 59
	public class ToolbarItemCollectionEditor : ItemCollectionEditor
	{
		// Token: 0x060003CF RID: 975 RVA: 0x00011E7C File Offset: 0x00010E7C
		public ToolbarItemCollectionEditor(Type type) : base(type)
		{
		}

		// Token: 0x060003D0 RID: 976 RVA: 0x00011E90 File Offset: 0x00010E90
		protected override Type[] CreateNewItemTypes()
		{
			return new Type[]
			{
				typeof(ToolbarButton),
				typeof(ToolbarCheckButton),
				typeof(ToolbarCheckGroup),
				typeof(ToolbarLabel),
				typeof(ToolbarSeparator),
				typeof(ToolbarTextBox),
				typeof(ToolbarDropDownList)
			};
		}
	}
}
