using System;
using System.ComponentModel;

namespace System.Web.ModelBinding
{
	// Token: 0x0200067D RID: 1661
	public sealed class ModelValidatingEventArgs : CancelEventArgs
	{
		// Token: 0x060050B5 RID: 20661 RVA: 0x001162EA File Offset: 0x001144EA
		public ModelValidatingEventArgs(ModelBindingExecutionContext modelBindingExecutionContext, ModelValidationNode parentNode)
		{
			if (modelBindingExecutionContext == null)
			{
				throw new ArgumentNullException("modelBindingExecutionContext");
			}
			this.ModelBindingExecutionContext = modelBindingExecutionContext;
			this.ParentNode = parentNode;
		}

		// Token: 0x17001733 RID: 5939
		// (get) Token: 0x060050B6 RID: 20662 RVA: 0x0011630E File Offset: 0x0011450E
		// (set) Token: 0x060050B7 RID: 20663 RVA: 0x00116316 File Offset: 0x00114516
		public ModelBindingExecutionContext ModelBindingExecutionContext { get; private set; }

		// Token: 0x17001734 RID: 5940
		// (get) Token: 0x060050B8 RID: 20664 RVA: 0x0011631F File Offset: 0x0011451F
		// (set) Token: 0x060050B9 RID: 20665 RVA: 0x00116327 File Offset: 0x00114527
		public ModelValidationNode ParentNode { get; private set; }
	}
}
