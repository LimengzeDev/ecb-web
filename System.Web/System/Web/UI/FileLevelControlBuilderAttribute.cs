using System;

namespace System.Web.UI
{
	// Token: 0x02000289 RID: 649
	[AttributeUsage(AttributeTargets.Class)]
	public sealed class FileLevelControlBuilderAttribute : Attribute
	{
		// Token: 0x06001E98 RID: 7832 RVA: 0x0006205B File Offset: 0x0006025B
		public FileLevelControlBuilderAttribute(Type builderType)
		{
			this.builderType = builderType;
		}

		// Token: 0x17000893 RID: 2195
		// (get) Token: 0x06001E99 RID: 7833 RVA: 0x0006206A File Offset: 0x0006026A
		public Type BuilderType
		{
			get
			{
				return this.builderType;
			}
		}

		// Token: 0x06001E9A RID: 7834 RVA: 0x00062072 File Offset: 0x00060272
		public override int GetHashCode()
		{
			return this.builderType.GetHashCode();
		}

		// Token: 0x06001E9B RID: 7835 RVA: 0x0006207F File Offset: 0x0006027F
		public override bool Equals(object obj)
		{
			return obj == this || (obj != null && obj is FileLevelControlBuilderAttribute && ((FileLevelControlBuilderAttribute)obj).BuilderType == this.builderType);
		}

		// Token: 0x06001E9C RID: 7836 RVA: 0x000620AA File Offset: 0x000602AA
		public override bool IsDefaultAttribute()
		{
			return this.Equals(FileLevelControlBuilderAttribute.Default);
		}

		// Token: 0x0400199E RID: 6558
		public static readonly FileLevelControlBuilderAttribute Default = new FileLevelControlBuilderAttribute(null);

		// Token: 0x0400199F RID: 6559
		private Type builderType;
	}
}
