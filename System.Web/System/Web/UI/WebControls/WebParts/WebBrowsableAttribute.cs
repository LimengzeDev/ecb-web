using System;

namespace System.Web.UI.WebControls.WebParts
{
	// Token: 0x02000573 RID: 1395
	[AttributeUsage(AttributeTargets.Property)]
	public sealed class WebBrowsableAttribute : Attribute
	{
		// Token: 0x060046C0 RID: 18112 RVA: 0x000E9DFC File Offset: 0x000E7FFC
		public WebBrowsableAttribute() : this(true)
		{
		}

		// Token: 0x060046C1 RID: 18113 RVA: 0x000E9E05 File Offset: 0x000E8005
		public WebBrowsableAttribute(bool browsable)
		{
			this._browsable = browsable;
		}

		// Token: 0x170014CD RID: 5325
		// (get) Token: 0x060046C2 RID: 18114 RVA: 0x000E9E14 File Offset: 0x000E8014
		public bool Browsable
		{
			get
			{
				return this._browsable;
			}
		}

		// Token: 0x060046C3 RID: 18115 RVA: 0x000E9E1C File Offset: 0x000E801C
		public override bool Equals(object obj)
		{
			if (obj == this)
			{
				return true;
			}
			WebBrowsableAttribute webBrowsableAttribute = obj as WebBrowsableAttribute;
			return webBrowsableAttribute != null && webBrowsableAttribute.Browsable == this.Browsable;
		}

		// Token: 0x060046C4 RID: 18116 RVA: 0x000E9E49 File Offset: 0x000E8049
		public override int GetHashCode()
		{
			return this._browsable.GetHashCode();
		}

		// Token: 0x060046C5 RID: 18117 RVA: 0x000E9E56 File Offset: 0x000E8056
		public override bool IsDefaultAttribute()
		{
			return this.Equals(WebBrowsableAttribute.Default);
		}

		// Token: 0x040026BA RID: 9914
		public static readonly WebBrowsableAttribute Yes = new WebBrowsableAttribute(true);

		// Token: 0x040026BB RID: 9915
		public static readonly WebBrowsableAttribute No = new WebBrowsableAttribute(false);

		// Token: 0x040026BC RID: 9916
		public static readonly WebBrowsableAttribute Default = WebBrowsableAttribute.No;

		// Token: 0x040026BD RID: 9917
		private bool _browsable;
	}
}
