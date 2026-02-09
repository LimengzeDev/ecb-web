using System;
using System.ComponentModel;

namespace System.Windows.Forms
{
	// Token: 0x020002AD RID: 685
	public sealed class LayoutEventArgs : EventArgs
	{
		// Token: 0x060027D6 RID: 10198 RVA: 0x000BA060 File Offset: 0x000B8260
		public LayoutEventArgs(IComponent affectedComponent, string affectedProperty)
		{
			this.affectedComponent = affectedComponent;
			this.affectedProperty = affectedProperty;
		}

		// Token: 0x060027D7 RID: 10199 RVA: 0x000BA076 File Offset: 0x000B8276
		public LayoutEventArgs(Control affectedControl, string affectedProperty) : this(affectedControl, affectedProperty)
		{
		}

		// Token: 0x170009AC RID: 2476
		// (get) Token: 0x060027D8 RID: 10200 RVA: 0x000BA080 File Offset: 0x000B8280
		public IComponent AffectedComponent
		{
			get
			{
				return this.affectedComponent;
			}
		}

		// Token: 0x170009AD RID: 2477
		// (get) Token: 0x060027D9 RID: 10201 RVA: 0x000BA088 File Offset: 0x000B8288
		public Control AffectedControl
		{
			get
			{
				return this.affectedComponent as Control;
			}
		}

		// Token: 0x170009AE RID: 2478
		// (get) Token: 0x060027DA RID: 10202 RVA: 0x000BA095 File Offset: 0x000B8295
		public string AffectedProperty
		{
			get
			{
				return this.affectedProperty;
			}
		}

		// Token: 0x04001170 RID: 4464
		private readonly IComponent affectedComponent;

		// Token: 0x04001171 RID: 4465
		private readonly string affectedProperty;
	}
}
