using System;
using System.Xml;

namespace System.Configuration
{
	// Token: 0x02000096 RID: 150
	public class NameValueSectionHandler : IConfigurationSectionHandler
	{
		// Token: 0x06000589 RID: 1417 RVA: 0x00022808 File Offset: 0x00020A08
		public object Create(object parent, object context, XmlNode section)
		{
			return NameValueSectionHandler.CreateStatic(parent, section, this.KeyAttributeName, this.ValueAttributeName);
		}

		// Token: 0x0600058A RID: 1418 RVA: 0x0002281D File Offset: 0x00020A1D
		internal static object CreateStatic(object parent, XmlNode section)
		{
			return NameValueSectionHandler.CreateStatic(parent, section, "key", "value");
		}

		// Token: 0x0600058B RID: 1419 RVA: 0x00022830 File Offset: 0x00020A30
		internal static object CreateStatic(object parent, XmlNode section, string keyAttriuteName, string valueAttributeName)
		{
			ReadOnlyNameValueCollection readOnlyNameValueCollection;
			if (parent == null)
			{
				readOnlyNameValueCollection = new ReadOnlyNameValueCollection(StringComparer.OrdinalIgnoreCase);
			}
			else
			{
				ReadOnlyNameValueCollection value = (ReadOnlyNameValueCollection)parent;
				readOnlyNameValueCollection = new ReadOnlyNameValueCollection(value);
			}
			HandlerBase.CheckForUnrecognizedAttributes(section);
			foreach (object obj in section.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (!HandlerBase.IsIgnorableAlsoCheckForNonElement(xmlNode))
				{
					if (xmlNode.Name == "add")
					{
						string name = HandlerBase.RemoveRequiredAttribute(xmlNode, keyAttriuteName);
						string value2 = HandlerBase.RemoveRequiredAttribute(xmlNode, valueAttributeName, true);
						HandlerBase.CheckForUnrecognizedAttributes(xmlNode);
						readOnlyNameValueCollection[name] = value2;
					}
					else if (xmlNode.Name == "remove")
					{
						string name2 = HandlerBase.RemoveRequiredAttribute(xmlNode, keyAttriuteName);
						HandlerBase.CheckForUnrecognizedAttributes(xmlNode);
						readOnlyNameValueCollection.Remove(name2);
					}
					else if (xmlNode.Name.Equals("clear"))
					{
						HandlerBase.CheckForUnrecognizedAttributes(xmlNode);
						readOnlyNameValueCollection.Clear();
					}
					else
					{
						HandlerBase.ThrowUnrecognizedElement(xmlNode);
					}
				}
			}
			readOnlyNameValueCollection.SetReadOnly();
			return readOnlyNameValueCollection;
		}

		// Token: 0x170000D2 RID: 210
		// (get) Token: 0x0600058C RID: 1420 RVA: 0x0002294C File Offset: 0x00020B4C
		protected virtual string KeyAttributeName
		{
			get
			{
				return "key";
			}
		}

		// Token: 0x170000D3 RID: 211
		// (get) Token: 0x0600058D RID: 1421 RVA: 0x00022953 File Offset: 0x00020B53
		protected virtual string ValueAttributeName
		{
			get
			{
				return "value";
			}
		}

		// Token: 0x04000C2F RID: 3119
		private const string defaultKeyAttribute = "key";

		// Token: 0x04000C30 RID: 3120
		private const string defaultValueAttribute = "value";
	}
}
