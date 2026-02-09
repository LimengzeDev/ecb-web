using System;

namespace System.Xml
{
	// Token: 0x02000123 RID: 291
	internal enum BinXmlToken
	{
		// Token: 0x04000591 RID: 1425
		Error,
		// Token: 0x04000592 RID: 1426
		NotImpl = -2,
		// Token: 0x04000593 RID: 1427
		EOF,
		// Token: 0x04000594 RID: 1428
		XmlDecl = 254,
		// Token: 0x04000595 RID: 1429
		Encoding = 253,
		// Token: 0x04000596 RID: 1430
		DocType = 252,
		// Token: 0x04000597 RID: 1431
		System = 251,
		// Token: 0x04000598 RID: 1432
		Public = 250,
		// Token: 0x04000599 RID: 1433
		Subset = 249,
		// Token: 0x0400059A RID: 1434
		Element = 248,
		// Token: 0x0400059B RID: 1435
		EndElem = 247,
		// Token: 0x0400059C RID: 1436
		Attr = 246,
		// Token: 0x0400059D RID: 1437
		EndAttrs = 245,
		// Token: 0x0400059E RID: 1438
		PI = 244,
		// Token: 0x0400059F RID: 1439
		Comment = 243,
		// Token: 0x040005A0 RID: 1440
		CData = 242,
		// Token: 0x040005A1 RID: 1441
		EndCData = 241,
		// Token: 0x040005A2 RID: 1442
		Name = 240,
		// Token: 0x040005A3 RID: 1443
		QName = 239,
		// Token: 0x040005A4 RID: 1444
		XmlText = 237,
		// Token: 0x040005A5 RID: 1445
		Nest = 236,
		// Token: 0x040005A6 RID: 1446
		EndNest = 235,
		// Token: 0x040005A7 RID: 1447
		Extn = 234,
		// Token: 0x040005A8 RID: 1448
		NmFlush = 233,
		// Token: 0x040005A9 RID: 1449
		SQL_BIT = 6,
		// Token: 0x040005AA RID: 1450
		SQL_TINYINT,
		// Token: 0x040005AB RID: 1451
		SQL_SMALLINT = 1,
		// Token: 0x040005AC RID: 1452
		SQL_INT,
		// Token: 0x040005AD RID: 1453
		SQL_BIGINT = 8,
		// Token: 0x040005AE RID: 1454
		SQL_REAL = 3,
		// Token: 0x040005AF RID: 1455
		SQL_FLOAT,
		// Token: 0x040005B0 RID: 1456
		SQL_MONEY,
		// Token: 0x040005B1 RID: 1457
		SQL_SMALLMONEY = 20,
		// Token: 0x040005B2 RID: 1458
		SQL_DATETIME = 18,
		// Token: 0x040005B3 RID: 1459
		SQL_SMALLDATETIME,
		// Token: 0x040005B4 RID: 1460
		SQL_DECIMAL = 10,
		// Token: 0x040005B5 RID: 1461
		SQL_NUMERIC,
		// Token: 0x040005B6 RID: 1462
		SQL_UUID = 9,
		// Token: 0x040005B7 RID: 1463
		SQL_VARBINARY = 15,
		// Token: 0x040005B8 RID: 1464
		SQL_BINARY = 12,
		// Token: 0x040005B9 RID: 1465
		SQL_IMAGE = 23,
		// Token: 0x040005BA RID: 1466
		SQL_CHAR = 13,
		// Token: 0x040005BB RID: 1467
		SQL_VARCHAR = 16,
		// Token: 0x040005BC RID: 1468
		SQL_TEXT = 22,
		// Token: 0x040005BD RID: 1469
		SQL_NVARCHAR = 17,
		// Token: 0x040005BE RID: 1470
		SQL_NCHAR = 14,
		// Token: 0x040005BF RID: 1471
		SQL_NTEXT = 24,
		// Token: 0x040005C0 RID: 1472
		SQL_UDT = 27,
		// Token: 0x040005C1 RID: 1473
		XSD_KATMAI_DATE = 127,
		// Token: 0x040005C2 RID: 1474
		XSD_KATMAI_DATETIME = 126,
		// Token: 0x040005C3 RID: 1475
		XSD_KATMAI_TIME = 125,
		// Token: 0x040005C4 RID: 1476
		XSD_KATMAI_DATEOFFSET = 124,
		// Token: 0x040005C5 RID: 1477
		XSD_KATMAI_DATETIMEOFFSET = 123,
		// Token: 0x040005C6 RID: 1478
		XSD_KATMAI_TIMEOFFSET = 122,
		// Token: 0x040005C7 RID: 1479
		XSD_BOOLEAN = 134,
		// Token: 0x040005C8 RID: 1480
		XSD_TIME = 129,
		// Token: 0x040005C9 RID: 1481
		XSD_DATETIME,
		// Token: 0x040005CA RID: 1482
		XSD_DATE,
		// Token: 0x040005CB RID: 1483
		XSD_BINHEX,
		// Token: 0x040005CC RID: 1484
		XSD_BASE64,
		// Token: 0x040005CD RID: 1485
		XSD_DECIMAL = 135,
		// Token: 0x040005CE RID: 1486
		XSD_BYTE,
		// Token: 0x040005CF RID: 1487
		XSD_UNSIGNEDSHORT,
		// Token: 0x040005D0 RID: 1488
		XSD_UNSIGNEDINT,
		// Token: 0x040005D1 RID: 1489
		XSD_UNSIGNEDLONG,
		// Token: 0x040005D2 RID: 1490
		XSD_QNAME
	}
}
