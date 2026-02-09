using System;

namespace System.Diagnostics
{
	// Token: 0x020004A8 RID: 1192
	[AttributeUsage(AttributeTargets.Class)]
	public sealed class SwitchLevelAttribute : Attribute
	{
		// Token: 0x06002C28 RID: 11304 RVA: 0x000C70D9 File Offset: 0x000C52D9
		public SwitchLevelAttribute(Type switchLevelType)
		{
			this.SwitchLevelType = switchLevelType;
		}

		// Token: 0x17000AB0 RID: 2736
		// (get) Token: 0x06002C29 RID: 11305 RVA: 0x000C70E8 File Offset: 0x000C52E8
		// (set) Token: 0x06002C2A RID: 11306 RVA: 0x000C70F0 File Offset: 0x000C52F0
		public Type SwitchLevelType
		{
			get
			{
				return this.type;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this.type = value;
			}
		}

		// Token: 0x040026A2 RID: 9890
		private Type type;
	}
}
