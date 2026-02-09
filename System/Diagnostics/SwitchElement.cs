using System;
using System.Collections;
using System.Configuration;
using System.Xml;

namespace System.Diagnostics
{
	// Token: 0x020004A7 RID: 1191
	internal class SwitchElement : ConfigurationElement
	{
		// Token: 0x06002C1D RID: 11293 RVA: 0x000C6F08 File Offset: 0x000C5108
		static SwitchElement()
		{
			SwitchElement._properties = new ConfigurationPropertyCollection();
			SwitchElement._properties.Add(SwitchElement._propName);
			SwitchElement._properties.Add(SwitchElement._propValue);
		}

		// Token: 0x17000AAC RID: 2732
		// (get) Token: 0x06002C1E RID: 11294 RVA: 0x000C6F77 File Offset: 0x000C5177
		public Hashtable Attributes
		{
			get
			{
				if (this._attributes == null)
				{
					this._attributes = new Hashtable(StringComparer.OrdinalIgnoreCase);
				}
				return this._attributes;
			}
		}

		// Token: 0x17000AAD RID: 2733
		// (get) Token: 0x06002C1F RID: 11295 RVA: 0x000C6F97 File Offset: 0x000C5197
		[ConfigurationProperty("name", DefaultValue = "", IsRequired = true, IsKey = true)]
		public string Name
		{
			get
			{
				return (string)base[SwitchElement._propName];
			}
		}

		// Token: 0x17000AAE RID: 2734
		// (get) Token: 0x06002C20 RID: 11296 RVA: 0x000C6FA9 File Offset: 0x000C51A9
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return SwitchElement._properties;
			}
		}

		// Token: 0x17000AAF RID: 2735
		// (get) Token: 0x06002C21 RID: 11297 RVA: 0x000C6FB0 File Offset: 0x000C51B0
		[ConfigurationProperty("value", IsRequired = true)]
		public string Value
		{
			get
			{
				return (string)base[SwitchElement._propValue];
			}
		}

		// Token: 0x06002C22 RID: 11298 RVA: 0x000C6FC2 File Offset: 0x000C51C2
		protected override bool OnDeserializeUnrecognizedAttribute(string name, string value)
		{
			this.Attributes.Add(name, value);
			return true;
		}

		// Token: 0x06002C23 RID: 11299 RVA: 0x000C6FD4 File Offset: 0x000C51D4
		protected override void PreSerialize(XmlWriter writer)
		{
			if (this._attributes != null)
			{
				IDictionaryEnumerator enumerator = this._attributes.GetEnumerator();
				while (enumerator.MoveNext())
				{
					string text = (string)enumerator.Value;
					string localName = (string)enumerator.Key;
					if (text != null && writer != null)
					{
						writer.WriteAttributeString(localName, text);
					}
				}
			}
		}

		// Token: 0x06002C24 RID: 11300 RVA: 0x000C7028 File Offset: 0x000C5228
		protected override bool SerializeElement(XmlWriter writer, bool serializeCollectionKey)
		{
			return base.SerializeElement(writer, serializeCollectionKey) || (this._attributes != null && this._attributes.Count > 0);
		}

		// Token: 0x06002C25 RID: 11301 RVA: 0x000C7060 File Offset: 0x000C5260
		protected override void Unmerge(ConfigurationElement sourceElement, ConfigurationElement parentElement, ConfigurationSaveMode saveMode)
		{
			base.Unmerge(sourceElement, parentElement, saveMode);
			SwitchElement switchElement = sourceElement as SwitchElement;
			if (switchElement != null && switchElement._attributes != null)
			{
				this._attributes = switchElement._attributes;
			}
		}

		// Token: 0x06002C26 RID: 11302 RVA: 0x000C7094 File Offset: 0x000C5294
		internal void ResetProperties()
		{
			if (this._attributes != null)
			{
				this._attributes.Clear();
				SwitchElement._properties.Clear();
				SwitchElement._properties.Add(SwitchElement._propName);
				SwitchElement._properties.Add(SwitchElement._propValue);
			}
		}

		// Token: 0x0400269E RID: 9886
		private static readonly ConfigurationPropertyCollection _properties;

		// Token: 0x0400269F RID: 9887
		private static readonly ConfigurationProperty _propName = new ConfigurationProperty("name", typeof(string), "", ConfigurationPropertyOptions.IsRequired | ConfigurationPropertyOptions.IsKey);

		// Token: 0x040026A0 RID: 9888
		private static readonly ConfigurationProperty _propValue = new ConfigurationProperty("value", typeof(string), null, ConfigurationPropertyOptions.IsRequired);

		// Token: 0x040026A1 RID: 9889
		private Hashtable _attributes;
	}
}
