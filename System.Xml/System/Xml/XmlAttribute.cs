using System;
using System.Xml.Schema;
using System.Xml.XPath;

namespace System.Xml
{
	// Token: 0x020000FA RID: 250
	public class XmlAttribute : XmlNode
	{
		// Token: 0x0600112C RID: 4396 RVA: 0x00048FC8 File Offset: 0x000471C8
		internal XmlAttribute(XmlName name, XmlDocument doc) : base(doc)
		{
			this.parentNode = null;
			if (!doc.IsLoading)
			{
				XmlDocument.CheckName(name.Prefix);
				XmlDocument.CheckName(name.LocalName);
			}
			if (name.LocalName.Length == 0)
			{
				throw new ArgumentException(Res.GetString("Xdom_Attr_Name"));
			}
			this.name = name;
		}

		// Token: 0x1700033C RID: 828
		// (get) Token: 0x0600112D RID: 4397 RVA: 0x00049025 File Offset: 0x00047225
		internal int LocalNameHash
		{
			get
			{
				return this.name.HashCode;
			}
		}

		// Token: 0x0600112E RID: 4398 RVA: 0x00049032 File Offset: 0x00047232
		protected internal XmlAttribute(string prefix, string localName, string namespaceURI, XmlDocument doc) : this(doc.AddAttrXmlName(prefix, localName, namespaceURI, null), doc)
		{
		}

		// Token: 0x1700033D RID: 829
		// (get) Token: 0x0600112F RID: 4399 RVA: 0x00049047 File Offset: 0x00047247
		// (set) Token: 0x06001130 RID: 4400 RVA: 0x0004904F File Offset: 0x0004724F
		internal XmlName XmlName
		{
			get
			{
				return this.name;
			}
			set
			{
				this.name = value;
			}
		}

		// Token: 0x06001131 RID: 4401 RVA: 0x00049058 File Offset: 0x00047258
		public override XmlNode CloneNode(bool deep)
		{
			XmlDocument ownerDocument = this.OwnerDocument;
			XmlAttribute xmlAttribute = ownerDocument.CreateAttribute(this.Prefix, this.LocalName, this.NamespaceURI);
			xmlAttribute.CopyChildren(ownerDocument, this, true);
			return xmlAttribute;
		}

		// Token: 0x1700033E RID: 830
		// (get) Token: 0x06001132 RID: 4402 RVA: 0x0004908F File Offset: 0x0004728F
		public override XmlNode ParentNode
		{
			get
			{
				return null;
			}
		}

		// Token: 0x1700033F RID: 831
		// (get) Token: 0x06001133 RID: 4403 RVA: 0x00049092 File Offset: 0x00047292
		public override string Name
		{
			get
			{
				return this.name.Name;
			}
		}

		// Token: 0x17000340 RID: 832
		// (get) Token: 0x06001134 RID: 4404 RVA: 0x0004909F File Offset: 0x0004729F
		public override string LocalName
		{
			get
			{
				return this.name.LocalName;
			}
		}

		// Token: 0x17000341 RID: 833
		// (get) Token: 0x06001135 RID: 4405 RVA: 0x000490AC File Offset: 0x000472AC
		public override string NamespaceURI
		{
			get
			{
				return this.name.NamespaceURI;
			}
		}

		// Token: 0x17000342 RID: 834
		// (get) Token: 0x06001136 RID: 4406 RVA: 0x000490B9 File Offset: 0x000472B9
		// (set) Token: 0x06001137 RID: 4407 RVA: 0x000490C6 File Offset: 0x000472C6
		public override string Prefix
		{
			get
			{
				return this.name.Prefix;
			}
			set
			{
				this.name = this.name.OwnerDocument.AddAttrXmlName(value, this.LocalName, this.NamespaceURI, this.SchemaInfo);
			}
		}

		// Token: 0x17000343 RID: 835
		// (get) Token: 0x06001138 RID: 4408 RVA: 0x000490F1 File Offset: 0x000472F1
		public override XmlNodeType NodeType
		{
			get
			{
				return XmlNodeType.Attribute;
			}
		}

