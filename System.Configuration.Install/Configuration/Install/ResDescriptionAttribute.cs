using System;
using System.ComponentModel;

namespace System.Configuration.Install
{
	// Token: 0x02000018 RID: 24
	[AttributeUsage(AttributeTargets.All)]
	internal sealed class ResDescriptionAttribute : DescriptionAttribute
	{
		// Token: 0x06000099 RID: 153 RVA: 0x00005144 File Offset: 0x00003344
		public ResDescriptionAttribute(string description) : base(description)
		{
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x0600009A RID: 154 RVA: 0x0000514D File Offset: 0x0000334D
		public override string Description
		{
			get
			{
				if (!this.replaced)
				{
					this.replaced = true;
					base.DescriptionValue = Res.GetString(base.Description);
				}
				return base.Description;
			}
		}

		// Token: 0x040000C8 RID: 200
		private bool replaced;
	}
}
