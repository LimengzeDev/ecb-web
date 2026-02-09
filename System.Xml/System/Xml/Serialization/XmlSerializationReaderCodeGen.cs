using System;
using System.Collections;
using System.Globalization;
using System.IO;
using System.Security;
using System.Xml.Schema;

namespace System.Xml.Serialization
{
	// Token: 0x020001AE RID: 430
	internal class XmlSerializationReaderCodeGen : XmlSerializationCodeGen
	{
		// Token: 0x17000635 RID: 1589
		// (get) Token: 0x06001CD3 RID: 7379 RVA: 0x0008A0B1 File Offset: 0x000882B1
		internal Hashtable Enums
		{
			get
			{
				if (this.enums == null)
				{
					this.enums = new Hashtable();
				}
				return this.enums;
			}
		}

		// Token: 0x06001CD4 RID: 7380 RVA: 0x0008A0CC File Offset: 0x000882CC
		internal XmlSerializationReaderCodeGen(IndentedWriter writer, TypeScope[] scopes, string access, string className) : base(writer, scopes, access, className)
		{
		}

		// Token: 0x06001CD5 RID: 7381 RVA: 0x0008A0F0 File Offset: 0x000882F0
		internal void GenerateBegin()
		{
			base.Writer.Write(base.Access);
			base.Writer.Write(" class ");
			base.Writer.Write(base.ClassName);
			base.Writer.Write(" : ");
			base.Writer.Write(typeof(XmlSerializationReader).FullName);
			base.Writer.WriteLine(" {");
			IndentedWriter writer = base.Writer;
			int indent = writer.Indent;
			writer.Indent = indent + 1;
			foreach (TypeScope typeScope in base.Scopes)
			{
				foreach (object obj in typeScope.TypeMappings)
				{
					TypeMapping typeMapping = (TypeMapping)obj;
					if (typeMapping is StructMapping || typeMapping is EnumMapping || typeMapping is NullableMapping)
					{
						base.MethodNames.Add(typeMapping, this.NextMethodName(typeMapping.TypeDesc.Name));
					}
				}
				base.RaCodeGen.WriteReflectionInit(typeScope);
			}
			foreach (TypeScope typeScope2 in base.Scopes)
			{
				foreach (object obj2 in typeScope2.TypeMappings)
				{
					TypeMapping typeMapping2 = (TypeMapping)obj2;
					if (typeMapping2.IsSoap)
					{
						if (typeMapping2 is StructMapping)
						{
							this.WriteStructMethod((StructMapping)typeMapping2);
						}
						else if (typeMapping2 is EnumMapping)
						{
							this.WriteEnumMethod((EnumMapping)typeMapping2);
						}
						else if (typeMapping2 is NullableMapping)
						{
							this.WriteNullableMethod((NullableMapping)typeMapping2);
						}
					}
				}
			}
		}

		// Token: 0x06001CD6 RID: 7382 RVA: 0x0008A2F4 File Offset: 0x000884F4
		internal override void GenerateMethod(TypeMapping mapping)
		{
			if (base.GeneratedMethods.Contains(mapping))
			{
				return;
			}
			base.GeneratedMethods[mapping] = mapping;
			if (mapping is StructMapping)
			{
				this.WriteStructMethod((StructMapping)mapping);
				return;
			}
			if (mapping is EnumMapping)
			{
				this.WriteEnumMethod((EnumMapping)mapping);
				return;
			}
			if (mapping is NullableMapping)
			{
				this.WriteNullableMethod((NullableMapping)mapping);
			}
		}

		// Token: 0x06001CD7 RID: 7383 RVA: 0x0008A35B File Offset: 0x0008855B
		internal void GenerateEnd()
		{
			this.GenerateEnd(new string[0], new XmlMapping[0], new Type[0]);
		}

		// Token: 0x06001CD8 RID: 7384 RVA: 0x0008A378 File Offset: 0x00088578
		internal void GenerateEnd(string[] methods, XmlMapping[] xmlMappings, Type[] types)
		{
			base.GenerateReferencedMethods();
			this.GenerateInitCallbacksMethod();
			foreach (object obj in this.createMethods.Values)
			{
				XmlSerializationReaderCodeGen.CreateCollectionInfo c = (XmlSerializationReaderCodeGen.CreateCollectionInfo)obj;
				this.WriteCreateCollectionMethod(c);
			}
			base.Writer.WriteLine();
			foreach (object obj2 in this.idNames.Values)
			{
				string s = (string)obj2;
				base.Writer.Write("string ");
				base.Writer.Write(s);
				base.Writer.WriteLine(";");
			}
			base.Writer.WriteLine();
			base.Writer.WriteLine("protected override void InitIDs() {");
			IndentedWriter writer = base.Writer;
			int indent = writer.Indent;
			writer.Indent = indent + 1;
			foreach (object obj3 in this.idNames.Keys)
			{
				string text = (string)obj3;
				string s2 = (string)this.idNames[text];
				base.Writer.Write(s2);
				base.Writer.Write(" = Reader.NameTable.Add(");
				base.WriteQuotedCSharpString(text);
				base.Writer.WriteLine(");");
			}
			IndentedWriter writer2 = base.Writer;
			indent = writer2.Indent;
			writer2.Indent = indent - 1;
			base.Writer.WriteLine("}");
			IndentedWriter writer3 = base.Writer;
			indent = writer3.Indent;
			writer3.Indent = indent - 1;
			base.Writer.WriteLine("}");
		}

		// Token: 0x06001CD9 RID: 7385 RVA: 0x0008A578 File Offset: 0x00088778
		internal string GenerateElement(XmlMapping xmlMapping)
		{
			if (!xmlMapping.IsReadable)
			{
				return null;
			}
			if (!xmlMapping.GenerateSerializer)
			{
				throw new ArgumentException(Res.GetString("XmlInternalError"), "xmlMapping");
			}
			if (xmlMapping is XmlTypeMapping)
			{
				return this.GenerateTypeElement((XmlTypeMapping)xmlMapping);
			}
			if (xmlMapping is XmlMembersMapping)
			{
				return this.GenerateMembersElement((XmlMembersMapping)xmlMapping);
			}
			throw new ArgumentException(Res.GetString("XmlInternalError"), "xmlMapping");
		}

		// Token: 0x06001CDA RID: 7386 RVA: 0x0008A5EC File Offset: 0x000887EC
		private void WriteIsStartTag(string name, string ns)
		{
			base.Writer.Write("if (Reader.IsStartElement(");
			this.WriteID(name);
			base.Writer.Write(", ");
			this.WriteID(ns);
			base.Writer.WriteLine(")) {");
			IndentedWriter writer = base.Writer;
			int indent = writer.Indent;
			writer.Indent = indent + 1;
		}

		// Token: 0x06001CDB RID: 7387 RVA: 0x0008A64C File Offset: 0x0008884C
		private void WriteUnknownNode(string func, string node, ElementAccessor e, bool anyIfs)
		{
			if (anyIfs)
			{
				base.Writer.WriteLine("else {");
				IndentedWriter writer = base.Writer;
				int indent = writer.Indent;
				writer.Indent = indent + 1;
			}
			base.Writer.Write(func);
			base.Writer.Write("(");
			base.Writer.Write(node);
			if (e != null)
			{
				base.Writer.Write(", ");
				string text = (e.Form == XmlSchemaForm.Qualified) ? e.Namespace : "";
				text += ":";
				text += e.Name;
				ReflectionAwareCodeGen.WriteQuotedCSharpString(base.Writer, text);
			}
			base.Writer.WriteLine(");");
			if (anyIfs)
			{
				IndentedWriter writer2 = base.Writer;
				int indent = writer2.Indent;
				writer2.Indent = indent - 1;
				base.Writer.WriteLine("}");
			}
		}

		// Token: 0x06001CDC RID: 7388 RVA: 0x0008A734 File Offset: 0x00088934
		private void GenerateInitCallbacksMethod()
		{
			base.Writer.WriteLine();
			base.Writer.WriteLine("protected override void InitCallbacks() {");
			IndentedWriter writer = base.Writer;
			int indent = writer.Indent;
			writer.Indent = indent + 1;
			string text = this.NextMethodName("Array");
			bool flag = false;
			foreach (TypeScope typeScope in base.Scopes)
			{
				foreach (object obj in typeScope.TypeMappings)
				{
					TypeMapping typeMapping = (TypeMapping)obj;
					if (typeMapping.IsSoap && (typeMapping is StructMapping || typeMapping is EnumMapping || typeMapping is ArrayMapping || typeMapping is NullableMapping) && !typeMapping.TypeDesc.IsRoot)
					{
						string s;
						if (typeMapping is ArrayMapping)
						{
							s = text;
							flag = true;
						}
						else
						{
							s = (string)base.MethodNames[typeMapping];
						}
						base.Writer.Write("AddReadCallback(");
						this.WriteID(typeMapping.TypeName);
						base.Writer.Write(", ");
						this.WriteID(typeMapping.Namespace);
						base.Writer.Write(", ");
						base.Writer.Write(base.RaCodeGen.GetStringForTypeof(typeMapping.TypeDesc.CSharpName, typeMapping.TypeDesc.UseReflection));
						base.Writer.Write(", new ");
						base.Writer.Write(typeof(XmlSerializationReadCallback).FullName);
						base.Writer.Write("(this.");
						base.Writer.Write(s);
						base.Writer.WriteLine("));");
					}
				}
			}
			IndentedWriter writer2 = base.Writer;
			indent = writer2.Indent;
			writer2.Indent = indent - 1;
			base.Writer.WriteLine("}");
			if (flag)
			{
				base.Writer.WriteLine();
				base.Writer.Write("object ");
				base.Writer.Write(text);
				base.Writer.WriteLine("() {");
				IndentedWriter writer3 = base.Writer;
				indent = writer3.Indent;
				writer3.Indent = indent + 1;
				base.Writer.WriteLine("// dummy array method");
				base.Writer.WriteLine("UnknownNode(null);");
				base.Writer.WriteLine("return null;");
				IndentedWriter writer4 = base.Writer;
				indent = writer4.Indent;
				writer4.Indent = indent - 1;
				base.Writer.WriteLine("}");
			}
		}

		// Token: 0x06001CDD RID: 7389 RVA: 0x0008AA08 File Offset: 0x00088C08
		private string GenerateMembersElement(XmlMembersMapping xmlMembersMapping)
		{
			if (xmlMembersMapping.Accessor.IsSoap)
			{
				return this.GenerateEncodedMembersElement(xmlMembersMapping);
			}
			return this.GenerateLiteralMembersElement(xmlMembersMapping);
		}

		// Token: 0x06001CDE RID: 7390 RVA: 0x0008AA28 File Offset: 0x00088C28
		private string GetChoiceIdentifierSource(MemberMapping[] mappings, MemberMapping member)
		{
			string result = null;
			if (member.ChoiceIdentifier != null)
			{
				for (int i = 0; i < mappings.Length; i++)
				{
					if (mappings[i].Name == member.ChoiceIdentifier.MemberName)
					{
						result = "p[" + i.ToString(CultureInfo.InvariantCulture) + "]";
						break;
					}
				}
			}
			return result;
		}

		// Token: 0x06001CDF RID: 7391 RVA: 0x0008AA86 File Offset: 0x00088C86
		private string GetChoiceIdentifierSource(MemberMapping mapping, string parent, TypeDesc parentTypeDesc)
		{
			if (mapping.ChoiceIdentifier == null)
			{
				return "";
			}
			CodeIdentifier.CheckValidIdentifier(mapping.ChoiceIdentifier.MemberName);
			return base.RaCodeGen.GetStringForMember(parent, mapping.ChoiceIdentifier.MemberName, parentTypeDesc);
		}

		// Token: 0x06001CE0 RID: 7392 RVA: 0x0008AAC0 File Offset: 0x00088CC0
		private string GenerateLiteralMembersElement(XmlMembersMapping xmlMembersMapping)
		{
			ElementAccessor accessor = xmlMembersMapping.Accessor;
			MemberMapping[] members = ((MembersMapping)accessor.Mapping).Members;
			bool hasWrapperElement = ((MembersMapping)accessor.Mapping).HasWrapperElement;
			string text = this.NextMethodName(accessor.Name);
			base.Writer.WriteLine();
			base.Writer.Write("public object[] ");
			base.Writer.Write(text);
			base.Writer.WriteLine("() {");
			IndentedWriter writer = base.Writer;
			int indent = writer.Indent;
			writer.Indent = indent + 1;
			base.Writer.WriteLine("Reader.MoveToContent();");
			base.Writer.Write("object[] p = new object[");
			base.Writer.Write(members.Length.ToString(CultureInfo.InvariantCulture));
			base.Writer.WriteLine("];");
			this.InitializeValueTypes("p", members);
			int loopIndex = 0;
			if (hasWrapperElement)
			{
				loopIndex = this.WriteWhileNotLoopStart();
				IndentedWriter writer2 = base.Writer;
				indent = writer2.Indent;
				writer2.Indent = indent + 1;
				this.WriteIsStartTag(accessor.Name, (accessor.Form == XmlSchemaForm.Qualified) ? accessor.Namespace : "");
			}
			XmlSerializationReaderCodeGen.Member anyText = null;
			XmlSerializationReaderCodeGen.Member anyElement = null;
			XmlSerializationReaderCodeGen.Member anyAttribute = null;
			ArrayList arrayList = new ArrayList();
			ArrayList arrayList2 = new ArrayList();
			ArrayList arrayList3 = new ArrayList();
			for (int i = 0; i < members.Length; i++)
			{
				MemberMapping memberMapping = members[i];
				string text2 = "p[" + i.ToString(CultureInfo.InvariantCulture) + "]";
				string arraySource = text2;
				if (memberMapping.Xmlns != null)
				{
					arraySource = string.Concat(new string[]
					{
						"((",
						memberMapping.TypeDesc.CSharpName,
						")",
						text2,
						")"
					});
				}
				string choiceIdentifierSource = this.GetChoiceIdentifierSource(members, memberMapping);
				XmlSerializationReaderCodeGen.Member member = new XmlSerializationReaderCodeGen.Member(this, text2, arraySource, "a", i, memberMapping, choiceIdentifierSource);
				XmlSerializationReaderCodeGen.Member member2 = new XmlSerializationReaderCodeGen.Member(this, text2, null, "a", i, memberMapping, choiceIdentifierSource);
				if (!memberMapping.IsSequence)
				{
					member.ParamsReadSource = "paramsRead[" + i.ToString(CultureInfo.InvariantCulture) + "]";
				}
				if (memberMapping.CheckSpecified == SpecifiedAccessor.ReadWrite)
				{
					string b = memberMapping.Name + "Specified";
					for (int j = 0; j < members.Length; j++)
					{
						if (members[j].Name == b)
						{
							member.CheckSpecifiedSource = "p[" + j.ToString(CultureInfo.InvariantCulture) + "]";
							break;
						}
					}
				}
				bool flag = false;
				if (memberMapping.Text != null)
				{
					anyText = member2;
				}
				if (memberMapping.Attribute != null && memberMapping.Attribute.Any)
				{
					anyAttribute = member2;
				}
				if (memberMapping.Attribute != null || memberMapping.Xmlns != null)
				{
					arrayList3.Add(member);
				}
				else if (memberMapping.Text != null)
				{
					arrayList2.Add(member);
				}
				if (!memberMapping.IsSequence)
				{
					for (int k = 0; k < memberMapping.Elements.Length; k++)
					{
						if (memberMapping.Elements[k].Any && memberMapping.Elements[k].Name.Length == 0)
						{
							anyElement = member2;
							if (memberMapping.Attribute == null && memberMapping.Text == null)
							{
								arrayList2.Add(member2);
							}
							flag = true;
							break;
						}
					}
				}
				if (memberMapping.Attribute != null || memberMapping.Text != null || flag)
				{
					arrayList.Add(member2);
				}
				else if (memberMapping.TypeDesc.IsArrayLike && (memberMapping.Elements.Length != 1 || !(memberMapping.Elements[0].Mapping is ArrayMapping)))
				{
					arrayList.Add(member2);
					arrayList2.Add(member2);
				}
				else
				{
					if (memberMapping.TypeDesc.IsArrayLike && !memberMapping.TypeDesc.IsArray)
					{
						member.ParamsReadSource = null;
					}
					arrayList.Add(member);
				}
			}
			XmlSerializationReaderCodeGen.Member[] array = (XmlSerializationReaderCodeGen.Member[])arrayList.ToArray(typeof(XmlSerializationReaderCodeGen.Member));
			XmlSerializationReaderCodeGen.Member[] members2 = (XmlSerializationReaderCodeGen.Member[])arrayList2.ToArray(typeof(XmlSerializationReaderCodeGen.Member));
			if (array.Length != 0 && array[0].Mapping.IsReturnValue)
			{
				base.Writer.WriteLine("IsReturnValue = true;");
			}
			this.WriteParamsRead(members.Length);
			if (arrayList3.Count > 0)
			{
				XmlSerializationReaderCodeGen.Member[] members3 = (XmlSerializationReaderCodeGen.Member[])arrayList3.ToArray(typeof(XmlSerializationReaderCodeGen.Member));
				this.WriteMemberBegin(members3);
				this.WriteAttributes(members3, anyAttribute, "UnknownNode", "(object)p");
				this.WriteMemberEnd(members3);
				base.Writer.WriteLine("Reader.MoveToElement();");
			}
			this.WriteMemberBegin(members2);
			if (hasWrapperElement)
			{
				base.Writer.WriteLine("if (Reader.IsEmptyElement) { Reader.Skip(); Reader.MoveToContent(); continue; }");
				base.Writer.WriteLine("Reader.ReadStartElement();");
			}
			if (this.IsSequence(array))
			{
				base.Writer.WriteLine("int state = 0;");
			}
			int loopIndex2 = this.WriteWhileNotLoopStart();
			IndentedWriter writer3 = base.Writer;
			indent = writer3.Indent;
			writer3.Indent = indent + 1;
			string text3 = "UnknownNode((object)p, " + this.ExpectedElements(array) + ");";
			this.WriteMemberElements(array, text3, text3, anyElement, anyText, null);
			base.Writer.WriteLine("Reader.MoveToContent();");
			this.WriteWhileLoopEnd(loopIndex2);
			this.WriteMemberEnd(members2);
			if (hasWrapperElement)
			{
				base.Writer.WriteLine("ReadEndElement();");
				IndentedWriter writer4 = base.Writer;
				indent = writer4.Indent;
				writer4.Indent = indent - 1;
				base.Writer.WriteLine("}");
				this.WriteUnknownNode("UnknownNode", "null", accessor, true);
				base.Writer.WriteLine("Reader.MoveToContent();");
				this.WriteWhileLoopEnd(loopIndex);
			}
			base.Writer.WriteLine("return p;");
			IndentedWriter writer5 = base.Writer;
			indent = writer5.Indent;
			writer5.Indent = indent - 1;
			base.Writer.WriteLine("}");
			return text;
		}

