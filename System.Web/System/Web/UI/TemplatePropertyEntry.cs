using System;

namespace System.Web.UI
{
	// Token: 0x02000317 RID: 791
	public class TemplatePropertyEntry : BuilderPropertyEntry
	{
		// Token: 0x060024FB RID: 9467 RVA: 0x00057394 File Offset: 0x00055594
		internal TemplatePropertyEntry()
		{
		}

		// Token: 0x060024FC RID: 9468 RVA: 0x0007A3AB File Offset: 0x000785AB
		internal TemplatePropertyEntry(bool bindableTemplate)
		{
			this._bindableTemplate = bindableTemplate;
		}

		// Token: 0x17000A4C RID: 2636
		// (get) Token: 0x060024FD RID: 9469 RVA: 0x0007A3BA File Offset: 0x000785BA
		internal bool IsMultiple
		{
			get
			{
				return Util.IsMultiInstanceTemplateProperty(base.PropertyInfo);
			}
		}

		// Token: 0x17000A4D RID: 2637
		// (get) Token: 0x060024FE RID: 9470 RVA: 0x0007A3C7 File Offset: 0x000785C7
		public bool BindableTemplate
		{
			get
			{
				return this._bindableTemplate;
			}
		}

		// Token: 0x04001D5C RID: 7516
		private bool _bindableTemplate;
	}
}
