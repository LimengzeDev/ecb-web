using System;
using System.ComponentModel;
using System.Web.Http.Controllers;

namespace System.Web.Http.Validation
{
	// Token: 0x020000F1 RID: 241
	public sealed class ModelValidatingEventArgs : CancelEventArgs
	{
		// Token: 0x06000613 RID: 1555 RVA: 0x00015CDD File Offset: 0x00013EDD
		public ModelValidatingEventArgs(HttpActionContext actionContext, ModelValidationNode parentNode)
		{
			if (actionContext == null)
			{
				throw Error.ArgumentNull("actionContext");
			}
			this.ActionContext = actionContext;
			this.ParentNode = parentNode;
		}

		// Token: 0x17000176 RID: 374
		// (get) Token: 0x06000614 RID: 1556 RVA: 0x00015D01 File Offset: 0x00013F01
		// (set) Token: 0x06000615 RID: 1557 RVA: 0x00015D09 File Offset: 0x00013F09
		public HttpActionContext ActionContext { get; private set; }

		// Token: 0x17000177 RID: 375
		// (get) Token: 0x06000616 RID: 1558 RVA: 0x00015D12 File Offset: 0x00013F12
		// (set) Token: 0x06000617 RID: 1559 RVA: 0x00015D1A File Offset: 0x00013F1A
		public ModelValidationNode ParentNode { get; private set; }
	}
}
