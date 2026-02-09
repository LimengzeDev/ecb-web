using System;
using System.Collections;
using System.Globalization;
using System.IO;
using System.Text;
using log4net.Repository;

namespace log4net.Util
{
	// Token: 0x02000091 RID: 145
	public abstract class PatternConverter
	{
		// Token: 0x1700010E RID: 270
		// (get) Token: 0x06000497 RID: 1175 RVA: 0x00012FC4 File Offset: 0x00011FC4
		public virtual PatternConverter Next
		{
			get
			{
				return this.m_next;
			}
		}

		// Token: 0x1700010F RID: 271
		// (get) Token: 0x06000498 RID: 1176 RVA: 0x00012FDC File Offset: 0x00011FDC
		// (set) Token: 0x06000499 RID: 1177 RVA: 0x00013005 File Offset: 0x00012005
		public virtual FormattingInfo FormattingInfo
		{
			get
			{
				return new FormattingInfo(this.m_min, this.m_max, this.m_leftAlign);
			}
			set
			{
				this.m_min = value.Min;
				this.m_max = value.Max;
				this.m_leftAlign = value.LeftAlign;
			}
		}

		// Token: 0x17000110 RID: 272
		// (get) Token: 0x0600049A RID: 1178 RVA: 0x0001302C File Offset: 0x0001202C
		// (set) Token: 0x0600049B RID: 1179 RVA: 0x00013044 File Offset: 0x00012044
		public virtual string Option
		{
			get
			{
				return this.m_option;
			}
			set
			{
				this.m_option = value;
			}
		}

		// Token: 0x0600049C RID: 1180
		protected abstract void Convert(TextWriter writer, object state);

		// Token: 0x0600049D RID: 1181 RVA: 0x00013050 File Offset: 0x00012050
		public virtual PatternConverter SetNext(PatternConverter patternConverter)
		{
			this.m_next = patternConverter;
			return this.m_next;
		}

		// Token: 0x0600049E RID: 1182 RVA: 0x00013070 File Offset: 0x00012070
		public virtual void Format(TextWriter writer, object state)
		{
			if (this.m_min < 0 && this.m_max == 2147483647)
			{
				this.Convert(writer, state);
			}
			else
			{
				string value = null;
				int num;
				lock (this.m_formatWriter)
				{
					this.m_formatWriter.Reset(1024, 256);
					this.Convert(this.m_formatWriter, state);
					StringBuilder stringBuilder = this.m_formatWriter.GetStringBuilder();
					num = stringBuilder.Length;
					if (num > this.m_max)
					{
						value = stringBuilder.ToString(num - this.m_max, this.m_max);
						num = this.m_max;
					}
					else
					{
						value = stringBuilder.ToString();
					}
				}
				if (num < this.m_min)
				{
					if (this.m_leftAlign)
					{
						writer.Write(value);
						PatternConverter.SpacePad(writer, this.m_min - num);
					}
					else
					{
						PatternConverter.SpacePad(writer, this.m_min - num);
						writer.Write(value);
					}
				}
				else
				{
					writer.Write(value);
				}
			}
		}

		// Token: 0x0600049F RID: 1183 RVA: 0x000131C8 File Offset: 0x000121C8
		protected static void SpacePad(TextWriter writer, int length)
		{
			while (length >= 32)
			{
				writer.Write(PatternConverter.SPACES[5]);
				length -= 32;
			}
			for (int i = 4; i >= 0; i--)
			{
				if ((length & 1 << i) != 0)
				{
					writer.Write(PatternConverter.SPACES[i]);
				}
			}
		}

		// Token: 0x060004A0 RID: 1184 RVA: 0x0001322E File Offset: 0x0001222E
		protected static void WriteDictionary(TextWriter writer, ILoggerRepository repository, IDictionary value)
		{
			PatternConverter.WriteDictionary(writer, repository, value.GetEnumerator());
		}

		// Token: 0x060004A1 RID: 1185 RVA: 0x00013240 File Offset: 0x00012240
		protected static void WriteDictionary(TextWriter writer, ILoggerRepository repository, IDictionaryEnumerator value)
		{
			writer.Write("{");
			bool flag = true;
			while (value.MoveNext())
			{
				if (flag)
				{
					flag = false;
				}
				else
				{
					writer.Write(", ");
				}
				PatternConverter.WriteObject(writer, repository, value.Key);
				writer.Write("=");
				PatternConverter.WriteObject(writer, repository, value.Value);
			}
			writer.Write("}");
		}

		// Token: 0x060004A2 RID: 1186 RVA: 0x000132BC File Offset: 0x000122BC
		protected static void WriteObject(TextWriter writer, ILoggerRepository repository, object value)
		{
			if (repository != null)
			{
				repository.RendererMap.FindAndRender(value, writer);
			}
			else if (value == null)
			{
				writer.Write(SystemInfo.NullText);
			}
			else
			{
				writer.Write(value.ToString());
			}
		}

		// Token: 0x17000111 RID: 273
		// (get) Token: 0x060004A3 RID: 1187 RVA: 0x00013310 File Offset: 0x00012310
		// (set) Token: 0x060004A4 RID: 1188 RVA: 0x00013328 File Offset: 0x00012328
		public PropertiesDictionary Properties
		{
			get
			{
				return this.properties;
			}
			set
			{
				this.properties = value;
			}
		}

		// Token: 0x040001FD RID: 509
		private const int c_renderBufferSize = 256;

		// Token: 0x040001FE RID: 510
		private const int c_renderBufferMaxCapacity = 1024;

		// Token: 0x040001FF RID: 511
		private static readonly string[] SPACES = new string[]
		{
			" ",
			"  ",
			"    ",
			"        ",
			"                ",
			"                                "
		};

		// Token: 0x04000200 RID: 512
		private PatternConverter m_next;

		// Token: 0x04000201 RID: 513
		private int m_min = -1;

		// Token: 0x04000202 RID: 514
		private int m_max = int.MaxValue;

		// Token: 0x04000203 RID: 515
		private bool m_leftAlign = false;

		// Token: 0x04000204 RID: 516
		private string m_option = null;

		// Token: 0x04000205 RID: 517
		private ReusableStringWriter m_formatWriter = new ReusableStringWriter(CultureInfo.InvariantCulture);

		// Token: 0x04000206 RID: 518
		private PropertiesDictionary properties;
	}
}
