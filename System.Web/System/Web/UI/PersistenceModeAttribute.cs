using System;

namespace System.Web.UI
{
	// Token: 0x020002EF RID: 751
	[AttributeUsage(AttributeTargets.All)]
	public sealed class PersistenceModeAttribute : Attribute
	{
		// Token: 0x060022D9 RID: 8921 RVA: 0x00071AD6 File Offset: 0x0006FCD6
		public PersistenceModeAttribute(PersistenceMode mode)
		{
			if (mode < PersistenceMode.Attribute || mode > PersistenceMode.EncodedInnerDefaultProperty)
			{
				throw new ArgumentOutOfRangeException("mode");
			}
			this.mode = mode;
		}

		// Token: 0x170009BF RID: 2495
		// (get) Token: 0x060022DA RID: 8922 RVA: 0x00071AF8 File Offset: 0x0006FCF8
		public PersistenceMode Mode
		{
			get
			{
				return this.mode;
			}
		}

		// Token: 0x060022DB RID: 8923 RVA: 0x00071B00 File Offset: 0x0006FD00
		public override int GetHashCode()
		{
			return this.Mode.GetHashCode();
		}

		// Token: 0x060022DC RID: 8924 RVA: 0x00071B21 File Offset: 0x0006FD21
		public override bool Equals(object obj)
		{
			return obj == this || (obj != null && obj is PersistenceModeAttribute && ((PersistenceModeAttribute)obj).Mode == this.mode);
		}

		// Token: 0x060022DD RID: 8925 RVA: 0x00071B49 File Offset: 0x0006FD49
		public override bool IsDefaultAttribute()
		{
			return this.Equals(PersistenceModeAttribute.Default);
		}

		// Token: 0x04001C7E RID: 7294
		public static readonly PersistenceModeAttribute Attribute = new PersistenceModeAttribute(PersistenceMode.Attribute);

		// Token: 0x04001C7F RID: 7295
		public static readonly PersistenceModeAttribute InnerProperty = new PersistenceModeAttribute(PersistenceMode.InnerProperty);

		// Token: 0x04001C80 RID: 7296
		public static readonly PersistenceModeAttribute InnerDefaultProperty = new PersistenceModeAttribute(PersistenceMode.InnerDefaultProperty);

		// Token: 0x04001C81 RID: 7297
		public static readonly PersistenceModeAttribute EncodedInnerDefaultProperty = new PersistenceModeAttribute(PersistenceMode.EncodedInnerDefaultProperty);

		// Token: 0x04001C82 RID: 7298
		public static readonly PersistenceModeAttribute Default = PersistenceModeAttribute.Attribute;

		// Token: 0x04001C83 RID: 7299
		private PersistenceMode mode;
	}
}
