using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x0200011F RID: 287
	public sealed class ArrayOfObjectSerializer282 : XmlSerializer1
	{
		// Token: 0x060004D2 RID: 1234 RVA: 0x000180BC File Offset: 0x000162BC
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetUserColumnToStrInHeaders", "http://www.jxteacher.com/");
		}

		// Token: 0x060004D3 RID: 1235 RVA: 0x000180CE File Offset: 0x000162CE
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write146_GetUserColumnToStrInHeaders((object[])objectToSerialize);
		}
	}
}
