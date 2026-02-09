using System;

namespace System.Configuration
{
	// Token: 0x020000A2 RID: 162
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Property)]
	public sealed class SettingsSerializeAsAttribute : Attribute
	{
		// Token: 0x060005A4 RID: 1444 RVA: 0x00022A4D File Offset: 0x00020C4D
		public SettingsSerializeAsAttribute(SettingsSerializeAs serializeAs)
		{
			this._serializeAs = serializeAs;
		}

		// Token: 0x170000DA RID: 218
		// (get) Token: 0x060005A5 RID: 1445 RVA: 0x00022A5C File Offset: 0x00020C5C
		public SettingsSerializeAs SerializeAs
		{
			get
			{
				return this._serializeAs;
			}
		}

		// Token: 0x04000C37 RID: 3127
		private readonly SettingsSerializeAs _serializeAs;
	}
}