		// Token: 0x06001CE1 RID: 7393 RVA: 0x0008B0B8 File Offset: 0x000892B8
		private void InitializeValueTypes(string arrayName, MemberMapping[] mappings)
		{
			for (int i = 0; i < mappings.Length; i++)
			{
				if (mappings[i].TypeDesc.IsValueType)
				{
					base.Writer.Write(arrayName);
					base.Writer.Write("[");
					base.Writer.Write(i.ToString(CultureInfo.InvariantCulture));
					base.Writer.Write("] = ");
					if (mappings[i].TypeDesc.IsOptionalValue && mappings[i].TypeDesc.BaseTypeDesc.UseReflection)
					{
						base.Writer.Write("null");
					}
					else
					{
						base.Writer.Write(base.RaCodeGen.GetStringForCreateInstance(mappings[i].TypeDesc.CSharpName, mappings[i].TypeDesc.UseReflection, false, false));
					}
					base.Writer.WriteLine(";");
				}
			}
		}

		// Token: 0x06001CE2 RID: 7394 RVA: 0x0008B1A8 File Offset: 0x000893A8
		private string GenerateEncodedMembersElement(XmlMembersMapping xmlMembersMapping)
		{
			ElementAccessor accessor = xmlMembersMapping.Accessor;
			MembersMapping membersMapping = (MembersMapping)accessor.Mapping;
			MemberMapping[] members = membersMapping.Members;
			bool hasWrapperElement = membersMapping.HasWrapperElement;
			bool writeAccessors = membersMapping.WriteAccessors;
			string text = this.NextMethodName(accessor.Name);
			base.Writer.WriteLine();
			base.Writer.Write("public object[] ");
			base.Writer.Write(text);
			base.Writer.WriteLine("() {");
			IndentedWriter writer = base.Writer;
			int indent = writer.Indent;
			writer.Indent = indent + 1;
			base.Writer.WriteLine("Reader.MoveToContent();");
			base.Writer.Write("object[] p = new object[");
			base.Writer.Write(members.Length.ToString(CultureInfo.InvariantCulture));
			base.Writer.WriteLine("];");
			this.InitializeValueTypes("p", members);
			if (hasWrapperElement)
			{
				this.WriteReadNonRoots();
				if (membersMapping.ValidateRpcWrapperElement)
				{
					base.Writer.Write("if (!");
					this.WriteXmlNodeEqual("Reader", accessor.Name, (accessor.Form == XmlSchemaForm.Qualified) ? accessor.Namespace : "");
					base.Writer.WriteLine(") throw CreateUnknownNodeException();");
				}
				base.Writer.WriteLine("bool isEmptyWrapper = Reader.IsEmptyElement;");
				base.Writer.WriteLine("Reader.ReadStartElement();");
			}
			XmlSerializationReaderCodeGen.Member[] array = new XmlSerializationReaderCodeGen.Member[members.Length];
			for (int i = 0; i < members.Length; i++)
			{
				MemberMapping memberMapping = members[i];
				string text2 = "p[" + i.ToString(CultureInfo.InvariantCulture) + "]";
				string arraySource = text2;
				if (memberMapping.Xmlns != null)
				{
					arraySource = string.Concat(new string[]
					{
						"((",
						memberMapping.TypeDesc.CSharpName,
						")",
						text2,
						")"
					});
				}
				XmlSerializationReaderCodeGen.Member member = new XmlSerializationReaderCodeGen.Member(this, text2, arraySource, "a", i, memberMapping);
				if (!memberMapping.IsSequence)
				{
					member.ParamsReadSource = "paramsRead[" + i.ToString(CultureInfo.InvariantCulture) + "]";
				}
				array[i] = member;
				if (memberMapping.CheckSpecified == SpecifiedAccessor.ReadWrite)
				{
					string b = memberMapping.Name + "Specified";
					for (int j = 0; j < members.Length; j++)
					{
						if (members[j].Name == b)
						{
							member.CheckSpecifiedSource = "p[" + j.ToString(CultureInfo.InvariantCulture) + "]";
							break;
						}
					}
				}
			}
			string fixupMethodName = "fixup_" + text;
			bool flag = this.WriteMemberFixupBegin(array, fixupMethodName, "p");
			if (array.Length != 0 && array[0].Mapping.IsReturnValue)
			{
				base.Writer.WriteLine("IsReturnValue = true;");
			}
			string text3 = (!hasWrapperElement && !writeAccessors) ? "hrefList" : null;
			if (text3 != null)
			{
				this.WriteInitCheckTypeHrefList(text3);
			}
			this.WriteParamsRead(members.Length);
			int loopIndex = this.WriteWhileNotLoopStart();
			IndentedWriter writer2 = base.Writer;
			indent = writer2.Indent;
			writer2.Indent = indent + 1;
			string elementElseString = (text3 == null) ? "UnknownNode((object)p);" : "if (Reader.GetAttribute(\"id\", null) != null) { ReadReferencedElement(); } else { UnknownNode((object)p); }";
			this.WriteMemberElements(array, elementElseString, "UnknownNode((object)p);", null, null, text3);
			base.Writer.WriteLine("Reader.MoveToContent();");
			this.WriteWhileLoopEnd(loopIndex);
			if (hasWrapperElement)
			{
				base.Writer.WriteLine("if (!isEmptyWrapper) ReadEndElement();");
			}
			if (text3 != null)
			{
				this.WriteHandleHrefList(array, text3);
			}
			base.Writer.WriteLine("ReadReferencedElements();");
			base.Writer.WriteLine("return p;");
			IndentedWriter writer3 = base.Writer;
			indent = writer3.Indent;
			writer3.Indent = indent - 1;
			base.Writer.WriteLine("}");
			if (flag)
			{
				this.WriteFixupMethod(fixupMethodName, array, "object[]", false, false, "p");
			}
			return text;
		}

		// Token: 0x06001CE3 RID: 7395 RVA: 0x0008B58C File Offset: 0x0008978C
		private void WriteCreateCollection(TypeDesc td, string source)
		{
			bool useReflection = td.UseReflection;
			string text = ((td.ArrayElementTypeDesc == null) ? "object" : td.ArrayElementTypeDesc.CSharpName) + "[]";
			bool flag = td.ArrayElementTypeDesc != null && td.ArrayElementTypeDesc.UseReflection;
			if (flag)
			{
				text = typeof(Array).FullName;
			}
			base.Writer.Write(text);
			base.Writer.Write(" ");
			base.Writer.Write("ci =");
			base.Writer.Write("(" + text + ")");
			base.Writer.Write(source);
			base.Writer.WriteLine(";");
			base.Writer.WriteLine("for (int i = 0; i < ci.Length; i++) {");
			IndentedWriter writer = base.Writer;
			int indent = writer.Indent;
			writer.Indent = indent + 1;
			base.Writer.Write(base.RaCodeGen.GetStringForMethod("c", td.CSharpName, "Add", useReflection));
			if (!flag)
			{
				base.Writer.Write("ci[i]");
			}
			else
			{
				base.Writer.Write(base.RaCodeGen.GetReflectionVariable(typeof(Array).FullName, "0") + "[ci , i]");
			}
			if (useReflection)
			{
				base.Writer.WriteLine("}");
			}
			base.Writer.WriteLine(");");
			IndentedWriter writer2 = base.Writer;
			indent = writer2.Indent;
			writer2.Indent = indent - 1;
			base.Writer.WriteLine("}");
		}

		// Token: 0x06001CE4 RID: 7396 RVA: 0x0008B730 File Offset: 0x00089930
		private string GenerateTypeElement(XmlTypeMapping xmlTypeMapping)
		{
			ElementAccessor accessor = xmlTypeMapping.Accessor;
			TypeMapping mapping = accessor.Mapping;
			string text = this.NextMethodName(accessor.Name);
			base.Writer.WriteLine();
			base.Writer.Write("public object ");
			base.Writer.Write(text);
			base.Writer.WriteLine("() {");
			IndentedWriter writer = base.Writer;
			int indent = writer.Indent;
			writer.Indent = indent + 1;
			base.Writer.WriteLine("object o = null;");
			XmlSerializationReaderCodeGen.Member[] array = new XmlSerializationReaderCodeGen.Member[]
			{
				new XmlSerializationReaderCodeGen.Member(this, "o", "o", "a", 0, new MemberMapping
				{
					TypeDesc = mapping.TypeDesc,
					Elements = new ElementAccessor[]
					{
						accessor
					}
				})
			};
			base.Writer.WriteLine("Reader.MoveToContent();");
			string elseString = "UnknownNode(null, " + this.ExpectedElements(array) + ");";
			this.WriteMemberElements(array, "throw CreateUnknownNodeException();", elseString, accessor.Any ? array[0] : null, null, null);
			if (accessor.IsSoap)
			{
				base.Writer.WriteLine("Referenced(o);");
				base.Writer.WriteLine("ReadReferencedElements();");
			}
			base.Writer.WriteLine("return (object)o;");
			IndentedWriter writer2 = base.Writer;
			indent = writer2.Indent;
			writer2.Indent = indent - 1;
			base.Writer.WriteLine("}");
			return text;
		}

		// Token: 0x06001CE5 RID: 7397 RVA: 0x0008B8A4 File Offset: 0x00089AA4
		private string NextMethodName(string name)
		{
			string str = "Read";
			int nextMethodNumber = base.NextMethodNumber + 1;
			base.NextMethodNumber = nextMethodNumber;
			return str + nextMethodNumber.ToString(CultureInfo.InvariantCulture) + "_" + CodeIdentifier.MakeValidInternal(name);
		}

		// Token: 0x06001CE6 RID: 7398 RVA: 0x0008B8E4 File Offset: 0x00089AE4
		private string NextIdName(string name)
		{
			string str = "id";
			int num = this.nextIdNumber + 1;
			this.nextIdNumber = num;
			return str + num.ToString(CultureInfo.InvariantCulture) + "_" + CodeIdentifier.MakeValidInternal(name);
		}

		// Token: 0x06001CE7 RID: 7399 RVA: 0x0008B924 File Offset: 0x00089B24
		private void WritePrimitive(TypeMapping mapping, string source)
		{
			if (mapping is EnumMapping)
			{
				string text = base.ReferenceMapping(mapping);
				if (text == null)
				{
					throw new InvalidOperationException(Res.GetString("XmlMissingMethodEnum", new object[]
					{
						mapping.TypeDesc.Name
					}));
				}
				if (mapping.IsSoap)
				{
					base.Writer.Write("(");
					base.Writer.Write(mapping.TypeDesc.CSharpName);
					base.Writer.Write(")");
				}
				base.Writer.Write(text);
				base.Writer.Write("(");
				if (!mapping.IsSoap)
				{
					base.Writer.Write(source);
				}
				base.Writer.Write(")");
				return;
			}
			else
			{
				if (mapping.TypeDesc == base.StringTypeDesc)
				{
					base.Writer.Write(source);
					return;
				}
				if (!(mapping.TypeDesc.FormatterName == "String"))
				{
					if (!mapping.TypeDesc.HasCustomFormatter)
					{
						base.Writer.Write(typeof(XmlConvert).FullName);
						base.Writer.Write(".");
					}
					base.Writer.Write("To");
					base.Writer.Write(mapping.TypeDesc.FormatterName);
					base.Writer.Write("(");
					base.Writer.Write(source);
					base.Writer.Write(")");
					return;
				}
				if (mapping.TypeDesc.CollapseWhitespace)
				{
					base.Writer.Write("CollapseWhitespace(");
					base.Writer.Write(source);
					base.Writer.Write(")");
					return;
				}
				base.Writer.Write(source);
				return;
			}
		}

		// Token: 0x06001CE8 RID: 7400 RVA: 0x0008BAEC File Offset: 0x00089CEC
		private string MakeUnique(EnumMapping mapping, string name)
		{
			string text = name;
			object obj = this.Enums[text];
			if (obj != null)
			{
				if (obj == mapping)
				{
					return null;
				}
				int num = 0;
				while (obj != null)
				{
					num++;
					text = name + num.ToString(CultureInfo.InvariantCulture);
					obj = this.Enums[text];
				}
			}
			this.Enums.Add(text, mapping);
			return text;
		}

		// Token: 0x06001CE9 RID: 7401 RVA: 0x0008BB4C File Offset: 0x00089D4C
		private string WriteHashtable(EnumMapping mapping, string typeName)
		{
			CodeIdentifier.CheckValidIdentifier(typeName);
			string text = this.MakeUnique(mapping, typeName + "Values");
			if (text == null)
			{
				return CodeIdentifier.GetCSharpName(typeName);
			}
			string s = this.MakeUnique(mapping, "_" + text);
			text = CodeIdentifier.GetCSharpName(text);
			base.Writer.WriteLine();
			base.Writer.Write(typeof(Hashtable).FullName);
			base.Writer.Write(" ");
			base.Writer.Write(s);
			base.Writer.WriteLine(";");
			base.Writer.WriteLine();
			base.Writer.Write("internal ");
			base.Writer.Write(typeof(Hashtable).FullName);
			base.Writer.Write(" ");
			base.Writer.Write(text);
			base.Writer.WriteLine(" {");
			IndentedWriter writer = base.Writer;
			int indent = writer.Indent;
			writer.Indent = indent + 1;
			base.Writer.WriteLine("get {");
			IndentedWriter writer2 = base.Writer;
			indent = writer2.Indent;
			writer2.Indent = indent + 1;
			base.Writer.Write("if ((object)");
			base.Writer.Write(s);
			base.Writer.WriteLine(" == null) {");
			IndentedWriter writer3 = base.Writer;
			indent = writer3.Indent;
			writer3.Indent = indent + 1;
			base.Writer.Write(typeof(Hashtable).FullName);
			base.Writer.Write(" h = new ");
			base.Writer.Write(typeof(Hashtable).FullName);
			base.Writer.WriteLine("();");
			ConstantMapping[] constants = mapping.Constants;
			for (int i = 0; i < constants.Length; i++)
			{
				base.Writer.Write("h.Add(");
				base.WriteQuotedCSharpString(constants[i].XmlName);
				if (!mapping.TypeDesc.UseReflection)
				{
					base.Writer.Write(", (long)");
					base.Writer.Write(mapping.TypeDesc.CSharpName);
					base.Writer.Write(".@");
					CodeIdentifier.CheckValidIdentifier(constants[i].Name);
					base.Writer.Write(constants[i].Name);
				}
				else
				{
					base.Writer.Write(", ");
					base.Writer.Write(constants[i].Value.ToString(CultureInfo.InvariantCulture) + "L");
				}
				base.Writer.WriteLine(");");
			}
			base.Writer.Write(s);
			base.Writer.WriteLine(" = h;");
			IndentedWriter writer4 = base.Writer;
			indent = writer4.Indent;
			writer4.Indent = indent - 1;
			base.Writer.WriteLine("}");
			base.Writer.Write("return ");
			base.Writer.Write(s);
			base.Writer.WriteLine(";");
			IndentedWriter writer5 = base.Writer;
			indent = writer5.Indent;
			writer5.Indent = indent - 1;
			base.Writer.WriteLine("}");
			IndentedWriter writer6 = base.Writer;
			indent = writer6.Indent;
			writer6.Indent = indent - 1;
			base.Writer.WriteLine("}");
			return text;
		}

