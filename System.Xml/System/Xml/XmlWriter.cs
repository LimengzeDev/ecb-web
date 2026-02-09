using System;
using System.Globalization;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Schema;
using System.Xml.XPath;

namespace System.Xml
{
	// Token: 0x020000E5 RID: 229
	[__DynamicallyInvokable]
	public abstract class XmlWriter : IDisposable
	{
		// Token: 0x170002CA RID: 714
		// (get) Token: 0x06000F08 RID: 3848 RVA: 0x000404CA File Offset: 0x0003E6CA
		[__DynamicallyInvokable]
		public virtual XmlWriterSettings Settings
		{
			[__DynamicallyInvokable]
			get
			{
				return null;
			}
		}

		// Token: 0x06000F09 RID: 3849
		[__DynamicallyInvokable]
		public abstract void WriteStartDocument();

		// Token: 0x06000F0A RID: 3850
		[__DynamicallyInvokable]
		public abstract void WriteStartDocument(bool standalone);

		// Token: 0x06000F0B RID: 3851
		[__DynamicallyInvokable]
		public abstract void WriteEndDocument();

		// Token: 0x06000F0C RID: 3852
		[__DynamicallyInvokable]
		public abstract void WriteDocType(string name, string pubid, string sysid, string subset);

		// Token: 0x06000F0D RID: 3853 RVA: 0x000404CD File Offset: 0x0003E6CD
		[__DynamicallyInvokable]
		public void WriteStartElement(string localName, string ns)
		{
			this.WriteStartElement(null, localName, ns);
		}

		// Token: 0x06000F0E RID: 3854
		[__DynamicallyInvokable]
		public abstract void WriteStartElement(string prefix, string localName, string ns);

		// Token: 0x06000F0F RID: 3855 RVA: 0x000404D8 File Offset: 0x0003E6D8
		[__DynamicallyInvokable]
		public void WriteStartElement(string localName)
		{
			this.WriteStartElement(null, localName, null);
		}

		// Token: 0x06000F10 RID: 3856
		[__DynamicallyInvokable]
		public abstract void WriteEndElement();

		// Token: 0x06000F11 RID: 3857
		[__DynamicallyInvokable]
		public abstract void WriteFullEndElement();

		// Token: 0x06000F12 RID: 3858 RVA: 0x000404E3 File Offset: 0x0003E6E3
		[__DynamicallyInvokable]
		public void WriteAttributeString(string localName, string ns, string value)
		{
			this.WriteStartAttribute(null, localName, ns);
			this.WriteString(value);
			this.WriteEndAttribute();
		}

		// Token: 0x06000F13 RID: 3859 RVA: 0x000404FB File Offset: 0x0003E6FB
		[__DynamicallyInvokable]
		public void WriteAttributeString(string localName, string value)
		{
			this.WriteStartAttribute(null, localName, null);
			this.WriteString(value);
			this.WriteEndAttribute();
		}

		// Token: 0x06000F14 RID: 3860 RVA: 0x00040513 File Offset: 0x0003E713
		[__DynamicallyInvokable]
		public void WriteAttributeString(string prefix, string localName, string ns, string value)
		{
			this.WriteStartAttribute(prefix, localName, ns);
			this.WriteString(value);
			this.WriteEndAttribute();
		}

		// Token: 0x06000F15 RID: 3861 RVA: 0x0004052C File Offset: 0x0003E72C
		[__DynamicallyInvokable]
		public void WriteStartAttribute(string localName, string ns)
		{
			this.WriteStartAttribute(null, localName, ns);
		}

		// Token: 0x06000F16 RID: 3862
		[__DynamicallyInvokable]
		public abstract void WriteStartAttribute(string prefix, string localName, string ns);

		// Token: 0x06000F17 RID: 3863 RVA: 0x00040537 File Offset: 0x0003E737
		[__DynamicallyInvokable]
		public void WriteStartAttribute(string localName)
		{
			this.WriteStartAttribute(null, localName, null);
		}

		// Token: 0x06000F18 RID: 3864
		[__DynamicallyInvokable]
		public abstract void WriteEndAttribute();

		// Token: 0x06000F19 RID: 3865
		[__DynamicallyInvokable]
		public abstract void WriteCData(string text);

		// Token: 0x06000F1A RID: 3866
		[__DynamicallyInvokable]
		public abstract void WriteComment(string text);

		// Token: 0x06000F1B RID: 3867
		[__DynamicallyInvokable]
		public abstract void WriteProcessingInstruction(string name, string text);

		// Token: 0x06000F1C RID: 3868
		[__DynamicallyInvokable]
		public abstract void WriteEntityRef(string name);

		// Token: 0x06000F1D RID: 3869
		[__DynamicallyInvokable]
		public abstract void WriteCharEntity(char ch);

		// Token: 0x06000F1E RID: 3870
		[__DynamicallyInvokable]
		public abstract void WriteWhitespace(string ws);

		// Token: 0x06000F1F RID: 3871
		[__DynamicallyInvokable]
		public abstract void WriteString(string text);

		// Token: 0x06000F20 RID: 3872
		[__DynamicallyInvokable]
		public abstract void WriteSurrogateCharEntity(char lowChar, char highChar);

		// Token: 0x06000F21 RID: 3873
		[__DynamicallyInvokable]
		public abstract void WriteChars(char[] buffer, int index, int count);

