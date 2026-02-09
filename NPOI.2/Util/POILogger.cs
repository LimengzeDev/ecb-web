using System;
using System.Collections;
using System.Text;

namespace NPOI.Util
{
	// Token: 0x020000E6 RID: 230
	public abstract class POILogger
	{
		// Token: 0x060007C1 RID: 1985 RVA: 0x000120C8 File Offset: 0x000102C8
		public POILogger()
		{
		}

		// Token: 0x060007C2 RID: 1986
		public abstract void Initialize(string cat);

		// Token: 0x060007C3 RID: 1987
		public abstract void Log(int level, object obj1);

		// Token: 0x060007C4 RID: 1988
		public abstract void Log(int level, object obj1, Exception exception);

		// Token: 0x060007C5 RID: 1989
		public abstract bool Check(int level);

		// Token: 0x060007C6 RID: 1990 RVA: 0x000120D0 File Offset: 0x000102D0
		public virtual void Log(int level, object obj1, object obj2)
		{
			if (this.Check(level))
			{
				this.Log(level, new StringBuilder(32).Append(obj1).Append(obj2));
			}
		}

		// Token: 0x060007C7 RID: 1991 RVA: 0x000120F5 File Offset: 0x000102F5
		public virtual void Log(int level, object obj1, object obj2, object obj3)
		{
			if (this.Check(level))
			{
				this.Log(level, new StringBuilder(48).Append(obj1).Append(obj2).Append(obj3));
			}
		}

		// Token: 0x060007C8 RID: 1992 RVA: 0x00012121 File Offset: 0x00010321
		public virtual void Log(int level, object obj1, object obj2, object obj3, object obj4)
		{
			if (this.Check(level))
			{
				this.Log(level, new StringBuilder(64).Append(obj1).Append(obj2).Append(obj3).Append(obj4));
			}
		}

		// Token: 0x060007C9 RID: 1993 RVA: 0x00012154 File Offset: 0x00010354
		public virtual void Log(int level, object obj1, object obj2, object obj3, object obj4, object obj5)
		{
			if (this.Check(level))
			{
				this.Log(level, new StringBuilder(80).Append(obj1).Append(obj2).Append(obj3).Append(obj4).Append(obj5));
			}
		}

		// Token: 0x060007CA RID: 1994 RVA: 0x00012190 File Offset: 0x00010390
		public virtual void Log(int level, object obj1, object obj2, object obj3, object obj4, object obj5, object obj6)
		{
			if (this.Check(level))
			{
				this.Log(level, new StringBuilder(96).Append(obj1).Append(obj2).Append(obj3).Append(obj4).Append(obj5).Append(obj6));
			}
		}

		// Token: 0x060007CB RID: 1995 RVA: 0x000121DC File Offset: 0x000103DC
		public virtual void Log(int level, object obj1, object obj2, object obj3, object obj4, object obj5, object obj6, object obj7)
		{
			if (this.Check(level))
			{
				this.Log(level, new StringBuilder(112).Append(obj1).Append(obj2).Append(obj3).Append(obj4).Append(obj5).Append(obj6).Append(obj7));
			}
		}

		// Token: 0x060007CC RID: 1996 RVA: 0x00012230 File Offset: 0x00010430
		public virtual void Log(int level, object obj1, object obj2, object obj3, object obj4, object obj5, object obj6, object obj7, object obj8)
		{
			if (this.Check(level))
			{
				this.Log(level, new StringBuilder(128).Append(obj1).Append(obj2).Append(obj3).Append(obj4).Append(obj5).Append(obj6).Append(obj7).Append(obj8));
			}
		}

		// Token: 0x060007CD RID: 1997 RVA: 0x0001228D File Offset: 0x0001048D
		public virtual void Log(int level, Exception exception)
		{
			this.Log(level, null, exception);
		}

		// Token: 0x060007CE RID: 1998 RVA: 0x00012298 File Offset: 0x00010498
		public virtual void Log(int level, object obj1, object obj2, Exception exception)
		{
			if (this.Check(level))
			{
				this.Log(level, new StringBuilder(32).Append(obj1).Append(obj2), exception);
			}
		}

		// Token: 0x060007CF RID: 1999 RVA: 0x000122BF File Offset: 0x000104BF
		public virtual void Log(int level, object obj1, object obj2, object obj3, Exception exception)
		{
			if (this.Check(level))
			{
				this.Log(level, new StringBuilder(48).Append(obj1).Append(obj2).Append(obj3), exception);
			}
		}

