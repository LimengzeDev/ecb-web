using System;
using System.Collections.Generic;

namespace System.Xml
{
	// Token: 0x020000EF RID: 239
	internal sealed class DocumentXmlWriter : XmlRawWriter, IXmlNamespaceResolver
	{
		// Token: 0x06001079 RID: 4217 RVA: 0x00045F24 File Offset: 0x00044124
		public DocumentXmlWriter(DocumentXmlWriterType type, XmlNode start, XmlDocument document)
		{
			this.type = type;
			this.start = start;
			this.document = document;
			this.state = this.StartState();
			this.fragment = new List<XmlNode>();
			this.settings = new XmlWriterSettings();
			this.settings.ReadOnly = false;
			this.settings.CheckCharacters = false;
			this.settings.CloseOutput = false;
			this.settings.ConformanceLevel = ((this.state == DocumentXmlWriter.State.Prolog) ? ConformanceLevel.Document : ConformanceLevel.Fragment);
			this.settings.ReadOnly = true;
		}

		// Token: 0x17000321 RID: 801
		// (set) Token: 0x0600107A RID: 4218 RVA: 0x00045FB6 File Offset: 0x000441B6
		public XmlNamespaceManager NamespaceManager
		{
			set
			{
				this.namespaceManager = value;
			}
		}

		// Token: 0x17000322 RID: 802
		// (get) Token: 0x0600107B RID: 4219 RVA: 0x00045FBF File Offset: 0x000441BF
		public override XmlWriterSettings Settings
		{
			get
			{
				return this.settings;
			}
		}

		// Token: 0x0600107C RID: 4220 RVA: 0x00045FC7 File Offset: 0x000441C7
		internal void SetSettings(XmlWriterSettings value)
		{
			this.settings = value;
		}

		// Token: 0x17000323 RID: 803
		// (set) Token: 0x0600107D RID: 4221 RVA: 0x00045FD0 File Offset: 0x000441D0
		public DocumentXPathNavigator Navigator
		{
			set
			{
				this.navigator = value;
			}
		}

		// Token: 0x17000324 RID: 804
		// (set) Token: 0x0600107E RID: 4222 RVA: 0x00045FD9 File Offset: 0x000441D9
		public XmlNode EndNode
		{
			set
			{
				this.end = value;
			}
		}

		// Token: 0x0600107F RID: 4223 RVA: 0x00045FE4 File Offset: 0x000441E4
		internal override void WriteXmlDeclaration(XmlStandalone standalone)
		{
			this.VerifyState(DocumentXmlWriter.Method.WriteXmlDeclaration);
			if (standalone != XmlStandalone.Omit)
			{
				XmlNode node = this.document.CreateXmlDeclaration("1.0", string.Empty, (standalone == XmlStandalone.Yes) ? "yes" : "no");
				this.AddChild(node, this.write);
			}
		}

		// Token: 0x06001080 RID: 4224 RVA: 0x00046030 File Offset: 0x00044230
		internal override void WriteXmlDeclaration(string xmldecl)
		{
			this.VerifyState(DocumentXmlWriter.Method.WriteXmlDeclaration);
			string version;
			string encoding;
			string standalone;
			XmlLoader.ParseXmlDeclarationValue(xmldecl, out version, out encoding, out standalone);
			XmlNode node = this.document.CreateXmlDeclaration(version, encoding, standalone);
			this.AddChild(node, this.write);
		}

		// Token: 0x06001081 RID: 4225 RVA: 0x0004606C File Offset: 0x0004426C
		public override void WriteStartDocument()
		{
			this.VerifyState(DocumentXmlWriter.Method.WriteStartDocument);
		}

		// Token: 0x06001082 RID: 4226 RVA: 0x00046075 File Offset: 0x00044275
		public override void WriteStartDocument(bool standalone)
		{
			this.VerifyState(DocumentXmlWriter.Method.WriteStartDocument);
		}