		// Token: 0x06000F22 RID: 3874
		[__DynamicallyInvokable]
		public abstract void WriteRaw(char[] buffer, int index, int count);

		// Token: 0x06000F23 RID: 3875
		[__DynamicallyInvokable]
		public abstract void WriteRaw(string data);

		// Token: 0x06000F24 RID: 3876
		[__DynamicallyInvokable]
		public abstract void WriteBase64(byte[] buffer, int index, int count);

		// Token: 0x06000F25 RID: 3877 RVA: 0x00040542 File Offset: 0x0003E742
		[__DynamicallyInvokable]
		public virtual void WriteBinHex(byte[] buffer, int index, int count)
		{
			BinHexEncoder.Encode(buffer, index, count, this);
		}

		// Token: 0x170002CB RID: 715
		// (get) Token: 0x06000F26 RID: 3878
		[__DynamicallyInvokable]
		public abstract WriteState WriteState { [__DynamicallyInvokable] get; }

		// Token: 0x06000F27 RID: 3879 RVA: 0x0004054D File Offset: 0x0003E74D
		public virtual void Close()
		{
		}

		// Token: 0x06000F28 RID: 3880
		[__DynamicallyInvokable]
		public abstract void Flush();

		// Token: 0x06000F29 RID: 3881
		[__DynamicallyInvokable]
		public abstract string LookupPrefix(string ns);

		// Token: 0x170002CC RID: 716
		// (get) Token: 0x06000F2A RID: 3882 RVA: 0x0004054F File Offset: 0x0003E74F
		[__DynamicallyInvokable]
		public virtual XmlSpace XmlSpace
		{
			[__DynamicallyInvokable]
			get
			{
				return XmlSpace.Default;
			}
		}

		// Token: 0x170002CD RID: 717
		// (get) Token: 0x06000F2B RID: 3883 RVA: 0x00040552 File Offset: 0x0003E752
		[__DynamicallyInvokable]
		public virtual string XmlLang
		{
			[__DynamicallyInvokable]
			get
			{
				return string.Empty;
			}
		}

		// Token: 0x06000F2C RID: 3884 RVA: 0x00040559 File Offset: 0x0003E759
		[__DynamicallyInvokable]
		public virtual void WriteNmToken(string name)
		{
			if (name == null || name.Length == 0)
			{
				throw new ArgumentException(Res.GetString("Xml_EmptyName"));
			}
			this.WriteString(XmlConvert.VerifyNMTOKEN(name, ExceptionType.ArgumentException));
		}

		// Token: 0x06000F2D RID: 3885 RVA: 0x00040583 File Offset: 0x0003E783
		[__DynamicallyInvokable]
		public virtual void WriteName(string name)
		{
			this.WriteString(XmlConvert.VerifyQName(name, ExceptionType.ArgumentException));
		}

		// Token: 0x06000F2E RID: 3886 RVA: 0x00040594 File Offset: 0x0003E794
		[__DynamicallyInvokable]
		public virtual void WriteQualifiedName(string localName, string ns)
		{
			if (ns != null && ns.Length > 0)
			{
				string text = this.LookupPrefix(ns);
				if (text == null)
				{
					throw new ArgumentException(Res.GetString("Xml_UndefNamespace", new object[]
					{
						ns
					}));
				}
				if (text.Length > 0)
				{
					this.WriteString(text);
					this.WriteString(":");
				}
			}
			this.WriteString(localName);
		}

		// Token: 0x06000F2F RID: 3887 RVA: 0x000405F4 File Offset: 0x0003E7F4
		[__DynamicallyInvokable]
		public virtual void WriteValue(object value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			this.WriteString(XmlUntypedConverter.Untyped.ToString(value, null));
		}

		// Token: 0x06000F30 RID: 3888 RVA: 0x00040616 File Offset: 0x0003E816
		[__DynamicallyInvokable]
		public virtual void WriteValue(string value)
		{
			if (value == null)
			{
				return;
			}
			this.WriteString(value);
		}

		// Token: 0x06000F31 RID: 3889 RVA: 0x00040623 File Offset: 0x0003E823
		[__DynamicallyInvokable]
		public virtual void WriteValue(bool value)
		{
			this.WriteString(XmlConvert.ToString(value));
		}

		// Token: 0x06000F32 RID: 3890 RVA: 0x00040631 File Offset: 0x0003E831
		public virtual void WriteValue(DateTime value)
		{
			this.WriteString(XmlConvert.ToString(value, XmlDateTimeSerializationMode.RoundtripKind));
		}

		// Token: 0x06000F33 RID: 3891 RVA: 0x00040640 File Offset: 0x0003E840
		[__DynamicallyInvokable]
		public virtual void WriteValue(DateTimeOffset value)
		{
			if (value.Offset != TimeSpan.Zero)
			{
				this.WriteValue(value.LocalDateTime);
				return;
			}
			this.WriteValue(value.UtcDateTime);
		}

		// Token: 0x06000F34 RID: 3892 RVA: 0x00040670 File Offset: 0x0003E870
		[__DynamicallyInvokable]
		public virtual void WriteValue(double value)
		{
			this.WriteString(XmlConvert.ToString(value));
		}

		// Token: 0x06000F35 RID: 3893 RVA: 0x0004067E File Offset: 0x0003E87E
		[__DynamicallyInvokable]
		public virtual void WriteValue(float value)
		{
			this.WriteString(XmlConvert.ToString(value));
		}

