using System;
using System.ComponentModel;

namespace Microsoft.Web.UI.WebControls.Design
{
	// Token: 0x02000045 RID: 69
	public class CssAttribute
	{
		// Token: 0x0600040A RID: 1034 RVA: 0x00013BC0 File Offset: 0x00012BC0
		public CssAttribute()
		{
			this._Name = string.Empty;
			this._Value = string.Empty;
		}

		// Token: 0x0600040B RID: 1035 RVA: 0x00013BEC File Offset: 0x00012BEC
		public override string ToString()
		{
			if (this.Attribute == string.Empty)
			{
				return base.GetType().Name;
			}
			if (this.Value == string.Empty)
			{
				return this.Attribute;
			}
			return this.Attribute + ":" + this.Value;
		}

		// Token: 0x0600040C RID: 1036 RVA: 0x00013C48 File Offset: 0x00012C48
		public CssAttribute(string name, string value)
		{
			this._Name = (string)((ICloneable)name).Clone();
			this._Value = (string)((ICloneable)value).Clone();
		}

		// Token: 0x17000102 RID: 258
		// (get) Token: 0x0600040D RID: 1037 RVA: 0x00013C80 File Offset: 0x00012C80
		// (set) Token: 0x0600040E RID: 1038 RVA: 0x00013C94 File Offset: 0x00012C94
		[Browsable(true)]
		[Category("CSS")]
		public string Attribute
		{
			get
			{
				return this._Name;
			}
			set
			{
				this._Name = value;
			}
		}

		// Token: 0x17000103 RID: 259
		// (get) Token: 0x0600040F RID: 1039 RVA: 0x00013CA8 File Offset: 0x00012CA8
		// (set) Token: 0x06000410 RID: 1040 RVA: 0x00013CBC File Offset: 0x00012CBC
		[Browsable(true)]
		[Category("CSS")]
		public string Value
		{
			get
			{
				return this._Value;
			}
			set
			{
				this._Value = value;
			}
		}

		// Token: 0x040000B4 RID: 180
		private string _Name;

		// Token: 0x040000B5 RID: 181
		private string _Value;
	}
}
