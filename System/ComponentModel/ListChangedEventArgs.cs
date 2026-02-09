using System;
using System.Security.Permissions;

namespace System.ComponentModel
{
	// Token: 0x02000583 RID: 1411
	[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
	public class ListChangedEventArgs : EventArgs
	{
		// Token: 0x0600341F RID: 13343 RVA: 0x000E40CE File Offset: 0x000E22CE
		public ListChangedEventArgs(ListChangedType listChangedType, int newIndex) : this(listChangedType, newIndex, -1)
		{
		}

		// Token: 0x06003420 RID: 13344 RVA: 0x000E40D9 File Offset: 0x000E22D9
		public ListChangedEventArgs(ListChangedType listChangedType, int newIndex, PropertyDescriptor propDesc) : this(listChangedType, newIndex)
		{
			this.propDesc = propDesc;
			this.oldIndex = newIndex;
		}

		// Token: 0x06003421 RID: 13345 RVA: 0x000E40F1 File Offset: 0x000E22F1
		public ListChangedEventArgs(ListChangedType listChangedType, PropertyDescriptor propDesc)
		{
			this.listChangedType = listChangedType;
			this.propDesc = propDesc;
		}

		// Token: 0x06003422 RID: 13346 RVA: 0x000E4107 File Offset: 0x000E2307
		public ListChangedEventArgs(ListChangedType listChangedType, int newIndex, int oldIndex)
		{
			this.listChangedType = listChangedType;
			this.newIndex = newIndex;
			this.oldIndex = oldIndex;
		}

		// Token: 0x17000CB6 RID: 3254
		// (get) Token: 0x06003423 RID: 13347 RVA: 0x000E4124 File Offset: 0x000E2324
		public ListChangedType ListChangedType
		{
			get
			{
				return this.listChangedType;
			}
		}

		// Token: 0x17000CB7 RID: 3255
		// (get) Token: 0x06003424 RID: 13348 RVA: 0x000E412C File Offset: 0x000E232C
		public int NewIndex
		{
			get
			{
				return this.newIndex;
			}
		}

		// Token: 0x17000CB8 RID: 3256
		// (get) Token: 0x06003425 RID: 13349 RVA: 0x000E4134 File Offset: 0x000E2334
		public int OldIndex
		{
			get
			{
				return this.oldIndex;
			}
		}

		// Token: 0x17000CB9 RID: 3257
		// (get) Token: 0x06003426 RID: 13350 RVA: 0x000E413C File Offset: 0x000E233C
		public PropertyDescriptor PropertyDescriptor
		{
			get
			{
				return this.propDesc;
			}
		}

		// Token: 0x040029B8 RID: 10680
		private ListChangedType listChangedType;

		// Token: 0x040029B9 RID: 10681
		private int newIndex;

		// Token: 0x040029BA RID: 10682
		private int oldIndex;

		// Token: 0x040029BB RID: 10683
		private PropertyDescriptor propDesc;
	}
}