		// Token: 0x06000F36 RID: 3894 RVA: 0x0004068C File Offset: 0x0003E88C
		[__DynamicallyInvokable]
		public virtual void WriteValue(decimal value)
		{
			this.WriteString(XmlConvert.ToString(value));
		}

		// Token: 0x06000F37 RID: 3895 RVA: 0x0004069A File Offset: 0x0003E89A
		[__DynamicallyInvokable]
		public virtual void WriteValue(int value)
		{
			this.WriteString(XmlConvert.ToString(value));
		}

		// Token: 0x06000F38 RID: 3896 RVA: 0x000406A8 File Offset: 0x0003E8A8
		[__DynamicallyInvokable]
		public virtual void WriteValue(long value)
		{
			this.WriteString(XmlConvert.ToString(value));
		}

		// Token: 0x06000F39 RID: 3897 RVA: 0x000406B8 File Offset: 0x0003E8B8
		[__DynamicallyInvokable]
		public virtual void WriteAttributes(XmlReader reader, bool defattr)
		{
			if (reader == null)
			{
				throw new ArgumentNullException("reader");
			}
			if (reader.NodeType == XmlNodeType.Element || reader.NodeType == XmlNodeType.XmlDeclaration)
			{
				if (reader.MoveToFirstAttribute())
				{
					this.WriteAttributes(reader, defattr);
					reader.MoveToElement();
					return;
				}
			}
			else
			{
				if (reader.NodeType != XmlNodeType.Attribute)
				{
					throw new XmlException("Xml_InvalidPosition", string.Empty);
				}
				do
				{
					if (defattr || !reader.IsDefaultInternal)
					{
						this.WriteStartAttribute(reader.Prefix, reader.LocalName, reader.NamespaceURI);
						while (reader.ReadAttributeValue())
						{
							if (reader.NodeType == XmlNodeType.EntityReference)
							{
								this.WriteEntityRef(reader.Name);
							}
							else
							{
								this.WriteString(reader.Value);
							}
						}
						this.WriteEndAttribute();
					}
				}
				while (reader.MoveToNextAttribute());
			}
		}

		// Token: 0x06000F3A RID: 3898 RVA: 0x00040778 File Offset: 0x0003E978
		[__DynamicallyInvokable]
		public virtual void WriteNode(XmlReader reader, bool defattr)
		{
			if (reader == null)
			{
				throw new ArgumentNullException("reader");
			}
			bool canReadValueChunk = reader.CanReadValueChunk;
			int num = (reader.NodeType == XmlNodeType.None) ? -1 : reader.Depth;
			do
			{
				switch (reader.NodeType)
				{
				case XmlNodeType.Element:
					this.WriteStartElement(reader.Prefix, reader.LocalName, reader.NamespaceURI);
					this.WriteAttributes(reader, defattr);
					if (reader.IsEmptyElement)
					{
						this.WriteEndElement();
					}
					break;
				case XmlNodeType.Text:
					if (canReadValueChunk)
					{
						if (this.writeNodeBuffer == null)
						{
							this.writeNodeBuffer = new char[1024];
						}
						int count;
						while ((count = reader.ReadValueChunk(this.writeNodeBuffer, 0, 1024)) > 0)
						{
							this.WriteChars(this.writeNodeBuffer, 0, count);
						}
					}
					else
					{
						this.WriteString(reader.Value);
					}
					break;
				case XmlNodeType.CDATA:
					this.WriteCData(reader.Value);
					break;
				case XmlNodeType.EntityReference:
					this.WriteEntityRef(reader.Name);
					break;
				case XmlNodeType.ProcessingInstruction:
				case XmlNodeType.XmlDeclaration:
					this.WriteProcessingInstruction(reader.Name, reader.Value);
					break;
				case XmlNodeType.Comment:
					this.WriteComment(reader.Value);
					break;
				case XmlNodeType.DocumentType:
					this.WriteDocType(reader.Name, reader.GetAttribute("PUBLIC"), reader.GetAttribute("SYSTEM"), reader.Value);
					break;
				case XmlNodeType.Whitespace:
				case XmlNodeType.SignificantWhitespace:
					this.WriteWhitespace(reader.Value);
					break;
				case XmlNodeType.EndElement:
					this.WriteFullEndElement();
					break;
				}
			}
			while (reader.Read() && (num < reader.Depth || (num == reader.Depth && reader.NodeType == XmlNodeType.EndElement)));
		}

