using System;
using System.ComponentModel;

namespace System.Web.UI.HtmlControls
{
	// Token: 0x0200034D RID: 845
	[ControlBuilder(typeof(HtmlEmptyTagControlBuilder))]
	public abstract class HtmlInputControl : HtmlControl
	{
		// Token: 0x060026E3 RID: 9955 RVA: 0x0007F172 File Offset: 0x0007D372
		protected HtmlInputControl(string type) : base("input")
		{
			this._type = type;
			base.Attributes["type"] = type;
		}

		// Token: 0x17000ABD RID: 2749
		// (get) Token: 0x060026E4 RID: 9956 RVA: 0x0007F197 File Offset: 0x0007D397
		// (set) Token: 0x060026E5 RID: 9957 RVA: 0x00003A85 File Offset: 0x00001C85
		[WebCategory("Behavior")]
		[DefaultValue("")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public virtual string Name
		{
			get
			{
				return this.UniqueID;
			}
			set
			{
			}
		}

		// Token: 0x17000ABE RID: 2750
		// (get) Token: 0x060026E6 RID: 9958 RVA: 0x0007F19F File Offset: 0x0007D39F
		internal virtual string RenderedNameAttribute
		{
			get
			{
				return this.Name;
			}
		}

		// Token: 0x17000ABF RID: 2751
		// (get) Token: 0x060026E7 RID: 9959 RVA: 0x0007F1A8 File Offset: 0x0007D3A8
		// (set) Token: 0x060026E8 RID: 9960 RVA: 0x0007F1D0 File Offset: 0x0007D3D0
		[WebCategory("Appearance")]
		[DefaultValue("")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public virtual string Value
		{
			get
			{
				string text = base.Attributes["value"];
				if (text == null)
				{
					return string.Empty;
				}
				return text;
			}
			set
			{
				base.Attributes["value"] = HtmlControl.MapStringAttributeToString(value);
			}
		}

		// Token: 0x17000AC0 RID: 2752
		// (get) Token: 0x060026E9 RID: 9961 RVA: 0x0007F1E8 File Offset: 0x0007D3E8
		[WebCategory("Behavior")]
		[DefaultValue("")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public string Type
		{
			get
			{
				string text = base.Attributes["type"];
				if (!string.IsNullOrEmpty(text))
				{
					return text;
				}
				if (this._type == null)
				{
					return string.Empty;
				}
				return this._type;
			}
		}

		// Token: 0x060026EA RID: 9962 RVA: 0x0007F224 File Offset: 0x0007D424
		protected override void RenderAttributes(HtmlTextWriter writer)
		{
			writer.WriteAttribute("name", this.RenderedNameAttribute);
			base.Attributes.Remove("name");
			bool flag = false;
			string type = this.Type;
			if (!string.IsNullOrEmpty(type))
			{
				writer.WriteAttribute("type", type);
				base.Attributes.Remove("type");
				flag = true;
			}
			base.RenderAttributes(writer);
			if (flag && base.DesignMode)
			{
				base.Attributes.Add("type", type);
			}
			writer.Write(" /");
		}

		// Token: 0x04001DC5 RID: 7621
		private string _type;
	}
}
