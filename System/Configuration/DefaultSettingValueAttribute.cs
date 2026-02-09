using System;

namespace System.Configuration
{
	// Token: 0x0200009A RID: 154
	[AttributeUsage(AttributeTargets.Property)]
	public sealed class DefaultSettingValueAttribute : Attribute
	{
		// Token: 0x06000595 RID: 1429 RVA: 0x00022996 File Offset: 0x00020B96
		public DefaultSettingValueAttribute(string value)
		{
			this._value = value;
		}

		// Token: 0x170000D4 RID: 212
		// (get) Token: 0x06000596 RID: 1430 RVA: 0x000229A5 File Offset: 0x00020BA5
		public string Value
		{
			get
			{
				return this._value;
			}
		}

		// Token: 0x04000C31 RID: 3121
		private readonly string _value;
	}
}
