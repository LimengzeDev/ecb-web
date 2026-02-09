using System;
using System.Collections;
using System.Configuration;
using System.Xml;

namespace System.Diagnostics
{
	// Token: 0x020004A0 RID: 1184
	internal class SourceElement : ConfigurationElement
	{
		// Token: 0x06002BE2 RID: 11234 RVA: 0x000C6424 File Offset: 0x000C4624
		static SourceElement()
		{
			SourceElement._properties = new ConfigurationPropertyCollection();
			SourceElement._properties.Add(SourceElement._propName);
			SourceElement._properties.Add(SourceElement._propSwitchName);
			SourceElement._properties.Add(SourceElement._propSwitchValue);
			SourceElement._properties.Add(SourceElement._propSwitchType);
			SourceElement._properties.Add(SourceElement._propListeners);
		}

		// Token: 0x17000A99 RID: 2713
		// (get) Token: 0x06002BE3 RID: 11235 RVA: 0x000C6515 File Offset: 0x000C4715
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

		// Token: 0x17000A9A RID: 2714
		// (get) Token: 0x06002BE4 RID: 11236 RVA: 0x000C6535 File Offset: 0x000C4735
		[ConfigurationProperty("listeners")]
		public ListenerElementsCollection Listeners
		{
			get
			{
				return (ListenerElementsCollection)base[SourceElement._propListeners];
			}
		}

		// Token: 0x17000A9B RID: 2715
		// (get) Token: 0x06002BE5 RID: 11237 RVA: 0x000C6547 File Offset: 0x000C4747
		[ConfigurationProperty("name", IsRequired = true, DefaultValue = "")]
		public string Name
		{
			get
			{
				return (string)base[SourceElement._propName];
			}
		}

		// Token: 0x17000A9C RID: 2716
		// (get) Token: 0x06002BE6 RID: 11238 RVA: 0x000C6559 File Offset: 0x000C4759
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return SourceElement._properties;
			}
		}

		// Token: 0x17000A9D RID: 2717
		// (get) Token: 0x06002BE7 RID: 11239 RVA: 0x000C6560 File Offset: 0x000C4760
		[ConfigurationProperty("switchName")]
		public string SwitchName
		{
			get
			{
				return (string)base[SourceElement._propSwitchName];
			}
		}

		// Token: 0x17000A9E RID: 2718
		// (get) Token: 0x06002BE8 RID: 11240 RVA: 0x000C6572 File Offset: 0x000C4772
		[ConfigurationProperty("switchValue")]
		public string SwitchValue
		{
			get
			{
				return (string)base[SourceElement._propSwitchValue];
			}
		}

		// Token: 0x17000A9F RID: 2719
		// (get) Token: 0x06002BE9 RID: 11241 RVA: 0x000C6584 File Offset: 0x000C4784
		[ConfigurationProperty("switchType")]
		public string SwitchType
		{
			get
			{
				return (string)base[SourceElement._propSwitchType];
			}
		}

		// Token: 0x06002BEA RID: 11242 RVA: 0x000C6598 File Offset: 0x000C4798
		protected override void DeserializeElement(XmlReader reader, bool serializeCollectionKey)
		{
			base.DeserializeElement(reader, serializeCollectionKey);
			if (!string.IsNullOrEmpty(this.SwitchName) && !string.IsNullOrEmpty(this.SwitchValue))
			{
				throw new ConfigurationErrorsException(SR.GetString("Only_specify_one", new object[]
				{
					this.Name
				}));
			}
		}

		// Token: 0x06002BEB RID: 11243 RVA: 0x000C65E6 File Offset: 0x000C47E6
		protected override bool OnDeserializeUnrecognizedAttribute(string name, string value)
		{
			this.Attributes.Add(name, value);
			return true;
		}

		// Token: 0x06002BEC RID: 11244 RVA: 0x000C65F8 File Offset: 0x000C47F8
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

		// Token: 0x06002BED RID: 11245 RVA: 0x000C664C File Offset: 0x000C484C
		protected override bool SerializeElement(XmlWriter writer, bool serializeCollectionKey)
		{
			return base.SerializeElement(writer, serializeCollectionKey) || (this._attributes != null && this._attributes.Count > 0);
		}

		// Token: 0x06002BEE RID: 11246 RVA: 0x000C6684 File Offset: 0x000C4884
		protected override void Unmerge(ConfigurationElement sourceElement, ConfigurationElement parentElement, ConfigurationSaveMode saveMode)
		{
			base.Unmerge(sourceElement, parentElement, saveMode);
			SourceElement sourceElement2 = sourceElement as SourceElement;
			if (sourceElement2 != null && sourceElement2._attributes != null)
			{
				this._attributes = sourceElement2._attributes;
			}
		}

		// Token: 0x06002BEF RID: 11247 RVA: 0x000C66B8 File Offset: 0x000C48B8
		internal void ResetProperties()
		{
			if (this._attributes != null)
			{
				this._attributes.Clear();
				SourceElement._properties.Clear();
				SourceElement._properties.Add(SourceElement._propName);
				SourceElement._properties.Add(SourceElement._propSwitchName);
				SourceElement._properties.Add(SourceElement._propSwitchValue);
				SourceElement._properties.Add(SourceElement._propSwitchType);
				SourceElement._properties.Add(SourceElement._propListeners);
			}
		}

		// Token: 0x0400267F RID: 9855
		private static readonly ConfigurationPropertyCollection _properties;

		// Token: 0x04002680 RID: 9856
		private static readonly ConfigurationProperty _propName = new ConfigurationProperty("name", typeof(string), "", ConfigurationPropertyOptions.IsRequired);

		// Token: 0x04002681 RID: 9857
		private static readonly ConfigurationProperty _propSwitchName = new ConfigurationProperty("switchName", typeof(string), null, ConfigurationPropertyOptions.None);

		// Token: 0x04002682 RID: 9858
		private static readonly ConfigurationProperty _propSwitchValue = new ConfigurationProperty("switchValue", typeof(string), null, ConfigurationPropertyOptions.None);

		// Token: 0x04002683 RID: 9859
		private static readonly ConfigurationProperty _propSwitchType = new ConfigurationProperty("switchType", typeof(string), null, ConfigurationPropertyOptions.None);

		// Token: 0x04002684 RID: 9860
		private static readonly ConfigurationProperty _propListeners = new ConfigurationProperty("listeners", typeof(ListenerElementsCollection), new ListenerElementsCollection(), ConfigurationPropertyOptions.None);

		// Token: 0x04002685 RID: 9861
		private Hashtable _attributes;
	}
}
