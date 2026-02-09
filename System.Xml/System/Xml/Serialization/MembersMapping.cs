using System;

namespace System.Xml.Serialization
{
	// Token: 0x02000157 RID: 343
	internal class MembersMapping : TypeMapping
	{
		// Token: 0x1700050B RID: 1291
		// (get) Token: 0x060017D4 RID: 6100 RVA: 0x0006870E File Offset: 0x0006690E
		// (set) Token: 0x060017D5 RID: 6101 RVA: 0x00068716 File Offset: 0x00066916
		internal MemberMapping[] Members
		{
			get
			{
				return this.members;
			}
			set
			{
				this.members = value;
			}
		}

		// Token: 0x1700050C RID: 1292
		// (get) Token: 0x060017D6 RID: 6102 RVA: 0x0006871F File Offset: 0x0006691F
		// (set) Token: 0x060017D7 RID: 6103 RVA: 0x00068727 File Offset: 0x00066927
		internal MemberMapping XmlnsMember
		{
			get
			{
				return this.xmlnsMember;
			}
			set
			{
				this.xmlnsMember = value;
			}
		}

		// Token: 0x1700050D RID: 1293
		// (get) Token: 0x060017D8 RID: 6104 RVA: 0x00068730 File Offset: 0x00066930
		// (set) Token: 0x060017D9 RID: 6105 RVA: 0x00068738 File Offset: 0x00066938
		internal bool HasWrapperElement
		{
			get
			{
				return this.hasWrapperElement;
			}
			set
			{
				this.hasWrapperElement = value;
			}
		}

		// Token: 0x1700050E RID: 1294
		// (get) Token: 0x060017DA RID: 6106 RVA: 0x00068741 File Offset: 0x00066941
		// (set) Token: 0x060017DB RID: 6107 RVA: 0x00068749 File Offset: 0x00066949
		internal bool ValidateRpcWrapperElement
		{
			get
			{
				return this.validateRpcWrapperElement;
			}
			set
			{
				this.validateRpcWrapperElement = value;
			}
		}

		// Token: 0x1700050F RID: 1295
		// (get) Token: 0x060017DC RID: 6108 RVA: 0x00068752 File Offset: 0x00066952
		// (set) Token: 0x060017DD RID: 6109 RVA: 0x0006875A File Offset: 0x0006695A
		internal bool WriteAccessors
		{
			get
			{
				return this.writeAccessors;
			}
			set
			{
				this.writeAccessors = value;
			}
		}

		// Token: 0x04000B03 RID: 2819
		private MemberMapping[] members;

		// Token: 0x04000B04 RID: 2820
		private bool hasWrapperElement = true;

		// Token: 0x04000B05 RID: 2821
		private bool validateRpcWrapperElement;

		// Token: 0x04000B06 RID: 2822
		private bool writeAccessors = true;

		// Token: 0x04000B07 RID: 2823
		private MemberMapping xmlnsMember;
	}
}