		// Token: 0x06000F3B RID: 3899 RVA: 0x00040938 File Offset: 0x0003EB38
		public virtual void WriteNode(XPathNavigator navigator, bool defattr)
		{
			if (navigator == null)
			{
				throw new ArgumentNullException("navigator");
			}
			int num = 0;
			navigator = navigator.Clone();
			for (;;)
			{
				IL_18:
				bool flag = false;
				switch (navigator.NodeType)
				{
				case XPathNodeType.Root:
					flag = true;
					break;
				case XPathNodeType.Element:
					this.WriteStartElement(navigator.Prefix, navigator.LocalName, navigator.NamespaceURI);
					if (navigator.MoveToFirstAttribute())
					{
						do
						{
							IXmlSchemaInfo schemaInfo = navigator.SchemaInfo;
							if (defattr || schemaInfo == null || !schemaInfo.IsDefault)
							{
								this.WriteStartAttribute(navigator.Prefix, navigator.LocalName, navigator.NamespaceURI);
								this.WriteString(navigator.Value);
								this.WriteEndAttribute();
							}
						}
						while (navigator.MoveToNextAttribute());
						navigator.MoveToParent();
					}
					if (navigator.MoveToFirstNamespace(XPathNamespaceScope.Local))
					{
						this.WriteLocalNamespaces(navigator);
						navigator.MoveToParent();
					}
					flag = true;
					break;
				case XPathNodeType.Text:
					this.WriteString(navigator.Value);
					break;
				case XPathNodeType.SignificantWhitespace:
				case XPathNodeType.Whitespace:
					this.WriteWhitespace(navigator.Value);
					break;
				case XPathNodeType.ProcessingInstruction:
					this.WriteProcessingInstruction(navigator.LocalName, navigator.Value);
					break;
				case XPathNodeType.Comment:
					this.WriteComment(navigator.Value);
					break;
				}
				if (flag)
				{
					if (navigator.MoveToFirstChild())
					{
						num++;
						continue;
					}
					if (navigator.NodeType == XPathNodeType.Element)
					{
						if (navigator.IsEmptyElement)
						{
							this.WriteEndElement();
						}
						else
						{
							this.WriteFullEndElement();
						}
					}
				}
				while (num != 0)
				{
					if (navigator.MoveToNext())
					{
						goto IL_18;
					}
					num--;
					navigator.MoveToParent();
					if (navigator.NodeType == XPathNodeType.Element)
					{
						this.WriteFullEndElement();
					}
				}
				break;
			}
		}

		// Token: 0x06000F3C RID: 3900 RVA: 0x00040ABB File Offset: 0x0003ECBB
		[__DynamicallyInvokable]
		public void WriteElementString(string localName, string value)
		{
			this.WriteElementString(localName, null, value);
		}

		// Token: 0x06000F3D RID: 3901 RVA: 0x00040AC6 File Offset: 0x0003ECC6
		[__DynamicallyInvokable]
		public void WriteElementString(string localName, string ns, string value)
		{
			this.WriteStartElement(localName, ns);
			if (value != null && value.Length != 0)
			{
				this.WriteString(value);
			}
			this.WriteEndElement();
		}

		// Token: 0x06000F3E RID: 3902 RVA: 0x00040AE8 File Offset: 0x0003ECE8
		[__DynamicallyInvokable]
		public void WriteElementString(string prefix, string localName, string ns, string value)
		{
			this.WriteStartElement(prefix, localName, ns);
			if (value != null && value.Length != 0)
			{
				this.WriteString(value);
			}
			this.WriteEndElement();
		}

		// Token: 0x06000F3F RID: 3903 RVA: 0x00040B0E File Offset: 0x0003ED0E
		[__DynamicallyInvokable]
		public void Dispose()
		{
			this.Dispose(true);
		}

		// Token: 0x06000F40 RID: 3904 RVA: 0x00040B17 File Offset: 0x0003ED17
		[__DynamicallyInvokable]
		protected virtual void Dispose(bool disposing)
		{
			if (disposing && this.WriteState != WriteState.Closed)
			{
				this.Close();
			}
		}

		// Token: 0x06000F41 RID: 3905 RVA: 0x00040B2C File Offset: 0x0003ED2C
		private void WriteLocalNamespaces(XPathNavigator nsNav)
		{
			string localName = nsNav.LocalName;
			string value = nsNav.Value;
			if (nsNav.MoveToNextNamespace(XPathNamespaceScope.Local))
			{
				this.WriteLocalNamespaces(nsNav);
			}
			if (localName.Length == 0)
			{
				this.WriteAttributeString(string.Empty, "xmlns", "http://www.w3.org/2000/xmlns/", value);
				return;
			}
			this.WriteAttributeString("xmlns", localName, "http://www.w3.org/2000/xmlns/", value);
		}

		// Token: 0x06000F42 RID: 3906 RVA: 0x00040B88 File Offset: 0x0003ED88
		public static XmlWriter Create(string outputFileName)
		{
			return XmlWriter.Create(outputFileName, null);
		}

		// Token: 0x06000F43 RID: 3907 RVA: 0x00040B91 File Offset: 0x0003ED91
		public static XmlWriter Create(string outputFileName, XmlWriterSettings settings)
		{
			if (settings == null)
			{
				settings = new XmlWriterSettings();
			}
			return settings.CreateWriter(outputFileName);
		}

		// Token: 0x06000F44 RID: 3908 RVA: 0x00040BA4 File Offset: 0x0003EDA4
		[__DynamicallyInvokable]
		public static XmlWriter Create(Stream output)
		{
			return XmlWriter.Create(output, null);
		}

		// Token: 0x06000F45 RID: 3909 RVA: 0x00040BAD File Offset: 0x0003EDAD
		[__DynamicallyInvokable]
		public static XmlWriter Create(Stream output, XmlWriterSettings settings)
		{
			if (settings == null)
			{
				settings = new XmlWriterSettings();
			}
			return settings.CreateWriter(output);
		}

		// Token: 0x06000F46 RID: 3910 RVA: 0x00040BC0 File Offset: 0x0003EDC0
		[__DynamicallyInvokable]
		public static XmlWriter Create(TextWriter output)
		{
			return XmlWriter.Create(output, null);
		}

