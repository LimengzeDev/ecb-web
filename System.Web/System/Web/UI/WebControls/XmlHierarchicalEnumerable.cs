using System;
using System.Collections;
using System.Xml;

namespace System.Web.UI.WebControls
{
	// Token: 0x02000525 RID: 1317
	internal sealed class XmlHierarchicalEnumerable : IHierarchicalEnumerable, IEnumerable
	{
		// Token: 0x060042B8 RID: 17080 RVA: 0x000D9A9D File Offset: 0x000D7C9D
		internal XmlHierarchicalEnumerable(XmlNodeList nodeList)
		{
			this._nodeList = nodeList;
		}

		// Token: 0x17001395 RID: 5013
		// (get) Token: 0x060042B9 RID: 17081 RVA: 0x000D9AAC File Offset: 0x000D7CAC
		// (set) Token: 0x060042BA RID: 17082 RVA: 0x000D9AB4 File Offset: 0x000D7CB4
		internal string Path
		{
			get
			{
				return this._path;
			}
			set
			{
				this._path = value;
			}
		}

		// Token: 0x060042BB RID: 17083 RVA: 0x000D9ABD File Offset: 0x000D7CBD
		IEnumerator IEnumerable.GetEnumerator()
		{
			foreach (object obj in this._nodeList)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.NodeType == XmlNodeType.Element)
				{
					yield return new XmlHierarchyData(this, xmlNode);
				}
			}
			IEnumerator enumerator = null;
			yield break;
			yield break;
		}

		// Token: 0x060042BC RID: 17084 RVA: 0x000D9ACC File Offset: 0x000D7CCC
		IHierarchyData IHierarchicalEnumerable.GetHierarchyData(object enumeratedItem)
		{
			return (IHierarchyData)enumeratedItem;
		}

		// Token: 0x04002580 RID: 9600
		private string _path;

		// Token: 0x04002581 RID: 9601
		private XmlNodeList _nodeList;
	}
}
