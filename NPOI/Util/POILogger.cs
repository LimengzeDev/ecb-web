using System;
using System.Collections;
using System.Globalization;
using System.Text;

namespace NPOI.Util
{
	// Token: 0x02000590 RID: 1424
	public abstract class POILogger
	{
		// Token: 0x0600307B RID: 12411 RVA: 0x0009D9D5 File Offset: 0x0009BBD5
		public POILogger()
		{
		}

		// Token: 0x0600307C RID: 12412
		public abstract void Initialize(string cat);

		// Token: 0x0600307D RID: 12413
		public abstract void Log(int level, object obj1);

		// Token: 0x0600307E RID: 12414
		public abstract void Log(int level, object obj1, Exception exception);

		// Token: 0x0600307F RID: 12415
		public abstract bool Check(int level);

		// Token: 0x06003080 RID: 12416 RVA: 0x0009D9DD File Offset: 0x0009BBDD
		public virtual void Log(int level, object obj1, object obj2)
		{
			if (this.Check(level))
			{
				this.Log(level, new StringBuilder(32).Append(obj1).Append(obj2));
			}
		}

		// Token: 0x06003081 RID: 12417 RVA: 0x0009DA02 File Offset: 0x0009BC02
		public virtual void Log(int level, object obj1, object obj2, object obj3)
		{
			if (this.Check(level))
			{
				this.Log(level, new StringBuilder(48).Append(obj1).Append(obj2).Append(obj3));
			}
		}

		// Token: 0x06003082 RID: 12418 RVA: 0x0009DA2E File Offset: 0x0009BC2E
		public virtual void Log(int level, object obj1, object obj2, object obj3, object obj4)
		{
			if (this.Check(level))
			{
				this.Log(level, new StringBuilder(64).Append(obj1).Append(obj2).Append(obj3).Append(obj4));
			}
		}

		// Token: 0x06003083 RID: 12419 RVA: 0x0009DA61 File Offset: 0x0009BC61
		public virtual void Log(int level, object obj1, object obj2, object obj3, object obj4, object obj5)
		{
			if (this.Check(level))
			{
				this.Log(level, new StringBuilder(80).Append(obj1).Append(obj2).Append(obj3).Append(obj4).Append(obj5));
			}
		}

		// Token: 0x06003084 RID: 12420 RVA: 0x0009DA9C File Offset: 0x0009BC9C
		public virtual void Log(int level, object obj1, object obj2, object obj3, object obj4, object obj5, object obj6)
		{
			if (this.Check(level))
			{
				this.Log(level, new StringBuilder(96).Append(obj1).Append(obj2).Append(obj3).Append(obj4).Append(obj5).Append(obj6));
			}
		}

		// Token: 0x06003085 RID: 12421 RVA: 0x0009DAE8 File Offset: 0x0009BCE8
		public virtual void Log(int level, object obj1, object obj2, object obj3, object obj4, object obj5, object obj6, object obj7)
		{
			if (this.Check(level))
			{
				this.Log(level, new StringBuilder(112).Append(obj1).Append(obj2).Append(obj3).Append(obj4).Append(obj5).Append(obj6).Append(obj7));
			}
		}

		// Token: 0x06003086 RID: 12422 RVA: 0x0009DB3C File Offset: 0x0009BD3C
		public virtual void Log(int level, object obj1, object obj2, object obj3, object obj4, object obj5, object obj6, object obj7, object obj8)
		{
			if (this.Check(level))
			{
				this.Log(level, new StringBuilder(128).Append(obj1).Append(obj2).Append(obj3).Append(obj4).Append(obj5).Append(obj6).Append(obj7).Append(obj8));
			}
		}

		// Token: 0x06003087 RID: 12423 RVA: 0x0009DB99 File Offset: 0x0009BD99
		public virtual void Log(int level, Exception exception)
		{
			this.Log(level, null, exception);
		}

