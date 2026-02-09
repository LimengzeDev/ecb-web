using System;
using System.Web.Http.Controllers;

namespace System.Web.Http.Validation
{
	// Token: 0x020000F0 RID: 240
	public sealed class ModelValidatedEventArgs : EventArgs
	{
		// Token: 0x0600060E RID: 1550 RVA: 0x00015C97 File Offset: 0x00013E97
		public ModelValidatedEventArgs(HttpActionContext actionContext, ModelValidationNode parentNode)
		{
			if (actionContext == null)
			{
				throw Error.ArgumentNull("actionContext");
			}
			this.ActionContext = actionContext;
			this.ParentNode = parentNode;
		}

		// Token: 0x17000174 RID: 372
		// (get) Token: 0x0600060F RID: 1551 RVA: 0x00015CBB File Offset: 0x00013EBB
		// (set) Token: 0x06000610 RID: 1552 RVA: 0x00015CC3 File Offset: 0x00013EC3
		public HttpActionContext ActionContext { get; private set; }

		// Token: 0x17000175 RID: 373
		// (get) Token: 0x06000611 RID: 1553 RVA: 0x00015CCC File Offset: 0x00013ECC
		// (set) Token: 0x06000612 RID: 1554 RVA: 0x00015CD4 File Offset: 0x00013ED4
		public ModelValidationNode ParentNode { get; private set; }
	}
}
