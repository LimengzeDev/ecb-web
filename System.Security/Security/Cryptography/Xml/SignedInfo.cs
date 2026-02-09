using System;
using System.Collections;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Xml;

namespace System.Security.Cryptography.Xml
{
	// Token: 0x02000051 RID: 81
	[HostProtection(SecurityAction.LinkDemand, MayLeakOnAbort = true)]
	public class SignedInfo : ICollection, IEnumerable
	{
		// Token: 0x17000088 RID: 136
		// (get) Token: 0x060002A2 RID: 674 RVA: 0x0000C09F File Offset: 0x0000A29F
		// (set) Token: 0x060002A3 RID: 675 RVA: 0x0000C0A7 File Offset: 0x0000A2A7
		internal SignedXml SignedXml
		{
			get
			{
				return this.m_signedXml;
			}
			set
			{
				this.m_signedXml = value;
			}
		}

		// Token: 0x060002A4 RID: 676 RVA: 0x0000C0B0 File Offset: 0x0000A2B0
		public SignedInfo()
		{
			this.m_references = new ArrayList();
		}

		// Token: 0x060002A5 RID: 677 RVA: 0x0000C0C3 File Offset: 0x0000A2C3
		public IEnumerator GetEnumerator()
		{
			throw new NotSupportedException();
		}

		// Token: 0x060002A6 RID: 678 RVA: 0x0000C0C3 File Offset: 0x0000A2C3
		public void CopyTo(Array array, int index)
		{
			throw new NotSupportedException();
		}

		// Token: 0x17000089 RID: 137
		// (get) Token: 0x060002A7 RID: 679 RVA: 0x0000C0C3 File Offset: 0x0000A2C3
		public int Count
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x1700008A RID: 138
		// (get) Token: 0x060002A8 RID: 680 RVA: 0x0000C0C3 File Offset: 0x0000A2C3
		public bool IsReadOnly
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x1700008B RID: 139
		// (get) Token: 0x060002A9 RID: 681 RVA: 0x0000C0C3 File Offset: 0x0000A2C3
		public bool IsSynchronized
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x1700008C RID: 140
		// (get) Token: 0x060002AA RID: 682 RVA: 0x0000C0C3 File Offset: 0x0000A2C3
		public object SyncRoot
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x1700008D RID: 141
		// (get) Token: 0x060002AB RID: 683 RVA: 0x0000C0CA File Offset: 0x0000A2CA
		// (set) Token: 0x060002AC RID: 684 RVA: 0x0000C0D2 File Offset: 0x0000A2D2
		public string Id
		{
			get
			{
				return this.m_id;
			}
			set
			{
				this.m_id = value;
				this.m_cachedXml = null;
			}
		}

		// Token: 0x1700008E RID: 142
		// (get) Token: 0x060002AD RID: 685 RVA: 0x0000C0E2 File Offset: 0x0000A2E2
		// (set) Token: 0x060002AE RID: 686 RVA: 0x0000C0F8 File Offset: 0x0000A2F8
		public string CanonicalizationMethod
		{
			get
			{
				if (this.m_canonicalizationMethod == null)
				{
					return "http://www.w3.org/TR/2001/REC-xml-c14n-20010315";
				}
				return this.m_canonicalizationMethod;
			}
			set
			{
				this.m_canonicalizationMethod = value;
				this.m_cachedXml = null;
			}
		}

		// Token: 0x1700008F RID: 143
		// (get) Token: 0x060002AF RID: 687 RVA: 0x0000C108 File Offset: 0x0000A308
		[ComVisible(false)]
		public Transform CanonicalizationMethodObject
		{
			get
			{
				if (this.m_canonicalizationMethodTransform == null)
				{
					this.m_canonicalizationMethodTransform = Utils.CreateFromName<Transform>(this.CanonicalizationMethod);
					if (this.m_canonicalizationMethodTransform == null)
					{
						throw new CryptographicException(string.Format(CultureInfo.CurrentCulture, SecurityResources.GetResourceString("Cryptography_Xml_CreateTransformFailed"), new object[]
						{
							this.CanonicalizationMethod
						}));
					}
					this.m_canonicalizationMethodTransform.SignedXml = this.SignedXml;
					this.m_canonicalizationMethodTransform.Reference = null;
				}
				return this.m_canonicalizationMethodTransform;
			}
		}

		// Token: 0x17000090 RID: 144
		// (get) Token: 0x060002B0 RID: 688 RVA: 0x0000C182 File Offset: 0x0000A382
		// (set) Token: 0x060002B1 RID: 689 RVA: 0x0000C18A File Offset: 0x0000A38A
		public string SignatureMethod
		{
			get
			{
				return this.m_signatureMethod;
			}
			set
			{
				this.m_signatureMethod = value;
				this.m_cachedXml = null;
			}
		}