		// Token: 0x06003088 RID: 12424 RVA: 0x0009DBA4 File Offset: 0x0009BDA4
		public virtual void Log(int level, object obj1, object obj2, Exception exception)
		{
			if (this.Check(level))
			{
				this.Log(level, new StringBuilder(32).Append(obj1).Append(obj2), exception);
			}
		}

		// Token: 0x06003089 RID: 12425 RVA: 0x0009DBCB File Offset: 0x0009BDCB
		public virtual void Log(int level, object obj1, object obj2, object obj3, Exception exception)
		{
			if (this.Check(level))
			{
				this.Log(level, new StringBuilder(48).Append(obj1).Append(obj2).Append(obj3), exception);
			}
		}

		// Token: 0x0600308A RID: 12426 RVA: 0x0009DBF9 File Offset: 0x0009BDF9
		public virtual void Log(int level, object obj1, object obj2, object obj3, object obj4, Exception exception)
		{
			if (this.Check(level))
			{
				this.Log(level, new StringBuilder(64).Append(obj1).Append(obj2).Append(obj3).Append(obj4), exception);
			}
		}

		// Token: 0x0600308B RID: 12427 RVA: 0x0009DC2E File Offset: 0x0009BE2E
		public virtual void Log(int level, object obj1, object obj2, object obj3, object obj4, object obj5, Exception exception)
		{
			if (this.Check(level))
			{
				this.Log(level, new StringBuilder(80).Append(obj1).Append(obj2).Append(obj3).Append(obj4).Append(obj5), exception);
			}
		}

		// Token: 0x0600308C RID: 12428 RVA: 0x0009DC6C File Offset: 0x0009BE6C
		public virtual void Log(int level, object obj1, object obj2, object obj3, object obj4, object obj5, object obj6, Exception exception)
		{
			if (this.Check(level))
			{
				this.Log(level, new StringBuilder(96).Append(obj1).Append(obj2).Append(obj3).Append(obj4).Append(obj5).Append(obj6), exception);
			}
		}

		// Token: 0x0600308D RID: 12429 RVA: 0x0009DCBC File Offset: 0x0009BEBC
		public virtual void Log(int level, object obj1, object obj2, object obj3, object obj4, object obj5, object obj6, object obj7, Exception exception)
		{
			if (this.Check(level))
			{
				this.Log(level, new StringBuilder(112).Append(obj1).Append(obj2).Append(obj3).Append(obj4).Append(obj5).Append(obj6).Append(obj7), exception);
			}
		}

		// Token: 0x0600308E RID: 12430 RVA: 0x0009DD14 File Offset: 0x0009BF14
		public virtual void Log(int level, object obj1, object obj2, object obj3, object obj4, object obj5, object obj6, object obj7, object obj8, Exception exception)
		{
			if (this.Check(level))
			{
				this.Log(level, new StringBuilder(128).Append(obj1).Append(obj2).Append(obj3).Append(obj4).Append(obj5).Append(obj6).Append(obj7).Append(obj8), exception);
			}
		}

		// Token: 0x0600308F RID: 12431 RVA: 0x0009DD74 File Offset: 0x0009BF74
		public virtual void LogFormatted(int level, string message, object obj1)
		{
			this.CommonLogFormatted(level, message, new object[]
			{
				obj1
			});
		}

		// Token: 0x06003090 RID: 12432 RVA: 0x0009DD98 File Offset: 0x0009BF98
		public virtual void LogFormatted(int level, string message, object obj1, object obj2)
		{
			this.CommonLogFormatted(level, message, new object[]
			{
				obj1,
				obj2
			});
		}

		// Token: 0x06003091 RID: 12433 RVA: 0x0009DDC0 File Offset: 0x0009BFC0
		public virtual void LogFormatted(int level, string message, object obj1, object obj2, object obj3)
		{
			this.CommonLogFormatted(level, message, new object[]
			{
				obj1,
				obj2,
				obj3
			});
		}

