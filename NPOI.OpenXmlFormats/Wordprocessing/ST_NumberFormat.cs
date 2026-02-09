using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x0200030C RID: 780
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public enum ST_NumberFormat
	{
		// Token: 0x04001215 RID: 4629
		[XmlEnum("decimal")]
		@decimal,
		// Token: 0x04001216 RID: 4630
		upperRoman,
		// Token: 0x04001217 RID: 4631
		lowerRoman,
		// Token: 0x04001218 RID: 4632
		upperLetter,
		// Token: 0x04001219 RID: 4633
		lowerLetter,
		// Token: 0x0400121A RID: 4634
		ordinal,
		// Token: 0x0400121B RID: 4635
		cardinalText,
		// Token: 0x0400121C RID: 4636
		ordinalText,
		// Token: 0x0400121D RID: 4637
		hex,
		// Token: 0x0400121E RID: 4638
		chicago,
		// Token: 0x0400121F RID: 4639
		ideographDigital,
		// Token: 0x04001220 RID: 4640
		japaneseCounting,
		// Token: 0x04001221 RID: 4641
		aiueo,
		// Token: 0x04001222 RID: 4642
		iroha,
		// Token: 0x04001223 RID: 4643
		decimalFullWidth,
		// Token: 0x04001224 RID: 4644
		decimalHalfWidth,
		// Token: 0x04001225 RID: 4645
		japaneseLegal,
		// Token: 0x04001226 RID: 4646
		japaneseDigitalTenThousand,
		// Token: 0x04001227 RID: 4647
		decimalEnclosedCircle,
		// Token: 0x04001228 RID: 4648
		decimalFullWidth2,
		// Token: 0x04001229 RID: 4649
		aiueoFullWidth,
		// Token: 0x0400122A RID: 4650
		irohaFullWidth,
		// Token: 0x0400122B RID: 4651
		decimalZero,
		// Token: 0x0400122C RID: 4652
		bullet,
		// Token: 0x0400122D RID: 4653
		ganada,
		// Token: 0x0400122E RID: 4654
		chosung,
		// Token: 0x0400122F RID: 4655
		decimalEnclosedFullstop,
		// Token: 0x04001230 RID: 4656
		decimalEnclosedParen,
		// Token: 0x04001231 RID: 4657
		decimalEnclosedCircleChinese,
		// Token: 0x04001232 RID: 4658
		ideographEnclosedCircle,
		// Token: 0x04001233 RID: 4659
		ideographTraditional,
		// Token: 0x04001234 RID: 4660
		ideographZodiac,
		// Token: 0x04001235 RID: 4661
		ideographZodiacTraditional,
		// Token: 0x04001236 RID: 4662
		taiwaneseCounting,
		// Token: 0x04001237 RID: 4663
		ideographLegalTraditional,
		// Token: 0x04001238 RID: 4664
		taiwaneseCountingThousand,
		// Token: 0x04001239 RID: 4665
		taiwaneseDigital,
		// Token: 0x0400123A RID: 4666
		chineseCounting,
		// Token: 0x0400123B RID: 4667
		chineseLegalSimplified,
		// Token: 0x0400123C RID: 4668
		chineseCountingThousand,
		// Token: 0x0400123D RID: 4669
		koreanDigital,
		// Token: 0x0400123E RID: 4670
		koreanCounting,
		// Token: 0x0400123F RID: 4671
		koreanLegal,
		// Token: 0x04001240 RID: 4672
		koreanDigital2,
		// Token: 0x04001241 RID: 4673
		vietnameseCounting,
		// Token: 0x04001242 RID: 4674
		russianLower,
		// Token: 0x04001243 RID: 4675
		russianUpper,
		// Token: 0x04001244 RID: 4676
		none,
		// Token: 0x04001245 RID: 4677
		numberInDash,
		// Token: 0x04001246 RID: 4678
		hebrew1,
		// Token: 0x04001247 RID: 4679
		hebrew2,
		// Token: 0x04001248 RID: 4680
		arabicAlpha,
		// Token: 0x04001249 RID: 4681
		arabicAbjad,
		// Token: 0x0400124A RID: 4682
		hindiVowels,
		// Token: 0x0400124B RID: 4683
		hindiConsonants,
		// Token: 0x0400124C RID: 4684
		hindiNumbers,
		// Token: 0x0400124D RID: 4685
		hindiCounting,
		// Token: 0x0400124E RID: 4686
		thaiLetters,
		// Token: 0x0400124F RID: 4687
		thaiNumbers,
		// Token: 0x04001250 RID: 4688
		thaiCounting
	}
}
