using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using NPOI.SS.Util;
using NPOI.Util;

namespace NPOI.SS.Format
{
	// Token: 0x0200022D RID: 557
	public class CellNumberFormatter : CellFormatter
	{
		// Token: 0x06001423 RID: 5155 RVA: 0x0004951C File Offset: 0x0004771C
		public CellNumberFormatter(string format) : base(format)
		{
			this.scale = 1.0;
			this.specials = new List<CellNumberFormatter.Special>();
			CellNumberFormatter.NumPartHandler partHandler = new CellNumberFormatter.NumPartHandler(this);
			StringBuilder stringBuilder = CellFormatPart.ParseFormat(format, CellFormatType.NUMBER, partHandler);
			stringBuilder.ToString();
			if ((this.decimalPoint != null || this.exponent != null) && this.slash != null)
			{
				this.slash = null;
				this.numerator = null;
			}
			this.interpretCommas(stringBuilder);
			int num;
			if (this.decimalPoint == null)
			{
				num = 0;
			}
			else
			{
				num = this.interpretPrecision();
				if (num == 0)
				{
					this.specials.Remove(this.decimalPoint);
					this.decimalPoint = null;
				}
			}
			if (num == 0)
			{
				this.fractionalSpecials = CellNumberFormatter.EmptySpecialList;
			}
			else
			{
				int num2 = this.specials.IndexOf(this.decimalPoint) + 1;
				this.fractionalSpecials = this.specials.GetRange(num2, this.fractionalEnd() - num2);
			}
			if (this.exponent == null)
			{
				this.exponentSpecials = CellNumberFormatter.EmptySpecialList;
			}
			else
			{
				int num3 = this.specials.IndexOf(this.exponent);
				this.exponentSpecials = this.specialsFor(num3, 2);
				this.exponentDigitSpecials = this.specialsFor(num3 + 2);
			}
			if (this.slash == null)
			{
				this.numeratorSpecials = CellNumberFormatter.EmptySpecialList;
				this.denominatorSpecials = CellNumberFormatter.EmptySpecialList;
			}
			else
			{
				if (this.numerator == null)
				{
					this.numeratorSpecials = CellNumberFormatter.EmptySpecialList;
				}
				else
				{
					this.numeratorSpecials = this.specialsFor(this.specials.IndexOf(this.numerator));
				}
				this.denominatorSpecials = this.specialsFor(this.specials.IndexOf(this.slash) + 1);
				if (this.denominatorSpecials.Count == 0)
				{
					this.numeratorSpecials = CellNumberFormatter.EmptySpecialList;
				}
				else
				{
					this.maxDenominator = CellNumberFormatter.maxValue(this.denominatorSpecials);
					this.numeratorFmt = CellNumberFormatter.SingleNumberFormat(this.numeratorSpecials);
					this.denominatorFmt = CellNumberFormatter.SingleNumberFormat(this.denominatorSpecials);
				}
			}
			this.integerSpecials = this.specials.GetRange(0, this.integerEnd());
			if (this.exponent == null)
			{
				StringBuilder stringBuilder2 = new StringBuilder();
				int repeatCount = this.calculateintPartWidth();
				stringBuilder2.Append('0', repeatCount).Append('.').Append('0', num);
				this.printfFmt = stringBuilder2.ToString();
			}
			else
			{
				StringBuilder stringBuilder3 = new StringBuilder();
				bool flag = true;
				List<CellNumberFormatter.Special> list = this.integerSpecials;
				if (this.integerSpecials.Count == 1)
				{
					stringBuilder3.Append("0");
					flag = false;
				}
				else
				{
					foreach (CellNumberFormatter.Special s in list)
					{
						if (CellNumberFormatter.IsDigitFmt(s))
						{
							stringBuilder3.Append(flag ? '#' : '0');
							flag = false;
						}
					}
				}
				if (this.fractionalSpecials.Count > 0)
				{
					stringBuilder3.Append('.');
					foreach (CellNumberFormatter.Special s2 in this.fractionalSpecials)
					{
						if (CellNumberFormatter.IsDigitFmt(s2))
						{
							if (!flag)
							{
								stringBuilder3.Append('0');
							}
							flag = false;
						}
					}
				}
				stringBuilder3.Append('E');
				CellNumberFormatter.placeZeros(stringBuilder3, this.exponentSpecials.GetRange(2, this.exponentSpecials.Count - 2));
				this.decimalFmt = new DecimalFormat(stringBuilder3.ToString());
			}
			if (this.exponent != null)
			{
				this.scale = 1.0;
			}
			this.desc = stringBuilder.ToString();
		}