		// Token: 0x06000F47 RID: 3911 RVA: 0x00040BC9 File Offset: 0x0003EDC9
		[__DynamicallyInvokable]
		public static XmlWriter Create(TextWriter output, XmlWriterSettings settings)
		{
			if (settings == null)
			{
				settings = new XmlWriterSettings();
			}
			return settings.CreateWriter(output);
		}

		// Token: 0x06000F48 RID: 3912 RVA: 0x00040BDC File Offset: 0x0003EDDC
		[__DynamicallyInvokable]
		public static XmlWriter Create(StringBuilder output)
		{
			return XmlWriter.Create(output, null);
		}

		// Token: 0x06000F49 RID: 3913 RVA: 0x00040BE5 File Offset: 0x0003EDE5
		[__DynamicallyInvokable]
		public static XmlWriter Create(StringBuilder output, XmlWriterSettings settings)
		{
			if (settings == null)
			{
				settings = new XmlWriterSettings();
			}
			if (output == null)
			{
				throw new ArgumentNullException("output");
			}
			return settings.CreateWriter(new StringWriter(output, CultureInfo.InvariantCulture));
		}

		// Token: 0x06000F4A RID: 3914 RVA: 0x00040C10 File Offset: 0x0003EE10
		[__DynamicallyInvokable]
		public static XmlWriter Create(XmlWriter output)
		{
			return XmlWriter.Create(output, null);
		}

		// Token: 0x06000F4B RID: 3915 RVA: 0x00040C19 File Offset: 0x0003EE19
		[__DynamicallyInvokable]
		public static XmlWriter Create(XmlWriter output, XmlWriterSettings settings)
		{
			if (settings == null)
			{
				settings = new XmlWriterSettings();
			}
			return settings.CreateWriter(output);
		}

		// Token: 0x06000F4C RID: 3916 RVA: 0x00040C2C File Offset: 0x0003EE2C
		[__DynamicallyInvokable]
		public virtual Task WriteStartDocumentAsync()
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000F4D RID: 3917 RVA: 0x00040C33 File Offset: 0x0003EE33
		[__DynamicallyInvokable]
		public virtual Task WriteStartDocumentAsync(bool standalone)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000F4E RID: 3918 RVA: 0x00040C3A File Offset: 0x0003EE3A
		[__DynamicallyInvokable]
		public virtual Task WriteEndDocumentAsync()
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000F4F RID: 3919 RVA: 0x00040C41 File Offset: 0x0003EE41
		[__DynamicallyInvokable]
		public virtual Task WriteDocTypeAsync(string name, string pubid, string sysid, string subset)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000F50 RID: 3920 RVA: 0x00040C48 File Offset: 0x0003EE48
		[__DynamicallyInvokable]
		public virtual Task WriteStartElementAsync(string prefix, string localName, string ns)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000F51 RID: 3921 RVA: 0x00040C4F File Offset: 0x0003EE4F
		[__DynamicallyInvokable]
		public virtual Task WriteEndElementAsync()
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000F52 RID: 3922 RVA: 0x00040C56 File Offset: 0x0003EE56
		[__DynamicallyInvokable]
		public virtual Task WriteFullEndElementAsync()
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000F53 RID: 3923 RVA: 0x00040C60 File Offset: 0x0003EE60
		[__DynamicallyInvokable]
		public Task WriteAttributeStringAsync(string prefix, string localName, string ns, string value)
		{
			Task task = this.WriteStartAttributeAsync(prefix, localName, ns);
			if (task.IsSuccess())
			{
				return this.WriteStringAsync(value).CallTaskFuncWhenFinish(new Func<Task>(this.WriteEndAttributeAsync));
			}
			return this.WriteAttributeStringAsyncHelper(task, value);
		}

		// Token: 0x06000F54 RID: 3924 RVA: 0x00040CA4 File Offset: 0x0003EEA4
		private async Task WriteAttributeStringAsyncHelper(Task task, string value)
		{
			await task.ConfigureAwait(false);
			await this.WriteStringAsync(value).ConfigureAwait(false);
			await this.WriteEndAttributeAsync().ConfigureAwait(false);
		}

