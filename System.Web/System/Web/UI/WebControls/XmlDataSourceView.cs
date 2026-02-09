using System;
using System.Collections;
using System.Xml;

namespace System.Web.UI.WebControls
{
	// Token: 0x02000523 RID: 1315
	public sealed class XmlDataSourceView : DataSourceView
	{
		// Token: 0x060042B3 RID: 17075 RVA: 0x000D99A7 File Offset: 0x000D7BA7
		public XmlDataSourceView(XmlDataSource owner, string name) : base(owner, name)
		{
			this._owner = owner;
		}

		// Token: 0x060042B4 RID: 17076 RVA: 0x000D99B8 File Offset: 0x000D7BB8
		protected internal override IEnumerable ExecuteSelect(DataSourceSelectArguments arguments)
		{
			arguments.RaiseUnsupportedCapabilitiesError(this);
			XmlNode xmlDocument = this._owner.GetXmlDocument();
			XmlNodeList nodes;
			if (this._owner.XPath.Length != 0)
			{
				nodes = xmlDocument.SelectNodes(this._owner.XPath);
			}
			else
			{
				nodes = xmlDocument.SelectNodes("/node()/node()");
			}
			return new XmlDataSourceView.XmlDataSourceNodeDescriptorEnumeration(nodes);
		}

		// Token: 0x060042B5 RID: 17077 RVA: 0x000B9198 File Offset: 0x000B7398
		public IEnumerable Select(DataSourceSelectArguments arguments)
		{
			return this.ExecuteSelect(arguments);
		}

		// Token: 0x0400257D RID: 9597
		private XmlDataSource _owner;

		// Token: 0x020009E1 RID: 2529
		private class XmlDataSourceNodeDescriptorEnumeration : ICollection, IEnumerable
		{
			// Token: 0x06006CED RID: 27885 RVA: 0x00185E3E File Offset: 0x0018403E
			public XmlDataSourceNodeDescriptorEnumeration(XmlNodeList nodes)
			{
				this._nodes = nodes;
			}

			// Token: 0x06006CEE RID: 27886 RVA: 0x00185E54 File Offset: 0x00184054
			IEnumerator IEnumerable.GetEnumerator()
			{
				foreach (object obj in this._nodes)
				{
					XmlNode xmlNode = (XmlNode)obj;
					if (xmlNode.NodeType == XmlNodeType.Element)
					{
						yield return new XmlDataSourceNodeDescriptor(xmlNode);
					}
				}
				IEnumerator enumerator = null;
				yield break;
				yield break;
			}

			// Token: 0x17001DF8 RID: 7672
			// (get) Token: 0x06006CEF RID: 27887 RVA: 0x00185E64 File Offset: 0x00184064
			int ICollection.Count
			{
				get
				{
					if (this._count == -1)
					{
						this._count = 0;
						foreach (object obj in this._nodes)
						{
							XmlNode xmlNode = (XmlNode)obj;
							if (xmlNode.NodeType == XmlNodeType.Element)
							{
								this._count++;
							}
						}
					}
					return this._count;
				}
			}

			// Token: 0x17001DF9 RID: 7673
			// (get) Token: 0x06006CF0 RID: 27888 RVA: 0x0000782E File Offset: 0x00005A2E
			bool ICollection.IsSynchronized
			{
				get
				{
					return false;
				}
			}

			// Token: 0x17001DFA RID: 7674
			// (get) Token: 0x06006CF1 RID: 27889 RVA: 0x00002AA3 File Offset: 0x00000CA3
			object ICollection.SyncRoot
			{
				get
				{
					return null;
				}
			}

			// Token: 0x06006CF2 RID: 27890 RVA: 0x00185EE4 File Offset: 0x001840E4
			void ICollection.CopyTo(Array array, int index)
			{
				foreach (object value in ((IEnumerable)this))
				{
					array.SetValue(value, index++);
				}
			}

			// Token: 0x040039F9 RID: 14841
			private XmlNodeList _nodes;

			// Token: 0x040039FA RID: 14842
			private int _count = -1;
		}
	}
}
