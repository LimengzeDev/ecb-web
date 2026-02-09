using System;

namespace Microsoft.Office.Core
{
	// Token: 0x0200009F RID: 159
	public enum MsoEncoding
	{
		// Token: 0x04000541 RID: 1345
		msoEncodingThai = 874,
		// Token: 0x04000542 RID: 1346
		msoEncodingJapaneseShiftJIS = 932,
		// Token: 0x04000543 RID: 1347
		msoEncodingSimplifiedChineseGBK = 936,
		// Token: 0x04000544 RID: 1348
		msoEncodingKorean = 949,
		// Token: 0x04000545 RID: 1349
		msoEncodingTraditionalChineseBig5,
		// Token: 0x04000546 RID: 1350
		msoEncodingUnicodeLittleEndian = 1200,
		// Token: 0x04000547 RID: 1351
		msoEncodingUnicodeBigEndian,
		// Token: 0x04000548 RID: 1352
		msoEncodingCentralEuropean = 1250,
		// Token: 0x04000549 RID: 1353
		msoEncodingCyrillic,
		// Token: 0x0400054A RID: 1354
		msoEncodingWestern,
		// Token: 0x0400054B RID: 1355
		msoEncodingGreek,
		// Token: 0x0400054C RID: 1356
		msoEncodingTurkish,
		// Token: 0x0400054D RID: 1357
		msoEncodingHebrew,
		// Token: 0x0400054E RID: 1358
		msoEncodingArabic,
		// Token: 0x0400054F RID: 1359
		msoEncodingBaltic,
		// Token: 0x04000550 RID: 1360
		msoEncodingVietnamese,
		// Token: 0x04000551 RID: 1361
		msoEncodingAutoDetect = 50001,
		// Token: 0x04000552 RID: 1362
		msoEncodingJapaneseAutoDetect = 50932,
		// Token: 0x04000553 RID: 1363
		msoEncodingSimplifiedChineseAutoDetect = 50936,
		// Token: 0x04000554 RID: 1364
		msoEncodingKoreanAutoDetect = 50949,
		// Token: 0x04000555 RID: 1365
		msoEncodingTraditionalChineseAutoDetect,
		// Token: 0x04000556 RID: 1366
		msoEncodingCyrillicAutoDetect = 51251,
		// Token: 0x04000557 RID: 1367
		msoEncodingGreekAutoDetect = 51253,
		// Token: 0x04000558 RID: 1368
		msoEncodingArabicAutoDetect = 51256,
		// Token: 0x04000559 RID: 1369
		msoEncodingISO88591Latin1 = 28591,
		// Token: 0x0400055A RID: 1370
		msoEncodingISO88592CentralEurope,
		// Token: 0x0400055B RID: 1371
		msoEncodingISO88593Latin3,
		// Token: 0x0400055C RID: 1372
		msoEncodingISO88594Baltic,
		// Token: 0x0400055D RID: 1373
		msoEncodingISO88595Cyrillic,
		// Token: 0x0400055E RID: 1374
		msoEncodingISO88596Arabic,
		// Token: 0x0400055F RID: 1375
		msoEncodingISO88597Greek,
		// Token: 0x04000560 RID: 1376
		msoEncodingISO88598Hebrew,
		// Token: 0x04000561 RID: 1377
		msoEncodingISO88599Turkish,
		// Token: 0x04000562 RID: 1378
		msoEncodingISO885915Latin9 = 28605,
		// Token: 0x04000563 RID: 1379
		msoEncodingISO88598HebrewLogical = 38598,
		// Token: 0x04000564 RID: 1380
		msoEncodingISO2022JPNoHalfwidthKatakana = 50220,
		// Token: 0x04000565 RID: 1381
		msoEncodingISO2022JPJISX02021984,
		// Token: 0x04000566 RID: 1382
		msoEncodingISO2022JPJISX02011989,
		// Token: 0x04000567 RID: 1383
		msoEncodingISO2022KR = 50225,
		// Token: 0x04000568 RID: 1384
		msoEncodingISO2022CNTraditionalChinese = 50227,
		// Token: 0x04000569 RID: 1385
		msoEncodingISO2022CNSimplifiedChinese = 50229,
		// Token: 0x0400056A RID: 1386
		msoEncodingMacRoman = 10000,
		// Token: 0x0400056B RID: 1387
		msoEncodingMacJapanese,
		// Token: 0x0400056C RID: 1388
		msoEncodingMacTraditionalChineseBig5,
		// Token: 0x0400056D RID: 1389
		msoEncodingMacKorean,
		// Token: 0x0400056E RID: 1390
		msoEncodingMacArabic,
		// Token: 0x0400056F RID: 1391
		msoEncodingMacHebrew,
		// Token: 0x04000570 RID: 1392
		msoEncodingMacGreek1,
		// Token: 0x04000571 RID: 1393
		msoEncodingMacCyrillic,
		// Token: 0x04000572 RID: 1394
		msoEncodingMacSimplifiedChineseGB2312,
		// Token: 0x04000573 RID: 1395
		msoEncodingMacRomania = 10010,
		// Token: 0x04000574 RID: 1396
		msoEncodingMacUkraine = 10017,
		// Token: 0x04000575 RID: 1397
		msoEncodingMacLatin2 = 10029,
		// Token: 0x04000576 RID: 1398
		msoEncodingMacIcelandic = 10079,
		// Token: 0x04000577 RID: 1399
		msoEncodingMacTurkish = 10081,
		// Token: 0x04000578 RID: 1400
		msoEncodingMacCroatia,
		// Token: 0x04000579 RID: 1401
		msoEncodingEBCDICUSCanada = 37,
		// Token: 0x0400057A RID: 1402
		msoEncodingEBCDICInternational = 500,
		// Token: 0x0400057B RID: 1403
		msoEncodingEBCDICMultilingualROECELatin2 = 870,
		// Token: 0x0400057C RID: 1404
		msoEncodingEBCDICGreekModern = 875,
		// Token: 0x0400057D RID: 1405
		msoEncodingEBCDICTurkishLatin5 = 1026,
		// Token: 0x0400057E RID: 1406
		msoEncodingEBCDICGermany = 20273,
		// Token: 0x0400057F RID: 1407
		msoEncodingEBCDICDenmarkNorway = 20277,
		// Token: 0x04000580 RID: 1408
		msoEncodingEBCDICFinlandSweden,
		// Token: 0x04000581 RID: 1409
		msoEncodingEBCDICItaly = 20280,
		// Token: 0x04000582 RID: 1410
		msoEncodingEBCDICLatinAmericaSpain = 20284,
		// Token: 0x04000583 RID: 1411
		msoEncodingEBCDICUnitedKingdom,
		// Token: 0x04000584 RID: 1412
		msoEncodingEBCDICJapaneseKatakanaExtended = 20290,
		// Token: 0x04000585 RID: 1413
		msoEncodingEBCDICFrance = 20297,
		// Token: 0x04000586 RID: 1414
		msoEncodingEBCDICArabic = 20420,
		// Token: 0x04000587 RID: 1415
		msoEncodingEBCDICGreek = 20423,
		// Token: 0x04000588 RID: 1416
		msoEncodingEBCDICHebrew,
		// Token: 0x04000589 RID: 1417
		msoEncodingEBCDICKoreanExtended = 20833,
		// Token: 0x0400058A RID: 1418
		msoEncodingEBCDICThai = 20838,
		// Token: 0x0400058B RID: 1419
		msoEncodingEBCDICIcelandic = 20871,
		// Token: 0x0400058C RID: 1420
		msoEncodingEBCDICTurkish = 20905,
		// Token: 0x0400058D RID: 1421
		msoEncodingEBCDICRussian = 20880,
		// Token: 0x0400058E RID: 1422
		msoEncodingEBCDICSerbianBulgarian = 21025,
		// Token: 0x0400058F RID: 1423
		msoEncodingEBCDICJapaneseKatakanaExtendedAndJapanese = 50930,
		// Token: 0x04000590 RID: 1424
		msoEncodingEBCDICUSCanadaAndJapanese,
		// Token: 0x04000591 RID: 1425
		msoEncodingEBCDICKoreanExtendedAndKorean = 50933,
		// Token: 0x04000592 RID: 1426
		msoEncodingEBCDICSimplifiedChineseExtendedAndSimplifiedChinese = 50935,
		// Token: 0x04000593 RID: 1427
		msoEncodingEBCDICUSCanadaAndTraditionalChinese = 50937,
		// Token: 0x04000594 RID: 1428
		msoEncodingEBCDICJapaneseLatinExtendedAndJapanese = 50939,
		// Token: 0x04000595 RID: 1429
		msoEncodingOEMUnitedStates = 437,
		// Token: 0x04000596 RID: 1430
		msoEncodingOEMGreek437G = 737,
		// Token: 0x04000597 RID: 1431
		msoEncodingOEMBaltic = 775,
		// Token: 0x04000598 RID: 1432
		msoEncodingOEMMultilingualLatinI = 850,
		// Token: 0x04000599 RID: 1433
		msoEncodingOEMMultilingualLatinII = 852,
		// Token: 0x0400059A RID: 1434
		msoEncodingOEMCyrillic = 855,
		// Token: 0x0400059B RID: 1435
		msoEncodingOEMTurkish = 857,
		// Token: 0x0400059C RID: 1436
		msoEncodingOEMPortuguese = 860,
		// Token: 0x0400059D RID: 1437
		msoEncodingOEMIcelandic,
		// Token: 0x0400059E RID: 1438
		msoEncodingOEMHebrew,
		// Token: 0x0400059F RID: 1439
		msoEncodingOEMCanadianFrench,
		// Token: 0x040005A0 RID: 1440
		msoEncodingOEMArabic,
		// Token: 0x040005A1 RID: 1441
		msoEncodingOEMNordic,
		// Token: 0x040005A2 RID: 1442
		msoEncodingOEMCyrillicII,
		// Token: 0x040005A3 RID: 1443
		msoEncodingOEMModernGreek = 869,
		// Token: 0x040005A4 RID: 1444
		msoEncodingEUCJapanese = 51932,
		// Token: 0x040005A5 RID: 1445
		msoEncodingEUCChineseSimplifiedChinese = 51936,
		// Token: 0x040005A6 RID: 1446
		msoEncodingEUCKorean = 51949,
		// Token: 0x040005A7 RID: 1447
		msoEncodingEUCTaiwaneseTraditionalChinese,
		// Token: 0x040005A8 RID: 1448
		msoEncodingISCIIDevanagari = 57002,
		// Token: 0x040005A9 RID: 1449
		msoEncodingISCIIBengali,
		// Token: 0x040005AA RID: 1450
		msoEncodingISCIITamil,
		// Token: 0x040005AB RID: 1451
		msoEncodingISCIITelugu,
		// Token: 0x040005AC RID: 1452
		msoEncodingISCIIAssamese,
		// Token: 0x040005AD RID: 1453
		msoEncodingISCIIOriya,
		// Token: 0x040005AE RID: 1454
		msoEncodingISCIIKannada,
		// Token: 0x040005AF RID: 1455
		msoEncodingISCIIMalayalam,
		// Token: 0x040005B0 RID: 1456
		msoEncodingISCIIGujarati,
		// Token: 0x040005B1 RID: 1457
		msoEncodingISCIIPunjabi,
		// Token: 0x040005B2 RID: 1458
		msoEncodingArabicASMO = 708,
		// Token: 0x040005B3 RID: 1459
		msoEncodingArabicTransparentASMO = 720,
		// Token: 0x040005B4 RID: 1460
		msoEncodingKoreanJohab = 1361,
		// Token: 0x040005B5 RID: 1461
		msoEncodingTaiwanCNS = 20000,
		// Token: 0x040005B6 RID: 1462
		msoEncodingTaiwanTCA,
		// Token: 0x040005B7 RID: 1463
		msoEncodingTaiwanEten,
		// Token: 0x040005B8 RID: 1464
		msoEncodingTaiwanIBM5550,
		// Token: 0x040005B9 RID: 1465
		msoEncodingTaiwanTeleText,
		// Token: 0x040005BA RID: 1466
		msoEncodingTaiwanWang,
		// Token: 0x040005BB RID: 1467
		msoEncodingIA5IRV = 20105,
		// Token: 0x040005BC RID: 1468
		msoEncodingIA5German,
		// Token: 0x040005BD RID: 1469
		msoEncodingIA5Swedish,
		// Token: 0x040005BE RID: 1470
		msoEncodingIA5Norwegian,
		// Token: 0x040005BF RID: 1471
		msoEncodingUSASCII = 20127,
		// Token: 0x040005C0 RID: 1472
		msoEncodingT61 = 20261,
		// Token: 0x040005C1 RID: 1473
		msoEncodingISO6937NonSpacingAccent = 20269,
		// Token: 0x040005C2 RID: 1474
		msoEncodingKOI8R = 20866,
		// Token: 0x040005C3 RID: 1475
		msoEncodingExtAlphaLowercase = 21027,
		// Token: 0x040005C4 RID: 1476
		msoEncodingKOI8U = 21866,
		// Token: 0x040005C5 RID: 1477
		msoEncodingEuropa3 = 29001,
		// Token: 0x040005C6 RID: 1478
		msoEncodingHZGBSimplifiedChinese = 52936,
		// Token: 0x040005C7 RID: 1479
		msoEncodingSimplifiedChineseGB18030 = 54936,
		// Token: 0x040005C8 RID: 1480
		msoEncodingUTF7 = 65000,
		// Token: 0x040005C9 RID: 1481
		msoEncodingUTF8
	}
}
