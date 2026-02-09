using System;

namespace System.Windows.Forms
{
	// Token: 0x0200031D RID: 797
	internal class PropertyGridToolStrip : ToolStrip
	{
		// Token: 0x060031C3 RID: 12739 RVA: 0x000E9152 File Offset: 0x000E7352
		public PropertyGridToolStrip(PropertyGrid parentPropertyGrid)
		{
			this._parentPropertyGrid = parentPropertyGrid;
		}

		// Token: 0x17000C5F RID: 3167
		// (get) Token: 0x060031C4 RID: 12740 RVA: 0x0000E244 File Offset: 0x0000C444
		internal override bool SupportsUiaProviders
		{
			get
			{
				return true;
			}
		}

		// Token: 0x060031C5 RID: 12741 RVA: 0x000E9161 File Offset: 0x000E7361
		protected override AccessibleObject CreateAccessibilityInstance()
		{
			return new PropertyGridToolStripAccessibleObject(this, this._parentPropertyGrid);
		}

		// Token: 0x04001E21 RID: 7713
		private PropertyGrid _parentPropertyGrid;
	}
}