		// Token: 0x06003092 RID: 12434 RVA: 0x0009DDEC File Offset: 0x0009BFEC
		public virtual void LogFormatted(int level, string message, object obj1, object obj2, object obj3, object obj4)
		{
			this.CommonLogFormatted(level, message, new object[]
			{
				obj1,
				obj2,
				obj3,
				obj4
			});
		}

		// Token: 0x06003093 RID: 12435 RVA: 0x0009DE1C File Offset: 0x0009C01C
		private void CommonLogFormatted(int level, string message, object[] unflatParams)
		{
			if (this.Check(level))
			{
				object[] array = (object[])this.FlattenArrays(unflatParams);
				if (array[array.Length - 1].GetType() == typeof(Exception))
				{
					this.Log(level, string.Format(CultureInfo.InvariantCulture, message, array), (Exception)array[array.Length - 1]);
					return;
				}
				this.Log(level, string.Format(CultureInfo.InvariantCulture, message, array));
			}
		}

		// Token: 0x06003094 RID: 12436 RVA: 0x0009DE90 File Offset: 0x0009C090
		private Array FlattenArrays(object[] objects)
		{
			ArrayList arrayList = new ArrayList();
			for (int i = 0; i < objects.Length; i++)
			{
				arrayList.AddRange(this.ObjectToObjectArray(objects[i]));
			}
			return arrayList.ToArray();
		}

		// Token: 0x06003095 RID: 12437 RVA: 0x0009DEC8 File Offset: 0x0009C0C8
		private ArrayList ObjectToObjectArray(object obj)
		{
			ArrayList arrayList = new ArrayList();
			if (obj.GetType() == typeof(char[]))
			{
				byte[] array = (byte[])obj;
				for (int i = 0; i < array.Length; i++)
				{
					arrayList.Add(array[i]);
				}
			}
			if (obj.GetType() == typeof(char[]))
			{
				char[] array2 = (char[])obj;
				for (int j = 0; j < array2.Length; j++)
				{
					arrayList.Add(array2[j]);
				}
			}
			else if (obj.GetType() == typeof(short[]))
			{
				short[] array3 = (short[])obj;
				for (int k = 0; k < array3.Length; k++)
				{
					arrayList.Add(array3[k]);
				}
			}
			else if (obj.GetType() == typeof(int[]))
			{
				int[] array4 = (int[])obj;
				for (int l = 0; l < array4.Length; l++)
				{
					arrayList.Add(array4[l]);
				}
			}
			else if (obj.GetType() == typeof(long[]))
			{
				long[] array5 = (long[])obj;
				for (int m = 0; m < array5.Length; m++)
				{
					arrayList.Add(array5[m]);
				}
			}
			else if (obj.GetType() == typeof(float[]))
			{
				float[] array6 = (float[])obj;
				for (int n = 0; n < array6.Length; n++)
				{
					arrayList.Add(array6[n]);
				}
			}
			else if (obj.GetType() == typeof(double[]))
			{
				double[] array7 = (double[])obj;
				for (int num = 0; num < array7.Length; num++)
				{
					arrayList.Add(array7[num]);
				}
			}
			else if (obj.GetType() == typeof(object[]))
			{
				object[] array8 = (object[])obj;
				for (int num2 = 0; num2 < array8.Length; num2++)
				{
					arrayList.Add(array8[num2]);
				}
			}
			else
			{
				arrayList.Add(obj);
			}
			return arrayList;
		}

		// Token: 0x040017F9 RID: 6137
		public const int DEBUG = 1;

		// Token: 0x040017FA RID: 6138
		public const int INFO = 3;

		// Token: 0x040017FB RID: 6139
		public const int WARN = 5;

		// Token: 0x040017FC RID: 6140
		public const int ERROR = 7;

		// Token: 0x040017FD RID: 6141
		public const int FATAL = 9;
	}
}
