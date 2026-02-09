using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x020000CD RID: 205
	public sealed class ArrayOfObjectSerializer200 : XmlSerializer1
	{
		// Token: 0x060003DC RID: 988 RVA: 0x00017348 File Offset: 0x00015548
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("RECSMSEx_UTF8", "http://tempuri.org/");
		}

		// Token: 0x060003DD RID: 989 RVA: 0x0001735A File Offset: 0x0001555A
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write105_RECSMSEx_UTF8((object[])objectToSerialize);
		}
	}
}
