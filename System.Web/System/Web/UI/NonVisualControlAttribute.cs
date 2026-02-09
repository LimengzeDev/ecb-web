using System;

namespace System.Web.UI
{
	// Token: 0x020002C7 RID: 711
	[AttributeUsage(AttributeTargets.Class)]
	public sealed class NonVisualControlAttribute : Attribute
	{
		// Token: 0x0600200F RID: 8207 RVA: 0x00065F0D File Offset: 0x0006410D
		public NonVisualControlAttribute() : this(true)
		{
		}

		// Token: 0x06002010 RID: 8208 RVA: 0x00065F16 File Offset: 0x00064116
		public NonVisualControlAttribute(bool nonVisual)
		{
			this._nonVisual = nonVisual;
		}

		// Token: 0x170008DF RID: 2271
		// (get) Token: 0x06002011 RID: 8209 RVA: 0x00065F25 File Offset: 0x00064125
		public bool IsNonVisual
		{
			get
			{
				return this._nonVisual;
			}
		}

		// Token: 0x06002012 RID: 8210 RVA: 0x00065F30 File Offset: 0x00064130
		public override bool Equals(object obj)
		{
			if (obj == this)
			{
				return true;
			}
			NonVisualControlAttribute nonVisualControlAttribute = obj as NonVisualControlAttribute;
			return nonVisualControlAttribute != null && nonVisualControlAttribute.IsNonVisual == this.IsNonVisual;
		}

		// Token: 0x06002013 RID: 8211 RVA: 0x00065F5D File Offset: 0x0006415D
		public override int GetHashCode()
		{
			return this._nonVisual.GetHashCode();
		}

		// Token: 0x06002014 RID: 8212 RVA: 0x00065F6A File Offset: 0x0006416A
		public override bool IsDefaultAttribute()
		{
			return this.Equals(NonVisualControlAttribute.Default);
		}

		// Token: 0x04001AC9 RID: 6857
		public static readonly NonVisualControlAttribute NonVisual = new NonVisualControlAttribute(true);

		// Token: 0x04001ACA RID: 6858
		public static readonly NonVisualControlAttribute Visual = new NonVisualControlAttribute(false);

		// Token: 0x04001ACB RID: 6859
		public static readonly NonVisualControlAttribute Default = NonVisualControlAttribute.Visual;

		// Token: 0x04001ACC RID: 6860
		private bool _nonVisual;
	}
}
