using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x02000644 RID: 1604
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_Compat
	{
		// Token: 0x06004326 RID: 17190 RVA: 0x0009FFE0 File Offset: 0x0009E1E0
		public static CT_Compat Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_Compat ct_Compat = new CT_Compat();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "useSingleBorderforContiguousCells")
				{
					ct_Compat.useSingleBorderforContiguousCells = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "wpJustification")
				{
					ct_Compat.wpJustification = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "noTabHangInd")
				{
					ct_Compat.noTabHangInd = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "noLeading")
				{
					ct_Compat.noLeading = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "spaceForUL")
				{
					ct_Compat.spaceForUL = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "noColumnBalance")
				{
					ct_Compat.noColumnBalance = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "balanceSingleByteDoubleByteWidth")
				{
					ct_Compat.balanceSingleByteDoubleByteWidth = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "noExtraLineSpacing")
				{
					ct_Compat.noExtraLineSpacing = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "doNotLeaveBackslashAlone")
				{
					ct_Compat.doNotLeaveBackslashAlone = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "ulTrailSpace")
				{
					ct_Compat.ulTrailSpace = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "doNotExpandShiftReturn")
				{
					ct_Compat.doNotExpandShiftReturn = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "spacingInWholePoints")
				{
					ct_Compat.spacingInWholePoints = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "lineWrapLikeWord6")
				{
					ct_Compat.lineWrapLikeWord6 = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "printBodyTextBeforeHeader")
				{
					ct_Compat.printBodyTextBeforeHeader = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "printColBlack")
				{
					ct_Compat.printColBlack = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "wpSpaceWidth")
				{
					ct_Compat.wpSpaceWidth = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "showBreaksInFrames")
				{
					ct_Compat.showBreaksInFrames = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "subFontBySize")
				{
					ct_Compat.subFontBySize = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "suppressBottomSpacing")
				{
					ct_Compat.suppressBottomSpacing = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "suppressTopSpacing")
				{
					ct_Compat.suppressTopSpacing = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "suppressSpacingAtTopOfPage")
				{
					ct_Compat.suppressSpacingAtTopOfPage = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "suppressTopSpacingWP")
				{
					ct_Compat.suppressTopSpacingWP = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "suppressSpBfAfterPgBrk")
				{
					ct_Compat.suppressSpBfAfterPgBrk = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "swapBordersFacingPages")
				{
					ct_Compat.swapBordersFacingPages = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "convMailMergeEsc")
				{
					ct_Compat.convMailMergeEsc = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "truncateFontHeightsLikeWP6")
				{
					ct_Compat.truncateFontHeightsLikeWP6 = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "mwSmallCaps")
				{
					ct_Compat.mwSmallCaps = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "usePrinterMetrics")
				{
					ct_Compat.usePrinterMetrics = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "doNotSuppressParagraphBorders")
				{
					ct_Compat.doNotSuppressParagraphBorders = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "wrapTrailSpaces")
				{
					ct_Compat.wrapTrailSpaces = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "footnoteLayoutLikeWW8")
				{
					ct_Compat.footnoteLayoutLikeWW8 = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "shapeLayoutLikeWW8")
				{
					ct_Compat.shapeLayoutLikeWW8 = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "alignTablesRowByRow")
				{
					ct_Compat.alignTablesRowByRow = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "forgetLastTabAlignment")
				{
					ct_Compat.forgetLastTabAlignment = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "adjustLineHeightInTable")
				{
					ct_Compat.adjustLineHeightInTable = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "autoSpaceLikeWord95")
				{
					ct_Compat.autoSpaceLikeWord95 = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "noSpaceRaiseLower")
				{
					ct_Compat.noSpaceRaiseLower = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "doNotUseHTMLParagraphAutoSpacing")
				{
					ct_Compat.doNotUseHTMLParagraphAutoSpacing = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "layoutRawTableWidth")
				{
					ct_Compat.layoutRawTableWidth = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "layoutTableRowsApart")
				{
					ct_Compat.layoutTableRowsApart = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "useWord97LineBreakRules")
				{
					ct_Compat.useWord97LineBreakRules = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "doNotBreakWrappedTables")
				{
					ct_Compat.doNotBreakWrappedTables = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "doNotSnapToGridInCell")
				{
					ct_Compat.doNotSnapToGridInCell = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "selectFldWithFirstOrLastChar")
				{
					ct_Compat.selectFldWithFirstOrLastChar = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "applyBreakingRules")
				{
					ct_Compat.applyBreakingRules = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "doNotWrapTextWithPunct")
				{
					ct_Compat.doNotWrapTextWithPunct = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "doNotUseEastAsianBreakRules")
				{
					ct_Compat.doNotUseEastAsianBreakRules = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "useWord2002TableStyleRules")
				{
					ct_Compat.useWord2002TableStyleRules = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "growAutofit")
				{
					ct_Compat.growAutofit = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "useFELayout")
				{
					ct_Compat.useFELayout = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "useNormalStyleForList")
				{
					ct_Compat.useNormalStyleForList = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "doNotUseIndentAsNumberingTabStop")
				{
					ct_Compat.doNotUseIndentAsNumberingTabStop = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "useAltKinsokuLineBreakRules")
				{
					ct_Compat.useAltKinsokuLineBreakRules = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "allowSpaceOfSameStyleInTable")
				{
					ct_Compat.allowSpaceOfSameStyleInTable = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "doNotSuppressIndentation")
				{
					ct_Compat.doNotSuppressIndentation = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "doNotAutofitConstrainedTables")
				{
					ct_Compat.doNotAutofitConstrainedTables = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "autofitToFirstFixedWidthCell")
				{
					ct_Compat.autofitToFirstFixedWidthCell = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "underlineTabInNumList")
				{
					ct_Compat.underlineTabInNumList = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "displayHangulFixedWidth")
				{
					ct_Compat.displayHangulFixedWidth = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "splitPgBreakAndParaMark")
				{
					ct_Compat.splitPgBreakAndParaMark = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "doNotVertAlignCellWithSp")
				{
					ct_Compat.doNotVertAlignCellWithSp = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "doNotBreakConstrainedForcedTable")
				{
					ct_Compat.doNotBreakConstrainedForcedTable = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "doNotVertAlignInTxbx")
				{
					ct_Compat.doNotVertAlignInTxbx = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "useAnsiKerningPairs")
				{
					ct_Compat.useAnsiKerningPairs = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "cachedColBalance")
				{
					ct_Compat.cachedColBalance = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_Compat;
		}

		// Token: 0x06004327 RID: 17191 RVA: 0x000A0968 File Offset: 0x0009EB68
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			sw.Write(">");
			if (this.useSingleBorderforContiguousCells != null)
			{
				this.useSingleBorderforContiguousCells.Write(sw, "useSingleBorderforContiguousCells");
			}
			if (this.wpJustification != null)
			{
				this.wpJustification.Write(sw, "wpJustification");
			}
			if (this.noTabHangInd != null)
			{
				this.noTabHangInd.Write(sw, "noTabHangInd");
			}
			if (this.noLeading != null)
			{
				this.noLeading.Write(sw, "noLeading");
			}
			if (this.spaceForUL != null)
			{
				this.spaceForUL.Write(sw, "spaceForUL");
			}
			if (this.noColumnBalance != null)
			{
				this.noColumnBalance.Write(sw, "noColumnBalance");
			}
			if (this.balanceSingleByteDoubleByteWidth != null)
			{
				this.balanceSingleByteDoubleByteWidth.Write(sw, "balanceSingleByteDoubleByteWidth");
			}
			if (this.noExtraLineSpacing != null)
			{
				this.noExtraLineSpacing.Write(sw, "noExtraLineSpacing");
			}
			if (this.doNotLeaveBackslashAlone != null)
			{
				this.doNotLeaveBackslashAlone.Write(sw, "doNotLeaveBackslashAlone");
			}
			if (this.ulTrailSpace != null)
			{
				this.ulTrailSpace.Write(sw, "ulTrailSpace");
			}
			if (this.doNotExpandShiftReturn != null)
			{
				this.doNotExpandShiftReturn.Write(sw, "doNotExpandShiftReturn");
			}
			if (this.spacingInWholePoints != null)
			{
				this.spacingInWholePoints.Write(sw, "spacingInWholePoints");
			}
			if (this.lineWrapLikeWord6 != null)
			{
				this.lineWrapLikeWord6.Write(sw, "lineWrapLikeWord6");
			}
			if (this.printBodyTextBeforeHeader != null)
			{
				this.printBodyTextBeforeHeader.Write(sw, "printBodyTextBeforeHeader");
			}
			if (this.printColBlack != null)
			{
				this.printColBlack.Write(sw, "printColBlack");
			}
			if (this.wpSpaceWidth != null)
			{
				this.wpSpaceWidth.Write(sw, "wpSpaceWidth");
			}
			if (this.showBreaksInFrames != null)
			{
				this.showBreaksInFrames.Write(sw, "showBreaksInFrames");
			}
			if (this.subFontBySize != null)
			{
				this.subFontBySize.Write(sw, "subFontBySize");
			}
			if (this.suppressBottomSpacing != null)
			{
				this.suppressBottomSpacing.Write(sw, "suppressBottomSpacing");
			}
			if (this.suppressTopSpacing != null)
			{
				this.suppressTopSpacing.Write(sw, "suppressTopSpacing");
			}
			if (this.suppressSpacingAtTopOfPage != null)
			{
				this.suppressSpacingAtTopOfPage.Write(sw, "suppressSpacingAtTopOfPage");
			}
			if (this.suppressTopSpacingWP != null)
			{
				this.suppressTopSpacingWP.Write(sw, "suppressTopSpacingWP");
			}
			if (this.suppressSpBfAfterPgBrk != null)
			{
				this.suppressSpBfAfterPgBrk.Write(sw, "suppressSpBfAfterPgBrk");
			}
			if (this.swapBordersFacingPages != null)
			{
				this.swapBordersFacingPages.Write(sw, "swapBordersFacingPages");
			}
			if (this.convMailMergeEsc != null)
			{
				this.convMailMergeEsc.Write(sw, "convMailMergeEsc");
			}
			if (this.truncateFontHeightsLikeWP6 != null)
			{
				this.truncateFontHeightsLikeWP6.Write(sw, "truncateFontHeightsLikeWP6");
			}
			if (this.mwSmallCaps != null)
			{
				this.mwSmallCaps.Write(sw, "mwSmallCaps");
			}
			if (this.usePrinterMetrics != null)
			{
				this.usePrinterMetrics.Write(sw, "usePrinterMetrics");
			}
			if (this.doNotSuppressParagraphBorders != null)
			{
				this.doNotSuppressParagraphBorders.Write(sw, "doNotSuppressParagraphBorders");
			}
			if (this.wrapTrailSpaces != null)
			{
				this.wrapTrailSpaces.Write(sw, "wrapTrailSpaces");
			}
			if (this.footnoteLayoutLikeWW8 != null)
			{
				this.footnoteLayoutLikeWW8.Write(sw, "footnoteLayoutLikeWW8");
			}
			if (this.shapeLayoutLikeWW8 != null)
			{
				this.shapeLayoutLikeWW8.Write(sw, "shapeLayoutLikeWW8");
			}
			if (this.alignTablesRowByRow != null)
			{
				this.alignTablesRowByRow.Write(sw, "alignTablesRowByRow");
			}
			if (this.forgetLastTabAlignment != null)
			{
				this.forgetLastTabAlignment.Write(sw, "forgetLastTabAlignment");
			}
			if (this.adjustLineHeightInTable != null)
			{
				this.adjustLineHeightInTable.Write(sw, "adjustLineHeightInTable");
			}
			if (this.autoSpaceLikeWord95 != null)
			{
				this.autoSpaceLikeWord95.Write(sw, "autoSpaceLikeWord95");
			}
			if (this.noSpaceRaiseLower != null)
			{
				this.noSpaceRaiseLower.Write(sw, "noSpaceRaiseLower");
			}
			if (this.doNotUseHTMLParagraphAutoSpacing != null)
			{
				this.doNotUseHTMLParagraphAutoSpacing.Write(sw, "doNotUseHTMLParagraphAutoSpacing");
			}
			if (this.layoutRawTableWidth != null)
			{
				this.layoutRawTableWidth.Write(sw, "layoutRawTableWidth");
			}
			if (this.layoutTableRowsApart != null)
			{
				this.layoutTableRowsApart.Write(sw, "layoutTableRowsApart");
			}
			if (this.useWord97LineBreakRules != null)
			{
				this.useWord97LineBreakRules.Write(sw, "useWord97LineBreakRules");
			}
			if (this.doNotBreakWrappedTables != null)
			{
				this.doNotBreakWrappedTables.Write(sw, "doNotBreakWrappedTables");
			}
			if (this.doNotSnapToGridInCell != null)
			{
				this.doNotSnapToGridInCell.Write(sw, "doNotSnapToGridInCell");
			}
			if (this.selectFldWithFirstOrLastChar != null)
			{
				this.selectFldWithFirstOrLastChar.Write(sw, "selectFldWithFirstOrLastChar");
			}
			if (this.applyBreakingRules != null)
			{
				this.applyBreakingRules.Write(sw, "applyBreakingRules");
			}
			if (this.doNotWrapTextWithPunct != null)
			{
				this.doNotWrapTextWithPunct.Write(sw, "doNotWrapTextWithPunct");
			}
			if (this.doNotUseEastAsianBreakRules != null)
			{
				this.doNotUseEastAsianBreakRules.Write(sw, "doNotUseEastAsianBreakRules");
			}
			if (this.useWord2002TableStyleRules != null)
			{
				this.useWord2002TableStyleRules.Write(sw, "useWord2002TableStyleRules");
			}
			if (this.growAutofit != null)
			{
				this.growAutofit.Write(sw, "growAutofit");
			}
			if (this.useFELayout != null)
			{
				this.useFELayout.Write(sw, "useFELayout");
			}
			if (this.useNormalStyleForList != null)
			{
				this.useNormalStyleForList.Write(sw, "useNormalStyleForList");
			}
			if (this.doNotUseIndentAsNumberingTabStop != null)
			{
				this.doNotUseIndentAsNumberingTabStop.Write(sw, "doNotUseIndentAsNumberingTabStop");
			}
			if (this.useAltKinsokuLineBreakRules != null)
			{
				this.useAltKinsokuLineBreakRules.Write(sw, "useAltKinsokuLineBreakRules");
			}
			if (this.allowSpaceOfSameStyleInTable != null)
			{
				this.allowSpaceOfSameStyleInTable.Write(sw, "allowSpaceOfSameStyleInTable");
			}
			if (this.doNotSuppressIndentation != null)
			{
				this.doNotSuppressIndentation.Write(sw, "doNotSuppressIndentation");
			}
			if (this.doNotAutofitConstrainedTables != null)
			{
				this.doNotAutofitConstrainedTables.Write(sw, "doNotAutofitConstrainedTables");
			}
			if (this.autofitToFirstFixedWidthCell != null)
			{
				this.autofitToFirstFixedWidthCell.Write(sw, "autofitToFirstFixedWidthCell");
			}
			if (this.underlineTabInNumList != null)
			{
				this.underlineTabInNumList.Write(sw, "underlineTabInNumList");
			}
			if (this.displayHangulFixedWidth != null)
			{
				this.displayHangulFixedWidth.Write(sw, "displayHangulFixedWidth");
			}
			if (this.splitPgBreakAndParaMark != null)
			{
				this.splitPgBreakAndParaMark.Write(sw, "splitPgBreakAndParaMark");
			}
			if (this.doNotVertAlignCellWithSp != null)
			{
				this.doNotVertAlignCellWithSp.Write(sw, "doNotVertAlignCellWithSp");
			}
			if (this.doNotBreakConstrainedForcedTable != null)
			{
				this.doNotBreakConstrainedForcedTable.Write(sw, "doNotBreakConstrainedForcedTable");
			}
			if (this.doNotVertAlignInTxbx != null)
			{
				this.doNotVertAlignInTxbx.Write(sw, "doNotVertAlignInTxbx");
			}
			if (this.useAnsiKerningPairs != null)
			{
				this.useAnsiKerningPairs.Write(sw, "useAnsiKerningPairs");
			}
			if (this.cachedColBalance != null)
			{
				this.cachedColBalance.Write(sw, "cachedColBalance");
			}
			sw.Write(string.Format("</w:{0}>", nodeName));
		}

		// Token: 0x06004328 RID: 17192 RVA: 0x000A0FFC File Offset: 0x0009F1FC
		public CT_Compat()
		{
			this.useFELayoutField = new CT_OnOff();
			this.adjustLineHeightInTableField = new CT_OnOff();
			this.doNotExpandShiftReturnField = new CT_OnOff();
			this.ulTrailSpaceField = new CT_OnOff();
			this.doNotLeaveBackslashAloneField = new CT_OnOff();
			this.balanceSingleByteDoubleByteWidthField = new CT_OnOff();
			this.spaceForULField = new CT_OnOff();
		}

		// Token: 0x17001985 RID: 6533
		// (get) Token: 0x06004329 RID: 17193 RVA: 0x000A105C File Offset: 0x0009F25C
		// (set) Token: 0x0600432A RID: 17194 RVA: 0x000A1064 File Offset: 0x0009F264
		[XmlElement(Order = 0)]
		public CT_OnOff useSingleBorderforContiguousCells
		{
			get
			{
				return this.useSingleBorderforContiguousCellsField;
			}
			set
			{
				this.useSingleBorderforContiguousCellsField = value;
			}
		}

		// Token: 0x17001986 RID: 6534
		// (get) Token: 0x0600432B RID: 17195 RVA: 0x000A106D File Offset: 0x0009F26D
		// (set) Token: 0x0600432C RID: 17196 RVA: 0x000A1075 File Offset: 0x0009F275
		[XmlElement(Order = 1)]
		public CT_OnOff wpJustification
		{
			get
			{
				return this.wpJustificationField;
			}
			set
			{
				this.wpJustificationField = value;
			}
		}

		// Token: 0x17001987 RID: 6535
		// (get) Token: 0x0600432D RID: 17197 RVA: 0x000A107E File Offset: 0x0009F27E
		// (set) Token: 0x0600432E RID: 17198 RVA: 0x000A1086 File Offset: 0x0009F286
		[XmlElement(Order = 2)]
		public CT_OnOff noTabHangInd
		{
			get
			{
				return this.noTabHangIndField;
			}
			set
			{
				this.noTabHangIndField = value;
			}
		}

		// Token: 0x17001988 RID: 6536
		// (get) Token: 0x0600432F RID: 17199 RVA: 0x000A108F File Offset: 0x0009F28F
		// (set) Token: 0x06004330 RID: 17200 RVA: 0x000A1097 File Offset: 0x0009F297
		[XmlElement(Order = 3)]
		public CT_OnOff noLeading
		{
			get
			{
				return this.noLeadingField;
			}
			set
			{
				this.noLeadingField = value;
			}
		}

		// Token: 0x17001989 RID: 6537
		// (get) Token: 0x06004331 RID: 17201 RVA: 0x000A10A0 File Offset: 0x0009F2A0
		// (set) Token: 0x06004332 RID: 17202 RVA: 0x000A10A8 File Offset: 0x0009F2A8
		[XmlElement(Order = 4)]
		public CT_OnOff spaceForUL
		{
			get
			{
				return this.spaceForULField;
			}
			set
			{
				this.spaceForULField = value;
			}
		}

		// Token: 0x1700198A RID: 6538
		// (get) Token: 0x06004333 RID: 17203 RVA: 0x000A10B1 File Offset: 0x0009F2B1
		// (set) Token: 0x06004334 RID: 17204 RVA: 0x000A10B9 File Offset: 0x0009F2B9
		[XmlElement(Order = 5)]
		public CT_OnOff noColumnBalance
		{
			get
			{
				return this.noColumnBalanceField;
			}
			set
			{
				this.noColumnBalanceField = value;
			}
		}

		// Token: 0x1700198B RID: 6539
		// (get) Token: 0x06004335 RID: 17205 RVA: 0x000A10C2 File Offset: 0x0009F2C2
		// (set) Token: 0x06004336 RID: 17206 RVA: 0x000A10CA File Offset: 0x0009F2CA
		[XmlElement(Order = 6)]
		public CT_OnOff balanceSingleByteDoubleByteWidth
		{
			get
			{
				return this.balanceSingleByteDoubleByteWidthField;
			}
			set
			{
				this.balanceSingleByteDoubleByteWidthField = value;
			}
		}

		// Token: 0x1700198C RID: 6540
		// (get) Token: 0x06004337 RID: 17207 RVA: 0x000A10D3 File Offset: 0x0009F2D3
		// (set) Token: 0x06004338 RID: 17208 RVA: 0x000A10DB File Offset: 0x0009F2DB
		[XmlElement(Order = 7)]
		public CT_OnOff noExtraLineSpacing
		{
			get
			{
				return this.noExtraLineSpacingField;
			}
			set
			{
				this.noExtraLineSpacingField = value;
			}
		}

		// Token: 0x1700198D RID: 6541
		// (get) Token: 0x06004339 RID: 17209 RVA: 0x000A10E4 File Offset: 0x0009F2E4
		// (set) Token: 0x0600433A RID: 17210 RVA: 0x000A10EC File Offset: 0x0009F2EC
		[XmlElement(Order = 8)]
		public CT_OnOff doNotLeaveBackslashAlone
		{
			get
			{
				return this.doNotLeaveBackslashAloneField;
			}
			set
			{
				this.doNotLeaveBackslashAloneField = value;
			}
		}

		// Token: 0x1700198E RID: 6542
		// (get) Token: 0x0600433B RID: 17211 RVA: 0x000A10F5 File Offset: 0x0009F2F5
		// (set) Token: 0x0600433C RID: 17212 RVA: 0x000A10FD File Offset: 0x0009F2FD
		[XmlElement(Order = 9)]
		public CT_OnOff ulTrailSpace
		{
			get
			{
				return this.ulTrailSpaceField;
			}
			set
			{
				this.ulTrailSpaceField = value;
			}
		}

		// Token: 0x1700198F RID: 6543
		// (get) Token: 0x0600433D RID: 17213 RVA: 0x000A1106 File Offset: 0x0009F306
		// (set) Token: 0x0600433E RID: 17214 RVA: 0x000A110E File Offset: 0x0009F30E
		[XmlElement(Order = 10)]
		public CT_OnOff doNotExpandShiftReturn
		{
			get
			{
				return this.doNotExpandShiftReturnField;
			}
			set
			{
				this.doNotExpandShiftReturnField = value;
			}
		}

		// Token: 0x17001990 RID: 6544
		// (get) Token: 0x0600433F RID: 17215 RVA: 0x000A1117 File Offset: 0x0009F317
		// (set) Token: 0x06004340 RID: 17216 RVA: 0x000A111F File Offset: 0x0009F31F
		[XmlElement(Order = 11)]
		public CT_OnOff spacingInWholePoints
		{
			get
			{
				return this.spacingInWholePointsField;
			}
			set
			{
				this.spacingInWholePointsField = value;
			}
		}

		// Token: 0x17001991 RID: 6545
		// (get) Token: 0x06004341 RID: 17217 RVA: 0x000A1128 File Offset: 0x0009F328
		// (set) Token: 0x06004342 RID: 17218 RVA: 0x000A1130 File Offset: 0x0009F330
		[XmlElement(Order = 12)]
		public CT_OnOff lineWrapLikeWord6
		{
			get
			{
				return this.lineWrapLikeWord6Field;
			}
			set
			{
				this.lineWrapLikeWord6Field = value;
			}
		}

		// Token: 0x17001992 RID: 6546
		// (get) Token: 0x06004343 RID: 17219 RVA: 0x000A1139 File Offset: 0x0009F339
		// (set) Token: 0x06004344 RID: 17220 RVA: 0x000A1141 File Offset: 0x0009F341
		[XmlElement(Order = 13)]
		public CT_OnOff printBodyTextBeforeHeader
		{
			get
			{
				return this.printBodyTextBeforeHeaderField;
			}
			set
			{
				this.printBodyTextBeforeHeaderField = value;
			}
		}

		// Token: 0x17001993 RID: 6547
		// (get) Token: 0x06004345 RID: 17221 RVA: 0x000A114A File Offset: 0x0009F34A
		// (set) Token: 0x06004346 RID: 17222 RVA: 0x000A1152 File Offset: 0x0009F352
		[XmlElement(Order = 14)]
		public CT_OnOff printColBlack
		{
			get
			{
				return this.printColBlackField;
			}
			set
			{
				this.printColBlackField = value;
			}
		}

		// Token: 0x17001994 RID: 6548
		// (get) Token: 0x06004347 RID: 17223 RVA: 0x000A115B File Offset: 0x0009F35B
		// (set) Token: 0x06004348 RID: 17224 RVA: 0x000A1163 File Offset: 0x0009F363
		[XmlElement(Order = 15)]
		public CT_OnOff wpSpaceWidth
		{
			get
			{
				return this.wpSpaceWidthField;
			}
			set
			{
				this.wpSpaceWidthField = value;
			}
		}

		// Token: 0x17001995 RID: 6549
		// (get) Token: 0x06004349 RID: 17225 RVA: 0x000A116C File Offset: 0x0009F36C
		// (set) Token: 0x0600434A RID: 17226 RVA: 0x000A1174 File Offset: 0x0009F374
		[XmlElement(Order = 16)]
		public CT_OnOff showBreaksInFrames
		{
			get
			{
				return this.showBreaksInFramesField;
			}
			set
			{
				this.showBreaksInFramesField = value;
			}
		}

		// Token: 0x17001996 RID: 6550
		// (get) Token: 0x0600434B RID: 17227 RVA: 0x000A117D File Offset: 0x0009F37D
		// (set) Token: 0x0600434C RID: 17228 RVA: 0x000A1185 File Offset: 0x0009F385
		[XmlElement(Order = 17)]
		public CT_OnOff subFontBySize
		{
			get
			{
				return this.subFontBySizeField;
			}
			set
			{
				this.subFontBySizeField = value;
			}
		}

		// Token: 0x17001997 RID: 6551
		// (get) Token: 0x0600434D RID: 17229 RVA: 0x000A118E File Offset: 0x0009F38E
		// (set) Token: 0x0600434E RID: 17230 RVA: 0x000A1196 File Offset: 0x0009F396
		[XmlElement(Order = 18)]
		public CT_OnOff suppressBottomSpacing
		{
			get
			{
				return this.suppressBottomSpacingField;
			}
			set
			{
				this.suppressBottomSpacingField = value;
			}
		}

		// Token: 0x17001998 RID: 6552
		// (get) Token: 0x0600434F RID: 17231 RVA: 0x000A119F File Offset: 0x0009F39F
		// (set) Token: 0x06004350 RID: 17232 RVA: 0x000A11A7 File Offset: 0x0009F3A7
		[XmlElement(Order = 19)]
		public CT_OnOff suppressTopSpacing
		{
			get
			{
				return this.suppressTopSpacingField;
			}
			set
			{
				this.suppressTopSpacingField = value;
			}
		}

		// Token: 0x17001999 RID: 6553
		// (get) Token: 0x06004351 RID: 17233 RVA: 0x000A11B0 File Offset: 0x0009F3B0
		// (set) Token: 0x06004352 RID: 17234 RVA: 0x000A11B8 File Offset: 0x0009F3B8
		[XmlElement(Order = 20)]
		public CT_OnOff suppressSpacingAtTopOfPage
		{
			get
			{
				return this.suppressSpacingAtTopOfPageField;
			}
			set
			{
				this.suppressSpacingAtTopOfPageField = value;
			}
		}

		// Token: 0x1700199A RID: 6554
		// (get) Token: 0x06004353 RID: 17235 RVA: 0x000A11C1 File Offset: 0x0009F3C1
		// (set) Token: 0x06004354 RID: 17236 RVA: 0x000A11C9 File Offset: 0x0009F3C9
		[XmlElement(Order = 21)]
		public CT_OnOff suppressTopSpacingWP
		{
			get
			{
				return this.suppressTopSpacingWPField;
			}
			set
			{
				this.suppressTopSpacingWPField = value;
			}
		}

		// Token: 0x1700199B RID: 6555
		// (get) Token: 0x06004355 RID: 17237 RVA: 0x000A11D2 File Offset: 0x0009F3D2
		// (set) Token: 0x06004356 RID: 17238 RVA: 0x000A11DA File Offset: 0x0009F3DA
		[XmlElement(Order = 22)]
		public CT_OnOff suppressSpBfAfterPgBrk
		{
			get
			{
				return this.suppressSpBfAfterPgBrkField;
			}
			set
			{
				this.suppressSpBfAfterPgBrkField = value;
			}
		}

		// Token: 0x1700199C RID: 6556
		// (get) Token: 0x06004357 RID: 17239 RVA: 0x000A11E3 File Offset: 0x0009F3E3
		// (set) Token: 0x06004358 RID: 17240 RVA: 0x000A11EB File Offset: 0x0009F3EB
		[XmlElement(Order = 23)]
		public CT_OnOff swapBordersFacingPages
		{
			get
			{
				return this.swapBordersFacingPagesField;
			}
			set
			{
				this.swapBordersFacingPagesField = value;
			}
		}

		// Token: 0x1700199D RID: 6557
		// (get) Token: 0x06004359 RID: 17241 RVA: 0x000A11F4 File Offset: 0x0009F3F4
		// (set) Token: 0x0600435A RID: 17242 RVA: 0x000A11FC File Offset: 0x0009F3FC
		[XmlElement(Order = 24)]
		public CT_OnOff convMailMergeEsc
		{
			get
			{
				return this.convMailMergeEscField;
			}
			set
			{
				this.convMailMergeEscField = value;
			}
		}

		// Token: 0x1700199E RID: 6558
		// (get) Token: 0x0600435B RID: 17243 RVA: 0x000A1205 File Offset: 0x0009F405
		// (set) Token: 0x0600435C RID: 17244 RVA: 0x000A120D File Offset: 0x0009F40D
		[XmlElement(Order = 25)]
		public CT_OnOff truncateFontHeightsLikeWP6
		{
			get
			{
				return this.truncateFontHeightsLikeWP6Field;
			}
			set
			{
				this.truncateFontHeightsLikeWP6Field = value;
			}
		}

		// Token: 0x1700199F RID: 6559
		// (get) Token: 0x0600435D RID: 17245 RVA: 0x000A1216 File Offset: 0x0009F416
		// (set) Token: 0x0600435E RID: 17246 RVA: 0x000A121E File Offset: 0x0009F41E
		[XmlElement(Order = 26)]
		public CT_OnOff mwSmallCaps
		{
			get
			{
				return this.mwSmallCapsField;
			}
			set
			{
				this.mwSmallCapsField = value;
			}
		}

		// Token: 0x170019A0 RID: 6560
		// (get) Token: 0x0600435F RID: 17247 RVA: 0x000A1227 File Offset: 0x0009F427
		// (set) Token: 0x06004360 RID: 17248 RVA: 0x000A122F File Offset: 0x0009F42F
		[XmlElement(Order = 27)]
		public CT_OnOff usePrinterMetrics
		{
			get
			{
				return this.usePrinterMetricsField;
			}
			set
			{
				this.usePrinterMetricsField = value;
			}
		}

		// Token: 0x170019A1 RID: 6561
		// (get) Token: 0x06004361 RID: 17249 RVA: 0x000A1238 File Offset: 0x0009F438
		// (set) Token: 0x06004362 RID: 17250 RVA: 0x000A1240 File Offset: 0x0009F440
		[XmlElement(Order = 28)]
		public CT_OnOff doNotSuppressParagraphBorders
		{
			get
			{
				return this.doNotSuppressParagraphBordersField;
			}
			set
			{
				this.doNotSuppressParagraphBordersField = value;
			}
		}

		// Token: 0x170019A2 RID: 6562
		// (get) Token: 0x06004363 RID: 17251 RVA: 0x000A1249 File Offset: 0x0009F449
		// (set) Token: 0x06004364 RID: 17252 RVA: 0x000A1251 File Offset: 0x0009F451
		[XmlElement(Order = 29)]
		public CT_OnOff wrapTrailSpaces
		{
			get
			{
				return this.wrapTrailSpacesField;
			}
			set
			{
				this.wrapTrailSpacesField = value;
			}
		}

		// Token: 0x170019A3 RID: 6563
		// (get) Token: 0x06004365 RID: 17253 RVA: 0x000A125A File Offset: 0x0009F45A
		// (set) Token: 0x06004366 RID: 17254 RVA: 0x000A1262 File Offset: 0x0009F462
		[XmlElement(Order = 30)]
		public CT_OnOff footnoteLayoutLikeWW8
		{
			get
			{
				return this.footnoteLayoutLikeWW8Field;
			}
			set
			{
				this.footnoteLayoutLikeWW8Field = value;
			}
		}

		// Token: 0x170019A4 RID: 6564
		// (get) Token: 0x06004367 RID: 17255 RVA: 0x000A126B File Offset: 0x0009F46B
		// (set) Token: 0x06004368 RID: 17256 RVA: 0x000A1273 File Offset: 0x0009F473
		[XmlElement(Order = 31)]
		public CT_OnOff shapeLayoutLikeWW8
		{
			get
			{
				return this.shapeLayoutLikeWW8Field;
			}
			set
			{
				this.shapeLayoutLikeWW8Field = value;
			}
		}

		// Token: 0x170019A5 RID: 6565
		// (get) Token: 0x06004369 RID: 17257 RVA: 0x000A127C File Offset: 0x0009F47C
		// (set) Token: 0x0600436A RID: 17258 RVA: 0x000A1284 File Offset: 0x0009F484
		[XmlElement(Order = 32)]
		public CT_OnOff alignTablesRowByRow
		{
			get
			{
				return this.alignTablesRowByRowField;
			}
			set
			{
				this.alignTablesRowByRowField = value;
			}
		}

		// Token: 0x170019A6 RID: 6566
		// (get) Token: 0x0600436B RID: 17259 RVA: 0x000A128D File Offset: 0x0009F48D
		// (set) Token: 0x0600436C RID: 17260 RVA: 0x000A1295 File Offset: 0x0009F495
		[XmlElement(Order = 33)]
		public CT_OnOff forgetLastTabAlignment
		{
			get
			{
				return this.forgetLastTabAlignmentField;
			}
			set
			{
				this.forgetLastTabAlignmentField = value;
			}
		}

		// Token: 0x170019A7 RID: 6567
		// (get) Token: 0x0600436D RID: 17261 RVA: 0x000A129E File Offset: 0x0009F49E
		// (set) Token: 0x0600436E RID: 17262 RVA: 0x000A12A6 File Offset: 0x0009F4A6
		[XmlElement(Order = 34)]
		public CT_OnOff adjustLineHeightInTable
		{
			get
			{
				return this.adjustLineHeightInTableField;
			}
			set
			{
				this.adjustLineHeightInTableField = value;
			}
		}

		// Token: 0x170019A8 RID: 6568
		// (get) Token: 0x0600436F RID: 17263 RVA: 0x000A12AF File Offset: 0x0009F4AF
		// (set) Token: 0x06004370 RID: 17264 RVA: 0x000A12B7 File Offset: 0x0009F4B7
		[XmlElement(Order = 35)]
		public CT_OnOff autoSpaceLikeWord95
		{
			get
			{
				return this.autoSpaceLikeWord95Field;
			}
			set
			{
				this.autoSpaceLikeWord95Field = value;
			}
		}

		// Token: 0x170019A9 RID: 6569
		// (get) Token: 0x06004371 RID: 17265 RVA: 0x000A12C0 File Offset: 0x0009F4C0
		// (set) Token: 0x06004372 RID: 17266 RVA: 0x000A12C8 File Offset: 0x0009F4C8
		[XmlElement(Order = 36)]
		public CT_OnOff noSpaceRaiseLower
		{
			get
			{
				return this.noSpaceRaiseLowerField;
			}
			set
			{
				this.noSpaceRaiseLowerField = value;
			}
		}

		// Token: 0x170019AA RID: 6570
		// (get) Token: 0x06004373 RID: 17267 RVA: 0x000A12D1 File Offset: 0x0009F4D1
		// (set) Token: 0x06004374 RID: 17268 RVA: 0x000A12D9 File Offset: 0x0009F4D9
		[XmlElement(Order = 37)]
		public CT_OnOff doNotUseHTMLParagraphAutoSpacing
		{
			get
			{
				return this.doNotUseHTMLParagraphAutoSpacingField;
			}
			set
			{
				this.doNotUseHTMLParagraphAutoSpacingField = value;
			}
		}

		// Token: 0x170019AB RID: 6571
		// (get) Token: 0x06004375 RID: 17269 RVA: 0x000A12E2 File Offset: 0x0009F4E2
		// (set) Token: 0x06004376 RID: 17270 RVA: 0x000A12EA File Offset: 0x0009F4EA
		[XmlElement(Order = 38)]
		public CT_OnOff layoutRawTableWidth
		{
			get
			{
				return this.layoutRawTableWidthField;
			}
			set
			{
				this.layoutRawTableWidthField = value;
			}
		}

		// Token: 0x170019AC RID: 6572
		// (get) Token: 0x06004377 RID: 17271 RVA: 0x000A12F3 File Offset: 0x0009F4F3
		// (set) Token: 0x06004378 RID: 17272 RVA: 0x000A12FB File Offset: 0x0009F4FB
		[XmlElement(Order = 39)]
		public CT_OnOff layoutTableRowsApart
		{
			get
			{
				return this.layoutTableRowsApartField;
			}
			set
			{
				this.layoutTableRowsApartField = value;
			}
		}

		// Token: 0x170019AD RID: 6573
		// (get) Token: 0x06004379 RID: 17273 RVA: 0x000A1304 File Offset: 0x0009F504
		// (set) Token: 0x0600437A RID: 17274 RVA: 0x000A130C File Offset: 0x0009F50C
		[XmlElement(Order = 40)]
		public CT_OnOff useWord97LineBreakRules
		{
			get
			{
				return this.useWord97LineBreakRulesField;
			}
			set
			{
				this.useWord97LineBreakRulesField = value;
			}
		}

		// Token: 0x170019AE RID: 6574
		// (get) Token: 0x0600437B RID: 17275 RVA: 0x000A1315 File Offset: 0x0009F515
		// (set) Token: 0x0600437C RID: 17276 RVA: 0x000A131D File Offset: 0x0009F51D
		[XmlElement(Order = 41)]
		public CT_OnOff doNotBreakWrappedTables
		{
			get
			{
				return this.doNotBreakWrappedTablesField;
			}
			set
			{
				this.doNotBreakWrappedTablesField = value;
			}
		}

		// Token: 0x170019AF RID: 6575
		// (get) Token: 0x0600437D RID: 17277 RVA: 0x000A1326 File Offset: 0x0009F526
		// (set) Token: 0x0600437E RID: 17278 RVA: 0x000A132E File Offset: 0x0009F52E
		[XmlElement(Order = 42)]
		public CT_OnOff doNotSnapToGridInCell
		{
			get
			{
				return this.doNotSnapToGridInCellField;
			}
			set
			{
				this.doNotSnapToGridInCellField = value;
			}
		}

		// Token: 0x170019B0 RID: 6576
		// (get) Token: 0x0600437F RID: 17279 RVA: 0x000A1337 File Offset: 0x0009F537
		// (set) Token: 0x06004380 RID: 17280 RVA: 0x000A133F File Offset: 0x0009F53F
		[XmlElement(Order = 43)]
		public CT_OnOff selectFldWithFirstOrLastChar
		{
			get
			{
				return this.selectFldWithFirstOrLastCharField;
			}
			set
			{
				this.selectFldWithFirstOrLastCharField = value;
			}
		}

		// Token: 0x170019B1 RID: 6577
		// (get) Token: 0x06004381 RID: 17281 RVA: 0x000A1348 File Offset: 0x0009F548
		// (set) Token: 0x06004382 RID: 17282 RVA: 0x000A1350 File Offset: 0x0009F550
		[XmlElement(Order = 44)]
		public CT_OnOff applyBreakingRules
		{
			get
			{
				return this.applyBreakingRulesField;
			}
			set
			{
				this.applyBreakingRulesField = value;
			}
		}

		// Token: 0x170019B2 RID: 6578
		// (get) Token: 0x06004383 RID: 17283 RVA: 0x000A1359 File Offset: 0x0009F559
		// (set) Token: 0x06004384 RID: 17284 RVA: 0x000A1361 File Offset: 0x0009F561
		[XmlElement(Order = 45)]
		public CT_OnOff doNotWrapTextWithPunct
		{
			get
			{
				return this.doNotWrapTextWithPunctField;
			}
			set
			{
				this.doNotWrapTextWithPunctField = value;
			}
		}

		// Token: 0x170019B3 RID: 6579
		// (get) Token: 0x06004385 RID: 17285 RVA: 0x000A136A File Offset: 0x0009F56A
		// (set) Token: 0x06004386 RID: 17286 RVA: 0x000A1372 File Offset: 0x0009F572
		[XmlElement(Order = 46)]
		public CT_OnOff doNotUseEastAsianBreakRules
		{
			get
			{
				return this.doNotUseEastAsianBreakRulesField;
			}
			set
			{
				this.doNotUseEastAsianBreakRulesField = value;
			}
		}

		// Token: 0x170019B4 RID: 6580
		// (get) Token: 0x06004387 RID: 17287 RVA: 0x000A137B File Offset: 0x0009F57B
		// (set) Token: 0x06004388 RID: 17288 RVA: 0x000A1383 File Offset: 0x0009F583
		[XmlElement(Order = 47)]
		public CT_OnOff useWord2002TableStyleRules
		{
			get
			{
				return this.useWord2002TableStyleRulesField;
			}
			set
			{
				this.useWord2002TableStyleRulesField = value;
			}
		}

		// Token: 0x170019B5 RID: 6581
		// (get) Token: 0x06004389 RID: 17289 RVA: 0x000A138C File Offset: 0x0009F58C
		// (set) Token: 0x0600438A RID: 17290 RVA: 0x000A1394 File Offset: 0x0009F594
		[XmlElement(Order = 48)]
		public CT_OnOff growAutofit
		{
			get
			{
				return this.growAutofitField;
			}
			set
			{
				this.growAutofitField = value;
			}
		}

		// Token: 0x170019B6 RID: 6582
		// (get) Token: 0x0600438B RID: 17291 RVA: 0x000A139D File Offset: 0x0009F59D
		// (set) Token: 0x0600438C RID: 17292 RVA: 0x000A13A5 File Offset: 0x0009F5A5
		[XmlElement(Order = 49)]
		public CT_OnOff useFELayout
		{
			get
			{
				return this.useFELayoutField;
			}
			set
			{
				this.useFELayoutField = value;
			}
		}

		// Token: 0x170019B7 RID: 6583
		// (get) Token: 0x0600438D RID: 17293 RVA: 0x000A13AE File Offset: 0x0009F5AE
		// (set) Token: 0x0600438E RID: 17294 RVA: 0x000A13B6 File Offset: 0x0009F5B6
		[XmlElement(Order = 50)]
		public CT_OnOff useNormalStyleForList
		{
			get
			{
				return this.useNormalStyleForListField;
			}
			set
			{
				this.useNormalStyleForListField = value;
			}
		}

		// Token: 0x170019B8 RID: 6584
		// (get) Token: 0x0600438F RID: 17295 RVA: 0x000A13BF File Offset: 0x0009F5BF
		// (set) Token: 0x06004390 RID: 17296 RVA: 0x000A13C7 File Offset: 0x0009F5C7
		[XmlElement(Order = 51)]
		public CT_OnOff doNotUseIndentAsNumberingTabStop
		{
			get
			{
				return this.doNotUseIndentAsNumberingTabStopField;
			}
			set
			{
				this.doNotUseIndentAsNumberingTabStopField = value;
			}
		}

		// Token: 0x170019B9 RID: 6585
		// (get) Token: 0x06004391 RID: 17297 RVA: 0x000A13D0 File Offset: 0x0009F5D0
		// (set) Token: 0x06004392 RID: 17298 RVA: 0x000A13D8 File Offset: 0x0009F5D8
		[XmlElement(Order = 52)]
		public CT_OnOff useAltKinsokuLineBreakRules
		{
			get
			{
				return this.useAltKinsokuLineBreakRulesField;
			}
			set
			{
				this.useAltKinsokuLineBreakRulesField = value;
			}
		}

		// Token: 0x170019BA RID: 6586
		// (get) Token: 0x06004393 RID: 17299 RVA: 0x000A13E1 File Offset: 0x0009F5E1
		// (set) Token: 0x06004394 RID: 17300 RVA: 0x000A13E9 File Offset: 0x0009F5E9
		[XmlElement(Order = 53)]
		public CT_OnOff allowSpaceOfSameStyleInTable
		{
			get
			{
				return this.allowSpaceOfSameStyleInTableField;
			}
			set
			{
				this.allowSpaceOfSameStyleInTableField = value;
			}
		}

		// Token: 0x170019BB RID: 6587
		// (get) Token: 0x06004395 RID: 17301 RVA: 0x000A13F2 File Offset: 0x0009F5F2
		// (set) Token: 0x06004396 RID: 17302 RVA: 0x000A13FA File Offset: 0x0009F5FA
		[XmlElement(Order = 54)]
		public CT_OnOff doNotSuppressIndentation
		{
			get
			{
				return this.doNotSuppressIndentationField;
			}
			set
			{
				this.doNotSuppressIndentationField = value;
			}
		}

		// Token: 0x170019BC RID: 6588
		// (get) Token: 0x06004397 RID: 17303 RVA: 0x000A1403 File Offset: 0x0009F603
		// (set) Token: 0x06004398 RID: 17304 RVA: 0x000A140B File Offset: 0x0009F60B
		[XmlElement(Order = 55)]
		public CT_OnOff doNotAutofitConstrainedTables
		{
			get
			{
				return this.doNotAutofitConstrainedTablesField;
			}
			set
			{
				this.doNotAutofitConstrainedTablesField = value;
			}
		}

		// Token: 0x170019BD RID: 6589
		// (get) Token: 0x06004399 RID: 17305 RVA: 0x000A1414 File Offset: 0x0009F614
		// (set) Token: 0x0600439A RID: 17306 RVA: 0x000A141C File Offset: 0x0009F61C
		[XmlElement(Order = 56)]
		public CT_OnOff autofitToFirstFixedWidthCell
		{
			get
			{
				return this.autofitToFirstFixedWidthCellField;
			}
			set
			{
				this.autofitToFirstFixedWidthCellField = value;
			}
		}

		// Token: 0x170019BE RID: 6590
		// (get) Token: 0x0600439B RID: 17307 RVA: 0x000A1425 File Offset: 0x0009F625
		// (set) Token: 0x0600439C RID: 17308 RVA: 0x000A142D File Offset: 0x0009F62D
		[XmlElement(Order = 57)]
		public CT_OnOff underlineTabInNumList
		{
			get
			{
				return this.underlineTabInNumListField;
			}
			set
			{
				this.underlineTabInNumListField = value;
			}
		}

		// Token: 0x170019BF RID: 6591
		// (get) Token: 0x0600439D RID: 17309 RVA: 0x000A1436 File Offset: 0x0009F636
		// (set) Token: 0x0600439E RID: 17310 RVA: 0x000A143E File Offset: 0x0009F63E
		[XmlElement(Order = 58)]
		public CT_OnOff displayHangulFixedWidth
		{
			get
			{
				return this.displayHangulFixedWidthField;
			}
			set
			{
				this.displayHangulFixedWidthField = value;
			}
		}

		// Token: 0x170019C0 RID: 6592
		// (get) Token: 0x0600439F RID: 17311 RVA: 0x000A1447 File Offset: 0x0009F647
		// (set) Token: 0x060043A0 RID: 17312 RVA: 0x000A144F File Offset: 0x0009F64F
		[XmlElement(Order = 59)]
		public CT_OnOff splitPgBreakAndParaMark
		{
			get
			{
				return this.splitPgBreakAndParaMarkField;
			}
			set
			{
				this.splitPgBreakAndParaMarkField = value;
			}
		}

		// Token: 0x170019C1 RID: 6593
		// (get) Token: 0x060043A1 RID: 17313 RVA: 0x000A1458 File Offset: 0x0009F658
		// (set) Token: 0x060043A2 RID: 17314 RVA: 0x000A1460 File Offset: 0x0009F660
		[XmlElement(Order = 60)]
		public CT_OnOff doNotVertAlignCellWithSp
		{
			get
			{
				return this.doNotVertAlignCellWithSpField;
			}
			set
			{
				this.doNotVertAlignCellWithSpField = value;
			}
		}

		// Token: 0x170019C2 RID: 6594
		// (get) Token: 0x060043A3 RID: 17315 RVA: 0x000A1469 File Offset: 0x0009F669
		// (set) Token: 0x060043A4 RID: 17316 RVA: 0x000A1471 File Offset: 0x0009F671
		[XmlElement(Order = 61)]
		public CT_OnOff doNotBreakConstrainedForcedTable
		{
			get
			{
				return this.doNotBreakConstrainedForcedTableField;
			}
			set
			{
				this.doNotBreakConstrainedForcedTableField = value;
			}
		}

		// Token: 0x170019C3 RID: 6595
		// (get) Token: 0x060043A5 RID: 17317 RVA: 0x000A147A File Offset: 0x0009F67A
		// (set) Token: 0x060043A6 RID: 17318 RVA: 0x000A1482 File Offset: 0x0009F682
		[XmlElement(Order = 62)]
		public CT_OnOff doNotVertAlignInTxbx
		{
			get
			{
				return this.doNotVertAlignInTxbxField;
			}
			set
			{
				this.doNotVertAlignInTxbxField = value;
			}
		}

		// Token: 0x170019C4 RID: 6596
		// (get) Token: 0x060043A7 RID: 17319 RVA: 0x000A148B File Offset: 0x0009F68B
		// (set) Token: 0x060043A8 RID: 17320 RVA: 0x000A1493 File Offset: 0x0009F693
		[XmlElement(Order = 63)]
		public CT_OnOff useAnsiKerningPairs
		{
			get
			{
				return this.useAnsiKerningPairsField;
			}
			set
			{
				this.useAnsiKerningPairsField = value;
			}
		}

		// Token: 0x170019C5 RID: 6597
		// (get) Token: 0x060043A9 RID: 17321 RVA: 0x000A149C File Offset: 0x0009F69C
		// (set) Token: 0x060043AA RID: 17322 RVA: 0x000A14A4 File Offset: 0x0009F6A4
		[XmlElement(Order = 64)]
		public CT_OnOff cachedColBalance
		{
			get
			{
				return this.cachedColBalanceField;
			}
			set
			{
				this.cachedColBalanceField = value;
			}
		}

		// Token: 0x04002A94 RID: 10900
		private CT_OnOff useSingleBorderforContiguousCellsField;

		// Token: 0x04002A95 RID: 10901
		private CT_OnOff wpJustificationField;

		// Token: 0x04002A96 RID: 10902
		private CT_OnOff noTabHangIndField;

		// Token: 0x04002A97 RID: 10903
		private CT_OnOff noLeadingField;

		// Token: 0x04002A98 RID: 10904
		private CT_OnOff spaceForULField;

		// Token: 0x04002A99 RID: 10905
		private CT_OnOff noColumnBalanceField;

		// Token: 0x04002A9A RID: 10906
		private CT_OnOff balanceSingleByteDoubleByteWidthField;

		// Token: 0x04002A9B RID: 10907
		private CT_OnOff noExtraLineSpacingField;

		// Token: 0x04002A9C RID: 10908
		private CT_OnOff doNotLeaveBackslashAloneField;

		// Token: 0x04002A9D RID: 10909
		private CT_OnOff ulTrailSpaceField;

		// Token: 0x04002A9E RID: 10910
		private CT_OnOff doNotExpandShiftReturnField;

		// Token: 0x04002A9F RID: 10911
		private CT_OnOff spacingInWholePointsField;

		// Token: 0x04002AA0 RID: 10912
		private CT_OnOff lineWrapLikeWord6Field;

		// Token: 0x04002AA1 RID: 10913
		private CT_OnOff printBodyTextBeforeHeaderField;

		// Token: 0x04002AA2 RID: 10914
		private CT_OnOff printColBlackField;

		// Token: 0x04002AA3 RID: 10915
		private CT_OnOff wpSpaceWidthField;

		// Token: 0x04002AA4 RID: 10916
		private CT_OnOff showBreaksInFramesField;

		// Token: 0x04002AA5 RID: 10917
		private CT_OnOff subFontBySizeField;

		// Token: 0x04002AA6 RID: 10918
		private CT_OnOff suppressBottomSpacingField;

		// Token: 0x04002AA7 RID: 10919
		private CT_OnOff suppressTopSpacingField;

		// Token: 0x04002AA8 RID: 10920
		private CT_OnOff suppressSpacingAtTopOfPageField;

		// Token: 0x04002AA9 RID: 10921
		private CT_OnOff suppressTopSpacingWPField;

		// Token: 0x04002AAA RID: 10922
		private CT_OnOff suppressSpBfAfterPgBrkField;

		// Token: 0x04002AAB RID: 10923
		private CT_OnOff swapBordersFacingPagesField;

		// Token: 0x04002AAC RID: 10924
		private CT_OnOff convMailMergeEscField;

		// Token: 0x04002AAD RID: 10925
		private CT_OnOff truncateFontHeightsLikeWP6Field;

		// Token: 0x04002AAE RID: 10926
		private CT_OnOff mwSmallCapsField;

		// Token: 0x04002AAF RID: 10927
		private CT_OnOff usePrinterMetricsField;

		// Token: 0x04002AB0 RID: 10928
		private CT_OnOff doNotSuppressParagraphBordersField;

		// Token: 0x04002AB1 RID: 10929
		private CT_OnOff wrapTrailSpacesField;

		// Token: 0x04002AB2 RID: 10930
		private CT_OnOff footnoteLayoutLikeWW8Field;

		// Token: 0x04002AB3 RID: 10931
		private CT_OnOff shapeLayoutLikeWW8Field;

		// Token: 0x04002AB4 RID: 10932
		private CT_OnOff alignTablesRowByRowField;

		// Token: 0x04002AB5 RID: 10933
		private CT_OnOff forgetLastTabAlignmentField;

		// Token: 0x04002AB6 RID: 10934
		private CT_OnOff adjustLineHeightInTableField;

		// Token: 0x04002AB7 RID: 10935
		private CT_OnOff autoSpaceLikeWord95Field;

		// Token: 0x04002AB8 RID: 10936
		private CT_OnOff noSpaceRaiseLowerField;

		// Token: 0x04002AB9 RID: 10937
		private CT_OnOff doNotUseHTMLParagraphAutoSpacingField;

		// Token: 0x04002ABA RID: 10938
		private CT_OnOff layoutRawTableWidthField;

		// Token: 0x04002ABB RID: 10939
		private CT_OnOff layoutTableRowsApartField;

		// Token: 0x04002ABC RID: 10940
		private CT_OnOff useWord97LineBreakRulesField;

		// Token: 0x04002ABD RID: 10941
		private CT_OnOff doNotBreakWrappedTablesField;

		// Token: 0x04002ABE RID: 10942
		private CT_OnOff doNotSnapToGridInCellField;

		// Token: 0x04002ABF RID: 10943
		private CT_OnOff selectFldWithFirstOrLastCharField;

		// Token: 0x04002AC0 RID: 10944
		private CT_OnOff applyBreakingRulesField;

		// Token: 0x04002AC1 RID: 10945
		private CT_OnOff doNotWrapTextWithPunctField;

		// Token: 0x04002AC2 RID: 10946
		private CT_OnOff doNotUseEastAsianBreakRulesField;

		// Token: 0x04002AC3 RID: 10947
		private CT_OnOff useWord2002TableStyleRulesField;

		// Token: 0x04002AC4 RID: 10948
		private CT_OnOff growAutofitField;

		// Token: 0x04002AC5 RID: 10949
		private CT_OnOff useFELayoutField;

		// Token: 0x04002AC6 RID: 10950
		private CT_OnOff useNormalStyleForListField;

		// Token: 0x04002AC7 RID: 10951
		private CT_OnOff doNotUseIndentAsNumberingTabStopField;

		// Token: 0x04002AC8 RID: 10952
		private CT_OnOff useAltKinsokuLineBreakRulesField;

		// Token: 0x04002AC9 RID: 10953
		private CT_OnOff allowSpaceOfSameStyleInTableField;

		// Token: 0x04002ACA RID: 10954
		private CT_OnOff doNotSuppressIndentationField;

		// Token: 0x04002ACB RID: 10955
		private CT_OnOff doNotAutofitConstrainedTablesField;

		// Token: 0x04002ACC RID: 10956
		private CT_OnOff autofitToFirstFixedWidthCellField;

		// Token: 0x04002ACD RID: 10957
		private CT_OnOff underlineTabInNumListField;

		// Token: 0x04002ACE RID: 10958
		private CT_OnOff displayHangulFixedWidthField;

		// Token: 0x04002ACF RID: 10959
		private CT_OnOff splitPgBreakAndParaMarkField;

		// Token: 0x04002AD0 RID: 10960
		private CT_OnOff doNotVertAlignCellWithSpField;

		// Token: 0x04002AD1 RID: 10961
		private CT_OnOff doNotBreakConstrainedForcedTableField;

		// Token: 0x04002AD2 RID: 10962
		private CT_OnOff doNotVertAlignInTxbxField;

		// Token: 0x04002AD3 RID: 10963
		private CT_OnOff useAnsiKerningPairsField;

		// Token: 0x04002AD4 RID: 10964
		private CT_OnOff cachedColBalanceField;
	}
}
