using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x020000AB RID: 171
	public sealed class ArrayOfObjectSerializer166 : XmlSerializer1
	{
		// Token: 0x06000376 RID: 886 RVA: 0x00016DB4 File Offset: 0x00014FB4
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetBalanceInHeaders", "http://tempuri.org/");
		}

		// Token: 0x06000377 RID: 887 RVA: 0x00016DC6 File Offset: 0x00014FC6
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write88_GetBalanceInHeaders((object[])objectToSerialize);
		}
	}
}
