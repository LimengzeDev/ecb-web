using System;

namespace System.ComponentModel
{
	// Token: 0x02000566 RID: 1382
	[AttributeUsage(AttributeTargets.Class)]
	public sealed class InitializationEventAttribute : Attribute
	{
		// Token: 0x060033A0 RID: 13216 RVA: 0x000E353C File Offset: 0x000E173C
		public InitializationEventAttribute(string eventName)
		{
			this.eventName = eventName;
		}

		// Token: 0x17000C9D RID: 3229
		// (get) Token: 0x060033A1 RID: 13217 RVA: 0x000E354B File Offset: 0x000E174B
		public string EventName
		{
			get
			{
				return this.eventName;
			}
		}

		// Token: 0x040029A1 RID: 10657
		private string eventName;
	}
}
