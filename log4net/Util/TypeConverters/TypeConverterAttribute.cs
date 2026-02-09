using System;

namespace log4net.Util.TypeConverters
{
	// Token: 0x0200011C RID: 284
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Enum | AttributeTargets.Interface)]
	public sealed class TypeConverterAttribute : Attribute
	{
		// Token: 0x0600085B RID: 2139 RVA: 0x00020C03 File Offset: 0x0001FC03
		public TypeConverterAttribute()
		{
		}

		// Token: 0x0600085C RID: 2140 RVA: 0x00020C15 File Offset: 0x0001FC15
		public TypeConverterAttribute(string typeName)
		{
			this.m_typeName = typeName;
		}

		// Token: 0x0600085D RID: 2141 RVA: 0x00020C2E File Offset: 0x0001FC2E
		public TypeConverterAttribute(Type converterType)
		{
			this.m_typeName = SystemInfo.AssemblyQualifiedName(converterType);
		}

		// Token: 0x170001BF RID: 447
		// (get) Token: 0x0600085E RID: 2142 RVA: 0x00020C4C File Offset: 0x0001FC4C
		// (set) Token: 0x0600085F RID: 2143 RVA: 0x00020C64 File Offset: 0x0001FC64
		public string ConverterTypeName
		{
			get
			{
				return this.m_typeName;
			}
			set
			{
				this.m_typeName = value;
			}
		}

		// Token: 0x04000301 RID: 769
		private string m_typeName = null;
	}
}
