using System;

namespace System.Xml.Schema
{
	// Token: 0x02000219 RID: 537
	internal class Datatype_date : Datatype_dateTimeBase
	{
		// Token: 0x1700072B RID: 1835
		// (get) Token: 0x060021CE RID: 8654 RVA: 0x000B7372 File Offset: 0x000B5572
		public override XmlTypeCode TypeCode
		{
			get
			{
				return XmlTypeCode.Date;
			}
		}

		// Token: 0x060021CF RID: 8655 RVA: 0x000B7376 File Offset: 0x000B5576
		internal Datatype_date() : base(XsdDateTimeFlags.Date)
		{
		}
	}
}