		// Token: 0x060007D0 RID: 2000 RVA: 0x000122ED File Offset: 0x000104ED
		public virtual void Log(int level, object obj1, object obj2, object obj3, object obj4, Exception exception)
		{
			if (this.Check(level))
			{
				this.Log(level, new StringBuilder(64).Append(obj1).Append(obj2).Append(obj3).Append(obj4), exception);
			}
		}

		// Token: 0x060007D1 RID: 2001 RVA: 0x00012322 File Offset: 0x00010522
		public virtual void Log(int level, object obj1, object obj2, object obj3, object obj4, object obj5, Exception exception)
		{
			if (this.Check(level))
			{
				this.Log(level, new StringBuilder(80).Append(obj1).Append(obj2).Append(obj3).Append(obj4).Append(obj5), exception);
			}
		}

		// Token: 0x060007D2 RID: 2002 RVA: 0x00012360 File Offset: 0x00010560
		public virtual void Log(int level, object obj1, object obj2, object obj3, object obj4, object obj5, object obj6, Exception exception)
		{
			if (this.Check(level))
			{
				this.Log(level, new StringBuilder(96).Append(obj1).Append(obj2).Append(obj3).Append(obj4).Append(obj5).Append(obj6), exception);
			}
		}

		// Token: 0x060007D3 RID: 2003 RVA: 0x000123B0 File Offset: 0x000105B0
		public virtual void Log(int level, object obj1, object obj2, object obj3, object obj4, object obj5, object obj6, object obj7, Exception exception)
		{
			if (this.Check(level))
			{
				this.Log(level, new StringBuilder(112).Append(obj1).Append(obj2).Append(obj3).Append(obj4).Append(obj5).Append(obj6).Append(obj7), exception);
			}
		}

		// Token: 0x060007D4 RID: 2004 RVA: 0x00012408 File Offset: 0x00010608
		public virtual void Log(int level, object obj1, object obj2, object obj3, object obj4, object obj5, object obj6, object obj7, object obj8, Exception exception)
		{
			if (this.Check(level))
			{
				this.Log(level, new StringBuilder(128).Append(obj1).Append(obj2).Append(obj3).Append(obj4).Append(obj5).Append(obj6).Append(obj7).Append(obj8), exception);
			}
		}

		// Token: 0x060007D5 RID: 2005 RVA: 0x00012468 File Offset: 0x00010668
		public virtual void LogFormatted(int level, string message, object obj1)
		{
			this.CommonLogFormatted(level, message, new object[]
			{
				obj1
			});
		}

		// Token: 0x060007D6 RID: 2006 RVA: 0x0001248C File Offset: 0x0001068C
		public virtual void LogFormatted(int level, string message, object obj1, object obj2)
		{
			this.CommonLogFormatted(level, message, new object[]
			{
				obj1,
				obj2
			});
		}

		// Token: 0x060007D7 RID: 2007 RVA: 0x000124B4 File Offset: 0x000106B4
		public virtual void LogFormatted(int level, string message, object obj1, object obj2, object obj3)
		{
			this.CommonLogFormatted(level, message, new object[]
			{
				obj1,
				obj2,
				obj3
			});
		}

		// Token: 0x060007D8 RID: 2008 RVA: 0x000124E0 File Offset: 0x000106E0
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

		// Token: 0x060007D9 RID: 2009 RVA: 0x00012510 File Offset: 0x00010710
		private void CommonLogFormatted(int level, string message, object[] unflatParams)
		{
			if (this.Check(level))
			{
				object[] array = (object[])this.FlattenArrays(unflatParams);
				if (array[array.Length - 1].GetType() == typeof(Exception))
				{
					this.Log(level, string.Format(message, array), (Exception)array[array.Length - 1]);
					return;
				}
				this.Log(level, string.Format(message, array));
			}
		}

		// Token: 0x060007DA RID: 2010 RVA: 0x00012574 File Offset: 0x00010774
		private Array FlattenArrays(object[] objects)
		{
			ArrayList arrayList = new ArrayList();
			for (int i = 0; i < objects.Length; i++)
			{
				arrayList.AddRange(this.ObjectToObjectArray(objects[i]));
			}
			return arrayList.ToArray();
		}

		// Token: 0x060007DB RID: 2011 RVA: 0x000125AC File Offset: 0x000107AC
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

		// Token: 0x04000340 RID: 832
		public static int DEBUG = 1;

		// Token: 0x04000341 RID: 833
		public static int INFO = 3;

		// Token: 0x04000342 RID: 834
		public static int WARN = 5;

		// Token: 0x04000343 RID: 835
		public static int ERROR = 7;

		// Token: 0x04000344 RID: 836
		public static int FATAL = 9;
	}
}
