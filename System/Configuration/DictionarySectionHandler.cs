using System;
using System.Collections;
using System.Xml;

namespace System.Configuration
{
	// Token: 0x0200008C RID: 140
	public class DictionarySectionHandler : IConfigurationSectionHandler
	{
		// Token: 0x0600054F RID: 1359 RVA: 0x000218D8 File Offset: 0x0001FAD8
		public virtual object Create(object parent, object context, XmlNode section)
		{
			Hashtable hashtable;
			if (parent == null)
			{
				hashtable = new Hashtable(StringComparer.OrdinalIgnoreCase);
			}
			else
			{
				hashtable = (Hashtable)((Hashtable)parent).Clone();
			}
			HandlerBase.CheckForUnrecognizedAttributes(section);
			foreach (object obj in section.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (!HandlerBase.IsIgnorableAlsoCheckForNonElement(xmlNode))
				{
					if (xmlNode.Name == "add")
					{
						HandlerBase.CheckForChildNodes(xmlNode);
						string key = HandlerBase.RemoveRequiredAttribute(xmlNode, this.KeyAttributeName);
						string text;
						if (this.ValueRequired)
						{
							text = HandlerBase.RemoveRequiredAttribute(xmlNode, this.ValueAttributeName);
						}
						else
						{
							text = HandlerBase.RemoveAttribute(xmlNode, this.ValueAttributeName);
						}
						HandlerBase.CheckForUnrecognizedAttributes(xmlNode);
						if (text == null)
						{
							text = "";
						}
						hashtable[key] = text;
					}
					else if (xmlNode.Name == "remove")
					{
						HandlerBase.CheckForChildNodes(xmlNode);
						string key2 = HandlerBase.RemoveRequiredAttribute(xmlNode, this.KeyAttributeName);
						HandlerBase.CheckForUnrecognizedAttributes(xmlNode);
						hashtable.Remove(key2);
					}
					else if (xmlNode.Name.Equals("clear"))
					{
						HandlerBase.CheckForChildNodes(xmlNode);
						HandlerBase.CheckForUnrecognizedAttributes(xmlNode);
						hashtable.Clear();
					}
					else
					{
						HandlerBase.ThrowUnrecognizedElement(xmlNode);
					}
				}
			}
			return hashtable;
		}

		// Token: 0x170000CA RID: 202
		// (get) Token: 0x06000550 RID: 1360 RVA: 0x00021A30 File Offset: 0x0001FC30
		protected virtual string KeyAttributeName
		{
			get
			{
				return "key";
			}
		}

		// Token: 0x170000CB RID: 203
		// (get) Token: 0x06000551 RID: 1361 RVA: 0x00021A37 File Offset: 0x0001FC37
		protected virtual string ValueAttributeName
		{
			get
			{
				return "value";
			}
		}

		// Token: 0x170000CC RID: 204
		// (get) Token: 0x06000552 RID: 1362 RVA: 0x00021A3E File Offset: 0x0001FC3E
		internal virtual bool ValueRequired
		{
			get
			{
				return false;
			}
		}
	}
}
