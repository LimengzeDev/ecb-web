using System;

namespace System.Web.UI.WebControls.WebParts
{
	// Token: 0x02000575 RID: 1397
	[AttributeUsage(AttributeTargets.Property)]
	public class WebDisplayNameAttribute : Attribute
	{
		// Token: 0x060046D0 RID: 18128 RVA: 0x000E9F12 File Offset: 0x000E8112
		public WebDisplayNameAttribute() : this(string.Empty)
		{
		}

		// Token: 0x060046D1 RID: 18129 RVA: 0x000E9F1F File Offset: 0x000E811F
		public WebDisplayNameAttribute(string displayName)
		{
			this._displayName = displayName;
		}

		// Token: 0x170014D0 RID: 5328
		// (get) Token: 0x060046D2 RID: 18130 RVA: 0x000E9F2E File Offset: 0x000E812E
		public virtual string DisplayName
		{
			get
			{
				return this.DisplayNameValue;
			}
		}

		// Token: 0x170014D1 RID: 5329
		// (get) Token: 0x060046D3 RID: 18131 RVA: 0x000E9F36 File Offset: 0x000E8136
		// (set) Token: 0x060046D4 RID: 18132 RVA: 0x000E9F3E File Offset: 0x000E813E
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

		// Token: 0x060046D5 RID: 18133 RVA: 0x000E9F48 File Offset: 0x000E8148
		public override bool Equals(object obj)
		{
			if (obj == this)
			{
				return true;
			}
			WebDisplayNameAttribute webDisplayNameAttribute = obj as WebDisplayNameAttribute;
			return webDisplayNameAttribute != null && webDisplayNameAttribute.DisplayName == this.DisplayName;
		}

		// Token: 0x060046D6 RID: 18134 RVA: 0x000E9F78 File Offset: 0x000E8178
		public override int GetHashCode()
		{
			return this.DisplayName.GetHashCode();
		}

		// Token: 0x060046D7 RID: 18135 RVA: 0x000E9F85 File Offset: 0x000E8185
		public override bool IsDefaultAttribute()
		{
			return this.Equals(WebDisplayNameAttribute.Default);
		}

		// Token: 0x040026C0 RID: 9920
		public static readonly WebDisplayNameAttribute Default = new WebDisplayNameAttribute();

		// Token: 0x040026C1 RID: 9921
		private string _displayName;
	}
}
