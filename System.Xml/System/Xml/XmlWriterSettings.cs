using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Permissions;
using System.Text;
using System.Xml.Xsl.Runtime;

namespace System.Xml
{
	// Token: 0x020000E9 RID: 233
	[__DynamicallyInvokable]
	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	public sealed class XmlWriterSettings
	{
		// Token: 0x06000F70 RID: 3952 RVA: 0x00041051 File Offset: 0x0003F251
		[__DynamicallyInvokable]
		public XmlWriterSettings()
		{
			this.Initialize();
		}

		// Token: 0x170002CE RID: 718
		// (get) Token: 0x06000F71 RID: 3953 RVA: 0x0004106A File Offset: 0x0003F26A
		// (set) Token: 0x06000F72 RID: 3954 RVA: 0x00041072 File Offset: 0x0003F272
		[__DynamicallyInvokable]
		public bool Async
		{
			[__DynamicallyInvokable]
			get
			{
				return this.useAsync;
			}
			[__DynamicallyInvokable]
			set
			{
				this.CheckReadOnly("Async");
				this.useAsync = value;
			}
		}

		// Token: 0x170002CF RID: 719
		// (get) Token: 0x06000F73 RID: 3955 RVA: 0x00041086 File Offset: 0x0003F286
		// (set) Token: 0x06000F74 RID: 3956 RVA: 0x0004108E File Offset: 0x0003F28E
		[__DynamicallyInvokable]
		public Encoding Encoding
		{
			[__DynamicallyInvokable]
			get
			{
				return this.encoding;
			}
			[__DynamicallyInvokable]
			set
			{
				this.CheckReadOnly("Encoding");
				this.encoding = value;
			}
		}

		// Token: 0x170002D0 RID: 720
		// (get) Token: 0x06000F75 RID: 3957 RVA: 0x000410A2 File Offset: 0x0003F2A2
		// (set) Token: 0x06000F76 RID: 3958 RVA: 0x000410AA File Offset: 0x0003F2AA
		[__DynamicallyInvokable]
		public bool OmitXmlDeclaration
		{
			[__DynamicallyInvokable]
			get
			{
				return this.omitXmlDecl;
			}
			[__DynamicallyInvokable]
			set
			{
				this.CheckReadOnly("OmitXmlDeclaration");
				this.omitXmlDecl = value;
			}
		}

		// Token: 0x170002D1 RID: 721
		// (get) Token: 0x06000F77 RID: 3959 RVA: 0x000410BE File Offset: 0x0003F2BE
		// (set) Token: 0x06000F78 RID: 3960 RVA: 0x000410C6 File Offset: 0x0003F2C6
		[__DynamicallyInvokable]
		public NewLineHandling NewLineHandling
		{
			[__DynamicallyInvokable]
			get
			{
				return this.newLineHandling;
			}
			[__DynamicallyInvokable]
			set
			{
				this.CheckReadOnly("NewLineHandling");
				if (value > NewLineHandling.None)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.newLineHandling = value;
			}
		}

		// Token: 0x170002D2 RID: 722
		// (get) Token: 0x06000F79 RID: 3961 RVA: 0x000410E9 File Offset: 0x0003F2E9
		// (set) Token: 0x06000F7A RID: 3962 RVA: 0x000410F1 File Offset: 0x0003F2F1
		[__DynamicallyInvokable]
		public string NewLineChars
		{
			[__DynamicallyInvokable]
			get
			{
				return this.newLineChars;
			}
			[__DynamicallyInvokable]
			set
			{
				this.CheckReadOnly("NewLineChars");
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this.newLineChars = value;
			}
		}

		// Token: 0x170002D3 RID: 723
		// (get) Token: 0x06000F7B RID: 3963 RVA: 0x00041113 File Offset: 0x0003F313
		// (set) Token: 0x06000F7C RID: 3964 RVA: 0x0004111E File Offset: 0x0003F31E
		[__DynamicallyInvokable]
		public bool Indent
		{
			[__DynamicallyInvokable]
			get
			{
				return this.indent == TriState.True;
			}
			[__DynamicallyInvokable]
			set
			{
				this.CheckReadOnly("Indent");
				this.indent = (value ? TriState.True : TriState.False);
			}
		}

		// Token: 0x170002D4 RID: 724
		// (get) Token: 0x06000F7D RID: 3965 RVA: 0x00041138 File Offset: 0x0003F338
		// (set) Token: 0x06000F7E RID: 3966 RVA: 0x00041140 File Offset: 0x0003F340
		[__DynamicallyInvokable]
		public string IndentChars
		{
			[__DynamicallyInvokable]
			get
			{
				return this.indentChars;
			}
			[__DynamicallyInvokable]
			set
			{
				this.CheckReadOnly("IndentChars");
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this.indentChars = value;
			}
		}

		// Token: 0x170002D5 RID: 725
		// (get) Token: 0x06000F7F RID: 3967 RVA: 0x00041162 File Offset: 0x0003F362
		// (set) Token: 0x06000F80 RID: 3968 RVA: 0x0004116A File Offset: 0x0003F36A
		[__DynamicallyInvokable]
		public bool NewLineOnAttributes
		{
			[__DynamicallyInvokable]
			get
			{
				return this.newLineOnAttributes;
			}
			[__DynamicallyInvokable]
			set
			{
				this.CheckReadOnly("NewLineOnAttributes");
				this.newLineOnAttributes = value;
			}
		}

		// Token: 0x170002D6 RID: 726
		// (get) Token: 0x06000F81 RID: 3969 RVA: 0x0004117E File Offset: 0x0003F37E
		// (set) Token: 0x06000F82 RID: 3970 RVA: 0x00041186 File Offset: 0x0003F386
		[__DynamicallyInvokable]
		public bool CloseOutput
		{
			[__DynamicallyInvokable]
			get
			{
				return this.closeOutput;
			}
			[__DynamicallyInvokable]
			set
			{
				this.CheckReadOnly("CloseOutput");
				this.closeOutput = value;
			}
		}

		// Token: 0x170002D7 RID: 727
		// (get) Token: 0x06000F83 RID: 3971 RVA: 0x0004119A File Offset: 0x0003F39A
		// (set) Token: 0x06000F84 RID: 3972 RVA: 0x000411A2 File Offset: 0x0003F3A2
		[__DynamicallyInvokable]
		public ConformanceLevel ConformanceLevel
		{
			[__DynamicallyInvokable]
			get
			{
				return this.conformanceLevel;
			}
			[__DynamicallyInvokable]
			set
			{
				this.CheckReadOnly("ConformanceLevel");
				if (value > ConformanceLevel.Document)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.conformanceLevel = value;
			}
		}

		// Token: 0x170002D8 RID: 728
		// (get) Token: 0x06000F85 RID: 3973 RVA: 0x000411C5 File Offset: 0x0003F3C5
		// (set) Token: 0x06000F86 RID: 3974 RVA: 0x000411CD File Offset: 0x0003F3CD
		[__DynamicallyInvokable]
		public bool CheckCharacters
		{
			[__DynamicallyInvokable]
			get
			{
				return this.checkCharacters;
			}
			[__DynamicallyInvokable]
			set
			{
				this.CheckReadOnly("CheckCharacters");
				this.checkCharacters = value;
			}
		}

		// Token: 0x170002D9 RID: 729
		// (get) Token: 0x06000F87 RID: 3975 RVA: 0x000411E1 File Offset: 0x0003F3E1
		// (set) Token: 0x06000F88 RID: 3976 RVA: 0x000411E9 File Offset: 0x0003F3E9
		[__DynamicallyInvokable]
		public NamespaceHandling NamespaceHandling
		{
			[__DynamicallyInvokable]
			get
			{
				return this.namespaceHandling;
			}
			[__DynamicallyInvokable]
			set
			{
				this.CheckReadOnly("NamespaceHandling");
				if (value > NamespaceHandling.OmitDuplicates)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.namespaceHandling = value;
			}
		}

		// Token: 0x170002DA RID: 730
		// (get) Token: 0x06000F89 RID: 3977 RVA: 0x0004120C File Offset: 0x0003F40C
		// (set) Token: 0x06000F8A RID: 3978 RVA: 0x00041214 File Offset: 0x0003F414
		[__DynamicallyInvokable]
		public bool WriteEndDocumentOnClose
		{
			[__DynamicallyInvokable]
			get
			{
				return this.writeEndDocumentOnClose;
			}
			[__DynamicallyInvokable]
			set
			{
				this.CheckReadOnly("WriteEndDocumentOnClose");
				this.writeEndDocumentOnClose = value;
			}
		}

		// Token: 0x170002DB RID: 731
		// (get) Token: 0x06000F8B RID: 3979 RVA: 0x00041228 File Offset: 0x0003F428
		// (set) Token: 0x06000F8C RID: 3980 RVA: 0x00041230 File Offset: 0x0003F430
		public XmlOutputMethod OutputMethod
		{
			get
			{
				return this.outputMethod;
			}
			internal set
			{
				this.outputMethod = value;
			}
		}

		// Token: 0x06000F8D RID: 3981 RVA: 0x00041239 File Offset: 0x0003F439
		[__DynamicallyInvokable]
		public void Reset()
		{
			this.CheckReadOnly("Reset");
			this.Initialize();
		}

		// Token: 0x06000F8E RID: 3982 RVA: 0x0004124C File Offset: 0x0003F44C
		[__DynamicallyInvokable]
		public XmlWriterSettings Clone()
		{
			XmlWriterSettings xmlWriterSettings = base.MemberwiseClone() as XmlWriterSettings;
			xmlWriterSettings.cdataSections = new List<XmlQualifiedName>(this.cdataSections);
			xmlWriterSettings.isReadOnly = false;
			return xmlWriterSettings;
		}

		// Token: 0x170002DC RID: 732
		// (get) Token: 0x06000F8F RID: 3983 RVA: 0x0004127E File Offset: 0x0003F47E
		internal List<XmlQualifiedName> CDataSectionElements
		{
			get
			{
				return this.cdataSections;
			}
		}

		// Token: 0x170002DD RID: 733
		// (get) Token: 0x06000F90 RID: 3984 RVA: 0x00041286 File Offset: 0x0003F486
		// (set) Token: 0x06000F91 RID: 3985 RVA: 0x0004128E File Offset: 0x0003F48E
		public bool DoNotEscapeUriAttributes
		{
			get
			{
				return this.doNotEscapeUriAttributes;
			}
			set
			{
				this.CheckReadOnly("DoNotEscapeUriAttributes");
				this.doNotEscapeUriAttributes = value;
			}
		}

		// Token: 0x170002DE RID: 734
		// (get) Token: 0x06000F92 RID: 3986 RVA: 0x000412A2 File Offset: 0x0003F4A2
		// (set) Token: 0x06000F93 RID: 3987 RVA: 0x000412AA File Offset: 0x0003F4AA
		internal bool MergeCDataSections
		{
			get
			{
				return this.mergeCDataSections;
			}
			set
			{
				this.CheckReadOnly("MergeCDataSections");
				this.mergeCDataSections = value;
			}
		}

		// Token: 0x170002DF RID: 735
		// (get) Token: 0x06000F94 RID: 3988 RVA: 0x000412BE File Offset: 0x0003F4BE
		// (set) Token: 0x06000F95 RID: 3989 RVA: 0x000412C6 File Offset: 0x0003F4C6
		internal string MediaType
		{
			get
			{
				return this.mediaType;
			}
			set
			{
				this.CheckReadOnly("MediaType");
				this.mediaType = value;
			}
		}

		// Token: 0x170002E0 RID: 736
		// (get) Token: 0x06000F96 RID: 3990 RVA: 0x000412DA File Offset: 0x0003F4DA
		// (set) Token: 0x06000F97 RID: 3991 RVA: 0x000412E2 File Offset: 0x0003F4E2
		internal string DocTypeSystem
		{
			get
			{
				return this.docTypeSystem;
			}
			set
			{
				this.CheckReadOnly("DocTypeSystem");
				this.docTypeSystem = value;
			}
		}

		// Token: 0x170002E1 RID: 737
		// (get) Token: 0x06000F98 RID: 3992 RVA: 0x000412F6 File Offset: 0x0003F4F6
		// (set) Token: 0x06000F99 RID: 3993 RVA: 0x000412FE File Offset: 0x0003F4FE
		internal string DocTypePublic
		{
			get
			{
				return this.docTypePublic;
			}
			set
			{
				this.CheckReadOnly("DocTypePublic");
				this.docTypePublic = value;
			}
		}

		// Token: 0x170002E2 RID: 738
		// (get) Token: 0x06000F9A RID: 3994 RVA: 0x00041312 File Offset: 0x0003F512
		// (set) Token: 0x06000F9B RID: 3995 RVA: 0x0004131A File Offset: 0x0003F51A
		internal XmlStandalone Standalone
		{
			get
			{
				return this.standalone;
			}
			set
			{
				this.CheckReadOnly("Standalone");
				this.standalone = value;
			}
		}

		// Token: 0x170002E3 RID: 739
		// (get) Token: 0x06000F9C RID: 3996 RVA: 0x0004132E File Offset: 0x0003F52E
		// (set) Token: 0x06000F9D RID: 3997 RVA: 0x00041336 File Offset: 0x0003F536
		internal bool AutoXmlDeclaration
		{
			get
			{
				return this.autoXmlDecl;
			}
			set
			{
				this.CheckReadOnly("AutoXmlDeclaration");
				this.autoXmlDecl = value;
			}
		}

		// Token: 0x170002E4 RID: 740
		// (get) Token: 0x06000F9E RID: 3998 RVA: 0x0004134A File Offset: 0x0003F54A
		// (set) Token: 0x06000F9F RID: 3999 RVA: 0x00041352 File Offset: 0x0003F552
		internal TriState IndentInternal
		{
			get
			{
				return this.indent;
			}
			set
			{
				this.indent = value;
			}
		}

		// Token: 0x170002E5 RID: 741
		// (get) Token: 0x06000FA0 RID: 4000 RVA: 0x0004135B File Offset: 0x0003F55B
		internal bool IsQuerySpecific
		{
			get
			{
				return this.cdataSections.Count != 0 || this.docTypePublic != null || this.docTypeSystem != null || this.standalone == XmlStandalone.Yes;
			}
		}

		// Token: 0x06000FA1 RID: 4001 RVA: 0x00041388 File Offset: 0x0003F588
		internal XmlWriter CreateWriter(string outputFileName)
		{
			if (outputFileName == null)
			{
				throw new ArgumentNullException("outputFileName");
			}
			XmlWriterSettings xmlWriterSettings = this;
			if (!xmlWriterSettings.CloseOutput)
			{
				xmlWriterSettings = xmlWriterSettings.Clone();
				xmlWriterSettings.CloseOutput = true;
			}
			FileStream fileStream = null;
			XmlWriter result;
			try
			{
				fileStream = new FileStream(outputFileName, FileMode.Create, FileAccess.Write, FileShare.Read, 4096, this.useAsync);
				result = xmlWriterSettings.CreateWriter(fileStream);
			}
			catch
			{
				if (fileStream != null)
				{
					fileStream.Close();
				}
				throw;
			}
			return result;
		}

		// Token: 0x06000FA2 RID: 4002 RVA: 0x000413FC File Offset: 0x0003F5FC
		internal XmlWriter CreateWriter(Stream output)
		{
			if (output == null)
			{
				throw new ArgumentNullException("output");
			}
			XmlWriter xmlWriter;
			if (this.Encoding.WebName == "utf-8")
			{
				switch (this.OutputMethod)
				{
				case XmlOutputMethod.Xml:
					if (this.Indent)
					{
						xmlWriter = new XmlUtf8RawTextWriterIndent(output, this);
					}
					else
					{
						xmlWriter = new XmlUtf8RawTextWriter(output, this);
					}
					break;
				case XmlOutputMethod.Html:
					if (this.Indent)
					{
						xmlWriter = new HtmlUtf8RawTextWriterIndent(output, this);
					}
					else
					{
						xmlWriter = new HtmlUtf8RawTextWriter(output, this);
					}
					break;
				case XmlOutputMethod.Text:
					xmlWriter = new TextUtf8RawTextWriter(output, this);
					break;
				case XmlOutputMethod.AutoDetect:
					xmlWriter = new XmlAutoDetectWriter(output, this);
					break;
				default:
					return null;
				}
			}
			else
			{
				switch (this.OutputMethod)
				{
				case XmlOutputMethod.Xml:
					if (this.Indent)
					{
						xmlWriter = new XmlEncodedRawTextWriterIndent(output, this);
					}
					else
					{
						xmlWriter = new XmlEncodedRawTextWriter(output, this);
					}
					break;
				case XmlOutputMethod.Html:
					if (this.Indent)
					{
						xmlWriter = new HtmlEncodedRawTextWriterIndent(output, this);
					}
					else
					{
						xmlWriter = new HtmlEncodedRawTextWriter(output, this);
					}
					break;
				case XmlOutputMethod.Text:
					xmlWriter = new TextEncodedRawTextWriter(output, this);
					break;
				case XmlOutputMethod.AutoDetect:
					xmlWriter = new XmlAutoDetectWriter(output, this);
					break;
				default:
					return null;
				}
			}
			if (this.OutputMethod != XmlOutputMethod.AutoDetect && this.IsQuerySpecific)
			{
				xmlWriter = new QueryOutputWriter((XmlRawWriter)xmlWriter, this);
			}
			xmlWriter = new XmlWellFormedWriter(xmlWriter, this);
			if (this.useAsync)
			{
				xmlWriter = new XmlAsyncCheckWriter(xmlWriter);
			}
			return xmlWriter;
		}

		// Token: 0x06000FA3 RID: 4003 RVA: 0x0004154C File Offset: 0x0003F74C
		internal XmlWriter CreateWriter(TextWriter output)
		{
			if (output == null)
			{
				throw new ArgumentNullException("output");
			}
			XmlWriter xmlWriter;
			switch (this.OutputMethod)
			{
			case XmlOutputMethod.Xml:
				if (this.Indent)
				{
					xmlWriter = new XmlEncodedRawTextWriterIndent(output, this);
				}
				else
				{
					xmlWriter = new XmlEncodedRawTextWriter(output, this);
				}
				break;
			case XmlOutputMethod.Html:
				if (this.Indent)
				{
					xmlWriter = new HtmlEncodedRawTextWriterIndent(output, this);
				}
				else
				{
					xmlWriter = new HtmlEncodedRawTextWriter(output, this);
				}
				break;
			case XmlOutputMethod.Text:
				xmlWriter = new TextEncodedRawTextWriter(output, this);
				break;
			case XmlOutputMethod.AutoDetect:
				xmlWriter = new XmlAutoDetectWriter(output, this);
				break;
			default:
				return null;
			}
			if (this.OutputMethod != XmlOutputMethod.AutoDetect && this.IsQuerySpecific)
			{
				xmlWriter = new QueryOutputWriter((XmlRawWriter)xmlWriter, this);
			}
			xmlWriter = new XmlWellFormedWriter(xmlWriter, this);
			if (this.useAsync)
			{
				xmlWriter = new XmlAsyncCheckWriter(xmlWriter);
			}
			return xmlWriter;
		}

		// Token: 0x06000FA4 RID: 4004 RVA: 0x0004160A File Offset: 0x0003F80A
		internal XmlWriter CreateWriter(XmlWriter output)
		{
			if (output == null)
			{
				throw new ArgumentNullException("output");
			}
			return this.AddConformanceWrapper(output);
		}

		// Token: 0x170002E6 RID: 742
		// (get) Token: 0x06000FA5 RID: 4005 RVA: 0x00041621 File Offset: 0x0003F821
		// (set) Token: 0x06000FA6 RID: 4006 RVA: 0x00041629 File Offset: 0x0003F829
		internal bool ReadOnly
		{
			get
			{
				return this.isReadOnly;
			}
			set
			{
				this.isReadOnly = value;
			}
		}

		// Token: 0x06000FA7 RID: 4007 RVA: 0x00041632 File Offset: 0x0003F832
		private void CheckReadOnly(string propertyName)
		{
			if (this.isReadOnly)
			{
				throw new XmlException("Xml_ReadOnlyProperty", base.GetType().Name + "." + propertyName);
			}
		}

		// Token: 0x06000FA8 RID: 4008 RVA: 0x00041660 File Offset: 0x0003F860
		private void Initialize()
		{
			this.encoding = Encoding.UTF8;
			this.omitXmlDecl = false;
			this.newLineHandling = NewLineHandling.Replace;
			this.newLineChars = Environment.NewLine;
			this.indent = TriState.Unknown;
			this.indentChars = "  ";
			this.newLineOnAttributes = false;
			this.closeOutput = false;
			this.namespaceHandling = NamespaceHandling.Default;
			this.conformanceLevel = ConformanceLevel.Document;
			this.checkCharacters = true;
			this.writeEndDocumentOnClose = true;
			this.outputMethod = XmlOutputMethod.Xml;
			this.cdataSections.Clear();
			this.mergeCDataSections = false;
			this.mediaType = null;
			this.docTypeSystem = null;
			this.docTypePublic = null;
			this.standalone = XmlStandalone.Omit;
			this.doNotEscapeUriAttributes = false;
			this.useAsync = false;
			this.isReadOnly = false;
		}

		// Token: 0x06000FA9 RID: 4009 RVA: 0x00041718 File Offset: 0x0003F918
		private XmlWriter AddConformanceWrapper(XmlWriter baseWriter)
		{
			ConformanceLevel conformanceLevel = ConformanceLevel.Auto;
			XmlWriterSettings settings = baseWriter.Settings;
			bool flag = false;
			bool checkNames = false;
			bool flag2 = false;
			bool flag3 = false;
			if (settings == null)
			{
				if (this.newLineHandling == NewLineHandling.Replace)
				{
					flag2 = true;
					flag3 = true;
				}
				if (this.checkCharacters)
				{
					flag = true;
					flag3 = true;
				}
			}
			else
			{
				if (this.conformanceLevel != settings.ConformanceLevel)
				{
					conformanceLevel = this.ConformanceLevel;
					flag3 = true;
				}
				if (this.checkCharacters && !settings.CheckCharacters)
				{
					flag = true;
					checkNames = (conformanceLevel == ConformanceLevel.Auto);
					flag3 = true;
				}
				if (this.newLineHandling == NewLineHandling.Replace && settings.NewLineHandling == NewLineHandling.None)
				{
					flag2 = true;
					flag3 = true;
				}
			}
			XmlWriter xmlWriter = baseWriter;
			if (flag3)
			{
				if (conformanceLevel != ConformanceLevel.Auto)
				{
					xmlWriter = new XmlWellFormedWriter(xmlWriter, this);
				}
				if (flag || flag2)
				{
					xmlWriter = new XmlCharCheckingWriter(xmlWriter, flag, checkNames, flag2, this.NewLineChars);
				}
			}
			if (this.IsQuerySpecific && (settings == null || !settings.IsQuerySpecific))
			{
				xmlWriter = new QueryOutputWriterV1(xmlWriter, this);
			}
			return xmlWriter;
		}

		// Token: 0x06000FAA RID: 4010 RVA: 0x000417F0 File Offset: 0x0003F9F0
		internal void GetObjectData(XmlQueryDataWriter writer)
		{
			writer.Write(this.Encoding.CodePage);
			writer.Write(this.OmitXmlDeclaration);
			writer.Write((sbyte)this.NewLineHandling);
			writer.WriteStringQ(this.NewLineChars);
			writer.Write((sbyte)this.IndentInternal);
			writer.WriteStringQ(this.IndentChars);
			writer.Write(this.NewLineOnAttributes);
			writer.Write(this.CloseOutput);
			writer.Write((sbyte)this.ConformanceLevel);
			writer.Write(this.CheckCharacters);
			writer.Write((sbyte)this.outputMethod);
			writer.Write(this.cdataSections.Count);
			foreach (XmlQualifiedName xmlQualifiedName in this.cdataSections)
			{
				writer.Write(xmlQualifiedName.Name);
				writer.Write(xmlQualifiedName.Namespace);
			}
			writer.Write(this.mergeCDataSections);
			writer.WriteStringQ(this.mediaType);
			writer.WriteStringQ(this.docTypeSystem);
			writer.WriteStringQ(this.docTypePublic);
			writer.Write((sbyte)this.standalone);
			writer.Write(this.autoXmlDecl);
			writer.Write(this.ReadOnly);
		}

		// Token: 0x06000FAB RID: 4011 RVA: 0x00041948 File Offset: 0x0003FB48
		internal XmlWriterSettings(XmlQueryDataReader reader)
		{
			this.Encoding = Encoding.GetEncoding(reader.ReadInt32());
			this.OmitXmlDeclaration = reader.ReadBoolean();
			this.NewLineHandling = (NewLineHandling)reader.ReadSByte(0, 2);
			this.NewLineChars = reader.ReadStringQ();
			this.IndentInternal = (TriState)reader.ReadSByte(-1, 1);
			this.IndentChars = reader.ReadStringQ();
			this.NewLineOnAttributes = reader.ReadBoolean();
			this.CloseOutput = reader.ReadBoolean();
			this.ConformanceLevel = (ConformanceLevel)reader.ReadSByte(0, 2);
			this.CheckCharacters = reader.ReadBoolean();
			this.outputMethod = (XmlOutputMethod)reader.ReadSByte(0, 3);
			int num = reader.ReadInt32();
			this.cdataSections = new List<XmlQualifiedName>(num);
			for (int i = 0; i < num; i++)
			{
				this.cdataSections.Add(new XmlQualifiedName(reader.ReadString(), reader.ReadString()));
			}
			this.mergeCDataSections = reader.ReadBoolean();
			this.mediaType = reader.ReadStringQ();
			this.docTypeSystem = reader.ReadStringQ();
			this.docTypePublic = reader.ReadStringQ();
			this.Standalone = (XmlStandalone)reader.ReadSByte(0, 2);
			this.autoXmlDecl = reader.ReadBoolean();
			this.ReadOnly = reader.ReadBoolean();
		}

		// Token: 0x04000458 RID: 1112
		private bool useAsync;

		// Token: 0x04000459 RID: 1113
		private Encoding encoding;

		// Token: 0x0400045A RID: 1114
		private bool omitXmlDecl;

		// Token: 0x0400045B RID: 1115
		private NewLineHandling newLineHandling;

		// Token: 0x0400045C RID: 1116
		private string newLineChars;

		// Token: 0x0400045D RID: 1117
		private TriState indent;

		// Token: 0x0400045E RID: 1118
		private string indentChars;

		// Token: 0x0400045F RID: 1119
		private bool newLineOnAttributes;

		// Token: 0x04000460 RID: 1120
		private bool closeOutput;

		// Token: 0x04000461 RID: 1121
		private NamespaceHandling namespaceHandling;

		// Token: 0x04000462 RID: 1122
		private ConformanceLevel conformanceLevel;

		// Token: 0x04000463 RID: 1123
		private bool checkCharacters;

		// Token: 0x04000464 RID: 1124
		private bool writeEndDocumentOnClose;

		// Token: 0x04000465 RID: 1125
		private XmlOutputMethod outputMethod;

		// Token: 0x04000466 RID: 1126
		private List<XmlQualifiedName> cdataSections = new List<XmlQualifiedName>();

		// Token: 0x04000467 RID: 1127
		private bool doNotEscapeUriAttributes;

		// Token: 0x04000468 RID: 1128
		private bool mergeCDataSections;

		// Token: 0x04000469 RID: 1129
		private string mediaType;

		// Token: 0x0400046A RID: 1130
		private string docTypeSystem;

		// Token: 0x0400046B RID: 1131
		private string docTypePublic;

		// Token: 0x0400046C RID: 1132
		private XmlStandalone standalone;

		// Token: 0x0400046D RID: 1133
		private bool autoXmlDecl;

		// Token: 0x0400046E RID: 1134
		private bool isReadOnly;
	}
}
