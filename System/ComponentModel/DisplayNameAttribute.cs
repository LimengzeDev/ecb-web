using System;

namespace System.ComponentModel
{
	// Token: 0x02000545 RID: 1349
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method | AttributeTargets.Property | AttributeTargets.Event)]
	public class DisplayNameAttribute : Attribute
	{
		// Token: 0x060032C3 RID: 12995 RVA: 0x000E2041 File Offset: 0x000E0241
		public DisplayNameAttribute() : this(string.Empty)
		{
		}

		// Token: 0x060032C4 RID: 12996 RVA: 0x000E204E File Offset: 0x000E024E
		public DisplayNameAttribute(string displayName)
		{
			this._displayName = displayName;
		}

		// Token: 0x17000C64 RID: 3172
		// (get) Token: 0x060032C5 RID: 12997 RVA: 0x000E205D File Offset: 0x000E025D
		public virtual string DisplayName
		{
			get
			{
				return this.DisplayNameValue;
			}
		}

		// Token: 0x17000C65 RID: 3173
		// (get) Token: 0x060032C6 RID: 12998 RVA: 0x000E2065 File Offset: 0x000E0265
		// (set) Token: 0x060032C7 RID: 12999 RVA: 0x000E206D File Offset: 0x000E026D
		protected string DisplayNameValue
		{
			get
			{
				return this._displayName;
			}
			set
			{
				this._displayName = value;
			}
		}

		// Token: 0x060032C8 RID: 13000 RVA: 0x000E2078 File Offset: 0x000E0278
		public override bool Equals(object obj)
		{
			if (obj == this)
			{
				return true;
			}
			DisplayNameAttribute displayNameAttribute = obj as DisplayNameAttribute;
			return displayNameAttribute != null && displayNameAttribute.DisplayName == this.DisplayName;
		}

		// Token: 0x060032C9 RID: 13001 RVA: 0x000E20A8 File Offset: 0x000E02A8
		public override int GetHashCode()
		{
			return this.DisplayName.GetHashCode();
		}

		// Token: 0x060032CA RID: 13002 RVA: 0x000E20B5 File Offset: 0x000E02B5
		public override bool IsDefaultAttribute()
		{
			return this.Equals(DisplayNameAttribute.Default);
		}

		// Token: 0x0400297F RID: 10623
		public static readonly DisplayNameAttribute Default = new DisplayNameAttribute();

		// Token: 0x04002980 RID: 10624
		private string _displayName;
	}
}