		// Token: 0x06001424 RID: 5156 RVA: 0x000498C0 File Offset: 0x00047AC0
		private static void placeZeros(StringBuilder sb, List<CellNumberFormatter.Special> specials)
		{
			foreach (CellNumberFormatter.Special s in specials)
			{
				if (CellNumberFormatter.IsDigitFmt(s))
				{
					sb.Append('0');
				}
			}
		}

		// Token: 0x06001425 RID: 5157 RVA: 0x00049918 File Offset: 0x00047B18
		private static CellNumberFormatter.Special firstDigit(List<CellNumberFormatter.Special> specials)
		{
			foreach (CellNumberFormatter.Special special in specials)
			{
				if (CellNumberFormatter.IsDigitFmt(special))
				{
					return special;
				}
			}
			return null;
		}

		// Token: 0x06001426 RID: 5158 RVA: 0x00049970 File Offset: 0x00047B70
		private static CellNumberFormatter.StringMod insertMod(CellNumberFormatter.Special special, string toAdd, int where)
		{
			return new CellNumberFormatter.StringMod(special, toAdd, where);
		}

		// Token: 0x06001427 RID: 5159 RVA: 0x0004997A File Offset: 0x00047B7A
		private static CellNumberFormatter.StringMod deleteMod(CellNumberFormatter.Special start, bool startInclusive, CellNumberFormatter.Special end, bool endInclusive)
		{
			return new CellNumberFormatter.StringMod(start, startInclusive, end, endInclusive);
		}

		// Token: 0x06001428 RID: 5160 RVA: 0x00049985 File Offset: 0x00047B85
		private static CellNumberFormatter.StringMod ReplaceMod(CellNumberFormatter.Special start, bool startInclusive, CellNumberFormatter.Special end, bool endInclusive, char withChar)
		{
			return new CellNumberFormatter.StringMod(start, startInclusive, end, endInclusive, withChar);
		}

		// Token: 0x06001429 RID: 5161 RVA: 0x00049992 File Offset: 0x00047B92
		private static string SingleNumberFormat(List<CellNumberFormatter.Special> numSpecials)
		{
			return "D" + numSpecials.Count;
		}

		// Token: 0x0600142A RID: 5162 RVA: 0x000499A9 File Offset: 0x00047BA9
		private static int maxValue(List<CellNumberFormatter.Special> s)
		{
			return (int)Math.Round(Math.Pow(10.0, (double)s.Count) - 1.0);
		}

		// Token: 0x0600142B RID: 5163 RVA: 0x000499D0 File Offset: 0x00047BD0
		private List<CellNumberFormatter.Special> specialsFor(int pos, int takeFirst)
		{
			if (pos >= this.specials.Count)
			{
				return CellNumberFormatter.EmptySpecialList;
			}
			IEnumerator<CellNumberFormatter.Special> enumerator = this.specials.GetRange(pos + takeFirst, this.specials.Count - pos - takeFirst).GetEnumerator();
			enumerator.MoveNext();
			CellNumberFormatter.Special special = enumerator.Current;
			int num = pos + takeFirst;
			while (enumerator.MoveNext())
			{
				CellNumberFormatter.Special special2 = enumerator.Current;
				if (!CellNumberFormatter.IsDigitFmt(special2) || special2.pos - special.pos > 1)
				{
					break;
				}
				num++;
				special = special2;
			}
			return this.specials.GetRange(pos, num + 1 - pos);
		}

		// Token: 0x0600142C RID: 5164 RVA: 0x00049A6B File Offset: 0x00047C6B
		private List<CellNumberFormatter.Special> specialsFor(int pos)
		{
			return this.specialsFor(pos, 0);
		}

		// Token: 0x0600142D RID: 5165 RVA: 0x00049A75 File Offset: 0x00047C75
		private static bool IsDigitFmt(CellNumberFormatter.Special s)
		{
			return s.ch == '0' || s.ch == '?' || s.ch == '#';
		}

		// Token: 0x0600142E RID: 5166 RVA: 0x00049A98 File Offset: 0x00047C98
		private CellNumberFormatter.Special previousNumber()
		{
			for (int i = this.specials.Count - 1; i >= 0; i--)
			{
				CellNumberFormatter.Special special = this.specials[i];
				if (CellNumberFormatter.IsDigitFmt(special))
				{
					CellNumberFormatter.Special result = special;
					CellNumberFormatter.Special special2 = special;
					while (i > 0)
					{
						i--;
						special = this.specials[i];
						if (special2.pos - special.pos > 1 || !CellNumberFormatter.IsDigitFmt(special))
						{
							break;
						}
						result = special;
						special2 = special;
					}
					return result;
				}
			}
			return null;
		}

