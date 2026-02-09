using System;

namespace System.Web.ModelBinding
{
	// Token: 0x0200065C RID: 1628
	[Serializable]
	public class ModelState
	{
		// Token: 0x17001717 RID: 5911
		// (get) Token: 0x06005006 RID: 20486 RVA: 0x00114CB7 File Offset: 0x00112EB7
		// (set) Token: 0x06005007 RID: 20487 RVA: 0x00114CBF File Offset: 0x00112EBF
		public ValueProviderResult Value { get; set; }

		// Token: 0x17001718 RID: 5912
		// (get) Token: 0x06005008 RID: 20488 RVA: 0x00114CC8 File Offset: 0x00112EC8
		public ModelErrorCollection Errors
		{
			get
			{
				return this._errors;
			}
		}

		// Token: 0x04002AAD RID: 10925
		private ModelErrorCollection _errors = new ModelErrorCollection();
	}
}
