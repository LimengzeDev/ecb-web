using System;

namespace System.Web.UI
{
	// Token: 0x02000322 RID: 802
	[AttributeUsage(AttributeTargets.Class)]
	public sealed class ValidationPropertyAttribute : Attribute
	{
		// Token: 0x060025A9 RID: 9641 RVA: 0x0007C5B8 File Offset: 0x0007A7B8
		public ValidationPropertyAttribute(string name)
		{
			this.name = name;
		}

		// Token: 0x17000A64 RID: 2660
		// (get) Token: 0x060025AA RID: 9642 RVA: 0x0007C5C7 File Offset: 0x0007A7C7
		public string Name
		{
			get
			{
				return this.name;
			}
		}

		// Token: 0x04001D76 RID: 7542
		private readonly string name;
	}
}
