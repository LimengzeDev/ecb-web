using System;
using System.Collections;

namespace System.Web.UI
{
	// Token: 0x02000318 RID: 792
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Property)]
	public sealed class ThemeableAttribute : Attribute
	{
		// Token: 0x06002500 RID: 9472 RVA: 0x0007A400 File Offset: 0x00078600
		public ThemeableAttribute(bool themeable)
		{
			this._themeable = themeable;
		}

		// Token: 0x17000A4E RID: 2638
		// (get) Token: 0x06002501 RID: 9473 RVA: 0x0007A40F File Offset: 0x0007860F
		public bool Themeable
		{
			get
			{
				return this._themeable;
			}
		}

		// Token: 0x06002502 RID: 9474 RVA: 0x0007A418 File Offset: 0x00078618
		public override bool Equals(object obj)
		{
			if (obj == this)
			{
				return true;
			}
			ThemeableAttribute themeableAttribute = obj as ThemeableAttribute;
			return themeableAttribute != null && themeableAttribute.Themeable == this._themeable;
		}

		// Token: 0x06002503 RID: 9475 RVA: 0x0007A445 File Offset: 0x00078645
		public override int GetHashCode()
		{
			return this._themeable.GetHashCode();
		}

		// Token: 0x06002504 RID: 9476 RVA: 0x0007A452 File Offset: 0x00078652
		public override bool IsDefaultAttribute()
		{
			return this.Equals(ThemeableAttribute.Default);
		}

		// Token: 0x06002505 RID: 9477 RVA: 0x0007A45F File Offset: 0x0007865F
		public static bool IsObjectThemeable(object instance)
		{
			if (instance == null)
			{
				throw new ArgumentNullException("instance");
			}
			return ThemeableAttribute.IsTypeThemeable(instance.GetType());
		}

		// Token: 0x06002506 RID: 9478 RVA: 0x0007A47C File Offset: 0x0007867C
		public static bool IsTypeThemeable(Type type)
		{
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			object obj = ThemeableAttribute._themeableTypes[type];
			if (obj != null)
			{
				return (bool)obj;
			}
			ThemeableAttribute themeableAttribute = Attribute.GetCustomAttribute(type, typeof(ThemeableAttribute)) as ThemeableAttribute;
			obj = (themeableAttribute != null && themeableAttribute.Themeable);
			ThemeableAttribute._themeableTypes[type] = obj;
			return (bool)obj;
		}

		// Token: 0x04001D5D RID: 7517
		public static readonly ThemeableAttribute Yes = new ThemeableAttribute(true);

		// Token: 0x04001D5E RID: 7518
		public static readonly ThemeableAttribute No = new ThemeableAttribute(false);

		// Token: 0x04001D5F RID: 7519
		public static readonly ThemeableAttribute Default = ThemeableAttribute.Yes;

		// Token: 0x04001D60 RID: 7520
		private bool _themeable;

		// Token: 0x04001D61 RID: 7521
		private static Hashtable _themeableTypes = Hashtable.Synchronized(new Hashtable());
	}
}
