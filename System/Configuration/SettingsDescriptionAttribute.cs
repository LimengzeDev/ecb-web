using System;

namespace System.Configuration
{
	// Token: 0x0200009D RID: 157
	[AttributeUsage(AttributeTargets.Property)]
	public sealed class SettingsDescriptionAttribute : Attribute
	{
		// Token: 0x06000599 RID: 1433 RVA: 0x000229BD File Offset: 0x00020BBD
		public SettingsDescriptionAttribute(string description)
		{
			this._desc = description;
		}

		// Token: 0x170000D5 RID: 213
		// (get) Token: 0x0600059A RID: 1434 RVA: 0x000229CC File Offset: 0x00020BCC
		public string Description
		{
			get
			{
				return this._desc;
			}
		}

		// Token: 0x04000C32 RID: 3122
		private readonly string _desc;
	}
}