		// Token: 0x06001CEA RID: 7402 RVA: 0x0008BEC0 File Offset: 0x0008A0C0
		private void WriteEnumMethod(EnumMapping mapping)
		{
			string s = null;
			if (mapping.IsFlags)
			{
				s = this.WriteHashtable(mapping, mapping.TypeDesc.Name);
			}
			string s2 = (string)base.MethodNames[mapping];
			base.Writer.WriteLine();
			bool useReflection = mapping.TypeDesc.UseReflection;
			string csharpName = mapping.TypeDesc.CSharpName;
			int indent;
			if (mapping.IsSoap)
			{
				base.Writer.Write("object");
				base.Writer.Write(" ");
				base.Writer.Write(s2);
				base.Writer.WriteLine("() {");
				IndentedWriter writer = base.Writer;
				indent = writer.Indent;
				writer.Indent = indent + 1;
				base.Writer.WriteLine("string s = Reader.ReadElementString();");
			}
			else
			{
				base.Writer.Write(useReflection ? "object" : csharpName);
				base.Writer.Write(" ");
				base.Writer.Write(s2);
				base.Writer.WriteLine("(string s) {");
				IndentedWriter writer2 = base.Writer;
				indent = writer2.Indent;
				writer2.Indent = indent + 1;
			}
			ConstantMapping[] constants = mapping.Constants;
			if (mapping.IsFlags)
			{
				if (useReflection)
				{
					base.Writer.Write("return ");
					base.Writer.Write(typeof(Enum).FullName);
					base.Writer.Write(".ToObject(");
					base.Writer.Write(base.RaCodeGen.GetStringForTypeof(csharpName, useReflection));
					base.Writer.Write(", ToEnum(s, ");
					base.Writer.Write(s);
					base.Writer.Write(", ");
					base.WriteQuotedCSharpString(csharpName);
					base.Writer.WriteLine("));");
				}
				else
				{
					base.Writer.Write("return (");
					base.Writer.Write(csharpName);
					base.Writer.Write(")ToEnum(s, ");
					base.Writer.Write(s);
					base.Writer.Write(", ");
					base.WriteQuotedCSharpString(csharpName);
					base.Writer.WriteLine(");");
				}
			}
			else
			{
				base.Writer.WriteLine("switch (s) {");
				IndentedWriter writer3 = base.Writer;
				indent = writer3.Indent;
				writer3.Indent = indent + 1;
				Hashtable hashtable = new Hashtable();
				foreach (ConstantMapping constantMapping in constants)
				{
					CodeIdentifier.CheckValidIdentifier(constantMapping.Name);
					if (hashtable[constantMapping.XmlName] == null)
					{
						base.Writer.Write("case ");
						base.WriteQuotedCSharpString(constantMapping.XmlName);
						base.Writer.Write(": return ");
						base.Writer.Write(base.RaCodeGen.GetStringForEnumMember(csharpName, constantMapping.Name, useReflection));
						base.Writer.WriteLine(";");
						hashtable[constantMapping.XmlName] = constantMapping.XmlName;
					}
				}
				base.Writer.Write("default: throw CreateUnknownConstantException(s, ");
				base.Writer.Write(base.RaCodeGen.GetStringForTypeof(csharpName, useReflection));
				base.Writer.WriteLine(");");
				IndentedWriter writer4 = base.Writer;
				indent = writer4.Indent;
				writer4.Indent = indent - 1;
				base.Writer.WriteLine("}");
			}
			IndentedWriter writer5 = base.Writer;
			indent = writer5.Indent;
			writer5.Indent = indent - 1;
			base.Writer.WriteLine("}");
		}

		// Token: 0x06001CEB RID: 7403 RVA: 0x0008C260 File Offset: 0x0008A460
		private void WriteDerivedTypes(StructMapping mapping, bool isTypedReturn, string returnTypeName)
		{
			for (StructMapping structMapping = mapping.DerivedMappings; structMapping != null; structMapping = structMapping.NextDerivedMapping)
			{
				base.Writer.Write("else if (");
				this.WriteQNameEqual("xsiType", structMapping.TypeName, structMapping.Namespace);
				base.Writer.WriteLine(")");
				IndentedWriter writer = base.Writer;
				int indent = writer.Indent;
				writer.Indent = indent + 1;
				string s = base.ReferenceMapping(structMapping);
				base.Writer.Write("return ");
				if (structMapping.TypeDesc.UseReflection && isTypedReturn)
				{
					base.Writer.Write("(" + returnTypeName + ")");
				}
				base.Writer.Write(s);
				base.Writer.Write("(");
				if (structMapping.TypeDesc.IsNullable)
				{
					base.Writer.Write("isNullable, ");
				}
				base.Writer.WriteLine("false);");
				IndentedWriter writer2 = base.Writer;
				indent = writer2.Indent;
				writer2.Indent = indent - 1;
				this.WriteDerivedTypes(structMapping, isTypedReturn, returnTypeName);
			}
		}

		// Token: 0x06001CEC RID: 7404 RVA: 0x0008C37C File Offset: 0x0008A57C
		private void WriteEnumAndArrayTypes()
		{
			foreach (TypeScope typeScope in base.Scopes)
			{
				foreach (object obj in typeScope.TypeMappings)
				{
					Mapping mapping = (Mapping)obj;
					if (!mapping.IsSoap)
					{
						if (mapping is EnumMapping)
						{
							EnumMapping enumMapping = (EnumMapping)mapping;
							base.Writer.Write("else if (");
							this.WriteQNameEqual("xsiType", enumMapping.TypeName, enumMapping.Namespace);
							base.Writer.WriteLine(") {");
							IndentedWriter writer = base.Writer;
							int indent = writer.Indent;
							writer.Indent = indent + 1;
							base.Writer.WriteLine("Reader.ReadStartElement();");
							string s = base.ReferenceMapping(enumMapping);
							base.Writer.Write("object e = ");
							base.Writer.Write(s);
							base.Writer.WriteLine("(CollapseWhitespace(Reader.ReadString()));");
							base.Writer.WriteLine("ReadEndElement();");
							base.Writer.WriteLine("return e;");
							IndentedWriter writer2 = base.Writer;
							indent = writer2.Indent;
							writer2.Indent = indent - 1;
							base.Writer.WriteLine("}");
						}
						else if (mapping is ArrayMapping)
						{
							ArrayMapping arrayMapping = (ArrayMapping)mapping;
							if (arrayMapping.TypeDesc.HasDefaultConstructor)
							{
								base.Writer.Write("else if (");
								this.WriteQNameEqual("xsiType", arrayMapping.TypeName, arrayMapping.Namespace);
								base.Writer.WriteLine(") {");
								IndentedWriter writer3 = base.Writer;
								int indent = writer3.Indent;
								writer3.Indent = indent + 1;
								XmlSerializationReaderCodeGen.Member member = new XmlSerializationReaderCodeGen.Member(this, "a", "z", 0, new MemberMapping
								{
									TypeDesc = arrayMapping.TypeDesc,
									Elements = arrayMapping.Elements
								});
								TypeDesc typeDesc = arrayMapping.TypeDesc;
								string csharpName = arrayMapping.TypeDesc.CSharpName;
								if (typeDesc.UseReflection)
								{
									if (typeDesc.IsArray)
									{
										base.Writer.Write(typeof(Array).FullName);
									}
									else
									{
										base.Writer.Write("object");
									}
								}
								else
								{
									base.Writer.Write(csharpName);
								}
								base.Writer.Write(" a = ");
								if (arrayMapping.TypeDesc.IsValueType)
								{
									base.Writer.Write(base.RaCodeGen.GetStringForCreateInstance(csharpName, typeDesc.UseReflection, false, false));
									base.Writer.WriteLine(";");
								}
								else
								{
									base.Writer.WriteLine("null;");
								}
								this.WriteArray(member.Source, member.ArrayName, arrayMapping, false, false, -1);
								base.Writer.WriteLine("return a;");
								IndentedWriter writer4 = base.Writer;
								indent = writer4.Indent;
								writer4.Indent = indent - 1;
								base.Writer.WriteLine("}");
							}
						}
					}
				}
			}
		}

		// Token: 0x06001CED RID: 7405 RVA: 0x0008C6CC File Offset: 0x0008A8CC
		private void WriteNullableMethod(NullableMapping nullableMapping)
		{
			string s = (string)base.MethodNames[nullableMapping];
			bool useReflection = nullableMapping.BaseMapping.TypeDesc.UseReflection;
			string s2 = useReflection ? "object" : nullableMapping.TypeDesc.CSharpName;
			base.Writer.WriteLine();
			base.Writer.Write(s2);
			base.Writer.Write(" ");
			base.Writer.Write(s);
			base.Writer.WriteLine("(bool checkType) {");
			IndentedWriter writer = base.Writer;
			int indent = writer.Indent;
			writer.Indent = indent + 1;
			base.Writer.Write(s2);
			base.Writer.Write(" o = ");
			if (useReflection)
			{
				base.Writer.Write("null");
			}
			else
			{
				base.Writer.Write("default(");
				base.Writer.Write(s2);
				base.Writer.Write(")");
			}
			base.Writer.WriteLine(";");
			base.Writer.WriteLine("if (ReadNull())");
			IndentedWriter writer2 = base.Writer;
			indent = writer2.Indent;
			writer2.Indent = indent + 1;
			base.Writer.WriteLine("return o;");
			IndentedWriter writer3 = base.Writer;
			indent = writer3.Indent;
			writer3.Indent = indent - 1;
			this.WriteElement("o", null, null, new ElementAccessor
			{
				Mapping = nullableMapping.BaseMapping,
				Any = false,
				IsNullable = nullableMapping.BaseMapping.TypeDesc.IsNullable
			}, null, null, false, false, -1, -1);
			base.Writer.WriteLine("return o;");
			IndentedWriter writer4 = base.Writer;
			indent = writer4.Indent;
			writer4.Indent = indent - 1;
			base.Writer.WriteLine("}");
		}

		// Token: 0x06001CEE RID: 7406 RVA: 0x0008C8A1 File Offset: 0x0008AAA1
		private void WriteStructMethod(StructMapping structMapping)
		{
			if (structMapping.IsSoap)
			{
				this.WriteEncodedStructMethod(structMapping);
				return;
			}
			this.WriteLiteralStructMethod(structMapping);
		}

		// Token: 0x06001CEF RID: 7407 RVA: 0x0008C8BC File Offset: 0x0008AABC
		private void WriteLiteralStructMethod(StructMapping structMapping)
		{
			string s = (string)base.MethodNames[structMapping];
			bool useReflection = structMapping.TypeDesc.UseReflection;
			string text = useReflection ? "object" : structMapping.TypeDesc.CSharpName;
			base.Writer.WriteLine();
			base.Writer.Write(text);
			base.Writer.Write(" ");
			base.Writer.Write(s);
			base.Writer.Write("(");
			if (structMapping.TypeDesc.IsNullable)
			{
				base.Writer.Write("bool isNullable, ");
			}
			base.Writer.WriteLine("bool checkType) {");
			IndentedWriter writer = base.Writer;
			int indent = writer.Indent;
			writer.Indent = indent + 1;
			base.Writer.Write(typeof(XmlQualifiedName).FullName);
			base.Writer.WriteLine(" xsiType = checkType ? GetXsiType() : null;");
			base.Writer.WriteLine("bool isNull = false;");
			if (structMapping.TypeDesc.IsNullable)
			{
				base.Writer.WriteLine("if (isNullable) isNull = ReadNull();");
			}
			base.Writer.WriteLine("if (checkType) {");
			if (structMapping.TypeDesc.IsRoot)
			{
				IndentedWriter writer2 = base.Writer;
				indent = writer2.Indent;
				writer2.Indent = indent + 1;
				base.Writer.WriteLine("if (isNull) {");
				IndentedWriter writer3 = base.Writer;
				indent = writer3.Indent;
				writer3.Indent = indent + 1;
				base.Writer.WriteLine("if (xsiType != null) return (" + text + ")ReadTypedNull(xsiType);");
				base.Writer.Write("else return ");
				if (structMapping.TypeDesc.IsValueType)
				{
					base.Writer.Write(base.RaCodeGen.GetStringForCreateInstance(structMapping.TypeDesc.CSharpName, useReflection, false, false));
					base.Writer.WriteLine(";");
				}
				else
				{
					base.Writer.WriteLine("null;");
				}
				IndentedWriter writer4 = base.Writer;
				indent = writer4.Indent;
				writer4.Indent = indent - 1;
				base.Writer.WriteLine("}");
			}
			base.Writer.Write("if (xsiType == null");
			if (!structMapping.TypeDesc.IsRoot)
			{
				base.Writer.Write(" || ");
				this.WriteQNameEqual("xsiType", structMapping.TypeName, structMapping.Namespace);
			}
			base.Writer.WriteLine(") {");
			if (structMapping.TypeDesc.IsRoot)
			{
				IndentedWriter writer5 = base.Writer;
				indent = writer5.Indent;
				writer5.Indent = indent + 1;
				base.Writer.WriteLine("return ReadTypedPrimitive(new System.Xml.XmlQualifiedName(\"anyType\", \"http://www.w3.org/2001/XMLSchema\"));");
				IndentedWriter writer6 = base.Writer;
				indent = writer6.Indent;
				writer6.Indent = indent - 1;
			}
			base.Writer.WriteLine("}");
			this.WriteDerivedTypes(structMapping, !useReflection && !structMapping.TypeDesc.IsRoot, text);
			if (structMapping.TypeDesc.IsRoot)
			{
				this.WriteEnumAndArrayTypes();
			}
			base.Writer.WriteLine("else");
			IndentedWriter writer7 = base.Writer;
			indent = writer7.Indent;
			writer7.Indent = indent + 1;
			if (structMapping.TypeDesc.IsRoot)
			{
				base.Writer.Write("return ReadTypedPrimitive((");
			}
			else
			{
				base.Writer.Write("throw CreateUnknownTypeException((");
			}
			base.Writer.Write(typeof(XmlQualifiedName).FullName);
			base.Writer.WriteLine(")xsiType);");
			IndentedWriter writer8 = base.Writer;
			indent = writer8.Indent;
			writer8.Indent = indent - 1;
			base.Writer.WriteLine("}");
			if (structMapping.TypeDesc.IsNullable)
			{
				base.Writer.WriteLine("if (isNull) return null;");
			}
			if (structMapping.TypeDesc.IsAbstract)
			{
				base.Writer.Write("throw CreateAbstractTypeException(");
				base.WriteQuotedCSharpString(structMapping.TypeName);
				base.Writer.Write(", ");
				base.WriteQuotedCSharpString(structMapping.Namespace);
				base.Writer.WriteLine(");");
			}
			else
			{
				if (structMapping.TypeDesc.Type != null && typeof(XmlSchemaObject).IsAssignableFrom(structMapping.TypeDesc.Type))
				{
					base.Writer.WriteLine("DecodeName = false;");
				}
				this.WriteCreateMapping(structMapping, "o");
				MemberMapping[] settableMembers = TypeScope.GetSettableMembers(structMapping);
				XmlSerializationReaderCodeGen.Member member = null;
				XmlSerializationReaderCodeGen.Member member2 = null;
				XmlSerializationReaderCodeGen.Member member3 = null;
				bool flag = structMapping.HasExplicitSequence();
				ArrayList arrayList = new ArrayList(settableMembers.Length);
				ArrayList arrayList2 = new ArrayList(settableMembers.Length);
				ArrayList arrayList3 = new ArrayList(settableMembers.Length);
				for (int i = 0; i < settableMembers.Length; i++)
				{
					MemberMapping memberMapping = settableMembers[i];
					CodeIdentifier.CheckValidIdentifier(memberMapping.Name);
					string stringForMember = base.RaCodeGen.GetStringForMember("o", memberMapping.Name, structMapping.TypeDesc);
					XmlSerializationReaderCodeGen.Member member4 = new XmlSerializationReaderCodeGen.Member(this, stringForMember, "a", i, memberMapping, this.GetChoiceIdentifierSource(memberMapping, "o", structMapping.TypeDesc));
					if (!memberMapping.IsSequence)
					{
						member4.ParamsReadSource = "paramsRead[" + i.ToString(CultureInfo.InvariantCulture) + "]";
					}
					member4.IsNullable = memberMapping.TypeDesc.IsNullable;
					if (memberMapping.CheckSpecified == SpecifiedAccessor.ReadWrite)
					{
						member4.CheckSpecifiedSource = base.RaCodeGen.GetStringForMember("o", memberMapping.Name + "Specified", structMapping.TypeDesc);
					}
					if (memberMapping.Text != null)
					{
						member = member4;
					}
					if (memberMapping.Attribute != null && memberMapping.Attribute.Any)
					{
						member3 = member4;
					}
					if (!flag)
					{
						for (int j = 0; j < memberMapping.Elements.Length; j++)
						{
							if (memberMapping.Elements[j].Any && (memberMapping.Elements[j].Name == null || memberMapping.Elements[j].Name.Length == 0))
							{
								member2 = member4;
								break;
							}
						}
					}
					else if (memberMapping.IsParticle && !memberMapping.IsSequence)
					{
						StructMapping structMapping2;
						structMapping.FindDeclaringMapping(memberMapping, out structMapping2, structMapping.TypeName);
						throw new InvalidOperationException(Res.GetString("XmlSequenceHierarchy", new object[]
						{
							structMapping.TypeDesc.FullName,
							memberMapping.Name,
							structMapping2.TypeDesc.FullName,
							"Order"
						}));
					}
					if (memberMapping.Attribute == null && memberMapping.Elements.Length == 1 && memberMapping.Elements[0].Mapping is ArrayMapping)
					{
						arrayList3.Add(new XmlSerializationReaderCodeGen.Member(this, stringForMember, stringForMember, "a", i, memberMapping, this.GetChoiceIdentifierSource(memberMapping, "o", structMapping.TypeDesc))
						{
							CheckSpecifiedSource = member4.CheckSpecifiedSource
						});
					}
					else
					{
						arrayList3.Add(member4);
					}
					if (memberMapping.TypeDesc.IsArrayLike)
					{
						arrayList.Add(member4);
						if (memberMapping.TypeDesc.IsArrayLike && (memberMapping.Elements.Length != 1 || !(memberMapping.Elements[0].Mapping is ArrayMapping)))
						{
							member4.ParamsReadSource = null;
							if (member4 != member && member4 != member2)
							{
								arrayList2.Add(member4);
							}
						}
						else if (!memberMapping.TypeDesc.IsArray)
						{
							member4.ParamsReadSource = null;
						}
					}
				}
				if (member2 != null)
				{
					arrayList2.Add(member2);
				}
				if (member != null && member != member2)
				{
					arrayList2.Add(member);
				}
				XmlSerializationReaderCodeGen.Member[] members = (XmlSerializationReaderCodeGen.Member[])arrayList.ToArray(typeof(XmlSerializationReaderCodeGen.Member));
				XmlSerializationReaderCodeGen.Member[] members2 = (XmlSerializationReaderCodeGen.Member[])arrayList2.ToArray(typeof(XmlSerializationReaderCodeGen.Member));
				XmlSerializationReaderCodeGen.Member[] members3 = (XmlSerializationReaderCodeGen.Member[])arrayList3.ToArray(typeof(XmlSerializationReaderCodeGen.Member));
				this.WriteMemberBegin(members);
				this.WriteParamsRead(settableMembers.Length);
				this.WriteAttributes(members3, member3, "UnknownNode", "(object)o");
				if (member3 != null)
				{
					this.WriteMemberEnd(members);
				}
				base.Writer.WriteLine("Reader.MoveToElement();");
				base.Writer.WriteLine("if (Reader.IsEmptyElement) {");
				IndentedWriter writer9 = base.Writer;
				indent = writer9.Indent;
				writer9.Indent = indent + 1;
				base.Writer.WriteLine("Reader.Skip();");
				this.WriteMemberEnd(members2);
				base.Writer.WriteLine("return o;");
				IndentedWriter writer10 = base.Writer;
				indent = writer10.Indent;
				writer10.Indent = indent - 1;
				base.Writer.WriteLine("}");
				base.Writer.WriteLine("Reader.ReadStartElement();");
				if (this.IsSequence(members3))
				{
					base.Writer.WriteLine("int state = 0;");
				}
				int loopIndex = this.WriteWhileNotLoopStart();
				IndentedWriter writer11 = base.Writer;
				indent = writer11.Indent;
				writer11.Indent = indent + 1;
				string text2 = "UnknownNode((object)o, " + this.ExpectedElements(members3) + ");";
				this.WriteMemberElements(members3, text2, text2, member2, member, null);
				base.Writer.WriteLine("Reader.MoveToContent();");
				this.WriteWhileLoopEnd(loopIndex);
				this.WriteMemberEnd(members2);
				base.Writer.WriteLine("ReadEndElement();");
				base.Writer.WriteLine("return o;");
			}
			IndentedWriter writer12 = base.Writer;
			indent = writer12.Indent;
			writer12.Indent = indent - 1;
			base.Writer.WriteLine("}");
		}