		// Token: 0x06001083 RID: 4227 RVA: 0x0004607E File Offset: 0x0004427E
		public override void WriteEndDocument()
		{
			this.VerifyState(DocumentXmlWriter.Method.WriteEndDocument);
		}

		// Token: 0x06001084 RID: 4228 RVA: 0x00046088 File Offset: 0x00044288
		public override void WriteDocType(string name, string pubid, string sysid, string subset)
		{
			this.VerifyState(DocumentXmlWriter.Method.WriteDocType);
			XmlNode node = this.document.CreateDocumentType(name, pubid, sysid, subset);
			this.AddChild(node, this.write);
		}

		// Token: 0x06001085 RID: 4229 RVA: 0x000460BC File Offset: 0x000442BC
		public override void WriteStartElement(string prefix, string localName, string ns)
		{
			this.VerifyState(DocumentXmlWriter.Method.WriteStartElement);
			XmlNode node = this.document.CreateElement(prefix, localName, ns);
			this.AddChild(node, this.write);
			this.write = node;
		}

		// Token: 0x06001086 RID: 4230 RVA: 0x000460F3 File Offset: 0x000442F3
		public override void WriteEndElement()
		{
			this.VerifyState(DocumentXmlWriter.Method.WriteEndElement);
			if (this.write == null)
			{
				throw new InvalidOperationException();
			}
			this.write = this.write.ParentNode;
		}

		// Token: 0x06001087 RID: 4231 RVA: 0x0004611B File Offset: 0x0004431B
		internal override void WriteEndElement(string prefix, string localName, string ns)
		{
			this.WriteEndElement();
		}

		// Token: 0x06001088 RID: 4232 RVA: 0x00046124 File Offset: 0x00044324
		public override void WriteFullEndElement()
		{
			this.VerifyState(DocumentXmlWriter.Method.WriteFullEndElement);
			XmlElement xmlElement = this.write as XmlElement;
			if (xmlElement == null)
			{
				throw new InvalidOperationException();
			}
			xmlElement.IsEmpty = false;
			this.write = xmlElement.ParentNode;
		}

		// Token: 0x06001089 RID: 4233 RVA: 0x00046160 File Offset: 0x00044360
		internal override void WriteFullEndElement(string prefix, string localName, string ns)
		{
			this.WriteFullEndElement();
		}

		// Token: 0x0600108A RID: 4234 RVA: 0x00046168 File Offset: 0x00044368
		internal override void StartElementContent()
		{
		}

		// Token: 0x0600108B RID: 4235 RVA: 0x0004616C File Offset: 0x0004436C
		public override void WriteStartAttribute(string prefix, string localName, string ns)
		{
			this.VerifyState(DocumentXmlWriter.Method.WriteStartAttribute);
			XmlAttribute attr = this.document.CreateAttribute(prefix, localName, ns);
			this.AddAttribute(attr, this.write);
			this.write = attr;
		}

		// Token: 0x0600108C RID: 4236 RVA: 0x000461A4 File Offset: 0x000443A4
		public override void WriteEndAttribute()
		{
			this.VerifyState(DocumentXmlWriter.Method.WriteEndAttribute);
			XmlAttribute xmlAttribute = this.write as XmlAttribute;
			if (xmlAttribute == null)
			{
				throw new InvalidOperationException();
			}
			if (!xmlAttribute.HasChildNodes)
			{
				XmlNode node = this.document.CreateTextNode(string.Empty);
				this.AddChild(node, xmlAttribute);
			}
			this.write = xmlAttribute.OwnerElement;
		}

		// Token: 0x0600108D RID: 4237 RVA: 0x000461FA File Offset: 0x000443FA
		internal override void WriteNamespaceDeclaration(string prefix, string ns)
		{
			this.WriteStartNamespaceDeclaration(prefix);
			this.WriteString(ns);
			this.WriteEndNamespaceDeclaration();
		}

		// Token: 0x17000325 RID: 805
		// (get) Token: 0x0600108E RID: 4238 RVA: 0x00046210 File Offset: 0x00044410
		internal override bool SupportsNamespaceDeclarationInChunks
		{
			get
			{
				return true;
			}
		}

