using System;

namespace System.Web.UI.WebControls.WebParts
{
	// Token: 0x02000545 RID: 1349
	public interface IWebEditable
	{
		// Token: 0x17001435 RID: 5173
		// (get) Token: 0x060044CC RID: 17612
		object WebBrowsableObject { get; }

		// Token: 0x060044CD RID: 17613
		EditorPartCollection CreateEditorParts();
	}
}
