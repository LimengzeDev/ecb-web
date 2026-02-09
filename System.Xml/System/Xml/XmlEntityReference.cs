using System;

namespace System.Xml
{
	// Token: 0x0200010D RID: 269
	public class XmlEntityReference : XmlLinkedNode
	{
		// Token: 0x060012E3 RID: 4835 RVA: 0x0004E6DC File Offset: 0x0004C8DC
		protected internal XmlEntityReference(string name, XmlDocument doc) : base(doc)
		{
			if (!doc.IsLoading && name.Length > 0 && name[0] == '#')
			{
				throw new ArgumentException(Res.GetString("Xdom_InvalidCharacter_EntityReference"));
			}
			this.name = doc.NameTable.Add(name);
			doc.fEntRefNodesPresent = true;
		}

		// Token: 0x170003CE RID: 974
		// (get) Token: 0x060012E4 RID: 4836 RVA: 0x0004E735 File Offset: 0x0004C935
		public override string Name
		{
			get
			{
				return this.name;
			}
		}

		// Token: 0x170003CF RID: 975
		// (get) Token: 0x060012E5 RID: 4837 RVA: 0x0004E73D File Offset: 0x0004C93D
		public override string LocalName
		{
			get
			{
				return this.name;
			}
		}

		// Token: 0x170003D0 RID: 976
		// (get) Token: 0x060012E6 RID: 4838 RVA: 0x0004E745 File Offset: 0x0004C945
		// (set) Token: 0x060012E7 RID: 4839 RVA: 0x0004E748 File Offset: 0x0004C948
		public override string Value
		{
			get
			{
				return null;
			}
			set
			{
				throw new InvalidOperationException(Res.GetString("Xdom_EntRef_SetVal"));
			}
		}

		// Token: 0x170003D1 RID: 977
		// (get) Token: 0x060012E8 RID: 4840 RVA: 0x0004E759 File Offset: 0x0004C959
		public override XmlNodeType NodeType
		{
			get
			{
				return XmlNodeType.EntityReference;
			}
		}

		// Token: 0x060012E9 RID: 4841 RVA: 0x0004E75C File Offset: 0x0004C95C
		public override XmlNode CloneNode(bool deep)
		{
			return this.OwnerDocument.CreateEntityReference(this.name);
		}

		// Token: 0x170003D2 RID: 978
		// (get) Token: 0x060012EA RID: 4842 RVA: 0x0004E77C File Offset: 0x0004C97C
		public override bool IsReadOnly
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170003D3 RID: 979
		// (get) Token: 0x060012EB RID: 4843 RVA: 0x0004E77F File Offset: 0x0004C97F
		internal override bool IsContainer
		{
			get
			{
				return true;
			}
		}

		// Token: 0x060012EC RID: 4844 RVA: 0x0004E784 File Offset: 0x0004C984
		internal override void SetParent(XmlNode node)
		{
			base.SetParent(node);
			if (this.LastNode == null && node != null && node != this.OwnerDocument)
			{
				XmlLoader xmlLoader = new XmlLoader();
				xmlLoader.ExpandEntityReference(this);
			}
		}

		// Token: 0x060012ED RID: 4845 RVA: 0x0004E7B9 File Offset: 0x0004C9B9
		internal override void SetParentForLoad(XmlNode node)
		{
			this.SetParent(node);
		}

		// Token: 0x170003D4 RID: 980
		// (get) Token: 0x060012EE RID: 4846 RVA: 0x0004E7C2 File Offset: 0x0004C9C2
		// (set) Token: 0x060012EF RID: 4847 RVA: 0x0004E7CA File Offset: 0x0004C9CA
		internal override XmlLinkedNode LastNode
		{
			get
			{
				return this.lastChild;
			}
			set
			{
				this.lastChild = value;
			}
		}

		// Token: 0x060012F0 RID: 4848 RVA: 0x0004E7D4 File Offset: 0x0004C9D4
		internal override bool IsValidChildType(XmlNodeType type)
		{
			switch (type)
			{
			case XmlNodeType.Element:
			case XmlNodeType.Text:
			case XmlNodeType.CDATA:
			case XmlNodeType.EntityReference:
			case XmlNodeType.ProcessingInstruction:
			case XmlNodeType.Comment:
			case XmlNodeType.Whitespace:
			case XmlNodeType.SignificantWhitespace:
				return true;
			}
			return false;
		}

		// Token: 0x060012F1 RID: 4849 RVA: 0x0004E826 File Offset: 0x0004CA26
		public override void WriteTo(XmlWriter w)
		{
			w.WriteEntityRef(this.name);
		}

		// Token: 0x060012F2 RID: 4850 RVA: 0x0004E834 File Offset: 0x0004CA34
		public override void WriteContentTo(XmlWriter w)
		{
			foreach (object obj in this)
			{
				XmlNode xmlNode = (XmlNode)obj;
				xmlNode.WriteTo(w);
			}
		}

		// Token: 0x170003D5 RID: 981
		// (get) Token: 0x060012F3 RID: 4851 RVA: 0x0004E888 File Offset: 0x0004CA88
		public override string BaseURI
		{
			get
			{
				return this.OwnerDocument.BaseURI;
			}
		}

		// Token: 0x060012F4 RID: 4852 RVA: 0x0004E898 File Offset: 0x0004CA98
		private string ConstructBaseURI(string baseURI, string systemId)
		{
			if (baseURI == null)
			{
				return systemId;
			}
			int num = baseURI.LastIndexOf('/') + 1;
			string str = baseURI;
			if (num > 0 && num < baseURI.Length)
			{
				str = baseURI.Substring(0, num);
			}
			else if (num == 0)
			{
				str += "\\";
			}
			return str + systemId.Replace('\\', '/');
		}

		// Token: 0x170003D6 RID: 982
		// (get) Token: 0x060012F5 RID: 4853 RVA: 0x0004E8F0 File Offset: 0x0004CAF0
		internal string ChildBaseURI
		{
			get
			{
				XmlEntity entityNode = this.OwnerDocument.GetEntityNode(this.name);
				if (entityNode == null)
				{
					return string.Empty;
				}
				if (entityNode.SystemId != null && entityNode.SystemId.Length > 0)
				{
					return this.ConstructBaseURI(entityNode.BaseURI, entityNode.SystemId);
				}
				return entityNode.BaseURI;
			}
		}

		// Token: 0x04000543 RID: 1347
		private string name;

		// Token: 0x04000544 RID: 1348
		private XmlLinkedNode lastChild;
	}
}