		// Token: 0x0600108F RID: 4239 RVA: 0x00046214 File Offset: 0x00044414
		internal override void WriteStartNamespaceDeclaration(string prefix)
		{
			this.VerifyState(DocumentXmlWriter.Method.WriteStartNamespaceDeclaration);
			XmlAttribute attr;
			if (prefix.Length == 0)
			{
				attr = this.document.CreateAttribute(prefix, this.document.strXmlns, this.document.strReservedXmlns);
			}
			else
			{
				attr = this.document.CreateAttribute(this.document.strXmlns, prefix, this.document.strReservedXmlns);
			}
			this.AddAttribute(attr, this.write);
			this.write = attr;
		}

		// Token: 0x06001090 RID: 4240 RVA: 0x00046290 File Offset: 0x00044490
		internal override void WriteEndNamespaceDeclaration()
		{
			this.VerifyState(DocumentXmlWriter.Method.WriteEndNamespaceDeclaration);
			XmlAttribute xmlAttribute = this.write as XmlAttribute;
			if (xmlAttribute == null)
			{
				throw new InvalidOperationException();
			}
			if (!xmlAttribute.HasChildNodes)
			{
				XmlNode node = this.document.CreateTextNode(string.Empty);
				this.AddChild(node, xmlAttribute);
			}
			this.write = xmlAttribute.OwnerElement;
		}

		// Token: 0x06001091 RID: 4241 RVA: 0x000462E8 File Offset: 0x000444E8
		public override void WriteCData(string text)
		{
			this.VerifyState(DocumentXmlWriter.Method.WriteCData);
			XmlConvert.VerifyCharData(text, ExceptionType.ArgumentException);
			XmlNode node = this.document.CreateCDataSection(text);
			this.AddChild(node, this.write);
		}

		// Token: 0x06001092 RID: 4242 RVA: 0x00046320 File Offset: 0x00044520
		public override void WriteComment(string text)
		{
			this.VerifyState(DocumentXmlWriter.Method.WriteComment);
			XmlConvert.VerifyCharData(text, ExceptionType.ArgumentException);
			XmlNode node = this.document.CreateComment(text);
			this.AddChild(node, this.write);
		}

		// Token: 0x06001093 RID: 4243 RVA: 0x00046358 File Offset: 0x00044558
		public override void WriteProcessingInstruction(string name, string text)
		{
			this.VerifyState(DocumentXmlWriter.Method.WriteProcessingInstruction);
			XmlConvert.VerifyCharData(text, ExceptionType.ArgumentException);
			XmlNode node = this.document.CreateProcessingInstruction(name, text);
			this.AddChild(node, this.write);
		}

		// Token: 0x06001094 RID: 4244 RVA: 0x00046390 File Offset: 0x00044590
		public override void WriteEntityRef(string name)
		{
			this.VerifyState(DocumentXmlWriter.Method.WriteEntityRef);
			XmlNode node = this.document.CreateEntityReference(name);
			this.AddChild(node, this.write);
		}

		// Token: 0x06001095 RID: 4245 RVA: 0x000463BF File Offset: 0x000445BF
		public override void WriteCharEntity(char ch)
		{
			this.WriteString(new string(ch, 1));
		}

		// Token: 0x06001096 RID: 4246 RVA: 0x000463D0 File Offset: 0x000445D0
		public override void WriteWhitespace(string text)
		{
			this.VerifyState(DocumentXmlWriter.Method.WriteWhitespace);
			XmlConvert.VerifyCharData(text, ExceptionType.ArgumentException);
			if (this.document.PreserveWhitespace)
			{
				XmlNode node = this.document.CreateWhitespace(text);
				this.AddChild(node, this.write);
			}
		}

		// Token: 0x06001097 RID: 4247 RVA: 0x00046414 File Offset: 0x00044614
		public override void WriteString(string text)
		{
			this.VerifyState(DocumentXmlWriter.Method.WriteString);
			XmlConvert.VerifyCharData(text, ExceptionType.ArgumentException);
			XmlNode node = this.document.CreateTextNode(text);
			this.AddChild(node, this.write);
		}

