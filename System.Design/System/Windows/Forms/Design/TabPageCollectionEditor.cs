using System;
using System.ComponentModel.Design;

namespace System.Windows.Forms.Design
{
	// Token: 0x02000342 RID: 834
	internal class TabPageCollectionEditor : CollectionEditor
	{
		// Token: 0x06002129 RID: 8489 RVA: 0x000CAD74 File Offset: 0x000C8F74
		public TabPageCollectionEditor() : base(typeof(TabControl.TabPageCollection))
		{
		}

		// Token: 0x0600212A RID: 8490 RVA: 0x000CAD88 File Offset: 0x000C8F88
		protected override object SetItems(object editValue, object[] value)
		{
			TabControl tabControl = base.Context.Instance as TabControl;
			if (tabControl != null)
			{
				tabControl.SuspendLayout();
			}
			object result = base.SetItems(editValue, value);
			if (tabControl != null)
			{
				tabControl.ResumeLayout();
			}
			return result;
		}

		// Token: 0x0600212B RID: 8491 RVA: 0x000CADC4 File Offset: 0x000C8FC4
		protected override object CreateInstance(Type itemType)
		{
			object obj = base.CreateInstance(itemType);
			TabPage tabPage = obj as TabPage;
			tabPage.UseVisualStyleBackColor = true;
			return tabPage;
		}
	}
}
