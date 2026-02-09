using System;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Drawing.Design;
using System.Runtime.Serialization;

namespace System.Windows.Forms.Design
{
	// Token: 0x02000293 RID: 659
	[Serializable]
	internal class AutoSizeToolboxItem : ToolboxItem
	{
		// Token: 0x0600190F RID: 6415 RVA: 0x0008C056 File Offset: 0x0008A256
		public AutoSizeToolboxItem()
		{
		}

		// Token: 0x06001910 RID: 6416 RVA: 0x0008C05E File Offset: 0x0008A25E
		public AutoSizeToolboxItem(Type toolType) : base(toolType)
		{
		}

		// Token: 0x06001911 RID: 6417 RVA: 0x0008C067 File Offset: 0x0008A267
		private AutoSizeToolboxItem(SerializationInfo info, StreamingContext context)
		{
			this.Deserialize(info, context);
		}

		// Token: 0x06001912 RID: 6418 RVA: 0x0008C078 File Offset: 0x0008A278
		protected override IComponent[] CreateComponentsCore(IDesignerHost host)
		{
			IComponent[] array = base.CreateComponentsCore(host);
			if (array != null && array.Length != 0 && array[0] is Control)
			{
				Control control = array[0] as Control;
				control.AutoSize = true;
			}
			return array;
		}
	}
}
