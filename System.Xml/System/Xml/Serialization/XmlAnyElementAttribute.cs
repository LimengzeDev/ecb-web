using System;

namespace System.Xml.Serialization
{
	// Token: 0x02000185 RID: 389
	[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter | AttributeTargets.ReturnValue, AllowMultiple = true)]
	[__DynamicallyInvokable]
	public class XmlAnyElementAttribute : Attribute
	{
		// Token: 0x060019A2 RID: 6562 RVA: 0x00073556 File Offset: 0x00071756
		[__DynamicallyInvokable]
		public XmlAnyElementAttribute()
		{
		}

		// Token: 0x060019A3 RID: 6563 RVA: 0x00073565 File Offset: 0x00071765
		[__DynamicallyInvokable]
		public XmlAnyElementAttribute(string name)
		{
			this.name = name;
		}

		// Token: 0x060019A4 RID: 6564 RVA: 0x0007357B File Offset: 0x0007177B
		[__DynamicallyInvokable]
		public XmlAnyElementAttribute(string name, string ns)
		{
			this.name = name;
			this.ns = ns;
			this.nsSpecified = true;
		}

		// Token: 0x17000588 RID: 1416
		// (get) Token: 0x060019A5 RID: 6565 RVA: 0x0007359F File Offset: 0x0007179F
		// (set) Token: 0x060019A6 RID: 6566 RVA: 0x000735B5 File Offset: 0x000717B5
		[__DynamicallyInvokable]
		public string Name
		{
			[__DynamicallyInvokable]
			get
			{
				if (this.name != null)
				{
					return this.name;
				}
				return string.Empty;
			}
			[__DynamicallyInvokable]
			set
			{
				this.name = value;
			}
		}

		// Token: 0x17000589 RID: 1417
		// (get) Token: 0x060019A7 RID: 6567 RVA: 0x000735BE File Offset: 0x000717BE
		// (set) Token: 0x060019A8 RID: 6568 RVA: 0x000735C6 File Offset: 0x000717C6
		[__DynamicallyInvokable]
		public string Namespace
		{
			[__DynamicallyInvokable]
			get
			{
				return this.ns;
			}
			[__DynamicallyInvokable]
			set
			{
				this.ns = value;
				this.nsSpecified = true;
			}
		}

		// Token: 0x1700058A RID: 1418
		// (get) Token: 0x060019A9 RID: 6569 RVA: 0x000735D6 File Offset: 0x000717D6
		// (set) Token: 0x060019AA RID: 6570 RVA: 0x000735DE File Offset: 0x000717DE
		[__DynamicallyInvokable]
		public int Order
		{
			[__DynamicallyInvokable]
			get
			{
				return this.order;
			}
			[__DynamicallyInvokable]
			set
			{
				if (value < 0)
				{
					throw new ArgumentException(Res.GetString("XmlDisallowNegativeValues"), "Order");
				}
				this.order = value;
			}
		}

		// Token: 0x1700058B RID: 1419
		// (get) Token: 0x060019AB RID: 6571 RVA: 0x00073600 File Offset: 0x00071800
		internal bool NamespaceSpecified
		{
			get
			{
				return this.nsSpecified;
			}
		}

		// Token: 0x04000BB1 RID: 2993
		private string name;

		// Token: 0x04000BB2 RID: 2994
		private string ns;

		// Token: 0x04000BB3 RID: 2995
		private int order = -1;

		// Token: 0x04000BB4 RID: 2996
		private bool nsSpecified;
	}
}