		// Token: 0x06001098 RID: 4248 RVA: 0x0004644A File Offset: 0x0004464A
		public override void WriteSurrogateCharEntity(char lowCh, char highCh)
		{
			this.WriteString(new string(new char[]
			{
				highCh,
				lowCh
			}));
		}

		// Token: 0x06001099 RID: 4249 RVA: 0x00046465 File Offset: 0x00044665
		public override void WriteChars(char[] buffer, int index, int count)
		{
			this.WriteString(new string(buffer, index, count));
		}

		// Token: 0x0600109A RID: 4250 RVA: 0x00046475 File Offset: 0x00044675
		public override void WriteRaw(char[] buffer, int index, int count)
		{
			this.WriteString(new string(buffer, index, count));
		}

		// Token: 0x0600109B RID: 4251 RVA: 0x00046485 File Offset: 0x00044685
		public override void WriteRaw(string data)
		{
			this.WriteString(data);
		}

		// Token: 0x0600109C RID: 4252 RVA: 0x0004648E File Offset: 0x0004468E
		public override void Close()
		{
		}

		// Token: 0x0600109D RID: 4253 RVA: 0x00046490 File Offset: 0x00044690
		internal override void Close(WriteState currentState)
		{
			if (currentState == WriteState.Error)
			{
				return;
			}
			try
			{
				switch (this.type)
				{
				case DocumentXmlWriterType.InsertSiblingAfter:
				{
					XmlNode parentNode = this.start.ParentNode;
					if (parentNode == null)
					{
						throw new InvalidOperationException(Res.GetString("Xpn_MissingParent"));
					}
					for (int i = this.fragment.Count - 1; i >= 0; i--)
					{
						parentNode.InsertAfter(this.fragment[i], this.start);
					}
					break;
				}
				case DocumentXmlWriterType.InsertSiblingBefore:
				{
					XmlNode parentNode = this.start.ParentNode;
					if (parentNode == null)
					{
						throw new InvalidOperationException(Res.GetString("Xpn_MissingParent"));
					}
					for (int j = 0; j < this.fragment.Count; j++)
					{
						parentNode.InsertBefore(this.fragment[j], this.start);
					}
					break;
				}
				case DocumentXmlWriterType.PrependChild:
					for (int k = this.fragment.Count - 1; k >= 0; k--)
					{
						this.start.PrependChild(this.fragment[k]);
					}
					break;
				case DocumentXmlWriterType.AppendChild:
					for (int l = 0; l < this.fragment.Count; l++)
					{
						this.start.AppendChild(this.fragment[l]);
					}
					break;
				case DocumentXmlWriterType.AppendAttribute:
					this.CloseWithAppendAttribute();
					break;
				case DocumentXmlWriterType.ReplaceToFollowingSibling:
					if (this.fragment.Count == 0)
					{
						throw new InvalidOperationException(Res.GetString("Xpn_NoContent"));
					}
					this.CloseWithReplaceToFollowingSibling();
					break;
				}
			}
			finally
			{
				this.fragment.Clear();
			}
		}

		// Token: 0x0600109E RID: 4254 RVA: 0x00046638 File Offset: 0x00044838
		private void CloseWithAppendAttribute()
		{
			XmlElement xmlElement = this.start as XmlElement;
			XmlAttributeCollection attributes = xmlElement.Attributes;
			for (int i = 0; i < this.fragment.Count; i++)
			{
				XmlAttribute xmlAttribute = this.fragment[i] as XmlAttribute;
				int num = attributes.FindNodeOffsetNS(xmlAttribute);
				if (num != -1 && ((XmlAttribute)attributes.nodes[num]).Specified)
				{
					throw new XmlException("Xml_DupAttributeName", (xmlAttribute.Prefix.Length == 0) ? xmlAttribute.LocalName : (xmlAttribute.Prefix + ":" + xmlAttribute.LocalName));
				}
			}
			for (int j = 0; j < this.fragment.Count; j++)
			{
				XmlAttribute node = this.fragment[j] as XmlAttribute;
				attributes.Append(node);
			}
		}