		// Token: 0x06000F55 RID: 3925 RVA: 0x00040CF9 File Offset: 0x0003EEF9
		[__DynamicallyInvokable]
		protected internal virtual Task WriteStartAttributeAsync(string prefix, string localName, string ns)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000F56 RID: 3926 RVA: 0x00040D00 File Offset: 0x0003EF00
		[__DynamicallyInvokable]
		protected internal virtual Task WriteEndAttributeAsync()
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000F57 RID: 3927 RVA: 0x00040D07 File Offset: 0x0003EF07
		[__DynamicallyInvokable]
		public virtual Task WriteCDataAsync(string text)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000F58 RID: 3928 RVA: 0x00040D0E File Offset: 0x0003EF0E
		[__DynamicallyInvokable]
		public virtual Task WriteCommentAsync(string text)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000F59 RID: 3929 RVA: 0x00040D15 File Offset: 0x0003EF15
		[__DynamicallyInvokable]
		public virtual Task WriteProcessingInstructionAsync(string name, string text)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000F5A RID: 3930 RVA: 0x00040D1C File Offset: 0x0003EF1C
		[__DynamicallyInvokable]
		public virtual Task WriteEntityRefAsync(string name)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000F5B RID: 3931 RVA: 0x00040D23 File Offset: 0x0003EF23
		[__DynamicallyInvokable]
		public virtual Task WriteCharEntityAsync(char ch)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000F5C RID: 3932 RVA: 0x00040D2A File Offset: 0x0003EF2A
		[__DynamicallyInvokable]
		public virtual Task WriteWhitespaceAsync(string ws)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000F5D RID: 3933 RVA: 0x00040D31 File Offset: 0x0003EF31
		[__DynamicallyInvokable]
		public virtual Task WriteStringAsync(string text)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000F5E RID: 3934 RVA: 0x00040D38 File Offset: 0x0003EF38
		[__DynamicallyInvokable]
		public virtual Task WriteSurrogateCharEntityAsync(char lowChar, char highChar)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000F5F RID: 3935 RVA: 0x00040D3F File Offset: 0x0003EF3F
		[__DynamicallyInvokable]
		public virtual Task WriteCharsAsync(char[] buffer, int index, int count)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000F60 RID: 3936 RVA: 0x00040D46 File Offset: 0x0003EF46
		[__DynamicallyInvokable]
		public virtual Task WriteRawAsync(char[] buffer, int index, int count)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000F61 RID: 3937 RVA: 0x00040D4D File Offset: 0x0003EF4D
		[__DynamicallyInvokable]
		public virtual Task WriteRawAsync(string data)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000F62 RID: 3938 RVA: 0x00040D54 File Offset: 0x0003EF54
		[__DynamicallyInvokable]
		public virtual Task WriteBase64Async(byte[] buffer, int index, int count)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000F63 RID: 3939 RVA: 0x00040D5B File Offset: 0x0003EF5B
		[__DynamicallyInvokable]
		public virtual Task WriteBinHexAsync(byte[] buffer, int index, int count)
		{
			return BinHexEncoder.EncodeAsync(buffer, index, count, this);
		}

		// Token: 0x06000F64 RID: 3940 RVA: 0x00040D66 File Offset: 0x0003EF66
		[__DynamicallyInvokable]
		public virtual Task FlushAsync()
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000F65 RID: 3941 RVA: 0x00040D6D File Offset: 0x0003EF6D
		[__DynamicallyInvokable]
		public virtual Task WriteNmTokenAsync(string name)
		{
			if (name == null || name.Length == 0)
			{
				throw new ArgumentException(Res.GetString("Xml_EmptyName"));
			}
			return this.WriteStringAsync(XmlConvert.VerifyNMTOKEN(name, ExceptionType.ArgumentException));
		}

		// Token: 0x06000F66 RID: 3942 RVA: 0x00040D97 File Offset: 0x0003EF97
		[__DynamicallyInvokable]
		public virtual Task WriteNameAsync(string name)
		{
			return this.WriteStringAsync(XmlConvert.VerifyQName(name, ExceptionType.ArgumentException));
		}

		// Token: 0x06000F67 RID: 3943 RVA: 0x00040DA8 File Offset: 0x0003EFA8
		[__DynamicallyInvokable]
		public virtual async Task WriteQualifiedNameAsync(string localName, string ns)
		{
			if (ns != null && ns.Length > 0)
			{
				string text = this.LookupPrefix(ns);
				if (text == null)
				{
					throw new ArgumentException(Res.GetString("Xml_UndefNamespace", new object[]
					{
						ns
					}));
				}
				await this.WriteStringAsync(text).ConfigureAwait(false);
				await this.WriteStringAsync(":").ConfigureAwait(false);
			}
			await this.WriteStringAsync(localName).ConfigureAwait(false);
		}

		// Token: 0x06000F68 RID: 3944 RVA: 0x00040E00 File Offset: 0x0003F000
		[__DynamicallyInvokable]
		public virtual async Task WriteAttributesAsync(XmlReader reader, bool defattr)
		{
			if (reader == null)
			{
				throw new ArgumentNullException("reader");
			}
			if (reader.NodeType == XmlNodeType.Element || reader.NodeType == XmlNodeType.XmlDeclaration)
			{
				if (reader.MoveToFirstAttribute())
				{
					await this.WriteAttributesAsync(reader, defattr).ConfigureAwait(false);
					reader.MoveToElement();
				}
			}
			else
			{
				if (reader.NodeType != XmlNodeType.Attribute)
				{
					throw new XmlException("Xml_InvalidPosition", string.Empty);
				}
				do
				{
					if (defattr || !reader.IsDefaultInternal)
					{
						await this.WriteStartAttributeAsync(reader.Prefix, reader.LocalName, reader.NamespaceURI).ConfigureAwait(false);
						while (reader.ReadAttributeValue())
						{
							if (reader.NodeType == XmlNodeType.EntityReference)
							{
								await this.WriteEntityRefAsync(reader.Name).ConfigureAwait(false);
							}
							else
							{
								await this.WriteStringAsync(reader.Value).ConfigureAwait(false);
							}
						}
						await this.WriteEndAttributeAsync().ConfigureAwait(false);
					}
				}
				while (reader.MoveToNextAttribute());
			}
		}