		// Token: 0x17000344 RID: 836
		// (get) Token: 0x06001139 RID: 4409 RVA: 0x000490F4 File Offset: 0x000472F4
		public override XmlDocument OwnerDocument
		{
			get
			{
				return this.name.OwnerDocument;
			}
		}

		// Token: 0x17000345 RID: 837
		// (get) Token: 0x0600113A RID: 4410 RVA: 0x00049101 File Offset: 0x00047301
		// (set) Token: 0x0600113B RID: 4411 RVA: 0x00049109 File Offset: 0x00047309
		public override string Value
		{
			get
			{
				return this.InnerText;
			}
			set
			{
				this.InnerText = value;
			}
		}

		// Token: 0x17000346 RID: 838
		// (get) Token: 0x0600113C RID: 4412 RVA: 0x00049112 File Offset: 0x00047312
		public override IXmlSchemaInfo SchemaInfo
		{
			get
			{
				return this.name;
			}
		}

		// Token: 0x17000347 RID: 839
		// (set) Token: 0x0600113D RID: 4413 RVA: 0x0004911C File Offset: 0x0004731C
		public override string InnerText
		{
			set
			{
				if (this.PrepareOwnerElementInElementIdAttrMap())
				{
					string innerText = base.InnerText;
					base.InnerText = value;
					this.ResetOwnerElementInElementIdAttrMap(innerText);
					return;
				}
				base.InnerText = value;
			}
		}

		// Token: 0x0600113E RID: 4414 RVA: 0x00049150 File Offset: 0x00047350
		internal bool PrepareOwnerElementInElementIdAttrMap()
		{
			XmlDocument ownerDocument = this.OwnerDocument;
			if (ownerDocument.DtdSchemaInfo != null)
			{
				XmlElement ownerElement = this.OwnerElement;
				if (ownerElement != null)
				{
					return ownerElement.Attributes.PrepareParentInElementIdAttrMap(this.Prefix, this.LocalName);
				}
			}
			return false;
		}

		// Token: 0x0600113F RID: 4415 RVA: 0x00049190 File Offset: 0x00047390
		internal void ResetOwnerElementInElementIdAttrMap(string oldInnerText)
		{
			XmlElement ownerElement = this.OwnerElement;
			if (ownerElement != null)
			{
				ownerElement.Attributes.ResetParentInElementIdAttrMap(oldInnerText, this.InnerText);
			}
		}

		// Token: 0x17000348 RID: 840
		// (get) Token: 0x06001140 RID: 4416 RVA: 0x000491B9 File Offset: 0x000473B9
		internal override bool IsContainer
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06001141 RID: 4417 RVA: 0x000491BC File Offset: 0x000473BC
		internal override XmlNode AppendChildForLoad(XmlNode newChild, XmlDocument doc)
		{
			XmlNodeChangedEventArgs insertEventArgsForLoad = doc.GetInsertEventArgsForLoad(newChild, this);
			if (insertEventArgsForLoad != null)
			{
				doc.BeforeEvent(insertEventArgsForLoad);
			}
			XmlLinkedNode xmlLinkedNode = (XmlLinkedNode)newChild;
			if (this.lastChild == null)
			{
				xmlLinkedNode.next = xmlLinkedNode;
				this.lastChild = xmlLinkedNode;
				xmlLinkedNode.SetParentForLoad(this);
			}
			else
			{
				XmlLinkedNode xmlLinkedNode2 = this.lastChild;
				xmlLinkedNode.next = xmlLinkedNode2.next;
				xmlLinkedNode2.next = xmlLinkedNode;
				this.lastChild = xmlLinkedNode;
				if (xmlLinkedNode2.IsText && xmlLinkedNode.IsText)
				{
					XmlNode.NestTextNodes(xmlLinkedNode2, xmlLinkedNode);
				}
				else
				{
					xmlLinkedNode.SetParentForLoad(this);
				}
			}
			if (insertEventArgsForLoad != null)
			{
				doc.AfterEvent(insertEventArgsForLoad);
			}
			return xmlLinkedNode;
		}

