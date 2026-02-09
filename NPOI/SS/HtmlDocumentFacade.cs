using System;
using System.Collections.Generic;
using System.Text;
using System.Xml;

namespace NPOI.SS
{
	// Token: 0x020000DF RID: 223
	public class HtmlDocumentFacade
	{
		// Token: 0x0600050A RID: 1290 RVA: 0x00012C14 File Offset: 0x00010E14
		public HtmlDocumentFacade(XmlDocument document)
		{
			this.document = document;
			this.html = document.CreateElement("html");
			document.AppendChild(this.html);
			this.body = document.CreateElement("body");
			this.head = document.CreateElement("head");
			this.stylesheetElement = document.CreateElement("style");
			this.stylesheetElement.SetAttribute("type", "text/css");
			this.html.AppendChild(this.head);
			this.html.AppendChild(this.body);
			this.head.AppendChild(this.stylesheetElement);
			this.AddCharset();
			this.AddStyleClass(this.body, "b", "white-space-collapsing:preserve;");
		}

		// Token: 0x0600050B RID: 1291 RVA: 0x00012CF4 File Offset: 0x00010EF4
		public void AddCharset()
		{
			XmlElement xmlElement = this.document.CreateElement("meta");
			xmlElement.SetAttribute("http-equiv", "Content-Type");
			xmlElement.SetAttribute("content", "text/html; charset=UTF-8");
			this.head.AppendChild(xmlElement);
		}

		// Token: 0x0600050C RID: 1292 RVA: 0x00012D3F File Offset: 0x00010F3F
		public void AddAuthor(string value)
		{
			this.AddMeta("author", value);
		}

		// Token: 0x0600050D RID: 1293 RVA: 0x00012D4D File Offset: 0x00010F4D
		public void AddDescription(string value)
		{
			this.AddMeta("description", value);
		}

		// Token: 0x0600050E RID: 1294 RVA: 0x00012D5B File Offset: 0x00010F5B
		public void AddKeywords(string value)
		{
			this.AddMeta("keywords", value);
		}

		// Token: 0x0600050F RID: 1295 RVA: 0x00012D6C File Offset: 0x00010F6C
		public void AddMeta(string name, string value)
		{
			XmlElement xmlElement = this.document.CreateElement("meta");
			xmlElement.SetAttribute("name", name);
			xmlElement.SetAttribute("content", value);
			this.head.AppendChild(xmlElement);
		}

		// Token: 0x06000510 RID: 1296 RVA: 0x00012DB0 File Offset: 0x00010FB0
		public void AddStyleClass(XmlElement element, string classNamePrefix, string style)
		{
			string attribute = element.GetAttribute("class");
			string orCreateCssClass = this.GetOrCreateCssClass(element.Name, classNamePrefix, style);
			string namespaceURI = string.IsNullOrEmpty(attribute) ? orCreateCssClass : (attribute + " " + orCreateCssClass);
			element.GetAttribute("class", namespaceURI);
		}

		// Token: 0x06000511 RID: 1297 RVA: 0x00012DFD File Offset: 0x00010FFD
		public XmlElement CreateBlock()
		{
			return this.document.CreateElement("div");
		}

		// Token: 0x06000512 RID: 1298 RVA: 0x00012E10 File Offset: 0x00011010
		public XmlElement CreateBookmark(string name)
		{
			XmlElement xmlElement = this.document.CreateElement("a");
			xmlElement.SetAttribute("name", name);
			return xmlElement;
		}

		// Token: 0x06000513 RID: 1299 RVA: 0x00012E3B File Offset: 0x0001103B
		public XmlElement CreateHeader1()
		{
			return this.document.CreateElement("h1");
		}

		// Token: 0x06000514 RID: 1300 RVA: 0x00012E4D File Offset: 0x0001104D
		public XmlElement CreateHeader2()
		{
			return this.document.CreateElement("h2");
		}

		// Token: 0x06000515 RID: 1301 RVA: 0x00012E60 File Offset: 0x00011060
		public XmlElement CreateHyperlink(string internalDestination)
		{
			XmlElement xmlElement = this.document.CreateElement("a");
			xmlElement.SetAttribute("href", internalDestination);
			return xmlElement;
		}

		// Token: 0x06000516 RID: 1302 RVA: 0x00012E8C File Offset: 0x0001108C
		public XmlElement CreateImage(string src)
		{
			XmlElement xmlElement = this.document.CreateElement("img");
			xmlElement.SetAttribute("src", src);
			return xmlElement;
		}

		// Token: 0x06000517 RID: 1303 RVA: 0x00012EB7 File Offset: 0x000110B7
		public XmlElement CreateLineBreak()
		{
			return this.document.CreateElement("br");
		}

		// Token: 0x06000518 RID: 1304 RVA: 0x00012EC9 File Offset: 0x000110C9
		public XmlElement CreateListItem()
		{
			return this.document.CreateElement("li");
		}

		// Token: 0x06000519 RID: 1305 RVA: 0x00012EDB File Offset: 0x000110DB
		public XmlElement CreateParagraph()
		{
			return this.document.CreateElement("p");
		}

		// Token: 0x0600051A RID: 1306 RVA: 0x00012EED File Offset: 0x000110ED
		public XmlElement CreateTable()
		{
			return this.document.CreateElement("table");
		}

		// Token: 0x0600051B RID: 1307 RVA: 0x00012EFF File Offset: 0x000110FF
		public XmlElement CreateTableBody()
		{
			return this.document.CreateElement("tbody");
		}

