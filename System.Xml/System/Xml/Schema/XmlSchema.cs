using System;
using System.Collections;
using System.ComponentModel;
using System.IO;
using System.Threading;
using System.Xml.Serialization;
using System.Xml.XmlConfiguration;

namespace System.Xml.Schema
{
	// Token: 0x0200026A RID: 618
	[XmlRoot("schema", Namespace = "http://www.w3.org/2001/XMLSchema")]
	[__DynamicallyInvokable]
	public class XmlSchema : XmlSchemaObject
	{
		// Token: 0x06002523 RID: 9507 RVA: 0x000CC79F File Offset: 0x000CA99F
		public static XmlSchema Read(TextReader reader, ValidationEventHandler validationEventHandler)
		{
			return XmlSchema.Read(new XmlTextReader(reader), validationEventHandler);
		}

		// Token: 0x06002524 RID: 9508 RVA: 0x000CC7AD File Offset: 0x000CA9AD
		public static XmlSchema Read(Stream stream, ValidationEventHandler validationEventHandler)
		{
			return XmlSchema.Read(new XmlTextReader(stream), validationEventHandler);
		}

		// Token: 0x06002525 RID: 9509 RVA: 0x000CC7BC File Offset: 0x000CA9BC
		public static XmlSchema Read(XmlReader reader, ValidationEventHandler validationEventHandler)
		{
			XmlNameTable xmlNameTable = reader.NameTable;
			Parser parser = new Parser(SchemaType.XSD, xmlNameTable, new SchemaNames(xmlNameTable), validationEventHandler);
			try
			{
				parser.Parse(reader, null);
			}
			catch (XmlSchemaException ex)
			{
				if (validationEventHandler != null)
				{
					validationEventHandler(null, new ValidationEventArgs(ex));
					return null;
				}
				throw ex;
			}
			return parser.XmlSchema;
		}

		// Token: 0x06002526 RID: 9510 RVA: 0x000CC81C File Offset: 0x000CAA1C
		public void Write(Stream stream)
		{
			this.Write(stream, null);
		}

		// Token: 0x06002527 RID: 9511 RVA: 0x000CC828 File Offset: 0x000CAA28
		public void Write(Stream stream, XmlNamespaceManager namespaceManager)
		{
			this.Write(new XmlTextWriter(stream, null)
			{
				Formatting = Formatting.Indented
			}, namespaceManager);
		}

		// Token: 0x06002528 RID: 9512 RVA: 0x000CC84C File Offset: 0x000CAA4C
		public void Write(TextWriter writer)
		{
			this.Write(writer, null);
		}

		// Token: 0x06002529 RID: 9513 RVA: 0x000CC858 File Offset: 0x000CAA58
		public void Write(TextWriter writer, XmlNamespaceManager namespaceManager)
		{
			this.Write(new XmlTextWriter(writer)
			{
				Formatting = Formatting.Indented
			}, namespaceManager);
		}

		// Token: 0x0600252A RID: 9514 RVA: 0x000CC87B File Offset: 0x000CAA7B
		public void Write(XmlWriter writer)
		{
			this.Write(writer, null);
		}