		// Token: 0x17000349 RID: 841
		// (get) Token: 0x06001142 RID: 4418 RVA: 0x0004924E File Offset: 0x0004744E
		// (set) Token: 0x06001143 RID: 4419 RVA: 0x00049256 File Offset: 0x00047456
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

		// Token: 0x06001144 RID: 4420 RVA: 0x0004925F File Offset: 0x0004745F
		internal override bool IsValidChildType(XmlNodeType type)
		{
			return type == XmlNodeType.Text || type == XmlNodeType.EntityReference;
		}

		// Token: 0x1700034A RID: 842
		// (get) Token: 0x06001145 RID: 4421 RVA: 0x0004926B File Offset: 0x0004746B
		public virtual bool Specified
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06001146 RID: 4422 RVA: 0x00049270 File Offset: 0x00047470
		public override XmlNode InsertBefore(XmlNode newChild, XmlNode refChild)
		{
			XmlNode result;
			if (this.PrepareOwnerElementInElementIdAttrMap())
			{
				string innerText = this.InnerText;
				result = base.InsertBefore(newChild, refChild);
				this.ResetOwnerElementInElementIdAttrMap(innerText);
			}
			else
			{
				result = base.InsertBefore(newChild, refChild);
			}
			return result;
		}

		// Token: 0x06001147 RID: 4423 RVA: 0x000492A8 File Offset: 0x000474A8
		public override XmlNode InsertAfter(XmlNode newChild, XmlNode refChild)
		{
			XmlNode result;
			if (this.PrepareOwnerElementInElementIdAttrMap())
			{
				string innerText = this.InnerText;
				result = base.InsertAfter(newChild, refChild);
				this.ResetOwnerElementInElementIdAttrMap(innerText);
			}
			else
			{
				result = base.InsertAfter(newChild, refChild);
			}
			return result;
		}

		// Token: 0x06001148 RID: 4424 RVA: 0x000492E0 File Offset: 0x000474E0
		public override XmlNode ReplaceChild(XmlNode newChild, XmlNode oldChild)
		{
			XmlNode result;
			if (this.PrepareOwnerElementInElementIdAttrMap())
			{
				string innerText = this.InnerText;
				result = base.ReplaceChild(newChild, oldChild);
				this.ResetOwnerElementInElementIdAttrMap(innerText);
			}
			else
			{
				result = base.ReplaceChild(newChild, oldChild);
			}
			return result;
		}

		// Token: 0x06001149 RID: 4425 RVA: 0x00049318 File Offset: 0x00047518
		public override XmlNode RemoveChild(XmlNode oldChild)
		{
			XmlNode result;
			if (this.PrepareOwnerElementInElementIdAttrMap())
			{
				string innerText = this.InnerText;
				result = base.RemoveChild(oldChild);
				this.ResetOwnerElementInElementIdAttrMap(innerText);
			}
			else
			{
				result = base.RemoveChild(oldChild);
			}
			return result;
		}

		// Token: 0x0600114A RID: 4426 RVA: 0x00049350 File Offset: 0x00047550
		public override XmlNode PrependChild(XmlNode newChild)
		{
			XmlNode result;
			if (this.PrepareOwnerElementInElementIdAttrMap())
			{
				string innerText = this.InnerText;
				result = base.PrependChild(newChild);
				this.ResetOwnerElementInElementIdAttrMap(innerText);
			}
			else
			{
				result = base.PrependChild(newChild);
			}
			return result;
		}

		// Token: 0x0600114B RID: 4427 RVA: 0x00049388 File Offset: 0x00047588
		public override XmlNode AppendChild(XmlNode newChild)
		{
			XmlNode result;
			if (this.PrepareOwnerElementInElementIdAttrMap())
			{
				string innerText = this.InnerText;
				result = base.AppendChild(newChild);
				this.ResetOwnerElementInElementIdAttrMap(innerText);
			}
			else
			{
				result = base.AppendChild(newChild);
			}
			return result;
		}

