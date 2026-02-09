using System;

namespace System.ComponentModel
{
	// Token: 0x02000518 RID: 1304
	[AttributeUsage(AttributeTargets.All)]
	public sealed class BindableAttribute : Attribute
	{
		// Token: 0x0600316D RID: 12653 RVA: 0x000DEF9C File Offset: 0x000DD19C
		public BindableAttribute(bool bindable) : this(bindable, BindingDirection.OneWay)
		{
		}

		// Token: 0x0600316E RID: 12654 RVA: 0x000DEFA6 File Offset: 0x000DD1A6
		public BindableAttribute(bool bindable, BindingDirection direction)
		{
			this.bindable = bindable;
			this.direction = direction;
		}

		// Token: 0x0600316F RID: 12655 RVA: 0x000DEFBC File Offset: 0x000DD1BC
		public BindableAttribute(BindableSupport flags) : this(flags, BindingDirection.OneWay)
		{
		}

		// Token: 0x06003170 RID: 12656 RVA: 0x000DEFC6 File Offset: 0x000DD1C6
		public BindableAttribute(BindableSupport flags, BindingDirection direction)
		{
			this.bindable = (flags > BindableSupport.No);
			this.isDefault = (flags == BindableSupport.Default);
			this.direction = direction;
		}

		// Token: 0x17000C10 RID: 3088
		// (get) Token: 0x06003171 RID: 12657 RVA: 0x000DEFE9 File Offset: 0x000DD1E9
		public bool Bindable
		{
			get
			{
				return this.bindable;
			}
		}

		// Token: 0x17000C11 RID: 3089
		// (get) Token: 0x06003172 RID: 12658 RVA: 0x000DEFF1 File Offset: 0x000DD1F1
		public BindingDirection Direction
		{
			get
			{
				return this.direction;
			}
		}

		// Token: 0x06003173 RID: 12659 RVA: 0x000DEFF9 File Offset: 0x000DD1F9
		public override bool Equals(object obj)
		{
			return obj == this || (obj != null && obj is BindableAttribute && ((BindableAttribute)obj).Bindable == this.bindable);
		}

		// Token: 0x06003174 RID: 12660 RVA: 0x000DF021 File Offset: 0x000DD221
		public override int GetHashCode()
		{
			return this.bindable.GetHashCode();
		}

		// Token: 0x06003175 RID: 12661 RVA: 0x000DF02E File Offset: 0x000DD22E
		public override bool IsDefaultAttribute()
		{
			return this.Equals(BindableAttribute.Default) || this.isDefault;
		}

		// Token: 0x04002903 RID: 10499
		public static readonly BindableAttribute Yes = new BindableAttribute(true);

		// Token: 0x04002904 RID: 10500
		public static readonly BindableAttribute No = new BindableAttribute(false);

		// Token: 0x04002905 RID: 10501
		public static readonly BindableAttribute Default = BindableAttribute.No;

		// Token: 0x04002906 RID: 10502
		private bool bindable;

		// Token: 0x04002907 RID: 10503
		private bool isDefault;

		// Token: 0x04002908 RID: 10504
		private BindingDirection direction;
	}
}
