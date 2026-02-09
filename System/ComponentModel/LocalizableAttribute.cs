using System;

namespace System.ComponentModel
{
	// Token: 0x02000589 RID: 1417
	[AttributeUsage(AttributeTargets.All)]
	public sealed class LocalizableAttribute : Attribute
	{
		// Token: 0x06003444 RID: 13380 RVA: 0x000E42B2 File Offset: 0x000E24B2
		public LocalizableAttribute(bool isLocalizable)
		{
			this.isLocalizable = isLocalizable;
		}

		// Token: 0x17000CC3 RID: 3267
		// (get) Token: 0x06003445 RID: 13381 RVA: 0x000E42C1 File Offset: 0x000E24C1
		public bool IsLocalizable
		{
			get
			{
				return this.isLocalizable;
			}
		}

		// Token: 0x06003446 RID: 13382 RVA: 0x000E42C9 File Offset: 0x000E24C9
		public override bool IsDefaultAttribute()
		{
			return this.IsLocalizable == LocalizableAttribute.Default.IsLocalizable;
		}

		// Token: 0x06003447 RID: 13383 RVA: 0x000E42E0 File Offset: 0x000E24E0
		public override bool Equals(object obj)
		{
			LocalizableAttribute localizableAttribute = obj as LocalizableAttribute;
			return localizableAttribute != null && localizableAttribute.IsLocalizable == this.isLocalizable;
		}

		// Token: 0x06003448 RID: 13384 RVA: 0x000E4307 File Offset: 0x000E2507
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x040029CB RID: 10699
		private bool isLocalizable;

		// Token: 0x040029CC RID: 10700
		public static readonly LocalizableAttribute Yes = new LocalizableAttribute(true);

		// Token: 0x040029CD RID: 10701
		public static readonly LocalizableAttribute No = new LocalizableAttribute(false);

		// Token: 0x040029CE RID: 10702
		public static readonly LocalizableAttribute Default = LocalizableAttribute.No;
	}
}
