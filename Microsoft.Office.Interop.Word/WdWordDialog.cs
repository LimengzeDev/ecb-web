using System;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000062 RID: 98
	public enum WdWordDialog
	{
		// Token: 0x0400053A RID: 1338
		wdDialogHelpAbout = 9,
		// Token: 0x0400053B RID: 1339
		wdDialogHelpWordPerfectHelp,
		// Token: 0x0400053C RID: 1340
		wdDialogDocumentStatistics = 78,
		// Token: 0x0400053D RID: 1341
		wdDialogFileNew,
		// Token: 0x0400053E RID: 1342
		wdDialogFileOpen,
		// Token: 0x0400053F RID: 1343
		wdDialogMailMergeOpenDataSource,
		// Token: 0x04000540 RID: 1344
		wdDialogMailMergeOpenHeaderSource,
		// Token: 0x04000541 RID: 1345
		wdDialogFileSaveAs = 84,
		// Token: 0x04000542 RID: 1346
		wdDialogFileSummaryInfo = 86,
		// Token: 0x04000543 RID: 1347
		wdDialogToolsTemplates,
		// Token: 0x04000544 RID: 1348
		wdDialogFilePrint,
		// Token: 0x04000545 RID: 1349
		wdDialogFilePrintSetup = 97,
		// Token: 0x04000546 RID: 1350
		wdDialogFileFind = 99,
		// Token: 0x04000547 RID: 1351
		wdDialogFormatAddrFonts = 103,
		// Token: 0x04000548 RID: 1352
		wdDialogEditPasteSpecial = 111,
		// Token: 0x04000549 RID: 1353
		wdDialogEditFind,
		// Token: 0x0400054A RID: 1354
		wdDialogEditReplace = 117,
		// Token: 0x0400054B RID: 1355
		wdDialogEditStyle = 120,
		// Token: 0x0400054C RID: 1356
		wdDialogEditLinks = 124,
		// Token: 0x0400054D RID: 1357
		wdDialogEditObject,
		// Token: 0x0400054E RID: 1358
		wdDialogTableToText = 128,
		// Token: 0x0400054F RID: 1359
		wdDialogTextToTable = 127,
		// Token: 0x04000550 RID: 1360
		wdDialogTableInsertTable = 129,
		// Token: 0x04000551 RID: 1361
		wdDialogTableInsertCells,
		// Token: 0x04000552 RID: 1362
		wdDialogTableInsertRow,
		// Token: 0x04000553 RID: 1363
		wdDialogTableDeleteCells = 133,
		// Token: 0x04000554 RID: 1364
		wdDialogTableSplitCells = 137,
		// Token: 0x04000555 RID: 1365
		wdDialogTableRowHeight = 142,
		// Token: 0x04000556 RID: 1366
		wdDialogTableColumnWidth,
		// Token: 0x04000557 RID: 1367
		wdDialogToolsCustomize = 152,
		// Token: 0x04000558 RID: 1368
		wdDialogInsertBreak = 159,
		// Token: 0x04000559 RID: 1369
		wdDialogInsertSymbol = 162,
		// Token: 0x0400055A RID: 1370
		wdDialogInsertPicture,
		// Token: 0x0400055B RID: 1371
		wdDialogInsertFile,
		// Token: 0x0400055C RID: 1372
		wdDialogInsertDateTime,
		// Token: 0x0400055D RID: 1373
		wdDialogInsertField,
		// Token: 0x0400055E RID: 1374
		wdDialogInsertMergeField,
		// Token: 0x0400055F RID: 1375
		wdDialogInsertBookmark,
		// Token: 0x04000560 RID: 1376
		wdDialogMarkIndexEntry,
		// Token: 0x04000561 RID: 1377
		wdDialogInsertIndex,
		// Token: 0x04000562 RID: 1378
		wdDialogInsertTableOfContents,
		// Token: 0x04000563 RID: 1379
		wdDialogInsertObject,
		// Token: 0x04000564 RID: 1380
		wdDialogToolsCreateEnvelope,
		// Token: 0x04000565 RID: 1381
		wdDialogFormatFont,
		// Token: 0x04000566 RID: 1382
		wdDialogFormatParagraph,
		// Token: 0x04000567 RID: 1383
		wdDialogFormatSectionLayout,
		// Token: 0x04000568 RID: 1384
		wdDialogFormatColumns,
		// Token: 0x04000569 RID: 1385
		wdDialogFileDocumentLayout,
		// Token: 0x0400056A RID: 1386
		wdDialogFilePageSetup = 178,
		// Token: 0x0400056B RID: 1387
		wdDialogFormatTabs,
		// Token: 0x0400056C RID: 1388
		wdDialogFormatStyle,
		// Token: 0x0400056D RID: 1389
		wdDialogFormatDefineStyleFont,
		// Token: 0x0400056E RID: 1390
		wdDialogFormatDefineStylePara,
		// Token: 0x0400056F RID: 1391
		wdDialogFormatDefineStyleTabs,
		// Token: 0x04000570 RID: 1392
		wdDialogFormatDefineStyleFrame,
		// Token: 0x04000571 RID: 1393
		wdDialogFormatDefineStyleBorders,
		// Token: 0x04000572 RID: 1394
		wdDialogFormatDefineStyleLang,
		// Token: 0x04000573 RID: 1395
		wdDialogFormatPicture,
		// Token: 0x04000574 RID: 1396
		wdDialogToolsLanguage,
		// Token: 0x04000575 RID: 1397
		wdDialogFormatBordersAndShading,
		// Token: 0x04000576 RID: 1398
		wdDialogFormatFrame,
		// Token: 0x04000577 RID: 1399
		wdDialogToolsThesaurus = 194,
		// Token: 0x04000578 RID: 1400
		wdDialogToolsHyphenation,
		// Token: 0x04000579 RID: 1401
		wdDialogToolsBulletsNumbers,
		// Token: 0x0400057A RID: 1402
		wdDialogToolsHighlightChanges,
		// Token: 0x0400057B RID: 1403
		wdDialogToolsRevisions = 197,
		// Token: 0x0400057C RID: 1404
		wdDialogToolsCompareDocuments,
		// Token: 0x0400057D RID: 1405
		wdDialogTableSort,
		// Token: 0x0400057E RID: 1406
		wdDialogToolsOptionsGeneral = 203,
		// Token: 0x0400057F RID: 1407
		wdDialogToolsOptionsView,
		// Token: 0x04000580 RID: 1408
		wdDialogToolsAdvancedSettings = 206,
		// Token: 0x04000581 RID: 1409
		wdDialogToolsOptionsPrint = 208,
		// Token: 0x04000582 RID: 1410
		wdDialogToolsOptionsSave,
		// Token: 0x04000583 RID: 1411
		wdDialogToolsOptionsSpellingAndGrammar = 211,
		// Token: 0x04000584 RID: 1412
		wdDialogToolsOptionsUserInfo = 213,
		// Token: 0x04000585 RID: 1413
		wdDialogToolsMacroRecord,
		// Token: 0x04000586 RID: 1414
		wdDialogToolsMacro,
		// Token: 0x04000587 RID: 1415
		wdDialogWindowActivate = 220,
		// Token: 0x04000588 RID: 1416
		wdDialogFormatRetAddrFonts,
		// Token: 0x04000589 RID: 1417
		wdDialogOrganizer,
		// Token: 0x0400058A RID: 1418
		wdDialogToolsOptionsEdit = 224,
		// Token: 0x0400058B RID: 1419
		wdDialogToolsOptionsFileLocations,
		// Token: 0x0400058C RID: 1420
		wdDialogToolsWordCount = 228,
		// Token: 0x0400058D RID: 1421
		wdDialogControlRun = 235,
		// Token: 0x0400058E RID: 1422
		wdDialogInsertPageNumbers = 294,
		// Token: 0x0400058F RID: 1423
		wdDialogFormatPageNumber = 298,
		// Token: 0x04000590 RID: 1424
		wdDialogCopyFile = 300,
		// Token: 0x04000591 RID: 1425
		wdDialogFormatChangeCase = 322,
		// Token: 0x04000592 RID: 1426
		wdDialogUpdateTOC = 331,
		// Token: 0x04000593 RID: 1427
		wdDialogInsertDatabase = 341,
		// Token: 0x04000594 RID: 1428
		wdDialogTableFormula = 348,
		// Token: 0x04000595 RID: 1429
		wdDialogFormFieldOptions = 353,
		// Token: 0x04000596 RID: 1430
		wdDialogInsertCaption = 357,
		// Token: 0x04000597 RID: 1431
		wdDialogInsertCaptionNumbering,
		// Token: 0x04000598 RID: 1432
		wdDialogInsertAutoCaption,
		// Token: 0x04000599 RID: 1433
		wdDialogFormFieldHelp = 361,
		// Token: 0x0400059A RID: 1434
		wdDialogInsertCrossReference = 367,
		// Token: 0x0400059B RID: 1435
		wdDialogInsertFootnote = 370,
		// Token: 0x0400059C RID: 1436
		wdDialogNoteOptions = 373,
		// Token: 0x0400059D RID: 1437
		wdDialogToolsAutoCorrect = 378,
		// Token: 0x0400059E RID: 1438
		wdDialogToolsOptionsTrackChanges = 386,
		// Token: 0x0400059F RID: 1439
		wdDialogConvertObject = 392,
		// Token: 0x040005A0 RID: 1440
		wdDialogInsertAddCaption = 402,
		// Token: 0x040005A1 RID: 1441
		wdDialogConnect = 420,
		// Token: 0x040005A2 RID: 1442
		wdDialogToolsCustomizeKeyboard = 432,
		// Token: 0x040005A3 RID: 1443
		wdDialogToolsCustomizeMenus,
		// Token: 0x040005A4 RID: 1444
		wdDialogToolsMergeDocuments = 435,
		// Token: 0x040005A5 RID: 1445
		wdDialogMarkTableOfContentsEntry = 442,
		// Token: 0x040005A6 RID: 1446
		wdDialogFileMacPageSetupGX = 444,
		// Token: 0x040005A7 RID: 1447
		wdDialogFilePrintOneCopy,
		// Token: 0x040005A8 RID: 1448
		wdDialogEditFrame = 458,
		// Token: 0x040005A9 RID: 1449
		wdDialogMarkCitation = 463,
		// Token: 0x040005AA RID: 1450
		wdDialogTableOfContentsOptions = 470,
		// Token: 0x040005AB RID: 1451
		wdDialogInsertTableOfAuthorities,
		// Token: 0x040005AC RID: 1452
		wdDialogInsertTableOfFigures,
		// Token: 0x040005AD RID: 1453
		wdDialogInsertIndexAndTables,
		// Token: 0x040005AE RID: 1454
		wdDialogInsertFormField = 483,
		// Token: 0x040005AF RID: 1455
		wdDialogFormatDropCap = 488,
		// Token: 0x040005B0 RID: 1456
		wdDialogToolsCreateLabels,
		// Token: 0x040005B1 RID: 1457
		wdDialogToolsProtectDocument = 503,
		// Token: 0x040005B2 RID: 1458
		wdDialogFormatStyleGallery = 505,
		// Token: 0x040005B3 RID: 1459
		wdDialogToolsAcceptRejectChanges,
		// Token: 0x040005B4 RID: 1460
		wdDialogHelpWordPerfectHelpOptions = 511,
		// Token: 0x040005B5 RID: 1461
		wdDialogToolsUnprotectDocument = 521,
		// Token: 0x040005B6 RID: 1462
		wdDialogToolsOptionsCompatibility = 525,
		// Token: 0x040005B7 RID: 1463
		wdDialogTableOfCaptionsOptions = 551,
		// Token: 0x040005B8 RID: 1464
		wdDialogTableAutoFormat = 563,
		// Token: 0x040005B9 RID: 1465
		wdDialogMailMergeFindRecord = 569,
		// Token: 0x040005BA RID: 1466
		wdDialogReviewAfmtRevisions,
		// Token: 0x040005BB RID: 1467
		wdDialogViewZoom = 577,
		// Token: 0x040005BC RID: 1468
		wdDialogToolsProtectSection,
		// Token: 0x040005BD RID: 1469
		wdDialogFontSubstitution = 581,
		// Token: 0x040005BE RID: 1470
		wdDialogInsertSubdocument = 583,
		// Token: 0x040005BF RID: 1471
		wdDialogNewToolbar = 586,
		// Token: 0x040005C0 RID: 1472
		wdDialogToolsEnvelopesAndLabels = 607,
		// Token: 0x040005C1 RID: 1473
		wdDialogFormatCallout = 610,
		// Token: 0x040005C2 RID: 1474
		wdDialogTableFormatCell = 612,
		// Token: 0x040005C3 RID: 1475
		wdDialogToolsCustomizeMenuBar = 615,
		// Token: 0x040005C4 RID: 1476
		wdDialogFileRoutingSlip = 624,
		// Token: 0x040005C5 RID: 1477
		wdDialogEditTOACategory,
		// Token: 0x040005C6 RID: 1478
		wdDialogToolsManageFields = 631,
		// Token: 0x040005C7 RID: 1479
		wdDialogDrawSnapToGrid = 633,
		// Token: 0x040005C8 RID: 1480
		wdDialogDrawAlign,
		// Token: 0x040005C9 RID: 1481
		wdDialogMailMergeCreateDataSource = 642,
		// Token: 0x040005CA RID: 1482
		wdDialogMailMergeCreateHeaderSource,
		// Token: 0x040005CB RID: 1483
		wdDialogMailMerge = 676,
		// Token: 0x040005CC RID: 1484
		wdDialogMailMergeCheck,
		// Token: 0x040005CD RID: 1485
		wdDialogMailMergeHelper = 680,
		// Token: 0x040005CE RID: 1486
		wdDialogMailMergeQueryOptions,
		// Token: 0x040005CF RID: 1487
		wdDialogFileMacPageSetup = 685,
		// Token: 0x040005D0 RID: 1488
		wdDialogListCommands = 723,
		// Token: 0x040005D1 RID: 1489
		wdDialogEditCreatePublisher = 732,
		// Token: 0x040005D2 RID: 1490
		wdDialogEditSubscribeTo,
		// Token: 0x040005D3 RID: 1491
		wdDialogEditPublishOptions = 735,
		// Token: 0x040005D4 RID: 1492
		wdDialogEditSubscribeOptions,
		// Token: 0x040005D5 RID: 1493
		wdDialogFileMacCustomPageSetupGX,
		// Token: 0x040005D6 RID: 1494
		wdDialogToolsOptionsTypography = 739,
		// Token: 0x040005D7 RID: 1495
		wdDialogToolsAutoCorrectExceptions = 762,
		// Token: 0x040005D8 RID: 1496
		wdDialogToolsOptionsAutoFormatAsYouType = 778,
		// Token: 0x040005D9 RID: 1497
		wdDialogMailMergeUseAddressBook,
		// Token: 0x040005DA RID: 1498
		wdDialogToolsHangulHanjaConversion = 784,
		// Token: 0x040005DB RID: 1499
		wdDialogToolsOptionsFuzzy = 790,
		// Token: 0x040005DC RID: 1500
		wdDialogEditGoToOld = 811,
		// Token: 0x040005DD RID: 1501
		wdDialogInsertNumber,
		// Token: 0x040005DE RID: 1502
		wdDialogLetterWizard = 821,
		// Token: 0x040005DF RID: 1503
		wdDialogFormatBulletsAndNumbering = 824,
		// Token: 0x040005E0 RID: 1504
		wdDialogToolsSpellingAndGrammar = 828,
		// Token: 0x040005E1 RID: 1505
		wdDialogToolsCreateDirectory = 833,
		// Token: 0x040005E2 RID: 1506
		wdDialogTableWrapping = 854,
		// Token: 0x040005E3 RID: 1507
		wdDialogFormatTheme,
		// Token: 0x040005E4 RID: 1508
		wdDialogTableProperties = 861,
		// Token: 0x040005E5 RID: 1509
		wdDialogEmailOptions = 863,
		// Token: 0x040005E6 RID: 1510
		wdDialogCreateAutoText = 872,
		// Token: 0x040005E7 RID: 1511
		wdDialogToolsAutoSummarize = 874,
		// Token: 0x040005E8 RID: 1512
		wdDialogToolsGrammarSettings = 885,
		// Token: 0x040005E9 RID: 1513
		wdDialogEditGoTo = 896,
		// Token: 0x040005EA RID: 1514
		wdDialogWebOptions = 898,
		// Token: 0x040005EB RID: 1515
		wdDialogInsertHyperlink = 925,
		// Token: 0x040005EC RID: 1516
		wdDialogToolsAutoManager = 915,
		// Token: 0x040005ED RID: 1517
		wdDialogFileVersions = 945,
		// Token: 0x040005EE RID: 1518
		wdDialogToolsOptionsAutoFormat = 959,
		// Token: 0x040005EF RID: 1519
		wdDialogFormatDrawingObject,
		// Token: 0x040005F0 RID: 1520
		wdDialogToolsOptions = 974,
		// Token: 0x040005F1 RID: 1521
		wdDialogFitText = 983,
		// Token: 0x040005F2 RID: 1522
		wdDialogEditAutoText = 985,
		// Token: 0x040005F3 RID: 1523
		wdDialogPhoneticGuide,
		// Token: 0x040005F4 RID: 1524
		wdDialogToolsDictionary = 989,
		// Token: 0x040005F5 RID: 1525
		wdDialogFileSaveVersion = 1007,
		// Token: 0x040005F6 RID: 1526
		wdDialogToolsOptionsBidi = 1029,
		// Token: 0x040005F7 RID: 1527
		wdDialogFrameSetProperties = 1074,
		// Token: 0x040005F8 RID: 1528
		wdDialogTableTableOptions = 1080,
		// Token: 0x040005F9 RID: 1529
		wdDialogTableCellOptions,
		// Token: 0x040005FA RID: 1530
		wdDialogIMESetDefault = 1094,
		// Token: 0x040005FB RID: 1531
		wdDialogTCSCTranslator = 1156,
		// Token: 0x040005FC RID: 1532
		wdDialogHorizontalInVertical = 1160,
		// Token: 0x040005FD RID: 1533
		wdDialogTwoLinesInOne,
		// Token: 0x040005FE RID: 1534
		wdDialogFormatEncloseCharacters,
		// Token: 0x040005FF RID: 1535
		wdDialogConsistencyChecker = 1121,
		// Token: 0x04000600 RID: 1536
		wdDialogToolsOptionsSmartTag = 1395,
		// Token: 0x04000601 RID: 1537
		wdDialogFormatStylesCustom = 1248,
		// Token: 0x04000602 RID: 1538
		wdDialogCSSLinks = 1261,
		// Token: 0x04000603 RID: 1539
		wdDialogInsertWebComponent = 1324,
		// Token: 0x04000604 RID: 1540
		wdDialogToolsOptionsEditCopyPaste = 1356,
		// Token: 0x04000605 RID: 1541
		wdDialogToolsOptionsSecurity = 1361,
		// Token: 0x04000606 RID: 1542
		wdDialogSearch = 1363,
		// Token: 0x04000607 RID: 1543
		wdDialogShowRepairs = 1381,
		// Token: 0x04000608 RID: 1544
		wdDialogMailMergeInsertAsk = 4047,
		// Token: 0x04000609 RID: 1545
		wdDialogMailMergeInsertFillIn,
		// Token: 0x0400060A RID: 1546
		wdDialogMailMergeInsertIf,
		// Token: 0x0400060B RID: 1547
		wdDialogMailMergeInsertNextIf = 4053,
		// Token: 0x0400060C RID: 1548
		wdDialogMailMergeInsertSet,
		// Token: 0x0400060D RID: 1549
		wdDialogMailMergeInsertSkipIf,
		// Token: 0x0400060E RID: 1550
		wdDialogMailMergeFieldMapping = 1304,
		// Token: 0x0400060F RID: 1551
		wdDialogMailMergeInsertAddressBlock,
		// Token: 0x04000610 RID: 1552
		wdDialogMailMergeInsertGreetingLine,
		// Token: 0x04000611 RID: 1553
		wdDialogMailMergeInsertFields,
		// Token: 0x04000612 RID: 1554
		wdDialogMailMergeRecipients,
		// Token: 0x04000613 RID: 1555
		wdDialogMailMergeFindRecipient = 1326,
		// Token: 0x04000614 RID: 1556
		wdDialogMailMergeSetDocumentType = 1339,
		// Token: 0x04000615 RID: 1557
		wdDialogXMLElementAttributes = 1460,
		// Token: 0x04000616 RID: 1558
		wdDialogSchemaLibrary = 1417,
		// Token: 0x04000617 RID: 1559
		wdDialogPermission = 1469,
		// Token: 0x04000618 RID: 1560
		wdDialogMyPermission = 1437,
		// Token: 0x04000619 RID: 1561
		wdDialogXMLOptions = 1425,
		// Token: 0x0400061A RID: 1562
		wdDialogFormattingRestrictions = 1427
	}
}