		// Token: 0x06000F69 RID: 3945 RVA: 0x00040E55 File Offset: 0x0003F055
		[__DynamicallyInvokable]
		public virtual Task WriteNodeAsync(XmlReader reader, bool defattr)
		{
			if (reader == null)
			{
				throw new ArgumentNullException("reader");
			}
			if (reader.Settings != null && reader.Settings.Async)
			{
				return this.WriteNodeAsync_CallAsyncReader(reader, defattr);
			}
			return this.WriteNodeAsync_CallSyncReader(reader, defattr);
		}

		// Token: 0x06000F6A RID: 3946 RVA: 0x00040E8C File Offset: 0x0003F08C
		internal async Task WriteNodeAsync_CallSyncReader(XmlReader reader, bool defattr)
		{
			bool canReadChunk = reader.CanReadValueChunk;
			int d = (reader.NodeType == XmlNodeType.None) ? -1 : reader.Depth;
			do
			{
				switch (reader.NodeType)
				{
				case XmlNodeType.Element:
					await this.WriteStartElementAsync(reader.Prefix, reader.LocalName, reader.NamespaceURI).ConfigureAwait(false);
					await this.WriteAttributesAsync(reader, defattr).ConfigureAwait(false);
					if (reader.IsEmptyElement)
					{
						await this.WriteEndElementAsync().ConfigureAwait(false);
					}
					break;
				case XmlNodeType.Text:
					if (canReadChunk)
					{
						if (this.writeNodeBuffer == null)
						{
							this.writeNodeBuffer = new char[1024];
						}
						int read;
						while ((read = reader.ReadValueChunk(this.writeNodeBuffer, 0, 1024)) > 0)
						{
							await this.WriteCharsAsync(this.writeNodeBuffer, 0, read).ConfigureAwait(false);
						}
					}
					else
					{
						await this.WriteStringAsync(reader.Value).ConfigureAwait(false);
					}
					break;
				case XmlNodeType.CDATA:
					await this.WriteCDataAsync(reader.Value).ConfigureAwait(false);
					break;
				case XmlNodeType.EntityReference:
					await this.WriteEntityRefAsync(reader.Name).ConfigureAwait(false);
					break;
				case XmlNodeType.ProcessingInstruction:
				case XmlNodeType.XmlDeclaration:
					await this.WriteProcessingInstructionAsync(reader.Name, reader.Value).ConfigureAwait(false);
					break;
				case XmlNodeType.Comment:
					await this.WriteCommentAsync(reader.Value).ConfigureAwait(false);
					break;
				case XmlNodeType.DocumentType:
					await this.WriteDocTypeAsync(reader.Name, reader.GetAttribute("PUBLIC"), reader.GetAttribute("SYSTEM"), reader.Value).ConfigureAwait(false);
					break;
				case XmlNodeType.Whitespace:
				case XmlNodeType.SignificantWhitespace:
					await this.WriteWhitespaceAsync(reader.Value).ConfigureAwait(false);
					break;
				case XmlNodeType.EndElement:
					await this.WriteFullEndElementAsync().ConfigureAwait(false);
					break;
				}
			}
			while (reader.Read() && (d < reader.Depth || (d == reader.Depth && reader.NodeType == XmlNodeType.EndElement)));
		}

		// Token: 0x06000F6B RID: 3947 RVA: 0x00040EE4 File Offset: 0x0003F0E4
		internal async Task WriteNodeAsync_CallAsyncReader(XmlReader reader, bool defattr)
		{
			bool canReadChunk = reader.CanReadValueChunk;
			int d = (reader.NodeType == XmlNodeType.None) ? -1 : reader.Depth;
			do
			{
				switch (reader.NodeType)
				{
				case XmlNodeType.Element:
					await this.WriteStartElementAsync(reader.Prefix, reader.LocalName, reader.NamespaceURI).ConfigureAwait(false);
					await this.WriteAttributesAsync(reader, defattr).ConfigureAwait(false);
					if (reader.IsEmptyElement)
					{
						await this.WriteEndElementAsync().ConfigureAwait(false);
					}
					break;
				case XmlNodeType.Text:
					if (canReadChunk)
					{
						if (this.writeNodeBuffer == null)
						{
							this.writeNodeBuffer = new char[1024];
						}
						int read;
						while ((read = await reader.ReadValueChunkAsync(this.writeNodeBuffer, 0, 1024).ConfigureAwait(false)) > 0)
						{
							await this.WriteCharsAsync(this.writeNodeBuffer, 0, read).ConfigureAwait(false);
						}
					}
					else
					{
						await this.WriteStringAsync(await reader.GetValueAsync().ConfigureAwait(false)).ConfigureAwait(false);
					}
					break;
				case XmlNodeType.CDATA:
					await this.WriteCDataAsync(reader.Value).ConfigureAwait(false);
					break;
				case XmlNodeType.EntityReference:
					await this.WriteEntityRefAsync(reader.Name).ConfigureAwait(false);
					break;
				case XmlNodeType.ProcessingInstruction:
				case XmlNodeType.XmlDeclaration:
					await this.WriteProcessingInstructionAsync(reader.Name, reader.Value).ConfigureAwait(false);
					break;
				case XmlNodeType.Comment:
					await this.WriteCommentAsync(reader.Value).ConfigureAwait(false);
					break;
				case XmlNodeType.DocumentType:
					await this.WriteDocTypeAsync(reader.Name, reader.GetAttribute("PUBLIC"), reader.GetAttribute("SYSTEM"), reader.Value).ConfigureAwait(false);
					break;
				case XmlNodeType.Whitespace:
				case XmlNodeType.SignificantWhitespace:
					await this.WriteWhitespaceAsync(await reader.GetValueAsync().ConfigureAwait(false)).ConfigureAwait(false);
					break;
				case XmlNodeType.EndElement:
					await this.WriteFullEndElementAsync().ConfigureAwait(false);
					break;
				}
			}
			while (await reader.ReadAsync().ConfigureAwait(false) && (d < reader.Depth || (d == reader.Depth && reader.NodeType == XmlNodeType.EndElement)));
		}

