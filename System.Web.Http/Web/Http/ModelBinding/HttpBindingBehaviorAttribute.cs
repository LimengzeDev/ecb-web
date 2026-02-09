using System;

namespace System.Web.Http.ModelBinding
{
	// Token: 0x02000094 RID: 148
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Property, AllowMultiple = false, Inherited = true)]
	public class HttpBindingBehaviorAttribute : Attribute
	{
		// Token: 0x0600032E RID: 814 RVA: 0x0000CBF8 File Offset: 0x0000ADF8
		public HttpBindingBehaviorAttribute(HttpBindingBehavior behavior)
		{
			this.Behavior = behavior;
		}

		// Token: 0x17000090 RID: 144
		// (get) Token: 0x0600032F RID: 815 RVA: 0x0000CC07 File Offset: 0x0000AE07
		// (set) Token: 0x06000330 RID: 816 RVA: 0x0000CC0F File Offset: 0x0000AE0F
		public HttpBindingBehavior Behavior { get; private set; }

		// Token: 0x17000091 RID: 145
		// (get) Token: 0x06000331 RID: 817 RVA: 0x0000CC18 File Offset: 0x0000AE18
		public override object TypeId
		{
			get
			{
				return HttpBindingBehaviorAttribute._typeId;
			}
		}

		// Token: 0x040000E9 RID: 233
		private static readonly object _typeId = new object();
	}
}
