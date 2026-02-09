using System;
using System.ComponentModel;
using System.ComponentModel.Design.Serialization;

namespace System.Windows.Forms.Design
{
	// Token: 0x0200035F RID: 863
	internal class ToolStripMenuItemCodeDomSerializer : CodeDomSerializer
	{
		// Token: 0x0600230A RID: 8970 RVA: 0x000D97D3 File Offset: 0x000D79D3
		public override object Deserialize(IDesignerSerializationManager manager, object codeObject)
		{
			return this.GetBaseSerializer(manager).Deserialize(manager, codeObject);
		}

		// Token: 0x0600230B RID: 8971 RVA: 0x000D97E3 File Offset: 0x000D79E3
		private CodeDomSerializer GetBaseSerializer(IDesignerSerializationManager manager)
		{
			return (CodeDomSerializer)manager.GetSerializer(typeof(Component), typeof(CodeDomSerializer));
		}

		// Token: 0x0600230C RID: 8972 RVA: 0x000D9804 File Offset: 0x000D7A04
		public override object Serialize(IDesignerSerializationManager manager, object value)
		{
			ToolStripMenuItem toolStripMenuItem = value as ToolStripMenuItem;
			ToolStrip currentParent = toolStripMenuItem.GetCurrentParent();
			if (toolStripMenuItem != null && !toolStripMenuItem.IsOnDropDown && currentParent != null && currentParent.Site == null)
			{
				return null;
			}
			CodeDomSerializer codeDomSerializer = (CodeDomSerializer)manager.GetSerializer(typeof(ImageList).BaseType, typeof(CodeDomSerializer));
			return codeDomSerializer.Serialize(manager, value);
		}
	}
}