		// Token: 0x0600142F RID: 5167 RVA: 0x00049B0C File Offset: 0x00047D0C
		private int calculateintPartWidth()
		{
			IEnumerator<CellNumberFormatter.Special> enumerator = this.specials.GetEnumerator();
			int num = 0;
			while (enumerator.MoveNext())
			{
				CellNumberFormatter.Special special = enumerator.Current;
				if (special == this.Afterint)
				{
					break;
				}
				if (CellNumberFormatter.IsDigitFmt(special))
				{
					num++;
				}
			}
			return num;
		}

		// Token: 0x06001430 RID: 5168 RVA: 0x00049B54 File Offset: 0x00047D54
		private int interpretPrecision()
		{
			if (this.decimalPoint == null)
			{
				return -1;
			}
			int num = 0;
			int num2 = this.specials.IndexOf(this.decimalPoint);
			IEnumerator<CellNumberFormatter.Special> enumerator = this.specials.GetRange(num2, this.specials.Count - num2).GetEnumerator();
			enumerator.MoveNext();
			while (enumerator.MoveNext())
			{
				CellNumberFormatter.Special s = enumerator.Current;
				if (!CellNumberFormatter.IsDigitFmt(s))
				{
					break;
				}
				num++;
			}
			return num;
		}

		// Token: 0x06001431 RID: 5169 RVA: 0x00049BC8 File Offset: 0x00047DC8
		private void interpretCommas(StringBuilder sb)
		{
			int count = this.integerEnd();
			List<CellNumberFormatter.Special> range = this.specials.GetRange(0, count);
			bool flag = true;
			this.integerCommas = false;
			for (int i = range.Count - 1; i >= 0; i--)
			{
				CellNumberFormatter.Special special = range[i];
				if (special.ch != ',')
				{
					flag = false;
				}
				else if (flag)
				{
					this.scale /= 1000.0;
				}
				else
				{
					this.integerCommas = true;
				}
			}
			if (this.decimalPoint != null)
			{
				count = this.fractionalEnd();
				range = this.specials.GetRange(0, count);
				for (int j = range.Count - 1; j >= 0; j--)
				{
					CellNumberFormatter.Special special2 = range[j];
					if (special2.ch != ',')
					{
						break;
					}
					this.scale /= 1000.0;
				}
			}
			IEnumerator<CellNumberFormatter.Special> enumerator = this.specials.GetEnumerator();
			int num = 0;
			List<CellNumberFormatter.Special> list = new List<CellNumberFormatter.Special>();
			while (enumerator.MoveNext())
			{
				CellNumberFormatter.Special special3 = enumerator.Current;
				special3.pos -= num;
				if (special3.ch == ',')
				{
					num++;
					list.Add(special3);
					sb.Remove(special3.pos, 1);
				}
			}
			foreach (CellNumberFormatter.Special item in list)
			{
				this.specials.Remove(item);
			}
		}

		// Token: 0x06001432 RID: 5170 RVA: 0x00049D54 File Offset: 0x00047F54
		private int integerEnd()
		{
			if (this.decimalPoint != null)
			{
				this.Afterint = this.decimalPoint;
			}
			else if (this.exponent != null)
			{
				this.Afterint = this.exponent;
			}
			else if (this.numerator != null)
			{
				this.Afterint = this.numerator;
			}
			else
			{
				this.Afterint = null;
			}
			if (this.Afterint != null)
			{
				return this.specials.IndexOf(this.Afterint);
			}
			return this.specials.Count;
		}

		// Token: 0x06001433 RID: 5171 RVA: 0x00049DD0 File Offset: 0x00047FD0
		private int fractionalEnd()
		{
			if (this.exponent != null)
			{
				this.AfterFractional = this.exponent;
			}
			else if (this.numerator != null)
			{
				this.Afterint = this.numerator;
			}
			else
			{
				this.AfterFractional = null;
			}
			return (this.AfterFractional == null) ? this.specials.Count : this.specials.IndexOf(this.AfterFractional);
		}

