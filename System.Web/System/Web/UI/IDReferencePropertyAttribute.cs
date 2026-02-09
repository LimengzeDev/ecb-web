using System;

namespace System.Web.UI
{
	// Token: 0x020002A2 RID: 674
	[AttributeUsage(AttributeTargets.Property)]
	public sealed class IDReferencePropertyAttribute : Attribute
	{
		// Token: 0x06001F8A RID: 8074 RVA: 0x000654C3 File Offset: 0x000636C3
		public IDReferencePropertyAttribute() : this(typeof(Control))
		{
		}

		// Token: 0x06001F8B RID: 8075 RVA: 0x000654D5 File Offset: 0x000636D5
		public IDReferencePropertyAttribute(Type referencedControlType)
		{
			this._referencedControlType = referencedControlType;
		}

		// Token: 0x170008BD RID: 2237
		// (get) Token: 0x06001F8C RID: 8076 RVA: 0x000654E4 File Offset: 0x000636E4
		public Type ReferencedControlType
		{
			get
			{
				return this._referencedControlType;
			}
		}

		// Token: 0x06001F8D RID: 8077 RVA: 0x000654EC File Offset: 0x000636EC
		public override int GetHashCode()
		{
			if (!(this.ReferencedControlType != null))
			{
				return 0;
			}
			return this.ReferencedControlType.GetHashCode();
		}

		// Token: 0x06001F8E RID: 8078 RVA: 0x0006550C File Offset: 0x0006370C
		public override bool Equals(object obj)
		{
			if (obj == this)
			{
				return true;
			}
			IDReferencePropertyAttribute idreferencePropertyAttribute = obj as IDReferencePropertyAttribute;
			return idreferencePropertyAttribute != null && this.ReferencedControlType == idreferencePropertyAttribute.ReferencedControlType;
		}

		// Token: 0x04001AB0 RID: 6832
		private Type _referencedControlType;
	}
}