		// Token: 0x0600252B RID: 9515 RVA: 0x000CC888 File Offset: 0x000CAA88
		public void Write(XmlWriter writer, XmlNamespaceManager namespaceManager)
		{
			XmlSerializer xmlSerializer = new XmlSerializer(typeof(XmlSchema));
			XmlSerializerNamespaces xmlSerializerNamespaces;
			if (namespaceManager != null)
			{
				xmlSerializerNamespaces = new XmlSerializerNamespaces();
				bool flag = false;
				if (base.Namespaces != null)
				{
					flag = (base.Namespaces.Namespaces["xs"] != null || base.Namespaces.Namespaces.ContainsValue("http://www.w3.org/2001/XMLSchema"));
				}
				if (!flag && namespaceManager.LookupPrefix("http://www.w3.org/2001/XMLSchema") == null && namespaceManager.LookupNamespace("xs") == null)
				{
					xmlSerializerNamespaces.Add("xs", "http://www.w3.org/2001/XMLSchema");
				}
				using (IEnumerator enumerator = namespaceManager.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						object obj = enumerator.Current;
						string text = (string)obj;
						if (text != "xml" && text != "xmlns")
						{
							xmlSerializerNamespaces.Add(text, namespaceManager.LookupNamespace(text));
						}
					}
					goto IL_17B;
				}
			}
			if (base.Namespaces != null && base.Namespaces.Count > 0)
			{
				Hashtable namespaces = base.Namespaces.Namespaces;
				if (namespaces["xs"] == null && !namespaces.ContainsValue("http://www.w3.org/2001/XMLSchema"))
				{
					namespaces.Add("xs", "http://www.w3.org/2001/XMLSchema");
				}
				xmlSerializerNamespaces = base.Namespaces;
			}
			else
			{
				xmlSerializerNamespaces = new XmlSerializerNamespaces();
				xmlSerializerNamespaces.Add("xs", "http://www.w3.org/2001/XMLSchema");
				if (this.targetNs != null && this.targetNs.Length != 0)
				{
					xmlSerializerNamespaces.Add("tns", this.targetNs);
				}
			}
			IL_17B:
			xmlSerializer.Serialize(writer, this, xmlSerializerNamespaces);
		}

		// Token: 0x0600252C RID: 9516 RVA: 0x000CCA2C File Offset: 0x000CAC2C
		[Obsolete("Use System.Xml.Schema.XmlSchemaSet for schema compilation and validation. http://go.microsoft.com/fwlink/?linkid=14202")]
		public void Compile(ValidationEventHandler validationEventHandler)
		{
			SchemaInfo schemaInfo = new SchemaInfo();
			schemaInfo.SchemaType = SchemaType.XSD;
			this.CompileSchema(null, XmlReaderSection.CreateDefaultResolver(), schemaInfo, null, validationEventHandler, this.NameTable, false);
		}

		// Token: 0x0600252D RID: 9517 RVA: 0x000CCA60 File Offset: 0x000CAC60
		[Obsolete("Use System.Xml.Schema.XmlSchemaSet for schema compilation and validation. http://go.microsoft.com/fwlink/?linkid=14202")]
		public void Compile(ValidationEventHandler validationEventHandler, XmlResolver resolver)
		{
			this.CompileSchema(null, resolver, new SchemaInfo
			{
				SchemaType = SchemaType.XSD
			}, null, validationEventHandler, this.NameTable, false);
		}

		// Token: 0x0600252E RID: 9518 RVA: 0x000CCA90 File Offset: 0x000CAC90
		internal bool CompileSchema(XmlSchemaCollection xsc, XmlResolver resolver, SchemaInfo schemaInfo, string ns, ValidationEventHandler validationEventHandler, XmlNameTable nameTable, bool CompileContentModel)
		{
			bool result;
			lock (this)
			{
				if (!new SchemaCollectionPreprocessor(nameTable, null, validationEventHandler)
				{
					XmlResolver = resolver
				}.Execute(this, ns, true, xsc))
				{
					result = false;
				}
				else
				{
					SchemaCollectionCompiler schemaCollectionCompiler = new SchemaCollectionCompiler(nameTable, validationEventHandler);
					this.isCompiled = schemaCollectionCompiler.Execute(this, schemaInfo, CompileContentModel);
					this.SetIsCompiled(this.isCompiled);
					result = this.isCompiled;
				}
			}
			return result;
		}

		// Token: 0x0600252F RID: 9519 RVA: 0x000CCB1C File Offset: 0x000CAD1C
		internal void CompileSchemaInSet(XmlNameTable nameTable, ValidationEventHandler eventHandler, XmlSchemaCompilationSettings compilationSettings)
		{
			Compiler compiler = new Compiler(nameTable, eventHandler, null, compilationSettings);
			compiler.Prepare(this, true);
			this.isCompiledBySet = compiler.Compile();
		}

		// Token: 0x1700081F RID: 2079
		// (get) Token: 0x06002530 RID: 9520 RVA: 0x000CCB47 File Offset: 0x000CAD47
		// (set) Token: 0x06002531 RID: 9521 RVA: 0x000CCB4F File Offset: 0x000CAD4F
		[XmlAttribute("attributeFormDefault")]
		[DefaultValue(XmlSchemaForm.None)]
		public XmlSchemaForm AttributeFormDefault
		{
			get
			{
				return this.attributeFormDefault;
			}
			set
			{
				this.attributeFormDefault = value;
			}
		}

