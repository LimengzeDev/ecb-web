using System;

namespace System.Web.UI
{
	// Token: 0x0200030D RID: 781
	public sealed class CompiledTemplateBuilder : ITemplate
	{
		// Token: 0x0600240C RID: 9228 RVA: 0x00075A70 File Offset: 0x00073C70
		public CompiledTemplateBuilder(BuildTemplateMethod buildTemplateMethod)
		{
			this._buildTemplateMethod = buildTemplateMethod;
		}

		// Token: 0x0600240D RID: 9229 RVA: 0x00075A7F File Offset: 0x00073C7F
		public void InstantiateIn(Control container)
		{
			this._buildTemplateMethod(container);
		}

		// Token: 0x04001CE1 RID: 7393
		private BuildTemplateMethod _buildTemplateMethod;
	}
}
