using System;
using System.Web.Http.ValueProviders;

namespace System.Web.Http.ModelBinding
{
	// Token: 0x020000C2 RID: 194
	[Serializable]
	public class ModelState
	{
		// Token: 0x170000CC RID: 204
		// (get) Token: 0x06000470 RID: 1136 RVA: 0x0001078B File Offset: 0x0000E98B
		// (set) Token: 0x06000471 RID: 1137 RVA: 0x00010793 File Offset: 0x0000E993
		public ValueProviderResult Value { get; set; }

		// Token: 0x170000CD RID: 205
		// (get) Token: 0x06000472 RID: 1138 RVA: 0x0001079C File Offset: 0x0000E99C
		public ModelErrorCollection Errors
		{
			get
			{
				return this._errors;
			}
		}

		// Token: 0x0400015B RID: 347
		private ModelErrorCollection _errors = new ModelErrorCollection();
	}
}
