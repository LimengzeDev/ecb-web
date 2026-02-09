using System;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Drawing.Design;
using System.Runtime.Serialization;

namespace System.Windows.Forms.Design
{
	// Token: 0x0200033D RID: 829
	[Serializable]
	internal class TabControlToolboxItem : ToolboxItem
	{
		// Token: 0x060020AB RID: 8363 RVA: 0x000C6650 File Offset: 0x000C4850
		public TabControlToolboxItem() : base(typeof(TabControl))
		{
		}

		// Token: 0x060020AC RID: 8364 RVA: 0x0008C067 File Offset: 0x0008A267
		private TabControlToolboxItem(SerializationInfo info, StreamingContext context)
		{
			this.Deserialize(info, context);
		}

		// Token: 0x060020AD RID: 8365 RVA: 0x000C6664 File Offset: 0x000C4864
		protected override IComponent[] CreateComponentsCore(IDesignerHost host)
		{
			IComponent[] array = base.CreateComponentsCore(host);
			if (array != null && array.Length != 0 && array[0] is TabControl)
			{
				TabControl tabControl = (TabControl)array[0];
				tabControl.ShowToolTips = true;
			}
			return array;
		}
	}
}
