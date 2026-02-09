using System;
using System.Collections.Generic;
using System.Xml;
using System.Xml.Linq;

namespace Newtonsoft.Json.Converters
{
	// Token: 0x0200005F RID: 95
	internal class XObjectWrapper : IXmlNode
	{
		// Token: 0x060003A7 RID: 935 RVA: 0x0000D2C4 File Offset: 0x0000B4C4
		public XObjectWrapper(XObject xmlObject)
		{
			this._xmlObject = xmlObject;
		}

		// Token: 0x170000B7 RID: 183
		// (get) Token: 0x060003A8 RID: 936 RVA: 0x0000D2D3 File Offset: 0x0000B4D3
		public object WrappedNode
		{
			get
			{
				return this._xmlObject;
			}
		}

		// Token: 0x170000B8 RID: 184
		// (get) Token: 0x060003A9 RID: 937 RVA: 0x0000D2DB File Offset: 0x0000B4DB
		public virtual XmlNodeType NodeType
		{
			get
			{
				return this._xmlObject.NodeType;
			}
		}

		// Token: 0x170000B9 RID: 185
		// (get) Token: 0x060003AA RID: 938 RVA: 0x0000D2E8 File Offset: 0x0000B4E8
		public virtual string LocalName
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170000BA RID: 186
		// (get) Token: 0x060003AB RID: 939 RVA: 0x0000D2EB File Offset: 0x0000B4EB
		public virtual IList<IXmlNode> ChildNodes
		{
			get
			{
				return new List<IXmlNode>();
			}
		}

		// Token: 0x170000BB RID: 187
		// (get) Token: 0x060003AC RID: 940 RVA: 0x0000D2F2 File Offset: 0x0000B4F2
		public virtual IList<IXmlNode> Attributes
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170000BC RID: 188
		// (get) Token: 0x060003AD RID: 941 RVA: 0x0000D2F5 File Offset: 0x0000B4F5
		public virtual IXmlNode ParentNode
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170000BD RID: 189
		// (get) Token: 0x060003AE RID: 942 RVA: 0x0000D2F8 File Offset: 0x0000B4F8
		// (set) Token: 0x060003AF RID: 943 RVA: 0x0000D2FB File Offset: 0x0000B4FB
		public virtual string Value
		{
			get
			{
				return null;
			}
			set
			{
				throw new InvalidOperationException();
			}
		}

		// Token: 0x060003B0 RID: 944 RVA: 0x0000D302 File Offset: 0x0000B502
		public virtual IXmlNode AppendChild(IXmlNode newChild)
		{
			throw new InvalidOperationException();
		}

		// Token: 0x170000BE RID: 190
		// (get) Token: 0x060003B1 RID: 945 RVA: 0x0000D309 File Offset: 0x0000B509
		public virtual string NamespaceUri
		{
			get
			{
				return null;
			}
		}

		// Token: 0x04000143 RID: 323
		private readonly XObject _xmlObject;
	}
}
