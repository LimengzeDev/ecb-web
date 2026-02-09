using System;
using System.Reflection;

namespace System.Xml.Serialization
{
	// Token: 0x02000148 RID: 328
	internal class ChoiceIdentifierAccessor : Accessor
	{
		// Token: 0x170004C9 RID: 1225
		// (get) Token: 0x06001744 RID: 5956 RVA: 0x00067804 File Offset: 0x00065A04
		// (set) Token: 0x06001745 RID: 5957 RVA: 0x0006780C File Offset: 0x00065A0C
		internal string MemberName
		{
			get
			{
				return this.memberName;
			}
			set
			{
				this.memberName = value;
			}
		}

		// Token: 0x170004CA RID: 1226
		// (get) Token: 0x06001746 RID: 5958 RVA: 0x00067815 File Offset: 0x00065A15
		// (set) Token: 0x06001747 RID: 5959 RVA: 0x0006781D File Offset: 0x00065A1D
		internal string[] MemberIds
		{
			get
			{
				return this.memberIds;
			}
			set
			{
				this.memberIds = value;
			}
		}

		// Token: 0x170004CB RID: 1227
		// (get) Token: 0x06001748 RID: 5960 RVA: 0x00067826 File Offset: 0x00065A26
		// (set) Token: 0x06001749 RID: 5961 RVA: 0x0006782E File Offset: 0x00065A2E
		internal MemberInfo MemberInfo
		{
			get
			{
				return this.memberInfo;
			}
			set
			{
				this.memberInfo = value;
			}
		}

		// Token: 0x04000ACF RID: 2767
		private string memberName;

		// Token: 0x04000AD0 RID: 2768
		private string[] memberIds;

		// Token: 0x04000AD1 RID: 2769
		private MemberInfo memberInfo;
	}
}
