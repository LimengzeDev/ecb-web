using System;
using System.Xml.XPath;

namespace System.Xml
{
	// Token: 0x02000120 RID: 288
	public class XmlWhitespace : XmlCharacterData
	{
		// Token: 0x06001451 RID: 5201 RVA: 0x000542D3 File Offset: 0x000524D3
		protected internal XmlWhitespace(string strData, XmlDocument doc) : base(strData, doc)
		{
			if (!doc.IsLoading && !base.CheckOnData(strData))
			{
				throw new ArgumentException(Res.GetString("Xdom_WS_Char"));
			}
		}

		// Token: 0x17000464 RID: 1124
		// (get) Token: 0x06001452 RID: 5202 RVA: 0x000542FE File Offset: 0x000524FE
		public override string Name
		{
			get
			{
				return this.OwnerDocument.strNonSignificantWhitespaceName;
			}
		}

		// Token: 0x17000465 RID: 1125
		// (get) Token: 0x06001453 RID: 5203 RVA: 0x0005430B File Offset: 0x0005250B
		public override string LocalName
		{
			get
			{
				return this.OwnerDocument.strNonSignificantWhitespaceName;
			}
		}

		// Token: 0x17000466 RID: 1126
		// (get) Token: 0x06001454 RID: 5204 RVA: 0x00054318 File Offset: 0x00052518
		public override XmlNodeType NodeType
		{
			get
			{
				return XmlNodeType.Whitespace;
			}
		}

		// Token: 0x17000467 RID: 1127
		// (get) Token: 0x06001455 RID: 5205 RVA: 0x0005431C File Offset: 0x0005251C
		public override XmlNode ParentNode
		{
			get
			{
				XmlNodeType nodeType = this.parentNode.NodeType;
				if (nodeType - XmlNodeType.Text > 1)
				{
					if (nodeType == XmlNodeType.Document)
					{
						return base.ParentNode;
					}
					if (nodeType - XmlNodeType.Whitespace > 1)
					{
						return this.parentNode;
					}
				}
				XmlNode parentNode = this.parentNode.parentNode;
				while (parentNode.IsText)
				{
					parentNode = parentNode.parentNode;
				}
				return parentNode;
			}
		}

		// Token: 0x17000468 RID: 1128
		// (get) Token: 0x06001456 RID: 5206 RVA: 0x00054375 File Offset: 0x00052575
		// (set) Token: 0x06001457 RID: 5207 RVA: 0x0005437D File Offset: 0x0005257D
		public override string Value
		{
			get
			{
				return this.Data;
			}
			set
			{
				if (base.CheckOnData(value))
				{
					this.Data = value;
					return;
				}
				throw new ArgumentException(Res.GetString("Xdom_WS_Char"));
			}
		}

		// Token: 0x06001458 RID: 5208 RVA: 0x0005439F File Offset: 0x0005259F
		public override XmlNode CloneNode(bool deep)
		{
			return this.OwnerDocument.CreateWhitespace(this.Data);
		}

		// Token: 0x06001459 RID: 5209 RVA: 0x000543B2 File Offset: 0x000525B2
		public override void WriteTo(XmlWriter w)
		{
			w.WriteWhitespace(this.Data);
		}

		// Token: 0x0600145A RID: 5210 RVA: 0x000543C0 File Offset: 0x000525C0
		public override void WriteContentTo(XmlWriter w)
		{
		}

		// Token: 0x17000469 RID: 1129
		// (get) Token: 0x0600145B RID: 5211 RVA: 0x000543C4 File Offset: 0x000525C4
		internal override XPathNodeType XPNodeType
		{
			get
			{
				XPathNodeType result = XPathNodeType.Whitespace;
				base.DecideXPNodeTypeForTextNodes(this, ref result);
				return result;
			}
		}

		// Token: 0x1700046A RID: 1130
		// (get) Token: 0x0600145C RID: 5212 RVA: 0x000543DE File Offset: 0x000525DE
		internal override bool IsText
		{
			get
			{
				return true;
			}
		}

		// Token: 0x1700046B RID: 1131
		// (get) Token: 0x0600145D RID: 5213 RVA: 0x000543E1 File Offset: 0x000525E1
		public override XmlNode PreviousText
		{
			get
			{
				if (this.parentNode.IsText)
				{
					return this.parentNode;
				}
				return null;
			}
		}
	}
}
