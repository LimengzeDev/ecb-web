using System;

namespace System.Configuration
{
	// Token: 0x0200009F RID: 159
	[AttributeUsage(AttributeTargets.Class)]
	public sealed class SettingsGroupNameAttribute : Attribute
	{
		// Token: 0x0600059D RID: 1437 RVA: 0x000229EB File Offset: 0x00020BEB
		public SettingsGroupNameAttribute(string groupName)
		{
			this._groupName = groupName;
		}

		// Token: 0x170000D7 RID: 215
		// (get) Token: 0x0600059E RID: 1438 RVA: 0x000229FA File Offset: 0x00020BFA
		public string GroupName
		{
			get
			{
				return this._groupName;
			}
		}

		// Token: 0x04000C34 RID: 3124
		private readonly string _groupName;
	}
}