		// Token: 0x0600109F RID: 4255 RVA: 0x00046718 File Offset: 0x00044918
		private void CloseWithReplaceToFollowingSibling()
		{
			XmlNode parentNode = this.start.ParentNode;
			if (parentNode == null)
			{
				throw new InvalidOperationException(Res.GetString("Xpn_MissingParent"));
			}
			if (this.start != this.end)
			{
				if (!DocumentXPathNavigator.IsFollowingSibling(this.start, this.end))
				{
					throw new InvalidOperationException(Res.GetString("Xpn_BadPosition"));
				}
				if (this.start.IsReadOnly)
				{
					throw new InvalidOperationException(Res.GetString("Xdom_Node_Modify_ReadOnly"));
				}
				DocumentXPathNavigator.DeleteToFollowingSibling(this.start.NextSibling, this.end);
			}
			XmlNode xmlNode = this.fragment[0];
			parentNode.ReplaceChild(xmlNode, this.start);
			for (int i = this.fragment.Count - 1; i >= 1; i--)
			{
				parentNode.InsertAfter(this.fragment[i], xmlNode);
			}
			this.navigator.ResetPosition(xmlNode);
		}

		// Token: 0x060010A0 RID: 4256 RVA: 0x000467FB File Offset: 0x000449FB
		public override void Flush()
		{
		}

		// Token: 0x060010A1 RID: 4257 RVA: 0x000467FD File Offset: 0x000449FD
		IDictionary<string, string> IXmlNamespaceResolver.GetNamespacesInScope(XmlNamespaceScope scope)
		{
			return this.namespaceManager.GetNamespacesInScope(scope);
		}

		// Token: 0x060010A2 RID: 4258 RVA: 0x0004680B File Offset: 0x00044A0B
		string IXmlNamespaceResolver.LookupNamespace(string prefix)
		{
			return this.namespaceManager.LookupNamespace(prefix);
		}

		// Token: 0x060010A3 RID: 4259 RVA: 0x00046819 File Offset: 0x00044A19
		string IXmlNamespaceResolver.LookupPrefix(string namespaceName)
		{
			return this.namespaceManager.LookupPrefix(namespaceName);
		}

		// Token: 0x060010A4 RID: 4260 RVA: 0x00046828 File Offset: 0x00044A28
		private void AddAttribute(XmlAttribute attr, XmlNode parent)
		{
			if (parent == null)
			{
				this.fragment.Add(attr);
				return;
			}
			XmlElement xmlElement = parent as XmlElement;
			if (xmlElement == null)
			{
				throw new InvalidOperationException();
			}
			xmlElement.Attributes.Append(attr);
		}

		// Token: 0x060010A5 RID: 4261 RVA: 0x00046862 File Offset: 0x00044A62
		private void AddChild(XmlNode node, XmlNode parent)
		{
			if (parent == null)
			{
				this.fragment.Add(node);
				return;
			}
			parent.AppendChild(node);
		}

		// Token: 0x060010A6 RID: 4262 RVA: 0x0004687C File Offset: 0x00044A7C
		private DocumentXmlWriter.State StartState()
		{
			XmlNodeType xmlNodeType = XmlNodeType.None;
			switch (this.type)
			{
			case DocumentXmlWriterType.InsertSiblingAfter:
			case DocumentXmlWriterType.InsertSiblingBefore:
			{
				XmlNode parentNode = this.start.ParentNode;
				if (parentNode != null)
				{
					xmlNodeType = parentNode.NodeType;
				}
				if (xmlNodeType == XmlNodeType.Document)
				{
					return DocumentXmlWriter.State.Prolog;
				}
				if (xmlNodeType == XmlNodeType.DocumentFragment)
				{
					return DocumentXmlWriter.State.Fragment;
				}
				break;
			}
			case DocumentXmlWriterType.PrependChild:
			case DocumentXmlWriterType.AppendChild:
				xmlNodeType = this.start.NodeType;
				if (xmlNodeType == XmlNodeType.Document)
				{
					return DocumentXmlWriter.State.Prolog;
				}
				if (xmlNodeType == XmlNodeType.DocumentFragment)
				{
					return DocumentXmlWriter.State.Fragment;
				}
				break;
			case DocumentXmlWriterType.AppendAttribute:
				return DocumentXmlWriter.State.Attribute;
			}
			return DocumentXmlWriter.State.Content;
		}

