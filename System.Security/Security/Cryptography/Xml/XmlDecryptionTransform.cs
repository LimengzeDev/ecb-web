using System;
using System.Collections;
using System.IO;
using System.Security.Permissions;
using System.Xml;

namespace System.Security.Cryptography.Xml
{
	// Token: 0x02000060 RID: 96
	[HostProtection(SecurityAction.LinkDemand, MayLeakOnAbort = true)]
	public class XmlDecryptionTransform : Transform
	{
		// Token: 0x06000384 RID: 900 RVA: 0x00010F04 File Offset: 0x0000F104
		public XmlDecryptionTransform()
		{
			base.Algorithm = "http://www.w3.org/2002/07/decrypt#XML";
		}

		// Token: 0x170000BF RID: 191
		// (get) Token: 0x06000385 RID: 901 RVA: 0x00010F61 File Offset: 0x0000F161
		private ArrayList ExceptUris
		{
			get
			{
				if (this.m_arrayListUri == null)
				{
					this.m_arrayListUri = new ArrayList();
				}
				return this.m_arrayListUri;
			}
		}

		// Token: 0x06000386 RID: 902 RVA: 0x00010F7C File Offset: 0x0000F17C
		protected virtual bool IsTargetElement(XmlElement inputElement, string idValue)
		{
			return inputElement != null && (inputElement.GetAttribute("Id") == idValue || inputElement.GetAttribute("id") == idValue || inputElement.GetAttribute("ID") == idValue);
		}

		// Token: 0x170000C0 RID: 192
		// (get) Token: 0x06000387 RID: 903 RVA: 0x00010FCC File Offset: 0x0000F1CC
		// (set) Token: 0x06000388 RID: 904 RVA: 0x00011031 File Offset: 0x0000F231
		public EncryptedXml EncryptedXml
		{
			get
			{
				if (this.m_exml != null)
				{
					return this.m_exml;
				}
				Reference reference = base.Reference;
				SignedXml signedXml = (reference == null) ? base.SignedXml : reference.SignedXml;
				if (signedXml == null || signedXml.EncryptedXml == null)
				{
					this.m_exml = new EncryptedXml(this.m_containingDocument);
				}
				else
				{
					this.m_exml = signedXml.EncryptedXml;
				}
				return this.m_exml;
			}
			set
			{
				this.m_exml = value;
			}
		}

		// Token: 0x170000C1 RID: 193
		// (get) Token: 0x06000389 RID: 905 RVA: 0x0001103A File Offset: 0x0000F23A
		public override Type[] InputTypes
		{
			get
			{
				return this.m_inputTypes;
			}
		}

		// Token: 0x170000C2 RID: 194
		// (get) Token: 0x0600038A RID: 906 RVA: 0x00011042 File Offset: 0x0000F242
		public override Type[] OutputTypes
		{
			get
			{
				return this.m_outputTypes;
			}
		}

		// Token: 0x0600038B RID: 907 RVA: 0x0001104A File Offset: 0x0000F24A
		public void AddExceptUri(string uri)
		{
			if (uri == null)
			{
				throw new ArgumentNullException("uri");
			}
			this.ExceptUris.Add(uri);
		}

		// Token: 0x0600038C RID: 908 RVA: 0x00011068 File Offset: 0x0000F268
		public override void LoadInnerXml(XmlNodeList nodeList)
		{
			if (nodeList == null)
			{
				throw new CryptographicException(SecurityResources.GetResourceString("Cryptography_Xml_UnknownTransform"));
			}
			this.ExceptUris.Clear();
			foreach (object obj in nodeList)
			{
				XmlNode xmlNode = (XmlNode)obj;
				XmlElement xmlElement = xmlNode as XmlElement;
				if (xmlElement != null)
				{
					if (xmlElement.LocalName == "Except" && xmlElement.NamespaceURI == "http://www.w3.org/2002/07/decrypt#")
					{
						string attribute = Utils.GetAttribute(xmlElement, "URI", "http://www.w3.org/2002/07/decrypt#");
						if (attribute == null || attribute.Length == 0 || attribute[0] != '#')
						{
							throw new CryptographicException(SecurityResources.GetResourceString("Cryptography_Xml_UriRequired"));
						}
						if (!Utils.VerifyAttributes(xmlElement, "URI"))
						{
							throw new CryptographicException(SecurityResources.GetResourceString("Cryptography_Xml_UnknownTransform"));
						}
						string value = Utils.ExtractIdFromLocalUri(attribute);
						this.ExceptUris.Add(value);
					}
					else if (!Utils.GetAllowAdditionalSignatureNodes())
					{
						throw new CryptographicException(SecurityResources.GetResourceString("Cryptography_Xml_UnknownTransform"));
					}
				}
			}
		}