		// Token: 0x06001434 RID: 5172 RVA: 0x00049E38 File Offset: 0x00048038
		public override void FormatValue(StringBuilder toAppendTo, object valueObject)
		{
			double num = (double)valueObject;
			num *= this.scale;
			bool flag = num < 0.0;
			if (flag)
			{
				num = -num;
			}
			double fractional = 0.0;
			if (this.slash != null)
			{
				if (this.improperFraction)
				{
					fractional = num;
					num = 0.0;
				}
				else
				{
					fractional = num % 1.0;
					num = (double)((long)num);
				}
			}
			SortedList<CellNumberFormatter.StringMod, object> sortedList = new SortedList<CellNumberFormatter.StringMod, object>();
			StringBuilder stringBuilder = new StringBuilder(this.desc);
			if (this.exponent != null)
			{
				this.WriteScientific(num, stringBuilder, sortedList);
			}
			else if (this.improperFraction)
			{
				this.WriteFraction(num, null, fractional, stringBuilder, sortedList);
			}
			else
			{
				StringBuilder stringBuilder2 = new StringBuilder();
				stringBuilder2.Append(num.ToString(this.printfFmt));
				if (this.numerator == null)
				{
					this.WriteFractional(stringBuilder2, stringBuilder);
					this.Writeint(stringBuilder2, stringBuilder, this.integerSpecials, sortedList, this.integerCommas);
				}
				else
				{
					this.WriteFraction(num, stringBuilder2, fractional, stringBuilder, sortedList);
				}
			}
			IEnumerator<CellNumberFormatter.Special> enumerator = this.specials.GetEnumerator();
			IEnumerator enumerator2 = sortedList.Keys.GetEnumerator();
			CellNumberFormatter.StringMod stringMod = enumerator2.MoveNext() ? ((CellNumberFormatter.StringMod)enumerator2.Current) : null;
			int num2 = 0;
			BitArray bitArray = new BitArray(1024);
			while (enumerator.MoveNext())
			{
				CellNumberFormatter.Special special = enumerator.Current;
				int num3 = special.pos + num2;
				if (!bitArray[special.pos] && stringBuilder[num3] == '#')
				{
					stringBuilder.Remove(num3, 1);
					num2--;
					bitArray.Set(special.pos, true);
				}
				while (stringMod != null && special == stringMod.special)
				{
					int length = stringBuilder.Length;
					int num4 = special.pos + num2;
					int num5 = 0;
					switch (stringMod.op)
					{
					case 1:
						stringBuilder.Insert(num4 + num5, stringMod.toAdd);
						break;
					case 2:
						if (!stringMod.toAdd.Equals(",") || !bitArray.Get(special.pos))
						{
							num5 = 1;
							stringBuilder.Insert(num4 + num5, stringMod.toAdd);
						}
						break;
					case 3:
					{
						int num6 = special.pos;
						if (!stringMod.startInclusive)
						{
							num6++;
							num4++;
						}
						while (bitArray.Get(num6))
						{
							num6++;
							num4++;
						}
						int num7 = stringMod.end.pos;
						if (stringMod.endInclusive)
						{
							num7++;
						}
						int num8 = num7 + num2;
						if (num4 < num8)
						{
							if (stringMod.toAdd == "")
							{
								stringBuilder.Remove(num4, num8 - num4);
							}
							else
							{
								char value = stringMod.toAdd[0];
								for (int i = num4; i < num8; i++)
								{
									stringBuilder[i] = value;
								}
							}
							for (int j = num6; j < num7; j++)
							{
								bitArray.Set(j, true);
							}
						}
						break;
					}
					default:
						throw new InvalidOperationException("Unknown op: " + stringMod.op);
					}
					num2 += stringBuilder.Length - length;
					if (enumerator2.MoveNext())
					{
						stringMod = (CellNumberFormatter.StringMod)enumerator2.Current;
					}
					else
					{
						stringMod = null;
					}
				}
			}
			if (flag)
			{
				toAppendTo.Append('-');
			}
			toAppendTo.Append(stringBuilder);
		}

		// Token: 0x06001435 RID: 5173 RVA: 0x0004A1C0 File Offset: 0x000483C0
		private void WriteScientific(double value, StringBuilder output, SortedList<CellNumberFormatter.StringMod, object> mods)
		{
			StringBuilder stringBuilder = new StringBuilder();
			string text = this.decimalFmt.Pattern;
			int num = 0;
			while (text[num] == '#' || text[num] == '0')
			{
				num++;
			}
			int num2 = num;
			if (text[0] == '#')
			{
				num2--;
			}
			if (num2 >= 6 && value > 1.0)
			{
				text = text.Substring(1);
				stringBuilder.Append(value.ToString(text));
			}
			else
			{
				stringBuilder.Append(value.ToString("E"));
			}
			this.Writeint(stringBuilder, output, this.integerSpecials, mods, this.integerCommas);
			this.WriteFractional(stringBuilder, output);
			string text2 = stringBuilder.ToString();
			int num3 = text2.IndexOf("E");
			int num4 = num3 + 1;
			char c = stringBuilder[num4];
			if (c != '-')
			{
				c = '+';
				if (text2.IndexOf(c, num3) < 0)
				{
					stringBuilder.Insert(num4, '+');
				}
			}
			IEnumerator<CellNumberFormatter.Special> enumerator = this.exponentSpecials.GetEnumerator();
			enumerator.MoveNext();
			enumerator.MoveNext();
			CellNumberFormatter.Special special = enumerator.Current;
			char ch = special.ch;
			if (c == '-' || ch == '+')
			{
				mods.Add(CellNumberFormatter.ReplaceMod(special, true, special, true, c), null);
			}
			else
			{
				mods.Add(CellNumberFormatter.deleteMod(special, true, special, true), null);
			}
			StringBuilder stringBuilder2 = new StringBuilder(stringBuilder.ToString().Substring(num4 + 1));
			if (stringBuilder2.Length > 2 && stringBuilder2[0] == '0')
			{
				stringBuilder2.Remove(0, 1);
			}
			this.Writeint(stringBuilder2, output, this.exponentDigitSpecials, mods, false);
		}

