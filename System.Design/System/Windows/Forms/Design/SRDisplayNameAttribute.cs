using System;
using System.ComponentModel;
using System.Design;

namespace System.Windows.Forms.Design
{
	// Token: 0x02000333 RID: 819
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method | AttributeTargets.Property | AttributeTargets.Event)]
	internal sealed class SRDisplayNameAttribute : DisplayNameAttribute
	{
		// Token: 0x0600206A RID: 8298 RVA: 0x000C4616 File Offset: 0x000C2816
		public SRDisplayNameAttribute(string displayName) : base(displayName)
		{
		}

		// Token: 0x170006E0 RID: 1760
		// (get) Token: 0x0600206B RID: 8299 RVA: 0x000C461F File Offset: 0x000C281F
		public override string DisplayName
		{
			get
			{
				if (!this.replaced)
				{
					this.replaced = true;
					base.DisplayNameValue = SR.GetString(base.DisplayName);
				}
				return base.DisplayName;
			}
		}

		// Token: 0x040018DA RID: 6362
		private bool replaced;
	}
}