		// Token: 0x0600051C RID: 1308 RVA: 0x00012F11 File Offset: 0x00011111
		public XmlElement CreateTableCell()
		{
			return this.document.CreateElement("td");
		}

		// Token: 0x0600051D RID: 1309 RVA: 0x00012F23 File Offset: 0x00011123
		public XmlElement CreateTableColumn()
		{
			return this.document.CreateElement("col");
		}

		// Token: 0x0600051E RID: 1310 RVA: 0x00012F35 File Offset: 0x00011135
		public XmlElement CreateTableColumnGroup()
		{
			return this.document.CreateElement("colgroup");
		}

		// Token: 0x0600051F RID: 1311 RVA: 0x00012F47 File Offset: 0x00011147
		public XmlElement CreateTableHeader()
		{
			return this.document.CreateElement("thead");
		}

		// Token: 0x06000520 RID: 1312 RVA: 0x00012F59 File Offset: 0x00011159
		public XmlElement CreateTableHeaderCell()
		{
			return this.document.CreateElement("th");
		}

		// Token: 0x06000521 RID: 1313 RVA: 0x00012F6B File Offset: 0x0001116B
		public XmlElement CreateTableRow()
		{
			return this.document.CreateElement("tr");
		}

		// Token: 0x06000522 RID: 1314 RVA: 0x00012F7D File Offset: 0x0001117D
		public XmlText CreateText(string data)
		{
			return this.document.CreateTextNode(data);
		}

		// Token: 0x06000523 RID: 1315 RVA: 0x00012F8B File Offset: 0x0001118B
		public XmlElement CreateUnorderedList()
		{
			return this.document.CreateElement("ul");
		}

		// Token: 0x17000161 RID: 353
		// (get) Token: 0x06000524 RID: 1316 RVA: 0x00012F9D File Offset: 0x0001119D
		public XmlElement Body
		{
			get
			{
				return this.body;
			}
		}

		// Token: 0x17000162 RID: 354
		// (get) Token: 0x06000525 RID: 1317 RVA: 0x00012FA5 File Offset: 0x000111A5
		public XmlDocument Document
		{
			get
			{
				return this.document;
			}
		}

		// Token: 0x17000163 RID: 355
		// (get) Token: 0x06000526 RID: 1318 RVA: 0x00012FAD File Offset: 0x000111AD
		public XmlElement Head
		{
			get
			{
				return this.head;
			}
		}

		// Token: 0x06000527 RID: 1319 RVA: 0x00012FB8 File Offset: 0x000111B8
		public string GetOrCreateCssClass(string tagName, string classNamePrefix, string style)
		{
			if (!this.stylesheet.ContainsKey(tagName))
			{
				this.stylesheet.Add(tagName, new Dictionary<string, string>(1));
			}
			Dictionary<string, string> dictionary = this.stylesheet[tagName];
			if (dictionary.ContainsKey(style))
			{
				return dictionary[style];
			}
			string text = classNamePrefix + (dictionary.Count + 1);
			dictionary.Add(style, text);
			return text;
		}

		// Token: 0x17000164 RID: 356
		// (get) Token: 0x06000528 RID: 1320 RVA: 0x00013022 File Offset: 0x00011222
		// (set) Token: 0x06000529 RID: 1321 RVA: 0x0001303C File Offset: 0x0001123C
		public string Title
		{
			get
			{
				if (this.title == null)
				{
					return null;
				}
				return this.titleText.InnerText;
			}
			set
			{
				if (string.IsNullOrEmpty(value) && this.title != null)
				{
					this.head.RemoveChild(this.title);
					this.title = null;
					this.titleText = null;
				}
				if (this.title == null)
				{
					this.title = this.document.CreateElement("title");
					this.titleText = this.document.CreateTextNode(value);
					this.title.AppendChild(this.titleText);
					this.head.AppendChild(this.title);
				}
				this.titleText.InnerText = value;
			}
		}

		// Token: 0x0600052A RID: 1322 RVA: 0x000130DC File Offset: 0x000112DC
		public void UpdateStylesheet()
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (KeyValuePair<string, Dictionary<string, string>> keyValuePair in this.stylesheet)
			{
				string key = keyValuePair.Key;
				foreach (KeyValuePair<string, string> keyValuePair2 in keyValuePair.Value)
				{
					string key2 = keyValuePair2.Key;
					string value = keyValuePair2.Value;
					stringBuilder.Append(string.Concat(new string[]
					{
						key,
						".",
						value,
						"{",
						key2,
						"}\n"
					}));
				}
			}
			this.stylesheetElement.InnerText = stringBuilder.ToString();
		}

		// Token: 0x040003A5 RID: 933
		protected XmlElement body;

		// Token: 0x040003A6 RID: 934
		protected XmlDocument document;

		// Token: 0x040003A7 RID: 935
		protected XmlElement head;

		// Token: 0x040003A8 RID: 936
		protected XmlElement html;

		// Token: 0x040003A9 RID: 937
		private Dictionary<string, Dictionary<string, string>> stylesheet = new Dictionary<string, Dictionary<string, string>>();

		// Token: 0x040003AA RID: 938
		private XmlElement stylesheetElement;

		// Token: 0x040003AB RID: 939
		protected XmlElement title;

		// Token: 0x040003AC RID: 940
		protected XmlText titleText;
	}
}
