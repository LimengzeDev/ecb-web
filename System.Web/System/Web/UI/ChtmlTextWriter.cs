using System;
using System.Collections;
using System.IO;
using System.Web.Util;

namespace System.Web.UI
{
	// Token: 0x0200024F RID: 591
	public class ChtmlTextWriter : Html32TextWriter
	{
		// Token: 0x06001B3D RID: 6973 RVA: 0x00055275 File Offset: 0x00053475
		public ChtmlTextWriter(TextWriter writer) : this(writer, "\t")
		{
		}

		// Token: 0x06001B3E RID: 6974 RVA: 0x00055284 File Offset: 0x00053484
		public ChtmlTextWriter(TextWriter writer, string tabString) : base(writer, tabString)
		{
			this._globalSuppressedAttributes["onclick"] = true;
			this._globalSuppressedAttributes["ondblclick"] = true;
			this._globalSuppressedAttributes["onmousedown"] = true;
			this._globalSuppressedAttributes["onmouseup"] = true;
			this._globalSuppressedAttributes["onmouseover"] = true;
			this._globalSuppressedAttributes["onmousemove"] = true;
			this._globalSuppressedAttributes["onmouseout"] = true;
			this._globalSuppressedAttributes["onkeypress"] = true;
			this._globalSuppressedAttributes["onkeydown"] = true;
			this._globalSuppressedAttributes["onkeyup"] = true;
			this.RemoveRecognizedAttributeInternal("div", "accesskey");
			this.RemoveRecognizedAttributeInternal("div", "cellspacing");
			this.RemoveRecognizedAttributeInternal("div", "cellpadding");
			this.RemoveRecognizedAttributeInternal("div", "gridlines");
			this.RemoveRecognizedAttributeInternal("div", "rules");
			this.RemoveRecognizedAttributeInternal("span", "cellspacing");
			this.RemoveRecognizedAttributeInternal("span", "cellpadding");
			this.RemoveRecognizedAttributeInternal("span", "gridlines");
			this.RemoveRecognizedAttributeInternal("span", "rules");
		}

		// Token: 0x06001B3F RID: 6975 RVA: 0x00055438 File Offset: 0x00053638
		public virtual void AddRecognizedAttribute(string elementName, string attributeName)
		{
			Hashtable hashtable = (Hashtable)this._recognizedAttributes[elementName];
			if (hashtable == null)
			{
				hashtable = new Hashtable(StringComparer.CurrentCultureIgnoreCase);
				this._recognizedAttributes[elementName] = hashtable;
			}
			hashtable.Add(attributeName, true);
		}

		// Token: 0x06001B40 RID: 6976 RVA: 0x00055480 File Offset: 0x00053680
		protected override bool OnAttributeRender(string name, string value, HtmlTextWriterAttribute key)
		{
			Hashtable hashtable = (Hashtable)this._recognizedAttributes[base.TagName];
			if (hashtable != null && hashtable[name] != null)
			{
				return true;
			}
			if (this._globalSuppressedAttributes[name] != null)
			{
				return false;
			}
			Hashtable hashtable2 = (Hashtable)this._suppressedAttributes[base.TagName];
			return hashtable2 == null || hashtable2[name] == null;
		}

		// Token: 0x06001B41 RID: 6977 RVA: 0x000554E8 File Offset: 0x000536E8
		protected override bool OnStyleAttributeRender(string name, string value, HtmlTextWriterStyle key)
		{
			return (key != HtmlTextWriterStyle.TextDecoration || !StringUtil.EqualsIgnoreCase("line-through", value)) && base.OnStyleAttributeRender(name, value, key);
		}

		// Token: 0x06001B42 RID: 6978 RVA: 0x00055507 File Offset: 0x00053707
		protected override bool OnTagRender(string name, HtmlTextWriterTag key)
		{
			return base.OnTagRender(name, key) && key != HtmlTextWriterTag.Span;
		}

		// Token: 0x06001B43 RID: 6979 RVA: 0x0005551D File Offset: 0x0005371D
		public virtual void RemoveRecognizedAttribute(string elementName, string attributeName)
		{
			this.RemoveRecognizedAttributeInternal(elementName, attributeName);
		}

		// Token: 0x06001B44 RID: 6980 RVA: 0x00055528 File Offset: 0x00053728
		private void RemoveRecognizedAttributeInternal(string elementName, string attributeName)
		{
			Hashtable hashtable = (Hashtable)this._suppressedAttributes[elementName];
			if (hashtable == null)
			{
				hashtable = new Hashtable(StringComparer.CurrentCultureIgnoreCase);
				this._suppressedAttributes[elementName] = hashtable;
			}
			hashtable.Add(attributeName, true);
			hashtable = (Hashtable)this._recognizedAttributes[elementName];
			if (hashtable == null)
			{
				hashtable = new Hashtable(StringComparer.CurrentCultureIgnoreCase);
				this._recognizedAttributes[elementName] = hashtable;
			}
			hashtable.Remove(attributeName);
		}

		// Token: 0x06001B45 RID: 6981 RVA: 0x000555A3 File Offset: 0x000537A3
		public override void WriteBreak()
		{
			this.Write("<br>");
		}

		// Token: 0x06001B46 RID: 6982 RVA: 0x000555B0 File Offset: 0x000537B0
		public override void WriteEncodedText(string text)
		{
			if (text == null || text.Length == 0)
			{
				return;
			}
			int length = text.Length;
			int num = -1;
			for (int i = 0; i < length; i++)
			{
				int num2 = (int)text[i];
				if (num2 > 160 && num2 < 256)
				{
					if (num != -1)
					{
						base.WriteEncodedText(text.Substring(num, i - num));
						num = -1;
					}
					base.Write(text[i]);
				}
				else if (num == -1)
				{
					num = i;
				}
			}
			if (num != -1)
			{
				if (num == 0)
				{
					base.WriteEncodedText(text);
					return;
				}
				base.WriteEncodedText(text.Substring(num, length - num));
			}
		}

		// Token: 0x170007A9 RID: 1961
		// (get) Token: 0x06001B47 RID: 6983 RVA: 0x00055640 File Offset: 0x00053840
		protected Hashtable RecognizedAttributes
		{
			get
			{
				return this._recognizedAttributes;
			}
		}

		// Token: 0x170007AA RID: 1962
		// (get) Token: 0x06001B48 RID: 6984 RVA: 0x00055648 File Offset: 0x00053848
		protected Hashtable SuppressedAttributes
		{
			get
			{
				return this._suppressedAttributes;
			}
		}

		// Token: 0x170007AB RID: 1963
		// (get) Token: 0x06001B49 RID: 6985 RVA: 0x00055650 File Offset: 0x00053850
		protected Hashtable GlobalSuppressedAttributes
		{
			get
			{
				return this._globalSuppressedAttributes;
			}
		}

		// Token: 0x0400188F RID: 6287
		private Hashtable _recognizedAttributes = new Hashtable(StringComparer.CurrentCultureIgnoreCase);

		// Token: 0x04001890 RID: 6288
		private Hashtable _suppressedAttributes = new Hashtable(StringComparer.CurrentCultureIgnoreCase);

		// Token: 0x04001891 RID: 6289
		private Hashtable _globalSuppressedAttributes = new Hashtable(StringComparer.CurrentCultureIgnoreCase);
	}
}
