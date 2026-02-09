using System;
using System.IO;
using System.Text;

namespace System.Web.UI
{
	// Token: 0x020002C1 RID: 705
	public sealed class LosFormatter
	{
		// Token: 0x06001FEA RID: 8170 RVA: 0x000657BC File Offset: 0x000639BC
		public LosFormatter() : this(false, null)
		{
		}

		// Token: 0x06001FEB RID: 8171 RVA: 0x000657C6 File Offset: 0x000639C6
		public LosFormatter(bool enableMac, string macKeyModifier) : this(enableMac, LosFormatter.GetBytes(macKeyModifier))
		{
		}

		// Token: 0x06001FEC RID: 8172 RVA: 0x000657D5 File Offset: 0x000639D5
		public LosFormatter(bool enableMac, byte[] macKeyModifier)
		{
			this._enableMac = enableMac;
			if (enableMac)
			{
				this._formatter = new ObjectStateFormatter(macKeyModifier);
				return;
			}
			this._formatter = new ObjectStateFormatter();
		}

		// Token: 0x06001FED RID: 8173 RVA: 0x000657FF File Offset: 0x000639FF
		private static byte[] GetBytes(string s)
		{
			if (s != null && s.Length != 0)
			{
				return Encoding.Unicode.GetBytes(s);
			}
			return null;
		}

		// Token: 0x06001FEE RID: 8174 RVA: 0x0006581C File Offset: 0x00063A1C
		public object Deserialize(Stream stream)
		{
			TextReader input = new StreamReader(stream);
			return this.Deserialize(input);
		}

		// Token: 0x06001FEF RID: 8175 RVA: 0x0006583C File Offset: 0x00063A3C
		public object Deserialize(TextReader input)
		{
			char[] array = new char[128];
			int num = 0;
			int num2 = 24;
			int num3;
			do
			{
				num3 = input.Read(array, num, num2);
				num += num3;
				if (num > array.Length - num2)
				{
					char[] array2 = new char[array.Length * 2];
					Array.Copy(array, array2, array.Length);
					array = array2;
				}
			}
			while (num3 == num2);
			return this.Deserialize(new string(array, 0, num));
		}

		// Token: 0x06001FF0 RID: 8176 RVA: 0x0006589D File Offset: 0x00063A9D
		public object Deserialize(string input)
		{
			return this._formatter.Deserialize(input);
		}

		// Token: 0x06001FF1 RID: 8177 RVA: 0x000658AC File Offset: 0x00063AAC
		public void Serialize(Stream stream, object value)
		{
			TextWriter textWriter = new StreamWriter(stream);
			this.SerializeInternal(textWriter, value);
			textWriter.Flush();
		}

		// Token: 0x06001FF2 RID: 8178 RVA: 0x000658CE File Offset: 0x00063ACE
		public void Serialize(TextWriter output, object value)
		{
			this.SerializeInternal(output, value);
		}

		// Token: 0x06001FF3 RID: 8179 RVA: 0x000658D8 File Offset: 0x00063AD8
		private void SerializeInternal(TextWriter output, object value)
		{
			string value2 = this._formatter.Serialize(value);
			output.Write(value2);
		}

		// Token: 0x04001ABB RID: 6843
		private const int InitialBufferSize = 24;

		// Token: 0x04001ABC RID: 6844
		private ObjectStateFormatter _formatter;

		// Token: 0x04001ABD RID: 6845
		private bool _enableMac;
	}
}
