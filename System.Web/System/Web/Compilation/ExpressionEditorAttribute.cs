using System;

namespace System.Web.Compilation
{
	// Token: 0x0200083B RID: 2107
	[AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
	public sealed class ExpressionEditorAttribute : Attribute
	{
		// Token: 0x0600648F RID: 25743 RVA: 0x00160603 File Offset: 0x0015E803
		public ExpressionEditorAttribute(Type type) : this((type != null) ? type.AssemblyQualifiedName : null)
		{
		}

		// Token: 0x06006490 RID: 25744 RVA: 0x0016061D File Offset: 0x0015E81D
		public ExpressionEditorAttribute(string typeName)
		{
			if (string.IsNullOrEmpty(typeName))
			{
				throw new ArgumentNullException("typeName");
			}
			this._editorTypeName = typeName;
		}

		// Token: 0x17001C51 RID: 7249
		// (get) Token: 0x06006491 RID: 25745 RVA: 0x0016063F File Offset: 0x0015E83F
		public string EditorTypeName
		{
			get
			{
				return this._editorTypeName;
			}
		}

		// Token: 0x06006492 RID: 25746 RVA: 0x00160648 File Offset: 0x0015E848
		public override bool Equals(object obj)
		{
			if (obj == this)
			{
				return true;
			}
			ExpressionEditorAttribute expressionEditorAttribute = obj as ExpressionEditorAttribute;
			return expressionEditorAttribute != null && expressionEditorAttribute.EditorTypeName == this.EditorTypeName;
		}

		// Token: 0x06006493 RID: 25747 RVA: 0x00160678 File Offset: 0x0015E878
		public override int GetHashCode()
		{
			return this.EditorTypeName.GetHashCode();
		}

		// Token: 0x040033E2 RID: 13282
		private string _editorTypeName;
	}
}
