using System;

namespace System.Web.ModelBinding
{
	// Token: 0x02000637 RID: 1591
	public sealed class ComplexModelResult
	{
		// Token: 0x06004F01 RID: 20225 RVA: 0x00112BB3 File Offset: 0x00110DB3
		public ComplexModelResult(object model, ModelValidationNode validationNode)
		{
			if (validationNode == null)
			{
				throw new ArgumentNullException("validationNode");
			}
			this.Model = model;
			this.ValidationNode = validationNode;
		}

		// Token: 0x170016D2 RID: 5842
		// (get) Token: 0x06004F02 RID: 20226 RVA: 0x00112BD7 File Offset: 0x00110DD7
		// (set) Token: 0x06004F03 RID: 20227 RVA: 0x00112BDF File Offset: 0x00110DDF
		public object Model { get; private set; }

		// Token: 0x170016D3 RID: 5843
		// (get) Token: 0x06004F04 RID: 20228 RVA: 0x00112BE8 File Offset: 0x00110DE8
		// (set) Token: 0x06004F05 RID: 20229 RVA: 0x00112BF0 File Offset: 0x00110DF0
		public ModelValidationNode ValidationNode { get; private set; }
	}
}