		// Token: 0x06000F6C RID: 3948 RVA: 0x00040F3C File Offset: 0x0003F13C
		public virtual async Task WriteNodeAsync(XPathNavigator navigator, bool defattr)
		{
			if (navigator == null)
			{
				throw new ArgumentNullException("navigator");
			}
			int iLevel = 0;
			navigator = navigator.Clone();
			for (;;)
			{
				IL_6F:
				bool mayHaveChildren = false;
				switch (navigator.NodeType)
				{
				case XPathNodeType.Root:
					mayHaveChildren = true;
					break;
				case XPathNodeType.Element:
					await this.WriteStartElementAsync(navigator.Prefix, navigator.LocalName, navigator.NamespaceURI).ConfigureAwait(false);
					if (navigator.MoveToFirstAttribute())
					{
						do
						{
							IXmlSchemaInfo schemaInfo = navigator.SchemaInfo;
							if (defattr || schemaInfo == null || !schemaInfo.IsDefault)
							{
								await this.WriteStartAttributeAsync(navigator.Prefix, navigator.LocalName, navigator.NamespaceURI).ConfigureAwait(false);
								await this.WriteStringAsync(navigator.Value).ConfigureAwait(false);
								await this.WriteEndAttributeAsync().ConfigureAwait(false);
							}
						}
						while (navigator.MoveToNextAttribute());
						navigator.MoveToParent();
					}
					if (navigator.MoveToFirstNamespace(XPathNamespaceScope.Local))
					{
						await this.WriteLocalNamespacesAsync(navigator).ConfigureAwait(false);
						navigator.MoveToParent();
					}
					mayHaveChildren = true;
					break;
				case XPathNodeType.Text:
					await this.WriteStringAsync(navigator.Value).ConfigureAwait(false);
					break;
				case XPathNodeType.SignificantWhitespace:
				case XPathNodeType.Whitespace:
					await this.WriteWhitespaceAsync(navigator.Value).ConfigureAwait(false);
					break;
				case XPathNodeType.ProcessingInstruction:
					await this.WriteProcessingInstructionAsync(navigator.LocalName, navigator.Value).ConfigureAwait(false);
					break;
				case XPathNodeType.Comment:
					await this.WriteCommentAsync(navigator.Value).ConfigureAwait(false);
					break;
				}
				if (mayHaveChildren)
				{
					if (navigator.MoveToFirstChild())
					{
						iLevel++;
						continue;
					}
					if (navigator.NodeType == XPathNodeType.Element)
					{
						if (navigator.IsEmptyElement)
						{
							await this.WriteEndElementAsync().ConfigureAwait(false);
						}
						else
						{
							await this.WriteFullEndElementAsync().ConfigureAwait(false);
						}
					}
				}
				while (iLevel != 0)
				{
					if (navigator.MoveToNext())
					{
						goto IL_6F;
					}
					iLevel--;
					navigator.MoveToParent();
					if (navigator.NodeType == XPathNodeType.Element)
					{
						await this.WriteFullEndElementAsync().ConfigureAwait(false);
					}
				}
				break;
			}
		}

		// Token: 0x06000F6D RID: 3949 RVA: 0x00040F94 File Offset: 0x0003F194
		[__DynamicallyInvokable]
		public async Task WriteElementStringAsync(string prefix, string localName, string ns, string value)
		{
			await this.WriteStartElementAsync(prefix, localName, ns).ConfigureAwait(false);
			if (value != null && value.Length != 0)
			{
				await this.WriteStringAsync(value).ConfigureAwait(false);
			}
			await this.WriteEndElementAsync().ConfigureAwait(false);
		}

		// Token: 0x06000F6E RID: 3950 RVA: 0x00040FFC File Offset: 0x0003F1FC
		private async Task WriteLocalNamespacesAsync(XPathNavigator nsNav)
		{
			string prefix = nsNav.LocalName;
			string ns = nsNav.Value;
			if (nsNav.MoveToNextNamespace(XPathNamespaceScope.Local))
			{
				await this.WriteLocalNamespacesAsync(nsNav).ConfigureAwait(false);
			}
			if (prefix.Length == 0)
			{
				await this.WriteAttributeStringAsync(string.Empty, "xmlns", "http://www.w3.org/2000/xmlns/", ns).ConfigureAwait(false);
			}
			else
			{
				await this.WriteAttributeStringAsync("xmlns", prefix, "http://www.w3.org/2000/xmlns/", ns).ConfigureAwait(false);
			}
		}

		// Token: 0x06000F6F RID: 3951 RVA: 0x00041049 File Offset: 0x0003F249
		[__DynamicallyInvokable]
		protected XmlWriter()
		{
		}

		// Token: 0x04000449 RID: 1097
		private char[] writeNodeBuffer;

		// Token: 0x0400044A RID: 1098
		private const int WriteNodeBufferSize = 1024;
	}
}
