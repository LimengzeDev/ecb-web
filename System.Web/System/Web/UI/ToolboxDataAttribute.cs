using System;
using System.Web.Util;

namespace System.Web.UI
{
	// Token: 0x02000319 RID: 793
	[AttributeUsage(AttributeTargets.Class)]
	public sealed class ToolboxDataAttribute : Attribute
	{
		// Token: 0x17000A4F RID: 2639
		// (get) Token: 0x06002507 RID: 9479 RVA: 0x0007A4ED File Offset: 0x000786ED
		public string Data
		{
			get
			{
				return this.data;
			}
		}

		// Token: 0x06002508 RID: 9480 RVA: 0x0007A4F5 File Offset: 0x000786F5
		public ToolboxDataAttribute(string data)
		{
			this.data = data;
		}

		// Token: 0x06002509 RID: 9481 RVA: 0x0007A50F File Offset: 0x0007870F
		public override int GetHashCode()
		{
			if (this.Data == null)
			{
				return 0;
			}
			return this.Data.GetHashCode();
		}

		// Token: 0x0600250A RID: 9482 RVA: 0x0007A526 File Offset: 0x00078726
		public override bool Equals(object obj)
		{
			return obj == this || (obj != null && obj is ToolboxDataAttribute && StringUtil.EqualsIgnoreCase(((ToolboxDataAttribute)obj).Data, this.data));
		}

		// Token: 0x0600250B RID: 9483 RVA: 0x0007A551 File Offset: 0x00078751
		public override bool IsDefaultAttribute()
		{
			return this.Equals(ToolboxDataAttribute.Default);
		}

		// Token: 0x04001D62 RID: 7522
		public static readonly ToolboxDataAttribute Default = new ToolboxDataAttribute(string.Empty);

		// Token: 0x04001D63 RID: 7523
		private string data = string.Empty;
	}
}
