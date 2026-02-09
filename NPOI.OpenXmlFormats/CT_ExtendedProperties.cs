using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats
{
	// Token: 0x0200047A RID: 1146
	[DebuggerStepThrough]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/extended-properties")]
	[XmlRoot("Properties", Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/extended-properties", IsNullable = true)]
	[DesignerCategory("code")]
	[Serializable]
	public class CT_ExtendedProperties
	{
		// Token: 0x17001045 RID: 4165
		// (get) Token: 0x06002D09 RID: 11529 RVA: 0x000766AE File Offset: 0x000748AE
		// (set) Token: 0x06002D0A RID: 11530 RVA: 0x000766B6 File Offset: 0x000748B6
		[XmlElement]
		public string Template
		{
			get
			{
				return this.templateField;
			}
			set
			{
				this.templateField = value;
			}
		}

		// Token: 0x17001046 RID: 4166
		// (get) Token: 0x06002D0B RID: 11531 RVA: 0x000766BF File Offset: 0x000748BF
		// (set) Token: 0x06002D0C RID: 11532 RVA: 0x000766C7 File Offset: 0x000748C7
		[XmlElement]
		public string Manager
		{
			get
			{
				return this.managerField;
			}
			set
			{
				this.managerField = value;
			}
		}

		// Token: 0x17001047 RID: 4167
		// (get) Token: 0x06002D0D RID: 11533 RVA: 0x000766D0 File Offset: 0x000748D0
		// (set) Token: 0x06002D0E RID: 11534 RVA: 0x000766D8 File Offset: 0x000748D8
		[XmlElement]
		public string Company
		{
			get
			{
				return this.companyField;
			}
			set
			{
				this.companyField = value;
			}
		}

		// Token: 0x17001048 RID: 4168
		// (get) Token: 0x06002D0F RID: 11535 RVA: 0x000766E1 File Offset: 0x000748E1
		// (set) Token: 0x06002D10 RID: 11536 RVA: 0x000766E9 File Offset: 0x000748E9
		[XmlElement]
		public int Pages
		{
			get
			{
				return this.pagesField;
			}
			set
			{
				this.pagesField = value;
			}
		}

		// Token: 0x17001049 RID: 4169
		// (get) Token: 0x06002D11 RID: 11537 RVA: 0x000766F2 File Offset: 0x000748F2
		// (set) Token: 0x06002D12 RID: 11538 RVA: 0x000766FA File Offset: 0x000748FA
		[XmlIgnore]
		public bool PagesSpecified
		{
			get
			{
				return this.pagesFieldSpecified;
			}
			set
			{
				this.pagesFieldSpecified = value;
			}
		}

		// Token: 0x1700104A RID: 4170
		// (get) Token: 0x06002D13 RID: 11539 RVA: 0x00076703 File Offset: 0x00074903
		// (set) Token: 0x06002D14 RID: 11540 RVA: 0x0007670B File Offset: 0x0007490B
		[XmlElement]
		public int Words
		{
			get
			{
				return this.wordsField;
			}
			set
			{
				this.wordsField = value;
			}
		}

		// Token: 0x1700104B RID: 4171
		// (get) Token: 0x06002D15 RID: 11541 RVA: 0x00076714 File Offset: 0x00074914
		// (set) Token: 0x06002D16 RID: 11542 RVA: 0x0007671C File Offset: 0x0007491C
		[XmlIgnore]
		public bool WordsSpecified
		{
			get
			{
				return this.wordsFieldSpecified;
			}
			set
			{
				this.wordsFieldSpecified = value;
			}
		}

		// Token: 0x1700104C RID: 4172
		// (get) Token: 0x06002D17 RID: 11543 RVA: 0x00076725 File Offset: 0x00074925
		// (set) Token: 0x06002D18 RID: 11544 RVA: 0x0007672D File Offset: 0x0007492D
		[XmlElement]
		public int Characters
		{
			get
			{
				return this.charactersField;
			}
			set
			{
				this.charactersField = value;
			}
		}

		// Token: 0x1700104D RID: 4173
		// (get) Token: 0x06002D19 RID: 11545 RVA: 0x00076736 File Offset: 0x00074936
		// (set) Token: 0x06002D1A RID: 11546 RVA: 0x0007673E File Offset: 0x0007493E
		[XmlIgnore]
		public bool CharactersSpecified
		{
			get
			{
				return this.charactersFieldSpecified;
			}
			set
			{
				this.charactersFieldSpecified = value;
			}
		}

		// Token: 0x1700104E RID: 4174
		// (get) Token: 0x06002D1B RID: 11547 RVA: 0x00076747 File Offset: 0x00074947
		// (set) Token: 0x06002D1C RID: 11548 RVA: 0x0007674F File Offset: 0x0007494F
		[XmlElement]
		public string PresentationFormat
		{
			get
			{
				return this.presentationFormatField;
			}
			set
			{
				this.presentationFormatField = value;
			}
		}

		// Token: 0x1700104F RID: 4175
		// (get) Token: 0x06002D1D RID: 11549 RVA: 0x00076758 File Offset: 0x00074958
		// (set) Token: 0x06002D1E RID: 11550 RVA: 0x00076760 File Offset: 0x00074960
		[XmlElement]
		public int Lines
		{
			get
			{
				return this.linesField;
			}
			set
			{
				this.linesField = value;
			}
		}

		// Token: 0x17001050 RID: 4176
		// (get) Token: 0x06002D1F RID: 11551 RVA: 0x00076769 File Offset: 0x00074969
		// (set) Token: 0x06002D20 RID: 11552 RVA: 0x00076771 File Offset: 0x00074971
		[XmlIgnore]
		public bool LinesSpecified
		{
			get
			{
				return this.linesFieldSpecified;
			}
			set
			{
				this.linesFieldSpecified = value;
			}
		}

		// Token: 0x17001051 RID: 4177
		// (get) Token: 0x06002D21 RID: 11553 RVA: 0x0007677A File Offset: 0x0007497A
		// (set) Token: 0x06002D22 RID: 11554 RVA: 0x00076782 File Offset: 0x00074982
		[XmlElement]
		public int Paragraphs
		{
			get
			{
				return this.paragraphsField;
			}
			set
			{
				this.paragraphsField = value;
			}
		}

		// Token: 0x17001052 RID: 4178
		// (get) Token: 0x06002D23 RID: 11555 RVA: 0x0007678B File Offset: 0x0007498B
		// (set) Token: 0x06002D24 RID: 11556 RVA: 0x00076793 File Offset: 0x00074993
		[XmlIgnore]
		public bool ParagraphsSpecified
		{
			get
			{
				return this.paragraphsFieldSpecified;
			}
			set
			{
				this.paragraphsFieldSpecified = value;
			}
		}

		// Token: 0x17001053 RID: 4179
		// (get) Token: 0x06002D25 RID: 11557 RVA: 0x0007679C File Offset: 0x0007499C
		// (set) Token: 0x06002D26 RID: 11558 RVA: 0x000767A4 File Offset: 0x000749A4
		[XmlElement]
		public int Slides
		{
			get
			{
				return this.slidesField;
			}
			set
			{
				this.slidesField = value;
				this.slidesFieldSpecified = true;
			}
		}

		// Token: 0x17001054 RID: 4180
		// (get) Token: 0x06002D27 RID: 11559 RVA: 0x000767B4 File Offset: 0x000749B4
		// (set) Token: 0x06002D28 RID: 11560 RVA: 0x000767BC File Offset: 0x000749BC
		[XmlIgnore]
		public bool SlidesSpecified
		{
			get
			{
				return this.slidesFieldSpecified;
			}
			set
			{
				this.slidesFieldSpecified = value;
			}
		}

		// Token: 0x17001055 RID: 4181
		// (get) Token: 0x06002D29 RID: 11561 RVA: 0x000767C5 File Offset: 0x000749C5
		// (set) Token: 0x06002D2A RID: 11562 RVA: 0x000767CD File Offset: 0x000749CD
		[XmlElement]
		public int Notes
		{
			get
			{
				return this.notesField;
			}
			set
			{
				this.notesField = value;
				this.notesFieldSpecified = true;
			}
		}

		// Token: 0x17001056 RID: 4182
		// (get) Token: 0x06002D2B RID: 11563 RVA: 0x000767DD File Offset: 0x000749DD
		// (set) Token: 0x06002D2C RID: 11564 RVA: 0x000767E5 File Offset: 0x000749E5
		[XmlIgnore]
		public bool NotesSpecified
		{
			get
			{
				return this.notesFieldSpecified;
			}
			set
			{
				this.notesFieldSpecified = value;
			}
		}

		// Token: 0x17001057 RID: 4183
		// (get) Token: 0x06002D2D RID: 11565 RVA: 0x000767EE File Offset: 0x000749EE
		// (set) Token: 0x06002D2E RID: 11566 RVA: 0x000767F6 File Offset: 0x000749F6
		[XmlElement]
		public int TotalTime
		{
			get
			{
				return this.totalTimeField;
			}
			set
			{
				this.totalTimeField = value;
			}
		}

		// Token: 0x17001058 RID: 4184
		// (get) Token: 0x06002D2F RID: 11567 RVA: 0x000767FF File Offset: 0x000749FF
		// (set) Token: 0x06002D30 RID: 11568 RVA: 0x00076807 File Offset: 0x00074A07
		[XmlIgnore]
		public bool TotalTimeSpecified
		{
			get
			{
				return this.totalTimeFieldSpecified;
			}
			set
			{
				this.totalTimeFieldSpecified = value;
			}
		}

		// Token: 0x17001059 RID: 4185
		// (get) Token: 0x06002D31 RID: 11569 RVA: 0x00076810 File Offset: 0x00074A10
		// (set) Token: 0x06002D32 RID: 11570 RVA: 0x00076818 File Offset: 0x00074A18
		[XmlElement]
		public int HiddenSlides
		{
			get
			{
				return this.hiddenSlidesField;
			}
			set
			{
				this.hiddenSlidesField = value;
				this.hiddenSlidesFieldSpecified = true;
			}
		}

		// Token: 0x1700105A RID: 4186
		// (get) Token: 0x06002D33 RID: 11571 RVA: 0x00076828 File Offset: 0x00074A28
		// (set) Token: 0x06002D34 RID: 11572 RVA: 0x00076830 File Offset: 0x00074A30
		[XmlIgnore]
		public bool HiddenSlidesSpecified
		{
			get
			{
				return this.hiddenSlidesFieldSpecified;
			}
			set
			{
				this.hiddenSlidesFieldSpecified = value;
			}
		}

		// Token: 0x1700105B RID: 4187
		// (get) Token: 0x06002D35 RID: 11573 RVA: 0x00076839 File Offset: 0x00074A39
		// (set) Token: 0x06002D36 RID: 11574 RVA: 0x00076841 File Offset: 0x00074A41
		[XmlElement]
		public int MMClips
		{
			get
			{
				return this.mMClipsField;
			}
			set
			{
				this.mMClipsField = value;
				this.mMClipsFieldSpecified = true;
			}
		}

		// Token: 0x1700105C RID: 4188
		// (get) Token: 0x06002D37 RID: 11575 RVA: 0x00076851 File Offset: 0x00074A51
		// (set) Token: 0x06002D38 RID: 11576 RVA: 0x00076859 File Offset: 0x00074A59
		[XmlIgnore]
		public bool MMClipsSpecified
		{
			get
			{
				return this.mMClipsFieldSpecified;
			}
			set
			{
				this.mMClipsFieldSpecified = value;
			}
		}

		// Token: 0x1700105D RID: 4189
		// (get) Token: 0x06002D39 RID: 11577 RVA: 0x00076862 File Offset: 0x00074A62
		// (set) Token: 0x06002D3A RID: 11578 RVA: 0x0007686A File Offset: 0x00074A6A
		[XmlElement]
		public bool ScaleCrop
		{
			get
			{
				return this.scaleCropField;
			}
			set
			{
				this.scaleCropField = value;
				this.scaleCropFieldSpecified = true;
			}
		}

		// Token: 0x1700105E RID: 4190
		// (get) Token: 0x06002D3B RID: 11579 RVA: 0x0007687A File Offset: 0x00074A7A
		// (set) Token: 0x06002D3C RID: 11580 RVA: 0x00076882 File Offset: 0x00074A82
		[XmlIgnore]
		public bool ScaleCropSpecified
		{
			get
			{
				return this.scaleCropFieldSpecified;
			}
			set
			{
				this.scaleCropFieldSpecified = value;
			}
		}

		// Token: 0x1700105F RID: 4191
		// (get) Token: 0x06002D3D RID: 11581 RVA: 0x0007688B File Offset: 0x00074A8B
		// (set) Token: 0x06002D3E RID: 11582 RVA: 0x00076893 File Offset: 0x00074A93
		[XmlElement]
		public CT_VectorVariant HeadingPairs
		{
			get
			{
				return this.headingPairsField;
			}
			set
			{
				this.headingPairsField = value;
			}
		}

		// Token: 0x17001060 RID: 4192
		// (get) Token: 0x06002D3F RID: 11583 RVA: 0x0007689C File Offset: 0x00074A9C
		// (set) Token: 0x06002D40 RID: 11584 RVA: 0x000768A4 File Offset: 0x00074AA4
		[XmlElement]
		public CT_VectorLpstr TitlesOfParts
		{
			get
			{
				return this.titlesOfPartsField;
			}
			set
			{
				this.titlesOfPartsField = value;
			}
		}

		// Token: 0x17001061 RID: 4193
		// (get) Token: 0x06002D41 RID: 11585 RVA: 0x000768AD File Offset: 0x00074AAD
		// (set) Token: 0x06002D42 RID: 11586 RVA: 0x000768B5 File Offset: 0x00074AB5
		[XmlElement]
		public bool LinksUpToDate
		{
			get
			{
				return this.linksUpToDateField;
			}
			set
			{
				this.linksUpToDateField = value;
				this.linksUpToDateFieldSpecified = true;
			}
		}

		// Token: 0x17001062 RID: 4194
		// (get) Token: 0x06002D43 RID: 11587 RVA: 0x000768C5 File Offset: 0x00074AC5
		// (set) Token: 0x06002D44 RID: 11588 RVA: 0x000768CD File Offset: 0x00074ACD
		[XmlIgnore]
		public bool LinksUpToDateSpecified
		{
			get
			{
				return this.linksUpToDateFieldSpecified;
			}
			set
			{
				this.linksUpToDateFieldSpecified = value;
			}
		}

		// Token: 0x17001063 RID: 4195
		// (get) Token: 0x06002D45 RID: 11589 RVA: 0x000768D6 File Offset: 0x00074AD6
		// (set) Token: 0x06002D46 RID: 11590 RVA: 0x000768DE File Offset: 0x00074ADE
		[XmlElement]
		public int CharactersWithSpaces
		{
			get
			{
				return this.charactersWithSpacesField;
			}
			set
			{
				this.charactersWithSpacesField = value;
			}
		}

		// Token: 0x17001064 RID: 4196
		// (get) Token: 0x06002D47 RID: 11591 RVA: 0x000768E7 File Offset: 0x00074AE7
		// (set) Token: 0x06002D48 RID: 11592 RVA: 0x000768EF File Offset: 0x00074AEF
		[XmlIgnore]
		public bool CharactersWithSpacesSpecified
		{
			get
			{
				return this.charactersWithSpacesFieldSpecified;
			}
			set
			{
				this.charactersWithSpacesFieldSpecified = value;
			}
		}

		// Token: 0x17001065 RID: 4197
		// (get) Token: 0x06002D49 RID: 11593 RVA: 0x000768F8 File Offset: 0x00074AF8
		// (set) Token: 0x06002D4A RID: 11594 RVA: 0x00076900 File Offset: 0x00074B00
		[XmlElement]
		public bool SharedDoc
		{
			get
			{
				return this.sharedDocField;
			}
			set
			{
				this.sharedDocField = value;
				this.sharedDocFieldSpecified = true;
			}
		}

		// Token: 0x17001066 RID: 4198
		// (get) Token: 0x06002D4B RID: 11595 RVA: 0x00076910 File Offset: 0x00074B10
		// (set) Token: 0x06002D4C RID: 11596 RVA: 0x00076918 File Offset: 0x00074B18
		[XmlIgnore]
		public bool SharedDocSpecified
		{
			get
			{
				return this.sharedDocFieldSpecified;
			}
			set
			{
				this.sharedDocFieldSpecified = value;
			}
		}

		// Token: 0x17001067 RID: 4199
		// (get) Token: 0x06002D4D RID: 11597 RVA: 0x00076921 File Offset: 0x00074B21
		// (set) Token: 0x06002D4E RID: 11598 RVA: 0x00076929 File Offset: 0x00074B29
		[XmlElement]
		public string HyperlinkBase
		{
			get
			{
				return this.hyperlinkBaseField;
			}
			set
			{
				this.hyperlinkBaseField = value;
			}
		}

		// Token: 0x17001068 RID: 4200
		// (get) Token: 0x06002D4F RID: 11599 RVA: 0x00076932 File Offset: 0x00074B32
		// (set) Token: 0x06002D50 RID: 11600 RVA: 0x0007693A File Offset: 0x00074B3A
		public CT_VectorVariant HLinks
		{
			get
			{
				return this.hLinksField;
			}
			set
			{
				this.hLinksField = value;
			}
		}

		// Token: 0x17001069 RID: 4201
		// (get) Token: 0x06002D51 RID: 11601 RVA: 0x00076943 File Offset: 0x00074B43
		// (set) Token: 0x06002D52 RID: 11602 RVA: 0x0007694B File Offset: 0x00074B4B
		[XmlElement]
		public bool HyperlinksChanged
		{
			get
			{
				return this.hyperlinksChangedField;
			}
			set
			{
				this.hyperlinksChangedField = value;
				this.hyperlinksChangedFieldSpecified = true;
			}
		}

		// Token: 0x1700106A RID: 4202
		// (get) Token: 0x06002D53 RID: 11603 RVA: 0x0007695B File Offset: 0x00074B5B
		// (set) Token: 0x06002D54 RID: 11604 RVA: 0x00076963 File Offset: 0x00074B63
		[XmlIgnore]
		public bool HyperlinksChangedSpecified
		{
			get
			{
				return this.hyperlinksChangedFieldSpecified;
			}
			set
			{
				this.hyperlinksChangedFieldSpecified = value;
			}
		}

		// Token: 0x1700106B RID: 4203
		// (get) Token: 0x06002D55 RID: 11605 RVA: 0x0007696C File Offset: 0x00074B6C
		// (set) Token: 0x06002D56 RID: 11606 RVA: 0x00076974 File Offset: 0x00074B74
		[XmlElement]
		public CT_DigSigBlob DigSig
		{
			get
			{
				return this.digSigField;
			}
			set
			{
				this.digSigField = value;
			}
		}

		// Token: 0x1700106C RID: 4204
		// (get) Token: 0x06002D57 RID: 11607 RVA: 0x0007697D File Offset: 0x00074B7D
		// (set) Token: 0x06002D58 RID: 11608 RVA: 0x00076985 File Offset: 0x00074B85
		[XmlElement]
		public string Application
		{
			get
			{
				return this.applicationField;
			}
			set
			{
				this.applicationField = value;
			}
		}

		// Token: 0x1700106D RID: 4205
		// (get) Token: 0x06002D59 RID: 11609 RVA: 0x0007698E File Offset: 0x00074B8E
		// (set) Token: 0x06002D5A RID: 11610 RVA: 0x00076996 File Offset: 0x00074B96
		[XmlElement]
		public string AppVersion
		{
			get
			{
				return this.appVersionField;
			}
			set
			{
				this.appVersionField = value;
			}
		}

		// Token: 0x1700106E RID: 4206
		// (get) Token: 0x06002D5B RID: 11611 RVA: 0x0007699F File Offset: 0x00074B9F
		// (set) Token: 0x06002D5C RID: 11612 RVA: 0x000769A7 File Offset: 0x00074BA7
		[XmlElement]
		public int DocSecurity
		{
			get
			{
				return this.docSecurityField;
			}
			set
			{
				this.docSecurityField = value;
			}
		}

		// Token: 0x1700106F RID: 4207
		// (get) Token: 0x06002D5D RID: 11613 RVA: 0x000769B0 File Offset: 0x00074BB0
		// (set) Token: 0x06002D5E RID: 11614 RVA: 0x000769B8 File Offset: 0x00074BB8
		[XmlIgnore]
		public bool DocSecuritySpecified
		{
			get
			{
				return this.docSecurityFieldSpecified;
			}
			set
			{
				this.docSecurityFieldSpecified = value;
			}
		}

		// Token: 0x06002D5F RID: 11615 RVA: 0x000769C4 File Offset: 0x00074BC4
		public CT_ExtendedProperties Copy()
		{
			return new CT_ExtendedProperties
			{
				applicationField = this.applicationField,
				appVersionField = this.appVersionField,
				charactersField = this.charactersField,
				charactersWithSpacesField = this.charactersWithSpacesField,
				companyField = this.companyField,
				digSigField = this.digSigField,
				docSecurityField = this.docSecurityField,
				headingPairsField = this.headingPairsField,
				hiddenSlidesField = this.hiddenSlidesField,
				hLinksField = this.hLinksField,
				hyperlinkBaseField = this.hyperlinkBaseField,
				hyperlinksChangedField = this.hyperlinksChangedField,
				hyperlinksChangedFieldSpecified = this.hyperlinksChangedFieldSpecified,
				linesField = this.linesField,
				linksUpToDateFieldSpecified = this.linksUpToDateFieldSpecified,
				linksUpToDateField = this.linksUpToDateField,
				managerField = this.managerField,
				mMClipsField = this.mMClipsField,
				mMClipsFieldSpecified = this.mMClipsFieldSpecified,
				notesField = this.notesField,
				notesFieldSpecified = this.notesFieldSpecified,
				pagesField = this.pagesField,
				pagesFieldSpecified = this.pagesFieldSpecified,
				paragraphsField = this.paragraphsField,
				paragraphsFieldSpecified = this.paragraphsFieldSpecified,
				presentationFormatField = this.presentationFormatField,
				scaleCropField = this.scaleCropField,
				scaleCropFieldSpecified = this.scaleCropFieldSpecified,
				sharedDocField = this.sharedDocField,
				sharedDocFieldSpecified = this.sharedDocFieldSpecified,
				slidesField = this.slidesField,
				templateField = this.templateField,
				titlesOfPartsField = this.titlesOfPartsField,
				totalTimeField = this.totalTimeField,
				totalTimeFieldSpecified = this.totalTimeFieldSpecified,
				wordsField = this.wordsField
			};
		}

		// Token: 0x06002D60 RID: 11616 RVA: 0x00076B88 File Offset: 0x00074D88
		public CT_VectorVariant GetHeadingPairs()
		{
			throw new NotImplementedException();
		}

		// Token: 0x06002D61 RID: 11617 RVA: 0x00076B8F File Offset: 0x00074D8F
		public bool IsSetHiddenSlides()
		{
			return this.hiddenSlidesFieldSpecified;
		}

		// Token: 0x06002D62 RID: 11618 RVA: 0x00076B97 File Offset: 0x00074D97
		public bool IsSetHLinks()
		{
			return this.hLinksField != null;
		}

		// Token: 0x06002D63 RID: 11619 RVA: 0x00076BA5 File Offset: 0x00074DA5
		public bool IsSetHyperlinksChanged()
		{
			return this.hyperlinksChangedFieldSpecified;
		}

		// Token: 0x06002D64 RID: 11620 RVA: 0x00076BAD File Offset: 0x00074DAD
		public bool IsSetLinksUpToDate()
		{
			return this.linksUpToDateFieldSpecified;
		}

		// Token: 0x06002D65 RID: 11621 RVA: 0x00076BB5 File Offset: 0x00074DB5
		public bool IsSetMMClips()
		{
			return this.mMClipsFieldSpecified;
		}

		// Token: 0x06002D66 RID: 11622 RVA: 0x00076BBD File Offset: 0x00074DBD
		public bool IsSetNotes()
		{
			return this.notesFieldSpecified;
		}

		// Token: 0x06002D67 RID: 11623 RVA: 0x00076BC5 File Offset: 0x00074DC5
		public bool IsSetScaleCrop()
		{
			return this.scaleCropFieldSpecified;
		}

		// Token: 0x06002D68 RID: 11624 RVA: 0x00076BCD File Offset: 0x00074DCD
		public bool IsSetSharedDoc()
		{
			return this.sharedDocFieldSpecified;
		}

		// Token: 0x06002D69 RID: 11625 RVA: 0x00076BD5 File Offset: 0x00074DD5
		public bool IsSetSlides()
		{
			return this.slidesFieldSpecified;
		}

		// Token: 0x06002D6A RID: 11626 RVA: 0x00076BDD File Offset: 0x00074DDD
		public bool IsSetHyperlinkBase()
		{
			throw new NotImplementedException();
		}

		// Token: 0x06002D6B RID: 11627 RVA: 0x00076BE4 File Offset: 0x00074DE4
		public bool IsSetTotalTime()
		{
			return this.totalTimeFieldSpecified;
		}

		// Token: 0x06002D6C RID: 11628 RVA: 0x00076BEC File Offset: 0x00074DEC
		public bool IsSetParagraphs()
		{
			return this.paragraphsFieldSpecified;
		}

		// Token: 0x06002D6D RID: 11629 RVA: 0x00076BF4 File Offset: 0x00074DF4
		public bool IsSetLines()
		{
			return this.linesFieldSpecified;
		}

		// Token: 0x06002D6E RID: 11630 RVA: 0x00076BFC File Offset: 0x00074DFC
		public bool IsSetTemplate()
		{
			return this.templateField != null;
		}

		// Token: 0x06002D6F RID: 11631 RVA: 0x00076C0A File Offset: 0x00074E0A
		public bool IsSetManager()
		{
			return this.managerField != null;
		}

		// Token: 0x06002D70 RID: 11632 RVA: 0x00076C18 File Offset: 0x00074E18
		public bool IsSetCompany()
		{
			return this.companyField != null;
		}

		// Token: 0x06002D71 RID: 11633 RVA: 0x00076C26 File Offset: 0x00074E26
		public bool IsSetPresentationFormat()
		{
			return this.presentationFormatField != null;
		}

		// Token: 0x06002D72 RID: 11634 RVA: 0x00076C34 File Offset: 0x00074E34
		public bool IsSetApplication()
		{
			return this.applicationField != null;
		}

		// Token: 0x06002D73 RID: 11635 RVA: 0x00076C42 File Offset: 0x00074E42
		public bool IsSetAppVersion()
		{
			return this.appVersionField != null;
		}

		// Token: 0x06002D74 RID: 11636 RVA: 0x00076C50 File Offset: 0x00074E50
		public bool IsSetWords()
		{
			return this.wordsFieldSpecified;
		}

		// Token: 0x06002D75 RID: 11637 RVA: 0x00076C58 File Offset: 0x00074E58
		public bool IsSetPages()
		{
			return this.pagesFieldSpecified;
		}

		// Token: 0x06002D76 RID: 11638 RVA: 0x00076C60 File Offset: 0x00074E60
		public bool IsSetCharacters()
		{
			return this.charactersFieldSpecified;
		}

		// Token: 0x06002D77 RID: 11639 RVA: 0x00076C68 File Offset: 0x00074E68
		public bool IsSetCharactersWithSpaces()
		{
			return this.charactersWithSpacesFieldSpecified;
		}

		// Token: 0x04001CB8 RID: 7352
		private string templateField;

		// Token: 0x04001CB9 RID: 7353
		private string managerField;

		// Token: 0x04001CBA RID: 7354
		private string companyField;

		// Token: 0x04001CBB RID: 7355
		private int pagesField;

		// Token: 0x04001CBC RID: 7356
		private bool pagesFieldSpecified;

		// Token: 0x04001CBD RID: 7357
		private int wordsField;

		// Token: 0x04001CBE RID: 7358
		private bool wordsFieldSpecified;

		// Token: 0x04001CBF RID: 7359
		private int charactersField;

		// Token: 0x04001CC0 RID: 7360
		private bool charactersFieldSpecified;

		// Token: 0x04001CC1 RID: 7361
		private string presentationFormatField;

		// Token: 0x04001CC2 RID: 7362
		private int linesField;

		// Token: 0x04001CC3 RID: 7363
		private bool linesFieldSpecified;

		// Token: 0x04001CC4 RID: 7364
		private int paragraphsField;

		// Token: 0x04001CC5 RID: 7365
		private bool paragraphsFieldSpecified;

		// Token: 0x04001CC6 RID: 7366
		private int slidesField;

		// Token: 0x04001CC7 RID: 7367
		private bool slidesFieldSpecified;

		// Token: 0x04001CC8 RID: 7368
		private int notesField;

		// Token: 0x04001CC9 RID: 7369
		private bool notesFieldSpecified;

		// Token: 0x04001CCA RID: 7370
		private int totalTimeField;

		// Token: 0x04001CCB RID: 7371
		private bool totalTimeFieldSpecified;

		// Token: 0x04001CCC RID: 7372
		private int hiddenSlidesField;

		// Token: 0x04001CCD RID: 7373
		private bool hiddenSlidesFieldSpecified;

		// Token: 0x04001CCE RID: 7374
		private int mMClipsField;

		// Token: 0x04001CCF RID: 7375
		private bool mMClipsFieldSpecified;

		// Token: 0x04001CD0 RID: 7376
		private bool scaleCropField;

		// Token: 0x04001CD1 RID: 7377
		private bool scaleCropFieldSpecified;

		// Token: 0x04001CD2 RID: 7378
		private CT_VectorVariant headingPairsField;

		// Token: 0x04001CD3 RID: 7379
		private CT_VectorLpstr titlesOfPartsField;

		// Token: 0x04001CD4 RID: 7380
		private bool linksUpToDateField;

		// Token: 0x04001CD5 RID: 7381
		private bool linksUpToDateFieldSpecified;

		// Token: 0x04001CD6 RID: 7382
		private int charactersWithSpacesField;

		// Token: 0x04001CD7 RID: 7383
		private bool charactersWithSpacesFieldSpecified;

		// Token: 0x04001CD8 RID: 7384
		private bool sharedDocField;

		// Token: 0x04001CD9 RID: 7385
		private bool sharedDocFieldSpecified;

		// Token: 0x04001CDA RID: 7386
		private string hyperlinkBaseField;

		// Token: 0x04001CDB RID: 7387
		private CT_VectorVariant hLinksField;

		// Token: 0x04001CDC RID: 7388
		private bool hyperlinksChangedField;

		// Token: 0x04001CDD RID: 7389
		private bool hyperlinksChangedFieldSpecified;

		// Token: 0x04001CDE RID: 7390
		private CT_DigSigBlob digSigField;

		// Token: 0x04001CDF RID: 7391
		private string applicationField;

		// Token: 0x04001CE0 RID: 7392
		private string appVersionField;

		// Token: 0x04001CE1 RID: 7393
		private int docSecurityField;

		// Token: 0x04001CE2 RID: 7394
		private bool docSecurityFieldSpecified;
	}
}