		// Token: 0x17000820 RID: 2080
		// (get) Token: 0x06002532 RID: 9522 RVA: 0x000CCB58 File Offset: 0x000CAD58
		// (set) Token: 0x06002533 RID: 9523 RVA: 0x000CCB60 File Offset: 0x000CAD60
		[XmlAttribute("blockDefault")]
		[DefaultValue(XmlSchemaDerivationMethod.None)]
		public XmlSchemaDerivationMethod BlockDefault
		{
			get
			{
				return this.blockDefault;
			}
			set
			{
				this.blockDefault = value;
			}
		}

		// Token: 0x17000821 RID: 2081
		// (get) Token: 0x06002534 RID: 9524 RVA: 0x000CCB69 File Offset: 0x000CAD69
		// (set) Token: 0x06002535 RID: 9525 RVA: 0x000CCB71 File Offset: 0x000CAD71
		[XmlAttribute("finalDefault")]
		[DefaultValue(XmlSchemaDerivationMethod.None)]
		public XmlSchemaDerivationMethod FinalDefault
		{
			get
			{
				return this.finalDefault;
			}
			set
			{
				this.finalDefault = value;
			}
		}

		// Token: 0x17000822 RID: 2082
		// (get) Token: 0x06002536 RID: 9526 RVA: 0x000CCB7A File Offset: 0x000CAD7A
		// (set) Token: 0x06002537 RID: 9527 RVA: 0x000CCB82 File Offset: 0x000CAD82
		[XmlAttribute("elementFormDefault")]
		[DefaultValue(XmlSchemaForm.None)]
		public XmlSchemaForm ElementFormDefault
		{
			get
			{
				return this.elementFormDefault;
			}
			set
			{
				this.elementFormDefault = value;
			}
		}

		// Token: 0x17000823 RID: 2083
		// (get) Token: 0x06002538 RID: 9528 RVA: 0x000CCB8B File Offset: 0x000CAD8B
		// (set) Token: 0x06002539 RID: 9529 RVA: 0x000CCB93 File Offset: 0x000CAD93
		[XmlAttribute("targetNamespace", DataType = "anyURI")]
		public string TargetNamespace
		{
			get
			{
				return this.targetNs;
			}
			set
			{
				this.targetNs = value;
			}
		}

		// Token: 0x17000824 RID: 2084
		// (get) Token: 0x0600253A RID: 9530 RVA: 0x000CCB9C File Offset: 0x000CAD9C
		// (set) Token: 0x0600253B RID: 9531 RVA: 0x000CCBA4 File Offset: 0x000CADA4
		[XmlAttribute("version", DataType = "token")]
		public string Version
		{
			get
			{
				return this.version;
			}
			set
			{
				this.version = value;
			}
		}

		// Token: 0x17000825 RID: 2085
		// (get) Token: 0x0600253C RID: 9532 RVA: 0x000CCBAD File Offset: 0x000CADAD
		[XmlElement("include", typeof(XmlSchemaInclude))]
		[XmlElement("import", typeof(XmlSchemaImport))]
		[XmlElement("redefine", typeof(XmlSchemaRedefine))]
		public XmlSchemaObjectCollection Includes
		{
			get
			{
				return this.includes;
			}
		}

		// Token: 0x17000826 RID: 2086
		// (get) Token: 0x0600253D RID: 9533 RVA: 0x000CCBB5 File Offset: 0x000CADB5
		[XmlElement("annotation", typeof(XmlSchemaAnnotation))]
		[XmlElement("attribute", typeof(XmlSchemaAttribute))]
		[XmlElement("attributeGroup", typeof(XmlSchemaAttributeGroup))]
		[XmlElement("complexType", typeof(XmlSchemaComplexType))]
		[XmlElement("simpleType", typeof(XmlSchemaSimpleType))]
		[XmlElement("element", typeof(XmlSchemaElement))]
		[XmlElement("group", typeof(XmlSchemaGroup))]
		[XmlElement("notation", typeof(XmlSchemaNotation))]
		public XmlSchemaObjectCollection Items
		{
			get
			{
				return this.items;
			}
		}

