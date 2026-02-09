using System;
using System.Collections.Generic;
using System.Design;

namespace System.Windows.Forms.Design
{
	// Token: 0x02000310 RID: 784
	internal class MaskDescriptorComparer : IComparer<MaskDescriptor>
	{
		// Token: 0x06001EF7 RID: 7927 RVA: 0x000B8F02 File Offset: 0x000B7102
		public MaskDescriptorComparer(MaskDescriptorComparer.SortType sortType, SortOrder sortOrder)
		{
			this.sortType = sortType;
			this.sortOrder = sortOrder;
		}

		// Token: 0x06001EF8 RID: 7928 RVA: 0x000B8F18 File Offset: 0x000B7118
		public int Compare(MaskDescriptor maskDescriptorA, MaskDescriptor maskDescriptorB)
		{
			if (maskDescriptorA == null || maskDescriptorB == null)
			{
				return 0;
			}
			string strA;
			string strB;
			switch (this.sortType)
			{
			default:
				strA = maskDescriptorA.Name;
				strB = maskDescriptorB.Name;
				break;
			case MaskDescriptorComparer.SortType.BySample:
				strA = maskDescriptorA.Sample;
				strB = maskDescriptorB.Sample;
				break;
			case MaskDescriptorComparer.SortType.ByValidatingTypeName:
				strA = ((maskDescriptorA.ValidatingType == null) ? SR.GetString("MaskDescriptorValidatingTypeNone") : maskDescriptorA.ValidatingType.Name);
				strB = ((maskDescriptorB.ValidatingType == null) ? SR.GetString("MaskDescriptorValidatingTypeNone") : maskDescriptorB.ValidatingType.Name);
				break;
			}
			int num = string.Compare(strA, strB);
			if (this.sortOrder != SortOrder.Descending)
			{
				return num;
			}
			return -num;
		}

		// Token: 0x06001EF9 RID: 7929 RVA: 0x000B8FC7 File Offset: 0x000B71C7
		public int GetHashCode(MaskDescriptor maskDescriptor)
		{
			if (maskDescriptor != null)
			{
				return maskDescriptor.GetHashCode();
			}
			return 0;
		}

		// Token: 0x06001EFA RID: 7930 RVA: 0x000B8FD4 File Offset: 0x000B71D4
		public bool Equals(MaskDescriptor maskDescriptorA, MaskDescriptor maskDescriptorB)
		{
			if (!MaskDescriptor.IsValidMaskDescriptor(maskDescriptorA) || !MaskDescriptor.IsValidMaskDescriptor(maskDescriptorB))
			{
				return maskDescriptorA == maskDescriptorB;
			}
			return maskDescriptorA.Equals(maskDescriptorB);
		}

		// Token: 0x040017E0 RID: 6112
		private SortOrder sortOrder;

		// Token: 0x040017E1 RID: 6113
		private MaskDescriptorComparer.SortType sortType;

		// Token: 0x02000583 RID: 1411
		public enum SortType
		{
			// Token: 0x0400219E RID: 8606
			ByName,
			// Token: 0x0400219F RID: 8607
			BySample,
			// Token: 0x040021A0 RID: 8608
			ByValidatingTypeName
		}
	}
}
