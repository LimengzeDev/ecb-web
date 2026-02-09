using System;

namespace System.Web.UI.Design.Directives
{
	// Token: 0x02000171 RID: 369
	[AttributeUsage(AttributeTargets.Class)]
	public sealed class SchemaElementNameAttribute : Attribute
	{
		// Token: 0x170002D2 RID: 722
		// (get) Token: 0x06000D25 RID: 3365 RVA: 0x00053B25 File Offset: 0x00051D25
		// (set) Token: 0x06000D26 RID: 3366 RVA: 0x00053B2D File Offset: 0x00051D2D
		public string Value { get; private set; }

		// Token: 0x06000D27 RID: 3367 RVA: 0x00053B36 File Offset: 0x00051D36
		public SchemaElementNameAttribute(string value)
		{
			this.Value = value;
		}
	}
}