		// Token: 0x17000827 RID: 2087
		// (get) Token: 0x0600253E RID: 9534 RVA: 0x000CCBBD File Offset: 0x000CADBD
		[XmlIgnore]
		public bool IsCompiled
		{
			get
			{
				return this.isCompiled || this.isCompiledBySet;
			}
		}

		// Token: 0x17000828 RID: 2088
		// (get) Token: 0x0600253F RID: 9535 RVA: 0x000CCBCF File Offset: 0x000CADCF
		// (set) Token: 0x06002540 RID: 9536 RVA: 0x000CCBD7 File Offset: 0x000CADD7
		[XmlIgnore]
		internal bool IsCompiledBySet
		{
			get
			{
				return this.isCompiledBySet;
			}
			set
			{
				this.isCompiledBySet = value;
			}
		}

		// Token: 0x17000829 RID: 2089
		// (get) Token: 0x06002541 RID: 9537 RVA: 0x000CCBE0 File Offset: 0x000CADE0
		// (set) Token: 0x06002542 RID: 9538 RVA: 0x000CCBE8 File Offset: 0x000CADE8
		[XmlIgnore]
		internal bool IsPreprocessed
		{
			get
			{
				return this.isPreprocessed;
			}
			set
			{
				this.isPreprocessed = value;
			}
		}

		// Token: 0x1700082A RID: 2090
		// (get) Token: 0x06002543 RID: 9539 RVA: 0x000CCBF1 File Offset: 0x000CADF1
		// (set) Token: 0x06002544 RID: 9540 RVA: 0x000CCBF9 File Offset: 0x000CADF9
		[XmlIgnore]
		internal bool IsRedefined
		{
			get
			{
				return this.isRedefined;
			}
			set
			{
				this.isRedefined = value;
			}
		}

		// Token: 0x1700082B RID: 2091
		// (get) Token: 0x06002545 RID: 9541 RVA: 0x000CCC02 File Offset: 0x000CAE02
		[XmlIgnore]
		public XmlSchemaObjectTable Attributes
		{
			get
			{
				if (this.attributes == null)
				{
					this.attributes = new XmlSchemaObjectTable();
				}
				return this.attributes;
			}
		}

		// Token: 0x1700082C RID: 2092
		// (get) Token: 0x06002546 RID: 9542 RVA: 0x000CCC1D File Offset: 0x000CAE1D
		[XmlIgnore]
		public XmlSchemaObjectTable AttributeGroups
		{
			get
			{
				if (this.attributeGroups == null)
				{
					this.attributeGroups = new XmlSchemaObjectTable();
				}
				return this.attributeGroups;
			}
		}

		// Token: 0x1700082D RID: 2093
		// (get) Token: 0x06002547 RID: 9543 RVA: 0x000CCC38 File Offset: 0x000CAE38
		[XmlIgnore]
		public XmlSchemaObjectTable SchemaTypes
		{
			get
			{
				if (this.types == null)
				{
					this.types = new XmlSchemaObjectTable();
				}
				return this.types;
			}
		}

		// Token: 0x1700082E RID: 2094
		// (get) Token: 0x06002548 RID: 9544 RVA: 0x000CCC53 File Offset: 0x000CAE53
		[XmlIgnore]
		public XmlSchemaObjectTable Elements
		{
			get
			{
				if (this.elements == null)
				{
					this.elements = new XmlSchemaObjectTable();
				}
				return this.elements;
			}
		}

		// Token: 0x1700082F RID: 2095
		// (get) Token: 0x06002549 RID: 9545 RVA: 0x000CCC6E File Offset: 0x000CAE6E
		// (set) Token: 0x0600254A RID: 9546 RVA: 0x000CCC76 File Offset: 0x000CAE76
		[XmlAttribute("id", DataType = "ID")]
		public string Id
		{
			get
			{
				return this.id;
			}
			set
			{
				this.id = value;
			}
		}

		// Token: 0x17000830 RID: 2096
		// (get) Token: 0x0600254B RID: 9547 RVA: 0x000CCC7F File Offset: 0x000CAE7F
		// (set) Token: 0x0600254C RID: 9548 RVA: 0x000CCC87 File Offset: 0x000CAE87
		[XmlAnyAttribute]
		public XmlAttribute[] UnhandledAttributes
		{
			get
			{
				return this.moreAttributes;
			}
			set
			{
				this.moreAttributes = value;
			}
		}

