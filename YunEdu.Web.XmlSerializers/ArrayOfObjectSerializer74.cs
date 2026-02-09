using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x0200004F RID: 79
	public sealed class ArrayOfObjectSerializer74 : XmlSerializer1
	{
		// Token: 0x06000262 RID: 610 RVA: 0x00015E9C File Offset: 0x0001409C
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetAllInfoInHeaders", "http://tempuri.org/");
		}

		// Token: 0x06000263 RID: 611 RVA: 0x00015EAE File Offset: 0x000140AE
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write42_GetAllInfoInHeaders((object[])objectToSerialize);
		}
	}
}
