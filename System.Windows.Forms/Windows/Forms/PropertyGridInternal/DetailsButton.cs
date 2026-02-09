using System;

namespace System.Windows.Forms.PropertyGridInternal
{
	// Token: 0x02000487 RID: 1159
	internal class DetailsButton : Button
	{
		// Token: 0x06004E3B RID: 20027 RVA: 0x001410F0 File Offset: 0x0013F2F0
		public DetailsButton(GridErrorDlg form)
		{
			this.parent = form;
		}

		// Token: 0x17001361 RID: 4961
		// (get) Token: 0x06004E3C RID: 20028 RVA: 0x001410FF File Offset: 0x0013F2FF
		public bool Expanded
		{
			get
			{
				return this.parent.DetailsButtonExpanded;
			}
		}

		// Token: 0x06004E3D RID: 20029 RVA: 0x0014110C File Offset: 0x0013F30C
		protected override AccessibleObject CreateAccessibilityInstance()
		{
			if (AccessibilityImprovements.Level1)
			{
				return new DetailsButtonAccessibleObject(this);
			}
			return base.CreateAccessibilityInstance();
		}

		// Token: 0x04003343 RID: 13123
		private GridErrorDlg parent;
	}
}
