using System;

namespace System.Web.UI
{
	// Token: 0x02000260 RID: 608
	[AttributeUsage(AttributeTargets.Class)]
	public sealed class ControlBuilderAttribute : Attribute
	{
		// Token: 0x06001D0A RID: 7434 RVA: 0x0005E9BB File Offset: 0x0005CBBB
		public ControlBuilderAttribute(Type builderType)
		{
			this.builderType = builderType;
		}

		// Token: 0x17000830 RID: 2096
		// (get) Token: 0x06001D0B RID: 7435 RVA: 0x0005E9CA File Offset: 0x0005CBCA
		public Type BuilderType
		{
			get
			{
				return this.builderType;
			}
		}

		// Token: 0x06001D0C RID: 7436 RVA: 0x0005E9D2 File Offset: 0x0005CBD2
		public override int GetHashCode()
		{
			if (!(this.BuilderType != null))
			{
				return 0;
			}
			return this.BuilderType.GetHashCode();
		}

		// Token: 0x06001D0D RID: 7437 RVA: 0x0005E9EF File Offset: 0x0005CBEF
		public override bool Equals(object obj)
		{
			return obj == this || (obj != null && obj is ControlBuilderAttribute && ((ControlBuilderAttribute)obj).BuilderType == this.builderType);
		}

		// Token: 0x06001D0E RID: 7438 RVA: 0x0005EA1A File Offset: 0x0005CC1A
		public override bool IsDefaultAttribute()
		{
			return this.Equals(ControlBuilderAttribute.Default);
		}

		// Token: 0x04001938 RID: 6456
		public static readonly ControlBuilderAttribute Default = new ControlBuilderAttribute(null);

		// Token: 0x04001939 RID: 6457
		private Type builderType;
	}
}
