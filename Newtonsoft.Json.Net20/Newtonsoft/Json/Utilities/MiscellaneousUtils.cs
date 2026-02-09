using System;
using System.Globalization;

namespace Newtonsoft.Json.Utilities
{
	// Token: 0x02000088 RID: 136
	internal static class MiscellaneousUtils
	{
		// Token: 0x0600065D RID: 1629 RVA: 0x00019E10 File Offset: 0x00018010
		public static ArgumentOutOfRangeException CreateArgumentOutOfRangeException(string paramName, object actualValue, string message)
		{
			string message2 = message + Environment.NewLine + "Actual value was {0}.".FormatWith(CultureInfo.InvariantCulture, new object[]
			{
				actualValue
			});
			return new ArgumentOutOfRangeException(paramName, message2);
		}

		// Token: 0x0600065E RID: 1630 RVA: 0x00019E54 File Offset: 0x00018054
		public static bool TryAction<T>(Creator<T> creator, out T output)
		{
			ValidationUtils.ArgumentNotNull(creator, "creator");
			bool result;
			try
			{
				output = creator();
				result = true;
			}
			catch
			{
				output = default(T);
				result = false;
			}
			return result;
		}

		// Token: 0x0600065F RID: 1631 RVA: 0x00019EA0 File Offset: 0x000180A0
		public static string ToString(object value)
		{
			if (value == null)
			{
				return "{null}";
			}
			if (!(value is string))
			{
				return value.ToString();
			}
			return "\"" + value.ToString() + "\"";
		}

		// Token: 0x06000660 RID: 1632 RVA: 0x00019ED8 File Offset: 0x000180D8
		public static byte[] HexToBytes(string hex)
		{
			string text = hex.Replace("-", string.Empty);
			byte[] array = new byte[text.Length / 2];
			int num = 4;
			int num2 = 0;
			foreach (char c in text)
			{
				int num3 = (int)((c - '0') % ' ');
				if (num3 > 9)
				{
					num3 -= 7;
				}
				byte[] array2 = array;
				int num4 = num2;
				array2[num4] |= (byte)(num3 << num);
				num ^= 4;
				if (num != 0)
				{
					num2++;
				}
			}
			return array;
		}

		// Token: 0x06000661 RID: 1633 RVA: 0x00019F70 File Offset: 0x00018170
		public static string BytesToHex(byte[] bytes)
		{
			return MiscellaneousUtils.BytesToHex(bytes, false);
		}

		// Token: 0x06000662 RID: 1634 RVA: 0x00019F7C File Offset: 0x0001817C
		public static string BytesToHex(byte[] bytes, bool removeDashes)
		{
			string text = BitConverter.ToString(bytes);
			if (removeDashes)
			{
				text = text.Replace("-", "");
			}
			return text;
		}

		// Token: 0x06000663 RID: 1635 RVA: 0x00019FAC File Offset: 0x000181AC
		public static bool ByteArrayCompare(byte[] a1, byte[] a2)
		{
			if (a1.Length != a2.Length)
			{
				return false;
			}
			for (int i = 0; i < a1.Length; i++)
			{
				if (a1[i] != a2[i])
				{
					return false;
				}
			}
			return true;
		}
	}
}