		// Token: 0x0600038D RID: 909 RVA: 0x00011190 File Offset: 0x0000F390
		protected override XmlNodeList GetInnerXml()
		{
			if (this.ExceptUris.Count == 0)
			{
				return null;
			}
			XmlDocument xmlDocument = new XmlDocument();
			XmlElement xmlElement = xmlDocument.CreateElement("Transform", "http://www.w3.org/2000/09/xmldsig#");
			if (!string.IsNullOrEmpty(base.Algorithm))
			{
				xmlElement.SetAttribute("Algorithm", base.Algorithm);
			}
			foreach (object obj in this.ExceptUris)
			{
				string value = (string)obj;
				XmlElement xmlElement2 = xmlDocument.CreateElement("Except", "http://www.w3.org/2002/07/decrypt#");
				xmlElement2.SetAttribute("URI", value);
				xmlElement.AppendChild(xmlElement2);
			}
			return xmlElement.ChildNodes;
		}

		// Token: 0x0600038E RID: 910 RVA: 0x00011258 File Offset: 0x0000F458
		public override void LoadInput(object obj)
		{
			if (obj is Stream)
			{
				this.LoadStreamInput((Stream)obj);
				return;
			}
			if (obj is XmlDocument)
			{
				this.LoadXmlDocumentInput((XmlDocument)obj);
			}
		}

		// Token: 0x0600038F RID: 911 RVA: 0x00011284 File Offset: 0x0000F484
		private void LoadStreamInput(Stream stream)
		{
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.PreserveWhitespace = true;
			XmlResolver xmlResolver = base.ResolverSet ? this.m_xmlResolver : new XmlSecureResolver(new XmlUrlResolver(), base.BaseURI);
			XmlReader reader = Utils.PreProcessStreamInput(stream, xmlResolver, base.BaseURI);
			xmlDocument.Load(reader);
			this.m_containingDocument = xmlDocument;
			this.m_nsm = new XmlNamespaceManager(this.m_containingDocument.NameTable);
			this.m_nsm.AddNamespace("enc", "http://www.w3.org/2001/04/xmlenc#");
			this.m_encryptedDataList = xmlDocument.SelectNodes("//enc:EncryptedData", this.m_nsm);
		}

		// Token: 0x06000390 RID: 912 RVA: 0x00011320 File Offset: 0x0000F520
		private void LoadXmlDocumentInput(XmlDocument document)
		{
			if (document == null)
			{
				throw new ArgumentNullException("document");
			}
			this.m_containingDocument = document;
			this.m_nsm = new XmlNamespaceManager(document.NameTable);
			this.m_nsm.AddNamespace("enc", "http://www.w3.org/2001/04/xmlenc#");
			this.m_encryptedDataList = document.SelectNodes("//enc:EncryptedData", this.m_nsm);
		}

		// Token: 0x06000391 RID: 913 RVA: 0x00011380 File Offset: 0x0000F580
		private void ReplaceEncryptedData(XmlElement encryptedDataElement, byte[] decrypted)
		{
			XmlNode parentNode = encryptedDataElement.ParentNode;
			if (parentNode.NodeType == XmlNodeType.Document)
			{
				parentNode.InnerXml = this.EncryptedXml.Encoding.GetString(decrypted);
				return;
			}
			this.EncryptedXml.ReplaceData(encryptedDataElement, decrypted);
		}

