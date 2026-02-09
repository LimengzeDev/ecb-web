using System;
using System.Collections;
using System.Globalization;
using System.IO;

namespace System.Web.UI
{
	// Token: 0x02000333 RID: 819
	public class XhtmlTextWriter : HtmlTextWriter
	{
		// Token: 0x17000A8A RID: 2698
		// (get) Token: 0x060025F7 RID: 9719 RVA: 0x0000782E File Offset: 0x00005A2E
		internal override bool RenderDivAroundHiddenInputs
		{
			get
			{
				return false;
			}
		}

		// Token: 0x060025F8 RID: 9720 RVA: 0x0007CC0B File Offset: 0x0007AE0B
		public XhtmlTextWriter(TextWriter writer) : this(writer, "\t")
		{
		}

		// Token: 0x060025F9 RID: 9721 RVA: 0x0007CC1C File Offset: 0x0007AE1C
		public XhtmlTextWriter(TextWriter writer, string tabString) : base(writer, tabString)
		{
			this._commonAttributes.Add("class", true);
			this._commonAttributes.Add("id", true);
			this._commonAttributes.Add("title", true);
			this._commonAttributes.Add("xml:lang", true);
			this.AddRecognizedAttributes("head", new string[]
			{
				"xml:lang"
			});
			this._suppressCommonAttributes["head"] = true;
			this.AddRecognizedAttributes("html", new string[]
			{
				"xml:lang",
				"version",
				"xmlns"
			});
			this._suppressCommonAttributes["html"] = true;
			this.AddRecognizedAttributes("title", new string[]
			{
				"xml:lang"
			});
			this._suppressCommonAttributes["title"] = true;
			this.AddRecognizedAttributes("blockquote", new string[]
			{
				"cite"
			});
			this.AddRecognizedAttributes("br", new string[]
			{
				"class",
				"id",
				"title"
			});
			this._suppressCommonAttributes["br"] = true;
			this.AddRecognizedAttributes("pre", new string[]
			{
				"xml:space"
			});
			this.AddRecognizedAttributes("q", new string[]
			{
				"cite"
			});
			this.AddRecognizedAttributes("a", new string[]
			{
				"accesskey",
				"charset",
				"href",
				"hreflang",
				"rel",
				"rev",
				"tabindex",
				"type",
				"title"
			});
			this.AddRecognizedAttributes("form", new string[]
			{
				"action",
				"method",
				"enctype"
			});
			this.AddRecognizedAttributes("input", new string[]
			{
				"accesskey",
				"checked",
				"maxlength",
				"name",
				"size",
				"src",
				"tabindex",
				"type",
				"value",
				"title",
				"disabled"
			});
			this.AddRecognizedAttributes("label", new string[]
			{
				"accesskey"
			});
			this.AddRecognizedAttributes("label", new string[]
			{
				"for"
			});
			this.AddRecognizedAttributes("select", new string[]
			{
				"multiple",
				"name",
				"size",
				"tabindex",
				"disabled"
			});
			this.AddRecognizedAttributes("option", new string[]
			{
				"selected",
				"value"
			});
			this.AddRecognizedAttributes("textarea", new string[]
			{
				"accesskey",
				"cols",
				"name",
				"rows",
				"tabindex"
			});
			this.AddRecognizedAttributes("table", new string[]
			{
				"summary",
				"width"
			});
			this.AddRecognizedAttributes("td", new string[]
			{
				"abbr",
				"align",
				"axis",
				"colspan",
				"headers",
				"rowspan",
				"scope",
				"valign"
			});
			this.AddRecognizedAttributes("th", new string[]
			{
				"abbr",
				"align",
				"axis",
				"colspan",
				"headers",
				"rowspan",
				"scope",
				"valign"
			});
			this.AddRecognizedAttributes("tr", new string[]
			{
				"align",
				"valign"
			});
			this.AddRecognizedAttributes("img", new string[]
			{
				"alt",
				"height",
				"longdesc",
				"src",
				"width"
			});
			this.AddRecognizedAttributes("object", new string[]
			{
				"archive",
				"classid",
				"codebase",
				"codetype",
				"data",
				"declare",
				"height",
				"name",
				"standby",
				"tabindex",
				"type",
				"width"
			});
			this.AddRecognizedAttributes("param", new string[]
			{
				"id",
				"name",
				"type",
				"value",
				"valuetype"
			});
			this.AddRecognizedAttributes("meta", new string[]
			{
				"xml:lang",
				"content",
				"http-equiv",
				"name",
				"scheme"
			});
			this._suppressCommonAttributes["meta"] = true;
			this.AddRecognizedAttributes("link", new string[]
			{
				"charset",
				"href",
				"hreflang",
				"media",
				"rel",
				"rev",
				"type"
			});
			this.AddRecognizedAttributes("base", new string[]
			{
				"href"
			});
			this._suppressCommonAttributes["base"] = true;
			this.AddRecognizedAttributes("optgroup", new string[]
			{
				"disabled",
				"label"
			});
			this.AddRecognizedAttributes("ol", new string[]
			{
				"start"
			});
			this.AddRecognizedAttributes("li", new string[]
			{
				"value"
			});
			this.AddRecognizedAttributes("style", new string[]
			{
				"xml:lang",
				"media",
				"title",
				"type",
				"xml:space"
			});
			this._suppressCommonAttributes["style"] = true;
		}