		// Token: 0x17000091 RID: 145
		// (get) Token: 0x060002B2 RID: 690 RVA: 0x0000C19A File Offset: 0x0000A39A
		// (set) Token: 0x060002B3 RID: 691 RVA: 0x0000C1A2 File Offset: 0x0000A3A2
		public string SignatureLength
		{
			get
			{
				return this.m_signatureLength;
			}
			set
			{
				this.m_signatureLength = value;
				this.m_cachedXml = null;
			}
		}

		// Token: 0x17000092 RID: 146
		// (get) Token: 0x060002B4 RID: 692 RVA: 0x0000C1B2 File Offset: 0x0000A3B2
		public ArrayList References
		{
			get
			{
				return this.m_references;
			}
		}

		// Token: 0x17000093 RID: 147
		// (get) Token: 0x060002B5 RID: 693 RVA: 0x0000C1BC File Offset: 0x0000A3BC
		internal bool CacheValid
		{
			get
			{
				if (this.m_cachedXml == null)
				{
					return false;
				}
				foreach (object obj in this.References)
				{
					Reference reference = (Reference)obj;
					if (!reference.CacheValid)
					{
						return false;
					}
				}
				return true;
			}
		}

		// Token: 0x060002B6 RID: 694 RVA: 0x0000C228 File Offset: 0x0000A428
		public XmlElement GetXml()
		{
			if (this.CacheValid)
			{
				return this.m_cachedXml;
			}
			return this.GetXml(new XmlDocument
			{
				PreserveWhitespace = true
			});
		}

		// Token: 0x060002B7 RID: 695 RVA: 0x0000C258 File Offset: 0x0000A458
		internal XmlElement GetXml(XmlDocument document)
		{
			XmlElement xmlElement = document.CreateElement("SignedInfo", "http://www.w3.org/2000/09/xmldsig#");
			if (!string.IsNullOrEmpty(this.m_id))
			{
				xmlElement.SetAttribute("Id", this.m_id);
			}
			XmlElement xml = this.CanonicalizationMethodObject.GetXml(document, "CanonicalizationMethod");
			xmlElement.AppendChild(xml);
			if (string.IsNullOrEmpty(this.m_signatureMethod))
			{
				throw new CryptographicException(SecurityResources.GetResourceString("Cryptography_Xml_SignatureMethodRequired"));
			}
			XmlElement xmlElement2 = document.CreateElement("SignatureMethod", "http://www.w3.org/2000/09/xmldsig#");
			xmlElement2.SetAttribute("Algorithm", this.m_signatureMethod);
			if (this.m_signatureLength != null)
			{
				XmlElement xmlElement3 = document.CreateElement(null, "HMACOutputLength", "http://www.w3.org/2000/09/xmldsig#");
				XmlText newChild = document.CreateTextNode(this.m_signatureLength);
				xmlElement3.AppendChild(newChild);
				xmlElement2.AppendChild(xmlElement3);
			}
			xmlElement.AppendChild(xmlElement2);
			if (this.m_references.Count == 0)
			{
				throw new CryptographicException(SecurityResources.GetResourceString("Cryptography_Xml_ReferenceElementRequired"));
			}
			for (int i = 0; i < this.m_references.Count; i++)
			{
				Reference reference = (Reference)this.m_references[i];
				xmlElement.AppendChild(reference.GetXml(document));
			}
			return xmlElement;
		}

