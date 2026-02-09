using System;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000060 RID: 96
	public enum WdWordDialogTab
	{
		// Token: 0x040004E2 RID: 1250
		wdDialogToolsOptionsTabView = 204,
		// Token: 0x040004E3 RID: 1251
		wdDialogToolsOptionsTabGeneral = 203,
		// Token: 0x040004E4 RID: 1252
		wdDialogToolsOptionsTabEdit = 224,
		// Token: 0x040004E5 RID: 1253
		wdDialogToolsOptionsTabPrint = 208,
		// Token: 0x040004E6 RID: 1254
		wdDialogToolsOptionsTabSave,
		// Token: 0x040004E7 RID: 1255
		wdDialogToolsOptionsTabProofread = 211,
		// Token: 0x040004E8 RID: 1256
		wdDialogToolsOptionsTabTrackChanges = 386,
		// Token: 0x040004E9 RID: 1257
		wdDialogToolsOptionsTabUserInfo = 213,
		// Token: 0x040004EA RID: 1258
		wdDialogToolsOptionsTabCompatibility = 525,
		// Token: 0x040004EB RID: 1259
		wdDialogToolsOptionsTabTypography = 739,
		// Token: 0x040004EC RID: 1260
		wdDialogToolsOptionsTabFileLocations = 225,
		// Token: 0x040004ED RID: 1261
		wdDialogToolsOptionsTabFuzzy = 790,
		// Token: 0x040004EE RID: 1262
		wdDialogToolsOptionsTabHangulHanjaConversion = 786,
		// Token: 0x040004EF RID: 1263
		wdDialogToolsOptionsTabBidi = 1029,
		// Token: 0x040004F0 RID: 1264
		wdDialogToolsOptionsTabSecurity = 1361,
		// Token: 0x040004F1 RID: 1265
		wdDialogFilePageSetupTabMargins = 150000,
		// Token: 0x040004F2 RID: 1266
		wdDialogFilePageSetupTabPaper,
		// Token: 0x040004F3 RID: 1267
		wdDialogFilePageSetupTabLayout = 150003,
		// Token: 0x040004F4 RID: 1268
		wdDialogFilePageSetupTabCharsLines,
		// Token: 0x040004F5 RID: 1269
		wdDialogInsertSymbolTabSymbols = 200000,
		// Token: 0x040004F6 RID: 1270
		wdDialogInsertSymbolTabSpecialCharacters,
		// Token: 0x040004F7 RID: 1271
		wdDialogNoteOptionsTabAllFootnotes = 300000,
		// Token: 0x040004F8 RID: 1272
		wdDialogNoteOptionsTabAllEndnotes,
		// Token: 0x040004F9 RID: 1273
		wdDialogInsertIndexAndTablesTabIndex = 400000,
		// Token: 0x040004FA RID: 1274
		wdDialogInsertIndexAndTablesTabTableOfContents,
		// Token: 0x040004FB RID: 1275
		wdDialogInsertIndexAndTablesTabTableOfFigures,
		// Token: 0x040004FC RID: 1276
		wdDialogInsertIndexAndTablesTabTableOfAuthorities,
		// Token: 0x040004FD RID: 1277
		wdDialogOrganizerTabStyles = 500000,
		// Token: 0x040004FE RID: 1278
		wdDialogOrganizerTabAutoText,
		// Token: 0x040004FF RID: 1279
		wdDialogOrganizerTabCommandBars,
		// Token: 0x04000500 RID: 1280
		wdDialogOrganizerTabMacros,
		// Token: 0x04000501 RID: 1281
		wdDialogFormatFontTabFont = 600000,
		// Token: 0x04000502 RID: 1282
		wdDialogFormatFontTabCharacterSpacing,
		// Token: 0x04000503 RID: 1283
		wdDialogFormatFontTabAnimation,
		// Token: 0x04000504 RID: 1284
		wdDialogFormatBordersAndShadingTabBorders = 700000,
		// Token: 0x04000505 RID: 1285
		wdDialogFormatBordersAndShadingTabPageBorder,
		// Token: 0x04000506 RID: 1286
		wdDialogFormatBordersAndShadingTabShading,
		// Token: 0x04000507 RID: 1287
		wdDialogToolsEnvelopesAndLabelsTabEnvelopes = 800000,
		// Token: 0x04000508 RID: 1288
		wdDialogToolsEnvelopesAndLabelsTabLabels,
		// Token: 0x04000509 RID: 1289
		wdDialogFormatParagraphTabIndentsAndSpacing = 1000000,
		// Token: 0x0400050A RID: 1290
		wdDialogFormatParagraphTabTextFlow,
		// Token: 0x0400050B RID: 1291
		wdDialogFormatParagraphTabTeisai,
		// Token: 0x0400050C RID: 1292
		wdDialogFormatDrawingObjectTabColorsAndLines = 1200000,
		// Token: 0x0400050D RID: 1293
		wdDialogFormatDrawingObjectTabSize,
		// Token: 0x0400050E RID: 1294
		wdDialogFormatDrawingObjectTabPosition,
		// Token: 0x0400050F RID: 1295
		wdDialogFormatDrawingObjectTabWrapping,
		// Token: 0x04000510 RID: 1296
		wdDialogFormatDrawingObjectTabPicture,
		// Token: 0x04000511 RID: 1297
		wdDialogFormatDrawingObjectTabTextbox,
		// Token: 0x04000512 RID: 1298
		wdDialogFormatDrawingObjectTabWeb,
		// Token: 0x04000513 RID: 1299
		wdDialogFormatDrawingObjectTabHR,
		// Token: 0x04000514 RID: 1300
		wdDialogToolsAutoCorrectExceptionsTabFirstLetter = 1400000,
		// Token: 0x04000515 RID: 1301
		wdDialogToolsAutoCorrectExceptionsTabInitialCaps,
		// Token: 0x04000516 RID: 1302
		wdDialogToolsAutoCorrectExceptionsTabHangulAndAlphabet,
		// Token: 0x04000517 RID: 1303
		wdDialogToolsAutoCorrectExceptionsTabIac,
		// Token: 0x04000518 RID: 1304
		wdDialogFormatBulletsAndNumberingTabBulleted = 1500000,
		// Token: 0x04000519 RID: 1305
		wdDialogFormatBulletsAndNumberingTabNumbered,
		// Token: 0x0400051A RID: 1306
		wdDialogFormatBulletsAndNumberingTabOutlineNumbered,
		// Token: 0x0400051B RID: 1307
		wdDialogLetterWizardTabLetterFormat = 1600000,
		// Token: 0x0400051C RID: 1308
		wdDialogLetterWizardTabRecipientInfo,
		// Token: 0x0400051D RID: 1309
		wdDialogLetterWizardTabOtherElements,
		// Token: 0x0400051E RID: 1310
		wdDialogLetterWizardTabSenderInfo,
		// Token: 0x0400051F RID: 1311
		wdDialogToolsAutoManagerTabAutoCorrect = 1700000,
		// Token: 0x04000520 RID: 1312
		wdDialogToolsAutoManagerTabAutoFormatAsYouType,
		// Token: 0x04000521 RID: 1313
		wdDialogToolsAutoManagerTabAutoText,
		// Token: 0x04000522 RID: 1314
		wdDialogToolsAutoManagerTabAutoFormat,
		// Token: 0x04000523 RID: 1315
		wdDialogToolsAutoManagerTabSmartTags,
		// Token: 0x04000524 RID: 1316
		wdDialogTablePropertiesTabTable = 1800000,
		// Token: 0x04000525 RID: 1317
		wdDialogTablePropertiesTabRow,
		// Token: 0x04000526 RID: 1318
		wdDialogTablePropertiesTabColumn,
		// Token: 0x04000527 RID: 1319
		wdDialogTablePropertiesTabCell,
		// Token: 0x04000528 RID: 1320
		wdDialogEmailOptionsTabSignature = 1900000,
		// Token: 0x04000529 RID: 1321
		wdDialogEmailOptionsTabStationary,
		// Token: 0x0400052A RID: 1322
		wdDialogEmailOptionsTabQuoting,
		// Token: 0x0400052B RID: 1323
		wdDialogWebOptionsBrowsers = 2000000,
		// Token: 0x0400052C RID: 1324
		wdDialogWebOptionsGeneral = 2000000,
		// Token: 0x0400052D RID: 1325
		wdDialogWebOptionsFiles,
		// Token: 0x0400052E RID: 1326
		wdDialogWebOptionsPictures,
		// Token: 0x0400052F RID: 1327
		wdDialogWebOptionsEncoding,
		// Token: 0x04000530 RID: 1328
		wdDialogWebOptionsFonts,
		// Token: 0x04000531 RID: 1329
		wdDialogToolsOptionsTabAcetate = 1266,
		// Token: 0x04000532 RID: 1330
		wdDialogTemplates = 2100000,
		// Token: 0x04000533 RID: 1331
		wdDialogTemplatesXMLSchema,
		// Token: 0x04000534 RID: 1332
		wdDialogTemplatesXMLExpansionPacks,
		// Token: 0x04000535 RID: 1333
		wdDialogTemplatesLinkedCSS
	}
}
