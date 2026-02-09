using System;

namespace System.ComponentModel
{
	// Token: 0x02000582 RID: 1410
	[AttributeUsage(AttributeTargets.All)]
	public sealed class ListBindableAttribute : Attribute
	{
		// Token: 0x06003418 RID: 13336 RVA: 0x000E402A File Offset: 0x000E222A
		public ListBindableAttribute(bool listBindable)
		{
			this.listBindable = listBindable;
		}

		// Token: 0x06003419 RID: 13337 RVA: 0x000E4039 File Offset: 0x000E2239
		public ListBindableAttribute(BindableSupport flags)
		{
			this.listBindable = (flags > BindableSupport.No);
			this.isDefault = (flags == BindableSupport.Default);
		}

		// Token: 0x17000CB5 RID: 3253
		// (get) Token: 0x0600341A RID: 13338 RVA: 0x000E4055 File Offset: 0x000E2255
		public bool ListBindable
		{
			get
			{
				return this.listBindable;
			}
		}

		// Token: 0x0600341B RID: 13339 RVA: 0x000E4060 File Offset: 0x000E2260
		public override bool Equals(object obj)
		{
			if (obj == this)
			{
				return true;
			}
			ListBindableAttribute listBindableAttribute = obj as ListBindableAttribute;
			return listBindableAttribute != null && listBindableAttribute.ListBindable == this.listBindable;
		}

		// Token: 0x0600341C RID: 13340 RVA: 0x000E408D File Offset: 0x000E228D
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x0600341D RID: 13341 RVA: 0x000E4095 File Offset: 0x000E2295
		public override bool IsDefaultAttribute()
		{
			return this.Equals(ListBindableAttribute.Default) || this.isDefault;
		}

		// Token: 0x040029B3 RID: 10675
		public static readonly ListBindableAttribute Yes = new ListBindableAttribute(true);

		// Token: 0x040029B4 RID: 10676
		public static readonly ListBindableAttribute No = new ListBindableAttribute(false);

		// Token: 0x040029B5 RID: 10677
		public static readonly ListBindableAttribute Default = ListBindableAttribute.Yes;

		// Token: 0x040029B6 RID: 10678
		private bool listBindable;

		// Token: 0x040029B7 RID: 10679
		private bool isDefault;
	}
}
