using System;

namespace System.Xml.Schema
{
	// Token: 0x0200021A RID: 538
	internal class Datatype_yearMonth : Datatype_dateTimeBase
	{
		// Token: 0x1700072C RID: 1836
		// (get) Token: 0x060021D0 RID: 8656 RVA: 0x000B737F File Offset: 0x000B557F
		public override XmlTypeCode TypeCode
		{
			get
			{
				return XmlTypeCode.GYearMonth;
			}
		}

		// Token: 0x060021D1 RID: 8657 RVA: 0x000B7383 File Offset: 0x000B5583
		internal Datatype_yearMonth() : base(XsdDateTimeFlags.GYearMonth)
		{
		}
	}
}
