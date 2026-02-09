using System;
using System.Security.Permissions;

namespace System.ComponentModel
{
	// Token: 0x02000586 RID: 1414
	[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
	public class ListSortDescription
	{
		// Token: 0x0600342B RID: 13355 RVA: 0x000E4144 File Offset: 0x000E2344
		public ListSortDescription(PropertyDescriptor property, ListSortDirection direction)
		{
			this.property = property;
			this.sortDirection = direction;
		}

		// Token: 0x17000CBA RID: 3258
		// (get) Token: 0x0600342C RID: 13356 RVA: 0x000E415A File Offset: 0x000E235A
		// (set) Token: 0x0600342D RID: 13357 RVA: 0x000E4162 File Offset: 0x000E2362
		public PropertyDescriptor PropertyDescriptor
		{
			get
			{
				return this.property;
			}
			set
			{
				this.property = value;
			}
		}

		// Token: 0x17000CBB RID: 3259
		// (get) Token: 0x0600342E RID: 13358 RVA: 0x000E416B File Offset: 0x000E236B
		// (set) Token: 0x0600342F RID: 13359 RVA: 0x000E4173 File Offset: 0x000E2373
		public ListSortDirection SortDirection
		{
			get
			{
				return this.sortDirection;
			}
			set
			{
				this.sortDirection = value;
			}
		}

		// Token: 0x040029C5 RID: 10693
		private PropertyDescriptor property;

		// Token: 0x040029C6 RID: 10694
		private ListSortDirection sortDirection;
	}
}
