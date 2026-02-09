using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Xml;
using YunEdu.Common;

namespace WPSL.Common
{
	// Token: 0x02000009 RID: 9
	public class WordMLHelper : WordMLHelper
	{
		// Token: 0x0600000A RID: 10 RVA: 0x000021F4 File Offset: 0x000003F4
		public void CreateRow(int rowIndex, DataTable data, List<string> _keys)
		{
			XmlNodeList xmlNodeList = this.xdoc.SelectNodes("//w:tbl//w:tr[" + rowIndex + "] ", base.Nsmgr);
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			if (xmlNodeList.Count > 0)
			{
				XmlNode xmlNode = xmlNodeList[0];
				new StringBuilder();
				foreach (object obj in data.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					XmlNode xmlNode2 = xmlNode.Clone();
					dictionary.Clear();
					foreach (string text in _keys)
					{
						dictionary.Add(text, dataRow[text].ToString());
					}
					base.ReplaceNodeText(xmlNode2, dictionary);
					xmlNode.ParentNode.InsertBefore(xmlNode2, xmlNode);
				}
				xmlNode.ParentNode.RemoveChild(xmlNode);
			}
		}
	}
}
