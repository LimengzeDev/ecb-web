using System;

namespace System.Windows.Forms.PropertyGridInternal
{
	// Token: 0x02000488 RID: 1160
	internal class DetailsButtonAccessibleObject : Control.ControlAccessibleObject
	{
		// Token: 0x06004E3E RID: 20030 RVA: 0x00141122 File Offset: 0x0013F322
		public DetailsButtonAccessibleObject(DetailsButton owner) : base(owner)
		{
			this.ownerItem = owner;
		}

		// Token: 0x06004E3F RID: 20031 RVA: 0x0000E244 File Offset: 0x0000C444
		internal override bool IsIAccessibleExSupported()
		{
			return true;
		}

		// Token: 0x06004E40 RID: 20032 RVA: 0x00141132 File Offset: 0x0013F332
		internal override object GetPropertyValue(int propertyID)
		{
			if (propertyID == 30003)
			{
				return 50000;
			}
			return base.GetPropertyValue(propertyID);
		}

		// Token: 0x06004E41 RID: 20033 RVA: 0x0014114E File Offset: 0x0013F34E
		internal override bool IsPatternSupported(int patternId)
		{
			return patternId == 10005 || base.IsPatternSupported(patternId);
		}

		// Token: 0x17001362 RID: 4962
		// (get) Token: 0x06004E42 RID: 20034 RVA: 0x00141161 File Offset: 0x0013F361
		internal override UnsafeNativeMethods.ExpandCollapseState ExpandCollapseState
		{
			get
			{
				if (!this.ownerItem.Expanded)
				{
					return UnsafeNativeMethods.ExpandCollapseState.Collapsed;
				}
				return UnsafeNativeMethods.ExpandCollapseState.Expanded;
			}
		}

		// Token: 0x06004E43 RID: 20035 RVA: 0x00141173 File Offset: 0x0013F373
		internal override void Expand()
		{
			if (this.ownerItem != null && !this.ownerItem.Expanded)
			{
				this.DoDefaultAction();
			}
		}

		// Token: 0x06004E44 RID: 20036 RVA: 0x00141190 File Offset: 0x0013F390
		internal override void Collapse()
		{
			if (this.ownerItem != null && this.ownerItem.Expanded)
			{
				this.DoDefaultAction();
			}
		}

		// Token: 0x04003344 RID: 13124
		private DetailsButton ownerItem;
	}
}