		// Token: 0x060025FA RID: 9722 RVA: 0x0007D2C3 File Offset: 0x0007B4C3
		public virtual void AddRecognizedAttribute(string elementName, string attributeName)
		{
			this.AddRecognizedAttributes(elementName, new string[]
			{
				attributeName
			});
		}

		// Token: 0x060025FB RID: 9723 RVA: 0x0007D2D8 File Offset: 0x0007B4D8
		private void AddRecognizedAttributes(string elementName, params string[] attributes)
		{
			Hashtable hashtable = (Hashtable)this._elementSpecificAttributes[elementName];
			if (hashtable == null)
			{
				hashtable = new Hashtable(StringComparer.CurrentCultureIgnoreCase);
				this._elementSpecificAttributes[elementName] = hashtable;
			}
			foreach (string key in attributes)
			{
				hashtable.Add(key, true);
			}
		}

		// Token: 0x060025FC RID: 9724 RVA: 0x0007D334 File Offset: 0x0007B534
		public override bool IsValidFormAttribute(string attributeName)
		{
			Hashtable hashtable = (Hashtable)this._elementSpecificAttributes["form"];
			return hashtable != null && hashtable[attributeName] != null;
		}

		// Token: 0x060025FD RID: 9725 RVA: 0x0007D368 File Offset: 0x0007B568
		protected override bool OnAttributeRender(string name, string value, HtmlTextWriterAttribute key)
		{
			return (this._commonAttributes[name] != null && this._suppressCommonAttributes[base.TagName] == null) || (this._elementSpecificAttributes[base.TagName] != null && ((Hashtable)this._elementSpecificAttributes[base.TagName])[name] != null);
		}

		// Token: 0x060025FE RID: 9726 RVA: 0x0007D3CC File Offset: 0x0007B5CC
		protected override bool OnStyleAttributeRender(string name, string value, HtmlTextWriterStyle key)
		{
			return this._docType != XhtmlMobileDocType.XhtmlBasic && (!base.TagName.ToLower(CultureInfo.InvariantCulture).Equals("div") || !name.ToLower(CultureInfo.InvariantCulture).Equals("border-collapse"));
		}

		// Token: 0x060025FF RID: 9727 RVA: 0x0007D41C File Offset: 0x0007B61C
		public virtual void RemoveRecognizedAttribute(string elementName, string attributeName)
		{
			Hashtable hashtable = (Hashtable)this._elementSpecificAttributes[elementName];
			if (hashtable == null)
			{
				hashtable = new Hashtable(StringComparer.CurrentCultureIgnoreCase);
				this._elementSpecificAttributes[elementName] = hashtable;
			}
			if (this._commonAttributes[attributeName] == null || this._suppressCommonAttributes[elementName] != null)
			{
				hashtable.Remove(attributeName);
				return;
			}
			this._suppressCommonAttributes[elementName] = true;
			foreach (object obj in this._commonAttributes.Keys)
			{
				string a = (string)obj;
				if (a != attributeName)
				{
					hashtable.Add(attributeName, true);
				}
			}
		}

		// Token: 0x06002600 RID: 9728 RVA: 0x0007D4EC File Offset: 0x0007B6EC
		public virtual void SetDocType(XhtmlMobileDocType docType)
		{
			this._docType = docType;
			if (docType != XhtmlMobileDocType.XhtmlBasic && this._commonAttributes["style"] == null)
			{
				this._commonAttributes.Add("style", true);
			}
		}

		// Token: 0x06002601 RID: 9729 RVA: 0x0007D520 File Offset: 0x0007B720
		public override void WriteBreak()
		{
			this.WriteFullBeginTag("br/");
		}

		// Token: 0x17000A8B RID: 2699
		// (get) Token: 0x06002602 RID: 9730 RVA: 0x0007D52D File Offset: 0x0007B72D
		protected Hashtable CommonAttributes
		{
			get
			{
				return this._commonAttributes;
			}
		}

		// Token: 0x17000A8C RID: 2700
		// (get) Token: 0x06002603 RID: 9731 RVA: 0x0007D535 File Offset: 0x0007B735
		protected Hashtable ElementSpecificAttributes
		{
			get
			{
				return this._elementSpecificAttributes;
			}
		}

		// Token: 0x17000A8D RID: 2701
		// (get) Token: 0x06002604 RID: 9732 RVA: 0x0007D53D File Offset: 0x0007B73D
		protected Hashtable SuppressCommonAttributes
		{
			get
			{
				return this._suppressCommonAttributes;
			}
		}

		// Token: 0x04001DA9 RID: 7593
		private Hashtable _commonAttributes = new Hashtable();

		// Token: 0x04001DAA RID: 7594
		private Hashtable _elementSpecificAttributes = new Hashtable(StringComparer.CurrentCultureIgnoreCase);

		// Token: 0x04001DAB RID: 7595
		private Hashtable _suppressCommonAttributes = new Hashtable(StringComparer.CurrentCultureIgnoreCase);

		// Token: 0x04001DAC RID: 7596
		private XhtmlMobileDocType _docType;
	}
}
