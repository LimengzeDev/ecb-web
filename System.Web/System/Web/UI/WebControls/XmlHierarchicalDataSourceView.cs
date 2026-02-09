using System;
using System.Xml;

namespace System.Web.UI.WebControls
{
	// Token: 0x02000524 RID: 1316
	public class XmlHierarchicalDataSourceView : HierarchicalDataSourceView
	{
		// Token: 0x060042B6 RID: 17078 RVA: 0x000D9A12 File Offset: 0x000D7C12
		internal XmlHierarchicalDataSourceView(XmlDataSource owner, string viewPath)
		{
			this._owner = owner;
			this._viewPath = viewPath;
		}

		// Token: 0x060042B7 RID: 17079 RVA: 0x000D9A28 File Offset: 0x000D7C28
		public override IHierarchicalEnumerable Select()
		{
			XmlNode xmlDocument = this._owner.GetXmlDocument();
			XmlNodeList nodeList = null;
			if (!string.IsNullOrEmpty(this._viewPath))
			{
				XmlNode xmlNode = xmlDocument.SelectSingleNode(this._viewPath);
				if (xmlNode != null)
				{
					nodeList = xmlNode.ChildNodes;
				}
			}
			else if (this._owner.XPath.Length > 0)
			{
				nodeList = xmlDocument.SelectNodes(this._owner.XPath);
			}
			else
			{
				nodeList = xmlDocument.ChildNodes;
			}
			return new XmlHierarchicalEnumerable(nodeList);
		}

		// Token: 0x0400257E RID: 9598
		private XmlDataSource _owner;

		// Token: 0x0400257F RID: 9599
		private string _viewPath;
	}
}