		// Token: 0x06001436 RID: 5174 RVA: 0x0004A360 File Offset: 0x00048560
		private void WriteFraction(double value, StringBuilder result, double fractional, StringBuilder output, SortedList<CellNumberFormatter.StringMod, object> mods)
		{
			if (!this.improperFraction)
			{
				if (fractional == 0.0 && !CellNumberFormatter.HasChar('0', new List<CellNumberFormatter.Special>[]
				{
					this.numeratorSpecials
				}))
				{
					this.Writeint(result, output, this.integerSpecials, mods, false);
					CellNumberFormatter.Special start = this.integerSpecials[this.integerSpecials.Count - 1];
					CellNumberFormatter.Special end = this.denominatorSpecials[this.denominatorSpecials.Count - 1];
					if (CellNumberFormatter.HasChar('?', new List<CellNumberFormatter.Special>[]
					{
						this.integerSpecials,
						this.numeratorSpecials,
						this.denominatorSpecials
					}))
					{
						mods.Add(CellNumberFormatter.ReplaceMod(start, false, end, true, ' '), null);
						return;
					}
					mods.Add(CellNumberFormatter.deleteMod(start, false, end, true), null);
					return;
				}
				else
				{
					bool flag = value == 0.0 && fractional == 0.0;
					bool flag2 = fractional != 0.0 || CellNumberFormatter.HasChar('0', new List<CellNumberFormatter.Special>[]
					{
						this.numeratorSpecials
					});
					bool flag3 = flag && (CellNumberFormatter.HasOnly('#', new List<CellNumberFormatter.Special>[]
					{
						this.integerSpecials
					}) || !CellNumberFormatter.HasChar('0', new List<CellNumberFormatter.Special>[]
					{
						this.numeratorSpecials
					}));
					bool flag4 = !flag && value == 0.0 && flag2 && !CellNumberFormatter.HasChar('0', new List<CellNumberFormatter.Special>[]
					{
						this.integerSpecials
					});
					if (flag3 || flag4)
					{
						CellNumberFormatter.Special start2 = this.integerSpecials[this.integerSpecials.Count - 1];
						if (CellNumberFormatter.HasChar('?', new List<CellNumberFormatter.Special>[]
						{
							this.integerSpecials,
							this.numeratorSpecials
						}))
						{
							mods.Add(CellNumberFormatter.ReplaceMod(start2, true, this.numerator, false, ' '), null);
						}
						else
						{
							mods.Add(CellNumberFormatter.deleteMod(start2, true, this.numerator, false), null);
						}
					}
					else
					{
						this.Writeint(result, output, this.integerSpecials, mods, false);
					}
				}
			}
			try
			{
				int num;
				int num2;
				if (fractional == 0.0 || (this.improperFraction && fractional % 1.0 == 0.0))
				{
					num = (int)Math.Round(fractional);
					num2 = 1;
				}
				else
				{
					SimpleFraction simpleFraction = SimpleFraction.BuildFractionMaxDenominator(fractional, this.maxDenominator);
					num = simpleFraction.Numerator;
					num2 = simpleFraction.Denominator;
				}
				if (this.improperFraction)
				{
					num += (int)Math.Round(value * (double)num2);
				}
				this.WriteSingleint(this.numeratorFmt, num, output, this.numeratorSpecials, mods);
				this.WriteSingleint(this.denominatorFmt, num2, output, this.denominatorSpecials, mods);
			}
			catch (Exception ex)
			{
				Console.WriteLine(ex.StackTrace);
			}
		}

