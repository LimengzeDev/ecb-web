using System;
using System.ComponentModel;
using System.Globalization;

namespace System.Web.UI.HtmlControls
{
	// Token: 0x02000344 RID: 836
	[Designer("System.Web.UI.Design.HtmlIntrinsicControlDesigner, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[ToolboxItem(false)]
	public abstract class HtmlControl : Control, IAttributeAccessor
	{
		// Token: 0x0600268C RID: 9868 RVA: 0x0007E6B2 File Offset: 0x0007C8B2
		protected HtmlControl() : this("span")
		{
		}

		// Token: 0x0600268D RID: 9869 RVA: 0x0007E6BF File Offset: 0x0007C8BF
		protected HtmlControl(string tag)
		{
			this._tagName = tag;
		}

		// Token: 0x17000AAA RID: 2730
		// (get) Token: 0x0600268E RID: 9870 RVA: 0x0007E6CE File Offset: 0x0007C8CE
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public AttributeCollection Attributes
		{
			get
			{
				if (this._attributes == null)
				{
					this._attributes = new AttributeCollection(this.ViewState);
				}
				return this._attributes;
			}
		}

		// Token: 0x17000AAB RID: 2731
		// (get) Token: 0x0600268F RID: 9871 RVA: 0x0007E6EF File Offset: 0x0007C8EF
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public CssStyleCollection Style
		{
			get
			{
				return this.Attributes.CssStyle;
			}
		}

		// Token: 0x17000AAC RID: 2732
		// (get) Token: 0x06002690 RID: 9872 RVA: 0x0007E6FC File Offset: 0x0007C8FC
		[WebCategory("Appearance")]
		[DefaultValue("")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public virtual string TagName
		{
			get
			{
				return this._tagName;
			}
		}

		// Token: 0x17000AAD RID: 2733
		// (get) Token: 0x06002691 RID: 9873 RVA: 0x0007E704 File Offset: 0x0007C904
		// (set) Token: 0x06002692 RID: 9874 RVA: 0x0007E732 File Offset: 0x0007C932
		[WebCategory("Behavior")]
		[DefaultValue(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[TypeConverter(typeof(MinimizableAttributeTypeConverter))]
		public bool Disabled
		{
			get
			{
				string text = this.Attributes["disabled"];
				return text != null && text.Equals("disabled");
			}
			set
			{
				if (value)
				{
					this.Attributes["disabled"] = "disabled";
					return;
				}
				this.Attributes["disabled"] = null;
			}
		}

		// Token: 0x17000AAE RID: 2734
		// (get) Token: 0x06002693 RID: 9875 RVA: 0x000098C3 File Offset: 0x00007AC3
		protected override bool ViewStateIgnoresCase
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06002694 RID: 9876 RVA: 0x0006099F File Offset: 0x0005EB9F
		protected override ControlCollection CreateControlCollection()
		{
			return new EmptyControlCollection(this);
		}

		// Token: 0x06002695 RID: 9877 RVA: 0x0007E75E File Offset: 0x0007C95E
		protected internal override void Render(HtmlTextWriter writer)
		{
			this.RenderBeginTag(writer);
		}

		// Token: 0x06002696 RID: 9878 RVA: 0x0007E767 File Offset: 0x0007C967
		protected virtual void RenderAttributes(HtmlTextWriter writer)
		{
			if (this.ID != null)
			{
				writer.WriteAttribute("id", this.ClientID);
			}
			this.Attributes.Render(writer);
		}

		// Token: 0x06002697 RID: 9879 RVA: 0x0007E78E File Offset: 0x0007C98E
		protected virtual void RenderBeginTag(HtmlTextWriter writer)
		{
			writer.WriteBeginTag(this.TagName);
			this.RenderAttributes(writer);
			writer.Write('>');
		}

		// Token: 0x06002698 RID: 9880 RVA: 0x0007E7AB File Offset: 0x0007C9AB
		string IAttributeAccessor.GetAttribute(string name)
		{
			return this.GetAttribute(name);
		}

		// Token: 0x06002699 RID: 9881 RVA: 0x0007E7B4 File Offset: 0x0007C9B4
		protected virtual string GetAttribute(string name)
		{
			return this.Attributes[name];
		}

		// Token: 0x0600269A RID: 9882 RVA: 0x0007E7C2 File Offset: 0x0007C9C2
		void IAttributeAccessor.SetAttribute(string name, string value)
		{
			this.SetAttribute(name, value);
		}

		// Token: 0x0600269B RID: 9883 RVA: 0x0007E7CC File Offset: 0x0007C9CC
		protected virtual void SetAttribute(string name, string value)
		{
			this.Attributes[name] = value;
		}

		// Token: 0x0600269C RID: 9884 RVA: 0x0007E7DC File Offset: 0x0007C9DC
		internal void PreProcessRelativeReferenceAttribute(HtmlTextWriter writer, string attribName)
		{
			string text = this.Attributes[attribName];
			if (string.IsNullOrEmpty(text))
			{
				return;
			}
			try
			{
				text = base.ResolveClientUrl(text);
			}
			catch (Exception ex)
			{
				throw new HttpException(SR.GetString("Property_Had_Malformed_Url", new object[]
				{
					attribName,
					ex.Message
				}));
			}
			writer.WriteAttribute(attribName, text);
			this.Attributes.Remove(attribName);
		}

		// Token: 0x0600269D RID: 9885 RVA: 0x0007E854 File Offset: 0x0007CA54
		internal static string MapStringAttributeToString(string s)
		{
			if (s != null && s.Length == 0)
			{
				return null;
			}
			return s;
		}

		// Token: 0x0600269E RID: 9886 RVA: 0x0007E864 File Offset: 0x0007CA64
		internal static string MapIntegerAttributeToString(int n)
		{
			if (n == -1)
			{
				return null;
			}
			return n.ToString(NumberFormatInfo.InvariantInfo);
		}

		// Token: 0x04001DB7 RID: 7607
		internal string _tagName;

		// Token: 0x04001DB8 RID: 7608
		private AttributeCollection _attributes;
	}
}
