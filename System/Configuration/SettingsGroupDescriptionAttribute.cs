using System;

namespace System.Configuration
{
	// Token: 0x0200009E RID: 158
	[AttributeUsage(AttributeTargets.Class)]
	public sealed class SettingsGroupDescriptionAttribute : Attribute
	{
		// Token: 0x0600059B RID: 1435 RVA: 0x000229D4 File Offset: 0x00020BD4
		public SettingsGroupDescriptionAttribute(string description)
		{
			this._desc = description;
		}

		// Token: 0x170000D6 RID: 214
		// (get) Token: 0x0600059C RID: 1436 RVA: 0x000229E3 File Offset: 0x00020BE3
		public string Description
		{
			get
			{
				return this._desc;
			}
		}

		// Token: 0x04000C33 RID: 3123
		private readonly string _desc;
	}
}