		// Token: 0x17000831 RID: 2097
		// (get) Token: 0x0600254D RID: 9549 RVA: 0x000CCC90 File Offset: 0x000CAE90
		[XmlIgnore]
		public XmlSchemaObjectTable Groups
		{
			get
			{
				return this.groups;
			}
		}

		// Token: 0x17000832 RID: 2098
		// (get) Token: 0x0600254E RID: 9550 RVA: 0x000CCC98 File Offset: 0x000CAE98
		[XmlIgnore]
		public XmlSchemaObjectTable Notations
		{
			get
			{
				return this.notations;
			}
		}

		// Token: 0x17000833 RID: 2099
		// (get) Token: 0x0600254F RID: 9551 RVA: 0x000CCCA0 File Offset: 0x000CAEA0
		[XmlIgnore]
		internal XmlSchemaObjectTable IdentityConstraints
		{
			get
			{
				return this.identityConstraints;
			}
		}

		// Token: 0x17000834 RID: 2100
		// (get) Token: 0x06002550 RID: 9552 RVA: 0x000CCCA8 File Offset: 0x000CAEA8
		// (set) Token: 0x06002551 RID: 9553 RVA: 0x000CCCB0 File Offset: 0x000CAEB0
		[XmlIgnore]
		internal Uri BaseUri
		{
			get
			{
				return this.baseUri;
			}
			set
			{
				this.baseUri = value;
			}
		}

		// Token: 0x17000835 RID: 2101
		// (get) Token: 0x06002552 RID: 9554 RVA: 0x000CCCB9 File Offset: 0x000CAEB9
		[XmlIgnore]
		internal int SchemaId
		{
			get
			{
				if (this.schemaId == -1)
				{
					this.schemaId = Interlocked.Increment(ref XmlSchema.globalIdCounter);
				}
				return this.schemaId;
			}
		}

		// Token: 0x17000836 RID: 2102
		// (get) Token: 0x06002553 RID: 9555 RVA: 0x000CCCDA File Offset: 0x000CAEDA
		// (set) Token: 0x06002554 RID: 9556 RVA: 0x000CCCE2 File Offset: 0x000CAEE2
		[XmlIgnore]
		internal bool IsChameleon
		{
			get
			{
				return this.isChameleon;
			}
			set
			{
				this.isChameleon = value;
			}
		}

		// Token: 0x17000837 RID: 2103
		// (get) Token: 0x06002555 RID: 9557 RVA: 0x000CCCEB File Offset: 0x000CAEEB
		[XmlIgnore]
		internal Hashtable Ids
		{
			get
			{
				return this.ids;
			}
		}

		// Token: 0x17000838 RID: 2104
		// (get) Token: 0x06002556 RID: 9558 RVA: 0x000CCCF3 File Offset: 0x000CAEF3
		[XmlIgnore]
		internal XmlDocument Document
		{
			get
			{
				if (this.document == null)
				{
					this.document = new XmlDocument();
				}
				return this.document;
			}
		}

		// Token: 0x17000839 RID: 2105
		// (get) Token: 0x06002557 RID: 9559 RVA: 0x000CCD0E File Offset: 0x000CAF0E
		// (set) Token: 0x06002558 RID: 9560 RVA: 0x000CCD16 File Offset: 0x000CAF16
		[XmlIgnore]
		internal int ErrorCount
		{
			get
			{
				return this.errorCount;
			}
			set
			{
				this.errorCount = value;
			}
		}

		// Token: 0x06002559 RID: 9561 RVA: 0x000CCD20 File Offset: 0x000CAF20
		internal new XmlSchema Clone()
		{
			XmlSchema xmlSchema = new XmlSchema();
			xmlSchema.attributeFormDefault = this.attributeFormDefault;
			xmlSchema.elementFormDefault = this.elementFormDefault;
			xmlSchema.blockDefault = this.blockDefault;
			xmlSchema.finalDefault = this.finalDefault;
			xmlSchema.targetNs = this.targetNs;
			xmlSchema.version = this.version;
			xmlSchema.includes = this.includes;
			xmlSchema.Namespaces = base.Namespaces;
			xmlSchema.items = this.items;
			xmlSchema.BaseUri = this.BaseUri;
			SchemaCollectionCompiler.Cleanup(xmlSchema);
			return xmlSchema;
		}

