using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXmlFormats.Shared;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x02000622 RID: 1570
	[XmlRoot("settings", Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = false)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public class CT_Settings
	{
		// Token: 0x0600414E RID: 16718 RVA: 0x0009B8D8 File Offset: 0x00099AD8
		public static CT_Settings Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_Settings ct_Settings = new CT_Settings();
			ct_Settings.activeWritingStyle = new List<CT_WritingStyle>();
			ct_Settings.docVars = new List<CT_DocVar>();
			ct_Settings.attachedSchema = new List<CT_String>();
			ct_Settings.smartTagType = new List<CT_SmartTagType>();
			ct_Settings.schemaLibrary = new List<CT_Schema>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "writeProtection")
				{
					ct_Settings.writeProtection = CT_WriteProtection.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "view")
				{
					ct_Settings.view = CT_View.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "zoom")
				{
					ct_Settings.zoom = CT_Zoom.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "removePersonalInformation")
				{
					ct_Settings.removePersonalInformation = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "removeDateAndTime")
				{
					ct_Settings.removeDateAndTime = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "doNotDisplayPageBoundaries")
				{
					ct_Settings.doNotDisplayPageBoundaries = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "displayBackgroundShape")
				{
					ct_Settings.displayBackgroundShape = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "printPostScriptOverText")
				{
					ct_Settings.printPostScriptOverText = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "printFractionalCharacterWidth")
				{
					ct_Settings.printFractionalCharacterWidth = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "printFormsData")
				{
					ct_Settings.printFormsData = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "embedTrueTypeFonts")
				{
					ct_Settings.embedTrueTypeFonts = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "embedSystemFonts")
				{
					ct_Settings.embedSystemFonts = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "saveSubsetFonts")
				{
					ct_Settings.saveSubsetFonts = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "saveFormsData")
				{
					ct_Settings.saveFormsData = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "mirrorMargins")
				{
					ct_Settings.mirrorMargins = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "alignBordersAndEdges")
				{
					ct_Settings.alignBordersAndEdges = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "bordersDoNotSurroundHeader")
				{
					ct_Settings.bordersDoNotSurroundHeader = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "bordersDoNotSurroundFooter")
				{
					ct_Settings.bordersDoNotSurroundFooter = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "gutterAtTop")
				{
					ct_Settings.gutterAtTop = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "hideSpellingErrors")
				{
					ct_Settings.hideSpellingErrors = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "hideGrammaticalErrors")
				{
					ct_Settings.hideGrammaticalErrors = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "proofState")
				{
					ct_Settings.proofState = CT_Proof.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "formsDesign")
				{
					ct_Settings.formsDesign = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "attachedTemplate")
				{
					ct_Settings.attachedTemplate = CT_Rel.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "linkStyles")
				{
					ct_Settings.linkStyles = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "stylePaneFormatFilter")
				{
					ct_Settings.stylePaneFormatFilter = CT_ShortHexNumber.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "stylePaneSortMethod")
				{
					ct_Settings.stylePaneSortMethod = CT_ShortHexNumber.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "documentType")
				{
					ct_Settings.documentType = CT_DocType.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "mailMerge")
				{
					ct_Settings.mailMerge = CT_MailMerge.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "revisionView")
				{
					ct_Settings.revisionView = CT_TrackChangesView.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "trackRevisions")
				{
					ct_Settings.trackRevisions = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "doNotTrackMoves")
				{
					ct_Settings.doNotTrackMoves = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "doNotTrackFormatting")
				{
					ct_Settings.doNotTrackFormatting = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "documentProtection")
				{
					ct_Settings.documentProtection = CT_DocProtect.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "autoFormatOverride")
				{
					ct_Settings.autoFormatOverride = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "styleLockTheme")
				{
					ct_Settings.styleLockTheme = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "styleLockQFSet")
				{
					ct_Settings.styleLockQFSet = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "defaultTabStop")
				{
					ct_Settings.defaultTabStop = CT_TwipsMeasure.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "autoHyphenation")
				{
					ct_Settings.autoHyphenation = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "consecutiveHyphenLimit")
				{
					ct_Settings.consecutiveHyphenLimit = CT_DecimalNumber.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "hyphenationZone")
				{
					ct_Settings.hyphenationZone = CT_TwipsMeasure.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "doNotHyphenateCaps")
				{
					ct_Settings.doNotHyphenateCaps = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "showEnvelope")
				{
					ct_Settings.showEnvelope = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "summaryLength")
				{
					ct_Settings.summaryLength = CT_DecimalNumber.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "clickAndTypeStyle")
				{
					ct_Settings.clickAndTypeStyle = CT_String.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "defaultTableStyle")
				{
					ct_Settings.defaultTableStyle = CT_String.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "evenAndOddHeaders")
				{
					ct_Settings.evenAndOddHeaders = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "bookFoldRevPrinting")
				{
					ct_Settings.bookFoldRevPrinting = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "bookFoldPrinting")
				{
					ct_Settings.bookFoldPrinting = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "bookFoldPrintingSheets")
				{
					ct_Settings.bookFoldPrintingSheets = CT_DecimalNumber.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "drawingGridHorizontalSpacing")
				{
					ct_Settings.drawingGridHorizontalSpacing = CT_TwipsMeasure.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "drawingGridVerticalSpacing")
				{
					ct_Settings.drawingGridVerticalSpacing = CT_TwipsMeasure.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "displayHorizontalDrawingGridEvery")
				{
					ct_Settings.displayHorizontalDrawingGridEvery = CT_DecimalNumber.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "displayVerticalDrawingGridEvery")
				{
					ct_Settings.displayVerticalDrawingGridEvery = CT_DecimalNumber.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "doNotUseMarginsForDrawingGridOrigin")
				{
					ct_Settings.doNotUseMarginsForDrawingGridOrigin = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "drawingGridHorizontalOrigin")
				{
					ct_Settings.drawingGridHorizontalOrigin = CT_TwipsMeasure.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "drawingGridVerticalOrigin")
				{
					ct_Settings.drawingGridVerticalOrigin = CT_TwipsMeasure.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "doNotShadeFormData")
				{
					ct_Settings.doNotShadeFormData = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "noPunctuationKerning")
				{
					ct_Settings.noPunctuationKerning = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "characterSpacingControl")
				{
					ct_Settings.characterSpacingControl = CT_CharacterSpacing.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "printTwoOnOne")
				{
					ct_Settings.printTwoOnOne = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "strictFirstAndLastChars")
				{
					ct_Settings.strictFirstAndLastChars = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "noLineBreaksAfter")
				{
					ct_Settings.noLineBreaksAfter = CT_Kinsoku.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "noLineBreaksBefore")
				{
					ct_Settings.noLineBreaksBefore = CT_Kinsoku.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "savePreviewPicture")
				{
					ct_Settings.savePreviewPicture = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "doNotValidateAgainstSchema")
				{
					ct_Settings.doNotValidateAgainstSchema = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "saveInvalidXml")
				{
					ct_Settings.saveInvalidXml = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "ignoreMixedContent")
				{
					ct_Settings.ignoreMixedContent = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "alwaysShowPlaceholderText")
				{
					ct_Settings.alwaysShowPlaceholderText = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "doNotDemarcateInvalidXml")
				{
					ct_Settings.doNotDemarcateInvalidXml = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "saveXmlDataOnly")
				{
					ct_Settings.saveXmlDataOnly = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "useXSLTWhenSaving")
				{
					ct_Settings.useXSLTWhenSaving = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "saveThroughXslt")
				{
					ct_Settings.saveThroughXslt = CT_SaveThroughXslt.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "showXMLTags")
				{
					ct_Settings.showXMLTags = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "alwaysMergeEmptyNamespace")
				{
					ct_Settings.alwaysMergeEmptyNamespace = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "updateFields")
				{
					ct_Settings.updateFields = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "footnotePr")
				{
					ct_Settings.footnotePr = CT_FtnDocProps.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "endnotePr")
				{
					ct_Settings.endnotePr = CT_EdnDocProps.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "compat")
				{
					ct_Settings.compat = CT_Compat.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "rsids")
				{
					ct_Settings.rsids = CT_DocRsids.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "mathPr")
				{
					ct_Settings.mathPr = CT_MathPr.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "uiCompat97To2003")
				{
					ct_Settings.uiCompat97To2003 = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "themeFontLang")
				{
					ct_Settings.themeFontLang = CT_Language.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "clrSchemeMapping")
				{
					ct_Settings.clrSchemeMapping = CT_ColorSchemeMapping.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "doNotIncludeSubdocsInStats")
				{
					ct_Settings.doNotIncludeSubdocsInStats = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "doNotAutoCompressPictures")
				{
					ct_Settings.doNotAutoCompressPictures = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "forceUpgrade")
				{
					ct_Settings.forceUpgrade = new CT_Empty();
				}
				else if (xmlNode.LocalName == "captions")
				{
					ct_Settings.captions = CT_Captions.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "readModeInkLockDown")
				{
					ct_Settings.readModeInkLockDown = CT_ReadingModeInkLockDown.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "doNotEmbedSmartTags")
				{
					ct_Settings.doNotEmbedSmartTags = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "decimalSymbol")
				{
					ct_Settings.decimalSymbol = CT_String.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "listSeparator")
				{
					ct_Settings.listSeparator = CT_String.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "activeWritingStyle")
				{
					ct_Settings.activeWritingStyle.Add(CT_WritingStyle.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "docVars")
				{
					ct_Settings.docVars.Add(CT_DocVar.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "attachedSchema")
				{
					ct_Settings.attachedSchema.Add(CT_String.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "smartTagType")
				{
					ct_Settings.smartTagType.Add(CT_SmartTagType.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "schemaLibrary")
				{
					ct_Settings.schemaLibrary.Add(CT_Schema.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_Settings;
		}

		// Token: 0x0600414F RID: 16719 RVA: 0x0009C72C File Offset: 0x0009A92C
		internal void Write(StreamWriter sw)
		{
			sw.Write("<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>");
			sw.Write("<w:settings xmlns:o=\"urn:schemas-microsoft-com:office:office\" xmlns:r=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships\" xmlns:m=\"http://schemas.openxmlformats.org/officeDocument/2006/math\" ");
			sw.Write("xmlns:v=\"urn:schemas-microsoft-com:vml\" xmlns:w10=\"urn:schemas-microsoft-com:office:word\" xmlns:w=\"http://schemas.openxmlformats.org/wordprocessingml/2006/main\" xmlns:sl=\"http://schemas.openxmlformats.org/schemaLibrary/2006/main\">");
			if (this.writeProtection != null)
			{
				this.writeProtection.Write(sw, "writeProtection");
			}
			if (this.view != null)
			{
				this.view.Write(sw, "view");
			}
			if (this.zoom != null)
			{
				this.zoom.Write(sw, "zoom");
			}
			if (this.removePersonalInformation != null)
			{
				this.removePersonalInformation.Write(sw, "removePersonalInformation");
			}
			if (this.removeDateAndTime != null)
			{
				this.removeDateAndTime.Write(sw, "removeDateAndTime");
			}
			if (this.doNotDisplayPageBoundaries != null)
			{
				this.doNotDisplayPageBoundaries.Write(sw, "doNotDisplayPageBoundaries");
			}
			if (this.displayBackgroundShape != null)
			{
				this.displayBackgroundShape.Write(sw, "displayBackgroundShape");
			}
			if (this.printPostScriptOverText != null)
			{
				this.printPostScriptOverText.Write(sw, "printPostScriptOverText");
			}
			if (this.printFractionalCharacterWidth != null)
			{
				this.printFractionalCharacterWidth.Write(sw, "printFractionalCharacterWidth");
			}
			if (this.printFormsData != null)
			{
				this.printFormsData.Write(sw, "printFormsData");
			}
			if (this.embedTrueTypeFonts != null)
			{
				this.embedTrueTypeFonts.Write(sw, "embedTrueTypeFonts");
			}
			if (this.embedSystemFonts != null)
			{
				this.embedSystemFonts.Write(sw, "embedSystemFonts");
			}
			if (this.saveSubsetFonts != null)
			{
				this.saveSubsetFonts.Write(sw, "saveSubsetFonts");
			}
			if (this.saveFormsData != null)
			{
				this.saveFormsData.Write(sw, "saveFormsData");
			}
			if (this.mirrorMargins != null)
			{
				this.mirrorMargins.Write(sw, "mirrorMargins");
			}
			if (this.alignBordersAndEdges != null)
			{
				this.alignBordersAndEdges.Write(sw, "alignBordersAndEdges");
			}
			if (this.bordersDoNotSurroundHeader != null)
			{
				this.bordersDoNotSurroundHeader.Write(sw, "bordersDoNotSurroundHeader");
			}
			if (this.bordersDoNotSurroundFooter != null)
			{
				this.bordersDoNotSurroundFooter.Write(sw, "bordersDoNotSurroundFooter");
			}
			if (this.gutterAtTop != null)
			{
				this.gutterAtTop.Write(sw, "gutterAtTop");
			}
			if (this.hideSpellingErrors != null)
			{
				this.hideSpellingErrors.Write(sw, "hideSpellingErrors");
			}
			if (this.hideGrammaticalErrors != null)
			{
				this.hideGrammaticalErrors.Write(sw, "hideGrammaticalErrors");
			}
			if (this.proofState != null)
			{
				this.proofState.Write(sw, "proofState");
			}
			if (this.formsDesign != null)
			{
				this.formsDesign.Write(sw, "formsDesign");
			}
			if (this.attachedTemplate != null)
			{
				this.attachedTemplate.Write(sw, "attachedTemplate");
			}
			if (this.linkStyles != null)
			{
				this.linkStyles.Write(sw, "linkStyles");
			}
			if (this.stylePaneFormatFilter != null)
			{
				this.stylePaneFormatFilter.Write(sw, "stylePaneFormatFilter");
			}
			if (this.stylePaneSortMethod != null)
			{
				this.stylePaneSortMethod.Write(sw, "stylePaneSortMethod");
			}
			if (this.documentType != null)
			{
				this.documentType.Write(sw, "documentType");
			}
			if (this.mailMerge != null)
			{
				this.mailMerge.Write(sw, "mailMerge");
			}
			if (this.revisionView != null)
			{
				this.revisionView.Write(sw, "revisionView");
			}
			if (this.trackRevisions != null)
			{
				this.trackRevisions.Write(sw, "trackRevisions");
			}
			if (this.doNotTrackMoves != null)
			{
				this.doNotTrackMoves.Write(sw, "doNotTrackMoves");
			}
			if (this.doNotTrackFormatting != null)
			{
				this.doNotTrackFormatting.Write(sw, "doNotTrackFormatting");
			}
			if (this.documentProtection != null)
			{
				this.documentProtection.Write(sw, "documentProtection");
			}
			if (this.autoFormatOverride != null)
			{
				this.autoFormatOverride.Write(sw, "autoFormatOverride");
			}
			if (this.styleLockTheme != null)
			{
				this.styleLockTheme.Write(sw, "styleLockTheme");
			}
			if (this.styleLockQFSet != null)
			{
				this.styleLockQFSet.Write(sw, "styleLockQFSet");
			}
			if (this.defaultTabStop != null)
			{
				this.defaultTabStop.Write(sw, "defaultTabStop");
			}
			if (this.autoHyphenation != null)
			{
				this.autoHyphenation.Write(sw, "autoHyphenation");
			}
			if (this.consecutiveHyphenLimit != null)
			{
				this.consecutiveHyphenLimit.Write(sw, "consecutiveHyphenLimit");
			}
			if (this.hyphenationZone != null)
			{
				this.hyphenationZone.Write(sw, "hyphenationZone");
			}
			if (this.doNotHyphenateCaps != null)
			{
				this.doNotHyphenateCaps.Write(sw, "doNotHyphenateCaps");
			}
			if (this.showEnvelope != null)
			{
				this.showEnvelope.Write(sw, "showEnvelope");
			}
			if (this.summaryLength != null)
			{
				this.summaryLength.Write(sw, "summaryLength");
			}
			if (this.clickAndTypeStyle != null)
			{
				this.clickAndTypeStyle.Write(sw, "clickAndTypeStyle");
			}
			if (this.defaultTableStyle != null)
			{
				this.defaultTableStyle.Write(sw, "defaultTableStyle");
			}
			if (this.evenAndOddHeaders != null)
			{
				this.evenAndOddHeaders.Write(sw, "evenAndOddHeaders");
			}
			if (this.bookFoldRevPrinting != null)
			{
				this.bookFoldRevPrinting.Write(sw, "bookFoldRevPrinting");
			}
			if (this.bookFoldPrinting != null)
			{
				this.bookFoldPrinting.Write(sw, "bookFoldPrinting");
			}
			if (this.bookFoldPrintingSheets != null)
			{
				this.bookFoldPrintingSheets.Write(sw, "bookFoldPrintingSheets");
			}
			if (this.drawingGridHorizontalSpacing != null)
			{
				this.drawingGridHorizontalSpacing.Write(sw, "drawingGridHorizontalSpacing");
			}
			if (this.drawingGridVerticalSpacing != null)
			{
				this.drawingGridVerticalSpacing.Write(sw, "drawingGridVerticalSpacing");
			}
			if (this.displayHorizontalDrawingGridEvery != null)
			{
				this.displayHorizontalDrawingGridEvery.Write(sw, "displayHorizontalDrawingGridEvery");
			}
			if (this.displayVerticalDrawingGridEvery != null)
			{
				this.displayVerticalDrawingGridEvery.Write(sw, "displayVerticalDrawingGridEvery");
			}
			if (this.doNotUseMarginsForDrawingGridOrigin != null)
			{
				this.doNotUseMarginsForDrawingGridOrigin.Write(sw, "doNotUseMarginsForDrawingGridOrigin");
			}
			if (this.drawingGridHorizontalOrigin != null)
			{
				this.drawingGridHorizontalOrigin.Write(sw, "drawingGridHorizontalOrigin");
			}
			if (this.drawingGridVerticalOrigin != null)
			{
				this.drawingGridVerticalOrigin.Write(sw, "drawingGridVerticalOrigin");
			}
			if (this.doNotShadeFormData != null)
			{
				this.doNotShadeFormData.Write(sw, "doNotShadeFormData");
			}
			if (this.noPunctuationKerning != null)
			{
				this.noPunctuationKerning.Write(sw, "noPunctuationKerning");
			}
			if (this.characterSpacingControl != null)
			{
				this.characterSpacingControl.Write(sw, "characterSpacingControl");
			}
			if (this.printTwoOnOne != null)
			{
				this.printTwoOnOne.Write(sw, "printTwoOnOne");
			}
			if (this.strictFirstAndLastChars != null)
			{
				this.strictFirstAndLastChars.Write(sw, "strictFirstAndLastChars");
			}
			if (this.noLineBreaksAfter != null)
			{
				this.noLineBreaksAfter.Write(sw, "noLineBreaksAfter");
			}
			if (this.noLineBreaksBefore != null)
			{
				this.noLineBreaksBefore.Write(sw, "noLineBreaksBefore");
			}
			if (this.savePreviewPicture != null)
			{
				this.savePreviewPicture.Write(sw, "savePreviewPicture");
			}
			if (this.doNotValidateAgainstSchema != null)
			{
				this.doNotValidateAgainstSchema.Write(sw, "doNotValidateAgainstSchema");
			}
			if (this.saveInvalidXml != null)
			{
				this.saveInvalidXml.Write(sw, "saveInvalidXml");
			}
			if (this.ignoreMixedContent != null)
			{
				this.ignoreMixedContent.Write(sw, "ignoreMixedContent");
			}
			if (this.alwaysShowPlaceholderText != null)
			{
				this.alwaysShowPlaceholderText.Write(sw, "alwaysShowPlaceholderText");
			}
			if (this.doNotDemarcateInvalidXml != null)
			{
				this.doNotDemarcateInvalidXml.Write(sw, "doNotDemarcateInvalidXml");
			}
			if (this.saveXmlDataOnly != null)
			{
				this.saveXmlDataOnly.Write(sw, "saveXmlDataOnly");
			}
			if (this.useXSLTWhenSaving != null)
			{
				this.useXSLTWhenSaving.Write(sw, "useXSLTWhenSaving");
			}
			if (this.saveThroughXslt != null)
			{
				this.saveThroughXslt.Write(sw, "saveThroughXslt");
			}
			if (this.showXMLTags != null)
			{
				this.showXMLTags.Write(sw, "showXMLTags");
			}
			if (this.alwaysMergeEmptyNamespace != null)
			{
				this.alwaysMergeEmptyNamespace.Write(sw, "alwaysMergeEmptyNamespace");
			}
			if (this.updateFields != null)
			{
				this.updateFields.Write(sw, "updateFields");
			}
			if (this.footnotePr != null)
			{
				this.footnotePr.Write(sw, "footnotePr");
			}
			if (this.endnotePr != null)
			{
				this.endnotePr.Write(sw, "endnotePr");
			}
			if (this.compat != null)
			{
				this.compat.Write(sw, "compat");
			}
			if (this.rsids != null)
			{
				this.rsids.Write(sw, "rsids");
			}
			if (this.mathPr != null)
			{
				this.mathPr.Write(sw, "mathPr");
			}
			if (this.uiCompat97To2003 != null)
			{
				this.uiCompat97To2003.Write(sw, "uiCompat97To2003");
			}
			if (this.themeFontLang != null)
			{
				this.themeFontLang.Write(sw, "themeFontLang");
			}
			if (this.clrSchemeMapping != null)
			{
				this.clrSchemeMapping.Write(sw, "clrSchemeMapping");
			}
			if (this.doNotIncludeSubdocsInStats != null)
			{
				this.doNotIncludeSubdocsInStats.Write(sw, "doNotIncludeSubdocsInStats");
			}
			if (this.doNotAutoCompressPictures != null)
			{
				this.doNotAutoCompressPictures.Write(sw, "doNotAutoCompressPictures");
			}
			if (this.forceUpgrade != null)
			{
				sw.Write("<w:forceUpgrade/>");
			}
			if (this.captions != null)
			{
				this.captions.Write(sw, "captions");
			}
			if (this.readModeInkLockDown != null)
			{
				this.readModeInkLockDown.Write(sw, "readModeInkLockDown");
			}
			if (this.doNotEmbedSmartTags != null)
			{
				this.doNotEmbedSmartTags.Write(sw, "doNotEmbedSmartTags");
			}
			if (this.decimalSymbol != null)
			{
				this.decimalSymbol.Write(sw, "decimalSymbol");
			}
			if (this.listSeparator != null)
			{
				this.listSeparator.Write(sw, "listSeparator");
			}
			if (this.activeWritingStyle != null)
			{
				foreach (CT_WritingStyle ct_WritingStyle in this.activeWritingStyle)
				{
					ct_WritingStyle.Write(sw, "activeWritingStyle");
				}
			}
			if (this.docVars != null)
			{
				foreach (CT_DocVar ct_DocVar in this.docVars)
				{
					ct_DocVar.Write(sw, "docVars");
				}
			}
			if (this.attachedSchema != null)
			{
				foreach (CT_String ct_String in this.attachedSchema)
				{
					ct_String.Write(sw, "attachedSchema");
				}
			}
			if (this.smartTagType != null)
			{
				foreach (CT_SmartTagType ct_SmartTagType in this.smartTagType)
				{
					ct_SmartTagType.Write(sw, "smartTagType");
				}
			}
			if (this.schemaLibrary != null)
			{
				foreach (CT_Schema ct_Schema in this.schemaLibrary)
				{
					ct_Schema.Write(sw, "schemaLibrary");
				}
			}
			sw.Write("</w:settings>");
		}

		// Token: 0x06004150 RID: 16720 RVA: 0x0009D1F4 File Offset: 0x0009B3F4
		public CT_Settings()
		{
			this.listSeparatorField = new CT_String();
			this.listSeparator.val = ",";
			this.decimalSymbolField = new CT_String();
			this.decimalSymbol.val = ".";
			this.shapeDefaultsField = new XmlElement[0];
			this.clrSchemeMappingField = new CT_ColorSchemeMapping();
			this.clrSchemeMapping.bg1 = ST_ColorSchemeIndex.light1;
			this.clrSchemeMapping.t1 = ST_ColorSchemeIndex.dark1;
			this.clrSchemeMapping.bg2 = ST_ColorSchemeIndex.light2;
			this.clrSchemeMapping.t2 = ST_ColorSchemeIndex.dark2;
			this.clrSchemeMapping.accent1 = ST_ColorSchemeIndex.accent1;
			this.clrSchemeMapping.accent2 = ST_ColorSchemeIndex.accent2;
			this.clrSchemeMapping.accent3 = ST_ColorSchemeIndex.accent3;
			this.clrSchemeMapping.accent4 = ST_ColorSchemeIndex.accent4;
			this.clrSchemeMapping.accent5 = ST_ColorSchemeIndex.accent5;
			this.clrSchemeMapping.accent6 = ST_ColorSchemeIndex.accent6;
			this.clrSchemeMapping.hyperlink = ST_ColorSchemeIndex.hyperlink;
			this.clrSchemeMapping.followedHyperlink = ST_ColorSchemeIndex.followedHyperlink;
			this.themeFontLangField = new CT_Language();
			this.themeFontLang.val = "en-US";
			this.themeFontLang.eastAsia = "zh-CN";
			this.mathPrField = new CT_MathPr();
			this.rsidsField = new CT_DocRsids();
			this.compatField = new CT_Compat();
			this.characterSpacingControlField = new CT_CharacterSpacing();
			this.characterSpacingControl.val = ST_CharacterSpacing.compressPunctuation;
			this.displayVerticalDrawingGridEveryField = new CT_DecimalNumber();
			this.displayVerticalDrawingGridEvery.val = "2";
			this.displayHorizontalDrawingGridEveryField = new CT_DecimalNumber();
			this.displayHorizontalDrawingGridEvery.val = "0";
			this.drawingGridVerticalSpacingField = new CT_TwipsMeasure();
			this.drawingGridVerticalSpacing.val = 156UL;
			this.defaultTabStopField = new CT_TwipsMeasure();
			this.defaultTabStopField.val = 420UL;
			this.bordersDoNotSurroundFooterField = new CT_OnOff();
			this.bordersDoNotSurroundHeaderField = new CT_OnOff();
			this.zoomField = new CT_Zoom();
		}

		// Token: 0x170018BA RID: 6330
		// (get) Token: 0x06004151 RID: 16721 RVA: 0x0009D3D9 File Offset: 0x0009B5D9
		// (set) Token: 0x06004152 RID: 16722 RVA: 0x0009D3E1 File Offset: 0x0009B5E1
		[XmlElement(Order = 0)]
		public CT_WriteProtection writeProtection
		{
			get
			{
				return this.writeProtectionField;
			}
			set
			{
				this.writeProtectionField = value;
			}
		}

		// Token: 0x170018BB RID: 6331
		// (get) Token: 0x06004153 RID: 16723 RVA: 0x0009D3EA File Offset: 0x0009B5EA
		// (set) Token: 0x06004154 RID: 16724 RVA: 0x0009D3F2 File Offset: 0x0009B5F2
		[XmlElement(Order = 1)]
		public CT_View view
		{
			get
			{
				return this.viewField;
			}
			set
			{
				this.viewField = value;
			}
		}

		// Token: 0x170018BC RID: 6332
		// (get) Token: 0x06004155 RID: 16725 RVA: 0x0009D3FB File Offset: 0x0009B5FB
		// (set) Token: 0x06004156 RID: 16726 RVA: 0x0009D403 File Offset: 0x0009B603
		[XmlElement(Order = 2)]
		public CT_Zoom zoom
		{
			get
			{
				return this.zoomField;
			}
			set
			{
				this.zoomField = value;
			}
		}

		// Token: 0x170018BD RID: 6333
		// (get) Token: 0x06004157 RID: 16727 RVA: 0x0009D40C File Offset: 0x0009B60C
		// (set) Token: 0x06004158 RID: 16728 RVA: 0x0009D414 File Offset: 0x0009B614
		[XmlElement(Order = 3)]
		public CT_OnOff removePersonalInformation
		{
			get
			{
				return this.removePersonalInformationField;
			}
			set
			{
				this.removePersonalInformationField = value;
			}
		}

		// Token: 0x170018BE RID: 6334
		// (get) Token: 0x06004159 RID: 16729 RVA: 0x0009D41D File Offset: 0x0009B61D
		// (set) Token: 0x0600415A RID: 16730 RVA: 0x0009D425 File Offset: 0x0009B625
		[XmlElement(Order = 4)]
		public CT_OnOff removeDateAndTime
		{
			get
			{
				return this.removeDateAndTimeField;
			}
			set
			{
				this.removeDateAndTimeField = value;
			}
		}

		// Token: 0x170018BF RID: 6335
		// (get) Token: 0x0600415B RID: 16731 RVA: 0x0009D42E File Offset: 0x0009B62E
		// (set) Token: 0x0600415C RID: 16732 RVA: 0x0009D436 File Offset: 0x0009B636
		[XmlElement(Order = 5)]
		public CT_OnOff doNotDisplayPageBoundaries
		{
			get
			{
				return this.doNotDisplayPageBoundariesField;
			}
			set
			{
				this.doNotDisplayPageBoundariesField = value;
			}
		}

		// Token: 0x170018C0 RID: 6336
		// (get) Token: 0x0600415D RID: 16733 RVA: 0x0009D43F File Offset: 0x0009B63F
		// (set) Token: 0x0600415E RID: 16734 RVA: 0x0009D447 File Offset: 0x0009B647
		[XmlElement(Order = 6)]
		public CT_OnOff displayBackgroundShape
		{
			get
			{
				return this.displayBackgroundShapeField;
			}
			set
			{
				this.displayBackgroundShapeField = value;
			}
		}

		// Token: 0x170018C1 RID: 6337
		// (get) Token: 0x0600415F RID: 16735 RVA: 0x0009D450 File Offset: 0x0009B650
		// (set) Token: 0x06004160 RID: 16736 RVA: 0x0009D458 File Offset: 0x0009B658
		[XmlElement(Order = 7)]
		public CT_OnOff printPostScriptOverText
		{
			get
			{
				return this.printPostScriptOverTextField;
			}
			set
			{
				this.printPostScriptOverTextField = value;
			}
		}

		// Token: 0x170018C2 RID: 6338
		// (get) Token: 0x06004161 RID: 16737 RVA: 0x0009D461 File Offset: 0x0009B661
		// (set) Token: 0x06004162 RID: 16738 RVA: 0x0009D469 File Offset: 0x0009B669
		[XmlElement(Order = 8)]
		public CT_OnOff printFractionalCharacterWidth
		{
			get
			{
				return this.printFractionalCharacterWidthField;
			}
			set
			{
				this.printFractionalCharacterWidthField = value;
			}
		}

		// Token: 0x170018C3 RID: 6339
		// (get) Token: 0x06004163 RID: 16739 RVA: 0x0009D472 File Offset: 0x0009B672
		// (set) Token: 0x06004164 RID: 16740 RVA: 0x0009D47A File Offset: 0x0009B67A
		[XmlElement(Order = 9)]
		public CT_OnOff printFormsData
		{
			get
			{
				return this.printFormsDataField;
			}
			set
			{
				this.printFormsDataField = value;
			}
		}

		// Token: 0x170018C4 RID: 6340
		// (get) Token: 0x06004165 RID: 16741 RVA: 0x0009D483 File Offset: 0x0009B683
		// (set) Token: 0x06004166 RID: 16742 RVA: 0x0009D48B File Offset: 0x0009B68B
		[XmlElement(Order = 10)]
		public CT_OnOff embedTrueTypeFonts
		{
			get
			{
				return this.embedTrueTypeFontsField;
			}
			set
			{
				this.embedTrueTypeFontsField = value;
			}
		}

		// Token: 0x170018C5 RID: 6341
		// (get) Token: 0x06004167 RID: 16743 RVA: 0x0009D494 File Offset: 0x0009B694
		// (set) Token: 0x06004168 RID: 16744 RVA: 0x0009D49C File Offset: 0x0009B69C
		[XmlElement(Order = 11)]
		public CT_OnOff embedSystemFonts
		{
			get
			{
				return this.embedSystemFontsField;
			}
			set
			{
				this.embedSystemFontsField = value;
			}
		}

		// Token: 0x170018C6 RID: 6342
		// (get) Token: 0x06004169 RID: 16745 RVA: 0x0009D4A5 File Offset: 0x0009B6A5
		// (set) Token: 0x0600416A RID: 16746 RVA: 0x0009D4AD File Offset: 0x0009B6AD
		[XmlElement(Order = 12)]
		public CT_OnOff saveSubsetFonts
		{
			get
			{
				return this.saveSubsetFontsField;
			}
			set
			{
				this.saveSubsetFontsField = value;
			}
		}

		// Token: 0x170018C7 RID: 6343
		// (get) Token: 0x0600416B RID: 16747 RVA: 0x0009D4B6 File Offset: 0x0009B6B6
		// (set) Token: 0x0600416C RID: 16748 RVA: 0x0009D4BE File Offset: 0x0009B6BE
		[XmlElement(Order = 13)]
		public CT_OnOff saveFormsData
		{
			get
			{
				return this.saveFormsDataField;
			}
			set
			{
				this.saveFormsDataField = value;
			}
		}

		// Token: 0x170018C8 RID: 6344
		// (get) Token: 0x0600416D RID: 16749 RVA: 0x0009D4C7 File Offset: 0x0009B6C7
		// (set) Token: 0x0600416E RID: 16750 RVA: 0x0009D4CF File Offset: 0x0009B6CF
		[XmlElement(Order = 14)]
		public CT_OnOff mirrorMargins
		{
			get
			{
				return this.mirrorMarginsField;
			}
			set
			{
				this.mirrorMarginsField = value;
			}
		}

		// Token: 0x170018C9 RID: 6345
		// (get) Token: 0x0600416F RID: 16751 RVA: 0x0009D4D8 File Offset: 0x0009B6D8
		// (set) Token: 0x06004170 RID: 16752 RVA: 0x0009D4E0 File Offset: 0x0009B6E0
		[XmlElement(Order = 15)]
		public CT_OnOff alignBordersAndEdges
		{
			get
			{
				return this.alignBordersAndEdgesField;
			}
			set
			{
				this.alignBordersAndEdgesField = value;
			}
		}

		// Token: 0x170018CA RID: 6346
		// (get) Token: 0x06004171 RID: 16753 RVA: 0x0009D4E9 File Offset: 0x0009B6E9
		// (set) Token: 0x06004172 RID: 16754 RVA: 0x0009D4F1 File Offset: 0x0009B6F1
		[XmlElement(Order = 16)]
		public CT_OnOff bordersDoNotSurroundHeader
		{
			get
			{
				return this.bordersDoNotSurroundHeaderField;
			}
			set
			{
				this.bordersDoNotSurroundHeaderField = value;
			}
		}

		// Token: 0x170018CB RID: 6347
		// (get) Token: 0x06004173 RID: 16755 RVA: 0x0009D4FA File Offset: 0x0009B6FA
		// (set) Token: 0x06004174 RID: 16756 RVA: 0x0009D502 File Offset: 0x0009B702
		[XmlElement(Order = 17)]
		public CT_OnOff bordersDoNotSurroundFooter
		{
			get
			{
				return this.bordersDoNotSurroundFooterField;
			}
			set
			{
				this.bordersDoNotSurroundFooterField = value;
			}
		}

		// Token: 0x170018CC RID: 6348
		// (get) Token: 0x06004175 RID: 16757 RVA: 0x0009D50B File Offset: 0x0009B70B
		// (set) Token: 0x06004176 RID: 16758 RVA: 0x0009D513 File Offset: 0x0009B713
		[XmlElement(Order = 18)]
		public CT_OnOff gutterAtTop
		{
			get
			{
				return this.gutterAtTopField;
			}
			set
			{
				this.gutterAtTopField = value;
			}
		}

		// Token: 0x170018CD RID: 6349
		// (get) Token: 0x06004177 RID: 16759 RVA: 0x0009D51C File Offset: 0x0009B71C
		// (set) Token: 0x06004178 RID: 16760 RVA: 0x0009D524 File Offset: 0x0009B724
		[XmlElement(Order = 19)]
		public CT_OnOff hideSpellingErrors
		{
			get
			{
				return this.hideSpellingErrorsField;
			}
			set
			{
				this.hideSpellingErrorsField = value;
			}
		}

		// Token: 0x170018CE RID: 6350
		// (get) Token: 0x06004179 RID: 16761 RVA: 0x0009D52D File Offset: 0x0009B72D
		// (set) Token: 0x0600417A RID: 16762 RVA: 0x0009D535 File Offset: 0x0009B735
		[XmlElement(Order = 20)]
		public CT_OnOff hideGrammaticalErrors
		{
			get
			{
				return this.hideGrammaticalErrorsField;
			}
			set
			{
				this.hideGrammaticalErrorsField = value;
			}
		}

		// Token: 0x170018CF RID: 6351
		// (get) Token: 0x0600417B RID: 16763 RVA: 0x0009D53E File Offset: 0x0009B73E
		// (set) Token: 0x0600417C RID: 16764 RVA: 0x0009D546 File Offset: 0x0009B746
		[XmlElement("activeWritingStyle", Order = 21)]
		public List<CT_WritingStyle> activeWritingStyle
		{
			get
			{
				return this.activeWritingStyleField;
			}
			set
			{
				this.activeWritingStyleField = value;
			}
		}

		// Token: 0x170018D0 RID: 6352
		// (get) Token: 0x0600417D RID: 16765 RVA: 0x0009D54F File Offset: 0x0009B74F
		// (set) Token: 0x0600417E RID: 16766 RVA: 0x0009D557 File Offset: 0x0009B757
		[XmlElement(Order = 22)]
		public CT_Proof proofState
		{
			get
			{
				return this.proofStateField;
			}
			set
			{
				this.proofStateField = value;
			}
		}

		// Token: 0x170018D1 RID: 6353
		// (get) Token: 0x0600417F RID: 16767 RVA: 0x0009D560 File Offset: 0x0009B760
		// (set) Token: 0x06004180 RID: 16768 RVA: 0x0009D568 File Offset: 0x0009B768
		[XmlElement(Order = 23)]
		public CT_OnOff formsDesign
		{
			get
			{
				return this.formsDesignField;
			}
			set
			{
				this.formsDesignField = value;
			}
		}

		// Token: 0x170018D2 RID: 6354
		// (get) Token: 0x06004181 RID: 16769 RVA: 0x0009D571 File Offset: 0x0009B771
		// (set) Token: 0x06004182 RID: 16770 RVA: 0x0009D579 File Offset: 0x0009B779
		[XmlElement(Order = 24)]
		public CT_Rel attachedTemplate
		{
			get
			{
				return this.attachedTemplateField;
			}
			set
			{
				this.attachedTemplateField = value;
			}
		}

		// Token: 0x170018D3 RID: 6355
		// (get) Token: 0x06004183 RID: 16771 RVA: 0x0009D582 File Offset: 0x0009B782
		// (set) Token: 0x06004184 RID: 16772 RVA: 0x0009D58A File Offset: 0x0009B78A
		[XmlElement(Order = 25)]
		public CT_OnOff linkStyles
		{
			get
			{
				return this.linkStylesField;
			}
			set
			{
				this.linkStylesField = value;
			}
		}

		// Token: 0x170018D4 RID: 6356
		// (get) Token: 0x06004185 RID: 16773 RVA: 0x0009D593 File Offset: 0x0009B793
		// (set) Token: 0x06004186 RID: 16774 RVA: 0x0009D59B File Offset: 0x0009B79B
		[XmlElement(Order = 26)]
		public CT_ShortHexNumber stylePaneFormatFilter
		{
			get
			{
				return this.stylePaneFormatFilterField;
			}
			set
			{
				this.stylePaneFormatFilterField = value;
			}
		}

		// Token: 0x170018D5 RID: 6357
		// (get) Token: 0x06004187 RID: 16775 RVA: 0x0009D5A4 File Offset: 0x0009B7A4
		// (set) Token: 0x06004188 RID: 16776 RVA: 0x0009D5AC File Offset: 0x0009B7AC
		[XmlElement(Order = 27)]
		public CT_ShortHexNumber stylePaneSortMethod
		{
			get
			{
				return this.stylePaneSortMethodField;
			}
			set
			{
				this.stylePaneSortMethodField = value;
			}
		}

		// Token: 0x170018D6 RID: 6358
		// (get) Token: 0x06004189 RID: 16777 RVA: 0x0009D5B5 File Offset: 0x0009B7B5
		// (set) Token: 0x0600418A RID: 16778 RVA: 0x0009D5BD File Offset: 0x0009B7BD
		[XmlElement(Order = 28)]
		public CT_DocType documentType
		{
			get
			{
				return this.documentTypeField;
			}
			set
			{
				this.documentTypeField = value;
			}
		}

		// Token: 0x170018D7 RID: 6359
		// (get) Token: 0x0600418B RID: 16779 RVA: 0x0009D5C6 File Offset: 0x0009B7C6
		// (set) Token: 0x0600418C RID: 16780 RVA: 0x0009D5CE File Offset: 0x0009B7CE
		[XmlElement(Order = 29)]
		public CT_MailMerge mailMerge
		{
			get
			{
				return this.mailMergeField;
			}
			set
			{
				this.mailMergeField = value;
			}
		}

		// Token: 0x170018D8 RID: 6360
		// (get) Token: 0x0600418D RID: 16781 RVA: 0x0009D5D7 File Offset: 0x0009B7D7
		// (set) Token: 0x0600418E RID: 16782 RVA: 0x0009D5DF File Offset: 0x0009B7DF
		[XmlElement(Order = 30)]
		public CT_TrackChangesView revisionView
		{
			get
			{
				return this.revisionViewField;
			}
			set
			{
				this.revisionViewField = value;
			}
		}

		// Token: 0x170018D9 RID: 6361
		// (get) Token: 0x0600418F RID: 16783 RVA: 0x0009D5E8 File Offset: 0x0009B7E8
		// (set) Token: 0x06004190 RID: 16784 RVA: 0x0009D5F0 File Offset: 0x0009B7F0
		[XmlElement(Order = 31)]
		public CT_OnOff trackRevisions
		{
			get
			{
				return this.trackRevisionsField;
			}
			set
			{
				this.trackRevisionsField = value;
			}
		}

		// Token: 0x170018DA RID: 6362
		// (get) Token: 0x06004191 RID: 16785 RVA: 0x0009D5F9 File Offset: 0x0009B7F9
		// (set) Token: 0x06004192 RID: 16786 RVA: 0x0009D601 File Offset: 0x0009B801
		[XmlElement(Order = 32)]
		public CT_OnOff doNotTrackMoves
		{
			get
			{
				return this.doNotTrackMovesField;
			}
			set
			{
				this.doNotTrackMovesField = value;
			}
		}

		// Token: 0x170018DB RID: 6363
		// (get) Token: 0x06004193 RID: 16787 RVA: 0x0009D60A File Offset: 0x0009B80A
		// (set) Token: 0x06004194 RID: 16788 RVA: 0x0009D612 File Offset: 0x0009B812
		[XmlElement(Order = 33)]
		public CT_OnOff doNotTrackFormatting
		{
			get
			{
				return this.doNotTrackFormattingField;
			}
			set
			{
				this.doNotTrackFormattingField = value;
			}
		}

		// Token: 0x170018DC RID: 6364
		// (get) Token: 0x06004195 RID: 16789 RVA: 0x0009D61B File Offset: 0x0009B81B
		// (set) Token: 0x06004196 RID: 16790 RVA: 0x0009D623 File Offset: 0x0009B823
		[XmlElement(Order = 34)]
		public CT_DocProtect documentProtection
		{
			get
			{
				return this.documentProtectionField;
			}
			set
			{
				this.documentProtectionField = value;
			}
		}

		// Token: 0x170018DD RID: 6365
		// (get) Token: 0x06004197 RID: 16791 RVA: 0x0009D62C File Offset: 0x0009B82C
		// (set) Token: 0x06004198 RID: 16792 RVA: 0x0009D634 File Offset: 0x0009B834
		[XmlElement(Order = 35)]
		public CT_OnOff autoFormatOverride
		{
			get
			{
				return this.autoFormatOverrideField;
			}
			set
			{
				this.autoFormatOverrideField = value;
			}
		}

		// Token: 0x170018DE RID: 6366
		// (get) Token: 0x06004199 RID: 16793 RVA: 0x0009D63D File Offset: 0x0009B83D
		// (set) Token: 0x0600419A RID: 16794 RVA: 0x0009D645 File Offset: 0x0009B845
		[XmlElement(Order = 36)]
		public CT_OnOff styleLockTheme
		{
			get
			{
				return this.styleLockThemeField;
			}
			set
			{
				this.styleLockThemeField = value;
			}
		}

		// Token: 0x170018DF RID: 6367
		// (get) Token: 0x0600419B RID: 16795 RVA: 0x0009D64E File Offset: 0x0009B84E
		// (set) Token: 0x0600419C RID: 16796 RVA: 0x0009D656 File Offset: 0x0009B856
		[XmlElement(Order = 37)]
		public CT_OnOff styleLockQFSet
		{
			get
			{
				return this.styleLockQFSetField;
			}
			set
			{
				this.styleLockQFSetField = value;
			}
		}

		// Token: 0x170018E0 RID: 6368
		// (get) Token: 0x0600419D RID: 16797 RVA: 0x0009D65F File Offset: 0x0009B85F
		// (set) Token: 0x0600419E RID: 16798 RVA: 0x0009D667 File Offset: 0x0009B867
		[XmlElement(Order = 38)]
		public CT_TwipsMeasure defaultTabStop
		{
			get
			{
				return this.defaultTabStopField;
			}
			set
			{
				this.defaultTabStopField = value;
			}
		}

		// Token: 0x170018E1 RID: 6369
		// (get) Token: 0x0600419F RID: 16799 RVA: 0x0009D670 File Offset: 0x0009B870
		// (set) Token: 0x060041A0 RID: 16800 RVA: 0x0009D678 File Offset: 0x0009B878
		[XmlElement(Order = 39)]
		public CT_OnOff autoHyphenation
		{
			get
			{
				return this.autoHyphenationField;
			}
			set
			{
				this.autoHyphenationField = value;
			}
		}

		// Token: 0x170018E2 RID: 6370
		// (get) Token: 0x060041A1 RID: 16801 RVA: 0x0009D681 File Offset: 0x0009B881
		// (set) Token: 0x060041A2 RID: 16802 RVA: 0x0009D689 File Offset: 0x0009B889
		[XmlElement(Order = 40)]
		public CT_DecimalNumber consecutiveHyphenLimit
		{
			get
			{
				return this.consecutiveHyphenLimitField;
			}
			set
			{
				this.consecutiveHyphenLimitField = value;
			}
		}

		// Token: 0x170018E3 RID: 6371
		// (get) Token: 0x060041A3 RID: 16803 RVA: 0x0009D692 File Offset: 0x0009B892
		// (set) Token: 0x060041A4 RID: 16804 RVA: 0x0009D69A File Offset: 0x0009B89A
		[XmlElement(Order = 41)]
		public CT_TwipsMeasure hyphenationZone
		{
			get
			{
				return this.hyphenationZoneField;
			}
			set
			{
				this.hyphenationZoneField = value;
			}
		}

		// Token: 0x170018E4 RID: 6372
		// (get) Token: 0x060041A5 RID: 16805 RVA: 0x0009D6A3 File Offset: 0x0009B8A3
		// (set) Token: 0x060041A6 RID: 16806 RVA: 0x0009D6AB File Offset: 0x0009B8AB
		[XmlElement(Order = 42)]
		public CT_OnOff doNotHyphenateCaps
		{
			get
			{
				return this.doNotHyphenateCapsField;
			}
			set
			{
				this.doNotHyphenateCapsField = value;
			}
		}

		// Token: 0x170018E5 RID: 6373
		// (get) Token: 0x060041A7 RID: 16807 RVA: 0x0009D6B4 File Offset: 0x0009B8B4
		// (set) Token: 0x060041A8 RID: 16808 RVA: 0x0009D6BC File Offset: 0x0009B8BC
		[XmlElement(Order = 43)]
		public CT_OnOff showEnvelope
		{
			get
			{
				return this.showEnvelopeField;
			}
			set
			{
				this.showEnvelopeField = value;
			}
		}

		// Token: 0x170018E6 RID: 6374
		// (get) Token: 0x060041A9 RID: 16809 RVA: 0x0009D6C5 File Offset: 0x0009B8C5
		// (set) Token: 0x060041AA RID: 16810 RVA: 0x0009D6CD File Offset: 0x0009B8CD
		[XmlElement(Order = 44)]
		public CT_DecimalNumber summaryLength
		{
			get
			{
				return this.summaryLengthField;
			}
			set
			{
				this.summaryLengthField = value;
			}
		}

		// Token: 0x170018E7 RID: 6375
		// (get) Token: 0x060041AB RID: 16811 RVA: 0x0009D6D6 File Offset: 0x0009B8D6
		// (set) Token: 0x060041AC RID: 16812 RVA: 0x0009D6DE File Offset: 0x0009B8DE
		[XmlElement(Order = 45)]
		public CT_String clickAndTypeStyle
		{
			get
			{
				return this.clickAndTypeStyleField;
			}
			set
			{
				this.clickAndTypeStyleField = value;
			}
		}

		// Token: 0x170018E8 RID: 6376
		// (get) Token: 0x060041AD RID: 16813 RVA: 0x0009D6E7 File Offset: 0x0009B8E7
		// (set) Token: 0x060041AE RID: 16814 RVA: 0x0009D6EF File Offset: 0x0009B8EF
		[XmlElement(Order = 46)]
		public CT_String defaultTableStyle
		{
			get
			{
				return this.defaultTableStyleField;
			}
			set
			{
				this.defaultTableStyleField = value;
			}
		}

		// Token: 0x170018E9 RID: 6377
		// (get) Token: 0x060041AF RID: 16815 RVA: 0x0009D6F8 File Offset: 0x0009B8F8
		// (set) Token: 0x060041B0 RID: 16816 RVA: 0x0009D700 File Offset: 0x0009B900
		[XmlElement(Order = 47)]
		public CT_OnOff evenAndOddHeaders
		{
			get
			{
				return this.evenAndOddHeadersField;
			}
			set
			{
				this.evenAndOddHeadersField = value;
			}
		}

		// Token: 0x170018EA RID: 6378
		// (get) Token: 0x060041B1 RID: 16817 RVA: 0x0009D709 File Offset: 0x0009B909
		// (set) Token: 0x060041B2 RID: 16818 RVA: 0x0009D711 File Offset: 0x0009B911
		[XmlElement(Order = 48)]
		public CT_OnOff bookFoldRevPrinting
		{
			get
			{
				return this.bookFoldRevPrintingField;
			}
			set
			{
				this.bookFoldRevPrintingField = value;
			}
		}

		// Token: 0x170018EB RID: 6379
		// (get) Token: 0x060041B3 RID: 16819 RVA: 0x0009D71A File Offset: 0x0009B91A
		// (set) Token: 0x060041B4 RID: 16820 RVA: 0x0009D722 File Offset: 0x0009B922
		[XmlElement(Order = 49)]
		public CT_OnOff bookFoldPrinting
		{
			get
			{
				return this.bookFoldPrintingField;
			}
			set
			{
				this.bookFoldPrintingField = value;
			}
		}

		// Token: 0x170018EC RID: 6380
		// (get) Token: 0x060041B5 RID: 16821 RVA: 0x0009D72B File Offset: 0x0009B92B
		// (set) Token: 0x060041B6 RID: 16822 RVA: 0x0009D733 File Offset: 0x0009B933
		[XmlElement(Order = 50)]
		public CT_DecimalNumber bookFoldPrintingSheets
		{
			get
			{
				return this.bookFoldPrintingSheetsField;
			}
			set
			{
				this.bookFoldPrintingSheetsField = value;
			}
		}

		// Token: 0x170018ED RID: 6381
		// (get) Token: 0x060041B7 RID: 16823 RVA: 0x0009D73C File Offset: 0x0009B93C
		// (set) Token: 0x060041B8 RID: 16824 RVA: 0x0009D744 File Offset: 0x0009B944
		[XmlElement(Order = 51)]
		public CT_TwipsMeasure drawingGridHorizontalSpacing
		{
			get
			{
				return this.drawingGridHorizontalSpacingField;
			}
			set
			{
				this.drawingGridHorizontalSpacingField = value;
			}
		}

		// Token: 0x170018EE RID: 6382
		// (get) Token: 0x060041B9 RID: 16825 RVA: 0x0009D74D File Offset: 0x0009B94D
		// (set) Token: 0x060041BA RID: 16826 RVA: 0x0009D755 File Offset: 0x0009B955
		[XmlElement(Order = 52)]
		public CT_TwipsMeasure drawingGridVerticalSpacing
		{
			get
			{
				return this.drawingGridVerticalSpacingField;
			}
			set
			{
				this.drawingGridVerticalSpacingField = value;
			}
		}

		// Token: 0x170018EF RID: 6383
		// (get) Token: 0x060041BB RID: 16827 RVA: 0x0009D75E File Offset: 0x0009B95E
		// (set) Token: 0x060041BC RID: 16828 RVA: 0x0009D766 File Offset: 0x0009B966
		[XmlElement(Order = 53)]
		public CT_DecimalNumber displayHorizontalDrawingGridEvery
		{
			get
			{
				return this.displayHorizontalDrawingGridEveryField;
			}
			set
			{
				this.displayHorizontalDrawingGridEveryField = value;
			}
		}

		// Token: 0x170018F0 RID: 6384
		// (get) Token: 0x060041BD RID: 16829 RVA: 0x0009D76F File Offset: 0x0009B96F
		// (set) Token: 0x060041BE RID: 16830 RVA: 0x0009D777 File Offset: 0x0009B977
		[XmlElement(Order = 54)]
		public CT_DecimalNumber displayVerticalDrawingGridEvery
		{
			get
			{
				return this.displayVerticalDrawingGridEveryField;
			}
			set
			{
				this.displayVerticalDrawingGridEveryField = value;
			}
		}

		// Token: 0x170018F1 RID: 6385
		// (get) Token: 0x060041BF RID: 16831 RVA: 0x0009D780 File Offset: 0x0009B980
		// (set) Token: 0x060041C0 RID: 16832 RVA: 0x0009D788 File Offset: 0x0009B988
		[XmlElement(Order = 55)]
		public CT_OnOff doNotUseMarginsForDrawingGridOrigin
		{
			get
			{
				return this.doNotUseMarginsForDrawingGridOriginField;
			}
			set
			{
				this.doNotUseMarginsForDrawingGridOriginField = value;
			}
		}

		// Token: 0x170018F2 RID: 6386
		// (get) Token: 0x060041C1 RID: 16833 RVA: 0x0009D791 File Offset: 0x0009B991
		// (set) Token: 0x060041C2 RID: 16834 RVA: 0x0009D799 File Offset: 0x0009B999
		[XmlElement(Order = 56)]
		public CT_TwipsMeasure drawingGridHorizontalOrigin
		{
			get
			{
				return this.drawingGridHorizontalOriginField;
			}
			set
			{
				this.drawingGridHorizontalOriginField = value;
			}
		}

		// Token: 0x170018F3 RID: 6387
		// (get) Token: 0x060041C3 RID: 16835 RVA: 0x0009D7A2 File Offset: 0x0009B9A2
		// (set) Token: 0x060041C4 RID: 16836 RVA: 0x0009D7AA File Offset: 0x0009B9AA
		[XmlElement(Order = 57)]
		public CT_TwipsMeasure drawingGridVerticalOrigin
		{
			get
			{
				return this.drawingGridVerticalOriginField;
			}
			set
			{
				this.drawingGridVerticalOriginField = value;
			}
		}

		// Token: 0x170018F4 RID: 6388
		// (get) Token: 0x060041C5 RID: 16837 RVA: 0x0009D7B3 File Offset: 0x0009B9B3
		// (set) Token: 0x060041C6 RID: 16838 RVA: 0x0009D7BB File Offset: 0x0009B9BB
		[XmlElement(Order = 58)]
		public CT_OnOff doNotShadeFormData
		{
			get
			{
				return this.doNotShadeFormDataField;
			}
			set
			{
				this.doNotShadeFormDataField = value;
			}
		}

		// Token: 0x170018F5 RID: 6389
		// (get) Token: 0x060041C7 RID: 16839 RVA: 0x0009D7C4 File Offset: 0x0009B9C4
		// (set) Token: 0x060041C8 RID: 16840 RVA: 0x0009D7CC File Offset: 0x0009B9CC
		[XmlElement(Order = 59)]
		public CT_OnOff noPunctuationKerning
		{
			get
			{
				return this.noPunctuationKerningField;
			}
			set
			{
				this.noPunctuationKerningField = value;
			}
		}

		// Token: 0x170018F6 RID: 6390
		// (get) Token: 0x060041C9 RID: 16841 RVA: 0x0009D7D5 File Offset: 0x0009B9D5
		// (set) Token: 0x060041CA RID: 16842 RVA: 0x0009D7DD File Offset: 0x0009B9DD
		[XmlElement(Order = 60)]
		public CT_CharacterSpacing characterSpacingControl
		{
			get
			{
				return this.characterSpacingControlField;
			}
			set
			{
				this.characterSpacingControlField = value;
			}
		}

		// Token: 0x170018F7 RID: 6391
		// (get) Token: 0x060041CB RID: 16843 RVA: 0x0009D7E6 File Offset: 0x0009B9E6
		// (set) Token: 0x060041CC RID: 16844 RVA: 0x0009D7EE File Offset: 0x0009B9EE
		[XmlElement(Order = 61)]
		public CT_OnOff printTwoOnOne
		{
			get
			{
				return this.printTwoOnOneField;
			}
			set
			{
				this.printTwoOnOneField = value;
			}
		}

		// Token: 0x170018F8 RID: 6392
		// (get) Token: 0x060041CD RID: 16845 RVA: 0x0009D7F7 File Offset: 0x0009B9F7
		// (set) Token: 0x060041CE RID: 16846 RVA: 0x0009D7FF File Offset: 0x0009B9FF
		[XmlElement(Order = 62)]
		public CT_OnOff strictFirstAndLastChars
		{
			get
			{
				return this.strictFirstAndLastCharsField;
			}
			set
			{
				this.strictFirstAndLastCharsField = value;
			}
		}

		// Token: 0x170018F9 RID: 6393
		// (get) Token: 0x060041CF RID: 16847 RVA: 0x0009D808 File Offset: 0x0009BA08
		// (set) Token: 0x060041D0 RID: 16848 RVA: 0x0009D810 File Offset: 0x0009BA10
		[XmlElement(Order = 63)]
		public CT_Kinsoku noLineBreaksAfter
		{
			get
			{
				return this.noLineBreaksAfterField;
			}
			set
			{
				this.noLineBreaksAfterField = value;
			}
		}

		// Token: 0x170018FA RID: 6394
		// (get) Token: 0x060041D1 RID: 16849 RVA: 0x0009D819 File Offset: 0x0009BA19
		// (set) Token: 0x060041D2 RID: 16850 RVA: 0x0009D821 File Offset: 0x0009BA21
		[XmlElement(Order = 64)]
		public CT_Kinsoku noLineBreaksBefore
		{
			get
			{
				return this.noLineBreaksBeforeField;
			}
			set
			{
				this.noLineBreaksBeforeField = value;
			}
		}

		// Token: 0x170018FB RID: 6395
		// (get) Token: 0x060041D3 RID: 16851 RVA: 0x0009D82A File Offset: 0x0009BA2A
		// (set) Token: 0x060041D4 RID: 16852 RVA: 0x0009D832 File Offset: 0x0009BA32
		[XmlElement(Order = 65)]
		public CT_OnOff savePreviewPicture
		{
			get
			{
				return this.savePreviewPictureField;
			}
			set
			{
				this.savePreviewPictureField = value;
			}
		}

		// Token: 0x170018FC RID: 6396
		// (get) Token: 0x060041D5 RID: 16853 RVA: 0x0009D83B File Offset: 0x0009BA3B
		// (set) Token: 0x060041D6 RID: 16854 RVA: 0x0009D843 File Offset: 0x0009BA43
		[XmlElement(Order = 66)]
		public CT_OnOff doNotValidateAgainstSchema
		{
			get
			{
				return this.doNotValidateAgainstSchemaField;
			}
			set
			{
				this.doNotValidateAgainstSchemaField = value;
			}
		}

		// Token: 0x170018FD RID: 6397
		// (get) Token: 0x060041D7 RID: 16855 RVA: 0x0009D84C File Offset: 0x0009BA4C
		// (set) Token: 0x060041D8 RID: 16856 RVA: 0x0009D854 File Offset: 0x0009BA54
		[XmlElement(Order = 67)]
		public CT_OnOff saveInvalidXml
		{
			get
			{
				return this.saveInvalidXmlField;
			}
			set
			{
				this.saveInvalidXmlField = value;
			}
		}

		// Token: 0x170018FE RID: 6398
		// (get) Token: 0x060041D9 RID: 16857 RVA: 0x0009D85D File Offset: 0x0009BA5D
		// (set) Token: 0x060041DA RID: 16858 RVA: 0x0009D865 File Offset: 0x0009BA65
		[XmlElement(Order = 68)]
		public CT_OnOff ignoreMixedContent
		{
			get
			{
				return this.ignoreMixedContentField;
			}
			set
			{
				this.ignoreMixedContentField = value;
			}
		}

		// Token: 0x170018FF RID: 6399
		// (get) Token: 0x060041DB RID: 16859 RVA: 0x0009D86E File Offset: 0x0009BA6E
		// (set) Token: 0x060041DC RID: 16860 RVA: 0x0009D876 File Offset: 0x0009BA76
		[XmlElement(Order = 69)]
		public CT_OnOff alwaysShowPlaceholderText
		{
			get
			{
				return this.alwaysShowPlaceholderTextField;
			}
			set
			{
				this.alwaysShowPlaceholderTextField = value;
			}
		}

		// Token: 0x17001900 RID: 6400
		// (get) Token: 0x060041DD RID: 16861 RVA: 0x0009D87F File Offset: 0x0009BA7F
		// (set) Token: 0x060041DE RID: 16862 RVA: 0x0009D887 File Offset: 0x0009BA87
		[XmlElement(Order = 70)]
		public CT_OnOff doNotDemarcateInvalidXml
		{
			get
			{
				return this.doNotDemarcateInvalidXmlField;
			}
			set
			{
				this.doNotDemarcateInvalidXmlField = value;
			}
		}

		// Token: 0x17001901 RID: 6401
		// (get) Token: 0x060041DF RID: 16863 RVA: 0x0009D890 File Offset: 0x0009BA90
		// (set) Token: 0x060041E0 RID: 16864 RVA: 0x0009D898 File Offset: 0x0009BA98
		[XmlElement(Order = 71)]
		public CT_OnOff saveXmlDataOnly
		{
			get
			{
				return this.saveXmlDataOnlyField;
			}
			set
			{
				this.saveXmlDataOnlyField = value;
			}
		}

		// Token: 0x17001902 RID: 6402
		// (get) Token: 0x060041E1 RID: 16865 RVA: 0x0009D8A1 File Offset: 0x0009BAA1
		// (set) Token: 0x060041E2 RID: 16866 RVA: 0x0009D8A9 File Offset: 0x0009BAA9
		[XmlElement(Order = 72)]
		public CT_OnOff useXSLTWhenSaving
		{
			get
			{
				return this.useXSLTWhenSavingField;
			}
			set
			{
				this.useXSLTWhenSavingField = value;
			}
		}

		// Token: 0x17001903 RID: 6403
		// (get) Token: 0x060041E3 RID: 16867 RVA: 0x0009D8B2 File Offset: 0x0009BAB2
		// (set) Token: 0x060041E4 RID: 16868 RVA: 0x0009D8BA File Offset: 0x0009BABA
		[XmlElement(Order = 73)]
		public CT_SaveThroughXslt saveThroughXslt
		{
			get
			{
				return this.saveThroughXsltField;
			}
			set
			{
				this.saveThroughXsltField = value;
			}
		}

		// Token: 0x17001904 RID: 6404
		// (get) Token: 0x060041E5 RID: 16869 RVA: 0x0009D8C3 File Offset: 0x0009BAC3
		// (set) Token: 0x060041E6 RID: 16870 RVA: 0x0009D8CB File Offset: 0x0009BACB
		[XmlElement(Order = 74)]
		public CT_OnOff showXMLTags
		{
			get
			{
				return this.showXMLTagsField;
			}
			set
			{
				this.showXMLTagsField = value;
			}
		}

		// Token: 0x17001905 RID: 6405
		// (get) Token: 0x060041E7 RID: 16871 RVA: 0x0009D8D4 File Offset: 0x0009BAD4
		// (set) Token: 0x060041E8 RID: 16872 RVA: 0x0009D8DC File Offset: 0x0009BADC
		[XmlElement(Order = 75)]
		public CT_OnOff alwaysMergeEmptyNamespace
		{
			get
			{
				return this.alwaysMergeEmptyNamespaceField;
			}
			set
			{
				this.alwaysMergeEmptyNamespaceField = value;
			}
		}

		// Token: 0x17001906 RID: 6406
		// (get) Token: 0x060041E9 RID: 16873 RVA: 0x0009D8E5 File Offset: 0x0009BAE5
		// (set) Token: 0x060041EA RID: 16874 RVA: 0x0009D8ED File Offset: 0x0009BAED
		[XmlElement(Order = 76)]
		public CT_OnOff updateFields
		{
			get
			{
				return this.updateFieldsField;
			}
			set
			{
				this.updateFieldsField = value;
			}
		}

		// Token: 0x17001907 RID: 6407
		// (get) Token: 0x060041EB RID: 16875 RVA: 0x0009D8F6 File Offset: 0x0009BAF6
		// (set) Token: 0x060041EC RID: 16876 RVA: 0x0009D8FE File Offset: 0x0009BAFE
		[XmlArray(Order = 77)]
		[XmlArrayItem("", Namespace = "urn:schemas-microsoft-com:office:office", IsNullable = false)]
		public XmlElement[] hdrShapeDefaults
		{
			get
			{
				return this.hdrShapeDefaultsField;
			}
			set
			{
				this.hdrShapeDefaultsField = value;
			}
		}

		// Token: 0x17001908 RID: 6408
		// (get) Token: 0x060041ED RID: 16877 RVA: 0x0009D907 File Offset: 0x0009BB07
		// (set) Token: 0x060041EE RID: 16878 RVA: 0x0009D90F File Offset: 0x0009BB0F
		[XmlElement(Order = 78)]
		public CT_FtnDocProps footnotePr
		{
			get
			{
				return this.footnotePrField;
			}
			set
			{
				this.footnotePrField = value;
			}
		}

		// Token: 0x17001909 RID: 6409
		// (get) Token: 0x060041EF RID: 16879 RVA: 0x0009D918 File Offset: 0x0009BB18
		// (set) Token: 0x060041F0 RID: 16880 RVA: 0x0009D920 File Offset: 0x0009BB20
		[XmlElement(Order = 79)]
		public CT_EdnDocProps endnotePr
		{
			get
			{
				return this.endnotePrField;
			}
			set
			{
				this.endnotePrField = value;
			}
		}

		// Token: 0x1700190A RID: 6410
		// (get) Token: 0x060041F1 RID: 16881 RVA: 0x0009D929 File Offset: 0x0009BB29
		// (set) Token: 0x060041F2 RID: 16882 RVA: 0x0009D931 File Offset: 0x0009BB31
		[XmlElement(Order = 80)]
		public CT_Compat compat
		{
			get
			{
				return this.compatField;
			}
			set
			{
				this.compatField = value;
			}
		}

		// Token: 0x1700190B RID: 6411
		// (get) Token: 0x060041F3 RID: 16883 RVA: 0x0009D93A File Offset: 0x0009BB3A
		// (set) Token: 0x060041F4 RID: 16884 RVA: 0x0009D942 File Offset: 0x0009BB42
		[XmlArray(Order = 81)]
		[XmlArrayItem("docVar", IsNullable = false)]
		public List<CT_DocVar> docVars
		{
			get
			{
				return this.docVarsField;
			}
			set
			{
				this.docVarsField = value;
			}
		}

		// Token: 0x1700190C RID: 6412
		// (get) Token: 0x060041F5 RID: 16885 RVA: 0x0009D94B File Offset: 0x0009BB4B
		// (set) Token: 0x060041F6 RID: 16886 RVA: 0x0009D953 File Offset: 0x0009BB53
		[XmlElement(Order = 82)]
		public CT_DocRsids rsids
		{
			get
			{
				return this.rsidsField;
			}
			set
			{
				this.rsidsField = value;
			}
		}

		// Token: 0x1700190D RID: 6413
		// (get) Token: 0x060041F7 RID: 16887 RVA: 0x0009D95C File Offset: 0x0009BB5C
		// (set) Token: 0x060041F8 RID: 16888 RVA: 0x0009D964 File Offset: 0x0009BB64
		[XmlElement(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math", Order = 83)]
		public CT_MathPr mathPr
		{
			get
			{
				return this.mathPrField;
			}
			set
			{
				this.mathPrField = value;
			}
		}

		// Token: 0x1700190E RID: 6414
		// (get) Token: 0x060041F9 RID: 16889 RVA: 0x0009D96D File Offset: 0x0009BB6D
		// (set) Token: 0x060041FA RID: 16890 RVA: 0x0009D975 File Offset: 0x0009BB75
		[XmlElement(Order = 84)]
		public CT_OnOff uiCompat97To2003
		{
			get
			{
				return this.uiCompat97To2003Field;
			}
			set
			{
				this.uiCompat97To2003Field = value;
			}
		}

		// Token: 0x1700190F RID: 6415
		// (get) Token: 0x060041FB RID: 16891 RVA: 0x0009D97E File Offset: 0x0009BB7E
		// (set) Token: 0x060041FC RID: 16892 RVA: 0x0009D986 File Offset: 0x0009BB86
		[XmlElement("attachedSchema", Order = 85)]
		public List<CT_String> attachedSchema
		{
			get
			{
				return this.attachedSchemaField;
			}
			set
			{
				this.attachedSchemaField = value;
			}
		}

		// Token: 0x17001910 RID: 6416
		// (get) Token: 0x060041FD RID: 16893 RVA: 0x0009D98F File Offset: 0x0009BB8F
		// (set) Token: 0x060041FE RID: 16894 RVA: 0x0009D997 File Offset: 0x0009BB97
		[XmlElement(Order = 86)]
		public CT_Language themeFontLang
		{
			get
			{
				return this.themeFontLangField;
			}
			set
			{
				this.themeFontLangField = value;
			}
		}

		// Token: 0x17001911 RID: 6417
		// (get) Token: 0x060041FF RID: 16895 RVA: 0x0009D9A0 File Offset: 0x0009BBA0
		// (set) Token: 0x06004200 RID: 16896 RVA: 0x0009D9A8 File Offset: 0x0009BBA8
		[XmlElement(Order = 87)]
		public CT_ColorSchemeMapping clrSchemeMapping
		{
			get
			{
				return this.clrSchemeMappingField;
			}
			set
			{
				this.clrSchemeMappingField = value;
			}
		}

		// Token: 0x17001912 RID: 6418
		// (get) Token: 0x06004201 RID: 16897 RVA: 0x0009D9B1 File Offset: 0x0009BBB1
		// (set) Token: 0x06004202 RID: 16898 RVA: 0x0009D9B9 File Offset: 0x0009BBB9
		[XmlElement(Order = 88)]
		public CT_OnOff doNotIncludeSubdocsInStats
		{
			get
			{
				return this.doNotIncludeSubdocsInStatsField;
			}
			set
			{
				this.doNotIncludeSubdocsInStatsField = value;
			}
		}

		// Token: 0x17001913 RID: 6419
		// (get) Token: 0x06004203 RID: 16899 RVA: 0x0009D9C2 File Offset: 0x0009BBC2
		// (set) Token: 0x06004204 RID: 16900 RVA: 0x0009D9CA File Offset: 0x0009BBCA
		[XmlElement(Order = 89)]
		public CT_OnOff doNotAutoCompressPictures
		{
			get
			{
				return this.doNotAutoCompressPicturesField;
			}
			set
			{
				this.doNotAutoCompressPicturesField = value;
			}
		}

		// Token: 0x17001914 RID: 6420
		// (get) Token: 0x06004205 RID: 16901 RVA: 0x0009D9D3 File Offset: 0x0009BBD3
		// (set) Token: 0x06004206 RID: 16902 RVA: 0x0009D9DB File Offset: 0x0009BBDB
		[XmlElement(Order = 90)]
		public CT_Empty forceUpgrade
		{
			get
			{
				return this.forceUpgradeField;
			}
			set
			{
				this.forceUpgradeField = value;
			}
		}

		// Token: 0x17001915 RID: 6421
		// (get) Token: 0x06004207 RID: 16903 RVA: 0x0009D9E4 File Offset: 0x0009BBE4
		// (set) Token: 0x06004208 RID: 16904 RVA: 0x0009D9EC File Offset: 0x0009BBEC
		[XmlElement(Order = 91)]
		public CT_Captions captions
		{
			get
			{
				return this.captionsField;
			}
			set
			{
				this.captionsField = value;
			}
		}

		// Token: 0x17001916 RID: 6422
		// (get) Token: 0x06004209 RID: 16905 RVA: 0x0009D9F5 File Offset: 0x0009BBF5
		// (set) Token: 0x0600420A RID: 16906 RVA: 0x0009D9FD File Offset: 0x0009BBFD
		[XmlElement(Order = 92)]
		public CT_ReadingModeInkLockDown readModeInkLockDown
		{
			get
			{
				return this.readModeInkLockDownField;
			}
			set
			{
				this.readModeInkLockDownField = value;
			}
		}

		// Token: 0x17001917 RID: 6423
		// (get) Token: 0x0600420B RID: 16907 RVA: 0x0009DA06 File Offset: 0x0009BC06
		// (set) Token: 0x0600420C RID: 16908 RVA: 0x0009DA0E File Offset: 0x0009BC0E
		[XmlElement("smartTagType", Order = 93)]
		public List<CT_SmartTagType> smartTagType
		{
			get
			{
				return this.smartTagTypeField;
			}
			set
			{
				this.smartTagTypeField = value;
			}
		}

		// Token: 0x17001918 RID: 6424
		// (get) Token: 0x0600420D RID: 16909 RVA: 0x0009DA17 File Offset: 0x0009BC17
		// (set) Token: 0x0600420E RID: 16910 RVA: 0x0009DA1F File Offset: 0x0009BC1F
		[XmlArrayItem("schema", IsNullable = false)]
		[XmlArray(Namespace = "http://schemas.openxmlformats.org/schemaLibrary/2006/main", Order = 94)]
		public List<CT_Schema> schemaLibrary
		{
			get
			{
				return this.schemaLibraryField;
			}
			set
			{
				this.schemaLibraryField = value;
			}
		}

		// Token: 0x17001919 RID: 6425
		// (get) Token: 0x0600420F RID: 16911 RVA: 0x0009DA28 File Offset: 0x0009BC28
		// (set) Token: 0x06004210 RID: 16912 RVA: 0x0009DA30 File Offset: 0x0009BC30
		[XmlArrayItem("", Namespace = "urn:schemas-microsoft-com:office:office", IsNullable = false)]
		[XmlArray(Order = 95)]
		public XmlElement[] shapeDefaults
		{
			get
			{
				return this.shapeDefaultsField;
			}
			set
			{
				this.shapeDefaultsField = value;
			}
		}

		// Token: 0x1700191A RID: 6426
		// (get) Token: 0x06004211 RID: 16913 RVA: 0x0009DA39 File Offset: 0x0009BC39
		// (set) Token: 0x06004212 RID: 16914 RVA: 0x0009DA41 File Offset: 0x0009BC41
		[XmlElement(Order = 96)]
		public CT_OnOff doNotEmbedSmartTags
		{
			get
			{
				return this.doNotEmbedSmartTagsField;
			}
			set
			{
				this.doNotEmbedSmartTagsField = value;
			}
		}

		// Token: 0x1700191B RID: 6427
		// (get) Token: 0x06004213 RID: 16915 RVA: 0x0009DA4A File Offset: 0x0009BC4A
		// (set) Token: 0x06004214 RID: 16916 RVA: 0x0009DA52 File Offset: 0x0009BC52
		[XmlElement(Order = 97)]
		public CT_String decimalSymbol
		{
			get
			{
				return this.decimalSymbolField;
			}
			set
			{
				this.decimalSymbolField = value;
			}
		}

		// Token: 0x1700191C RID: 6428
		// (get) Token: 0x06004215 RID: 16917 RVA: 0x0009DA5B File Offset: 0x0009BC5B
		// (set) Token: 0x06004216 RID: 16918 RVA: 0x0009DA63 File Offset: 0x0009BC63
		[XmlElement(Order = 98)]
		public CT_String listSeparator
		{
			get
			{
				return this.listSeparatorField;
			}
			set
			{
				this.listSeparatorField = value;
			}
		}

		// Token: 0x06004217 RID: 16919 RVA: 0x0009DA6C File Offset: 0x0009BC6C
		public bool IsSetZoom()
		{
			return this.zoom != null;
		}

		// Token: 0x06004218 RID: 16920 RVA: 0x0009DA7A File Offset: 0x0009BC7A
		public CT_Zoom AddNewZoom()
		{
			this.zoom = new CT_Zoom();
			return this.zoom;
		}

		// Token: 0x06004219 RID: 16921 RVA: 0x0009DA8D File Offset: 0x0009BC8D
		public bool IsSetUpdateFields()
		{
			return this.updateFieldsField != null;
		}

		// Token: 0x0600421A RID: 16922 RVA: 0x0009DA9B File Offset: 0x0009BC9B
		public bool IsSetTrackRevisions()
		{
			return this.trackRevisionsField != null && this.trackRevisionsField.val;
		}

		// Token: 0x0600421B RID: 16923 RVA: 0x0009DAB2 File Offset: 0x0009BCB2
		public CT_OnOff AddNewTrackRevisions()
		{
			this.trackRevisionsField = new CT_OnOff();
			this.trackRevisionsField.val = true;
			return this.trackRevisionsField;
		}

		// Token: 0x0600421C RID: 16924 RVA: 0x0009DAD1 File Offset: 0x0009BCD1
		public void UnsetTrackRevisions()
		{
			this.trackRevisionsField = null;
		}

		// Token: 0x04002985 RID: 10629
		private CT_WriteProtection writeProtectionField;

		// Token: 0x04002986 RID: 10630
		private CT_View viewField;

		// Token: 0x04002987 RID: 10631
		private CT_Zoom zoomField;

		// Token: 0x04002988 RID: 10632
		private CT_OnOff removePersonalInformationField;

		// Token: 0x04002989 RID: 10633
		private CT_OnOff removeDateAndTimeField;

		// Token: 0x0400298A RID: 10634
		private CT_OnOff doNotDisplayPageBoundariesField;

		// Token: 0x0400298B RID: 10635
		private CT_OnOff displayBackgroundShapeField;

		// Token: 0x0400298C RID: 10636
		private CT_OnOff printPostScriptOverTextField;

		// Token: 0x0400298D RID: 10637
		private CT_OnOff printFractionalCharacterWidthField;

		// Token: 0x0400298E RID: 10638
		private CT_OnOff printFormsDataField;

		// Token: 0x0400298F RID: 10639
		private CT_OnOff embedTrueTypeFontsField;

		// Token: 0x04002990 RID: 10640
		private CT_OnOff embedSystemFontsField;

		// Token: 0x04002991 RID: 10641
		private CT_OnOff saveSubsetFontsField;

		// Token: 0x04002992 RID: 10642
		private CT_OnOff saveFormsDataField;

		// Token: 0x04002993 RID: 10643
		private CT_OnOff mirrorMarginsField;

		// Token: 0x04002994 RID: 10644
		private CT_OnOff alignBordersAndEdgesField;

		// Token: 0x04002995 RID: 10645
		private CT_OnOff bordersDoNotSurroundHeaderField;

		// Token: 0x04002996 RID: 10646
		private CT_OnOff bordersDoNotSurroundFooterField;

		// Token: 0x04002997 RID: 10647
		private CT_OnOff gutterAtTopField;

		// Token: 0x04002998 RID: 10648
		private CT_OnOff hideSpellingErrorsField;

		// Token: 0x04002999 RID: 10649
		private CT_OnOff hideGrammaticalErrorsField;

		// Token: 0x0400299A RID: 10650
		private List<CT_WritingStyle> activeWritingStyleField;

		// Token: 0x0400299B RID: 10651
		private CT_Proof proofStateField;

		// Token: 0x0400299C RID: 10652
		private CT_OnOff formsDesignField;

		// Token: 0x0400299D RID: 10653
		private CT_Rel attachedTemplateField;

		// Token: 0x0400299E RID: 10654
		private CT_OnOff linkStylesField;

		// Token: 0x0400299F RID: 10655
		private CT_ShortHexNumber stylePaneFormatFilterField;

		// Token: 0x040029A0 RID: 10656
		private CT_ShortHexNumber stylePaneSortMethodField;

		// Token: 0x040029A1 RID: 10657
		private CT_DocType documentTypeField;

		// Token: 0x040029A2 RID: 10658
		private CT_MailMerge mailMergeField;

		// Token: 0x040029A3 RID: 10659
		private CT_TrackChangesView revisionViewField;

		// Token: 0x040029A4 RID: 10660
		private CT_OnOff trackRevisionsField;

		// Token: 0x040029A5 RID: 10661
		private CT_OnOff doNotTrackMovesField;

		// Token: 0x040029A6 RID: 10662
		private CT_OnOff doNotTrackFormattingField;

		// Token: 0x040029A7 RID: 10663
		private CT_DocProtect documentProtectionField;

		// Token: 0x040029A8 RID: 10664
		private CT_OnOff autoFormatOverrideField;

		// Token: 0x040029A9 RID: 10665
		private CT_OnOff styleLockThemeField;

		// Token: 0x040029AA RID: 10666
		private CT_OnOff styleLockQFSetField;

		// Token: 0x040029AB RID: 10667
		private CT_TwipsMeasure defaultTabStopField;

		// Token: 0x040029AC RID: 10668
		private CT_OnOff autoHyphenationField;

		// Token: 0x040029AD RID: 10669
		private CT_DecimalNumber consecutiveHyphenLimitField;

		// Token: 0x040029AE RID: 10670
		private CT_TwipsMeasure hyphenationZoneField;

		// Token: 0x040029AF RID: 10671
		private CT_OnOff doNotHyphenateCapsField;

		// Token: 0x040029B0 RID: 10672
		private CT_OnOff showEnvelopeField;

		// Token: 0x040029B1 RID: 10673
		private CT_DecimalNumber summaryLengthField;

		// Token: 0x040029B2 RID: 10674
		private CT_String clickAndTypeStyleField;

		// Token: 0x040029B3 RID: 10675
		private CT_String defaultTableStyleField;

		// Token: 0x040029B4 RID: 10676
		private CT_OnOff evenAndOddHeadersField;

		// Token: 0x040029B5 RID: 10677
		private CT_OnOff bookFoldRevPrintingField;

		// Token: 0x040029B6 RID: 10678
		private CT_OnOff bookFoldPrintingField;

		// Token: 0x040029B7 RID: 10679
		private CT_DecimalNumber bookFoldPrintingSheetsField;

		// Token: 0x040029B8 RID: 10680
		private CT_TwipsMeasure drawingGridHorizontalSpacingField;

		// Token: 0x040029B9 RID: 10681
		private CT_TwipsMeasure drawingGridVerticalSpacingField;

		// Token: 0x040029BA RID: 10682
		private CT_DecimalNumber displayHorizontalDrawingGridEveryField;

		// Token: 0x040029BB RID: 10683
		private CT_DecimalNumber displayVerticalDrawingGridEveryField;

		// Token: 0x040029BC RID: 10684
		private CT_OnOff doNotUseMarginsForDrawingGridOriginField;

		// Token: 0x040029BD RID: 10685
		private CT_TwipsMeasure drawingGridHorizontalOriginField;

		// Token: 0x040029BE RID: 10686
		private CT_TwipsMeasure drawingGridVerticalOriginField;

		// Token: 0x040029BF RID: 10687
		private CT_OnOff doNotShadeFormDataField;

		// Token: 0x040029C0 RID: 10688
		private CT_OnOff noPunctuationKerningField;

		// Token: 0x040029C1 RID: 10689
		private CT_CharacterSpacing characterSpacingControlField;

		// Token: 0x040029C2 RID: 10690
		private CT_OnOff printTwoOnOneField;

		// Token: 0x040029C3 RID: 10691
		private CT_OnOff strictFirstAndLastCharsField;

		// Token: 0x040029C4 RID: 10692
		private CT_Kinsoku noLineBreaksAfterField;

		// Token: 0x040029C5 RID: 10693
		private CT_Kinsoku noLineBreaksBeforeField;

		// Token: 0x040029C6 RID: 10694
		private CT_OnOff savePreviewPictureField;

		// Token: 0x040029C7 RID: 10695
		private CT_OnOff doNotValidateAgainstSchemaField;

		// Token: 0x040029C8 RID: 10696
		private CT_OnOff saveInvalidXmlField;

		// Token: 0x040029C9 RID: 10697
		private CT_OnOff ignoreMixedContentField;

		// Token: 0x040029CA RID: 10698
		private CT_OnOff alwaysShowPlaceholderTextField;

		// Token: 0x040029CB RID: 10699
		private CT_OnOff doNotDemarcateInvalidXmlField;

		// Token: 0x040029CC RID: 10700
		private CT_OnOff saveXmlDataOnlyField;

		// Token: 0x040029CD RID: 10701
		private CT_OnOff useXSLTWhenSavingField;

		// Token: 0x040029CE RID: 10702
		private CT_SaveThroughXslt saveThroughXsltField;

		// Token: 0x040029CF RID: 10703
		private CT_OnOff showXMLTagsField;

		// Token: 0x040029D0 RID: 10704
		private CT_OnOff alwaysMergeEmptyNamespaceField;

		// Token: 0x040029D1 RID: 10705
		private CT_OnOff updateFieldsField;

		// Token: 0x040029D2 RID: 10706
		private XmlElement[] hdrShapeDefaultsField;

		// Token: 0x040029D3 RID: 10707
		private CT_FtnDocProps footnotePrField;

		// Token: 0x040029D4 RID: 10708
		private CT_EdnDocProps endnotePrField;

		// Token: 0x040029D5 RID: 10709
		private CT_Compat compatField;

		// Token: 0x040029D6 RID: 10710
		private List<CT_DocVar> docVarsField;

		// Token: 0x040029D7 RID: 10711
		private CT_DocRsids rsidsField;

		// Token: 0x040029D8 RID: 10712
		private CT_MathPr mathPrField;

		// Token: 0x040029D9 RID: 10713
		private CT_OnOff uiCompat97To2003Field;

		// Token: 0x040029DA RID: 10714
		private List<CT_String> attachedSchemaField;

		// Token: 0x040029DB RID: 10715
		private CT_Language themeFontLangField;

		// Token: 0x040029DC RID: 10716
		private CT_ColorSchemeMapping clrSchemeMappingField;

		// Token: 0x040029DD RID: 10717
		private CT_OnOff doNotIncludeSubdocsInStatsField;

		// Token: 0x040029DE RID: 10718
		private CT_OnOff doNotAutoCompressPicturesField;

		// Token: 0x040029DF RID: 10719
		private CT_Empty forceUpgradeField;

		// Token: 0x040029E0 RID: 10720
		private CT_Captions captionsField;

		// Token: 0x040029E1 RID: 10721
		private CT_ReadingModeInkLockDown readModeInkLockDownField;

		// Token: 0x040029E2 RID: 10722
		private List<CT_SmartTagType> smartTagTypeField;

		// Token: 0x040029E3 RID: 10723
		private List<CT_Schema> schemaLibraryField;

		// Token: 0x040029E4 RID: 10724
		private XmlElement[] shapeDefaultsField;

		// Token: 0x040029E5 RID: 10725
		private CT_OnOff doNotEmbedSmartTagsField;

		// Token: 0x040029E6 RID: 10726
		private CT_String decimalSymbolField;

		// Token: 0x040029E7 RID: 10727
		private CT_String listSeparatorField;
	}
}