		// Token: 0x06000392 RID: 914 RVA: 0x000113C4 File Offset: 0x0000F5C4
		private bool ProcessEncryptedDataItem(XmlElement encryptedDataElement)
		{
			if (this.ExceptUris.Count > 0)
			{
				for (int i = 0; i < this.ExceptUris.Count; i++)
				{
					if (this.IsTargetElement(encryptedDataElement, (string)this.ExceptUris[i]))
					{
						return false;
					}
				}
			}
			EncryptedData encryptedData = new EncryptedData();
			encryptedData.LoadXml(encryptedDataElement);
			SymmetricAlgorithm decryptionKey = this.EncryptedXml.GetDecryptionKey(encryptedData, null);
			if (decryptionKey == null)
			{
				throw new CryptographicException(SecurityResources.GetResourceString("Cryptography_Xml_MissingDecryptionKey"));
			}
			byte[] decrypted = this.EncryptedXml.DecryptData(encryptedData, decryptionKey);
			this.ReplaceEncryptedData(encryptedDataElement, decrypted);
			return true;
		}

		// Token: 0x06000393 RID: 915 RVA: 0x00011458 File Offset: 0x0000F658
		private void ProcessElementRecursively(XmlNodeList encryptedDatas)
		{
			if (encryptedDatas == null || encryptedDatas.Count == 0)
			{
				return;
			}
			Queue queue = new Queue();
			foreach (object obj in encryptedDatas)
			{
				XmlNode obj2 = (XmlNode)obj;
				queue.Enqueue(obj2);
			}
			for (XmlNode xmlNode = queue.Dequeue() as XmlNode; xmlNode != null; xmlNode = (queue.Dequeue() as XmlNode))
			{
				XmlElement xmlElement = xmlNode as XmlElement;
				if (xmlElement != null && xmlElement.LocalName == "EncryptedData" && xmlElement.NamespaceURI == "http://www.w3.org/2001/04/xmlenc#")
				{
					XmlNode nextSibling = xmlElement.NextSibling;
					XmlNode parentNode = xmlElement.ParentNode;
					if (this.ProcessEncryptedDataItem(xmlElement))
					{
						XmlNode xmlNode2 = parentNode.FirstChild;
						while (xmlNode2 != null && xmlNode2.NextSibling != nextSibling)
						{
							xmlNode2 = xmlNode2.NextSibling;
						}
						if (xmlNode2 != null)
						{
							XmlNodeList xmlNodeList = xmlNode2.SelectNodes("//enc:EncryptedData", this.m_nsm);
							if (xmlNodeList.Count > 0)
							{
								foreach (object obj3 in xmlNodeList)
								{
									XmlNode obj4 = (XmlNode)obj3;
									queue.Enqueue(obj4);
								}
							}
						}
					}
				}
				if (queue.Count == 0)
				{
					break;
				}
			}
		}

		// Token: 0x06000394 RID: 916 RVA: 0x000115D8 File Offset: 0x0000F7D8
		public override object GetOutput()
		{
			if (this.m_encryptedDataList != null)
			{
				this.ProcessElementRecursively(this.m_encryptedDataList);
			}
			Utils.AddNamespaces(this.m_containingDocument.DocumentElement, base.PropagatedNamespaces);
			return this.m_containingDocument;
		}

		// Token: 0x06000395 RID: 917 RVA: 0x0001160A File Offset: 0x0000F80A
		public override object GetOutput(Type type)
		{
			if (type == typeof(XmlDocument))
			{
				return (XmlDocument)this.GetOutput();
			}
			throw new ArgumentException(SecurityResources.GetResourceString("Cryptography_Xml_TransformIncorrectInputType"), "type");
		}

		// Token: 0x0400047B RID: 1147
		private Type[] m_inputTypes = new Type[]
		{
			typeof(Stream),
			typeof(XmlDocument)
		};

		// Token: 0x0400047C RID: 1148
		private Type[] m_outputTypes = new Type[]
		{
			typeof(XmlDocument)
		};

		// Token: 0x0400047D RID: 1149
		private XmlNodeList m_encryptedDataList;

		// Token: 0x0400047E RID: 1150
		private ArrayList m_arrayListUri;

		// Token: 0x0400047F RID: 1151
		private EncryptedXml m_exml;

		// Token: 0x04000480 RID: 1152
		private XmlDocument m_containingDocument;

		// Token: 0x04000481 RID: 1153
		private XmlNamespaceManager m_nsm;

		// Token: 0x04000482 RID: 1154
		private const string XmlDecryptionTransformNamespaceUrl = "http://www.w3.org/2002/07/decrypt#";
	}
}