		// Token: 0x0600255A RID: 9562 RVA: 0x000CCDB4 File Offset: 0x000CAFB4
		internal XmlSchema DeepClone()
		{
			XmlSchema xmlSchema = new XmlSchema();
			xmlSchema.attributeFormDefault = this.attributeFormDefault;
			xmlSchema.elementFormDefault = this.elementFormDefault;
			xmlSchema.blockDefault = this.blockDefault;
			xmlSchema.finalDefault = this.finalDefault;
			xmlSchema.targetNs = this.targetNs;
			xmlSchema.version = this.version;
			xmlSchema.isPreprocessed = this.isPreprocessed;
			for (int i = 0; i < this.items.Count; i++)
			{
				XmlSchemaComplexType xmlSchemaComplexType;
				XmlSchemaObject item;
				XmlSchemaElement xmlSchemaElement;
				XmlSchemaGroup xmlSchemaGroup;
				if ((xmlSchemaComplexType = (this.items[i] as XmlSchemaComplexType)) != null)
				{
					item = xmlSchemaComplexType.Clone(this);
				}
				else if ((xmlSchemaElement = (this.items[i] as XmlSchemaElement)) != null)
				{
					item = xmlSchemaElement.Clone(this);
				}
				else if ((xmlSchemaGroup = (this.items[i] as XmlSchemaGroup)) != null)
				{
					item = xmlSchemaGroup.Clone(this);
				}
				else
				{
					item = this.items[i].Clone();
				}
				xmlSchema.Items.Add(item);
			}
			for (int j = 0; j < this.includes.Count; j++)
			{
				XmlSchemaExternal item2 = (XmlSchemaExternal)this.includes[j].Clone();
				xmlSchema.Includes.Add(item2);
			}
			xmlSchema.Namespaces = base.Namespaces;
			xmlSchema.BaseUri = this.BaseUri;
			return xmlSchema;
		}

		// Token: 0x1700083A RID: 2106
		// (get) Token: 0x0600255B RID: 9563 RVA: 0x000CCF11 File Offset: 0x000CB111
		// (set) Token: 0x0600255C RID: 9564 RVA: 0x000CCF19 File Offset: 0x000CB119
		[XmlIgnore]
		internal override string IdAttribute
		{
			get
			{
				return this.Id;
			}
			set
			{
				this.Id = value;
			}
		}

		// Token: 0x0600255D RID: 9565 RVA: 0x000CCF22 File Offset: 0x000CB122
		internal void SetIsCompiled(bool isCompiled)
		{
			this.isCompiled = isCompiled;
		}

		// Token: 0x0600255E RID: 9566 RVA: 0x000CCF2B File Offset: 0x000CB12B
		internal override void SetUnhandledAttributes(XmlAttribute[] moreAttributes)
		{
			this.moreAttributes = moreAttributes;
		}

		// Token: 0x0600255F RID: 9567 RVA: 0x000CCF34 File Offset: 0x000CB134
		internal override void AddAnnotation(XmlSchemaAnnotation annotation)
		{
			this.items.Add(annotation);
		}

		// Token: 0x1700083B RID: 2107
		// (get) Token: 0x06002560 RID: 9568 RVA: 0x000CCF43 File Offset: 0x000CB143
		internal XmlNameTable NameTable
		{
			get
			{
				if (this.nameTable == null)
				{
					this.nameTable = new NameTable();
				}
				return this.nameTable;
			}
		}

		// Token: 0x1700083C RID: 2108
		// (get) Token: 0x06002561 RID: 9569 RVA: 0x000CCF5E File Offset: 0x000CB15E
		internal ArrayList ImportedSchemas
		{
			get
			{
				if (this.importedSchemas == null)
				{
					this.importedSchemas = new ArrayList();
				}
				return this.importedSchemas;
			}
		}

