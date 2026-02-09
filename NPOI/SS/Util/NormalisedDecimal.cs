using System;
using System.Globalization;
using System.Text;
using NPOI.Util;

namespace NPOI.SS.Util
{
	// Token: 0x02000565 RID: 1381
	public class NormalisedDecimal
	{
		// Token: 0x06002E3B RID: 11835 RVA: 0x0009375C File Offset: 0x0009195C
		public static NormalisedDecimal Create(BigInteger frac, int binaryExponent)
		{
			int num2;
			if (binaryExponent > 49 || binaryExponent < 46)
			{
				int num = 15204352 - binaryExponent * 315653;
				num += 524288;
				num2 = -(num >> 20);
			}
			else
			{
				num2 = 0;
			}
			MutableFPNumber mutableFPNumber = new MutableFPNumber(frac, binaryExponent);
			if (num2 != 0)
			{
				mutableFPNumber.multiplyByPowerOfTen(-num2);
			}
			switch (mutableFPNumber.Get64BitNormalisedExponent())
			{
			case 44:
			case 45:
				break;
			case 46:
				if (mutableFPNumber.IsAboveMinRep())
				{
					goto IL_B5;
				}
				break;
			case 47:
			case 48:
				goto IL_B5;
			case 49:
				if (!mutableFPNumber.IsBelowMaxRep())
				{
					goto IL_88;
				}
				goto IL_B5;
			case 50:
				goto IL_88;
			default:
				throw new InvalidOperationException("Bad binary exp " + mutableFPNumber.Get64BitNormalisedExponent() + ".");
			}
			mutableFPNumber.multiplyByPowerOfTen(1);
			num2--;
			goto IL_B5;
			IL_88:
			mutableFPNumber.multiplyByPowerOfTen(-1);
			num2++;
			IL_B5:
			mutableFPNumber.Normalise64bit();
			return mutableFPNumber.CreateNormalisedDecimal(num2);
		}

		// Token: 0x06002E3C RID: 11836 RVA: 0x0009382C File Offset: 0x00091A2C
		public NormalisedDecimal RoundUnits()
		{
			long num = this._wholePart;
			if (this._fractionalPart >= 8388608)
			{
				num += 1L;
			}
			int relativeDecimalExponent = this._relativeDecimalExponent;
			if (num < 1000000000000000L)
			{
				return new NormalisedDecimal(num, 0, relativeDecimalExponent);
			}
			return new NormalisedDecimal(num / 10L, 0, relativeDecimalExponent + 1);
		}

		// Token: 0x06002E3D RID: 11837 RVA: 0x0009387C File Offset: 0x00091A7C
		public NormalisedDecimal(long wholePart, int fracPart, int decimalExponent)
		{
			this._wholePart = wholePart;
			this._fractionalPart = fracPart;
			this._relativeDecimalExponent = decimalExponent;
		}

		// Token: 0x06002E3E RID: 11838 RVA: 0x0009389C File Offset: 0x00091A9C
		public ExpandedDouble NormaliseBaseTwo()
		{
			MutableFPNumber mutableFPNumber = new MutableFPNumber(this.ComposeFrac(), 39);
			mutableFPNumber.multiplyByPowerOfTen(this._relativeDecimalExponent);
			mutableFPNumber.Normalise64bit();
			return mutableFPNumber.CreateExpandedDouble();
		}

		// Token: 0x06002E3F RID: 11839 RVA: 0x000938D0 File Offset: 0x00091AD0
		public BigInteger ComposeFrac()
		{
			long wholePart = this._wholePart;
			int fractionalPart = this._fractionalPart;
			return new BigInteger(new byte[]
			{
				(byte)(wholePart >> 56),
				(byte)(wholePart >> 48),
				(byte)(wholePart >> 40),
				(byte)(wholePart >> 32),
				(byte)(wholePart >> 24),
				(byte)(wholePart >> 16),
				(byte)(wholePart >> 8),
				(byte)wholePart,
				(byte)(fractionalPart >> 16),
				(byte)(fractionalPart >> 8),
				(byte)fractionalPart
			});
		}

		// Token: 0x06002E40 RID: 11840 RVA: 0x0009394B File Offset: 0x00091B4B
		public string GetSignificantDecimalDigits()
		{
			return this._wholePart.ToString(CultureInfo.InvariantCulture);
		}

		// Token: 0x06002E41 RID: 11841 RVA: 0x00093960 File Offset: 0x00091B60
		public string GetSignificantDecimalDigitsLastDigitRounded()
		{
			long value = this._wholePart + 5L;
			StringBuilder stringBuilder = new StringBuilder(24);
			stringBuilder.Append(value);
			stringBuilder[stringBuilder.Length - 1] = '0';
			return stringBuilder.ToString();
		}

		// Token: 0x06002E42 RID: 11842 RVA: 0x0009399D File Offset: 0x00091B9D
		public int GetDecimalExponent()
		{
			return this._relativeDecimalExponent + 14;
		}

		// Token: 0x06002E43 RID: 11843 RVA: 0x000939A8 File Offset: 0x00091BA8
		public int CompareNormalised(NormalisedDecimal other)
		{
			int num = this._relativeDecimalExponent - other._relativeDecimalExponent;
			if (num != 0)
			{
				return num;
			}
			if (this._wholePart > other._wholePart)
			{
				return 1;
			}
			if (this._wholePart < other._wholePart)
			{
				return -1;
			}
			return this._fractionalPart - other._fractionalPart;
		}

		// Token: 0x06002E44 RID: 11844 RVA: 0x000939F5 File Offset: 0x00091BF5
		public decimal GetFractionalPart()
		{
			return new decimal(this._fractionalPart) / NormalisedDecimal.BD_2_POW_24;
		}

		// Token: 0x06002E45 RID: 11845 RVA: 0x00093A0C File Offset: 0x00091C0C
		private string GetFractionalDigits()
		{
			if (this._fractionalPart == 0)
			{
				return "0";
			}
			return this.GetFractionalPart().ToString(CultureInfo.InvariantCulture).Substring(2);
		}

		// Token: 0x06002E46 RID: 11846 RVA: 0x00093A40 File Offset: 0x00091C40
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(base.GetType().Name);
			stringBuilder.Append(" [");
			string text = this._wholePart.ToString(CultureInfo.InvariantCulture);
			stringBuilder.Append(text[0]);
			stringBuilder.Append('.');
			stringBuilder.Append(text.Substring(1));
			stringBuilder.Append(' ');
			stringBuilder.Append(this.GetFractionalDigits());
			stringBuilder.Append("E");
			stringBuilder.Append(this.GetDecimalExponent());
			stringBuilder.Append("]");
			return stringBuilder.ToString();
		}

		// Token: 0x04001748 RID: 5960
		private const int EXPONENT_OFFSET = 14;

		// Token: 0x04001749 RID: 5961
		private const int LOG_BASE_10_OF_2_TIMES_2_POW_20 = 315653;

		// Token: 0x0400174A RID: 5962
		private const int C_2_POW_19 = 524288;

		// Token: 0x0400174B RID: 5963
		private const int FRAC_HALF = 8388608;

		// Token: 0x0400174C RID: 5964
		private const long MAX_REP_WHOLE_PART = 1000000000000000L;

		// Token: 0x0400174D RID: 5965
		private static readonly decimal BD_2_POW_24 = new decimal((BigInteger.One << 24).LongValue());

		// Token: 0x0400174E RID: 5966
		private int _relativeDecimalExponent;

		// Token: 0x0400174F RID: 5967
		private long _wholePart;

		// Token: 0x04001750 RID: 5968
		private int _fractionalPart;
	}
}