		// Token: 0x1700034B RID: 843
		// (get) Token: 0x0600114C RID: 4428 RVA: 0x000493BE File Offset: 0x000475BE
		public virtual XmlElement OwnerElement
		{
			get
			{
				return this.parentNode as XmlElement;
			}
		}

		// Token: 0x1700034C RID: 844
		// (set) Token: 0x0600114D RID: 4429 RVA: 0x000493CC File Offset: 0x000475CC
		public override string InnerXml
		{
			set
			{
				this.RemoveAll();
				XmlLoader xmlLoader = new XmlLoader();
				xmlLoader.LoadInnerXmlAttribute(this, value);
			}
		}

		// Token: 0x0600114E RID: 4430 RVA: 0x000493ED File Offset: 0x000475ED
		public override void WriteTo(XmlWriter w)
		{
			w.WriteStartAttribute(this.Prefix, this.LocalName, this.NamespaceURI);
			this.WriteContentTo(w);
			w.WriteEndAttribute();
		}

		// Token: 0x0600114F RID: 4431 RVA: 0x00049414 File Offset: 0x00047614
		public override void WriteContentTo(XmlWriter w)
		{
			for (XmlNode xmlNode = this.FirstChild; xmlNode != null; xmlNode = xmlNode.NextSibling)
			{
				xmlNode.WriteTo(w);
			}
		}

		// Token: 0x1700034D RID: 845
		// (get) Token: 0x06001150 RID: 4432 RVA: 0x0004943B File Offset: 0x0004763B
		public override string BaseURI
		{
			get
			{
				if (this.OwnerElement != null)
				{
					return this.OwnerElement.BaseURI;
				}
				return string.Empty;
			}
		}

		// Token: 0x06001151 RID: 4433 RVA: 0x00049456 File Offset: 0x00047656
		internal override void SetParent(XmlNode node)
		{
			this.parentNode = node;
		}

		// Token: 0x1700034E RID: 846
		// (get) Token: 0x06001152 RID: 4434 RVA: 0x0004945F File Offset: 0x0004765F
		internal override XmlSpace XmlSpace
		{
			get
			{
				if (this.OwnerElement != null)
				{
					return this.OwnerElement.XmlSpace;
				}
				return XmlSpace.None;
			}
		}

		// Token: 0x1700034F RID: 847
		// (get) Token: 0x06001153 RID: 4435 RVA: 0x00049476 File Offset: 0x00047676
		internal override string XmlLang
		{
			get
			{
				if (this.OwnerElement != null)
				{
					return this.OwnerElement.XmlLang;
				}
				return string.Empty;
			}
		}

		// Token: 0x17000350 RID: 848
		// (get) Token: 0x06001154 RID: 4436 RVA: 0x00049491 File Offset: 0x00047691
		internal override XPathNodeType XPNodeType
		{
			get
			{
				if (this.IsNamespace)
				{
					return XPathNodeType.Namespace;
				}
				return XPathNodeType.Attribute;
			}
		}

		// Token: 0x17000351 RID: 849
		// (get) Token: 0x06001155 RID: 4437 RVA: 0x0004949E File Offset: 0x0004769E
		internal override string XPLocalName
		{
			get
			{
				if (this.name.Prefix.Length == 0 && this.name.LocalName == "xmlns")
				{
					return string.Empty;
				}
				return this.name.LocalName;
			}
		}

		// Token: 0x17000352 RID: 850
		// (get) Token: 0x06001156 RID: 4438 RVA: 0x000494DA File Offset: 0x000476DA
		internal bool IsNamespace
		{
			get
			{
				return Ref.Equal(this.name.NamespaceURI, this.name.OwnerDocument.strReservedXmlns);
			}
		}

		// Token: 0x040004CF RID: 1231
		private XmlName name;

		// Token: 0x040004D0 RID: 1232
		private XmlLinkedNode lastChild;
	}
}