		// Token: 0x06001CF0 RID: 7408 RVA: 0x0008D20C File Offset: 0x0008B40C
		private void WriteEncodedStructMethod(StructMapping structMapping)
		{
			if (structMapping.TypeDesc.IsRoot)
			{
				return;
			}
			bool useReflection = structMapping.TypeDesc.UseReflection;
			string text = (string)base.MethodNames[structMapping];
			base.Writer.WriteLine();
			base.Writer.Write("object");
			base.Writer.Write(" ");
			base.Writer.Write(text);
			base.Writer.Write("(");
			base.Writer.WriteLine(") {");
			IndentedWriter writer = base.Writer;
			int indent = writer.Indent;
			writer.Indent = indent + 1;
			XmlSerializationReaderCodeGen.Member[] array;
			bool flag;
			string fixupMethodName;
			if (structMapping.TypeDesc.IsAbstract)
			{
				base.Writer.Write("throw CreateAbstractTypeException(");
				base.WriteQuotedCSharpString(structMapping.TypeName);
				base.Writer.Write(", ");
				base.WriteQuotedCSharpString(structMapping.Namespace);
				base.Writer.WriteLine(");");
				array = new XmlSerializationReaderCodeGen.Member[0];
				flag = false;
				fixupMethodName = null;
			}
			else
			{
				this.WriteCreateMapping(structMapping, "o");
				MemberMapping[] settableMembers = TypeScope.GetSettableMembers(structMapping);
				array = new XmlSerializationReaderCodeGen.Member[settableMembers.Length];
				for (int i = 0; i < settableMembers.Length; i++)
				{
					MemberMapping memberMapping = settableMembers[i];
					CodeIdentifier.CheckValidIdentifier(memberMapping.Name);
					string stringForMember = base.RaCodeGen.GetStringForMember("o", memberMapping.Name, structMapping.TypeDesc);
					XmlSerializationReaderCodeGen.Member member = new XmlSerializationReaderCodeGen.Member(this, stringForMember, stringForMember, "a", i, memberMapping, this.GetChoiceIdentifierSource(memberMapping, "o", structMapping.TypeDesc));
					if (memberMapping.CheckSpecified == SpecifiedAccessor.ReadWrite)
					{
						member.CheckSpecifiedSource = base.RaCodeGen.GetStringForMember("o", memberMapping.Name + "Specified", structMapping.TypeDesc);
					}
					if (!memberMapping.IsSequence)
					{
						member.ParamsReadSource = "paramsRead[" + i.ToString(CultureInfo.InvariantCulture) + "]";
					}
					array[i] = member;
				}
				fixupMethodName = "fixup_" + text;
				flag = this.WriteMemberFixupBegin(array, fixupMethodName, "o");
				this.WriteParamsRead(settableMembers.Length);
				this.WriteAttributes(array, null, "UnknownNode", "(object)o");
				base.Writer.WriteLine("Reader.MoveToElement();");
				base.Writer.WriteLine("if (Reader.IsEmptyElement) { Reader.Skip(); return o; }");
				base.Writer.WriteLine("Reader.ReadStartElement();");
				int loopIndex = this.WriteWhileNotLoopStart();
				IndentedWriter writer2 = base.Writer;
				indent = writer2.Indent;
				writer2.Indent = indent + 1;
				this.WriteMemberElements(array, "UnknownNode((object)o);", "UnknownNode((object)o);", null, null, null);
				base.Writer.WriteLine("Reader.MoveToContent();");
				this.WriteWhileLoopEnd(loopIndex);
				base.Writer.WriteLine("ReadEndElement();");
				base.Writer.WriteLine("return o;");
			}
			IndentedWriter writer3 = base.Writer;
			indent = writer3.Indent;
			writer3.Indent = indent - 1;
			base.Writer.WriteLine("}");
			if (flag)
			{
				this.WriteFixupMethod(fixupMethodName, array, structMapping.TypeDesc.CSharpName, structMapping.TypeDesc.UseReflection, true, "o");
			}
		}

		// Token: 0x06001CF1 RID: 7409 RVA: 0x0008D538 File Offset: 0x0008B738
		private void WriteFixupMethod(string fixupMethodName, XmlSerializationReaderCodeGen.Member[] members, string typeName, bool useReflection, bool typed, string source)
		{
			base.Writer.WriteLine();
			base.Writer.Write("void ");
			base.Writer.Write(fixupMethodName);
			base.Writer.WriteLine("(object objFixup) {");
			IndentedWriter writer = base.Writer;
			int indent = writer.Indent;
			writer.Indent = indent + 1;
			base.Writer.WriteLine("Fixup fixup = (Fixup)objFixup;");
			this.WriteLocalDecl(typeName, source, "fixup.Source", useReflection);
			base.Writer.WriteLine("string[] ids = fixup.Ids;");
			foreach (XmlSerializationReaderCodeGen.Member member in members)
			{
				if (member.MultiRef)
				{
					string text = member.FixupIndex.ToString(CultureInfo.InvariantCulture);
					base.Writer.Write("if (ids[");
					base.Writer.Write(text);
					base.Writer.WriteLine("] != null) {");
					IndentedWriter writer2 = base.Writer;
					indent = writer2.Indent;
					writer2.Indent = indent + 1;
					string arraySource = member.ArraySource;
					string text2 = "GetTarget(ids[" + text + "])";
					TypeDesc typeDesc = member.Mapping.TypeDesc;
					if (typeDesc.IsCollection || typeDesc.IsEnumerable)
					{
						this.WriteAddCollectionFixup(typeDesc, member.Mapping.ReadOnly, arraySource, text2);
					}
					else
					{
						if (typed)
						{
							base.Writer.WriteLine("try {");
							IndentedWriter writer3 = base.Writer;
							indent = writer3.Indent;
							writer3.Indent = indent + 1;
							this.WriteSourceBeginTyped(arraySource, member.Mapping.TypeDesc);
						}
						else
						{
							this.WriteSourceBegin(arraySource);
						}
						base.Writer.Write(text2);
						this.WriteSourceEnd(arraySource);
						base.Writer.WriteLine(";");
						if (member.Mapping.CheckSpecified == SpecifiedAccessor.ReadWrite && member.CheckSpecifiedSource != null && member.CheckSpecifiedSource.Length > 0)
						{
							base.Writer.Write(member.CheckSpecifiedSource);
							base.Writer.WriteLine(" = true;");
						}
						if (typed)
						{
							this.WriteCatchCastException(member.Mapping.TypeDesc, text2, "ids[" + text + "]");
						}
					}
					IndentedWriter writer4 = base.Writer;
					indent = writer4.Indent;
					writer4.Indent = indent - 1;
					base.Writer.WriteLine("}");
				}
			}
			IndentedWriter writer5 = base.Writer;
			indent = writer5.Indent;
			writer5.Indent = indent - 1;
			base.Writer.WriteLine("}");
		}

		// Token: 0x06001CF2 RID: 7410 RVA: 0x0008D7B0 File Offset: 0x0008B9B0
		private void WriteAddCollectionFixup(TypeDesc typeDesc, bool readOnly, string memberSource, string targetSource)
		{
			base.Writer.WriteLine("// get array of the collection items");
			bool useReflection = typeDesc.UseReflection;
			XmlSerializationReaderCodeGen.CreateCollectionInfo createCollectionInfo = (XmlSerializationReaderCodeGen.CreateCollectionInfo)this.createMethods[typeDesc];
			int num;
			if (createCollectionInfo == null)
			{
				string str = "create";
				num = this.nextCreateMethodNumber + 1;
				this.nextCreateMethodNumber = num;
				string name = str + num.ToString(CultureInfo.InvariantCulture) + "_" + typeDesc.Name;
				createCollectionInfo = new XmlSerializationReaderCodeGen.CreateCollectionInfo(name, typeDesc);
				this.createMethods.Add(typeDesc, createCollectionInfo);
			}
			base.Writer.Write("if ((object)(");
			base.Writer.Write(memberSource);
			base.Writer.WriteLine(") == null) {");
			IndentedWriter writer = base.Writer;
			num = writer.Indent;
			writer.Indent = num + 1;
			if (readOnly)
			{
				base.Writer.Write("throw CreateReadOnlyCollectionException(");
				base.WriteQuotedCSharpString(typeDesc.CSharpName);
				base.Writer.WriteLine(");");
			}
			else
			{
				base.Writer.Write(memberSource);
				base.Writer.Write(" = ");
				base.Writer.Write(base.RaCodeGen.GetStringForCreateInstance(typeDesc.CSharpName, typeDesc.UseReflection, typeDesc.CannotNew, true));
				base.Writer.WriteLine(";");
			}
			IndentedWriter writer2 = base.Writer;
			num = writer2.Indent;
			writer2.Indent = num - 1;
			base.Writer.WriteLine("}");
			base.Writer.Write("CollectionFixup collectionFixup = new CollectionFixup(");
			base.Writer.Write(memberSource);
			base.Writer.Write(", ");
			base.Writer.Write("new ");
			base.Writer.Write(typeof(XmlSerializationCollectionFixupCallback).FullName);
			base.Writer.Write("(this.");
			base.Writer.Write(createCollectionInfo.Name);
			base.Writer.Write("), ");
			base.Writer.Write(targetSource);
			base.Writer.WriteLine(");");
			base.Writer.WriteLine("AddFixup(collectionFixup);");
		}

		// Token: 0x06001CF3 RID: 7411 RVA: 0x0008D9D0 File Offset: 0x0008BBD0
		private void WriteCreateCollectionMethod(XmlSerializationReaderCodeGen.CreateCollectionInfo c)
		{
			base.Writer.Write("void ");
			base.Writer.Write(c.Name);
			base.Writer.WriteLine("(object collection, object collectionItems) {");
			IndentedWriter writer = base.Writer;
			int indent = writer.Indent;
			writer.Indent = indent + 1;
			base.Writer.WriteLine("if (collectionItems == null) return;");
			base.Writer.WriteLine("if (collection == null) return;");
			TypeDesc typeDesc = c.TypeDesc;
			bool useReflection = typeDesc.UseReflection;
			string csharpName = typeDesc.CSharpName;
			this.WriteLocalDecl(csharpName, "c", "collection", useReflection);
			this.WriteCreateCollection(typeDesc, "collectionItems");
			IndentedWriter writer2 = base.Writer;
			indent = writer2.Indent;
			writer2.Indent = indent - 1;
			base.Writer.WriteLine("}");
		}

		// Token: 0x06001CF4 RID: 7412 RVA: 0x0008DA9C File Offset: 0x0008BC9C
		private void WriteQNameEqual(string source, string name, string ns)
		{
			base.Writer.Write("((object) ((");
			base.Writer.Write(typeof(XmlQualifiedName).FullName);
			base.Writer.Write(")");
			base.Writer.Write(source);
			base.Writer.Write(").Name == (object)");
			this.WriteID(name);
			base.Writer.Write(" && (object) ((");
			base.Writer.Write(typeof(XmlQualifiedName).FullName);
			base.Writer.Write(")");
			base.Writer.Write(source);
			base.Writer.Write(").Namespace == (object)");
			this.WriteID(ns);
			base.Writer.Write(")");
		}

		// Token: 0x06001CF5 RID: 7413 RVA: 0x0008DB74 File Offset: 0x0008BD74
		private void WriteXmlNodeEqual(string source, string name, string ns)
		{
			base.Writer.Write("(");
			if (name != null && name.Length > 0)
			{
				base.Writer.Write("(object) ");
				base.Writer.Write(source);
				base.Writer.Write(".LocalName == (object)");
				this.WriteID(name);
				base.Writer.Write(" && ");
			}
			base.Writer.Write("(object) ");
			base.Writer.Write(source);
			base.Writer.Write(".NamespaceURI == (object)");
			this.WriteID(ns);
			base.Writer.Write(")");
		}

		// Token: 0x06001CF6 RID: 7414 RVA: 0x0008DC24 File Offset: 0x0008BE24
		private void WriteID(string name)
		{
			if (name == null)
			{
				name = "";
			}
			string text = (string)this.idNames[name];
			if (text == null)
			{
				text = this.NextIdName(name);
				this.idNames.Add(name, text);
			}
			base.Writer.Write(text);
		}

		// Token: 0x06001CF7 RID: 7415 RVA: 0x0008DC74 File Offset: 0x0008BE74
		private void WriteAttributes(XmlSerializationReaderCodeGen.Member[] members, XmlSerializationReaderCodeGen.Member anyAttribute, string elseCall, string firstParam)
		{
			int num = 0;
			XmlSerializationReaderCodeGen.Member member = null;
			ArrayList arrayList = new ArrayList();
			base.Writer.WriteLine("while (Reader.MoveToNextAttribute()) {");
			IndentedWriter writer = base.Writer;
			int indent = writer.Indent;
			writer.Indent = indent + 1;
			foreach (XmlSerializationReaderCodeGen.Member member2 in members)
			{
				if (member2.Mapping.Xmlns != null)
				{
					member = member2;
				}
				else if (!member2.Mapping.Ignore)
				{
					AttributeAccessor attribute = member2.Mapping.Attribute;
					if (attribute != null && !attribute.Any)
					{
						arrayList.Add(attribute);
						if (num++ > 0)
						{
							base.Writer.Write("else ");
						}
						base.Writer.Write("if (");
						if (member2.ParamsReadSource != null)
						{
							base.Writer.Write("!");
							base.Writer.Write(member2.ParamsReadSource);
							base.Writer.Write(" && ");
						}
						if (attribute.IsSpecialXmlNamespace)
						{
							this.WriteXmlNodeEqual("Reader", attribute.Name, "http://www.w3.org/XML/1998/namespace");
						}
						else
						{
							this.WriteXmlNodeEqual("Reader", attribute.Name, (attribute.Form == XmlSchemaForm.Qualified) ? attribute.Namespace : "");
						}
						base.Writer.WriteLine(") {");
						IndentedWriter writer2 = base.Writer;
						indent = writer2.Indent;
						writer2.Indent = indent + 1;
						this.WriteAttribute(member2);
						IndentedWriter writer3 = base.Writer;
						indent = writer3.Indent;
						writer3.Indent = indent - 1;
						base.Writer.WriteLine("}");
					}
				}
			}
			if (num > 0)
			{
				base.Writer.Write("else ");
			}
			if (member != null)
			{
				base.Writer.WriteLine("if (IsXmlnsAttribute(Reader.Name)) {");
				IndentedWriter writer4 = base.Writer;
				indent = writer4.Indent;
				writer4.Indent = indent + 1;
				base.Writer.Write("if (");
				base.Writer.Write(member.Source);
				base.Writer.Write(" == null) ");
				base.Writer.Write(member.Source);
				base.Writer.Write(" = new ");
				base.Writer.Write(member.Mapping.TypeDesc.CSharpName);
				base.Writer.WriteLine("();");
				base.Writer.Write(string.Concat(new string[]
				{
					"((",
					member.Mapping.TypeDesc.CSharpName,
					")",
					member.ArraySource,
					")"
				}));
				base.Writer.WriteLine(".Add(Reader.Name.Length == 5 ? \"\" : Reader.LocalName, Reader.Value);");
				IndentedWriter writer5 = base.Writer;
				indent = writer5.Indent;
				writer5.Indent = indent - 1;
				base.Writer.WriteLine("}");
				base.Writer.WriteLine("else {");
				IndentedWriter writer6 = base.Writer;
				indent = writer6.Indent;
				writer6.Indent = indent + 1;
			}
			else
			{
				base.Writer.WriteLine("if (!IsXmlnsAttribute(Reader.Name)) {");
				IndentedWriter writer7 = base.Writer;
				indent = writer7.Indent;
				writer7.Indent = indent + 1;
			}
			if (anyAttribute != null)
			{
				base.Writer.Write(typeof(XmlAttribute).FullName);
				base.Writer.Write(" attr = ");
				base.Writer.Write("(");
				base.Writer.Write(typeof(XmlAttribute).FullName);
				base.Writer.WriteLine(") Document.ReadNode(Reader);");
				base.Writer.WriteLine("ParseWsdlArrayType(attr);");
				this.WriteAttribute(anyAttribute);
			}
			else
			{
				base.Writer.Write(elseCall);
				base.Writer.Write("(");
				base.Writer.Write(firstParam);
				if (arrayList.Count > 0)
				{
					base.Writer.Write(", ");
					string text = "";
					for (int j = 0; j < arrayList.Count; j++)
					{
						AttributeAccessor attributeAccessor = (AttributeAccessor)arrayList[j];
						if (j > 0)
						{
							text += ", ";
						}
						text += (attributeAccessor.IsSpecialXmlNamespace ? "http://www.w3.org/XML/1998/namespace" : (((attributeAccessor.Form == XmlSchemaForm.Qualified) ? attributeAccessor.Namespace : "") + ":" + attributeAccessor.Name));
					}
					base.WriteQuotedCSharpString(text);
				}
				base.Writer.WriteLine(");");
			}
			IndentedWriter writer8 = base.Writer;
			indent = writer8.Indent;
			writer8.Indent = indent - 1;
			base.Writer.WriteLine("}");
			IndentedWriter writer9 = base.Writer;
			indent = writer9.Indent;
			writer9.Indent = indent - 1;
			base.Writer.WriteLine("}");
		}

