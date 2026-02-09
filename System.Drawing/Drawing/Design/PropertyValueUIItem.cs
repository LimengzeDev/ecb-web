using System;
using System.Security.Permissions;

namespace System.Drawing.Design
{
	// Token: 0x02000079 RID: 121
	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	public class PropertyValueUIItem
	{
		// Token: 0x06000861 RID: 2145 RVA: 0x00020DB7 File Offset: 0x0001EFB7
		public PropertyValueUIItem(Image uiItemImage, PropertyValueUIItemInvokeHandler handler, string tooltip)
		{
			this.itemImage = uiItemImage;
			this.handler = handler;
			if (this.itemImage == null)
			{
				throw new ArgumentNullException("uiItemImage");
			}
			if (handler == null)
			{
				throw new ArgumentNullException("handler");
			}
			this.tooltip = tooltip;
		}

		// Token: 0x17000321 RID: 801
		// (get) Token: 0x06000862 RID: 2146 RVA: 0x00020DF5 File Offset: 0x0001EFF5
		public virtual Image Image
		{
			get
			{
				return this.itemImage;
			}
		}

		// Token: 0x17000322 RID: 802
		// (get) Token: 0x06000863 RID: 2147 RVA: 0x00020DFD File Offset: 0x0001EFFD
		public virtual PropertyValueUIItemInvokeHandler InvokeHandler
		{
			get
			{
				return this.handler;
			}
		}

		// Token: 0x17000323 RID: 803
		// (get) Token: 0x06000864 RID: 2148 RVA: 0x00020E05 File Offset: 0x0001F005
		public virtual string ToolTip
		{
			get
			{
				return this.tooltip;
			}
		}

		// Token: 0x06000865 RID: 2149 RVA: 0x00015265 File Offset: 0x00013465
		public virtual void Reset()
		{
		}

		// Token: 0x04000708 RID: 1800
		private Image itemImage;

		// Token: 0x04000709 RID: 1801
		private PropertyValueUIItemInvokeHandler handler;

		// Token: 0x0400070A RID: 1802
		private string tooltip;
	}
}
