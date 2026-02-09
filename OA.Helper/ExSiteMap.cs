using System;
using System.Text;
using System.Web;
using System.Web.Caching;
using System.Xml;

namespace OA.Helper
{
	// Token: 0x02000002 RID: 2
	public class ExSiteMap
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		public ExSiteMap(string CacheKey, string XmlPath, DateTime CacheTime)
		{
			this.CacheKey = CacheKey;
			this.XmlPath = XmlPath;
			if (this.myHttp.Cache[CacheKey] == null)
			{
				this.myDoc = new XmlDocument();
				this.myDoc.Load(XmlPath);
				this.myHttp.Cache.Insert(CacheKey, this.myDoc, null, CacheTime, Cache.NoSlidingExpiration, CacheItemPriority.Normal, null);
			}
			this.myDoc = (XmlDocument)this.myHttp.Cache[CacheKey];
			string[] array = this.myHttp.Request.Path.Split(new char[]
			{
				Convert.ToChar("/"),
				Convert.ToChar(".")
			});
			string name = array[array.Length - 2].ToLower();
			this.myXmlNode = this.myDoc.GetElementsByTagName(name);
		}

		// Token: 0x06000002 RID: 2 RVA: 0x0000213C File Offset: 0x0000033C
		public string SiteMapPath()
		{
			StringBuilder stringBuilder = new StringBuilder("");
			if (this.myXmlNode.Count > 0)
			{
				XmlNode xmlNode = this.myXmlNode[this.myXmlNode.Count - 1];
				stringBuilder.Append(xmlNode.Attributes["title"].InnerText);
				while (xmlNode.LocalName != "Root")
				{
					StringBuilder value = new StringBuilder("<a href=\"").Append(xmlNode.ParentNode.Attributes["url"].InnerText).Append("\" title=\"").Append(xmlNode.ParentNode.Attributes["description"].InnerText).Append("\">").Append(xmlNode.ParentNode.Attributes["title"].InnerText).Append("</a> » ");
					stringBuilder.Insert(0, value);
					xmlNode = xmlNode.ParentNode;
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000003 RID: 3 RVA: 0x00002250 File Offset: 0x00000450
		public string SiteMapMenu()
		{
			StringBuilder stringBuilder = new StringBuilder("<div class=\"place\"><span>位置：</span><ul class=\"placeul\">");
			try
			{
				if (this.myXmlNode.Count > 0)
				{
					XmlNode xmlNode = this.myXmlNode[this.myXmlNode.Count - 1];
					XmlNode parentNode = xmlNode.ParentNode;
					XmlNode parentNode2 = parentNode.ParentNode;
					if (parentNode2 != null)
					{
						stringBuilder.AppendFormat("<li><a href=\"{0}\" title=\"{1}\">{2}</a></li>", parentNode2.Attributes["url"].InnerText, parentNode2.Attributes["description"].InnerText, parentNode2.Attributes["title"].InnerText);
					}
					stringBuilder.AppendFormat("<li><a href=\"{0}\" title=\"{1}\">{2}</a></li>", parentNode.Attributes["url"].InnerText, parentNode.Attributes["description"].InnerText, parentNode.Attributes["title"].InnerText);
					stringBuilder.AppendFormat("<li><a href=\"{0}\" title=\"{1}\">{2}</a></li>", xmlNode.Attributes["url"].InnerText, xmlNode.Attributes["description"].InnerText, xmlNode.Attributes["title"].InnerText);
					stringBuilder.Append("</ul></div>");
				}
			}
			catch (Exception)
			{
				stringBuilder = new StringBuilder();
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000004 RID: 4 RVA: 0x000023C0 File Offset: 0x000005C0
		public string SiteTitle()
		{
			string result = "";
			if (this.myXmlNode.Count > 0)
			{
				XmlNode xmlNode = this.myXmlNode[this.myXmlNode.Count - 1];
				result = xmlNode.Attributes["title"].InnerText;
			}
			return result;
		}

		// Token: 0x04000001 RID: 1
		private HttpContext myHttp = HttpContext.Current;

		// Token: 0x04000002 RID: 2
		private XmlDocument myDoc;

		// Token: 0x04000003 RID: 3
		private string CacheKey;

		// Token: 0x04000004 RID: 4
		private string XmlPath;

		// Token: 0x04000005 RID: 5
		private XmlNodeList myXmlNode;
	}
}