		// Token: 0x1700083D RID: 2109
		// (get) Token: 0x06002562 RID: 9570 RVA: 0x000CCF79 File Offset: 0x000CB179
		internal ArrayList ImportedNamespaces
		{
			get
			{
				if (this.importedNamespaces == null)
				{
					this.importedNamespaces = new ArrayList();
				}
				return this.importedNamespaces;
			}
		}

		// Token: 0x06002563 RID: 9571 RVA: 0x000CCF94 File Offset: 0x000CB194
		internal void GetExternalSchemasList(IList extList, XmlSchema schema)
		{
			if (extList.Contains(schema))
			{
				return;
			}
			extList.Add(schema);
			for (int i = 0; i < schema.Includes.Count; i++)
			{
				XmlSchemaExternal xmlSchemaExternal = (XmlSchemaExternal)schema.Includes[i];
				if (xmlSchemaExternal.Schema != null)
				{
					this.GetExternalSchemasList(extList, xmlSchemaExternal.Schema);
				}
			}
		}

		// Token: 0x04001044 RID: 4164
		public const string Namespace = "http://www.w3.org/2001/XMLSchema";

		// Token: 0x04001045 RID: 4165
		public const string InstanceNamespace = "http://www.w3.org/2001/XMLSchema-instance";

		// Token: 0x04001046 RID: 4166
		private XmlSchemaForm attributeFormDefault;

		// Token: 0x04001047 RID: 4167
		private XmlSchemaForm elementFormDefault;

		// Token: 0x04001048 RID: 4168
		private XmlSchemaDerivationMethod blockDefault = XmlSchemaDerivationMethod.None;

		// Token: 0x04001049 RID: 4169
		private XmlSchemaDerivationMethod finalDefault = XmlSchemaDerivationMethod.None;

		// Token: 0x0400104A RID: 4170
		private string targetNs;

		// Token: 0x0400104B RID: 4171
		private string version;

		// Token: 0x0400104C RID: 4172
		private XmlSchemaObjectCollection includes = new XmlSchemaObjectCollection();

		// Token: 0x0400104D RID: 4173
		private XmlSchemaObjectCollection items = new XmlSchemaObjectCollection();

		// Token: 0x0400104E RID: 4174
		private string id;

		// Token: 0x0400104F RID: 4175
		private XmlAttribute[] moreAttributes;

		// Token: 0x04001050 RID: 4176
		private bool isCompiled;

		// Token: 0x04001051 RID: 4177
		private bool isCompiledBySet;

		// Token: 0x04001052 RID: 4178
		private bool isPreprocessed;

		// Token: 0x04001053 RID: 4179
		private bool isRedefined;

		// Token: 0x04001054 RID: 4180
		private int errorCount;

		// Token: 0x04001055 RID: 4181
		private XmlSchemaObjectTable attributes;

		// Token: 0x04001056 RID: 4182
		private XmlSchemaObjectTable attributeGroups = new XmlSchemaObjectTable();

		// Token: 0x04001057 RID: 4183
		private XmlSchemaObjectTable elements = new XmlSchemaObjectTable();

		// Token: 0x04001058 RID: 4184
		private XmlSchemaObjectTable types = new XmlSchemaObjectTable();

		// Token: 0x04001059 RID: 4185
		private XmlSchemaObjectTable groups = new XmlSchemaObjectTable();

		// Token: 0x0400105A RID: 4186
		private XmlSchemaObjectTable notations = new XmlSchemaObjectTable();

		// Token: 0x0400105B RID: 4187
		private XmlSchemaObjectTable identityConstraints = new XmlSchemaObjectTable();

		// Token: 0x0400105C RID: 4188
		private static int globalIdCounter = -1;

		// Token: 0x0400105D RID: 4189
		private ArrayList importedSchemas;

		// Token: 0x0400105E RID: 4190
		private ArrayList importedNamespaces;

		// Token: 0x0400105F RID: 4191
		private int schemaId = -1;

		// Token: 0x04001060 RID: 4192
		private Uri baseUri;

		// Token: 0x04001061 RID: 4193
		private bool isChameleon;

		// Token: 0x04001062 RID: 4194
		private Hashtable ids = new Hashtable();

		// Token: 0x04001063 RID: 4195
		private XmlDocument document;

		// Token: 0x04001064 RID: 4196
		private XmlNameTable nameTable;
	}
}
