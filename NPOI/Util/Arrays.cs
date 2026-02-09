using System;
using System.Collections;
using System.Text;
using NPOI.Util.Collections;

namespace NPOI.Util
{
	// Token: 0x02000573 RID: 1395
	public class Arrays
	{
		// Token: 0x06002EB2 RID: 11954 RVA: 0x000955F8 File Offset: 0x000937F8
		public static void Fill(byte[] array, byte defaultValue)
		{
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = defaultValue;
			}
		}

		// Token: 0x06002EB3 RID: 11955 RVA: 0x00095618 File Offset: 0x00093818
		public static void Fill(char[] array, char defaultValue)
		{
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = defaultValue;
			}
		}

		// Token: 0x06002EB4 RID: 11956 RVA: 0x00095638 File Offset: 0x00093838
		public static void Fill<T>(T[] array, T defaultValue)
		{
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = defaultValue;
			}
		}

		// Token: 0x06002EB5 RID: 11957 RVA: 0x0009565C File Offset: 0x0009385C
		public static void Fill(byte[] a, int fromIndex, int toIndex, byte val)
		{
			Arrays.RangeCheck(a.Length, fromIndex, toIndex);
			for (int i = fromIndex; i < toIndex; i++)
			{
				a[i] = val;
			}
		}

		// Token: 0x06002EB6 RID: 11958 RVA: 0x00095684 File Offset: 0x00093884
		private static void RangeCheck(int length, int fromIndex, int toIndex)
		{
			if (fromIndex > toIndex)
			{
				throw new ArgumentException(string.Concat(new object[]
				{
					"fromIndex(",
					fromIndex,
					") > toIndex(",
					toIndex,
					")"
				}));
			}
			if (fromIndex < 0)
			{
				throw new IndexOutOfRangeException("fromIndex(" + fromIndex + ")");
			}
			if (toIndex > length)
			{
				throw new IndexOutOfRangeException("toIndex(" + toIndex + ")");
			}
		}

		// Token: 0x06002EB7 RID: 11959 RVA: 0x00095710 File Offset: 0x00093910
		public static ArrayList AsList(Array arr)
		{
			if (arr.Length <= 0)
			{
				return new ArrayList();
			}
			ArrayList arrayList = new ArrayList(arr.Length);
			for (int i = 0; i < arr.Length; i++)
			{
				arrayList.Add(arr.GetValue(i));
			}
			return arrayList;
		}

		// Token: 0x06002EB8 RID: 11960 RVA: 0x00095758 File Offset: 0x00093958
		public static void Fill(int[] array, byte defaultValue)
		{
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = (int)defaultValue;
			}
		}

		// Token: 0x06002EB9 RID: 11961 RVA: 0x00095778 File Offset: 0x00093978
		public new static bool Equals(object a1, object b1)
		{
			if (a1 == null || b1 == null)
			{
				return false;
			}
			Array array = a1 as Array;
			Array array2 = b1 as Array;
			if (array.Length != array2.Length)
			{
				return false;
			}
			for (int i = 0; i < array.Length; i++)
			{
				if (!array.GetValue(i).Equals(array2.GetValue(i)))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06002EBA RID: 11962 RVA: 0x000957D4 File Offset: 0x000939D4
		public static bool Equals(object[] a, object[] a2)
		{
			if (a == a2)
			{
				return true;
			}
			if (a == null || a2 == null)
			{
				return false;
			}
			int num = a.Length;
			if (a2.Length != num)
			{
				return false;
			}
			for (int i = 0; i < num; i++)
			{
				object obj = a[i];
				object obj2 = a2[i];
				if (!((obj == null) ? (obj2 == null) : obj.Equals(obj2)))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06002EBB RID: 11963 RVA: 0x00095824 File Offset: 0x00093A24
		public static void ArrayMoveWithin(object[] array, int moveFrom, int moveTo, int numToMove)
		{
			if (numToMove <= 0)
			{
				return;
			}
			if (moveFrom == moveTo)
			{
				return;
			}
			if (moveFrom < 0 || moveFrom >= array.Length)
			{
				throw new ArgumentException("The moveFrom must be a valid array index");
			}
			if (moveTo < 0 || moveTo >= array.Length)
			{
				throw new ArgumentException("The moveTo must be a valid array index");
			}
			if (moveFrom + numToMove > array.Length)
			{
				throw new ArgumentException("Asked to move more entries than the array has");
			}
			if (moveTo + numToMove > array.Length)
			{
				throw new ArgumentException("Asked to move to a position that doesn't have enough space");
			}
			object[] array2 = new object[numToMove];
			Array.Copy(array, moveFrom, array2, 0, numToMove);
			object[] array3;
			int destinationIndex;
			if (moveFrom > moveTo)
			{
				array3 = new object[moveFrom - moveTo];
				Array.Copy(array, moveTo, array3, 0, array3.Length);
				destinationIndex = moveTo + numToMove;
			}
			else
			{
				array3 = new object[moveTo - moveFrom];
				Array.Copy(array, moveFrom + numToMove, array3, 0, array3.Length);
				destinationIndex = moveFrom;
			}
			Array.Copy(array2, 0, array, moveTo, array2.Length);
			Array.Copy(array3, 0, array, destinationIndex, array3.Length);
		}

		// Token: 0x06002EBC RID: 11964 RVA: 0x000958EC File Offset: 0x00093AEC
		public static byte[] CopyOf(byte[] source, int newLength)
		{
			byte[] array = new byte[newLength];
			Array.Copy(source, 0, array, 0, Math.Min(source.Length, newLength));
			return array;
		}

		// Token: 0x06002EBD RID: 11965 RVA: 0x00095914 File Offset: 0x00093B14
		internal static int[] CopyOfRange(int[] original, int from, int to)
		{
			int num = to - from;
			if (num < 0)
			{
				throw new ArgumentException(from + " > " + to);
			}
			int[] array = new int[num];
			Array.Copy(original, from, array, 0, Math.Min(original.Length - from, num));
			return array;
		}

		// Token: 0x06002EBE RID: 11966 RVA: 0x00095964 File Offset: 0x00093B64
		internal static byte[] CopyOfRange(byte[] original, int from, int to)
		{
			int num = to - from;
			if (num < 0)
			{
				throw new ArgumentException(from + " > " + to);
			}
			byte[] array = new byte[num];
			Array.Copy(original, from, array, 0, Math.Min(original.Length - from, num));
			return array;
		}

		// Token: 0x06002EBF RID: 11967 RVA: 0x000959B4 File Offset: 0x00093BB4
		public static int HashCode(long[] a)
		{
			if (a == null)
			{
				return 0;
			}
			int num = 1;
			foreach (long num2 in a)
			{
				int num3 = (int)(num2 ^ Operator.UnsignedRightShift(num2, 32));
				num = 31 * num + num3;
			}
			return num;
		}

		// Token: 0x06002EC0 RID: 11968 RVA: 0x000959F8 File Offset: 0x00093BF8
		public static int HashCode(int[] a)
		{
			if (a == null)
			{
				return 0;
			}
			int num = 1;
			foreach (int num2 in a)
			{
				num = 31 * num + num2;
			}
			return num;
		}

		// Token: 0x06002EC1 RID: 11969 RVA: 0x00095A28 File Offset: 0x00093C28
		public static int HashCode(short[] a)
		{
			if (a == null)
			{
				return 0;
			}
			int num = 1;
			foreach (short num2 in a)
			{
				num = 31 * num + (int)num2;
			}
			return num;
		}

		// Token: 0x06002EC2 RID: 11970 RVA: 0x00095A58 File Offset: 0x00093C58
		public static int HashCode(char[] a)
		{
			if (a == null)
			{
				return 0;
			}
			int num = 1;
			foreach (char c in a)
			{
				num = 31 * num + (int)c;
			}
			return num;
		}

		// Token: 0x06002EC3 RID: 11971 RVA: 0x00095A88 File Offset: 0x00093C88
		public static int HashCode(byte[] a)
		{
			if (a == null)
			{
				return 0;
			}
			int num = 1;
			foreach (byte b in a)
			{
				num = 31 * num + (int)b;
			}
			return num;
		}

		// Token: 0x06002EC4 RID: 11972 RVA: 0x00095AB8 File Offset: 0x00093CB8
		public static int HashCode(bool[] a)
		{
			if (a == null)
			{
				return 0;
			}
			int num = 1;
			foreach (bool flag in a)
			{
				num = 31 * num + (flag ? 1231 : 1237);
			}
			return num;
		}

		// Token: 0x06002EC5 RID: 11973 RVA: 0x00095AF8 File Offset: 0x00093CF8
		public static int HashCode(float[] a)
		{
			if (a == null)
			{
				return 0;
			}
			int num = 1;
			foreach (float value in a)
			{
				num = 31 * num + BitConverter.ToInt32(BitConverter.GetBytes(value), 0);
			}
			return num;
		}

		// Token: 0x06002EC6 RID: 11974 RVA: 0x00095B34 File Offset: 0x00093D34
		public static int HashCode(double[] a)
		{
			if (a == null)
			{
				return 0;
			}
			int num = 1;
			foreach (double value in a)
			{
				long num2 = BitConverter.DoubleToInt64Bits(value);
				num = 31 * num + (int)(num2 ^ Operator.UnsignedRightShift(num2, 32));
			}
			return num;
		}

		// Token: 0x06002EC7 RID: 11975 RVA: 0x00095B7C File Offset: 0x00093D7C
		public static int HashCode(object[] a)
		{
			if (a == null)
			{
				return 0;
			}
			int num = 1;
			foreach (object obj in a)
			{
				num = 31 * num + ((obj == null) ? 0 : obj.GetHashCode());
			}
			return num;
		}

		// Token: 0x06002EC8 RID: 11976 RVA: 0x00095BB8 File Offset: 0x00093DB8
		public static int DeepHashCode(object[] a)
		{
			if (a == null)
			{
				return 0;
			}
			int num = 1;
			foreach (object obj in a)
			{
				int num2 = 0;
				if (obj is object[])
				{
					num2 = Arrays.DeepHashCode((object[])obj);
				}
				else if (obj is byte[])
				{
					num2 = Arrays.HashCode((byte[])obj);
				}
				else if (obj is short[])
				{
					num2 = Arrays.HashCode((short[])obj);
				}
				else if (obj is int[])
				{
					num2 = Arrays.HashCode((int[])obj);
				}
				else if (obj is long[])
				{
					num2 = Arrays.HashCode((long[])obj);
				}
				else if (obj is char[])
				{
					num2 = Arrays.HashCode((char[])obj);
				}
				else if (obj is float[])
				{
					num2 = Arrays.HashCode((float[])obj);
				}
				else if (obj is double[])
				{
					num2 = Arrays.HashCode((double[])obj);
				}
				else if (obj is bool[])
				{
					num2 = Arrays.HashCode((bool[])obj);
				}
				else if (obj != null)
				{
					num2 = obj.GetHashCode();
				}
				num = 31 * num + num2;
			}
			return num;
		}

		// Token: 0x06002EC9 RID: 11977 RVA: 0x00095CD0 File Offset: 0x00093ED0
		public static bool DeepEquals(object[] a1, object[] a2)
		{
			if (a1 == a2)
			{
				return true;
			}
			if (a1 == null || a2 == null)
			{
				return false;
			}
			int num = a1.Length;
			if (a2.Length != num)
			{
				return false;
			}
			for (int i = 0; i < num; i++)
			{
				object obj = a1[i];
				object obj2 = a2[i];
				if (obj != obj2)
				{
					if (obj == null)
					{
						return false;
					}
					if (!Arrays.DeepEquals0(obj, obj2))
					{
						return false;
					}
				}
			}
			return true;
		}

		// Token: 0x06002ECA RID: 11978 RVA: 0x00095D24 File Offset: 0x00093F24
		private static bool DeepEquals0(object e1, object e2)
		{
			bool result;
			if (e1 is object[] && e2 is object[])
			{
				result = Arrays.DeepEquals((object[])e1, (object[])e2);
			}
			else if (e1 is byte[] && e2 is byte[])
			{
				result = Arrays.Equals((byte[])e1, (byte[])e2);
			}
			else if (e1 is short[] && e2 is short[])
			{
				result = Arrays.Equals((short[])e1, (short[])e2);
			}
			else if (e1 is int[] && e2 is int[])
			{
				result = Arrays.Equals((int[])e1, (int[])e2);
			}
			else if (e1 is long[] && e2 is long[])
			{
				result = Arrays.Equals((long[])e1, (long[])e2);
			}
			else if (e1 is char[] && e2 is char[])
			{
				result = Arrays.Equals((char[])e1, (char[])e2);
			}
			else if (e1 is float[] && e2 is float[])
			{
				result = Arrays.Equals((float[])e1, (float[])e2);
			}
			else if (e1 is double[] && e2 is double[])
			{
				result = Arrays.Equals((double[])e1, (double[])e2);
			}
			else if (e1 is bool[] && e2 is bool[])
			{
				result = Arrays.Equals((bool[])e1, (bool[])e2);
			}
			else
			{
				result = e1.Equals(e2);
			}
			return result;
		}

		// Token: 0x06002ECB RID: 11979 RVA: 0x00095E90 File Offset: 0x00094090
		public static string ToString(long[] a)
		{
			if (a == null)
			{
				return "null";
			}
			int num = a.Length - 1;
			if (num == -1)
			{
				return "[]";
			}
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append('[');
			int num2 = 0;
			for (;;)
			{
				stringBuilder.Append(a[num2]);
				if (num2 == num)
				{
					break;
				}
				stringBuilder.Append(", ");
				num2++;
			}
			return stringBuilder.Append(']').ToString();
		}

		// Token: 0x06002ECC RID: 11980 RVA: 0x00095EF4 File Offset: 0x000940F4
		public static string ToString(int[] a)
		{
			if (a == null)
			{
				return "null";
			}
			int num = a.Length - 1;
			if (num == -1)
			{
				return "[]";
			}
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append('[');
			int num2 = 0;
			for (;;)
			{
				stringBuilder.Append(a[num2]);
				if (num2 == num)
				{
					break;
				}
				stringBuilder.Append(", ");
				num2++;
			}
			return stringBuilder.Append(']').ToString();
		}

		// Token: 0x06002ECD RID: 11981 RVA: 0x00095F58 File Offset: 0x00094158
		public static string ToString(short[] a)
		{
			if (a == null)
			{
				return "null";
			}
			int num = a.Length - 1;
			if (num == -1)
			{
				return "[]";
			}
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append('[');
			int num2 = 0;
			for (;;)
			{
				stringBuilder.Append(a[num2]);
				if (num2 == num)
				{
					break;
				}
				stringBuilder.Append(", ");
				num2++;
			}
			return stringBuilder.Append(']').ToString();
		}

		// Token: 0x06002ECE RID: 11982 RVA: 0x00095FBC File Offset: 0x000941BC
		public static string ToString(char[] a)
		{
			if (a == null)
			{
				return "null";
			}
			int num = a.Length - 1;
			if (num == -1)
			{
				return "[]";
			}
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append('[');
			int num2 = 0;
			for (;;)
			{
				stringBuilder.Append(a[num2]);
				if (num2 == num)
				{
					break;
				}
				stringBuilder.Append(", ");
				num2++;
			}
			return stringBuilder.Append(']').ToString();
		}

		// Token: 0x06002ECF RID: 11983 RVA: 0x00096020 File Offset: 0x00094220
		public static string ToString(byte[] a)
		{
			if (a == null)
			{
				return "null";
			}
			int num = a.Length - 1;
			if (num == -1)
			{
				return "[]";
			}
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append('[');
			int num2 = 0;
			for (;;)
			{
				stringBuilder.Append(a[num2]);
				if (num2 == num)
				{
					break;
				}
				stringBuilder.Append(", ");
				num2++;
			}
			return stringBuilder.Append(']').ToString();
		}

		// Token: 0x06002ED0 RID: 11984 RVA: 0x00096084 File Offset: 0x00094284
		public static string ToString(bool[] a)
		{
			if (a == null)
			{
				return "null";
			}
			int num = a.Length - 1;
			if (num == -1)
			{
				return "[]";
			}
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append('[');
			int num2 = 0;
			for (;;)
			{
				stringBuilder.Append(a[num2]);
				if (num2 == num)
				{
					break;
				}
				stringBuilder.Append(", ");
				num2++;
			}
			return stringBuilder.Append(']').ToString();
		}

		// Token: 0x06002ED1 RID: 11985 RVA: 0x000960E8 File Offset: 0x000942E8
		public static string ToString(float[] a)
		{
			if (a == null)
			{
				return "null";
			}
			int num = a.Length - 1;
			if (num == -1)
			{
				return "[]";
			}
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append('[');
			int num2 = 0;
			for (;;)
			{
				stringBuilder.Append(a[num2]);
				if (num2 == num)
				{
					break;
				}
				stringBuilder.Append(", ");
				num2++;
			}
			return stringBuilder.Append(']').ToString();
		}

		// Token: 0x06002ED2 RID: 11986 RVA: 0x0009614C File Offset: 0x0009434C
		public static string ToString(double[] a)
		{
			if (a == null)
			{
				return "null";
			}
			int num = a.Length - 1;
			if (num == -1)
			{
				return "[]";
			}
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append('[');
			int num2 = 0;
			for (;;)
			{
				stringBuilder.Append(a[num2]);
				if (num2 == num)
				{
					break;
				}
				stringBuilder.Append(", ");
				num2++;
			}
			return stringBuilder.Append(']').ToString();
		}

		// Token: 0x06002ED3 RID: 11987 RVA: 0x000961B0 File Offset: 0x000943B0
		public static string DeepToString(object[] a)
		{
			if (a == null)
			{
				return "null";
			}
			int num = 20 * a.Length;
			if (a.Length != 0 && num <= 0)
			{
				num = int.MaxValue;
			}
			StringBuilder stringBuilder = new StringBuilder(num);
			Arrays.DeepToString(a, stringBuilder, new HashSet<object[]>());
			return stringBuilder.ToString();
		}

		// Token: 0x06002ED4 RID: 11988 RVA: 0x000961F8 File Offset: 0x000943F8
		private static void DeepToString(object[] a, StringBuilder buf, HashSet<object[]> dejaVu)
		{
			if (a == null)
			{
				buf.Append("null");
				return;
			}
			int num = a.Length - 1;
			if (num == -1)
			{
				buf.Append("[]");
				return;
			}
			dejaVu.Add(a);
			buf.Append('[');
			int num2 = 0;
			for (;;)
			{
				object obj = a[num2];
				if (obj == null)
				{
					buf.Append("null");
				}
				else
				{
					Type type = obj.GetType();
					if (type.IsArray)
					{
						if (type == typeof(byte[]))
						{
							buf.Append(Arrays.ToString((byte[])obj));
						}
						else if (type == typeof(short[]))
						{
							buf.Append(Arrays.ToString((short[])obj));
						}
						else if (type == typeof(int[]))
						{
							buf.Append(Arrays.ToString((int[])obj));
						}
						else if (type == typeof(long[]))
						{
							buf.Append(Arrays.ToString((long[])obj));
						}
						else if (type == typeof(char[]))
						{
							buf.Append(Arrays.ToString((char[])obj));
						}
						else if (type == typeof(float[]))
						{
							buf.Append(Arrays.ToString((float[])obj));
						}
						else if (type == typeof(double[]))
						{
							buf.Append(Arrays.ToString((double[])obj));
						}
						else if (type == typeof(bool[]))
						{
							buf.Append(Arrays.ToString((bool[])obj));
						}
						else if (dejaVu.Contains(obj as object[]))
						{
							buf.Append("[...]");
						}
						else
						{
							Arrays.DeepToString((object[])obj, buf, dejaVu);
						}
					}
					else
					{
						buf.Append(obj.ToString());
					}
				}
				if (num2 == num)
				{
					break;
				}
				buf.Append(", ");
				num2++;
			}
			buf.Append(']');
			dejaVu.Remove(a);
		}

		// Token: 0x06002ED5 RID: 11989 RVA: 0x0009640C File Offset: 0x0009460C
		public static string ToString(object[] a)
		{
			if (a == null)
			{
				return "null";
			}
			int num = a.Length - 1;
			if (num == -1)
			{
				return "[]";
			}
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append('[');
			int num2 = 0;
			for (;;)
			{
				stringBuilder.Append(a[num2].ToString());
				if (num2 == num)
				{
					break;
				}
				stringBuilder.Append(", ");
				num2++;
			}
			return stringBuilder.Append(']').ToString();
		}
	}
}
