using System;

namespace System.Xml
{
	// Token: 0x02000069 RID: 105
	internal class BitStack
	{
		// Token: 0x0600039D RID: 925 RVA: 0x0000E759 File Offset: 0x0000C959
		public BitStack()
		{
			this.curr = 1U;
		}

		// Token: 0x0600039E RID: 926 RVA: 0x0000E768 File Offset: 0x0000C968
		public void PushBit(bool bit)
		{
			if ((this.curr & 2147483648U) != 0U)
			{
				this.PushCurr();
			}
			this.curr = (this.curr << 1 | (bit ? 1U : 0U));
		}

		// Token: 0x0600039F RID: 927 RVA: 0x0000E794 File Offset: 0x0000C994
		public bool PopBit()
		{
			bool result = (this.curr & 1U) > 0U;
			this.curr >>= 1;
			if (this.curr == 1U)
			{
				this.PopCurr();
			}
			return result;
		}

		// Token: 0x060003A0 RID: 928 RVA: 0x0000E7CB File Offset: 0x0000C9CB
		public bool PeekBit()
		{
			return (this.curr & 1U) > 0U;
		}

		// Token: 0x170000D7 RID: 215
		// (get) Token: 0x060003A1 RID: 929 RVA: 0x0000E7D8 File Offset: 0x0000C9D8
		public bool IsEmpty
		{
			get
			{
				return this.curr == 1U;
			}
		}

		// Token: 0x060003A2 RID: 930 RVA: 0x0000E7E4 File Offset: 0x0000C9E4
		private void PushCurr()
		{
			if (this.bitStack == null)
			{
				this.bitStack = new uint[16];
			}
			uint[] array = this.bitStack;
			int num = this.stackPos;
			this.stackPos = num + 1;
			array[num] = this.curr;
			this.curr = 1U;
			int num2 = this.bitStack.Length;
			if (this.stackPos >= num2)
			{
				uint[] destinationArray = new uint[2 * num2];
				Array.Copy(this.bitStack, destinationArray, num2);
				this.bitStack = destinationArray;
			}
		}

		// Token: 0x060003A3 RID: 931 RVA: 0x0000E85C File Offset: 0x0000CA5C
		private void PopCurr()
		{
			if (this.stackPos > 0)
			{
				uint[] array = this.bitStack;
				int num = this.stackPos - 1;
				this.stackPos = num;
				this.curr = array[num];
			}
		}

		// Token: 0x040001AE RID: 430
		private uint[] bitStack;

		// Token: 0x040001AF RID: 431
		private int stackPos;

		// Token: 0x040001B0 RID: 432
		private uint curr;
	}
}
