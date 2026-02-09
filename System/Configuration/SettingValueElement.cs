using System;
using System.Xml;

namespace System.Configuration
{
	// Token: 0x020000BA RID: 186
	public sealed class SettingValueElement : ConfigurationElement
	{
		// Token: 0x17000105 RID: 261
		// (get) Token: 0x06000631 RID: 1585 RVA: 0x00023FE7 File Offset: 0x000221E7
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				if (SettingValueElement._properties == null)
				{
					SettingValueElement._properties = new ConfigurationPropertyCollection();
				}
				return SettingValueElement._properties;
			}
		}

		// Token: 0x17000106 RID: 262
		// (get) Token: 0x06000632 RID: 1586 RVA: 0x00024005 File Offset: 0x00022205
		// (set) Token: 0x06000633 RID: 1587 RVA: 0x0002400D File Offset: 0x0002220D
		public XmlNode ValueXml
		{
			get
			{
				return this._valueXml;
			}
			set
			{
				this._valueXml = value;
				this.isModified = true;
			}
		}

		// Token: 0x06000634 RID: 1588 RVA: 0x0002401D File Offset: 0x0002221D
		protected override void DeserializeElement(XmlReader reader, bool serializeCollectionKey)
		{
			this.ValueXml = SettingValueElement.doc.ReadNode(reader);
		}

		// Token: 0x06000635 RID: 1589 RVA: 0x00024030 File Offset: 0x00022230
		public override bool Equals(object settingValue)
		{
			SettingValueElement settingValueElement = settingValue as SettingValueElement;
			return settingValueElement != null && object.Equals(settingValueElement.ValueXml, this.ValueXml);
		}

		// Token: 0x06000636 RID: 1590 RVA: 0x0002405A File Offset: 0x0002225A
		public override int GetHashCode()
		{
			return this.ValueXml.GetHashCode();
		}

		// Token: 0x06000637 RID: 1591 RVA: 0x00024067 File Offset: 0x00022267
		protected override bool IsModified()
		{
			return this.isModified;
		}

		// Token: 0x06000638 RID: 1592 RVA: 0x0002406F File Offset: 0x0002226F
		protected override void ResetModified()
		{
			this.isModified = false;
		}

		// Token: 0x06000639 RID: 1593 RVA: 0x00024078 File Offset: 0x00022278
		protected override bool SerializeToXmlElement(XmlWriter writer, string elementName)
		{
			if (this.ValueXml != null)
			{
				if (writer != null)
				{
					this.ValueXml.WriteTo(writer);
				}
				return true;
			}
			return false;
		}

		// Token: 0x0600063A RID: 1594 RVA: 0x00024094 File Offset: 0x00022294
		protected override void Reset(ConfigurationElement parentElement)
		{
			base.Reset(parentElement);
			this.ValueXml = ((SettingValueElement)parentElement).ValueXml;
		}

		// Token: 0x0600063B RID: 1595 RVA: 0x000240AE File Offset: 0x000222AE
		protected override void Unmerge(ConfigurationElement sourceElement, ConfigurationElement parentElement, ConfigurationSaveMode saveMode)
		{
			base.Unmerge(sourceElement, parentElement, saveMode);
			this.ValueXml = ((SettingValueElement)sourceElement).ValueXml;
		}

		// Token: 0x04000C64 RID: 3172
		private static volatile ConfigurationPropertyCollection _properties;

		// Token: 0x04000C65 RID: 3173
		private static XmlDocument doc = new XmlDocument();

		// Token: 0x04000C66 RID: 3174
		private XmlNode _valueXml;

		// Token: 0x04000C67 RID: 3175
		private bool isModified;
	}
}
