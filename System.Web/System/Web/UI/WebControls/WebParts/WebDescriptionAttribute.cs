using System;

namespace System.Web.UI.WebControls.WebParts
{
	// Token: 0x02000574 RID: 1396
	[AttributeUsage(AttributeTargets.Property)]
	public class WebDescriptionAttribute : Attribute
	{
		// Token: 0x060046C7 RID: 18119 RVA: 0x000E9E85 File Offset: 0x000E8085
		public WebDescriptionAttribute() : this(string.Empty)
		{
		}

		// Token: 0x060046C8 RID: 18120 RVA: 0x000E9E92 File Offset: 0x000E8092
		public WebDescriptionAttribute(string description)
		{
			this._description = description;
		}

		// Token: 0x170014CE RID: 5326
		// (get) Token: 0x060046C9 RID: 18121 RVA: 0x000E9EA1 File Offset: 0x000E80A1
		public virtual string Description
		{
			get
			{
				return this.DescriptionValue;
			}
		}

		// Token: 0x170014CF RID: 5327
		// (get) Token: 0x060046CA RID: 18122 RVA: 0x000E9EA9 File Offset: 0x000E80A9
		// (set) Token: 0x060046CB RID: 18123 RVA: 0x000E9EB1 File Offset: 0x000E80B1
		protected string DescriptionValue
		{
			get
			{
				return this._description;
			}
			set
			{
				this._description = value;
			}
		}

		// Token: 0x060046CC RID: 18124 RVA: 0x000E9EBC File Offset: 0x000E80BC
		public override bool Equals(object obj)
		{
			if (obj == this)
			{
				return true;
			}
			WebDescriptionAttribute webDescriptionAttribute = obj as WebDescriptionAttribute;
			return webDescriptionAttribute != null && webDescriptionAttribute.Description == this.Description;
		}

		// Token: 0x060046CD RID: 18125 RVA: 0x000E9EEC File Offset: 0x000E80EC
		public override int GetHashCode()
		{
			return this.Description.GetHashCode();
		}

		// Token: 0x060046CE RID: 18126 RVA: 0x000E9EF9 File Offset: 0x000E80F9
		public override bool IsDefaultAttribute()
		{
			return this.Equals(WebDescriptionAttribute.Default);
		}

		// Token: 0x040026BE RID: 9918
		public static readonly WebDescriptionAttribute Default = new WebDescriptionAttribute();

		// Token: 0x040026BF RID: 9919
		private string _description;
	}
}