		// Token: 0x060010A7 RID: 4263 RVA: 0x000468F3 File Offset: 0x00044AF3
		private void VerifyState(DocumentXmlWriter.Method method)
		{
			this.state = DocumentXmlWriter.changeState[(int)(method * DocumentXmlWriter.Method.WriteEndElement + (int)this.state)];
			if (this.state == DocumentXmlWriter.State.Error)
			{
				throw new InvalidOperationException(Res.GetString("Xml_ClosedOrError"));
			}
		}

		// Token: 0x040004B3 RID: 1203
		private DocumentXmlWriterType type;

		// Token: 0x040004B4 RID: 1204
		private XmlNode start;

		// Token: 0x040004B5 RID: 1205
		private XmlDocument document;

		// Token: 0x040004B6 RID: 1206
		private XmlNamespaceManager namespaceManager;

		// Token: 0x040004B7 RID: 1207
		private DocumentXmlWriter.State state;

		// Token: 0x040004B8 RID: 1208
		private XmlNode write;

		// Token: 0x040004B9 RID: 1209
		private List<XmlNode> fragment;

		// Token: 0x040004BA RID: 1210
		private XmlWriterSettings settings;

		// Token: 0x040004BB RID: 1211
		private DocumentXPathNavigator navigator;

		// Token: 0x040004BC RID: 1212
		private XmlNode end;