		// Token: 0x060002B8 RID: 696 RVA: 0x0000C38C File Offset: 0x0000A58C
		public void LoadXml(XmlElement value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			if (!value.LocalName.Equals("SignedInfo"))
			{
				throw new CryptographicException(SecurityResources.GetResourceString("Cryptography_Xml_InvalidElement"), "SignedInfo");
			}
			XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(value.OwnerDocument.NameTable);
			xmlNamespaceManager.AddNamespace("ds", "http://www.w3.org/2000/09/xmldsig#");
			int num = 0;
			this.m_id = Utils.GetAttribute(value, "Id", "http://www.w3.org/2000/09/xmldsig#");
			if (!Utils.VerifyAttributes(value, "Id"))
			{
				throw new CryptographicException(SecurityResources.GetResourceString("Cryptography_Xml_InvalidElement"), "SignedInfo");
			}
			XmlNodeList xmlNodeList = value.SelectNodes("ds:CanonicalizationMethod", xmlNamespaceManager);
			if (xmlNodeList == null || xmlNodeList.Count == 0 || (!Utils.GetAllowAdditionalSignatureNodes() && xmlNodeList.Count > 1))
			{
				throw new CryptographicException(SecurityResources.GetResourceString("Cryptography_Xml_InvalidElement"), "SignedInfo/CanonicalizationMethod");
			}
			XmlElement xmlElement = xmlNodeList.Item(0) as XmlElement;
			num += xmlNodeList.Count;
			this.m_canonicalizationMethod = Utils.GetAttribute(xmlElement, "Algorithm", "http://www.w3.org/2000/09/xmldsig#");
			if ((this.m_canonicalizationMethod == null && !Utils.GetSkipSignatureAttributeEnforcement()) || !Utils.VerifyAttributes(xmlElement, "Algorithm"))
			{
				throw new CryptographicException(SecurityResources.GetResourceString("Cryptography_Xml_InvalidElement"), "SignedInfo/CanonicalizationMethod");
			}
			this.m_canonicalizationMethodTransform = null;
			if (xmlElement.ChildNodes.Count > 0)
			{
				this.CanonicalizationMethodObject.LoadInnerXml(xmlElement.ChildNodes);
			}
			XmlNodeList xmlNodeList2 = value.SelectNodes("ds:SignatureMethod", xmlNamespaceManager);
			if (xmlNodeList2 == null || xmlNodeList2.Count == 0 || (!Utils.GetAllowAdditionalSignatureNodes() && xmlNodeList2.Count > 1))
			{
				throw new CryptographicException(SecurityResources.GetResourceString("Cryptography_Xml_InvalidElement"), "SignedInfo/SignatureMethod");
			}
			XmlElement xmlElement2 = xmlNodeList2.Item(0) as XmlElement;
			num += xmlNodeList2.Count;
			this.m_signatureMethod = Utils.GetAttribute(xmlElement2, "Algorithm", "http://www.w3.org/2000/09/xmldsig#");
			if ((this.m_signatureMethod == null && !Utils.GetSkipSignatureAttributeEnforcement()) || !Utils.VerifyAttributes(xmlElement2, "Algorithm"))
			{
				throw new CryptographicException(SecurityResources.GetResourceString("Cryptography_Xml_InvalidElement"), "SignedInfo/SignatureMethod");
			}
			XmlElement xmlElement3 = xmlElement2.SelectSingleNode("ds:HMACOutputLength", xmlNamespaceManager) as XmlElement;
			if (xmlElement3 != null)
			{
				this.m_signatureLength = xmlElement3.InnerXml;
			}
			this.m_references.Clear();
			XmlNodeList xmlNodeList3 = value.SelectNodes("ds:Reference", xmlNamespaceManager);
			if (xmlNodeList3 != null)
			{
				if ((long)xmlNodeList3.Count > Utils.GetMaxReferencesPerSignedInfo())
				{
					throw new CryptographicException(SecurityResources.GetResourceString("Cryptography_Xml_InvalidElement"), "SignedInfo/Reference");
				}
				foreach (object obj in xmlNodeList3)
				{
					XmlNode xmlNode = (XmlNode)obj;
					XmlElement value2 = xmlNode as XmlElement;
					Reference reference = new Reference();
					this.AddReference(reference);
					reference.LoadXml(value2);
				}
				num += xmlNodeList3.Count;
			}
			if (!Utils.GetAllowAdditionalSignatureNodes() && value.SelectNodes("*").Count != num)
			{
				throw new CryptographicException(SecurityResources.GetResourceString("Cryptography_Xml_InvalidElement"), "SignedInfo");
			}
			this.m_cachedXml = value;
		}

		// Token: 0x060002B9 RID: 697 RVA: 0x0000C6A8 File Offset: 0x0000A8A8
		public void AddReference(Reference reference)
		{
			if (reference == null)
			{
				throw new ArgumentNullException("reference");
			}
			reference.SignedXml = this.SignedXml;
			this.m_references.Add(reference);
		}

		// Token: 0x0400040E RID: 1038
		private string m_id;

		// Token: 0x0400040F RID: 1039
		private string m_canonicalizationMethod;

		// Token: 0x04000410 RID: 1040
		private string m_signatureMethod;

		// Token: 0x04000411 RID: 1041
		private string m_signatureLength;

		// Token: 0x04000412 RID: 1042
		private ArrayList m_references;

		// Token: 0x04000413 RID: 1043
		private XmlElement m_cachedXml;

		// Token: 0x04000414 RID: 1044
		private SignedXml m_signedXml;

		// Token: 0x04000415 RID: 1045
		private Transform m_canonicalizationMethodTransform;
	}
}
