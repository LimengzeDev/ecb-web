using System;
using System.ComponentModel;

namespace System.Timers
{
	// Token: 0x0200006E RID: 110
	[AttributeUsage(AttributeTargets.All)]
	public class TimersDescriptionAttribute : DescriptionAttribute
	{
		// Token: 0x0600048C RID: 1164 RVA: 0x0001F38C File Offset: 0x0001D58C
		public TimersDescriptionAttribute(string description) : base(description)
		{
		}

		// Token: 0x17000090 RID: 144
		// (get) Token: 0x0600048D RID: 1165 RVA: 0x0001F395 File Offset: 0x0001D595
		public override string Description
		{
			get
			{
				if (!this.replaced)
				{
					this.replaced = true;
					base.DescriptionValue = SR.GetString(base.Description);
				}
				return base.Description;
			}
		}

		// Token: 0x04000BD6 RID: 3030
		private bool replaced;
	}
}