		// Token: 0x06001437 RID: 5175 RVA: 0x0004A658 File Offset: 0x00048858
		private static bool HasChar(char ch, params List<CellNumberFormatter.Special>[] numSpecials)
		{
			foreach (List<CellNumberFormatter.Special> list in numSpecials)
			{
				foreach (CellNumberFormatter.Special special in list)
				{
					if (special.ch == ch)
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x06001438 RID: 5176 RVA: 0x0004A6CC File Offset: 0x000488CC
		private static bool HasOnly(char ch, params List<CellNumberFormatter.Special>[] numSpecials)
		{
			foreach (List<CellNumberFormatter.Special> list in numSpecials)
			{
				foreach (CellNumberFormatter.Special special in list)
				{
					if (special.ch != ch)
					{
						return false;
					}
				}
			}
			return true;
		}

		// Token: 0x06001439 RID: 5177 RVA: 0x0004A740 File Offset: 0x00048940
		private void WriteSingleint(string fmt, int num, StringBuilder output, List<CellNumberFormatter.Special> numSpecials, SortedList<CellNumberFormatter.StringMod, object> mods)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(num.ToString(fmt));
			this.Writeint(stringBuilder, output, numSpecials, mods, false);
		}

		// Token: 0x0600143A RID: 5178 RVA: 0x0004A770 File Offset: 0x00048970
		private void Writeint(StringBuilder result, StringBuilder output, List<CellNumberFormatter.Special> numSpecials, SortedList<CellNumberFormatter.StringMod, object> mods, bool ShowCommas)
		{
			int i = result.ToString().IndexOf(".") - 1;
			if (i < 0)
			{
				if (this.exponent != null && numSpecials == this.integerSpecials)
				{
					i = result.ToString().IndexOf("E") - 1;
				}
				else
				{
					i = result.Length - 1;
				}
			}
			int j;
			for (j = 0; j < i; j++)
			{
				char c = result[j];
				if (c != '0' && c != ',')
				{
					break;
				}
			}
			CellNumberFormatter.Special special = null;
			int num = 0;
			for (int k = numSpecials.Count - 1; k >= 0; k--)
			{
				char c2;
				if (i >= 0)
				{
					c2 = result[i];
				}
				else
				{
					c2 = '0';
				}
				CellNumberFormatter.Special special2 = numSpecials[k];
				bool flag = ShowCommas && num > 0 && num % 3 == 0;
				bool flag2 = false;
				if (c2 != '0' || special2.ch == '0' || special2.ch == '?' || i >= j)
				{
					flag2 = (special2.ch == '?' && i < j);
					output[special2.pos] = (flag2 ? ' ' : c2);
					special = special2;
				}
				if (flag)
				{
					mods.Add(CellNumberFormatter.insertMod(special2, flag2 ? " " : ",", 2), null);
				}
				num++;
				i--;
			}
			StringBuilder stringBuilder = new StringBuilder();
			if (i >= 0)
			{
				i++;
				stringBuilder = new StringBuilder(result.ToString().Substring(0, i));
				if (ShowCommas)
				{
					while (i > 0)
					{
						if (num > 0 && num % 3 == 0)
						{
							stringBuilder.Insert(i, ',');
						}
						num++;
						i--;
					}
				}
				mods.Add(CellNumberFormatter.insertMod(special, stringBuilder.ToString(), 1), null);
			}
		}

		// Token: 0x0600143B RID: 5179 RVA: 0x0004A91C File Offset: 0x00048B1C
		private void WriteFractional(StringBuilder result, StringBuilder output)
		{
			if (this.fractionalSpecials.Count > 0)
			{
				int num = result.ToString().IndexOf(".") + 1;
				int num2;
				if (this.exponent != null)
				{
					num2 = result.ToString().IndexOf("E") - 1;
				}
				else
				{
					num2 = result.Length - 1;
				}
				while (num2 > num && result[num2] == '0')
				{
					num2--;
				}
				foreach (CellNumberFormatter.Special special in this.fractionalSpecials)
				{
					if (num >= result.Length)
					{
						return;
					}
					char c = result[num];
					if (c != '0' || special.ch == '0' || num < num2)
					{
						output[special.pos] = c;
					}
					else if (special.ch == '?')
					{
						output[special.pos] = ' ';
					}
					num++;
				}
			}
		}

		// Token: 0x0600143C RID: 5180 RVA: 0x0004A9FD File Offset: 0x00048BFD
		public override void SimpleValue(StringBuilder toAppendTo, object value)
		{
			CellNumberFormatter.SIMPLE_NUMBER.FormatValue(toAppendTo, value);
		}

		// Token: 0x04000B4F RID: 2895
		private string desc;

		// Token: 0x04000B50 RID: 2896
		private string printfFmt;

		// Token: 0x04000B51 RID: 2897
		private double scale;

		// Token: 0x04000B52 RID: 2898
		private CellNumberFormatter.Special decimalPoint;

		// Token: 0x04000B53 RID: 2899
		private CellNumberFormatter.Special slash;

		// Token: 0x04000B54 RID: 2900
		private CellNumberFormatter.Special exponent;

		// Token: 0x04000B55 RID: 2901
		private CellNumberFormatter.Special numerator;

		// Token: 0x04000B56 RID: 2902
		private CellNumberFormatter.Special Afterint;

		// Token: 0x04000B57 RID: 2903
		private CellNumberFormatter.Special AfterFractional;

		// Token: 0x04000B58 RID: 2904
		private bool integerCommas;

		// Token: 0x04000B59 RID: 2905
		private List<CellNumberFormatter.Special> specials;

		// Token: 0x04000B5A RID: 2906
		private List<CellNumberFormatter.Special> integerSpecials;

		// Token: 0x04000B5B RID: 2907
		private List<CellNumberFormatter.Special> fractionalSpecials;

		// Token: 0x04000B5C RID: 2908
		private List<CellNumberFormatter.Special> numeratorSpecials;

		// Token: 0x04000B5D RID: 2909
		private List<CellNumberFormatter.Special> denominatorSpecials;

		// Token: 0x04000B5E RID: 2910
		private List<CellNumberFormatter.Special> exponentSpecials;

		// Token: 0x04000B5F RID: 2911
		private List<CellNumberFormatter.Special> exponentDigitSpecials;

		// Token: 0x04000B60 RID: 2912
		private int maxDenominator;

		// Token: 0x04000B61 RID: 2913
		private string numeratorFmt;

		// Token: 0x04000B62 RID: 2914
		private string denominatorFmt;

		// Token: 0x04000B63 RID: 2915
		private bool improperFraction;

		// Token: 0x04000B64 RID: 2916
		private DecimalFormat decimalFmt;

		// Token: 0x04000B65 RID: 2917
		private static List<CellNumberFormatter.Special> EmptySpecialList = new List<CellNumberFormatter.Special>();

		// Token: 0x04000B66 RID: 2918
		private static readonly CellFormatter SIMPLE_NUMBER = new CellNumberFormatter.SimpleNumberCellFormatter("General");

		// Token: 0x04000B67 RID: 2919
		private static readonly CellFormatter SIMPLE_INT = new CellNumberFormatter("#");

		// Token: 0x04000B68 RID: 2920
		private static readonly CellFormatter SIMPLE_FLOAT = new CellNumberFormatter("#.#");

		// Token: 0x0200022E RID: 558
		private class SimpleNumberCellFormatter : CellFormatter
		{
			// Token: 0x0600143E RID: 5182 RVA: 0x0004AA44 File Offset: 0x00048C44
			public SimpleNumberCellFormatter(string format) : base(format)
			{
			}

			// Token: 0x0600143F RID: 5183 RVA: 0x0004AA50 File Offset: 0x00048C50
			public override void FormatValue(StringBuilder toAppendTo, object value)
			{
				if (value == null)
				{
					return;
				}
				if (!Number.IsNumber(value))
				{
					CellTextFormatter.SIMPLE_TEXT.FormatValue(toAppendTo, value);
					return;
				}
				double num;
				double.TryParse(value.ToString(), out num);
				if (num % 1.0 == 0.0)
				{
					CellNumberFormatter.SIMPLE_INT.FormatValue(toAppendTo, value);
					return;
				}
				CellNumberFormatter.SIMPLE_FLOAT.FormatValue(toAppendTo, value);
			}

			// Token: 0x06001440 RID: 5184 RVA: 0x0004AAB3 File Offset: 0x00048CB3
			public override void SimpleValue(StringBuilder toAppendTo, object value)
			{
				this.FormatValue(toAppendTo, value);
			}
		}

		// Token: 0x0200022F RID: 559
		internal class Special
		{
			// Token: 0x06001441 RID: 5185 RVA: 0x0004AABD File Offset: 0x00048CBD
			public Special(char ch, int pos)
			{
				this.ch = ch;
				this.pos = pos;
			}

			// Token: 0x06001442 RID: 5186 RVA: 0x0004AAD4 File Offset: 0x00048CD4
			public override string ToString()
			{
				return string.Concat(new object[]
				{
					"'",
					this.ch,
					"' @ ",
					this.pos
				});
			}

			// Token: 0x04000B69 RID: 2921
			internal char ch;

			// Token: 0x04000B6A RID: 2922
			internal int pos;
		}

		// Token: 0x02000230 RID: 560
		internal class StringMod : IComparable<CellNumberFormatter.StringMod>
		{
			// Token: 0x06001443 RID: 5187 RVA: 0x0004AB1A File Offset: 0x00048D1A
			public StringMod(CellNumberFormatter.Special special, string toAdd, int op)
			{
				this.special = special;
				this.toAdd = toAdd;
				this.op = op;
			}

			// Token: 0x06001444 RID: 5188 RVA: 0x0004AB37 File Offset: 0x00048D37
			public StringMod(CellNumberFormatter.Special start, bool startInclusive, CellNumberFormatter.Special end, bool endInclusive, char toAdd) : this(start, startInclusive, end, endInclusive)
			{
				this.toAdd = string.Concat(toAdd);
			}

			// Token: 0x06001445 RID: 5189 RVA: 0x0004AB56 File Offset: 0x00048D56
			public StringMod(CellNumberFormatter.Special start, bool startInclusive, CellNumberFormatter.Special end, bool endInclusive)
			{
				this.special = start;
				this.startInclusive = startInclusive;
				this.end = end;
				this.endInclusive = endInclusive;
				this.op = 3;
				this.toAdd = "";
			}

			// Token: 0x06001446 RID: 5190 RVA: 0x0004AB90 File Offset: 0x00048D90
			public int CompareTo(CellNumberFormatter.StringMod that)
			{
				int num = this.special.pos - that.special.pos;
				if (num != 0)
				{
					return num;
				}
				return this.op - that.op;
			}

			// Token: 0x06001447 RID: 5191 RVA: 0x0004ABC8 File Offset: 0x00048DC8
			public override bool Equals(object that)
			{
				bool result;
				try
				{
					result = (this.CompareTo((CellNumberFormatter.StringMod)that) == 0);
				}
				catch (Exception)
				{
					result = false;
				}
				return result;
			}

			// Token: 0x06001448 RID: 5192 RVA: 0x0004AC00 File Offset: 0x00048E00
			public override int GetHashCode()
			{
				return this.special.GetHashCode() + this.op;
			}

			// Token: 0x04000B6B RID: 2923
			public const int BEFORE = 1;

			// Token: 0x04000B6C RID: 2924
			public const int AFTER = 2;

			// Token: 0x04000B6D RID: 2925
			public const int REPLACE = 3;

			// Token: 0x04000B6E RID: 2926
			internal CellNumberFormatter.Special special;

			// Token: 0x04000B6F RID: 2927
			internal int op;

			// Token: 0x04000B70 RID: 2928
			internal string toAdd;

			// Token: 0x04000B71 RID: 2929
			internal CellNumberFormatter.Special end;

			// Token: 0x04000B72 RID: 2930
			internal bool startInclusive;

			// Token: 0x04000B73 RID: 2931
			internal bool endInclusive;
		}

		// Token: 0x02000231 RID: 561
		private class NumPartHandler : CellFormatPart.IPartHandler
		{
			// Token: 0x06001449 RID: 5193 RVA: 0x0004AC14 File Offset: 0x00048E14
			public NumPartHandler(CellNumberFormatter formatter)
			{
				this.formatter = formatter;
			}

			// Token: 0x0600144A RID: 5194 RVA: 0x0004AC24 File Offset: 0x00048E24
			public string HandlePart(Match m, string part, CellFormatType type, StringBuilder desc)
			{
				int num = desc.Length;
				char c = part[0];
				char c2 = c;
				if (c2 <= '0')
				{
					switch (c2)
					{
					case '#':
						break;
					case '$':
						goto IL_236;
					case '%':
						this.formatter.scale *= 100.0;
						return part;
					default:
						switch (c2)
						{
						case '.':
							if (this.formatter.decimalPoint == null && this.formatter.specials.Count > 0)
							{
								this.formatter.specials.Add(this.formatter.decimalPoint = new CellNumberFormatter.Special('.', num));
								return part;
							}
							return part;
						case '/':
							if (this.formatter.slash == null && this.formatter.specials.Count > 0)
							{
								this.formatter.numerator = this.formatter.previousNumber();
								if (this.formatter.numerator == CellNumberFormatter.firstDigit(this.formatter.specials))
								{
									this.formatter.improperFraction = true;
								}
								this.formatter.specials.Add(this.formatter.slash = new CellNumberFormatter.Special('.', num));
								return part;
							}
							return part;
						case '0':
							break;
						default:
							goto IL_236;
						}
						break;
					}
				}
				else if (c2 != '?')
				{
					if (c2 != 'E' && c2 != 'e')
					{
						goto IL_236;
					}
					if (this.formatter.exponent == null && this.formatter.specials.Count > 0)
					{
						this.formatter.specials.Add(this.formatter.exponent = new CellNumberFormatter.Special('.', num));
						this.insertSignForExponent = part[1];
						return part.Substring(0, 1);
					}
					return part;
				}
				if (this.insertSignForExponent != '\0')
				{
					this.formatter.specials.Add(new CellNumberFormatter.Special(this.insertSignForExponent, num));
					desc.Append(this.insertSignForExponent);
					this.insertSignForExponent = '\0';
					num++;
				}
				for (int i = 0; i < part.Length; i++)
				{
					char ch = part[i];
					this.formatter.specials.Add(new CellNumberFormatter.Special(ch, num + i));
				}
				return part;
				IL_236:
				return null;
			}

			// Token: 0x04000B74 RID: 2932
			private char insertSignForExponent;

			// Token: 0x04000B75 RID: 2933
			private CellNumberFormatter formatter;
		}
	}
}