		// Token: 0x06001CF8 RID: 7416 RVA: 0x0008E154 File Offset: 0x0008C354
		private void WriteAttribute(XmlSerializationReaderCodeGen.Member member)
		{
			AttributeAccessor attribute = member.Mapping.Attribute;
			if (attribute.Mapping is SpecialMapping)
			{
				SpecialMapping specialMapping = (SpecialMapping)attribute.Mapping;
				if (specialMapping.TypeDesc.Kind == TypeKind.Attribute)
				{
					this.WriteSourceBegin(member.ArraySource);
					base.Writer.Write("attr");
					this.WriteSourceEnd(member.ArraySource);
					base.Writer.WriteLine(";");
				}
				else
				{
					if (!specialMapping.TypeDesc.CanBeAttributeValue)
					{
						throw new InvalidOperationException(Res.GetString("XmlInternalError"));
					}
					base.Writer.Write("if (attr is ");
					base.Writer.Write(typeof(XmlAttribute).FullName);
					base.Writer.WriteLine(") {");
					IndentedWriter writer = base.Writer;
					int indent = writer.Indent;
					writer.Indent = indent + 1;
					this.WriteSourceBegin(member.ArraySource);
					base.Writer.Write("(");
					base.Writer.Write(typeof(XmlAttribute).FullName);
					base.Writer.Write(")attr");
					this.WriteSourceEnd(member.ArraySource);
					base.Writer.WriteLine(";");
					IndentedWriter writer2 = base.Writer;
					indent = writer2.Indent;
					writer2.Indent = indent - 1;
					base.Writer.WriteLine("}");
				}
			}
			else if (attribute.IsList)
			{
				base.Writer.WriteLine("string listValues = Reader.Value;");
				base.Writer.WriteLine("string[] vals = listValues.Split(null);");
				base.Writer.WriteLine("for (int i = 0; i < vals.Length; i++) {");
				IndentedWriter writer3 = base.Writer;
				int indent = writer3.Indent;
				writer3.Indent = indent + 1;
				string arraySource = this.GetArraySource(member.Mapping.TypeDesc, member.ArrayName);
				this.WriteSourceBegin(arraySource);
				this.WritePrimitive(attribute.Mapping, "vals[i]");
				this.WriteSourceEnd(arraySource);
				base.Writer.WriteLine(";");
				IndentedWriter writer4 = base.Writer;
				indent = writer4.Indent;
				writer4.Indent = indent - 1;
				base.Writer.WriteLine("}");
			}
			else
			{
				this.WriteSourceBegin(member.ArraySource);
				this.WritePrimitive(attribute.Mapping, attribute.IsList ? "vals[i]" : "Reader.Value");
				this.WriteSourceEnd(member.ArraySource);
				base.Writer.WriteLine(";");
			}
			if (member.Mapping.CheckSpecified == SpecifiedAccessor.ReadWrite && member.CheckSpecifiedSource != null && member.CheckSpecifiedSource.Length > 0)
			{
				base.Writer.Write(member.CheckSpecifiedSource);
				base.Writer.WriteLine(" = true;");
			}
			if (member.ParamsReadSource != null)
			{
				base.Writer.Write(member.ParamsReadSource);
				base.Writer.WriteLine(" = true;");
			}
		}

		// Token: 0x06001CF9 RID: 7417 RVA: 0x0008E444 File Offset: 0x0008C644
		private bool WriteMemberFixupBegin(XmlSerializationReaderCodeGen.Member[] members, string fixupMethodName, string source)
		{
			int num = 0;
			foreach (XmlSerializationReaderCodeGen.Member member in members)
			{
				if (member.Mapping.Elements.Length != 0)
				{
					TypeMapping mapping = member.Mapping.Elements[0].Mapping;
					if (mapping is StructMapping || mapping is ArrayMapping || mapping is PrimitiveMapping || mapping is NullableMapping)
					{
						member.MultiRef = true;
						member.FixupIndex = num++;
					}
				}
			}
			if (num > 0)
			{
				base.Writer.Write("Fixup fixup = new Fixup(");
				base.Writer.Write(source);
				base.Writer.Write(", ");
				base.Writer.Write("new ");
				base.Writer.Write(typeof(XmlSerializationFixupCallback).FullName);
				base.Writer.Write("(this.");
				base.Writer.Write(fixupMethodName);
				base.Writer.Write("), ");
				base.Writer.Write(num.ToString(CultureInfo.InvariantCulture));
				base.Writer.WriteLine(");");
				base.Writer.WriteLine("AddFixup(fixup);");
				return true;
			}
			return false;
		}

		// Token: 0x06001CFA RID: 7418 RVA: 0x0008E57C File Offset: 0x0008C77C
		private void WriteMemberBegin(XmlSerializationReaderCodeGen.Member[] members)
		{
			foreach (XmlSerializationReaderCodeGen.Member member in members)
			{
				if (member.IsArrayLike)
				{
					string arrayName = member.ArrayName;
					string s = "c" + arrayName;
					TypeDesc typeDesc = member.Mapping.TypeDesc;
					string csharpName = typeDesc.CSharpName;
					if (member.Mapping.TypeDesc.IsArray)
					{
						this.WriteArrayLocalDecl(typeDesc.CSharpName, arrayName, "null", typeDesc);
						base.Writer.Write("int ");
						base.Writer.Write(s);
						base.Writer.WriteLine(" = 0;");
						if (member.Mapping.ChoiceIdentifier != null)
						{
							this.WriteArrayLocalDecl(member.Mapping.ChoiceIdentifier.Mapping.TypeDesc.CSharpName + "[]", member.ChoiceArrayName, "null", member.Mapping.ChoiceIdentifier.Mapping.TypeDesc);
							base.Writer.Write("int c");
							base.Writer.Write(member.ChoiceArrayName);
							base.Writer.WriteLine(" = 0;");
						}
					}
					else
					{
						bool useReflection = typeDesc.UseReflection;
						if (member.Source[member.Source.Length - 1] == '(' || member.Source[member.Source.Length - 1] == '{')
						{
							this.WriteCreateInstance(csharpName, arrayName, useReflection, typeDesc.CannotNew);
							base.Writer.Write(member.Source);
							base.Writer.Write(arrayName);
							if (member.Source[member.Source.Length - 1] == '{')
							{
								base.Writer.WriteLine("});");
							}
							else
							{
								base.Writer.WriteLine(");");
							}
						}
						else
						{
							if (member.IsList && !member.Mapping.ReadOnly && member.Mapping.TypeDesc.IsNullable)
							{
								base.Writer.Write("if ((object)(");
								base.Writer.Write(member.Source);
								base.Writer.Write(") == null) ");
								if (!member.Mapping.TypeDesc.HasDefaultConstructor)
								{
									base.Writer.Write("throw CreateReadOnlyCollectionException(");
									base.WriteQuotedCSharpString(member.Mapping.TypeDesc.CSharpName);
									base.Writer.WriteLine(");");
								}
								else
								{
									base.Writer.Write(member.Source);
									base.Writer.Write(" = ");
									base.Writer.Write(base.RaCodeGen.GetStringForCreateInstance(csharpName, useReflection, typeDesc.CannotNew, true));
									base.Writer.WriteLine(";");
								}
							}
							this.WriteLocalDecl(csharpName, arrayName, member.Source, useReflection);
						}
					}
				}
			}
		}

		// Token: 0x06001CFB RID: 7419 RVA: 0x0008E880 File Offset: 0x0008CA80
		private string ExpectedElements(XmlSerializationReaderCodeGen.Member[] members)
		{
			if (this.IsSequence(members))
			{
				return "null";
			}
			string text = string.Empty;
			bool flag = true;
			foreach (XmlSerializationReaderCodeGen.Member member in members)
			{
				if (member.Mapping.Xmlns == null && !member.Mapping.Ignore && !member.Mapping.IsText && !member.Mapping.IsAttribute)
				{
					foreach (ElementAccessor elementAccessor in member.Mapping.Elements)
					{
						string str = (elementAccessor.Form == XmlSchemaForm.Qualified) ? elementAccessor.Namespace : "";
						if (!elementAccessor.Any || (elementAccessor.Name != null && elementAccessor.Name.Length != 0))
						{
							if (!flag)
							{
								text += ", ";
							}
							text = text + str + ":" + elementAccessor.Name;
							flag = false;
						}
					}
				}
			}
			StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
			ReflectionAwareCodeGen.WriteQuotedCSharpString(new IndentedWriter(stringWriter, true), text);
			return stringWriter.ToString();
		}

		// Token: 0x06001CFC RID: 7420 RVA: 0x0008E9A8 File Offset: 0x0008CBA8
		private void WriteMemberElements(XmlSerializationReaderCodeGen.Member[] members, string elementElseString, string elseString, XmlSerializationReaderCodeGen.Member anyElement, XmlSerializationReaderCodeGen.Member anyText, string checkTypeHrefsSource)
		{
			bool flag = checkTypeHrefsSource != null && checkTypeHrefsSource.Length > 0;
			if (anyText != null)
			{
				base.Writer.WriteLine("string tmp = null;");
			}
			base.Writer.Write("if (Reader.NodeType == ");
			base.Writer.Write(typeof(XmlNodeType).FullName);
			base.Writer.WriteLine(".Element) {");
			IndentedWriter writer = base.Writer;
			int indent = writer.Indent;
			writer.Indent = indent + 1;
			if (flag)
			{
				this.WriteIfNotSoapRoot(elementElseString + " continue;");
				this.WriteMemberElementsCheckType(checkTypeHrefsSource);
			}
			else
			{
				this.WriteMemberElementsIf(members, anyElement, elementElseString, null);
			}
			IndentedWriter writer2 = base.Writer;
			indent = writer2.Indent;
			writer2.Indent = indent - 1;
			base.Writer.WriteLine("}");
			if (anyText != null)
			{
				this.WriteMemberText(anyText, elseString);
			}
			base.Writer.WriteLine("else {");
			IndentedWriter writer3 = base.Writer;
			indent = writer3.Indent;
			writer3.Indent = indent + 1;
			base.Writer.WriteLine(elseString);
			IndentedWriter writer4 = base.Writer;
			indent = writer4.Indent;
			writer4.Indent = indent - 1;
			base.Writer.WriteLine("}");
		}

		// Token: 0x06001CFD RID: 7421 RVA: 0x0008EADC File Offset: 0x0008CCDC
		private void WriteMemberText(XmlSerializationReaderCodeGen.Member anyText, string elseString)
		{
			base.Writer.Write("else if (Reader.NodeType == ");
			base.Writer.Write(typeof(XmlNodeType).FullName);
			base.Writer.WriteLine(".Text || ");
			base.Writer.Write("Reader.NodeType == ");
			base.Writer.Write(typeof(XmlNodeType).FullName);
			base.Writer.WriteLine(".CDATA || ");
			base.Writer.Write("Reader.NodeType == ");
			base.Writer.Write(typeof(XmlNodeType).FullName);
			base.Writer.WriteLine(".Whitespace || ");
			base.Writer.Write("Reader.NodeType == ");
			base.Writer.Write(typeof(XmlNodeType).FullName);
			base.Writer.WriteLine(".SignificantWhitespace) {");
			IndentedWriter writer = base.Writer;
			int indent = writer.Indent;
			writer.Indent = indent + 1;
			if (anyText != null)
			{
				this.WriteText(anyText);
			}
			else
			{
				base.Writer.Write(elseString);
				base.Writer.WriteLine(";");
			}
			IndentedWriter writer2 = base.Writer;
			indent = writer2.Indent;
			writer2.Indent = indent - 1;
			base.Writer.WriteLine("}");
		}

		// Token: 0x06001CFE RID: 7422 RVA: 0x0008EC34 File Offset: 0x0008CE34
		private void WriteText(XmlSerializationReaderCodeGen.Member member)
		{
			TextAccessor text = member.Mapping.Text;
			if (text.Mapping is SpecialMapping)
			{
				SpecialMapping specialMapping = (SpecialMapping)text.Mapping;
				this.WriteSourceBeginTyped(member.ArraySource, specialMapping.TypeDesc);
				TypeKind kind = specialMapping.TypeDesc.Kind;
				if (kind != TypeKind.Node)
				{
					throw new InvalidOperationException(Res.GetString("XmlInternalError"));
				}
				base.Writer.Write("Document.CreateTextNode(Reader.ReadString())");
				this.WriteSourceEnd(member.ArraySource);
			}
			else
			{
				if (member.IsArrayLike)
				{
					this.WriteSourceBegin(member.ArraySource);
					if (text.Mapping.TypeDesc.CollapseWhitespace)
					{
						base.Writer.Write("CollapseWhitespace(Reader.ReadString())");
					}
					else
					{
						base.Writer.Write("Reader.ReadString()");
					}
				}
				else if (text.Mapping.TypeDesc == base.StringTypeDesc || text.Mapping.TypeDesc.FormatterName == "String")
				{
					base.Writer.Write("tmp = ReadString(tmp, ");
					if (text.Mapping.TypeDesc.CollapseWhitespace)
					{
						base.Writer.WriteLine("true);");
					}
					else
					{
						base.Writer.WriteLine("false);");
					}
					this.WriteSourceBegin(member.ArraySource);
					base.Writer.Write("tmp");
				}
				else
				{
					this.WriteSourceBegin(member.ArraySource);
					this.WritePrimitive(text.Mapping, "Reader.ReadString()");
				}
				this.WriteSourceEnd(member.ArraySource);
			}
			base.Writer.WriteLine(";");
		}

		// Token: 0x06001CFF RID: 7423 RVA: 0x0008EDD8 File Offset: 0x0008CFD8
		private void WriteMemberElementsCheckType(string checkTypeHrefsSource)
		{
			base.Writer.WriteLine("string refElemId = null;");
			base.Writer.WriteLine("object refElem = ReadReferencingElement(null, null, true, out refElemId);");
			base.Writer.WriteLine("if (refElemId != null) {");
			IndentedWriter writer = base.Writer;
			int indent = writer.Indent;
			writer.Indent = indent + 1;
			base.Writer.Write(checkTypeHrefsSource);
			base.Writer.WriteLine(".Add(refElemId);");
			base.Writer.Write(checkTypeHrefsSource);
			base.Writer.WriteLine("IsObject.Add(false);");
			IndentedWriter writer2 = base.Writer;
			indent = writer2.Indent;
			writer2.Indent = indent - 1;
			base.Writer.WriteLine("}");
			base.Writer.WriteLine("else if (refElem != null) {");
			IndentedWriter writer3 = base.Writer;
			indent = writer3.Indent;
			writer3.Indent = indent + 1;
			base.Writer.Write(checkTypeHrefsSource);
			base.Writer.WriteLine(".Add(refElem);");
			base.Writer.Write(checkTypeHrefsSource);
			base.Writer.WriteLine("IsObject.Add(true);");
			IndentedWriter writer4 = base.Writer;
			indent = writer4.Indent;
			writer4.Indent = indent - 1;
			base.Writer.WriteLine("}");
		}

		// Token: 0x06001D00 RID: 7424 RVA: 0x0008EF0C File Offset: 0x0008D10C
		private void WriteMemberElementsElse(XmlSerializationReaderCodeGen.Member anyElement, string elementElseString)
		{
			if (anyElement != null)
			{
				ElementAccessor[] elements = anyElement.Mapping.Elements;
				for (int i = 0; i < elements.Length; i++)
				{
					ElementAccessor elementAccessor = elements[i];
					if (elementAccessor.Any && elementAccessor.Name.Length == 0)
					{
						this.WriteElement(anyElement.ArraySource, anyElement.ArrayName, anyElement.ChoiceArraySource, elementAccessor, anyElement.Mapping.ChoiceIdentifier, (anyElement.Mapping.CheckSpecified == SpecifiedAccessor.ReadWrite) ? anyElement.CheckSpecifiedSource : null, false, false, -1, i);
						return;
					}
				}
				return;
			}
			base.Writer.WriteLine(elementElseString);
		}

