using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json.Converters
{
	// Token: 0x0200002B RID: 43
	public class XmlNodeConverter : JsonConverter
	{
		// Token: 0x17000049 RID: 73
		// (get) Token: 0x060001E7 RID: 487 RVA: 0x00008A7C File Offset: 0x00006C7C
		// (set) Token: 0x060001E8 RID: 488 RVA: 0x00008A84 File Offset: 0x00006C84
		public string DeserializeRootElementName { get; set; }

		// Token: 0x060001E9 RID: 489 RVA: 0x00008A90 File Offset: 0x00006C90
		public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
		{
			XmlNode xmlNode = value as XmlNode;
			if (xmlNode == null)
			{
				throw new ArgumentException("Value must be an XmlNode", "value");
			}
			writer.WriteStartObject();
			this.SerializeNode(writer, xmlNode, true);
			writer.WriteEndObject();
		}

		// Token: 0x060001EA RID: 490 RVA: 0x00008AD4 File Offset: 0x00006CD4
		private string GetPropertyName(XmlNode node)
		{
			switch (node.NodeType)
			{
			case XmlNodeType.Element:
				return node.Name;
			case XmlNodeType.Attribute:
				return "@" + node.Name;
			case XmlNodeType.Text:
				return "#text";
			case XmlNodeType.CDATA:
				return "#cdata-section";
			case XmlNodeType.ProcessingInstruction:
				return "?" + node.Name;
			case XmlNodeType.Comment:
				return "#comment";
			case XmlNodeType.Whitespace:
				return "#whitespace";
			case XmlNodeType.SignificantWhitespace:
				return "#significant-whitespace";
			case XmlNodeType.XmlDeclaration:
				return "?xml";
			}
			throw new JsonSerializationException("Unexpected XmlNodeType when getting node name: " + node.NodeType);
		}

		// Token: 0x060001EB RID: 491 RVA: 0x00008BA4 File Offset: 0x00006DA4
		private void SerializeGroupedNodes(JsonWriter writer, XmlNode node)
		{
			Dictionary<string, List<XmlNode>> dictionary = new Dictionary<string, List<XmlNode>>();
			for (int i = 0; i < node.ChildNodes.Count; i++)
			{
				XmlNode xmlNode = node.ChildNodes[i];
				string propertyName = this.GetPropertyName(xmlNode);
				List<XmlNode> list;
				if (!dictionary.TryGetValue(propertyName, out list))
				{
					list = new List<XmlNode>();
					dictionary.Add(propertyName, list);
				}
				list.Add(xmlNode);
			}
			foreach (KeyValuePair<string, List<XmlNode>> keyValuePair in dictionary)
			{
				List<XmlNode> value = keyValuePair.Value;
				bool flag;
				if (value.Count == 1)
				{
					XmlNode xmlNode2 = value[0];
					XmlAttribute xmlAttribute = (xmlNode2.Attributes != null) ? xmlNode2.Attributes["Array", "http://james.newtonking.com/projects/json"] : null;
					flag = (xmlAttribute != null && XmlConvert.ToBoolean(xmlAttribute.Value));
				}
				else
				{
					flag = true;
				}
				if (!flag)
				{
					this.SerializeNode(writer, value[0], true);
				}
				else
				{
					string key = keyValuePair.Key;
					writer.WritePropertyName(key);
					writer.WriteStartArray();
					for (int j = 0; j < value.Count; j++)
					{
						this.SerializeNode(writer, value[j], false);
					}
					writer.WriteEndArray();
				}
			}
		}

		// Token: 0x060001EC RID: 492 RVA: 0x00008D24 File Offset: 0x00006F24
		private void SerializeNode(JsonWriter writer, XmlNode node, bool writePropertyName)
		{
			switch (node.NodeType)
			{
			case XmlNodeType.Element:
				if (writePropertyName)
				{
					writer.WritePropertyName(node.Name);
				}
				if (this.ValueAttributes(node.Attributes).Count<XmlAttribute>() == 0 && node.ChildNodes.Count == 1 && node.ChildNodes[0].NodeType == XmlNodeType.Text)
				{
					writer.WriteValue(node.ChildNodes[0].Value);
					return;
				}
				if (node.ChildNodes.Count == 0 && CollectionUtils.IsNullOrEmpty(node.Attributes))
				{
					writer.WriteNull();
					return;
				}
				if ((from x in node.ChildNodes.OfType<XmlElement>()
				where x.Name.StartsWith("-")
				select x).Count<XmlElement>() > 1)
				{
					XmlElement xmlElement = (from x in node.ChildNodes.OfType<XmlElement>()
					where x.Name.StartsWith("-")
					select x).First<XmlElement>();
					string name = xmlElement.Name.Substring(1);
					writer.WriteStartConstructor(name);
					for (int i = 0; i < node.ChildNodes.Count; i++)
					{
						this.SerializeNode(writer, node.ChildNodes[i], false);
					}
					writer.WriteEndConstructor();
					return;
				}
				writer.WriteStartObject();
				for (int j = 0; j < node.Attributes.Count; j++)
				{
					this.SerializeNode(writer, node.Attributes[j], true);
				}
				this.SerializeGroupedNodes(writer, node);
				writer.WriteEndObject();
				return;
			case XmlNodeType.Attribute:
			case XmlNodeType.Text:
			case XmlNodeType.CDATA:
			case XmlNodeType.ProcessingInstruction:
			case XmlNodeType.Whitespace:
			case XmlNodeType.SignificantWhitespace:
				if (node.Prefix == "xmlns" && node.Value == "http://james.newtonking.com/projects/json")
				{
					return;
				}
				if (node.NamespaceURI == "http://james.newtonking.com/projects/json")
				{
					return;
				}
				if (writePropertyName)
				{
					writer.WritePropertyName(this.GetPropertyName(node));
				}
				writer.WriteValue(node.Value);
				return;
			case XmlNodeType.Comment:
				if (writePropertyName)
				{
					writer.WriteComment(node.Value);
					return;
				}
				return;
			case XmlNodeType.Document:
			case XmlNodeType.DocumentFragment:
				this.SerializeGroupedNodes(writer, node);
				return;
			case XmlNodeType.XmlDeclaration:
			{
				XmlDeclaration xmlDeclaration = (XmlDeclaration)node;
				writer.WritePropertyName(this.GetPropertyName(node));
				writer.WriteStartObject();
				if (!string.IsNullOrEmpty(xmlDeclaration.Version))
				{
					writer.WritePropertyName("@version");
					writer.WriteValue(xmlDeclaration.Version);
				}
				if (!string.IsNullOrEmpty(xmlDeclaration.Encoding))
				{
					writer.WritePropertyName("@encoding");
					writer.WriteValue(xmlDeclaration.Encoding);
				}
				if (!string.IsNullOrEmpty(xmlDeclaration.Standalone))
				{
					writer.WritePropertyName("@standalone");
					writer.WriteValue(xmlDeclaration.Standalone);
				}
				writer.WriteEndObject();
				return;
			}
			}
			throw new JsonSerializationException("Unexpected XmlNodeType when serializing nodes: " + node.NodeType);
		}

		// Token: 0x060001ED RID: 493 RVA: 0x00009054 File Offset: 0x00007254
		public override object ReadJson(JsonReader reader, Type objectType, JsonSerializer serializer)
		{
			if (objectType != typeof(XmlDocument))
			{
				throw new JsonSerializationException("XmlNodeConverter only supports deserializing XmlDocuments");
			}
			XmlDocument xmlDocument = new XmlDocument();
			XmlNamespaceManager manager = new XmlNamespaceManager(xmlDocument.NameTable);
			XmlNode xmlNode;
			if (!string.IsNullOrEmpty(this.DeserializeRootElementName))
			{
				xmlNode = xmlDocument.CreateElement(this.DeserializeRootElementName);
				xmlDocument.AppendChild(xmlNode);
			}
			else
			{
				xmlNode = xmlDocument;
			}
			if (reader.TokenType != JsonToken.StartObject)
			{
				throw new JsonSerializationException("XmlNodeConverter can only convert JSON that begins with an object.");
			}
			reader.Read();
			this.DeserializeNode(reader, xmlDocument, manager, xmlNode);
			return xmlDocument;
		}

		// Token: 0x060001EE RID: 494 RVA: 0x000090E8 File Offset: 0x000072E8
		private void DeserializeValue(JsonReader reader, XmlDocument document, XmlNamespaceManager manager, string propertyName, XmlNode currentNode)
		{
			if (propertyName != null)
			{
				if (propertyName == "#text")
				{
					currentNode.AppendChild(document.CreateTextNode(reader.Value.ToString()));
					return;
				}
				if (propertyName == "#cdata-section")
				{
					currentNode.AppendChild(document.CreateCDataSection(reader.Value.ToString()));
					return;
				}
				if (propertyName == "#whitespace")
				{
					currentNode.AppendChild(document.CreateWhitespace(reader.Value.ToString()));
					return;
				}
				if (propertyName == "#significant-whitespace")
				{
					currentNode.AppendChild(document.CreateSignificantWhitespace(reader.Value.ToString()));
					return;
				}
			}
			if (!string.IsNullOrEmpty(propertyName) && propertyName[0] == '?')
			{
				if (propertyName == "?xml")
				{
					string version = null;
					string encoding = null;
					string standalone = null;
					while (reader.Read() && reader.TokenType != JsonToken.EndObject)
					{
						string a;
						if ((a = reader.Value.ToString()) != null)
						{
							if (a == "@version")
							{
								reader.Read();
								version = reader.Value.ToString();
								continue;
							}
							if (a == "@encoding")
							{
								reader.Read();
								encoding = reader.Value.ToString();
								continue;
							}
							if (a == "@standalone")
							{
								reader.Read();
								standalone = reader.Value.ToString();
								continue;
							}
						}
						throw new JsonSerializationException("Unexpected property name encountered while deserializing XmlDeclaration: " + reader.Value);
					}
					XmlDeclaration newChild = document.CreateXmlDeclaration(version, encoding, standalone);
					currentNode.AppendChild(newChild);
					return;
				}
				XmlProcessingInstruction newChild2 = document.CreateProcessingInstruction(propertyName.Substring(1), reader.Value.ToString());
				currentNode.AppendChild(newChild2);
				return;
			}
			else
			{
				bool flag = false;
				bool flag2 = false;
				string prefix = this.GetPrefix(propertyName);
				Dictionary<string, string> dictionary = new Dictionary<string, string>();
				if (reader.TokenType == JsonToken.StartArray)
				{
					XmlElement xmlElement = this.CreateElement(propertyName, document, prefix, manager);
					currentNode.AppendChild(xmlElement);
					while (reader.Read() && reader.TokenType != JsonToken.EndArray)
					{
						this.DeserializeValue(reader, document, manager, propertyName, xmlElement);
					}
					return;
				}
				if (reader.TokenType != JsonToken.String && reader.TokenType != JsonToken.Null && reader.TokenType != JsonToken.Boolean && reader.TokenType != JsonToken.Integer && reader.TokenType != JsonToken.Float && reader.TokenType != JsonToken.Date && reader.TokenType != JsonToken.StartConstructor)
				{
					while (!flag && !flag2 && reader.Read())
					{
						JsonToken tokenType = reader.TokenType;
						if (tokenType != JsonToken.PropertyName)
						{
							if (tokenType != JsonToken.EndObject)
							{
								throw new JsonSerializationException("Unexpected JsonToken: " + reader.TokenType);
							}
							flag2 = true;
						}
						else
						{
							string text = reader.Value.ToString();
							if (text[0] == '@')
							{
								text = text.Substring(1);
								reader.Read();
								string text2 = reader.Value.ToString();
								dictionary.Add(text, text2);
								string prefix2;
								if (this.IsNamespaceAttribute(text, out prefix2))
								{
									manager.AddNamespace(prefix2, text2);
								}
							}
							else
							{
								flag = true;
							}
						}
					}
				}
				XmlElement xmlElement2 = this.CreateElement(propertyName, document, prefix, manager);
				currentNode.AppendChild(xmlElement2);
				foreach (KeyValuePair<string, string> keyValuePair in dictionary)
				{
					string prefix3 = this.GetPrefix(keyValuePair.Key);
					XmlAttribute xmlAttribute = (!string.IsNullOrEmpty(prefix3)) ? document.CreateAttribute(keyValuePair.Key, manager.LookupNamespace(prefix3)) : document.CreateAttribute(keyValuePair.Key);
					xmlAttribute.Value = keyValuePair.Value;
					xmlElement2.SetAttributeNode(xmlAttribute);
				}
				if (reader.TokenType == JsonToken.String)
				{
					xmlElement2.AppendChild(document.CreateTextNode(reader.Value.ToString()));
					return;
				}
				if (reader.TokenType == JsonToken.Integer)
				{
					xmlElement2.AppendChild(document.CreateTextNode(XmlConvert.ToString((long)reader.Value)));
					return;
				}
				if (reader.TokenType == JsonToken.Float)
				{
					xmlElement2.AppendChild(document.CreateTextNode(XmlConvert.ToString((double)reader.Value)));
					return;
				}
				if (reader.TokenType == JsonToken.Boolean)
				{
					xmlElement2.AppendChild(document.CreateTextNode(XmlConvert.ToString((bool)reader.Value)));
					return;
				}
				if (reader.TokenType == JsonToken.Date)
				{
					DateTime value = (DateTime)reader.Value;
					xmlElement2.AppendChild(document.CreateTextNode(XmlConvert.ToString(value, DateTimeUtils.ToSerializationMode(value.Kind))));
					return;
				}
				if (reader.TokenType == JsonToken.Null)
				{
					return;
				}
				if (!flag2)
				{
					manager.PushScope();
					this.DeserializeNode(reader, document, manager, xmlElement2);
					manager.PopScope();
				}
				return;
			}
		}

		// Token: 0x060001EF RID: 495 RVA: 0x00009630 File Offset: 0x00007830
		private XmlElement CreateElement(string elementName, XmlDocument document, string elementPrefix, XmlNamespaceManager manager)
		{
			if (string.IsNullOrEmpty(elementPrefix))
			{
				return document.CreateElement(elementName);
			}
			return document.CreateElement(elementName, manager.LookupNamespace(elementPrefix));
		}

		// Token: 0x060001F0 RID: 496 RVA: 0x00009654 File Offset: 0x00007854
		private void DeserializeNode(JsonReader reader, XmlDocument document, XmlNamespaceManager manager, XmlNode currentNode)
		{
			JsonToken tokenType;
			for (;;)
			{
				tokenType = reader.TokenType;
				switch (tokenType)
				{
				case JsonToken.StartConstructor:
				{
					string str = reader.Value.ToString();
					while (reader.Read())
					{
						if (reader.TokenType == JsonToken.EndConstructor)
						{
							break;
						}
						this.DeserializeValue(reader, document, manager, "-" + str, currentNode);
					}
					goto IL_12B;
				}
				case JsonToken.PropertyName:
				{
					if (currentNode.NodeType == XmlNodeType.Document && document.DocumentElement != null)
					{
						goto Block_3;
					}
					string propertyName = reader.Value.ToString();
					reader.Read();
					if (reader.TokenType == JsonToken.StartArray)
					{
						while (reader.Read())
						{
							if (reader.TokenType == JsonToken.EndArray)
							{
								break;
							}
							this.DeserializeValue(reader, document, manager, propertyName, currentNode);
						}
						goto IL_12B;
					}
					this.DeserializeValue(reader, document, manager, propertyName, currentNode);
					goto IL_12B;
				}
				case JsonToken.Comment:
					currentNode.AppendChild(document.CreateComment((string)reader.Value));
					goto IL_12B;
				}
				break;
				IL_12B:
				if (reader.TokenType != JsonToken.PropertyName && !reader.Read())
				{
					return;
				}
			}
			switch (tokenType)
			{
			case JsonToken.EndObject:
			case JsonToken.EndArray:
				return;
			default:
				throw new JsonSerializationException("Unexpected JsonToken when deserializing node: " + reader.TokenType);
			}
			Block_3:
			throw new JsonSerializationException("JSON root object has multiple properties. The root object must have a single property in order to create a valid XML document. Consider specifing a DeserializeRootElementName.");
		}

		// Token: 0x060001F1 RID: 497 RVA: 0x000097A8 File Offset: 0x000079A8
		private bool IsNamespaceAttribute(string attributeName, out string prefix)
		{
			if (attributeName.StartsWith("xmlns", StringComparison.Ordinal))
			{
				if (attributeName.Length == 5)
				{
					prefix = string.Empty;
					return true;
				}
				if (attributeName[5] == ':')
				{
					prefix = attributeName.Substring(6, attributeName.Length - 6);
					return true;
				}
			}
			prefix = null;
			return false;
		}

		// Token: 0x060001F2 RID: 498 RVA: 0x00009804 File Offset: 0x00007A04
		private string GetPrefix(string qualifiedName)
		{
			int num = qualifiedName.IndexOf(':');
			if (num == -1 || num == 0 || qualifiedName.Length - 1 == num)
			{
				return string.Empty;
			}
			return qualifiedName.Substring(0, num);
		}

		// Token: 0x060001F3 RID: 499 RVA: 0x00009848 File Offset: 0x00007A48
		private IEnumerable<XmlAttribute> ValueAttributes(XmlAttributeCollection c)
		{
			return from a in c.OfType<XmlAttribute>()
			where a.NamespaceURI != "http://james.newtonking.com/projects/json"
			select a;
		}

		// Token: 0x060001F4 RID: 500 RVA: 0x00009878 File Offset: 0x00007A78
		public override bool CanConvert(Type valueType)
		{
			return typeof(XmlNode).IsAssignableFrom(valueType);
		}

		// Token: 0x0400008E RID: 142
		private const string TextName = "#text";

		// Token: 0x0400008F RID: 143
		private const string CommentName = "#comment";

		// Token: 0x04000090 RID: 144
		private const string CDataName = "#cdata-section";

		// Token: 0x04000091 RID: 145
		private const string WhitespaceName = "#whitespace";

		// Token: 0x04000092 RID: 146
		private const string SignificantWhitespaceName = "#significant-whitespace";

		// Token: 0x04000093 RID: 147
		private const string DeclarationName = "?xml";

		// Token: 0x04000094 RID: 148
		private const string JsonNamespaceUri = "http://james.newtonking.com/projects/json";
	}
}
