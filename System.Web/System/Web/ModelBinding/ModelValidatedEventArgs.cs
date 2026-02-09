using System;

namespace System.Web.ModelBinding
{
	// Token: 0x0200067C RID: 1660
	public sealed class ModelValidatedEventArgs : EventArgs
	{
		// Token: 0x060050B0 RID: 20656 RVA: 0x001162A4 File Offset: 0x001144A4
		public ModelValidatedEventArgs(ModelBindingExecutionContext modelBindingExecutionContext, ModelValidationNode parentNode)
		{
			if (modelBindingExecutionContext == null)
			{
				throw new ArgumentNullException("modelBindingExecutionContext");
			}
			this.ModelBindingExecutionContext = modelBindingExecutionContext;
			this.ParentNode = parentNode;
		}

		// Token: 0x17001731 RID: 5937
		// (get) Token: 0x060050B1 RID: 20657 RVA: 0x001162C8 File Offset: 0x001144C8
		// (set) Token: 0x060050B2 RID: 20658 RVA: 0x001162D0 File Offset: 0x001144D0
		public ModelBindingExecutionContext ModelBindingExecutionContext { get; private set; }

		// Token: 0x17001732 RID: 5938
		// (get) Token: 0x060050B3 RID: 20659 RVA: 0x001162D9 File Offset: 0x001144D9
		// (set) Token: 0x060050B4 RID: 20660 RVA: 0x001162E1 File Offset: 0x001144E1
		public ModelValidationNode ParentNode { get; private set; }
	}
}
