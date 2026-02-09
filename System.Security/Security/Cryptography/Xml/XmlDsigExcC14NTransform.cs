using System;
using System.IO;
using System.Security.Permissions;
using System.Xml;

namespace System.Security.Cryptography.Xml
{
	// Token: 0x02000059 RID: 89
	[HostProtection(SecurityAction.LinkDemand, MayLeakOnAbort = true)]
	public class XmlDsigExcC14NTransform : Transform
	{
		// Token: 0x06000349 RID: 841 RVA: 0x0000FA5C File Offset: 0x0000DC5C
		public XmlDsigExcC14NTransform() : this(false, null)
		{
		}

		// Token: 0x0600034A RID: 842 RVA: 0x0000FA66 File Offset: 0x0000DC66
		public XmlDsigExcC14NTransform(bool includeComments) : this(includeComments, null)
		{
		}

		// Token: 0x0600034B RID: 843 RVA: 0x0000FA70 File Offset: 0x0000DC70
		public XmlDsigExcC14NTransform(string inclusiveNamespacesPrefixList) : this(false, inclusiveNamespacesPrefixList)
		{
		}

		// Token: 0x0600034C RID: 844 RVA: 0x0000FA7C File Offset: 0x0000DC7C
		public XmlDsigExcC14NTransform(bool includeComments, string inclusiveNamespacesPrefixList)
		{
			this._includeComments = includeComments;
			this._inclusiveNamespacesPrefixList = inclusiveNamespacesPrefixList;
			base.Algorithm = (includeComments ? "http://www.w3.org/2001/10/xml-exc-c14n#WithComments" : "http://www.w3.org/2001/10/xml-exc-c14n#");
		}

		// Token: 0x170000B3 RID: 179
		// (get) Token: 0x0600034D RID: 845 RVA: 0x0000FAFE File Offset: 0x0000DCFE
		// (set) Token: 0x0600034E RID: 846 RVA: 0x0000FB06 File Offset: 0x0000DD06
		public string InclusiveNamespacesPrefixList
		{
			get
			{
				return this._inclusiveNamespacesPrefixList;
			}
			set
			{
				this._inclusiveNamespacesPrefixList = value;
			}
		}

		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x0600034F RID: 847 RVA: 0x0000FB0F File Offset: 0x0000DD0F
		public override Type[] InputTypes
		{
			get
			{
				return this._inputTypes;
			}
		}

		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x06000350 RID: 848 RVA: 0x0000FB17 File Offset: 0x0000DD17
		public override Type[] OutputTypes
		{
			get
			{
				return this._outputTypes;
			}
		}

		// Token: 0x06000351 RID: 849 RVA: 0x0000FB20 File Offset: 0x0000DD20
		public override void LoadInnerXml(XmlNodeList nodeList)
		{
			if (nodeList != null)
			{
				foreach (object obj in nodeList)
				{
					XmlNode xmlNode = (XmlNode)obj;
					XmlElement xmlElement = xmlNode as XmlElement;
					if (xmlElement != null)
					{
						if (xmlElement.LocalName.Equals("InclusiveNamespaces") && xmlElement.NamespaceURI.Equals("http://www.w3.org/2001/10/xml-exc-c14n#") && Utils.HasAttribute(xmlElement, "PrefixList", "http://www.w3.org/2000/09/xmldsig#"))
						{
							if (!Utils.VerifyAttributes(xmlElement, "PrefixList"))
							{
								throw new CryptographicException(SecurityResources.GetResourceString("Cryptography_Xml_UnknownTransform"));
							}
							this.InclusiveNamespacesPrefixList = Utils.GetAttribute(xmlElement, "PrefixList", "http://www.w3.org/2000/09/xmldsig#");
							break;
						}
						else if (!Utils.GetAllowAdditionalSignatureNodes())
						{
							throw new CryptographicException(SecurityResources.GetResourceString("Cryptography_Xml_UnknownTransform"));
						}
					}
				}
			}
		}

		// Token: 0x06000352 RID: 850 RVA: 0x0000FC08 File Offset: 0x0000DE08
		public override void LoadInput(object obj)
		{
			XmlResolver resolver = base.ResolverSet ? this.m_xmlResolver : new XmlSecureResolver(new XmlUrlResolver(), base.BaseURI);
			if (obj is Stream)
			{
				this._excCanonicalXml = new ExcCanonicalXml((Stream)obj, this._includeComments, this._inclusiveNamespacesPrefixList, resolver, base.BaseURI);
				return;
			}
			if (obj is XmlDocument)
			{
				this._excCanonicalXml = new ExcCanonicalXml((XmlDocument)obj, this._includeComments, this._inclusiveNamespacesPrefixList, resolver);
				return;
			}
			if (obj is XmlNodeList)
			{
				this._excCanonicalXml = new ExcCanonicalXml((XmlNodeList)obj, this._includeComments, this._inclusiveNamespacesPrefixList, resolver);
				return;
			}
			throw new ArgumentException(SecurityResources.GetResourceString("Cryptography_Xml_IncorrectObjectType"), "obj");
		}

		// Token: 0x06000353 RID: 851 RVA: 0x0000FCC8 File Offset: 0x0000DEC8
		protected override XmlNodeList GetInnerXml()
		{
			if (this.InclusiveNamespacesPrefixList == null)
			{
				return null;
			}
			XmlDocument xmlDocument = new XmlDocument();
			XmlElement xmlElement = xmlDocument.CreateElement("Transform", "http://www.w3.org/2000/09/xmldsig#");
			if (!string.IsNullOrEmpty(base.Algorithm))
			{
				xmlElement.SetAttribute("Algorithm", base.Algorithm);
			}
			XmlElement xmlElement2 = xmlDocument.CreateElement("InclusiveNamespaces", "http://www.w3.org/2001/10/xml-exc-c14n#");
			xmlElement2.SetAttribute("PrefixList", this.InclusiveNamespacesPrefixList);
			xmlElement.AppendChild(xmlElement2);
			return xmlElement.ChildNodes;
		}

		// Token: 0x06000354 RID: 852 RVA: 0x0000FD44 File Offset: 0x0000DF44
		public override object GetOutput()
		{
			return new MemoryStream(this._excCanonicalXml.GetBytes());
		}

		// Token: 0x06000355 RID: 853 RVA: 0x0000FD58 File Offset: 0x0000DF58
		public override object GetOutput(Type type)
		{
			if (type != typeof(Stream) && !type.IsSubclassOf(typeof(Stream)))
			{
				throw new ArgumentException(SecurityResources.GetResourceString("Cryptography_Xml_TransformIncorrectInputType"), "type");
			}
			return new MemoryStream(this._excCanonicalXml.GetBytes());
		}

		// Token: 0x06000356 RID: 854 RVA: 0x0000FDAE File Offset: 0x0000DFAE
		public override byte[] GetDigestedOutput(HashAlgorithm hash)
		{
			return this._excCanonicalXml.GetDigestedBytes(hash);
		}

		// Token: 0x0400045D RID: 1117
		private Type[] _inputTypes = new Type[]
		{
			typeof(Stream),
			typeof(XmlDocument),
			typeof(XmlNodeList)
		};

		// Token: 0x0400045E RID: 1118
		private Type[] _outputTypes = new Type[]
		{
			typeof(Stream)
		};

		// Token: 0x0400045F RID: 1119
		private bool _includeComments;

		// Token: 0x04000460 RID: 1120
		private string _inclusiveNamespacesPrefixList;

		// Token: 0x04000461 RID: 1121
		private ExcCanonicalXml _excCanonicalXml;
	}
}
