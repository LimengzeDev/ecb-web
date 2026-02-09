using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x020000C9 RID: 201
	public sealed class ArrayOfObjectSerializer196 : XmlSerializer1
	{
		// Token: 0x060003D0 RID: 976 RVA: 0x000172A0 File Offset: 0x000154A0
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("RECSMS_UTF8", "http://tempuri.org/");
		}

		// Token: 0x060003D1 RID: 977 RVA: 0x000172B2 File Offset: 0x000154B2
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write103_RECSMS_UTF8((object[])objectToSerialize);
		}
	}
}