		// Token: 0x06001D01 RID: 7425 RVA: 0x0008EF9C File Offset: 0x0008D19C
		private bool IsSequence(XmlSerializationReaderCodeGen.Member[] members)
		{
			for (int i = 0; i < members.Length; i++)
			{
				if (members[i].Mapping.IsParticle && members[i].Mapping.IsSequence)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06001D02 RID: 7426 RVA: 0x0008EFD8 File Offset: 0x0008D1D8
		private void WriteMemberElementsIf(XmlSerializationReaderCodeGen.Member[] members, XmlSerializationReaderCodeGen.Member anyElement, string elementElseString, string checkTypeSource)
		{
			bool flag = checkTypeSource != null && checkTypeSource.Length > 0;
			int num = 0;
			bool flag2 = this.IsSequence(members);
			if (flag2)
			{
				base.Writer.WriteLine("switch (state) {");
			}
			int num2 = 0;
			foreach (XmlSerializationReaderCodeGen.Member member in members)
			{
				if (member.Mapping.Xmlns == null && !member.Mapping.Ignore && (!flag2 || (!member.Mapping.IsText && !member.Mapping.IsAttribute)))
				{
					bool flag3 = true;
					ChoiceIdentifierAccessor choiceIdentifier = member.Mapping.ChoiceIdentifier;
					ElementAccessor[] elements = member.Mapping.Elements;
					for (int j = 0; j < elements.Length; j++)
					{
						ElementAccessor elementAccessor = elements[j];
						string ns = (elementAccessor.Form == XmlSchemaForm.Qualified) ? elementAccessor.Namespace : "";
						if (flag2 || !elementAccessor.Any || (elementAccessor.Name != null && elementAccessor.Name.Length != 0))
						{
							int indent;
							if (!flag3 || (!flag2 && num > 0))
							{
								base.Writer.Write("else ");
							}
							else if (flag2)
							{
								base.Writer.Write("case ");
								base.Writer.Write(num2.ToString(CultureInfo.InvariantCulture));
								base.Writer.WriteLine(":");
								IndentedWriter writer = base.Writer;
								indent = writer.Indent;
								writer.Indent = indent + 1;
							}
							num++;
							flag3 = false;
							base.Writer.Write("if (");
							if (member.ParamsReadSource != null)
							{
								base.Writer.Write("!");
								base.Writer.Write(member.ParamsReadSource);
								base.Writer.Write(" && ");
							}
							if (flag)
							{
								if (elementAccessor.Mapping is NullableMapping)
								{
									TypeDesc typeDesc = ((NullableMapping)elementAccessor.Mapping).BaseMapping.TypeDesc;
									base.Writer.Write(base.RaCodeGen.GetStringForTypeof(typeDesc.CSharpName, typeDesc.UseReflection));
								}
								else
								{
									base.Writer.Write(base.RaCodeGen.GetStringForTypeof(elementAccessor.Mapping.TypeDesc.CSharpName, elementAccessor.Mapping.TypeDesc.UseReflection));
								}
								base.Writer.Write(".IsAssignableFrom(");
								base.Writer.Write(checkTypeSource);
								base.Writer.Write("Type)");
							}
							else
							{
								if (member.Mapping.IsReturnValue)
								{
									base.Writer.Write("(IsReturnValue || ");
								}
								if (flag2 && elementAccessor.Any && elementAccessor.AnyNamespaces == null)
								{
									base.Writer.Write("true");
								}
								else
								{
									this.WriteXmlNodeEqual("Reader", elementAccessor.Name, ns);
								}
								if (member.Mapping.IsReturnValue)
								{
									base.Writer.Write(")");
								}
							}
							base.Writer.WriteLine(") {");
							IndentedWriter writer2 = base.Writer;
							indent = writer2.Indent;
							writer2.Indent = indent + 1;
							if (flag)
							{
								if (elementAccessor.Mapping.TypeDesc.IsValueType || elementAccessor.Mapping is NullableMapping)
								{
									base.Writer.Write("if (");
									base.Writer.Write(checkTypeSource);
									base.Writer.WriteLine(" != null) {");
									IndentedWriter writer3 = base.Writer;
									indent = writer3.Indent;
									writer3.Indent = indent + 1;
								}
								if (elementAccessor.Mapping is NullableMapping)
								{
									this.WriteSourceBegin(member.ArraySource);
									TypeDesc typeDesc2 = ((NullableMapping)elementAccessor.Mapping).BaseMapping.TypeDesc;
									base.Writer.Write(base.RaCodeGen.GetStringForCreateInstance(elementAccessor.Mapping.TypeDesc.CSharpName, elementAccessor.Mapping.TypeDesc.UseReflection, false, true, "(" + typeDesc2.CSharpName + ")" + checkTypeSource));
								}
								else
								{
									this.WriteSourceBeginTyped(member.ArraySource, elementAccessor.Mapping.TypeDesc);
									base.Writer.Write(checkTypeSource);
								}
								this.WriteSourceEnd(member.ArraySource);
								base.Writer.WriteLine(";");
								if (elementAccessor.Mapping.TypeDesc.IsValueType)
								{
									IndentedWriter writer4 = base.Writer;
									indent = writer4.Indent;
									writer4.Indent = indent - 1;
									base.Writer.WriteLine("}");
								}
								if (member.FixupIndex >= 0)
								{
									base.Writer.Write("fixup.Ids[");
									base.Writer.Write(member.FixupIndex.ToString(CultureInfo.InvariantCulture));
									base.Writer.Write("] = ");
									base.Writer.Write(checkTypeSource);
									base.Writer.WriteLine("Id;");
								}
							}
							else
							{
								this.WriteElement(member.ArraySource, member.ArrayName, member.ChoiceArraySource, elementAccessor, choiceIdentifier, (member.Mapping.CheckSpecified == SpecifiedAccessor.ReadWrite) ? member.CheckSpecifiedSource : null, member.IsList && member.Mapping.TypeDesc.IsNullable, member.Mapping.ReadOnly, member.FixupIndex, j);
							}
							if (member.Mapping.IsReturnValue)
							{
								base.Writer.WriteLine("IsReturnValue = false;");
							}
							if (member.ParamsReadSource != null)
							{
								base.Writer.Write(member.ParamsReadSource);
								base.Writer.WriteLine(" = true;");
							}
							IndentedWriter writer5 = base.Writer;
							indent = writer5.Indent;
							writer5.Indent = indent - 1;
							base.Writer.WriteLine("}");
						}
					}
					if (flag2)
					{
						int indent;
						if (member.IsArrayLike)
						{
							base.Writer.WriteLine("else {");
							IndentedWriter writer6 = base.Writer;
							indent = writer6.Indent;
							writer6.Indent = indent + 1;
						}
						num2++;
						base.Writer.Write("state = ");
						base.Writer.Write(num2.ToString(CultureInfo.InvariantCulture));
						base.Writer.WriteLine(";");
						if (member.IsArrayLike)
						{
							IndentedWriter writer7 = base.Writer;
							indent = writer7.Indent;
							writer7.Indent = indent - 1;
							base.Writer.WriteLine("}");
						}
						base.Writer.WriteLine("break;");
						IndentedWriter writer8 = base.Writer;
						indent = writer8.Indent;
						writer8.Indent = indent - 1;
					}
				}
			}
			if (num > 0)
			{
				if (flag2)
				{
					base.Writer.WriteLine("default:");
				}
				else
				{
					base.Writer.WriteLine("else {");
				}
				IndentedWriter writer9 = base.Writer;
				int indent = writer9.Indent;
				writer9.Indent = indent + 1;
			}
			this.WriteMemberElementsElse(anyElement, elementElseString);
			if (num > 0)
			{
				if (flag2)
				{
					base.Writer.WriteLine("break;");
				}
				IndentedWriter writer10 = base.Writer;
				int indent = writer10.Indent;
				writer10.Indent = indent - 1;
				base.Writer.WriteLine("}");
			}
		}

		// Token: 0x06001D03 RID: 7427 RVA: 0x0008F717 File Offset: 0x0008D917
		private string GetArraySource(TypeDesc typeDesc, string arrayName)
		{
			return this.GetArraySource(typeDesc, arrayName, false);
		}

		// Token: 0x06001D04 RID: 7428 RVA: 0x0008F724 File Offset: 0x0008D924
		private string GetArraySource(TypeDesc typeDesc, string arrayName, bool multiRef)
		{
			string text = "c" + arrayName;
			string text2 = "";
			if (multiRef)
			{
				text2 = "soap = (System.Object[])EnsureArrayIndex(soap, " + text + "+2, typeof(System.Object)); ";
			}
			bool useReflection = typeDesc.UseReflection;
			if (typeDesc.IsArray)
			{
				string csharpName = typeDesc.ArrayElementTypeDesc.CSharpName;
				bool useReflection2 = typeDesc.ArrayElementTypeDesc.UseReflection;
				string text3 = useReflection ? "" : ("(" + csharpName + "[])");
				text2 = string.Concat(new string[]
				{
					text2,
					arrayName,
					" = ",
					text3,
					"EnsureArrayIndex(",
					arrayName,
					", ",
					text,
					", ",
					base.RaCodeGen.GetStringForTypeof(csharpName, useReflection2),
					");"
				});
				string stringForArrayMember = base.RaCodeGen.GetStringForArrayMember(arrayName, text + "++", typeDesc);
				if (multiRef)
				{
					text2 = text2 + " soap[1] = " + arrayName + ";";
					text2 = string.Concat(new string[]
					{
						text2,
						" if (ReadReference(out soap[",
						text,
						"+2])) ",
						stringForArrayMember,
						" = null; else "
					});
				}
				return text2 + stringForArrayMember;
			}
			return base.RaCodeGen.GetStringForMethod(arrayName, typeDesc.CSharpName, "Add", useReflection);
		}

		// Token: 0x06001D05 RID: 7429 RVA: 0x0008F881 File Offset: 0x0008DA81
		private void WriteMemberEnd(XmlSerializationReaderCodeGen.Member[] members)
		{
			this.WriteMemberEnd(members, false);
		}

		// Token: 0x06001D06 RID: 7430 RVA: 0x0008F88C File Offset: 0x0008DA8C
		private void WriteMemberEnd(XmlSerializationReaderCodeGen.Member[] members, bool soapRefs)
		{
			foreach (XmlSerializationReaderCodeGen.Member member in members)
			{
				if (member.IsArrayLike)
				{
					TypeDesc typeDesc = member.Mapping.TypeDesc;
					if (typeDesc.IsArray)
					{
						this.WriteSourceBegin(member.Source);
						if (soapRefs)
						{
							base.Writer.Write(" soap[1] = ");
						}
						string text = member.ArrayName;
						string s = "c" + text;
						bool useReflection = typeDesc.ArrayElementTypeDesc.UseReflection;
						string csharpName = typeDesc.ArrayElementTypeDesc.CSharpName;
						if (!useReflection)
						{
							base.Writer.Write("(" + csharpName + "[])");
						}
						base.Writer.Write("ShrinkArray(");
						base.Writer.Write(text);
						base.Writer.Write(", ");
						base.Writer.Write(s);
						base.Writer.Write(", ");
						base.Writer.Write(base.RaCodeGen.GetStringForTypeof(csharpName, useReflection));
						base.Writer.Write(", ");
						this.WriteBooleanValue(member.IsNullable);
						base.Writer.Write(")");
						this.WriteSourceEnd(member.Source);
						base.Writer.WriteLine(";");
						if (member.Mapping.ChoiceIdentifier != null)
						{
							this.WriteSourceBegin(member.ChoiceSource);
							text = member.ChoiceArrayName;
							s = "c" + text;
							bool useReflection2 = member.Mapping.ChoiceIdentifier.Mapping.TypeDesc.UseReflection;
							string csharpName2 = member.Mapping.ChoiceIdentifier.Mapping.TypeDesc.CSharpName;
							if (!useReflection2)
							{
								base.Writer.Write("(" + csharpName2 + "[])");
							}
							base.Writer.Write("ShrinkArray(");
							base.Writer.Write(text);
							base.Writer.Write(", ");
							base.Writer.Write(s);
							base.Writer.Write(", ");
							base.Writer.Write(base.RaCodeGen.GetStringForTypeof(csharpName2, useReflection2));
							base.Writer.Write(", ");
							this.WriteBooleanValue(member.IsNullable);
							base.Writer.Write(")");
							this.WriteSourceEnd(member.ChoiceSource);
							base.Writer.WriteLine(";");
						}
					}
					else if (typeDesc.IsValueType)
					{
						base.Writer.Write(member.Source);
						base.Writer.Write(" = ");
						base.Writer.Write(member.ArrayName);
						base.Writer.WriteLine(";");
					}
				}
			}
		}

		// Token: 0x06001D07 RID: 7431 RVA: 0x0008FB6C File Offset: 0x0008DD6C
		private void WriteSourceBeginTyped(string source, TypeDesc typeDesc)
		{
			this.WriteSourceBegin(source);
			if (typeDesc != null && !typeDesc.UseReflection)
			{
				base.Writer.Write("(");
				base.Writer.Write(typeDesc.CSharpName);
				base.Writer.Write(")");
			}
		}

		// Token: 0x06001D08 RID: 7432 RVA: 0x0008FBBC File Offset: 0x0008DDBC
		private void WriteSourceBegin(string source)
		{
			base.Writer.Write(source);
			if (source[source.Length - 1] != '(' && source[source.Length - 1] != '{')
			{
				base.Writer.Write(" = ");
			}
		}

		// Token: 0x06001D09 RID: 7433 RVA: 0x0008FC0C File Offset: 0x0008DE0C
		private void WriteSourceEnd(string source)
		{
			if (source[source.Length - 1] == '(')
			{
				base.Writer.Write(")");
				return;
			}
			if (source[source.Length - 1] == '{')
			{
				base.Writer.Write("})");
			}
		}

		// Token: 0x06001D0A RID: 7434 RVA: 0x0008FC60 File Offset: 0x0008DE60
		private void WriteArray(string source, string arrayName, ArrayMapping arrayMapping, bool readOnly, bool isNullable, int fixupIndex)
		{
			int indent;
			if (!arrayMapping.IsSoap)
			{
				base.Writer.WriteLine("if (!ReadNull()) {");
				IndentedWriter writer = base.Writer;
				indent = writer.Indent;
				writer.Indent = indent + 1;
				XmlSerializationReaderCodeGen.Member member = new XmlSerializationReaderCodeGen.Member(this, source, arrayName, 0, new MemberMapping
				{
					Elements = arrayMapping.Elements,
					TypeDesc = arrayMapping.TypeDesc,
					ReadOnly = readOnly
				}, false);
				member.IsNullable = false;
				XmlSerializationReaderCodeGen.Member[] members = new XmlSerializationReaderCodeGen.Member[]
				{
					member
				};
				this.WriteMemberBegin(members);
				if (readOnly)
				{
					base.Writer.Write("if (((object)(");
					base.Writer.Write(member.ArrayName);
					base.Writer.Write(") == null) || ");
				}
				else
				{
					base.Writer.Write("if (");
				}
				base.Writer.WriteLine("(Reader.IsEmptyElement)) {");
				IndentedWriter writer2 = base.Writer;
				indent = writer2.Indent;
				writer2.Indent = indent + 1;
				base.Writer.WriteLine("Reader.Skip();");
				IndentedWriter writer3 = base.Writer;
				indent = writer3.Indent;
				writer3.Indent = indent - 1;
				base.Writer.WriteLine("}");
				base.Writer.WriteLine("else {");
				IndentedWriter writer4 = base.Writer;
				indent = writer4.Indent;
				writer4.Indent = indent + 1;
				base.Writer.WriteLine("Reader.ReadStartElement();");
				int loopIndex = this.WriteWhileNotLoopStart();
				IndentedWriter writer5 = base.Writer;
				indent = writer5.Indent;
				writer5.Indent = indent + 1;
				string text = "UnknownNode(null, " + this.ExpectedElements(members) + ");";
				this.WriteMemberElements(members, text, text, null, null, null);
				base.Writer.WriteLine("Reader.MoveToContent();");
				this.WriteWhileLoopEnd(loopIndex);
				IndentedWriter writer6 = base.Writer;
				indent = writer6.Indent;
				writer6.Indent = indent - 1;
				base.Writer.WriteLine("ReadEndElement();");
				base.Writer.WriteLine("}");
				this.WriteMemberEnd(members, false);
				IndentedWriter writer7 = base.Writer;
				indent = writer7.Indent;
				writer7.Indent = indent - 1;
				base.Writer.WriteLine("}");
				if (isNullable)
				{
					base.Writer.WriteLine("else {");
					IndentedWriter writer8 = base.Writer;
					indent = writer8.Indent;
					writer8.Indent = indent + 1;
					member.IsNullable = true;
					this.WriteMemberBegin(members);
					this.WriteMemberEnd(members);
					IndentedWriter writer9 = base.Writer;
					indent = writer9.Indent;
					writer9.Indent = indent - 1;
					base.Writer.WriteLine("}");
				}
				return;
			}
			base.Writer.Write("object rre = ");
			base.Writer.Write((fixupIndex >= 0) ? "ReadReferencingElement" : "ReadReferencedElement");
			base.Writer.Write("(");
			this.WriteID(arrayMapping.TypeName);
			base.Writer.Write(", ");
			this.WriteID(arrayMapping.Namespace);
			if (fixupIndex >= 0)
			{
				base.Writer.Write(", ");
				base.Writer.Write("out fixup.Ids[");
				base.Writer.Write(fixupIndex.ToString(CultureInfo.InvariantCulture));
				base.Writer.Write("]");
			}
			base.Writer.WriteLine(");");
			TypeDesc typeDesc = arrayMapping.TypeDesc;
			if (typeDesc.IsEnumerable || typeDesc.IsCollection)
			{
				base.Writer.WriteLine("if (rre != null) {");
				IndentedWriter writer10 = base.Writer;
				indent = writer10.Indent;
				writer10.Indent = indent + 1;
				this.WriteAddCollectionFixup(typeDesc, readOnly, source, "rre");
				IndentedWriter writer11 = base.Writer;
				indent = writer11.Indent;
				writer11.Indent = indent - 1;
				base.Writer.WriteLine("}");
				return;
			}
			base.Writer.WriteLine("try {");
			IndentedWriter writer12 = base.Writer;
			indent = writer12.Indent;
			writer12.Indent = indent + 1;
			this.WriteSourceBeginTyped(source, arrayMapping.TypeDesc);
			base.Writer.Write("rre");
			this.WriteSourceEnd(source);
			base.Writer.WriteLine(";");
			this.WriteCatchCastException(arrayMapping.TypeDesc, "rre", null);
		}

		// Token: 0x06001D0B RID: 7435 RVA: 0x00090084 File Offset: 0x0008E284
		private void WriteElement(string source, string arrayName, string choiceSource, ElementAccessor element, ChoiceIdentifierAccessor choice, string checkSpecified, bool checkForNull, bool readOnly, int fixupIndex, int elementIndex)
		{
			if (checkSpecified != null && checkSpecified.Length > 0)
			{
				base.Writer.Write(checkSpecified);
				base.Writer.WriteLine(" = true;");
			}
			if (element.Mapping is ArrayMapping)
			{
				this.WriteArray(source, arrayName, (ArrayMapping)element.Mapping, readOnly, element.IsNullable, fixupIndex);
			}
			else if (element.Mapping is NullableMapping)
			{
				string s = base.ReferenceMapping(element.Mapping);
				this.WriteSourceBegin(source);
				base.Writer.Write(s);
				base.Writer.Write("(true)");
				this.WriteSourceEnd(source);
				base.Writer.WriteLine(";");
			}
			else if (!element.Mapping.IsSoap && element.Mapping is PrimitiveMapping)
			{
				int indent;
				if (element.IsNullable)
				{
					base.Writer.WriteLine("if (ReadNull()) {");
					IndentedWriter writer = base.Writer;
					indent = writer.Indent;
					writer.Indent = indent + 1;
					this.WriteSourceBegin(source);
					if (element.Mapping.TypeDesc.IsValueType)
					{
						base.Writer.Write(base.RaCodeGen.GetStringForCreateInstance(element.Mapping.TypeDesc.CSharpName, element.Mapping.TypeDesc.UseReflection, false, false));
					}
					else
					{
						base.Writer.Write("null");
					}
					this.WriteSourceEnd(source);
					base.Writer.WriteLine(";");
					IndentedWriter writer2 = base.Writer;
					indent = writer2.Indent;
					writer2.Indent = indent - 1;
					base.Writer.WriteLine("}");
					base.Writer.Write("else ");
				}
				if (element.Default != null && element.Default != DBNull.Value && element.Mapping.TypeDesc.IsValueType)
				{
					base.Writer.WriteLine("if (Reader.IsEmptyElement) {");
					IndentedWriter writer3 = base.Writer;
					indent = writer3.Indent;
					writer3.Indent = indent + 1;
					base.Writer.WriteLine("Reader.Skip();");
					IndentedWriter writer4 = base.Writer;
					indent = writer4.Indent;
					writer4.Indent = indent - 1;
					base.Writer.WriteLine("}");
					base.Writer.WriteLine("else {");
				}
				else
				{
					base.Writer.WriteLine("{");
				}
				IndentedWriter writer5 = base.Writer;
				indent = writer5.Indent;
				writer5.Indent = indent + 1;
				if (element.Mapping.TypeDesc.Type == typeof(TimeSpan) && LocalAppContextSwitches.EnableTimeSpanSerialization)
				{
					base.Writer.WriteLine("if (Reader.IsEmptyElement) {");
					IndentedWriter writer6 = base.Writer;
					indent = writer6.Indent;
					writer6.Indent = indent + 1;
					base.Writer.WriteLine("Reader.Skip();");
					this.WriteSourceBegin(source);
					base.Writer.Write("default(System.TimeSpan)");
					this.WriteSourceEnd(source);
					base.Writer.WriteLine(";");
					IndentedWriter writer7 = base.Writer;
					indent = writer7.Indent;
					writer7.Indent = indent - 1;
					base.Writer.WriteLine("}");
					base.Writer.WriteLine("else {");
					IndentedWriter writer8 = base.Writer;
					indent = writer8.Indent;
					writer8.Indent = indent + 1;
					this.WriteSourceBegin(source);
					this.WritePrimitive(element.Mapping, "Reader.ReadElementString()");
					this.WriteSourceEnd(source);
					base.Writer.WriteLine(";");
					IndentedWriter writer9 = base.Writer;
					indent = writer9.Indent;
					writer9.Indent = indent - 1;
					base.Writer.WriteLine("}");
				}
				else
				{
					this.WriteSourceBegin(source);
					if (element.Mapping.TypeDesc == base.QnameTypeDesc)
					{
						base.Writer.Write("ReadElementQualifiedName()");
					}
					else
					{
						string formatterName = element.Mapping.TypeDesc.FormatterName;
						string source2;
						if (formatterName == "ByteArrayBase64" || formatterName == "ByteArrayHex")
						{
							source2 = "false";
						}
						else
						{
							source2 = "Reader.ReadElementString()";
						}
						this.WritePrimitive(element.Mapping, source2);
					}
					this.WriteSourceEnd(source);
					base.Writer.WriteLine(";");
				}
				IndentedWriter writer10 = base.Writer;
				indent = writer10.Indent;
				writer10.Indent = indent - 1;
				base.Writer.WriteLine("}");
			}
			else if (element.Mapping is StructMapping || (element.Mapping.IsSoap && element.Mapping is PrimitiveMapping))
			{
				TypeMapping mapping = element.Mapping;
				if (mapping.IsSoap)
				{
					base.Writer.Write("object rre = ");
					base.Writer.Write((fixupIndex >= 0) ? "ReadReferencingElement" : "ReadReferencedElement");
					base.Writer.Write("(");
					this.WriteID(mapping.TypeName);
					base.Writer.Write(", ");
					this.WriteID(mapping.Namespace);
					if (fixupIndex >= 0)
					{
						base.Writer.Write(", out fixup.Ids[");
						base.Writer.Write(fixupIndex.ToString(CultureInfo.InvariantCulture));
						base.Writer.Write("]");
					}
					base.Writer.Write(")");
					this.WriteSourceEnd(source);
					base.Writer.WriteLine(";");
					int indent;
					if (mapping.TypeDesc.IsValueType)
					{
						base.Writer.WriteLine("if (rre != null) {");
						IndentedWriter writer11 = base.Writer;
						indent = writer11.Indent;
						writer11.Indent = indent + 1;
					}
					base.Writer.WriteLine("try {");
					IndentedWriter writer12 = base.Writer;
					indent = writer12.Indent;
					writer12.Indent = indent + 1;
					this.WriteSourceBeginTyped(source, mapping.TypeDesc);
					base.Writer.Write("rre");
					this.WriteSourceEnd(source);
					base.Writer.WriteLine(";");
					this.WriteCatchCastException(mapping.TypeDesc, "rre", null);
					base.Writer.Write("Referenced(");
					base.Writer.Write(source);
					base.Writer.WriteLine(");");
					if (mapping.TypeDesc.IsValueType)
					{
						IndentedWriter writer13 = base.Writer;
						indent = writer13.Indent;
						writer13.Indent = indent - 1;
						base.Writer.WriteLine("}");
					}
				}
				else
				{
					string s2 = base.ReferenceMapping(mapping);
					if (checkForNull)
					{
						base.Writer.Write("if ((object)(");
						base.Writer.Write(arrayName);
						base.Writer.Write(") == null) Reader.Skip(); else ");
					}
					this.WriteSourceBegin(source);
					base.Writer.Write(s2);
					base.Writer.Write("(");
					if (mapping.TypeDesc.IsNullable)
					{
						this.WriteBooleanValue(element.IsNullable);
						base.Writer.Write(", ");
					}
					base.Writer.Write("true");
					base.Writer.Write(")");
					this.WriteSourceEnd(source);
					base.Writer.WriteLine(";");
				}
			}
			else
			{
				if (!(element.Mapping is SpecialMapping))
				{
					throw new InvalidOperationException(Res.GetString("XmlInternalError"));
				}
				SpecialMapping specialMapping = (SpecialMapping)element.Mapping;
				TypeKind kind = specialMapping.TypeDesc.Kind;
				if (kind != TypeKind.Node)
				{
					if (kind != TypeKind.Serializable)
					{
						throw new InvalidOperationException(Res.GetString("XmlInternalError"));
					}
					SerializableMapping serializableMapping = (SerializableMapping)element.Mapping;
					if (serializableMapping.DerivedMappings != null)
					{
						base.Writer.Write(typeof(XmlQualifiedName).FullName);
						base.Writer.WriteLine(" tser = GetXsiType();");
						base.Writer.Write("if (tser == null");
						base.Writer.Write(" || ");
						this.WriteQNameEqual("tser", serializableMapping.XsiType.Name, serializableMapping.XsiType.Namespace);
						base.Writer.WriteLine(") {");
						IndentedWriter writer14 = base.Writer;
						int indent = writer14.Indent;
						writer14.Indent = indent + 1;
					}
					this.WriteSourceBeginTyped(source, serializableMapping.TypeDesc);
					base.Writer.Write("ReadSerializable(( ");
					base.Writer.Write(typeof(IXmlSerializable).FullName);
					base.Writer.Write(")");
					base.Writer.Write(base.RaCodeGen.GetStringForCreateInstance(serializableMapping.TypeDesc.CSharpName, serializableMapping.TypeDesc.UseReflection, serializableMapping.TypeDesc.CannotNew, false));
					bool flag = !element.Any && XmlSerializationCodeGen.IsWildcard(serializableMapping);
					if (flag)
					{
						base.Writer.WriteLine(", true");
					}
					base.Writer.Write(")");
					this.WriteSourceEnd(source);
					base.Writer.WriteLine(";");
					if (serializableMapping.DerivedMappings != null)
					{
						IndentedWriter writer15 = base.Writer;
						int indent = writer15.Indent;
						writer15.Indent = indent - 1;
						base.Writer.WriteLine("}");
						this.WriteDerivedSerializable(serializableMapping, serializableMapping, source, flag);
						this.WriteUnknownNode("UnknownNode", "null", null, true);
					}
				}
				else
				{
					bool flag2 = specialMapping.TypeDesc.FullName == typeof(XmlDocument).FullName;
					this.WriteSourceBeginTyped(source, specialMapping.TypeDesc);
					base.Writer.Write(flag2 ? "ReadXmlDocument(" : "ReadXmlNode(");
					base.Writer.Write(element.Any ? "false" : "true");
					base.Writer.Write(")");
					this.WriteSourceEnd(source);
					base.Writer.WriteLine(";");
				}
			}
			if (choice != null)
			{
				string csharpName = choice.Mapping.TypeDesc.CSharpName;
				base.Writer.Write(choiceSource);
				base.Writer.Write(" = ");
				CodeIdentifier.CheckValidIdentifier(choice.MemberIds[elementIndex]);
				base.Writer.Write(base.RaCodeGen.GetStringForEnumMember(csharpName, choice.MemberIds[elementIndex], choice.Mapping.TypeDesc.UseReflection));
				base.Writer.WriteLine(";");
			}
		}

		// Token: 0x06001D0C RID: 7436 RVA: 0x00090B20 File Offset: 0x0008ED20
		private void WriteDerivedSerializable(SerializableMapping head, SerializableMapping mapping, string source, bool isWrappedAny)
		{
			if (mapping == null)
			{
				return;
			}
			for (SerializableMapping serializableMapping = mapping.DerivedMappings; serializableMapping != null; serializableMapping = serializableMapping.NextDerivedMapping)
			{
				base.Writer.Write("else if (tser == null");
				base.Writer.Write(" || ");
				this.WriteQNameEqual("tser", serializableMapping.XsiType.Name, serializableMapping.XsiType.Namespace);
				base.Writer.WriteLine(") {");
				IndentedWriter writer = base.Writer;
				int indent = writer.Indent;
				writer.Indent = indent + 1;
				if (serializableMapping.Type != null)
				{
					if (head.Type.IsAssignableFrom(serializableMapping.Type))
					{
						this.WriteSourceBeginTyped(source, head.TypeDesc);
						base.Writer.Write("ReadSerializable(( ");
						base.Writer.Write(typeof(IXmlSerializable).FullName);
						base.Writer.Write(")");
						base.Writer.Write(base.RaCodeGen.GetStringForCreateInstance(serializableMapping.TypeDesc.CSharpName, serializableMapping.TypeDesc.UseReflection, serializableMapping.TypeDesc.CannotNew, false));
						if (isWrappedAny)
						{
							base.Writer.WriteLine(", true");
						}
						base.Writer.Write(")");
						this.WriteSourceEnd(source);
						base.Writer.WriteLine(";");
					}
					else
					{
						base.Writer.Write("throw CreateBadDerivationException(");
						base.WriteQuotedCSharpString(serializableMapping.XsiType.Name);
						base.Writer.Write(", ");
						base.WriteQuotedCSharpString(serializableMapping.XsiType.Namespace);
						base.Writer.Write(", ");
						base.WriteQuotedCSharpString(head.XsiType.Name);
						base.Writer.Write(", ");
						base.WriteQuotedCSharpString(head.XsiType.Namespace);
						base.Writer.Write(", ");
						base.WriteQuotedCSharpString(serializableMapping.Type.FullName);
						base.Writer.Write(", ");
						base.WriteQuotedCSharpString(head.Type.FullName);
						base.Writer.WriteLine(");");
					}
				}
				else
				{
					base.Writer.WriteLine("// missing real mapping for " + serializableMapping.XsiType);
					base.Writer.Write("throw CreateMissingIXmlSerializableType(");
					base.WriteQuotedCSharpString(serializableMapping.XsiType.Name);
					base.Writer.Write(", ");
					base.WriteQuotedCSharpString(serializableMapping.XsiType.Namespace);
					base.Writer.Write(", ");
					base.WriteQuotedCSharpString(head.Type.FullName);
					base.Writer.WriteLine(");");
				}
				IndentedWriter writer2 = base.Writer;
				indent = writer2.Indent;
				writer2.Indent = indent - 1;
				base.Writer.WriteLine("}");
				this.WriteDerivedSerializable(head, serializableMapping, source, isWrappedAny);
			}
		}

		// Token: 0x06001D0D RID: 7437 RVA: 0x00090E30 File Offset: 0x0008F030
		private int WriteWhileNotLoopStart()
		{
			base.Writer.WriteLine("Reader.MoveToContent();");
			int result = this.WriteWhileLoopStartCheck();
			base.Writer.Write("while (Reader.NodeType != ");
			base.Writer.Write(typeof(XmlNodeType).FullName);
			base.Writer.Write(".EndElement && Reader.NodeType != ");
			base.Writer.Write(typeof(XmlNodeType).FullName);
			base.Writer.WriteLine(".None) {");
			return result;
		}

		// Token: 0x06001D0E RID: 7438 RVA: 0x00090EBC File Offset: 0x0008F0BC
		private void WriteWhileLoopEnd(int loopIndex)
		{
			this.WriteWhileLoopEndCheck(loopIndex);
			IndentedWriter writer = base.Writer;
			int indent = writer.Indent;
			writer.Indent = indent - 1;
			base.Writer.WriteLine("}");
		}

		// Token: 0x06001D0F RID: 7439 RVA: 0x00090EF8 File Offset: 0x0008F0F8
		private int WriteWhileLoopStartCheck()
		{
			base.Writer.WriteLine(string.Format(CultureInfo.InvariantCulture, "int whileIterations{0} = 0;", new object[]
			{
				this.nextWhileLoopIndex
			}));
			base.Writer.WriteLine(string.Format(CultureInfo.InvariantCulture, "int readerCount{0} = ReaderCount;", new object[]
			{
				this.nextWhileLoopIndex
			}));
			int num = this.nextWhileLoopIndex;
			this.nextWhileLoopIndex = num + 1;
			return num;
		}

		// Token: 0x06001D10 RID: 7440 RVA: 0x00090F72 File Offset: 0x0008F172
		private void WriteWhileLoopEndCheck(int loopIndex)
		{
			base.Writer.WriteLine(string.Format(CultureInfo.InvariantCulture, "CheckReaderCount(ref whileIterations{0}, ref readerCount{1});", new object[]
			{
				loopIndex,
				loopIndex
			}));
		}

		// Token: 0x06001D11 RID: 7441 RVA: 0x00090FA6 File Offset: 0x0008F1A6
		private void WriteParamsRead(int length)
		{
			base.Writer.Write("bool[] paramsRead = new bool[");
			base.Writer.Write(length.ToString(CultureInfo.InvariantCulture));
			base.Writer.WriteLine("];");
		}

		// Token: 0x06001D12 RID: 7442 RVA: 0x00090FE0 File Offset: 0x0008F1E0
		private void WriteReadNonRoots()
		{
			base.Writer.WriteLine("Reader.MoveToContent();");
			int loopIndex = this.WriteWhileLoopStartCheck();
			base.Writer.Write("while (Reader.NodeType == ");
			base.Writer.Write(typeof(XmlNodeType).FullName);
			base.Writer.WriteLine(".Element) {");
			IndentedWriter writer = base.Writer;
			int indent = writer.Indent;
			writer.Indent = indent + 1;
			base.Writer.Write("string root = Reader.GetAttribute(\"root\", \"");
			base.Writer.Write("http://schemas.xmlsoap.org/soap/encoding/");
			base.Writer.WriteLine("\");");
			base.Writer.Write("if (root == null || ");
			base.Writer.Write(typeof(XmlConvert).FullName);
			base.Writer.WriteLine(".ToBoolean(root)) break;");
			base.Writer.WriteLine("ReadReferencedElement();");
			base.Writer.WriteLine("Reader.MoveToContent();");
			this.WriteWhileLoopEnd(loopIndex);
		}

		// Token: 0x06001D13 RID: 7443 RVA: 0x000910E4 File Offset: 0x0008F2E4
		private void WriteBooleanValue(bool value)
		{
			base.Writer.Write(value ? "true" : "false");
		}

		// Token: 0x06001D14 RID: 7444 RVA: 0x00091100 File Offset: 0x0008F300
		private void WriteInitCheckTypeHrefList(string source)
		{
			base.Writer.Write(typeof(ArrayList).FullName);
			base.Writer.Write(" ");
			base.Writer.Write(source);
			base.Writer.Write(" = new ");
			base.Writer.Write(typeof(ArrayList).FullName);
			base.Writer.WriteLine("();");
			base.Writer.Write(typeof(ArrayList).FullName);
			base.Writer.Write(" ");
			base.Writer.Write(source);
			base.Writer.Write("IsObject = new ");
			base.Writer.Write(typeof(ArrayList).FullName);
			base.Writer.WriteLine("();");
		}

		// Token: 0x06001D15 RID: 7445 RVA: 0x000911F0 File Offset: 0x0008F3F0
		private void WriteHandleHrefList(XmlSerializationReaderCodeGen.Member[] members, string listSource)
		{
			base.Writer.WriteLine("int isObjectIndex = 0;");
			base.Writer.Write("foreach (object obj in ");
			base.Writer.Write(listSource);
			base.Writer.WriteLine(") {");
			IndentedWriter writer = base.Writer;
			int indent = writer.Indent;
			writer.Indent = indent + 1;
			base.Writer.WriteLine("bool isReferenced = true;");
			base.Writer.Write("bool isObject = (bool)");
			base.Writer.Write(listSource);
			base.Writer.WriteLine("IsObject[isObjectIndex++];");
			base.Writer.WriteLine("object refObj = isObject ? obj : GetTarget((string)obj);");
			base.Writer.WriteLine("if (refObj == null) continue;");
			base.Writer.Write(typeof(Type).FullName);
			base.Writer.WriteLine(" refObjType = refObj.GetType();");
			base.Writer.WriteLine("string refObjId = null;");
			this.WriteMemberElementsIf(members, null, "isReferenced = false;", "refObj");
			base.Writer.WriteLine("if (isObject && isReferenced) Referenced(refObj); // need to mark this obj as ref'd since we didn't do GetTarget");
			IndentedWriter writer2 = base.Writer;
			indent = writer2.Indent;
			writer2.Indent = indent - 1;
			base.Writer.WriteLine("}");
		}

		// Token: 0x06001D16 RID: 7446 RVA: 0x0009132C File Offset: 0x0008F52C
		private void WriteIfNotSoapRoot(string source)
		{
			base.Writer.Write("if (Reader.GetAttribute(\"root\", \"");
			base.Writer.Write("http://schemas.xmlsoap.org/soap/encoding/");
			base.Writer.WriteLine("\") == \"0\") {");
			IndentedWriter writer = base.Writer;
			int indent = writer.Indent;
			writer.Indent = indent + 1;
			base.Writer.WriteLine(source);
			IndentedWriter writer2 = base.Writer;
			indent = writer2.Indent;
			writer2.Indent = indent - 1;
			base.Writer.WriteLine("}");
		}

		// Token: 0x06001D17 RID: 7447 RVA: 0x000913B0 File Offset: 0x0008F5B0
		private void WriteCreateMapping(TypeMapping mapping, string local)
		{
			string csharpName = mapping.TypeDesc.CSharpName;
			bool useReflection = mapping.TypeDesc.UseReflection;
			bool cannotNew = mapping.TypeDesc.CannotNew;
			base.Writer.Write(useReflection ? "object" : csharpName);
			base.Writer.Write(" ");
			base.Writer.Write(local);
			base.Writer.WriteLine(";");
			if (cannotNew)
			{
				base.Writer.WriteLine("try {");
				IndentedWriter writer = base.Writer;
				int indent = writer.Indent;
				writer.Indent = indent + 1;
			}
			base.Writer.Write(local);
			base.Writer.Write(" = ");
			base.Writer.Write(base.RaCodeGen.GetStringForCreateInstance(csharpName, useReflection, mapping.TypeDesc.CannotNew, true));
			base.Writer.WriteLine(";");
			if (cannotNew)
			{
				this.WriteCatchException(typeof(MissingMethodException));
				IndentedWriter writer2 = base.Writer;
				int indent = writer2.Indent;
				writer2.Indent = indent + 1;
				base.Writer.Write("throw CreateInaccessibleConstructorException(");
				base.WriteQuotedCSharpString(csharpName);
				base.Writer.WriteLine(");");
				this.WriteCatchException(typeof(SecurityException));
				IndentedWriter writer3 = base.Writer;
				indent = writer3.Indent;
				writer3.Indent = indent + 1;
				base.Writer.Write("throw CreateCtorHasSecurityException(");
				base.WriteQuotedCSharpString(csharpName);
				base.Writer.WriteLine(");");
				IndentedWriter writer4 = base.Writer;
				indent = writer4.Indent;
				writer4.Indent = indent - 1;
				base.Writer.WriteLine("}");
			}
		}

		// Token: 0x06001D18 RID: 7448 RVA: 0x00091560 File Offset: 0x0008F760
		private void WriteCatchException(Type exceptionType)
		{
			IndentedWriter writer = base.Writer;
			int indent = writer.Indent;
			writer.Indent = indent - 1;
			base.Writer.WriteLine("}");
			base.Writer.Write("catch (");
			base.Writer.Write(exceptionType.FullName);
			base.Writer.WriteLine(") {");
		}

		// Token: 0x06001D19 RID: 7449 RVA: 0x000915C4 File Offset: 0x0008F7C4
		private void WriteCatchCastException(TypeDesc typeDesc, string source, string id)
		{
			this.WriteCatchException(typeof(InvalidCastException));
			IndentedWriter writer = base.Writer;
			int indent = writer.Indent;
			writer.Indent = indent + 1;
			base.Writer.Write("throw CreateInvalidCastException(");
			base.Writer.Write(base.RaCodeGen.GetStringForTypeof(typeDesc.CSharpName, typeDesc.UseReflection));
			base.Writer.Write(", ");
			base.Writer.Write(source);
			if (id == null)
			{
				base.Writer.WriteLine(", null);");
			}
			else
			{
				base.Writer.Write(", (string)");
				base.Writer.Write(id);
				base.Writer.WriteLine(");");
			}
			IndentedWriter writer2 = base.Writer;
			indent = writer2.Indent;
			writer2.Indent = indent - 1;
			base.Writer.WriteLine("}");
		}

		// Token: 0x06001D1A RID: 7450 RVA: 0x000916AA File Offset: 0x0008F8AA
		private void WriteArrayLocalDecl(string typeName, string variableName, string initValue, TypeDesc arrayTypeDesc)
		{
			base.RaCodeGen.WriteArrayLocalDecl(typeName, variableName, initValue, arrayTypeDesc);
		}

		// Token: 0x06001D1B RID: 7451 RVA: 0x000916BC File Offset: 0x0008F8BC
		private void WriteCreateInstance(string escapedName, string source, bool useReflection, bool ctorInaccessible)
		{
			base.RaCodeGen.WriteCreateInstance(escapedName, source, useReflection, ctorInaccessible);
		}

		// Token: 0x06001D1C RID: 7452 RVA: 0x000916CE File Offset: 0x0008F8CE
		private void WriteLocalDecl(string typeFullName, string variableName, string initValue, bool useReflection)
		{
			base.RaCodeGen.WriteLocalDecl(typeFullName, variableName, initValue, useReflection);
		}

		// Token: 0x04000CB4 RID: 3252
		private Hashtable idNames = new Hashtable();

		// Token: 0x04000CB5 RID: 3253
		private Hashtable enums;

		// Token: 0x04000CB6 RID: 3254
		private Hashtable createMethods = new Hashtable();

		// Token: 0x04000CB7 RID: 3255
		private int nextCreateMethodNumber;

		// Token: 0x04000CB8 RID: 3256
		private int nextIdNumber;

		// Token: 0x04000CB9 RID: 3257
		private int nextWhileLoopIndex;

		// Token: 0x02000482 RID: 1154
		private class CreateCollectionInfo
		{
			// Token: 0x060030D8 RID: 12504 RVA: 0x0011DC12 File Offset: 0x0011BE12
			internal CreateCollectionInfo(string name, TypeDesc td)
			{
				this.name = name;
				this.td = td;
			}

			// Token: 0x17000A47 RID: 2631
			// (get) Token: 0x060030D9 RID: 12505 RVA: 0x0011DC28 File Offset: 0x0011BE28
			internal string Name
			{
				get
				{
					return this.name;
				}
			}

			// Token: 0x17000A48 RID: 2632
			// (get) Token: 0x060030DA RID: 12506 RVA: 0x0011DC30 File Offset: 0x0011BE30
			internal TypeDesc TypeDesc
			{
				get
				{
					return this.td;
				}
			}

			// Token: 0x04001DFE RID: 7678
			private string name;

			// Token: 0x04001DFF RID: 7679
			private TypeDesc td;
		}

		// Token: 0x02000483 RID: 1155
		private class Member
		{
			// Token: 0x060030DB RID: 12507 RVA: 0x0011DC38 File Offset: 0x0011BE38
			internal Member(XmlSerializationReaderCodeGen outerClass, string source, string arrayName, int i, MemberMapping mapping) : this(outerClass, source, null, arrayName, i, mapping, false, null)
			{
			}

			// Token: 0x060030DC RID: 12508 RVA: 0x0011DC58 File Offset: 0x0011BE58
			internal Member(XmlSerializationReaderCodeGen outerClass, string source, string arrayName, int i, MemberMapping mapping, string choiceSource) : this(outerClass, source, null, arrayName, i, mapping, false, choiceSource)
			{
			}

			// Token: 0x060030DD RID: 12509 RVA: 0x0011DC78 File Offset: 0x0011BE78
			internal Member(XmlSerializationReaderCodeGen outerClass, string source, string arraySource, string arrayName, int i, MemberMapping mapping) : this(outerClass, source, arraySource, arrayName, i, mapping, false, null)
			{
			}

			// Token: 0x060030DE RID: 12510 RVA: 0x0011DC98 File Offset: 0x0011BE98
			internal Member(XmlSerializationReaderCodeGen outerClass, string source, string arraySource, string arrayName, int i, MemberMapping mapping, string choiceSource) : this(outerClass, source, arraySource, arrayName, i, mapping, false, choiceSource)
			{
			}

			// Token: 0x060030DF RID: 12511 RVA: 0x0011DCB8 File Offset: 0x0011BEB8
			internal Member(XmlSerializationReaderCodeGen outerClass, string source, string arrayName, int i, MemberMapping mapping, bool multiRef) : this(outerClass, source, null, arrayName, i, mapping, multiRef, null)
			{
			}

			// Token: 0x060030E0 RID: 12512 RVA: 0x0011DCD8 File Offset: 0x0011BED8
			internal Member(XmlSerializationReaderCodeGen outerClass, string source, string arraySource, string arrayName, int i, MemberMapping mapping, bool multiRef, string choiceSource)
			{
				this.source = source;
				this.arrayName = arrayName + "_" + i.ToString(CultureInfo.InvariantCulture);
				this.choiceArrayName = "choice_" + this.arrayName;
				this.choiceSource = choiceSource;
				ElementAccessor[] elements = mapping.Elements;
				if (mapping.TypeDesc.IsArrayLike)
				{
					if (arraySource != null)
					{
						this.arraySource = arraySource;
					}
					else
					{
						this.arraySource = outerClass.GetArraySource(mapping.TypeDesc, this.arrayName, multiRef);
					}
					this.isArray = mapping.TypeDesc.IsArray;
					this.isList = !this.isArray;
					if (mapping.ChoiceIdentifier != null)
					{
						this.choiceArraySource = outerClass.GetArraySource(mapping.TypeDesc, this.choiceArrayName, multiRef);
						string text = this.choiceArrayName;
						string text2 = "c" + text;
						bool useReflection = mapping.ChoiceIdentifier.Mapping.TypeDesc.UseReflection;
						string csharpName = mapping.ChoiceIdentifier.Mapping.TypeDesc.CSharpName;
						string text3 = useReflection ? "" : ("(" + csharpName + "[])");
						string str = string.Concat(new string[]
						{
							text,
							" = ",
							text3,
							"EnsureArrayIndex(",
							text,
							", ",
							text2,
							", ",
							outerClass.RaCodeGen.GetStringForTypeof(csharpName, useReflection),
							");"
						});
						this.choiceArraySource = str + outerClass.RaCodeGen.GetStringForArrayMember(text, text2 + "++", mapping.ChoiceIdentifier.Mapping.TypeDesc);
					}
					else
					{
						this.choiceArraySource = this.choiceSource;
					}
				}
				else
				{
					this.arraySource = ((arraySource == null) ? source : arraySource);
					this.choiceArraySource = this.choiceSource;
				}
				this.mapping = mapping;
			}

			// Token: 0x17000A49 RID: 2633
			// (get) Token: 0x060030E1 RID: 12513 RVA: 0x0011DEDB File Offset: 0x0011C0DB
			internal MemberMapping Mapping
			{
				get
				{
					return this.mapping;
				}
			}

			// Token: 0x17000A4A RID: 2634
			// (get) Token: 0x060030E2 RID: 12514 RVA: 0x0011DEE3 File Offset: 0x0011C0E3
			internal string Source
			{
				get
				{
					return this.source;
				}
			}

			// Token: 0x17000A4B RID: 2635
			// (get) Token: 0x060030E3 RID: 12515 RVA: 0x0011DEEB File Offset: 0x0011C0EB
			internal string ArrayName
			{
				get
				{
					return this.arrayName;
				}
			}

			// Token: 0x17000A4C RID: 2636
			// (get) Token: 0x060030E4 RID: 12516 RVA: 0x0011DEF3 File Offset: 0x0011C0F3
			internal string ArraySource
			{
				get
				{
					return this.arraySource;
				}
			}

			// Token: 0x17000A4D RID: 2637
			// (get) Token: 0x060030E5 RID: 12517 RVA: 0x0011DEFB File Offset: 0x0011C0FB
			internal bool IsList
			{
				get
				{
					return this.isList;
				}
			}

			// Token: 0x17000A4E RID: 2638
			// (get) Token: 0x060030E6 RID: 12518 RVA: 0x0011DF03 File Offset: 0x0011C103
			internal bool IsArrayLike
			{
				get
				{
					return this.isArray || this.isList;
				}
			}

			// Token: 0x17000A4F RID: 2639
			// (get) Token: 0x060030E7 RID: 12519 RVA: 0x0011DF15 File Offset: 0x0011C115
			// (set) Token: 0x060030E8 RID: 12520 RVA: 0x0011DF1D File Offset: 0x0011C11D
			internal bool IsNullable
			{
				get
				{
					return this.isNullable;
				}
				set
				{
					this.isNullable = value;
				}
			}

			// Token: 0x17000A50 RID: 2640
			// (get) Token: 0x060030E9 RID: 12521 RVA: 0x0011DF26 File Offset: 0x0011C126
			// (set) Token: 0x060030EA RID: 12522 RVA: 0x0011DF2E File Offset: 0x0011C12E
			internal bool MultiRef
			{
				get
				{
					return this.multiRef;
				}
				set
				{
					this.multiRef = value;
				}
			}

			// Token: 0x17000A51 RID: 2641
			// (get) Token: 0x060030EB RID: 12523 RVA: 0x0011DF37 File Offset: 0x0011C137
			// (set) Token: 0x060030EC RID: 12524 RVA: 0x0011DF3F File Offset: 0x0011C13F
			internal int FixupIndex
			{
				get
				{
					return this.fixupIndex;
				}
				set
				{
					this.fixupIndex = value;
				}
			}

			// Token: 0x17000A52 RID: 2642
			// (get) Token: 0x060030ED RID: 12525 RVA: 0x0011DF48 File Offset: 0x0011C148
			// (set) Token: 0x060030EE RID: 12526 RVA: 0x0011DF50 File Offset: 0x0011C150
			internal string ParamsReadSource
			{
				get
				{
					return this.paramsReadSource;
				}
				set
				{
					this.paramsReadSource = value;
				}
			}

			// Token: 0x17000A53 RID: 2643
			// (get) Token: 0x060030EF RID: 12527 RVA: 0x0011DF59 File Offset: 0x0011C159
			// (set) Token: 0x060030F0 RID: 12528 RVA: 0x0011DF61 File Offset: 0x0011C161
			internal string CheckSpecifiedSource
			{
				get
				{
					return this.checkSpecifiedSource;
				}
				set
				{
					this.checkSpecifiedSource = value;
				}
			}

			// Token: 0x17000A54 RID: 2644
			// (get) Token: 0x060030F1 RID: 12529 RVA: 0x0011DF6A File Offset: 0x0011C16A
			internal string ChoiceSource
			{
				get
				{
					return this.choiceSource;
				}
			}

			// Token: 0x17000A55 RID: 2645
			// (get) Token: 0x060030F2 RID: 12530 RVA: 0x0011DF72 File Offset: 0x0011C172
			internal string ChoiceArrayName
			{
				get
				{
					return this.choiceArrayName;
				}
			}

			// Token: 0x17000A56 RID: 2646
			// (get) Token: 0x060030F3 RID: 12531 RVA: 0x0011DF7A File Offset: 0x0011C17A
			internal string ChoiceArraySource
			{
				get
				{
					return this.choiceArraySource;
				}
			}

			// Token: 0x04001E00 RID: 7680
			private string source;

			// Token: 0x04001E01 RID: 7681
			private string arrayName;

			// Token: 0x04001E02 RID: 7682
			private string arraySource;

			// Token: 0x04001E03 RID: 7683
			private string choiceArrayName;

			// Token: 0x04001E04 RID: 7684
			private string choiceSource;

			// Token: 0x04001E05 RID: 7685
			private string choiceArraySource;

			// Token: 0x04001E06 RID: 7686
			private MemberMapping mapping;

			// Token: 0x04001E07 RID: 7687
			private bool isArray;

			// Token: 0x04001E08 RID: 7688
			private bool isList;

			// Token: 0x04001E09 RID: 7689
			private bool isNullable;

			// Token: 0x04001E0A RID: 7690
			private bool multiRef;

			// Token: 0x04001E0B RID: 7691
			private int fixupIndex = -1;

			// Token: 0x04001E0C RID: 7692
			private string paramsReadSource;

			// Token: 0x04001E0D RID: 7693
			private string checkSpecifiedSource;
		}
	}
}
