using System;

namespace System.ComponentModel
{
	// Token: 0x020005BD RID: 1469
	[AttributeUsage(AttributeTargets.Property)]
	public sealed class NotifyParentPropertyAttribute : Attribute
	{
		// Token: 0x0600370D RID: 14093 RVA: 0x000EEFF1 File Offset: 0x000ED1F1
		public NotifyParentPropertyAttribute(bool notifyParent)
		{
			this.notifyParent = notifyParent;
		}

		// Token: 0x17000D3D RID: 3389
		// (get) Token: 0x0600370E RID: 14094 RVA: 0x000EF000 File Offset: 0x000ED200
		public bool NotifyParent
		{
			get
			{
				return this.notifyParent;
			}
		}

		// Token: 0x0600370F RID: 14095 RVA: 0x000EF008 File Offset: 0x000ED208
		public override bool Equals(object obj)
		{
			return obj == this || (obj != null && obj is NotifyParentPropertyAttribute && ((NotifyParentPropertyAttribute)obj).NotifyParent == this.notifyParent);
		}

		// Token: 0x06003710 RID: 14096 RVA: 0x000EF030 File Offset: 0x000ED230
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x06003711 RID: 14097 RVA: 0x000EF038 File Offset: 0x000ED238
		public override bool IsDefaultAttribute()
		{
			return this.Equals(NotifyParentPropertyAttribute.Default);
		}

		// Token: 0x04002AA9 RID: 10921
		public static readonly NotifyParentPropertyAttribute Yes = new NotifyParentPropertyAttribute(true);

		// Token: 0x04002AAA RID: 10922
		public static readonly NotifyParentPropertyAttribute No = new NotifyParentPropertyAttribute(false);

		// Token: 0x04002AAB RID: 10923
		public static readonly NotifyParentPropertyAttribute Default = NotifyParentPropertyAttribute.No;

		// Token: 0x04002AAC RID: 10924
		private bool notifyParent;
	}
}
