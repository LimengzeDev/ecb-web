using System;

namespace Excel
{
	// Token: 0x020000A7 RID: 167
	public enum XlBuiltInDialog
	{
		// Token: 0x040004BD RID: 1213
		xlDialogOpen = 1,
		// Token: 0x040004BE RID: 1214
		xlDialogOpenLinks,
		// Token: 0x040004BF RID: 1215
		xlDialogSaveAs = 5,
		// Token: 0x040004C0 RID: 1216
		xlDialogFileDelete,
		// Token: 0x040004C1 RID: 1217
		xlDialogPageSetup,
		// Token: 0x040004C2 RID: 1218
		xlDialogPrint,
		// Token: 0x040004C3 RID: 1219
		xlDialogPrinterSetup,
		// Token: 0x040004C4 RID: 1220
		xlDialogArrangeAll = 12,
		// Token: 0x040004C5 RID: 1221
		xlDialogWindowSize,
		// Token: 0x040004C6 RID: 1222
		xlDialogWindowMove,
		// Token: 0x040004C7 RID: 1223
		xlDialogRun = 17,
		// Token: 0x040004C8 RID: 1224
		xlDialogSetPrintTitles = 23,
		// Token: 0x040004C9 RID: 1225
		xlDialogFont = 26,
		// Token: 0x040004CA RID: 1226
		xlDialogDisplay,
		// Token: 0x040004CB RID: 1227
		xlDialogProtectDocument,
		// Token: 0x040004CC RID: 1228
		xlDialogCalculation = 32,
		// Token: 0x040004CD RID: 1229
		xlDialogExtract = 35,
		// Token: 0x040004CE RID: 1230
		xlDialogDataDelete,
		// Token: 0x040004CF RID: 1231
		xlDialogSort = 39,
		// Token: 0x040004D0 RID: 1232
		xlDialogDataSeries,
		// Token: 0x040004D1 RID: 1233
		xlDialogTable,
		// Token: 0x040004D2 RID: 1234
		xlDialogFormatNumber,
		// Token: 0x040004D3 RID: 1235
		xlDialogAlignment,
		// Token: 0x040004D4 RID: 1236
		xlDialogStyle,
		// Token: 0x040004D5 RID: 1237
		xlDialogBorder,
		// Token: 0x040004D6 RID: 1238
		xlDialogCellProtection,
		// Token: 0x040004D7 RID: 1239
		xlDialogColumnWidth,
		// Token: 0x040004D8 RID: 1240
		xlDialogClear = 52,
		// Token: 0x040004D9 RID: 1241
		xlDialogPasteSpecial,
		// Token: 0x040004DA RID: 1242
		xlDialogEditDelete,
		// Token: 0x040004DB RID: 1243
		xlDialogInsert,
		// Token: 0x040004DC RID: 1244
		xlDialogPasteNames = 58,
		// Token: 0x040004DD RID: 1245
		xlDialogDefineName = 61,
		// Token: 0x040004DE RID: 1246
		xlDialogCreateNames,
		// Token: 0x040004DF RID: 1247
		xlDialogFormulaGoto,
		// Token: 0x040004E0 RID: 1248
		xlDialogFormulaFind,
		// Token: 0x040004E1 RID: 1249
		xlDialogGalleryArea = 67,
		// Token: 0x040004E2 RID: 1250
		xlDialogGalleryBar,
		// Token: 0x040004E3 RID: 1251
		xlDialogGalleryColumn,
		// Token: 0x040004E4 RID: 1252
		xlDialogGalleryLine,
		// Token: 0x040004E5 RID: 1253
		xlDialogGalleryPie,
		// Token: 0x040004E6 RID: 1254
		xlDialogGalleryScatter,
		// Token: 0x040004E7 RID: 1255
		xlDialogCombination,
		// Token: 0x040004E8 RID: 1256
		xlDialogGridlines = 76,
		// Token: 0x040004E9 RID: 1257
		xlDialogAxes = 78,
		// Token: 0x040004EA RID: 1258
		xlDialogAttachText = 80,
		// Token: 0x040004EB RID: 1259
		xlDialogPatterns = 84,
		// Token: 0x040004EC RID: 1260
		xlDialogMainChart,
		// Token: 0x040004ED RID: 1261
		xlDialogOverlay,
		// Token: 0x040004EE RID: 1262
		xlDialogScale,
		// Token: 0x040004EF RID: 1263
		xlDialogFormatLegend,
		// Token: 0x040004F0 RID: 1264
		xlDialogFormatText,
		// Token: 0x040004F1 RID: 1265
		xlDialogParse = 91,
		// Token: 0x040004F2 RID: 1266
		xlDialogUnhide = 94,
		// Token: 0x040004F3 RID: 1267
		xlDialogWorkspace,
		// Token: 0x040004F4 RID: 1268
		xlDialogActivate = 103,
		// Token: 0x040004F5 RID: 1269
		xlDialogCopyPicture = 108,
		// Token: 0x040004F6 RID: 1270
		xlDialogDeleteName = 110,
		// Token: 0x040004F7 RID: 1271
		xlDialogDeleteFormat,
		// Token: 0x040004F8 RID: 1272
		xlDialogNew = 119,
		// Token: 0x040004F9 RID: 1273
		xlDialogRowHeight = 127,
		// Token: 0x040004FA RID: 1274
		xlDialogFormatMove,
		// Token: 0x040004FB RID: 1275
		xlDialogFormatSize,
		// Token: 0x040004FC RID: 1276
		xlDialogFormulaReplace,
		// Token: 0x040004FD RID: 1277
		xlDialogSelectSpecial = 132,
		// Token: 0x040004FE RID: 1278
		xlDialogApplyNames,
		// Token: 0x040004FF RID: 1279
		xlDialogReplaceFont,
		// Token: 0x04000500 RID: 1280
		xlDialogSplit = 137,
		// Token: 0x04000501 RID: 1281
		xlDialogOutline = 142,
		// Token: 0x04000502 RID: 1282
		xlDialogSaveWorkbook = 145,
		// Token: 0x04000503 RID: 1283
		xlDialogCopyChart = 147,
		// Token: 0x04000504 RID: 1284
		xlDialogFormatFont = 150,
		// Token: 0x04000505 RID: 1285
		xlDialogNote = 154,
		// Token: 0x04000506 RID: 1286
		xlDialogSetUpdateStatus = 159,
		// Token: 0x04000507 RID: 1287
		xlDialogColorPalette = 161,
		// Token: 0x04000508 RID: 1288
		xlDialogChangeLink = 166,
		// Token: 0x04000509 RID: 1289
		xlDialogAppMove = 170,
		// Token: 0x0400050A RID: 1290
		xlDialogAppSize,
		// Token: 0x0400050B RID: 1291
		xlDialogMainChartType = 185,
		// Token: 0x0400050C RID: 1292
		xlDialogOverlayChartType,
		// Token: 0x0400050D RID: 1293
		xlDialogOpenMail = 188,
		// Token: 0x0400050E RID: 1294
		xlDialogSendMail,
		// Token: 0x0400050F RID: 1295
		xlDialogStandardFont,
		// Token: 0x04000510 RID: 1296
		xlDialogConsolidate,
		// Token: 0x04000511 RID: 1297
		xlDialogSortSpecial,
		// Token: 0x04000512 RID: 1298
		xlDialogGallery3dArea,
		// Token: 0x04000513 RID: 1299
		xlDialogGallery3dColumn,
		// Token: 0x04000514 RID: 1300
		xlDialogGallery3dLine,
		// Token: 0x04000515 RID: 1301
		xlDialogGallery3dPie,
		// Token: 0x04000516 RID: 1302
		xlDialogView3d,
		// Token: 0x04000517 RID: 1303
		xlDialogGoalSeek,
		// Token: 0x04000518 RID: 1304
		xlDialogWorkgroup,
		// Token: 0x04000519 RID: 1305
		xlDialogFillGroup,
		// Token: 0x0400051A RID: 1306
		xlDialogUpdateLink,
		// Token: 0x0400051B RID: 1307
		xlDialogPromote,
		// Token: 0x0400051C RID: 1308
		xlDialogDemote,
		// Token: 0x0400051D RID: 1309
		xlDialogShowDetail,
		// Token: 0x0400051E RID: 1310
		xlDialogObjectProperties = 207,
		// Token: 0x0400051F RID: 1311
		xlDialogSaveNewObject,
		// Token: 0x04000520 RID: 1312
		xlDialogApplyStyle = 212,
		// Token: 0x04000521 RID: 1313
		xlDialogAssignToObject,
		// Token: 0x04000522 RID: 1314
		xlDialogObjectProtection,
		// Token: 0x04000523 RID: 1315
		xlDialogCreatePublisher = 217,
		// Token: 0x04000524 RID: 1316
		xlDialogSubscribeTo,
		// Token: 0x04000525 RID: 1317
		xlDialogShowToolbar = 220,
		// Token: 0x04000526 RID: 1318
		xlDialogPrintPreview = 222,
		// Token: 0x04000527 RID: 1319
		xlDialogEditColor,
		// Token: 0x04000528 RID: 1320
		xlDialogFormatMain = 225,
		// Token: 0x04000529 RID: 1321
		xlDialogFormatOverlay,
		// Token: 0x0400052A RID: 1322
		xlDialogEditSeries = 228,
		// Token: 0x0400052B RID: 1323
		xlDialogDefineStyle,
		// Token: 0x0400052C RID: 1324
		xlDialogGalleryRadar = 249,
		// Token: 0x0400052D RID: 1325
		xlDialogEditionOptions = 251,
		// Token: 0x0400052E RID: 1326
		xlDialogZoom = 256,
		// Token: 0x0400052F RID: 1327
		xlDialogInsertObject = 259,
		// Token: 0x04000530 RID: 1328
		xlDialogSize = 261,
		// Token: 0x04000531 RID: 1329
		xlDialogMove,
		// Token: 0x04000532 RID: 1330
		xlDialogFormatAuto = 269,
		// Token: 0x04000533 RID: 1331
		xlDialogGallery3dBar = 272,
		// Token: 0x04000534 RID: 1332
		xlDialogGallery3dSurface,
		// Token: 0x04000535 RID: 1333
		xlDialogCustomizeToolbar = 276,
		// Token: 0x04000536 RID: 1334
		xlDialogWorkbookAdd = 281,
		// Token: 0x04000537 RID: 1335
		xlDialogWorkbookMove,
		// Token: 0x04000538 RID: 1336
		xlDialogWorkbookCopy,
		// Token: 0x04000539 RID: 1337
		xlDialogWorkbookOptions,
		// Token: 0x0400053A RID: 1338
		xlDialogSaveWorkspace,
		// Token: 0x0400053B RID: 1339
		xlDialogChartWizard = 288,
		// Token: 0x0400053C RID: 1340
		xlDialogAssignToTool = 293,
		// Token: 0x0400053D RID: 1341
		xlDialogPlacement = 300,
		// Token: 0x0400053E RID: 1342
		xlDialogFillWorkgroup,
		// Token: 0x0400053F RID: 1343
		xlDialogWorkbookNew,
		// Token: 0x04000540 RID: 1344
		xlDialogScenarioCells = 305,
		// Token: 0x04000541 RID: 1345
		xlDialogScenarioAdd = 307,
		// Token: 0x04000542 RID: 1346
		xlDialogScenarioEdit,
		// Token: 0x04000543 RID: 1347
		xlDialogScenarioSummary = 311,
		// Token: 0x04000544 RID: 1348
		xlDialogPivotTableWizard,
		// Token: 0x04000545 RID: 1349
		xlDialogPivotFieldProperties,
		// Token: 0x04000546 RID: 1350
		xlDialogOptionsCalculation = 318,
		// Token: 0x04000547 RID: 1351
		xlDialogOptionsEdit,
		// Token: 0x04000548 RID: 1352
		xlDialogOptionsView,
		// Token: 0x04000549 RID: 1353
		xlDialogAddinManager,
		// Token: 0x0400054A RID: 1354
		xlDialogMenuEditor,
		// Token: 0x0400054B RID: 1355
		xlDialogAttachToolbars,
		// Token: 0x0400054C RID: 1356
		xlDialogOptionsChart = 325,
		// Token: 0x0400054D RID: 1357
		xlDialogVbaInsertFile = 328,
		// Token: 0x0400054E RID: 1358
		xlDialogVbaProcedureDefinition = 330,
		// Token: 0x0400054F RID: 1359
		xlDialogRoutingSlip = 336,
		// Token: 0x04000550 RID: 1360
		xlDialogMailLogon = 339,
		// Token: 0x04000551 RID: 1361
		xlDialogInsertPicture = 342,
		// Token: 0x04000552 RID: 1362
		xlDialogGalleryDoughnut = 344,
		// Token: 0x04000553 RID: 1363
		xlDialogChartTrend = 350,
		// Token: 0x04000554 RID: 1364
		xlDialogWorkbookInsert = 354,
		// Token: 0x04000555 RID: 1365
		xlDialogOptionsTransition,
		// Token: 0x04000556 RID: 1366
		xlDialogOptionsGeneral,
		// Token: 0x04000557 RID: 1367
		xlDialogFilterAdvanced = 370,
		// Token: 0x04000558 RID: 1368
		xlDialogMailNextLetter = 378,
		// Token: 0x04000559 RID: 1369
		xlDialogDataLabel,
		// Token: 0x0400055A RID: 1370
		xlDialogInsertTitle,
		// Token: 0x0400055B RID: 1371
		xlDialogFontProperties,
		// Token: 0x0400055C RID: 1372
		xlDialogMacroOptions,
		// Token: 0x0400055D RID: 1373
		xlDialogWorkbookUnhide = 384,
		// Token: 0x0400055E RID: 1374
		xlDialogWorkbookName = 386,
		// Token: 0x0400055F RID: 1375
		xlDialogGalleryCustom = 388,
		// Token: 0x04000560 RID: 1376
		xlDialogAddChartAutoformat = 390,
		// Token: 0x04000561 RID: 1377
		xlDialogChartAddData = 392,
		// Token: 0x04000562 RID: 1378
		xlDialogTabOrder = 394,
		// Token: 0x04000563 RID: 1379
		xlDialogSubtotalCreate = 398,
		// Token: 0x04000564 RID: 1380
		xlDialogWorkbookTabSplit = 415,
		// Token: 0x04000565 RID: 1381
		xlDialogWorkbookProtect = 417,
		// Token: 0x04000566 RID: 1382
		xlDialogScrollbarProperties = 420,
		// Token: 0x04000567 RID: 1383
		xlDialogPivotShowPages,
		// Token: 0x04000568 RID: 1384
		xlDialogTextToColumns,
		// Token: 0x04000569 RID: 1385
		xlDialogFormatCharttype,
		// Token: 0x0400056A RID: 1386
		xlDialogPivotFieldGroup = 433,
		// Token: 0x0400056B RID: 1387
		xlDialogPivotFieldUngroup,
		// Token: 0x0400056C RID: 1388
		xlDialogCheckboxProperties,
		// Token: 0x0400056D RID: 1389
		xlDialogLabelProperties,
		// Token: 0x0400056E RID: 1390
		xlDialogListboxProperties,
		// Token: 0x0400056F RID: 1391
		xlDialogEditboxProperties,
		// Token: 0x04000570 RID: 1392
		xlDialogOpenText = 441,
		// Token: 0x04000571 RID: 1393
		xlDialogPushbuttonProperties = 445,
		// Token: 0x04000572 RID: 1394
		xlDialogFilter = 447,
		// Token: 0x04000573 RID: 1395
		xlDialogFunctionWizard = 450,
		// Token: 0x04000574 RID: 1396
		xlDialogSaveCopyAs = 456,
		// Token: 0x04000575 RID: 1397
		xlDialogOptionsListsAdd = 458,
		// Token: 0x04000576 RID: 1398
		xlDialogSeriesAxes = 460,
		// Token: 0x04000577 RID: 1399
		xlDialogSeriesX,
		// Token: 0x04000578 RID: 1400
		xlDialogSeriesY,
		// Token: 0x04000579 RID: 1401
		xlDialogErrorbarX,
		// Token: 0x0400057A RID: 1402
		xlDialogErrorbarY,
		// Token: 0x0400057B RID: 1403
		xlDialogFormatChart,
		// Token: 0x0400057C RID: 1404
		xlDialogSeriesOrder,
		// Token: 0x0400057D RID: 1405
		xlDialogMailEditMailer = 470,
		// Token: 0x0400057E RID: 1406
		xlDialogStandardWidth = 472,
		// Token: 0x0400057F RID: 1407
		xlDialogScenarioMerge,
		// Token: 0x04000580 RID: 1408
		xlDialogProperties,
		// Token: 0x04000581 RID: 1409
		xlDialogSummaryInfo = 474,
		// Token: 0x04000582 RID: 1410
		xlDialogFindFile,
		// Token: 0x04000583 RID: 1411
		xlDialogActiveCellFont,
		// Token: 0x04000584 RID: 1412
		xlDialogVbaMakeAddin = 478,
		// Token: 0x04000585 RID: 1413
		xlDialogFileSharing = 481,
		// Token: 0x04000586 RID: 1414
		xlDialogAutoCorrect = 485,
		// Token: 0x04000587 RID: 1415
		xlDialogCustomViews = 493,
		// Token: 0x04000588 RID: 1416
		xlDialogInsertNameLabel = 496,
		// Token: 0x04000589 RID: 1417
		xlDialogSeriesShape = 504,
		// Token: 0x0400058A RID: 1418
		xlDialogChartOptionsDataLabels,
		// Token: 0x0400058B RID: 1419
		xlDialogChartOptionsDataTable,
		// Token: 0x0400058C RID: 1420
		xlDialogSetBackgroundPicture = 509,
		// Token: 0x0400058D RID: 1421
		xlDialogDataValidation = 525,
		// Token: 0x0400058E RID: 1422
		xlDialogChartType,
		// Token: 0x0400058F RID: 1423
		xlDialogChartLocation,
		// Token: 0x04000590 RID: 1424
		_xlDialogPhonetic = 538,
		// Token: 0x04000591 RID: 1425
		xlDialogChartSourceData = 540,
		// Token: 0x04000592 RID: 1426
		_xlDialogChartSourceData,
		// Token: 0x04000593 RID: 1427
		xlDialogSeriesOptions = 557,
		// Token: 0x04000594 RID: 1428
		xlDialogPivotTableOptions = 567,
		// Token: 0x04000595 RID: 1429
		xlDialogPivotSolveOrder,
		// Token: 0x04000596 RID: 1430
		xlDialogPivotCalculatedField = 570,
		// Token: 0x04000597 RID: 1431
		xlDialogPivotCalculatedItem = 572,
		// Token: 0x04000598 RID: 1432
		xlDialogConditionalFormatting = 583,
		// Token: 0x04000599 RID: 1433
		xlDialogInsertHyperlink = 596,
		// Token: 0x0400059A RID: 1434
		xlDialogProtectSharing = 620,
		// Token: 0x0400059B RID: 1435
		xlDialogOptionsME = 647,
		// Token: 0x0400059C RID: 1436
		xlDialogPublishAsWebPage = 653,
		// Token: 0x0400059D RID: 1437
		xlDialogPhonetic = 656,
		// Token: 0x0400059E RID: 1438
		xlDialogNewWebQuery = 667,
		// Token: 0x0400059F RID: 1439
		xlDialogImportTextFile = 666,
		// Token: 0x040005A0 RID: 1440
		xlDialogExternalDataProperties = 530,
		// Token: 0x040005A1 RID: 1441
		xlDialogWebOptionsGeneral = 683,
		// Token: 0x040005A2 RID: 1442
		xlDialogWebOptionsFiles,
		// Token: 0x040005A3 RID: 1443
		xlDialogWebOptionsPictures,
		// Token: 0x040005A4 RID: 1444
		xlDialogWebOptionsEncoding,
		// Token: 0x040005A5 RID: 1445
		xlDialogWebOptionsFonts,
		// Token: 0x040005A6 RID: 1446
		xlDialogPivotClientServerSet = 689,
		// Token: 0x040005A7 RID: 1447
		xlDialogPropertyFields = 754,
		// Token: 0x040005A8 RID: 1448
		xlDialogSearch = 731,
		// Token: 0x040005A9 RID: 1449
		xlDialogEvaluateFormula = 709,
		// Token: 0x040005AA RID: 1450
		xlDialogDataLabelMultiple = 723,
		// Token: 0x040005AB RID: 1451
		xlDialogChartOptionsDataLabelMultiple,
		// Token: 0x040005AC RID: 1452
		xlDialogErrorChecking = 732,
		// Token: 0x040005AD RID: 1453
		xlDialogWebOptionsBrowsers = 773,
		// Token: 0x040005AE RID: 1454
		xlDialogCreateList = 796,
		// Token: 0x040005AF RID: 1455
		xlDialogPermission = 832,
		// Token: 0x040005B0 RID: 1456
		xlDialogMyPermission = 834
	}
}