		// Token: 0x040004BD RID: 1213
		private static DocumentXmlWriter.State[] changeState = new DocumentXmlWriter.State[]
		{
			DocumentXmlWriter.State.Error,
			DocumentXmlWriter.State.Error,
			DocumentXmlWriter.State.Prolog,
			DocumentXmlWriter.State.Content,
			DocumentXmlWriter.State.Error,
			DocumentXmlWriter.State.Error,
			DocumentXmlWriter.State.Error,
			DocumentXmlWriter.State.Error,
			DocumentXmlWriter.State.Error,
			DocumentXmlWriter.State.Error,
			DocumentXmlWriter.State.Error,
			DocumentXmlWriter.State.Error,
			DocumentXmlWriter.State.Error,
			DocumentXmlWriter.State.Error,
			DocumentXmlWriter.State.Error,
			DocumentXmlWriter.State.Error,
			DocumentXmlWriter.State.Error,
			DocumentXmlWriter.State.Prolog,
			DocumentXmlWriter.State.Error,
			DocumentXmlWriter.State.Error,
			DocumentXmlWriter.State.Error,
			DocumentXmlWriter.State.Error,
			DocumentXmlWriter.State.Content,
			DocumentXmlWriter.State.Content,
			DocumentXmlWriter.State.Content,
			DocumentXmlWriter.State.Error,
			DocumentXmlWriter.State.Error,
			DocumentXmlWriter.State.Error,
			DocumentXmlWriter.State.Error,
			DocumentXmlWriter.State.Content,
			DocumentXmlWriter.State.Error,
			DocumentXmlWriter.State.Error,
			DocumentXmlWriter.State.Error,
			DocumentXmlWriter.State.Error,
			DocumentXmlWriter.State.Content,
			DocumentXmlWriter.State.Error,
			DocumentXmlWriter.State.Content,
			DocumentXmlWriter.State.Error,
			DocumentXmlWriter.State.Error,
			DocumentXmlWriter.State.Content,
			DocumentXmlWriter.State.Error,
			DocumentXmlWriter.State.Error,
			DocumentXmlWriter.State.Error,
			DocumentXmlWriter.State.Error,
			DocumentXmlWriter.State.Content,
			DocumentXmlWriter.State.Error,
			DocumentXmlWriter.State.Content,
			DocumentXmlWriter.State.Error,
			DocumentXmlWriter.State.Error,
			DocumentXmlWriter.State.Content,
			DocumentXmlWriter.State.Error,
			DocumentXmlWriter.State.Error,
			DocumentXmlWriter.State.Error,
			DocumentXmlWriter.State.Error,
			DocumentXmlWriter.State.Content,
			DocumentXmlWriter.State.Error,
			DocumentXmlWriter.State.Error,
			DocumentXmlWriter.State.Error,
			DocumentXmlWriter.State.Content,
			DocumentXmlWriter.State.Content,
			DocumentXmlWriter.State.Error,
			DocumentXmlWriter.State.Error,
			DocumentXmlWriter.State.Prolog,
			DocumentXmlWriter.State.Content,
			DocumentXmlWriter.State.Content,
			DocumentXmlWriter.State.Error,
			DocumentXmlWriter.State.Error,
			DocumentXmlWriter.State.Prolog,
			DocumentXmlWriter.State.Content,
			DocumentXmlWriter.State.Content,
			DocumentXmlWriter.State.Error,
			DocumentXmlWriter.State.Error,
			DocumentXmlWriter.State.Error,
			DocumentXmlWriter.State.Content,
			DocumentXmlWriter.State.Content,
			DocumentXmlWriter.State.Error,
			DocumentXmlWriter.State.Error,
			DocumentXmlWriter.State.Prolog,
			DocumentXmlWriter.State.Content,
			DocumentXmlWriter.State.Content,
			DocumentXmlWriter.State.Error,
			DocumentXmlWriter.State.Error,
			DocumentXmlWriter.State.Error,
			DocumentXmlWriter.State.Content,
			DocumentXmlWriter.State.Content
		};

		// Token: 0x02000437 RID: 1079
		private enum State
		{
			// Token: 0x04001C39 RID: 7225
			Error,
			// Token: 0x04001C3A RID: 7226
			Attribute,
			// Token: 0x04001C3B RID: 7227
			Prolog,
			// Token: 0x04001C3C RID: 7228
			Fragment,
			// Token: 0x04001C3D RID: 7229
			Content,
			// Token: 0x04001C3E RID: 7230
			Last
		}

		// Token: 0x02000438 RID: 1080
		private enum Method
		{
			// Token: 0x04001C40 RID: 7232
			WriteXmlDeclaration,
			// Token: 0x04001C41 RID: 7233
			WriteStartDocument,
			// Token: 0x04001C42 RID: 7234
			WriteEndDocument,
			// Token: 0x04001C43 RID: 7235
			WriteDocType,
			// Token: 0x04001C44 RID: 7236
			WriteStartElement,
			// Token: 0x04001C45 RID: 7237
			WriteEndElement,
			// Token: 0x04001C46 RID: 7238
			WriteFullEndElement,
			// Token: 0x04001C47 RID: 7239
			WriteStartAttribute,
			// Token: 0x04001C48 RID: 7240
			WriteEndAttribute,
			// Token: 0x04001C49 RID: 7241
			WriteStartNamespaceDeclaration,
			// Token: 0x04001C4A RID: 7242
			WriteEndNamespaceDeclaration,
			// Token: 0x04001C4B RID: 7243
			WriteCData,
			// Token: 0x04001C4C RID: 7244
			WriteComment,
			// Token: 0x04001C4D RID: 7245
			WriteProcessingInstruction,
			// Token: 0x04001C4E RID: 7246
			WriteEntityRef,
			// Token: 0x04001C4F RID: 7247
			WriteWhitespace,
			// Token: 0x04001C50 RID: 7248
			WriteString
		}
	}
}
